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

    private const int WallSourceId = 1;

    // -----------------------------------------------------------------------
    // Signals — nomes idênticos às constantes de CombatSignals (desacoplamento Plan 03)
    // -----------------------------------------------------------------------

    [Signal] public delegate void PlayerTurnStartedEventHandler();
    [Signal] public delegate void EnemyTurnStartedEventHandler();

    /// <summary>Emitido após o player concluir um movimento — CombatScene repinta os highlights.</summary>
    [Signal] public delegate void PlayerMovedEventHandler();

    /// <summary>Emitido ao entrar/sair do modo mira (Atacar → selecionar alvo). CombatScene destaca alvos.</summary>
    [Signal] public delegate void TargetingChangedEventHandler(bool active);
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

    /// <summary>True enquanto o player caminha (Tween) — bloqueia novos cliques de movimento.</summary>
    private bool _isMoving;

    /// <summary>True após clicar "Atacar" e antes de escolher o alvo — clique seleciona quem atacar.</summary>
    private bool _awaitingTarget;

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
        _awaitingTarget = false;
        _state.BeginPlayerTurn();
        EmitSignal(SignalName.PlayerTurnStarted);
    }

    // -----------------------------------------------------------------------
    // Input: click-to-move (D-04, D-06, D-08) — Pitfall 1: ToLocal antes de LocalToMap
    // -----------------------------------------------------------------------

    public override void _Input(InputEvent @event)
    {
        if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            return;
        if (_state is null) return;

        // Não processar ao clicar sobre um botão do HUD (Atacar/Fugir/etc.)
        if (GetViewport().GuiGetHoveredControl() is BaseButton) return;

        Vector2I clicked = _tileMap.LocalToMap(_tileMap.GetLocalMousePosition());

        // Modo mira: clique escolhe o alvo (ou cancela)
        if (_awaitingTarget)
        {
            EndTargeting();
            if (clicked == GetEnemyCell() && IsEnemyAdjacent())
                PlayerAttack();
            return;
        }

        // Guard de fase: ignora clicks quando não é fase de movimento (T-05-06)
        if (!_state.CanMove)
            return;

        TryMoveTo(clicked);
    }

    /// <summary>
    /// Move o jogador até qualquer tile alcançável dentro do budget restante (D-04, D-05).
    /// Caminha tile-a-tile via Tween; consome MovementUsed = comprimento do caminho.
    /// Ignora cliques em tiles inalcançáveis (fora do budget, atrás de parede).
    /// </summary>
    private void TryMoveTo(Vector2I target)
    {
        if (_isMoving) return; // ignora cliques durante animação de caminhada

        int remaining = _state.MovementBudget - _state.MovementUsed;
        if (remaining <= 0) return;

        GridCell playerGrid = ToGrid(GetPlayerCell());
        GridCell targetGrid = ToGrid(target);

        var path = EnemyAI.FindPath(playerGrid, targetGrid, remaining, IsWalkable);
        if (path.Count == 0) return; // inalcançável

        _state.MovementUsed += path.Count;
        AnimateMove(path);
    }

    /// <summary>
    /// Anima o player ao longo do caminho (1 tile a cada ~0.12s) e emite PlayerMoved ao terminar
    /// para o CombatScene repintar os highlights de alcance.
    /// </summary>
    private async void AnimateMove(System.Collections.Generic.List<GridCell> path)
    {
        _isMoving = true;
        foreach (var cell in path)
        {
            _player.GlobalPosition = _tileMap.ToGlobal(_tileMap.MapToLocal(new Vector2I(cell.X, cell.Y)));
            await ToSignal(GetTree().CreateTimer(0.12f), SceneTreeTimer.SignalName.Timeout);
        }
        _isMoving = false;

        // Budget esgotado: transição para fase de ação
        if (_state.MovementUsed >= _state.MovementBudget)
            _state.Phase = TurnPhase.Acting;

        EmitSignal(SignalName.PlayerMoved);
    }

    // -----------------------------------------------------------------------
    // Métodos públicos para o HUD (Plan 03) acionar via botões (D-01, D-02)
    // -----------------------------------------------------------------------

    public void OnConfirmActionPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        EndPlayerTurn();
    }

    /// <summary>
    /// Botão "Atacar": entra em modo mira (D-07, D-09, COMBAT-02). Só destaca alvos atacáveis;
    /// o player então clica em quem atacar. Sem alvo adjacente → não faz nada.
    /// </summary>
    public void OnAttackPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        if (!_state.CanAct || _state.HasActed) return;
        if (!IsEnemyAdjacent()) return; // nenhum alvo no alcance

        _awaitingTarget = true;
        EmitSignal(SignalName.TargetingChanged, true);
    }

    private void EndTargeting()
    {
        if (!_awaitingTarget) return;
        _awaitingTarget = false;
        EmitSignal(SignalName.TargetingChanged, false);
    }

    /// <summary>Botão "Descanso Curto": cura 1d6 HP e consome a ação do turno (D-18, REST-01).</summary>
    public void OnRestShortPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        if (!_state.CanAct || _state.HasActed) return;

        int healed = _logic.RestShort();
        int maxHp  = RulesEngine.CalculateMaxHp(GameState.Instance.Character!);
        GameState.Instance.Combat.CurrentHp =
            Math.Min(GameState.Instance.Combat.CurrentHp + healed, maxHp);

        EmitSignal(SignalName.HpChanged,
            GameState.Instance.Combat.CurrentHp,
            _state.EnemyCurrentHp);

        EmitSignal(SignalName.AttackResolved,
            _player.GlobalPosition, healed, false, false, false, true);

        _state.HasActed = true;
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
            return;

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

        _state.HasActed = true;
    }

    private void EndPlayerTurn()
    {
        _awaitingTarget = false;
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
    // Queries públicas para highlights de movimento (CombatScene)
    // -----------------------------------------------------------------------

    /// <summary>Célula atual do player (tile coords).</summary>
    public Vector2I GetPlayerCellPublic() => GetPlayerCell();

    /// <summary>Célula atual do inimigo (tile coords).</summary>
    public Vector2I GetEnemyCellPublic() => GetEnemyCell();

    /// <summary>True se o inimigo está adjacente ao player (atacável neste turno).</summary>
    public bool IsEnemyAdjacent()
        => EnemyAI.IsAdjacentTo(ToGrid(GetPlayerCell()), ToGrid(GetEnemyCell()));

    /// <summary>
    /// Células dos alvos atacáveis (adjacentes). Hoje 0 ou 1 (inimigo único);
    /// forward-compat para múltiplos inimigos na Phase 7.
    /// </summary>
    public System.Collections.Generic.List<Vector2I> GetAttackableCells()
    {
        var result = new System.Collections.Generic.List<Vector2I>();
        if (IsEnemyAdjacent())
            result.Add(GetEnemyCell());
        return result;
    }

    /// <summary>
    /// Tiles alcançáveis pelo player dentro do budget restante (p/ pintar highlights).
    /// Vazio se não for fase de movimento ou já caminhando.
    /// </summary>
    public System.Collections.Generic.List<Vector2I> GetReachableCells()
    {
        var result = new System.Collections.Generic.List<Vector2I>();
        if (_state is null || !_state.CanMove || _isMoving) return result;

        int remaining = _state.MovementBudget - _state.MovementUsed;
        if (remaining <= 0) return result;

        var cells = EnemyAI.ReachableCells(ToGrid(GetPlayerCell()), remaining, IsWalkable);
        foreach (var cell in cells.Keys)
            result.Add(new Vector2I(cell.X, cell.Y));
        return result;
    }

    // -----------------------------------------------------------------------
    // Walkability
    // -----------------------------------------------------------------------

    /// <summary>
    /// Célula passável para o jogador: tile de piso existente, sem parede, sem inimigo.
    /// Usa existência de tile (GetCellSourceId == -1 = fora da arena) p/ funcionar em qualquer tamanho.
    /// </summary>
    private bool IsWalkable(GridCell gc)
    {
        var cell = new Vector2I(gc.X, gc.Y);
        int source = _tileMap.GetCellSourceId(cell);
        if (source == -1) return false;            // fora da arena (sem tile)
        if (source == WallSourceId) return false;  // parede

        // Célula do inimigo bloqueada (não sobreposição — T-05-06)
        if (cell == GetEnemyCell()) return false;

        return true;
    }

    /// <summary>
    /// Walkability para o inimigo: permite a própria célula do inimigo (inimigo pode ficar parado),
    /// mas bloqueia a célula do jogador (sem sobreposição).
    /// </summary>
    private bool IsWalkableForEnemy(GridCell gc)
    {
        var cell = new Vector2I(gc.X, gc.Y);
        int source = _tileMap.GetCellSourceId(cell);
        if (source == -1) return false;            // fora da arena
        if (source == WallSourceId) return false;  // parede

        // Bloqueia célula do jogador
        if (cell == GetPlayerCell()) return false;

        return true;
    }
}
