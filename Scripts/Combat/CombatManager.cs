using Godot;
using System;
using RuptureBroken.Systems;
using RuptureBroken.Character;

namespace RuptureBroken.Combat;

/// <summary>
/// Node Godot que orquestra todo o loop de combate consumindo a camada POCO do Plan 01.
/// Gerencia: iniciativa única, sequência de turnos, movimento grid-based por click,
/// ataque (com estado de vantagem/desvantagem DICE-02), turno do inimigo com IA e delay
/// não-bloqueante, descanso curto e detecção de vitória/derrota.
///
/// Expõe SetAdvantage para que Phase 6 (habilidades) ative vantagem/desvantagem
/// e o HUD desenhe o ícone D-14.
///
/// NÃO inclui UI (Plan 03) nem wiring na WorldScene (Plan 04) — apenas emite signals.
/// </summary>
public partial class CombatManager : Node
{
    // -----------------------------------------------------------------------
    // Configuração exportável
    // -----------------------------------------------------------------------

    [Export] public float TurnDelay { get; set; } = 0.5f;

    // -----------------------------------------------------------------------
    // Constantes de grid (devem coincidir com WorldScene)
    // -----------------------------------------------------------------------

    private const int GridSize     = 10;
    private const int WallSourceId = 1;

    // -----------------------------------------------------------------------
    // Signals — nomes idênticos às constantes de CombatSignals (desacoplamento Plan 03)
    // -----------------------------------------------------------------------

    [Signal] public delegate void PlayerTurnStartedEventHandler();
    [Signal] public delegate void EnemyTurnStartedEventHandler();
    [Signal] public delegate void HpChangedEventHandler(int playerHp, int enemyHp);
    [Signal] public delegate void InitiativeRolledEventHandler(bool playerFirst);
    [Signal] public delegate void CombatEndedEventHandler(bool playerWon);

    /// <summary>
    /// Emitido quando o estado de vantagem/desvantagem muda (DICE-02, D-14).
    /// state = (int)CombatantAdvantage: 0=None, 1=Advantage, 2=Disadvantage.
    /// Plan 03 usa este signal para desenhar o ícone acima do sprite do combatente.
    /// </summary>
    [Signal] public delegate void AdvantageChangedEventHandler(bool isPlayer, int state);

    /// <summary>
    /// Emitido após toda resolução de ataque (acerto, miss, crítico, auto-dano) e após descanso curto.
    /// Plan 03 consome este signal para mostrar a Label2D flutuante de dano/cura.
    /// worldPos: posição global do alvo no mundo; amount: HP alterado; targetIsPlayer: true = label no jogador.
    /// </summary>
    [Signal] public delegate void AttackResolvedEventHandler(
        Vector2 worldPos, int amount, bool isCrit, bool isMiss, bool isSelfDamage, bool targetIsPlayer);

    // -----------------------------------------------------------------------
    // Estado interno
    // -----------------------------------------------------------------------

    private CombatLogic      _logic  = null!;
    private TurnState        _state  = null!;
    private TileMapLayer     _tileMap = null!;
    private EnemyController  _enemy  = null!;
    private CharacterBody2D  _player = null!;

    /// <summary>
    /// Flag que distingue fuga de derrota real ao emitir CombatEnded(false).
    /// Plan 04 lê este campo para exibir popup correto (fuga não mostra tela de derrota).
    /// </summary>
    public bool LastCombatWasFlee { get; private set; }

    // -----------------------------------------------------------------------
    // Inicialização (chamada pela WorldScene no OnCombatTriggered — Plan 04)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Inicializa o combate: guarda referências, rola iniciativa única, cria TurnState
    /// e emite InitiativeRolled + HpChanged. Inicia turno do jogador ou do inimigo
    /// conforme resultado de iniciativa (D-10).
    /// </summary>
    public void Initialize(TileMapLayer tileMap, CharacterBody2D player, EnemyController enemy)
    {
        _tileMap = tileMap;
        _player  = player;
        _enemy   = enemy;
        _logic   = new CombatLogic(new DiceRoller());

        // Desabilita movimento WASD do jogador durante combate (Pitfall 3)
        _player.SetPhysicsProcess(false);

        var c = GameState.Instance.Character!;

        // Iniciativa única por combate (D-10)
        int agiMod     = RulesEngine.GetAttributeModifier(c, AttributeType.Agilidade);
        int playerInit = _logic.RollInitiative(agiMod);
        int enemyInit  = _logic.RollInitiative(0); // inimigo sem modificador

        _state = new TurnState
        {
            PlayerGoesFirst = playerInit >= enemyInit, // empate: jogador age primeiro
            EnemyCurrentHp  = _enemy.Data.MaxHp,
            MovementBudget  = agiMod + 2,              // D-05
        };

        GameState.Instance.Combat.IsInCombat     = true;
        GameState.Instance.Combat.EnemyCurrentHp = _enemy.Data.MaxHp;

        // Guard: se CurrentHp for 0 (estado não inicializado — ex: cena carregada sem character creation),
        // inicializa com HP máximo para evitar exibição de "HP: 0" no HUD (D-03).
        if (GameState.Instance.Combat.CurrentHp <= 0)
            GameState.Instance.Combat.CurrentHp = RulesEngine.CalculateMaxHp(c);

        EmitSignal(SignalName.InitiativeRolled, _state.PlayerGoesFirst);
        EmitSignal(SignalName.HpChanged,
            GameState.Instance.Combat.CurrentHp,
            _state.EnemyCurrentHp);

        if (_state.PlayerGoesFirst)
            BeginPlayerTurn();
        else
            StartEnemyTurn();
    }

