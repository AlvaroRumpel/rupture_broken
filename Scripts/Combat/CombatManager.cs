using Godot;
using System;
using System.Collections.Generic;
using RuptureBroken.Systems;
using RuptureBroken.Character;
using RuptureBroken.Abilities;

namespace RuptureBroken.Combat;

/// <summary>
/// Node Godot que orquestra todo o loop de combate multi-inimigo (Plan 03).
/// Gerencia: iniciativa individual por inimigo, sequência de turnos via TurnOrdering,
/// remoção de mortos sem desalinhar cursor, vitória coletiva (AllEnemiesDead),
/// movimento grid-based, ataque ao alvo clicado, habilidades de Phase 6.
///
/// Design: _enemies mantida estável (sem remoção de itens); mortos são marcados
/// com _enemyHp[e]=0 e filtrados em toda iteração. Apenas a _turnOrder é enxugada
/// via TurnOrdering.RemoveAtAdjustingCursor (evita reindexação de EnemyIndex).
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
    // Signals
    // -----------------------------------------------------------------------

    [Signal] public delegate void PlayerTurnStartedEventHandler();
    [Signal] public delegate void EnemyTurnStartedEventHandler();

    /// <summary>Emitido após o player concluir um movimento — CombatScene repinta os highlights.</summary>
    [Signal] public delegate void PlayerMovedEventHandler();

    /// <summary>Emitido ao entrar/sair do modo mira (Atacar → selecionar alvo). CombatScene destaca alvos.</summary>
    [Signal] public delegate void TargetingChangedEventHandler(bool active);

    /// <summary>
    /// Mantido com assinatura original (Pitfall 5 — não alterar para 3 params).
    /// Segundo parâmetro emitido como 0 quando HP de inimigo é irrelevante; use EnemyHpChanged por inimigo.
    /// </summary>
    [Signal] public delegate void HpChangedEventHandler(int playerHp, int enemyHp);

    /// <summary>Emitido quando o HP de um inimigo individual muda (multi-inimigo, Plan 04 consome).</summary>
    [Signal] public delegate void EnemyHpChangedEventHandler(int enemyIndex, int hp, int maxHp);

    [Signal] public delegate void InitiativeRolledEventHandler(bool playerFirst);
    [Signal] public delegate void CombatEndedEventHandler(bool playerWon);

    /// <summary>
    /// Emitido quando o estado de vantagem/desvantagem muda (DICE-02, D-14).
    /// state = (int)CombatantAdvantage: 0=None, 1=Advantage, 2=Disadvantage.
    /// </summary>
    [Signal] public delegate void AdvantageChangedEventHandler(bool isPlayer, int state);

    /// <summary>
    /// Emitido após toda resolução de ataque (acerto, miss, crítico, auto-dano) e após descanso curto.
    /// worldPos: posição global do alvo no mundo; amount: HP alterado; targetIsPlayer: true = label no jogador.
    /// </summary>
    [Signal] public delegate void AttackResolvedEventHandler(
        Vector2 worldPos, int amount, bool isCrit, bool isMiss, bool isSelfDamage, bool targetIsPlayer);

    // Phase 6 — signals de habilidade (D-13, D-14, D-15)
    [Signal] public delegate void AbilityUsedEventHandler(string abilityName);
    [Signal] public delegate void AbilityActivatedEventHandler(string abilityName, bool buffPending);
    [Signal] public delegate void AbilityResetEventHandler();

    /// <summary>Emitido quando a janela reativa abre (Reflexo Élfico / Corpo de Pedra).</summary>
    [Signal] public delegate void ReactionWindowOpenedEventHandler(int enemyRoll, bool isHit);

    /// <summary>Emitido pelos botões de reação do HUD para destravar o await em ExecuteSingleEnemyTurn.</summary>
    [Signal] public delegate void ReactionWindowClosedEventHandler();

    // -----------------------------------------------------------------------
    // Estado interno — multi-inimigo
    // -----------------------------------------------------------------------

    private CombatLogic   _logic   = null!;
    private TurnState     _state   = null!;
    private TileMapLayer  _tileMap = null!;
    private CharacterBody2D _player = null!;
    private DiceRoller    _dice    = null!;

    /// <summary>Lista estável de inimigos spawnados. NÃO remover itens — marcar morte em _enemyHp.</summary>
    private List<EnemyController> _enemies = null!;

    /// <summary>HP atual por inimigo. HP=0 significa morto (filtrado em walkability e GetAttackableCells).</summary>
    private Dictionary<EnemyController, int> _enemyHp = null!;

    /// <summary>Ordem de iniciativa — encolhe quando inimigos morrem (via RemoveAtAdjustingCursor).</summary>
    private List<CombatantData> _turnOrder = null!;

    /// <summary>Índice circular na _turnOrder (quem age agora).</summary>
    private int _turnIndex;

    /// <summary>Inimigo cujo turno está sendo executado (null fora do turno de inimigo).</summary>
    private EnemyController? _currentEnemy;

    /// <summary>True enquanto o player caminha (Tween) — bloqueia novos cliques de movimento.</summary>
    private bool _isMoving;

    /// <summary>True após clicar "Atacar" e antes de escolher o alvo — clique seleciona quem atacar.</summary>
    private bool _awaitingTarget;

    // Phase 6 — modo mira estendido
    private enum TargetingMode { None, Attack, PowerfulStrike, SimpleSpell, StrongSpell, HolyHeal }
    private TargetingMode _targetingMode = TargetingMode.None;

    // Phase 6 — buffs pré-ataque (D-05)
    private int _nextAttackRollBonus;   // Determinação Humana (+2 no d20)
    private int _nextAttackDamageBonus; // Fúria Orc (+1d4 dano), acumulado antes de ExecutePlayerAttack

    // Phase 6 — Oportunista Ladino (D-08)
    private bool _opportunistUsed;

    // Phase 6 — janela reativa (D-06)
    private string _reactionChoice = "none"; // "none" | "elven_reflexes" | "stone_body"

    /// <summary>
    /// Flag que distingue fuga de derrota real ao emitir CombatEnded(false).
    /// Plan 04 lê este campo para exibir popup correto (fuga não mostra tela de derrota).
    /// </summary>
    public bool LastCombatWasFlee { get; private set; }

    // -----------------------------------------------------------------------
    // Inicialização — multi-inimigo (Plan 03, substitui stub da Plan 02)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Inicializa o combate multi-inimigo: guarda referências, monta _enemyHp,
    /// rola iniciativa individual por inimigo, cria ordem de turnos via TurnOrdering.Sort,
    /// emite signals iniciais e inicia o primeiro turno via AdvanceTurn().
    /// </summary>
    public void Initialize(TileMapLayer tileMap, CharacterBody2D player, List<EnemyController> enemies)
    {
        _tileMap  = tileMap;
        _player   = player;
        _enemies  = enemies;

        _dice  = new DiceRoller();
        _logic = new CombatLogic(_dice);

        // Desabilita movimento WASD do jogador durante combate (Pitfall 3 Phase 5)
        _player.SetPhysicsProcess(false);

        var c = GameState.Instance.Character!;
        int agiMod = RulesEngine.GetAttributeModifier(c, AttributeType.Agilidade);

        // Inicializar HP de cada inimigo
        _enemyHp = new Dictionary<EnemyController, int>();
        for (int i = 0; i < _enemies.Count; i++)
            _enemyHp[_enemies[i]] = _enemies[i].Data.MaxHp;

        // Rolar iniciativa individual: jogador 1d20+Agi, cada inimigo 1d20 (D-06)
        _turnOrder = new List<CombatantData>();
        _turnOrder.Add(new CombatantData(IsPlayer: true, InitiativeRoll: _logic.RollInitiative(agiMod), EnemyIndex: -1));
        for (int i = 0; i < _enemies.Count; i++)
            _turnOrder.Add(new CombatantData(IsPlayer: false, InitiativeRoll: _logic.RollInitiative(0), EnemyIndex: i));

        TurnOrdering.Sort(_turnOrder);
        _turnIndex = -1; // AdvanceTurn incrementa antes de usar

        // TurnState: apenas MovementBudget e fase; HP de inimigos agora em _enemyHp
        _state = new TurnState
        {
            MovementBudget = agiMod + 2, // D-05
        };

        GameState.Instance.Combat.IsInCombat = true;

        // Guard: se CurrentHp for 0 (estado não inicializado), inicializa com HP máximo
        if (GameState.Instance.Combat.CurrentHp <= 0)
            GameState.Instance.Combat.CurrentHp = RulesEngine.CalculateMaxHp(c);

        // Phase 6: resetar habilidades e flags de buff/Oportunista (D-15)
        GameState.Instance.Combat.ResetCombatAbilities();
        _opportunistUsed       = false;
        _nextAttackRollBonus   = 0;
        _nextAttackDamageBonus = 0;
        _targetingMode         = TargetingMode.None;
        _reactionChoice        = "none";
        EmitSignal(SignalName.AbilityReset);

        // Emitir estado inicial
        EmitSignal(SignalName.InitiativeRolled, _turnOrder[0].IsPlayer);
        EmitSignal(SignalName.HpChanged, GameState.Instance.Combat.CurrentHp, 0);
        for (int i = 0; i < _enemies.Count; i++)
            EmitSignal(SignalName.EnemyHpChanged, i, _enemyHp[_enemies[i]], _enemies[i].Data.MaxHp);

        // Iniciar o primeiro turno
        AdvanceTurn();
    }

    // -----------------------------------------------------------------------
    // Fluxo de turnos — AdvanceTurn circular (substitui StartEnemyTurn direto)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Avança circularmente na _turnOrder. Se IsPlayer → BeginPlayerTurn().
    /// Senão → ExecuteSingleEnemyTurn() para o inimigo correspondente.
    /// Inimigos mortos já foram removidos de _turnOrder; não há pulo necessário.
    /// </summary>
    private async void AdvanceTurn()
    {
        _turnIndex = (_turnIndex + 1) % _turnOrder.Count;
        var current = _turnOrder[_turnIndex];

        if (current.IsPlayer)
        {
            BeginPlayerTurn();
            EmitSignal(SignalName.PlayerTurnStarted);
        }
        else
        {
            _currentEnemy = _enemies[current.EnemyIndex];
            EmitSignal(SignalName.EnemyTurnStarted);
            await ExecuteSingleEnemyTurn(_currentEnemy);

            // Guard pós-await (Pitfall 1): combate pode ter terminado durante o turno
            if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;

            _currentEnemy = null;
            AdvanceTurn();
        }
    }

    // -----------------------------------------------------------------------
    // Turno do jogador — início
    // -----------------------------------------------------------------------

    private void BeginPlayerTurn()
    {
        _awaitingTarget = false;
        _state.BeginPlayerTurn();
    }

    // -----------------------------------------------------------------------
    // Input: click-to-move e modo mira (D-04, D-06, D-08)
    // -----------------------------------------------------------------------

    public override void _Input(InputEvent @event)
    {
        if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            return;
        if (_state is null) return;

        // Não processar ao clicar sobre um botão do HUD (Atacar/Fugir/etc.)
        if (GetViewport().GuiGetHoveredControl() is BaseButton) return;

        Vector2I clicked = _tileMap.LocalToMap(_tileMap.GetLocalMousePosition());

        // Modo mira estendido (Phase 6): clique escolhe o alvo conforme modo ativo
        if (_awaitingTarget)
        {
            var mode = _targetingMode;
            EndTargeting();
            _targetingMode = TargetingMode.None;
            switch (mode)
            {
                case TargetingMode.Attack:
                {
                    var target = FindAliveEnemyAtCell(clicked, requireAdjacent: true);
                    if (target != null)
                        ExecutePlayerAttack(target, 0, requireAdjacency: true);
                    break;
                }
                case TargetingMode.PowerfulStrike:
                {
                    var target = FindAliveEnemyAtCell(clicked, requireAdjacent: true);
                    if (target != null)
                    {
                        ConsumeAbility("Golpe Poderoso");
                        ExecutePlayerAttack(target,
                            AbilityResolver.ResolveMeleeDamageBonus(_dice, 3, 0),
                            requireAdjacency: true);
                    }
                    break;
                }
                case TargetingMode.HolyHeal:
                    if (clicked == GetPlayerCell())
                        ExecuteHolyHeal();
                    break;
                case TargetingMode.SimpleSpell:
                {
                    var target = FindAliveEnemyAtCell(clicked, requireAdjacent: false);
                    if (target != null)
                        PlayerCastSpell(target, simple: true);
                    break;
                }
                case TargetingMode.StrongSpell:
                {
                    var target = FindAliveEnemyAtCell(clicked, requireAdjacent: false);
                    if (target != null)
                        PlayerCastSpell(target, simple: false);
                    break;
                }
            }
            return;
        }

        // Guard de fase: ignora clicks quando não é fase de movimento
        if (!_state.CanMove)
            return;

        TryMoveTo(clicked);
    }

    /// <summary>
    /// Encontra o primeiro inimigo vivo cuja célula de grid coincide com 'cell'.
    /// Se requireAdjacent=true, exige que esteja adjacente ao player.
    /// Retorna null se nenhum inimigo válido encontrado (T-07-06: validação de alvo).
    /// </summary>
    private EnemyController? FindAliveEnemyAtCell(Vector2I cell, bool requireAdjacent)
    {
        GridCell playerGrid = ToGrid(GetPlayerCell());
        foreach (var e in _enemies)
        {
            if (_enemyHp[e] <= 0) continue; // inimigo morto — ignorar (Pitfall 4)
            if (GetEnemyCell(e) != cell) continue;
            if (requireAdjacent && !EnemyAI.IsAdjacentTo(playerGrid, ToGrid(cell))) continue;
            return e;
        }
        return null;
    }

    /// <summary>
    /// Move o jogador até qualquer tile alcançável dentro do budget restante (D-04, D-05).
    /// </summary>
    private void TryMoveTo(Vector2I target)
    {
        if (_isMoving) return;

        int remaining = _state.MovementBudget - _state.MovementUsed;
        if (remaining <= 0) return;

        GridCell playerGrid = ToGrid(GetPlayerCell());
        GridCell targetGrid = ToGrid(target);

        var path = EnemyAI.FindPath(playerGrid, targetGrid, remaining, IsWalkable);
        if (path.Count == 0) return;

        _state.MovementUsed += path.Count;
        AnimateMove(path);
    }

    private async void AnimateMove(List<GridCell> path)
    {
        _isMoving = true;
        foreach (var cell in path)
        {
            _player.GlobalPosition = _tileMap.ToGlobal(_tileMap.MapToLocal(new Vector2I(cell.X, cell.Y)));
            await ToSignal(GetTree().CreateTimer(0.12f), SceneTreeTimer.SignalName.Timeout);
        }
        _isMoving = false;

        if (_state.MovementUsed >= _state.MovementBudget)
            _state.Phase = TurnPhase.Acting;

        EmitSignal(SignalName.PlayerMoved);
    }

    // -----------------------------------------------------------------------
    // Métodos públicos para o HUD acionar via botões
    // -----------------------------------------------------------------------

    public void OnConfirmActionPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        EndPlayerTurn();
    }

    /// <summary>
    /// Botão "Atacar": entra em modo mira Attack. Requer ao menos 1 inimigo adjacente.
    /// </summary>
    public void OnAttackPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        if (!_state.CanAct || _state.HasActed) return;
        if (!IsEnemyAdjacent()) return;

        _targetingMode  = TargetingMode.Attack;
        _awaitingTarget = true;
        EmitSignal(SignalName.TargetingChanged, true);
    }

    private void EndTargeting()
    {
        if (!_awaitingTarget) return;
        _awaitingTarget = false;
        _targetingMode  = TargetingMode.None;
        EmitSignal(SignalName.TargetingChanged, false);
    }

    /// <summary>Botão "Descanso Curto": cura 1d6 HP e consome a ação do turno.</summary>
    public void OnRestShortPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        if (!_state.CanAct || _state.HasActed) return;

        int healed = _logic.RestShort();
        int maxHp  = RulesEngine.CalculateMaxHp(GameState.Instance.Character!);
        GameState.Instance.Combat.CurrentHp =
            Math.Min(GameState.Instance.Combat.CurrentHp + healed, maxHp);

        EmitSignal(SignalName.HpChanged, GameState.Instance.Combat.CurrentHp, 0);
        EmitSignal(SignalName.AttackResolved,
            _player.GlobalPosition, healed, false, false, false, true);

        _state.HasActed = true;
    }

    /// <summary>
    /// Botão "Fugir": encerra o combate sem vitória nem derrota.
    /// Phase 6: emite ReactionWindowClosed para destravar qualquer await pendente (T-06-03).
    /// </summary>
    public void OnFleePressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        LastCombatWasFlee = true;
        GameState.Instance.Combat.IsInCombat = false;
        EmitSignal(SignalName.CombatEnded, false);
        EmitSignal(SignalName.ReactionWindowClosed);
    }

    // -----------------------------------------------------------------------
    // Phase 6 — Helpers de controle de uso de habilidade
    // -----------------------------------------------------------------------

    private bool CanUseAbility(string name, int maxUses = 1)
    {
        var used = GameState.Instance.Combat.AbilityUsesRemaining;
        return !used.TryGetValue(name, out int t) || t < maxUses;
    }

    private void ConsumeAbility(string name)
    {
        var used = GameState.Instance.Combat.AbilityUsesRemaining;
        used[name] = (used.TryGetValue(name, out int t) ? t : 0) + 1;
        EmitSignal(SignalName.AbilityUsed, name);
    }

    // -----------------------------------------------------------------------
    // Phase 6 — Habilidades de classe e raça ativáveis pelo jogador
    // -----------------------------------------------------------------------

    // --- CLASS-01 Guerreiro: Golpe Poderoso ---

    public void OnPowerfulStrikePressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        if (!_state.CanAct || _state.HasActed) return;
        if (!CanUseAbility("Golpe Poderoso")) return;
        if (!IsEnemyAdjacent()) return;

        _targetingMode  = TargetingMode.PowerfulStrike;
        _awaitingTarget = true;
        EmitSignal(SignalName.TargetingChanged, true);
    }

    // --- RACE-04 Orc: Fúria Orc ---

    public void OnOrcFuryPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        if (!_state.CanAct || _state.HasActed) return;
        if (!CanUseAbility("Fúria Orc")) return;

        _nextAttackDamageBonus += AbilityResolver.ResolveMeleeDamageBonus(_dice, 0, 4);
        ConsumeAbility("Fúria Orc");
        EmitSignal(SignalName.AbilityActivated, "Fúria Orc", true);
    }

    // --- RACE-01 Humano: Determinação Humana ---

    public void OnHumanDeterminationPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        if (!_state.CanAct || _state.HasActed) return;
        if (!CanUseAbility("Determinação Humana")) return;

        _nextAttackRollBonus += 2;
        ConsumeAbility("Determinação Humana");
        EmitSignal(SignalName.AbilityActivated, "Determinação Humana", true);
    }

    // --- CLASS-03 Mago: Magia Simples / Forte ---

    public void OnSimpleSpellPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        if (!_state.CanAct || _state.HasActed) return;
        if (GameState.Instance.Combat.SimpleSpellsRemaining <= 0) return;

        _targetingMode  = TargetingMode.SimpleSpell;
        _awaitingTarget = true;
        EmitSignal(SignalName.TargetingChanged, true);
    }

    public void OnStrongSpellPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        if (!_state.CanAct || _state.HasActed) return;
        if (GameState.Instance.Combat.StrongSpellsRemaining <= 0) return;

        _targetingMode  = TargetingMode.StrongSpell;
        _awaitingTarget = true;
        EmitSignal(SignalName.TargetingChanged, true);
    }

    /// <summary>
    /// Executa magia contra o alvo selecionado: rola d20+Intelecto vs Defesa.
    /// Sem verificação de adjacência (Pitfall 4 Phase 5 — magias atingem a distância).
    /// </summary>
    private void PlayerCastSpell(EnemyController target, bool simple)
    {
        var c      = GameState.Instance.Character!;
        int intMod = RulesEngine.GetAttributeModifier(c, AttributeType.Intelecto);

        var roll = _logic.ResolveAttack(intMod, target.Data.Def, 1, _state.PlayerAdvantage, 0, 0);

        int dmg = 0;
        if (roll.IsHit)
        {
            int baseDmg = simple
                ? AbilityResolver.ResolveSimpleSpell(_dice)
                : AbilityResolver.ResolveStrongSpell(_dice);
            dmg = baseDmg * (roll.IsCrit ? 2 : 1);
        }

        if (simple)
            GameState.Instance.Combat.SimpleSpellsRemaining--;
        else
            GameState.Instance.Combat.StrongSpellsRemaining--;

        EmitSignal(SignalName.AbilityUsed, simple ? "Magia Simples" : "Magia Forte");

        if (roll.IsHit)
        {
            ApplyDamageToEnemy(target, dmg);
            EmitSignal(SignalName.AttackResolved,
                target.GlobalPosition, dmg, roll.IsCrit, false, false, false);
            if (_state.Phase is TurnPhase.Victory) return;
        }
        else
        {
            EmitSignal(SignalName.AttackResolved,
                target.GlobalPosition, 0, false, true, false, false);
        }

        _state.HasActed = true;
    }

    // --- CLASS-04 Clérigo: Cura Sagrada ---

    public void OnHolyHealPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        if (!_state.CanAct || _state.HasActed) return;
        if (!CanUseAbility("Cura Sagrada")) return;

        _targetingMode  = TargetingMode.HolyHeal;
        _awaitingTarget = true;
        EmitSignal(SignalName.TargetingChanged, true);
    }

    private void ExecuteHolyHeal()
    {
        var c    = GameState.Instance.Character!;
        int heal = AbilityResolver.ResolveHolyHeal(
            _dice, RulesEngine.GetAttributeModifier(c, AttributeType.Presenca));
        int maxHp = RulesEngine.CalculateMaxHp(c);

        GameState.Instance.Combat.CurrentHp =
            Math.Min(GameState.Instance.Combat.CurrentHp + heal, maxHp);

        EmitSignal(SignalName.HpChanged, GameState.Instance.Combat.CurrentHp, 0);
        EmitSignal(SignalName.AttackResolved,
            _player.GlobalPosition, heal, false, false, false, true);

        ConsumeAbility("Cura Sagrada");
        _state.HasActed = true;
    }

    // -----------------------------------------------------------------------
    // Vantagem/Desvantagem (DICE-02, D-14)
    // -----------------------------------------------------------------------

    public void SetAdvantage(bool isPlayer, CombatantAdvantage state)
    {
        if (isPlayer)
            _state.PlayerAdvantage = state;
        else
            _state.EnemyAdvantage = state;

        EmitSignal(SignalName.AdvantageChanged, isPlayer, (int)state);
    }

    // -----------------------------------------------------------------------
    // Ataque do jogador — com buffs, Oportunista e alvo explícito
    // -----------------------------------------------------------------------

    /// <summary>
    /// Executa o ataque do jogador contra o inimigo-alvo escolhido pelo clique.
    /// Aplica buffs acumulados (_nextAttackRollBonus, _nextAttackDamageBonus),
    /// Oportunista automático (D-08) e extraDamageBonus do Golpe Poderoso.
    /// </summary>
    private void ExecutePlayerAttack(EnemyController target, int extraDamageBonus, bool requireAdjacency)
    {
        Vector2I playerCell = GetPlayerCell();
        Vector2I enemyCell  = GetEnemyCell(target);

        if (requireAdjacency && !EnemyAI.IsAdjacentTo(ToGrid(playerCell), ToGrid(enemyCell)))
            return;

        var c = GameState.Instance.Character!;
        int atkMod = RulesEngine.GetAttributeModifier(c, AttributeType.Forca);

        // Oportunista: +4 automático no primeiro ataque se ladino age primeiro (D-08)
        int opportunistBonus = 0;
        if (c.Class?.Name == "Ladino" && !_opportunistUsed && _turnOrder[0].IsPlayer)
        {
            opportunistBonus = AbilityResolver.ResolveOpportunist();
            _opportunistUsed = true;
        }

        int damageBonus = _nextAttackDamageBonus + extraDamageBonus + opportunistBonus;
        int rollBonus   = _nextAttackRollBonus;

        var r = _logic.ResolveAttack(atkMod, target.Data.Def, 6, _state.PlayerAdvantage, rollBonus, damageBonus);

        // Zerar bônus após o ataque
        _nextAttackDamageBonus = 0;
        _nextAttackRollBonus   = 0;

        if (r.IsFumble)
        {
            // Nat1 = falha crítica = auto-dano (D-15)
            ApplyDamageToPlayer(r.Damage);
            EmitSignal(SignalName.AttackResolved,
                _player.GlobalPosition, r.Damage, false, false, true, true);

            if (_state.Phase is TurnPhase.Defeat) return;
        }
        else if (r.IsHit)
        {
            ApplyDamageToEnemy(target, r.Damage);
            EmitSignal(SignalName.AttackResolved,
                target.GlobalPosition, r.Damage, r.IsCrit, false, false, false);
            if (_state.Phase is TurnPhase.Victory) return;
        }
        else
        {
            EmitSignal(SignalName.AttackResolved,
                target.GlobalPosition, 0, false, true, false, false);
        }

        _state.HasActed = true;
    }

    private void EndPlayerTurn()
    {
        _awaitingTarget = false;
        _state.Phase = TurnPhase.EnemyTurn;
        AdvanceTurn();
    }

    // -----------------------------------------------------------------------
    // Phase 6 — Janela reativa (RACE-02 Reflexo Élfico, RACE-03 Corpo de Pedra)
    // -----------------------------------------------------------------------

    private bool CanUseReaction()
    {
        var race = GameState.Instance.Character!.Race?.Name;
        if (race == "Elfo") return CanUseAbility("Reflexo Élfico");
        if (race == "Anão") return CanUseAbility("Corpo de Pedra");
        return false;
    }

    public void OnReactionElvenReflexesPressed()
    {
        _reactionChoice = "elven_reflexes";
        EmitSignal(SignalName.ReactionWindowClosed);
    }

    public void OnReactionStoneBodyPressed()
    {
        _reactionChoice = "stone_body";
        EmitSignal(SignalName.ReactionWindowClosed);
    }

    public void OnReactionContinuePressed()
    {
        _reactionChoice = "none";
        EmitSignal(SignalName.ReactionWindowClosed);
    }

    // -----------------------------------------------------------------------
    // Turno de um inimigo — delay + movimento + ataque + janela reativa
    // -----------------------------------------------------------------------

    private async System.Threading.Tasks.Task ExecuteSingleEnemyTurn(EnemyController e)
    {
        // Delay visual antes do inimigo agir (~0.5s)
        await ToSignal(
            GetTree().CreateTimer(TurnDelay),
            SceneTreeTimer.SignalName.Timeout);

        // Guard pós-await (Pitfall 1)
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;

        // Inimigo pode ter morrido enquanto esperava (ex: dano por habilidade reativa)
        if (_enemyHp[e] <= 0) return;

        Vector2I enemyCellV2  = GetEnemyCell(e);
        Vector2I playerCellV2 = GetPlayerCell();
        GridCell enemyGrid    = ToGrid(enemyCellV2);
        GridCell playerGrid   = ToGrid(playerCellV2);

        // Mover inimigo um passo rumo ao jogador (IsWalkableForEnemy bloqueia player + outros vivos)
        GridCell next = EnemyAI.NextStep(enemyGrid, playerGrid, gc => IsWalkableForEnemy(gc, e));
        if (next.X != enemyGrid.X || next.Y != enemyGrid.Y)
        {
            e.GlobalPosition = _tileMap.ToGlobal(
                _tileMap.MapToLocal(new Vector2I(next.X, next.Y)));
            enemyGrid = next;
        }

        playerGrid = ToGrid(GetPlayerCell());

        // Atacar se adjacente ao jogador
        if (EnemyAI.IsAdjacentTo(enemyGrid, playerGrid))
        {
            var r = _logic.ResolveAttack(
                0,
                RulesEngine.CalculateDefense(GameState.Instance.Character!),
                e.Data.DamageDie,
                _state.EnemyAdvantage);

            // Janela reativa: só abre se acertou E personagem tem reação disponível
            if (r.IsHit && CanUseReaction())
            {
                EmitSignal(SignalName.ReactionWindowOpened, r.Roll, r.IsHit);
                _reactionChoice = "none";
                await ToSignal(this, SignalName.ReactionWindowClosed);

                // Guard pós-await (Pitfall 1)
                if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;

                if (_reactionChoice == "elven_reflexes")
                {
                    ConsumeAbility("Reflexo Élfico");
                    r = _logic.ResolveAttack(
                        0,
                        RulesEngine.CalculateDefense(GameState.Instance.Character!),
                        e.Data.DamageDie,
                        _state.EnemyAdvantage);
                }
                else if (_reactionChoice == "stone_body" && r.IsHit)
                {
                    ConsumeAbility("Corpo de Pedra");
                    int reduced = Math.Max(0, r.Damage - AbilityResolver.ResolveStoneBodyReduction(_dice));
                    r = r with { Damage = reduced };
                }
            }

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

            if (_state.Phase is TurnPhase.Defeat) return;
        }

        // Segundo delay antes de devolver controle
        await ToSignal(
            GetTree().CreateTimer(TurnDelay),
            SceneTreeTimer.SignalName.Timeout);

        // Guard pós-await (Pitfall 1)
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
    }

    // -----------------------------------------------------------------------
    // Aplicar dano — jogador e inimigo
    // -----------------------------------------------------------------------

    private void ApplyDamageToPlayer(int dmg)
    {
        GameState.Instance.Combat.CurrentHp =
            Math.Max(0, GameState.Instance.Combat.CurrentHp - dmg);

        EmitSignal(SignalName.HpChanged, GameState.Instance.Combat.CurrentHp, 0);

        if (GameState.Instance.Combat.CurrentHp <= 0)
        {
            LastCombatWasFlee = false;
            GameState.Instance.Combat.IsInCombat = false;
            _state.Phase = TurnPhase.Defeat;
            EmitSignal(SignalName.CombatEnded, false);
            EmitSignal(SignalName.ReactionWindowClosed); // destravar await (T-06-03)
        }
    }

    /// <summary>
    /// Aplica dano ao inimigo-alvo, emite EnemyHpChanged, verifica vitória coletiva (D-09).
    /// NÃO remove de _enemies — marca HP=0 e remove da _turnOrder (ver decisão em SUMMARY).
    /// </summary>
    private void ApplyDamageToEnemy(EnemyController target, int dmg)
    {
        _enemyHp[target] = Math.Max(0, _enemyHp[target] - dmg);
        int idx = _enemies.IndexOf(target);
        EmitSignal(SignalName.EnemyHpChanged, idx, _enemyHp[target], target.Data.MaxHp);

        if (_enemyHp[target] <= 0)
        {
            RemoveDeadEnemy(target);

            // Verificar vitória coletiva (D-09)
            if (MultiEnemyLogic.AllEnemiesDead(_enemyHp.Values))
            {
                LastCombatWasFlee = false;
                GameState.Instance.Combat.IsInCombat = false;
                _state.Phase = TurnPhase.Victory;
                EmitSignal(SignalName.CombatEnded, true);
            }
        }
    }

    /// <summary>
    /// Remove inimigo morto da _turnOrder e ajusta _turnIndex (Pitfalls 2 e 3).
    /// NÃO remove de _enemies (índices EnemyIndex permanecem válidos).
    /// QueueFree do nó acontece aqui (após atualizar estruturas).
    /// </summary>
    private void RemoveDeadEnemy(EnemyController enemy)
    {
        // Achar posição na _turnOrder pelo EnemyIndex
        int enemyListIdx = _enemies.IndexOf(enemy);
        int orderIdx = _turnOrder.FindIndex(c => !c.IsPlayer && c.EnemyIndex == enemyListIdx);

        if (orderIdx >= 0)
            _turnIndex = TurnOrdering.RemoveAtAdjustingCursor(_turnOrder, orderIdx, _turnIndex);

        // QueueFree o nó Godot após atualizar as estruturas de dados (Pitfall 3)
        enemy.QueueFree();
    }

    // -----------------------------------------------------------------------
    // Helpers de conversão de coordenadas
    // -----------------------------------------------------------------------

    private Vector2I GetPlayerCell()
    {
        Vector2 local = _tileMap.ToLocal(_player.GlobalPosition);
        return _tileMap.LocalToMap(local);
    }

    private Vector2I GetEnemyCell(EnemyController e)
    {
        Vector2 local = _tileMap.ToLocal(e.GlobalPosition);
        return _tileMap.LocalToMap(local);
    }

    private static GridCell ToGrid(Vector2I v) => new GridCell(v.X, v.Y);

    // -----------------------------------------------------------------------
    // Queries públicas para highlights (CombatScene)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Retorna o nome do inimigo pelo índice na lista _enemies.
    /// Usado pelo CombatHUD para montar a linha "[Nome] HP X/MaxX" (D-10).
    /// Retorna "Inimigo" se o índice for inválido.
    /// </summary>
    public string GetEnemyName(int index)
    {
        if (index < 0 || index >= _enemies.Count) return "Inimigo";
        return _enemies[index].Data.Name;
    }

    /// <summary>Célula atual do player (tile coords).</summary>
    public Vector2I GetPlayerCellPublic() => GetPlayerCell();

    /// <summary>Célula do inimigo por índice na lista _enemies.</summary>
    public Vector2I GetEnemyCellPublic(int index)
    {
        if (index < 0 || index >= _enemies.Count) return Vector2I.Zero;
        return GetEnemyCell(_enemies[index]);
    }

    /// <summary>
    /// Compatibilidade: retorna célula do primeiro inimigo vivo.
    /// Usado por highlights legados que esperam overload sem args.
    /// </summary>
    public Vector2I GetEnemyCellPublic()
    {
        foreach (var e in _enemies)
            if (_enemyHp[e] > 0) return GetEnemyCell(e);
        return Vector2I.Zero;
    }

    /// <summary>True se ao menos 1 inimigo vivo é adjacente ao player.</summary>
    public bool IsEnemyAdjacent()
    {
        GridCell playerGrid = ToGrid(GetPlayerCell());
        foreach (var e in _enemies)
        {
            if (_enemyHp[e] <= 0) continue;
            if (EnemyAI.IsAdjacentTo(playerGrid, ToGrid(GetEnemyCell(e)))) return true;
        }
        return false;
    }

    /// <summary>
    /// Células de todos os inimigos vivos adjacentes ao player (D-11, Pitfall 4).
    /// Filtra HP > 0 antes de checar adjacência (T-07-06).
    /// </summary>
    public List<Vector2I> GetAttackableCells()
    {
        var result = new List<Vector2I>();
        GridCell playerGrid = ToGrid(GetPlayerCell());
        foreach (var e in _enemies)
        {
            if (_enemyHp[e] <= 0) continue; // Pitfall 4: filtrar mortos
            Vector2I cell = GetEnemyCell(e);
            if (EnemyAI.IsAdjacentTo(playerGrid, ToGrid(cell)))
                result.Add(cell);
        }
        return result;
    }

    /// <summary>
    /// Tiles alcançáveis pelo player dentro do budget restante (para highlights).
    /// </summary>
    public List<Vector2I> GetReachableCells()
    {
        var result = new List<Vector2I>();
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
    /// Célula passável para o jogador: piso existente, sem parede, sem NENHUM inimigo vivo.
    /// </summary>
    private bool IsWalkable(GridCell gc)
    {
        var cell = new Vector2I(gc.X, gc.Y);
        int source = _tileMap.GetCellSourceId(cell);
        if (source == -1) return false;
        if (source == WallSourceId) return false;

        // Bloquear tiles de todos os inimigos vivos (D-08 multi-inimigo)
        foreach (var e in _enemies)
        {
            if (_enemyHp[e] <= 0) continue;
            if (cell == GetEnemyCell(e)) return false;
        }

        return true;
    }

    /// <summary>
    /// Walkability para um inimigo específico: bloqueia player + todos os outros inimigos vivos.
    /// _currentEnemy é passado via parâmetro para evitar captura de campo mutável em lambda.
    /// </summary>
    private bool IsWalkableForEnemy(GridCell gc, EnemyController movingEnemy)
    {
        var cell = new Vector2I(gc.X, gc.Y);
        int source = _tileMap.GetCellSourceId(cell);
        if (source == -1) return false;
        if (source == WallSourceId) return false;

        // Bloquear célula do jogador
        if (cell == GetPlayerCell()) return false;

        // Bloquear outros inimigos vivos (não o inimigo que está se movendo)
        foreach (var e in _enemies)
        {
            if (e == movingEnemy) continue;
            if (_enemyHp[e] <= 0) continue;
            if (cell == GetEnemyCell(e)) return false;
        }

        return true;
    }
}
