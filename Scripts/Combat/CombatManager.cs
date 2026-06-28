using Godot;
using System;
using RuptureBroken.Systems;
using RuptureBroken.Character;
using RuptureBroken.Abilities;

namespace RuptureBroken.Combat;

/// <summary>
/// Node Godot que orquestra todo o loop de combate consumindo a camada POCO do Plan 01.
/// Gerencia: iniciativa única, sequência de turnos, movimento grid-based por click,
/// ataque (com estado de vantagem/desvantagem DICE-02), turno do inimigo com IA e delay
/// não-bloqueante, descanso curto e detecção de vitória/derrota.
///
/// Phase 6: integra as 8 habilidades do sistema Guri inline — buffs pré-ataque, modo mira
/// estendido (TargetingMode), magias sem adjacência, cura sagrada, Oportunista automático
/// e janela reativa async (Reflexo Élfico / Corpo de Pedra).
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

    // Phase 6 — signals de habilidade (D-13, D-14, D-15)
    [Signal] public delegate void AbilityUsedEventHandler(string abilityName);
    [Signal] public delegate void AbilityActivatedEventHandler(string abilityName, bool buffPending);
    [Signal] public delegate void AbilityResetEventHandler();

    /// <summary>Emitido quando a janela reativa abre (Reflexo Élfico / Corpo de Pedra). payload: roll d20 do inimigo + isHit.</summary>
    [Signal] public delegate void ReactionWindowOpenedEventHandler(int enemyRoll, bool isHit);

    /// <summary>Emitido pelos botões de reação do HUD para destravar o await em StartEnemyTurn.</summary>
    [Signal] public delegate void ReactionWindowClosedEventHandler();

    // -----------------------------------------------------------------------
    // Estado interno
    // -----------------------------------------------------------------------

    private CombatLogic      _logic  = null!;
    private TurnState        _state  = null!;
    private TileMapLayer     _tileMap = null!;
    private EnemyController  _enemy  = null!;
    private CharacterBody2D  _player = null!;

    /// <summary>DiceRoller compartilhado — reusado por _logic e pelos AbilityResolver calls.</summary>
    private DiceRoller _dice = null!;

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
    // Inicialização (chamada pela WorldScene no OnCombatTriggered — Plan 04)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Stub de ponte para múltiplos inimigos (D-01). Delega ao Initialize single-enemy com _enemies[0].
    /// Body completo substituído na Plan 03 (CombatManager multi-inimigo).
    /// Guard T-07-05: lista nunca vazia (3 inimigos fixos da CombatScene).
    /// </summary>
    public void Initialize(TileMapLayer tileMap, CharacterBody2D player, System.Collections.Generic.List<EnemyController> enemies)
    {
        // Stub: usa primeiro inimigo como principal até Plan 03 substituir o body completo
        Initialize(tileMap, player, enemies.Count > 0 ? enemies[0] : null!);
    }

    /// <summary>
    /// Inicializa o combate: guarda referências, rola iniciativa única, cria TurnState
    /// e emite InitiativeRolled + HpChanged. Inicia turno do jogador ou do inimigo
    /// conforme resultado de iniciativa (D-10).
    /// Phase 6: cria _dice compartilhado, reseta habilidades e emite AbilityReset.
    /// </summary>
    public void Initialize(TileMapLayer tileMap, CharacterBody2D player, EnemyController enemy)
    {
        _tileMap = tileMap;
        _player  = player;
        _enemy   = enemy;

        // Phase 6: _dice compartilhado para reuso em AbilityResolver
        _dice  = new DiceRoller();
        _logic = new CombatLogic(_dice);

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

        // Phase 6: resetar habilidades e flags de buff/Oportunista (D-15)
        GameState.Instance.Combat.ResetCombatAbilities();
        _opportunistUsed       = false;
        _nextAttackRollBonus   = 0;
        _nextAttackDamageBonus = 0;
        _targetingMode         = TargetingMode.None;
        _reactionChoice        = "none";
        EmitSignal(SignalName.AbilityReset);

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

        // Modo mira estendido (Phase 6): clique escolhe o alvo conforme modo ativo
        if (_awaitingTarget)
        {
            var mode = _targetingMode;
            EndTargeting();
            _targetingMode = TargetingMode.None;
            switch (mode)
            {
                case TargetingMode.Attack:
                    if (clicked == GetEnemyCell() && IsEnemyAdjacent())
                        ExecutePlayerAttack(0, requireAdjacency: true);
                    break;
                case TargetingMode.PowerfulStrike:
                    if (clicked == GetEnemyCell() && IsEnemyAdjacent())
                    {
                        ConsumeAbility("Golpe Poderoso");
                        ExecutePlayerAttack(
                            AbilityResolver.ResolveMeleeDamageBonus(_dice, 3, 0),
                            requireAdjacency: true);
                    }
                    break;
                case TargetingMode.HolyHeal:
                    if (clicked == GetPlayerCell())
                        ExecuteHolyHeal();
                    break;
                case TargetingMode.SimpleSpell:
                    if (clicked == GetEnemyCell())
                        PlayerCastSpell(simple: true);
                    break;
                case TargetingMode.StrongSpell:
                    if (clicked == GetEnemyCell())
                        PlayerCastSpell(simple: false);
                    break;
            }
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
    /// Botão "Atacar": entra em modo mira Attack (D-07, D-09, COMBAT-02). Só destaca alvos atacáveis;
    /// o player então clica em quem atacar. Sem alvo adjacente → não faz nada.
    /// </summary>
    public void OnAttackPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        if (!_state.CanAct || _state.HasActed) return;
        if (!IsEnemyAdjacent()) return; // nenhum alvo no alcance

        _targetingMode = TargetingMode.Attack;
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
    /// Phase 6: emite ReactionWindowClosed para destravar qualquer await pendente (T-06-03).
    /// </summary>
    public void OnFleePressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        LastCombatWasFlee = true;
        GameState.Instance.Combat.IsInCombat = false;
        EmitSignal(SignalName.CombatEnded, false);
        EmitSignal(SignalName.ReactionWindowClosed); // destravar await se janela estiver aberta (T-06-03)
    }

    // -----------------------------------------------------------------------
    // Phase 6 — Helpers de controle de uso de habilidade (D-16)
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

    // --- CLASS-01 Guerreiro: Golpe Poderoso (D-04) ---

    /// <summary>
    /// Botão "Golpe Poderoso": entra em modo mira PowerfulStrike substituindo Atacar (1x/combate).
    /// Requer adjacência com inimigo. Aplica +3 de dano ao acertar.
    /// </summary>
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

    // --- RACE-04 Orc: Fúria Orc (D-05) ---

    /// <summary>
    /// Botão "Fúria Orc": marca buff pré-ataque +1d4 dano (1x/combate).
    /// HasActed consumido apenas no próximo ataque normal.
    /// </summary>
    public void OnOrcFuryPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        if (!_state.CanAct || _state.HasActed) return;
        if (!CanUseAbility("Fúria Orc")) return;

        _nextAttackDamageBonus += AbilityResolver.ResolveMeleeDamageBonus(_dice, 0, 4); // +1d4
        ConsumeAbility("Fúria Orc");
        EmitSignal(SignalName.AbilityActivated, "Fúria Orc", true);
    }

    // --- RACE-01 Humano: Determinação Humana (D-05) ---

    /// <summary>
    /// Botão "Determinação Humana": marca buff pré-ataque +2 no d20 (1x/descanso longo).
    /// HasActed consumido apenas no próximo ataque normal.
    /// </summary>
    public void OnHumanDeterminationPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        if (!_state.CanAct || _state.HasActed) return;
        if (!CanUseAbility("Determinação Humana")) return;

        _nextAttackRollBonus += 2; // +2 no roll d20 (não dano — Pitfall 6)
        ConsumeAbility("Determinação Humana");
        EmitSignal(SignalName.AbilityActivated, "Determinação Humana", true);
    }

    // --- CLASS-03 Mago: Magia Simples / Forte (D-04, D-09..D-12) ---

    /// <summary>
    /// Botão "Magia Simples": entra em modo mira SimpleSpell — sem verificação de adjacência (D-10).
    /// Requer SimpleSpellsRemaining > 0. Rola d20+Intelecto vs Defesa. Dano 1d6.
    /// </summary>
    public void OnSimpleSpellPressed()
    {
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
        if (!_state.CanAct || _state.HasActed) return;
        if (GameState.Instance.Combat.SimpleSpellsRemaining <= 0) return;

        _targetingMode  = TargetingMode.SimpleSpell;
        _awaitingTarget = true;
        EmitSignal(SignalName.TargetingChanged, true);
    }

    /// <summary>
    /// Botão "Magia Forte": entra em modo mira StrongSpell — sem verificação de adjacência (D-10).
    /// Requer StrongSpellsRemaining > 0. Rola d20+Intelecto vs Defesa. Dano 2d8.
    /// </summary>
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
    /// Executa magia: rola d20+Intelecto vs Defesa (D-11). Dano via AbilityResolver.
    /// Crítico nat20 dobra o dano. Fumble nat1 = miss (sem auto-dano para magia).
    /// Sem verificação de adjacência (Pitfall 4 — magias atingem a distância).
    /// </summary>
    private void PlayerCastSpell(bool simple)
    {
        var c      = GameState.Instance.Character!;
        int intMod = RulesEngine.GetAttributeModifier(c, AttributeType.Intelecto);

        // ResolveAttack com damageDie=1 — acerto/miss/crit vêm do d20+Intelecto vs Defesa;
        // dano real da magia calculado pela AbilityResolver (independente do die passado)
        var roll = _logic.ResolveAttack(intMod, _enemy.Data.Def, 1, _state.PlayerAdvantage, 0, 0);

        int dmg = 0;
        if (roll.IsHit)
        {
            int baseDmg = simple
                ? AbilityResolver.ResolveSimpleSpell(_dice)
                : AbilityResolver.ResolveStrongSpell(_dice);
            dmg = baseDmg * (roll.IsCrit ? 2 : 1);
        }

        // Decrementar contador (ResetOn.LongRest — não tocado no Initialize)
        if (simple)
            GameState.Instance.Combat.SimpleSpellsRemaining--;
        else
            GameState.Instance.Combat.StrongSpellsRemaining--;

        EmitSignal(SignalName.AbilityUsed, simple ? "Magia Simples" : "Magia Forte");

        if (roll.IsHit)
        {
            _state.EnemyCurrentHp = Math.Max(0, _state.EnemyCurrentHp - dmg);
            GameState.Instance.Combat.EnemyCurrentHp = _state.EnemyCurrentHp;

            EmitSignal(SignalName.HpChanged,
                GameState.Instance.Combat.CurrentHp,
                _state.EnemyCurrentHp);

            EmitSignal(SignalName.AttackResolved,
                _enemy.GlobalPosition, dmg, roll.IsCrit, false, false, false);
        }
        else
        {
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

    // --- CLASS-04 Clérigo: Cura Sagrada (D-07) ---

    /// <summary>
    /// Botão "Cura Sagrada": entra em modo mira HolyHeal — alvo é o próprio tile do jogador (1x/combate).
    /// </summary>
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

        EmitSignal(SignalName.HpChanged,
            GameState.Instance.Combat.CurrentHp,
            _state.EnemyCurrentHp);

        EmitSignal(SignalName.AttackResolved,
            _player.GlobalPosition, heal, false, false, false, true);

        ConsumeAbility("Cura Sagrada");
        _state.HasActed = true;
    }

    // -----------------------------------------------------------------------
    // Vantagem/Desvantagem — infra para Phase 6 (DICE-02, D-14)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Seta o estado de vantagem de um combatente, atualiza o TurnState e notifica o HUD (D-14).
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
    // Ataque do jogador — base refatorada com buffs + Oportunista (Phase 6)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Executa o ataque do jogador aplicando buffs acumulados (_nextAttackRollBonus,
    /// _nextAttackDamageBonus), Oportunista automático (D-08) e extraDamageBonus.
    /// Zera os bônus após o ataque (Pitfall 2 — nunca em BeginPlayerTurn).
    /// </summary>
    private void ExecutePlayerAttack(int extraDamageBonus, bool requireAdjacency)
    {
        Vector2I playerCell = GetPlayerCell();
        Vector2I enemyCell  = GetEnemyCell();

        // Adjacência obrigatória para ataques corpo a corpo
        if (requireAdjacency && !EnemyAI.IsAdjacentTo(ToGrid(playerCell), ToGrid(enemyCell)))
            return;

        var c = GameState.Instance.Character!;
        int atkMod = RulesEngine.GetAttributeModifier(c, AttributeType.Forca);

        // Oportunista: +4 automático no primeiro ataque do combate se ladino age primeiro (D-08)
        int opportunistBonus = 0;
        if (c.Class?.Name == "Ladino" && !_opportunistUsed && _state.PlayerGoesFirst)
        {
            opportunistBonus = AbilityResolver.ResolveOpportunist();
            _opportunistUsed = true;
        }

        int damageBonus = _nextAttackDamageBonus + extraDamageBonus + opportunistBonus;
        int rollBonus   = _nextAttackRollBonus;

        var r = _logic.ResolveAttack(atkMod, _enemy.Data.Def, 6, _state.PlayerAdvantage, rollBonus, damageBonus);

        // Zerar bônus após o ataque — Pitfall 2: nunca antes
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
    // Phase 6 — Janela reativa (D-06, RACE-02 Reflexo Élfico, RACE-03 Corpo de Pedra)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Verifica se o personagem atual pode usar uma reação (Elfo ou Anão com uso disponível).
    /// </summary>
    private bool CanUseReaction()
    {
        var race = GameState.Instance.Character!.Race?.Name;
        if (race == "Elfo") return CanUseAbility("Reflexo Élfico");
        if (race == "Anão") return CanUseAbility("Corpo de Pedra");
        return false;
    }

    // Botões de reação — HUD chama estes métodos para fechar a janela reativa

    /// <summary>RACE-02 Elfo: inimigo rerola o d20 inteiro (Questão 3 — só o d20, mesmo mod).</summary>
    public void OnReactionElvenReflexesPressed()
    {
        _reactionChoice = "elven_reflexes";
        EmitSignal(SignalName.ReactionWindowClosed);
    }

    /// <summary>RACE-03 Anão: reduz dano recebido em 1d4+1 (clampado em 0).</summary>
    public void OnReactionStoneBodyPressed()
    {
        _reactionChoice = "stone_body";
        EmitSignal(SignalName.ReactionWindowClosed);
    }

    /// <summary>Continuar sem usar reação.</summary>
    public void OnReactionContinuePressed()
    {
        _reactionChoice = "none";
        EmitSignal(SignalName.ReactionWindowClosed);
    }

    // -----------------------------------------------------------------------
    // Turno do inimigo — IA com delay não-bloqueante + janela reativa (Phase 6)
    // -----------------------------------------------------------------------

    private async void StartEnemyTurn()
    {
        // Delay visual antes do inimigo agir (~0.5s — D-11, NÃO Thread.Sleep)
        await ToSignal(
            GetTree().CreateTimer(TurnDelay),
            SceneTreeTimer.SignalName.Timeout);

        // Combate pode ter terminado enquanto aguardava (ex: fuga durante animação)
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;

        Vector2I enemyCellV2  = GetEnemyCell();
        Vector2I playerCellV2 = GetPlayerCell();
        GridCell enemyGrid    = ToGrid(enemyCellV2);
        GridCell playerGrid   = ToGrid(playerCellV2);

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
                _state.EnemyAdvantage);

            // Janela reativa: só abre se acertou E personagem tem reação disponível (Pitfall 1)
            if (r.IsHit && CanUseReaction())
            {
                EmitSignal(SignalName.ReactionWindowOpened, r.Roll, r.IsHit);
                _reactionChoice = "none";
                await ToSignal(this, SignalName.ReactionWindowClosed);

                // Guard: combate pode ter terminado durante a janela (ex: fuga)
                if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;

                if (_reactionChoice == "elven_reflexes")
                {
                    // Reflexo Élfico: inimigo rerola d20 completo (mesmo mod 0)
                    ConsumeAbility("Reflexo Élfico");
                    r = _logic.ResolveAttack(
                        0,
                        RulesEngine.CalculateDefense(GameState.Instance.Character!),
                        _enemy.Data.DamageDie,
                        _state.EnemyAdvantage);
                }
                else if (_reactionChoice == "stone_body" && r.IsHit)
                {
                    // Corpo de Pedra: reduz dano em 1d4+1, clamp mínimo 0 (Pitfall 7)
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
            EmitSignal(SignalName.ReactionWindowClosed); // destravar await se janela estiver aberta (T-06-03)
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
    /// Walkability para o inimigo: bloqueia a célula do jogador (sem sobreposição).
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