    // -----------------------------------------------------------------------
    // Turno do jogador — início
    // -----------------------------------------------------------------------

    private void BeginPlayerTurn()
    {
        _state.BeginPlayerTurn();
        EmitSignal(SignalName.PlayerTurnStarted);
    }

    // -----------------------------------------------------------------------
    // Input: click-to-move (D-04, D-06, D-08) — Pitfall 1: ToLocal antes de LocalToMap
    // -----------------------------------------------------------------------

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            return;

        // Guard de fase: ignora clicks quando não é fase de movimento (T-05-06)
        if (!_state.CanMove)
            return;

        // Pitfall 1: SEMPRE converter global → local antes de LocalToMap
        // GetViewport().GetMousePosition() = posição global do mouse (Node não tem GetGlobalMousePosition)
        Vector2 local   = _tileMap.ToLocal(GetViewport().GetMousePosition());
        Vector2I clicked = _tileMap.LocalToMap(local);

        TryMoveOneStep(clicked);
    }

    /// <summary>
    /// Tenta mover o jogador um tile adjacente consumindo 1 de budget.
    /// Permite mover apenas para célula adjacente à posição atual (1 tile por click — D-04).
    /// </summary>
    private void TryMoveOneStep(Vector2I target)
    {
        Vector2I currentCell = GetPlayerCell();
        GridCell playerGrid  = ToGrid(currentCell);
        GridCell targetGrid  = ToGrid(target);

        // Só permite mover para tile adjacente, passável e dentro do budget
        if (!EnemyAI.IsAdjacentTo(playerGrid, targetGrid)) return;
        if (!IsWalkable(target))                            return;
        if (_state.MovementUsed >= _state.MovementBudget)  return;

        // Mover player para o centro do tile alvo (Pergunta Aberta 3)
        _player.GlobalPosition = _tileMap.ToGlobal(_tileMap.MapToLocal(target));
        _state.MovementUsed++;

        // Budget esgotado: transição para fase de ação
        if (_state.MovementUsed >= _state.MovementBudget)
            _state.Phase = TurnPhase.Acting;
    }

    // -----------------------------------------------------------------------
    // Métodos públicos para o HUD (Plan 03) acionar via botões (D-01, D-02)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Botão "Confirmar Ação": encerra fase de movimento mesmo com budget restante (D-08).
    /// Se o jogador ainda pode agir, tenta atacar; caso contrário encerra o turno.
    /// </summary>
    public void OnConfirmActionPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        if (_state.CanAct)
            PlayerAttack();
        else
            EndPlayerTurn();
    }

    /// <summary>Botão "Atacar": tenta atacar o inimigo se adjacente (D-07, D-09, COMBAT-02).</summary>
    public void OnAttackPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        if (!_state.CanAct) return;
        PlayerAttack();
    }

    /// <summary>Botão "Descanso Curto": cura 1d6 HP e consome a ação do turno (D-18, REST-01).</summary>
    public void OnRestShortPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        if (!_state.CanAct) return;

        int healed = _logic.RestShort();
        int maxHp  = RulesEngine.CalculateMaxHp(GameState.Instance.Character!);
        GameState.Instance.Combat.CurrentHp =
            Math.Min(GameState.Instance.Combat.CurrentHp + healed, maxHp);

        EmitSignal(SignalName.HpChanged,
            GameState.Instance.Combat.CurrentHp,
            _state.EnemyCurrentHp);

        // Label de cura flutuante (targetIsPlayer=true, isMiss=false, isSelfDamage=false)
        EmitSignal(SignalName.AttackResolved,
            _player.GlobalPosition, healed, false, false, false, true);

        EndPlayerTurn();
    }

    /// <summary>
    /// Botão "Fugir": encerra o combate sem vitória nem derrota (D-01).
    /// Plan 04 diferencia fuga de derrota via LastCombatWasFlee.
    /// </summary>
    public void OnFleePressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        LastCombatWasFlee = true;
        GameState.Instance.Combat.IsInCombat = false;
        EmitSignal(SignalName.CombatEnded, false);
    }

    // -----------------------------------------------------------------------
    // Vantagem/Desvantagem — infra para Phase 6 (DICE-02, D-14)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Seta o estado de vantagem de um combatente, atualiza o TurnState e notifica o HUD (D-14).
    /// Em Phase 5 ninguém chama este método — fica pronto para Phase 6 sem alterar este código.
    /// </summary>
    public void SetAdvantage(bool isPlayer, CombatantAdvantage state)
    {
        if (isPlayer)
            _state.PlayerAdvantage = state;
        else
            _state.EnemyAdvantage = state;

        EmitSignal(SignalName.AdvantageChanged, isPlayer, (int)state);
    }

    // -----------------------------------------------------------------------
    // Ataque do jogador (COMBAT-02, D-07, D-09, DICE-02)
    // -----------------------------------------------------------------------

    private void PlayerAttack()
    {
        Vector2I playerCell = GetPlayerCell();
        Vector2I enemyCell  = GetEnemyCell();

        // Adjacência obrigatória para ataque corpo a corpo (D-09)
        if (!EnemyAI.IsAdjacentTo(ToGrid(playerCell), ToGrid(enemyCell)))
        {
            // Sem alcance — apenas encerra turno
            EndPlayerTurn();
            return;
        }

        int atkMod = RulesEngine.GetAttributeModifier(
            GameState.Instance.Character!, AttributeType.Forca);

        // Passa estado de vantagem do jogador (DICE-02) — None em Phase 5
        var r = _logic.ResolveAttack(atkMod, _enemy.Data.Def, 6, _state.PlayerAdvantage);

        if (r.IsFumble)
        {
            // Nat1 = falha crítica = auto-dano (D-15)
            ApplyDamageToPlayer(r.Damage);
            EmitSignal(SignalName.AttackResolved,
                _player.GlobalPosition, r.Damage, false, false, true, true);

            // Se jogador morreu pelo auto-dano, já foi tratado em ApplyDamageToPlayer
            if (_state.Phase is TurnPhase.Defeat) return;
        }
        else if (r.IsHit)
        {
            _state.EnemyCurrentHp = Math.Max(0, _state.EnemyCurrentHp - r.Damage);
            GameState.Instance.Combat.EnemyCurrentHp = _state.EnemyCurrentHp;

            EmitSignal(SignalName.HpChanged,
                GameState.Instance.Combat.CurrentHp,
                _state.EnemyCurrentHp);

            EmitSignal(SignalName.AttackResolved,
                _enemy.GlobalPosition, r.Damage, r.IsCrit, false, false, false);
        }
        else
        {
            // Miss
            EmitSignal(SignalName.AttackResolved,
                _enemy.GlobalPosition, 0, false, true, false, false);
        }

        // Verificar vitória (inimigo morto)
        if (_state.EnemyCurrentHp <= 0)
        {
            LastCombatWasFlee = false;
            GameState.Instance.Combat.IsInCombat = false;
            _state.Phase = TurnPhase.Victory;
            EmitSignal(SignalName.CombatEnded, true);
            return;
        }

        EndPlayerTurn();
    }

    private void EndPlayerTurn()
    {
        _state.Phase = TurnPhase.EnemyTurn;
        EmitSignal(SignalName.EnemyTurnStarted);
        StartEnemyTurn();
    }

    // -----------------------------------------------------------------------
    // Turno do inimigo — IA com delay não-bloqueante (D-11, anti-padrão Thread.Sleep)
    // -----------------------------------------------------------------------

    private async void StartEnemyTurn()
    {
        // Delay visual antes do inimigo agir (~0.5s — D-11, NÃO Thread.Sleep)
        await ToSignal(
            GetTree().CreateTimer(TurnDelay),
            SceneTreeTimer.SignalName.Timeout);

        // Combate pode ter terminado enquanto aguardava (ex: fuga durante animação)
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;

        Vector2I enemyCellV2 = GetEnemyCell();
        Vector2I playerCellV2 = GetPlayerCell();
        GridCell enemyGrid  = ToGrid(enemyCellV2);
        GridCell playerGrid = ToGrid(playerCellV2);

        // Mover inimigo um passo rumo ao jogador
        GridCell next = EnemyAI.NextStep(enemyGrid, playerGrid, IsWalkableForEnemy);
        if (next.X != enemyGrid.X || next.Y != enemyGrid.Y)
        {
            _enemy.GlobalPosition = _tileMap.ToGlobal(
                _tileMap.MapToLocal(new Vector2I(next.X, next.Y)));
            enemyGrid = next; // atualiza célula após mover
        }

        // Recalcular playerGrid (não muda, mas por clareza)
        playerGrid = ToGrid(GetPlayerCell());

        // Atacar se adjacente ao jogador
        if (EnemyAI.IsAdjacentTo(enemyGrid, playerGrid))
        {
            var r = _logic.ResolveAttack(
                0,
                RulesEngine.CalculateDefense(GameState.Instance.Character!),
                _enemy.Data.DamageDie,
                _state.EnemyAdvantage); // DICE-02: None em Phase 5

            if (r.IsHit)
            {
                ApplyDamageToPlayer(r.Damage);
                EmitSignal(SignalName.AttackResolved,
                    _player.GlobalPosition, r.Damage, r.IsCrit, false, false, true);
            }
            else
            {
                EmitSignal(SignalName.AttackResolved,
                    _player.GlobalPosition, 0, false, true, false, true);
            }

            // Se jogador morreu, ApplyDamageToPlayer já emitiu CombatEnded
            if (_state.Phase is TurnPhase.Defeat) return;
        }

        // Segundo delay antes de devolver controle ao jogador
        await ToSignal(
            GetTree().CreateTimer(TurnDelay),
            SceneTreeTimer.SignalName.Timeout);

        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;

        BeginPlayerTurn();
    }

    // -----------------------------------------------------------------------
    // Aplicar dano ao jogador com clamp e detecção de derrota (T-05-05)
    // -----------------------------------------------------------------------

    private void ApplyDamageToPlayer(int dmg)
    {
        GameState.Instance.Combat.CurrentHp =
            Math.Max(0, GameState.Instance.Combat.CurrentHp - dmg); // clamp T-05-05

        EmitSignal(SignalName.HpChanged,
            GameState.Instance.Combat.CurrentHp,
            _state.EnemyCurrentHp);

        if (GameState.Instance.Combat.CurrentHp <= 0)
        {
            LastCombatWasFlee = false;
            GameState.Instance.Combat.IsInCombat = false;
            _state.Phase = TurnPhase.Defeat;
            EmitSignal(SignalName.CombatEnded, false);
        }
    }

    // -----------------------------------------------------------------------
    // Helpers de conversão de coordenadas
    // -----------------------------------------------------------------------

    private Vector2I GetPlayerCell()
    {
        Vector2 local = _tileMap.ToLocal(_player.GlobalPosition);
        return _tileMap.LocalToMap(local);
    }

    private Vector2I GetEnemyCell()
    {
        Vector2 local = _tileMap.ToLocal(_enemy.GlobalPosition);
        return _tileMap.LocalToMap(local);
    }

    private static GridCell ToGrid(Vector2I v) => new GridCell(v.X, v.Y);

    // -----------------------------------------------------------------------
    // Walkability
    // -----------------------------------------------------------------------

    /// <summary>
    /// Célula passável para o jogador: dentro dos limites, sem parede, sem inimigo.
    /// </summary>
    private bool IsWalkable(Vector2I cell)
    {
        if (cell.X < 0 || cell.X >= GridSize) return false;
        if (cell.Y < 0 || cell.Y >= GridSize) return false;
        if (_tileMap.GetCellSourceId(cell) == WallSourceId) return false;

        // Célula do inimigo bloqueada (não sobreposição — T-05-06)
        Vector2I enemyCell = GetEnemyCell();
        if (cell == enemyCell) return false;

        return true;
    }

    /// <summary>
    /// Walkability para o inimigo: permite a própria célula do inimigo (inimigo pode ficar parado),
    /// mas bloqueia a célula do jogador (sem sobreposição).
    /// </summary>
    private bool IsWalkableForEnemy(GridCell gc)
    {
        var cell = new Vector2I(gc.X, gc.Y);
        if (cell.X < 0 || cell.X >= GridSize) return false;
        if (cell.Y < 0 || cell.Y >= GridSize) return false;
        if (_tileMap.GetCellSourceId(cell) == WallSourceId) return false;

        // Bloqueia célula do jogador
        Vector2I playerCell = GetPlayerCell();
        if (cell == playerCell) return false;

        return true;
    }
}
