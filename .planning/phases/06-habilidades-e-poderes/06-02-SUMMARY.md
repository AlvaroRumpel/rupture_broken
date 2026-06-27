---
phase: 06-habilidades-e-poderes
plan: "02"
subsystem: combat-abilities-integration
tags: [combat, abilities, async, reactive-window, targeting-mode, inline-integration]
dependency_graph:
  requires:
    - Scripts/Abilities/AbilityResolver.cs (Plan 01)
    - Scripts/Combat/CombatLogic.cs (overload rollBonus/damageBonus — Plan 01)
    - Scripts/Systems/CombatState.cs (ResetCombatAbilities — Plan 01)
    - Scripts/Combat/CombatManager.cs (base Phase 5)
    - Scripts/Combat/CombatSignals.cs (base Phase 5)
  provides:
    - Scripts/Combat/CombatManager.cs (8 habilidades integradas inline)
    - Scripts/Combat/CombatSignals.cs (constantes de signals de habilidade + janela reativa)
    - CombatManager.OnPowerfulStrikePressed / OnOrcFuryPressed / OnHumanDeterminationPressed
    - CombatManager.OnSimpleSpellPressed / OnStrongSpellPressed / OnHolyHealPressed
    - CombatManager.OnReactionElvenReflexesPressed / OnReactionStoneBodyPressed / OnReactionContinuePressed
    - CombatManager.ReactionWindowOpened signal (para Plan 03 CombatHUD consumir)
  affects:
    - Scripts/UI/CombatHUD.cs (Plan 03 — consome novos signals e chama OnXPressed)
tech_stack:
  added: []
  patterns:
    - TargetingMode enum para modo mira estendido (Attack/PowerfulStrike/SimpleSpell/StrongSpell/HolyHeal)
    - Buff pré-ataque com campos internos (_nextAttackRollBonus/_nextAttackDamageBonus)
    - Janela reativa async com await ToSignal(this, SignalName.ReactionWindowClosed)
    - Guard anti-async-pendente: OnFleePressed + ApplyDamageToPlayer emitem ReactionWindowClosed
    - AbilityResolver chamado inline no CombatManager (sem AbilityManager separado — decisão de discretion)
key_files:
  created: []
  modified:
    - Scripts/Combat/CombatManager.cs
    - Scripts/Combat/CombatSignals.cs
decisions:
  - "Lógica inline no CombatManager (sem AbilityManager separado) — 8 habilidades dependem de _awaitingTarget, _state, _enemy, _player; indireção sem benefício real neste escopo"
  - "TargetingMode enum substituiu bool _awaitingTarget puro — mantém _awaitingTarget como flag de UI, TargetingMode distingue qual habilidade está em modo mira"
  - "Janela reativa abre apenas se r.IsHit && CanUseReaction() — Pitfall 1: sem hit não há sentido em reagir"
  - "Reflexo Elfico rerola d20 completo (attackMod=0, mesmo mod do inimigo) — Questão Aberta 3 do RESEARCH"
  - "PlayerAttack() refatorado para ExecutePlayerAttack(extraDamageBonus, requireAdjacency) — unifica caminho de ataque normal e Golpe Poderoso"
  - "Buffs zerados em ExecutePlayerAttack (Pitfall 2 — nunca em BeginPlayerTurn)"
  - "Oportunista: condição _state.PlayerGoesFirst em vez de flag de primeiro turno separada — PlayerGoesFirst persiste durante todo o combate e é verdadeiro apenas na condicao correta (D-08)"
metrics:
  duration: "~25 minutos"
  completed: "2026-06-27"
  tasks_completed: 2
  tasks_total: 2
  files_created: 0
  files_modified: 2
---

# Phase 6 Plan 02: CombatManager Ability Integration Summary

**One-liner:** Integração inline das 8 habilidades Guri no CombatManager — TargetingMode enum, buffs pré-ataque, magias sem adjacência, Oportunista automático, janela reativa async para Reflexo Élfico/Corpo de Pedra.

## Objetivo Cumprido

Todas as 8 habilidades do sistema Guri agora têm caminho de ativação funcional no CombatManager:

| Habilidade | Tipo | Implementação |
|------------|------|---------------|
| Golpe Poderoso (Guerreiro) | Modo mira (+3 dano) | OnPowerfulStrikePressed → TargetingMode.PowerfulStrike |
| Oportunista (Ladino) | Automático | ExecutePlayerAttack detecta Ladino + !_opportunistUsed + PlayerGoesFirst |
| Magia Simples (Mago) | Modo mira sem adjacência | OnSimpleSpellPressed → PlayerCastSpell(simple: true) |
| Magia Forte (Mago) | Modo mira sem adjacência | OnStrongSpellPressed → PlayerCastSpell(simple: false) |
| Cura Sagrada (Clérigo) | Modo mira próprio tile | OnHolyHealPressed → ExecuteHolyHeal |
| Determinação Humana | Buff pré-ataque (+2 roll) | OnHumanDeterminationPressed → _nextAttackRollBonus += 2 |
| Fúria Orc | Buff pré-ataque (+1d4 dano) | OnOrcFuryPressed → _nextAttackDamageBonus += Roll(4) |
| Reflexo Élfico | Reativo async | ReactionWindowOpened → await → rerola d20 inimigo |
| Corpo de Pedra | Reativo async | ReactionWindowOpened → await → reduz dano 1d4+1 |

## Tasks Executadas

### Task 1: Signals + estado interno + modo mira estendido + buffs + Oportunista + Cura

**Commit:** `7f1c027`

**CombatSignals.cs** — 5 novas constantes adicionadas após CombatEnded:
- `AbilityUsed`, `AbilityActivated`, `AbilityReset`
- `ReactionWindowOpened`, `ReactionWindowClosed`

**CombatManager.cs** — novos signals delegados:
- `AbilityUsedEventHandler(string)`, `AbilityActivatedEventHandler(string, bool)`, `AbilityResetEventHandler()`
- `ReactionWindowOpenedEventHandler(int, bool)`, `ReactionWindowClosedEventHandler()`

**Novos campos de estado:**
- `_dice` (DiceRoller compartilhado), `_nextAttackRollBonus`, `_nextAttackDamageBonus`, `_opportunistUsed`
- `enum TargetingMode { None, Attack, PowerfulStrike, SimpleSpell, StrongSpell, HolyHeal }`
- `_targetingMode`, `_reactionChoice`

**Initialize:** cria `_dice` antes de `new CombatLogic(_dice)`, chama `ResetCombatAbilities()`, zera flags, emite `AbilityReset`.

**Helpers `CanUseAbility` / `ConsumeAbility`** — controle de usos via `CombatState.AbilityUsesRemaining`.

**Buffs pré-ataque:** `OnOrcFuryPressed` (+1d4), `OnHumanDeterminationPressed` (+2 roll).

**Golpe Poderoso:** `OnPowerfulStrikePressed` → `TargetingMode.PowerfulStrike` → `ExecutePlayerAttack(+3, adjacencia)`.

**Cura Sagrada:** `OnHolyHealPressed` → `TargetingMode.HolyHeal` → `ExecuteHolyHeal` (1d6+Presença, clamp maxHp).

**`ExecutePlayerAttack` (refatora PlayerAttack):** aplica `rollBonus` + `damageBonus` + `opportunistBonus`, zera bônus após o ataque, passa overload 6-param de CombatLogic.

### Task 2: Magias (modo mira sem adjacência) + janela reativa

**Commit:** incluído em `7f1c027` (mesmo commit — alterações nos mesmos arquivos)

**Magias:** `OnSimpleSpellPressed` / `OnStrongSpellPressed` → `TargetingMode.Simple/StrongSpell`. `PlayerCastSpell(bool simple)` rola d20+Intelecto vs Defesa; dano via `AbilityResolver.Resolve{Simple,Strong}Spell`; crítico dobra; decrementa `Simple/StrongSpellsRemaining`; emite `AbilityUsed`.

**Janela reativa em `StartEnemyTurn`:** após `r = _logic.ResolveAttack(...)`, se `r.IsHit && CanUseReaction()`:
1. `EmitSignal(ReactionWindowOpened, r.Roll, r.IsHit)`
2. `await ToSignal(this, SignalName.ReactionWindowClosed)`
3. Guard de fase (fuga durante janela)
4. `elven_reflexes` → rerola ataque inimigo completo
5. `stone_body` → `r = r with { Damage = Math.Max(0, r.Damage - ResolveStoneBodyReduction) }`

**Botões de reação:** `OnReactionElvenReflexesPressed`, `OnReactionStoneBodyPressed`, `OnReactionContinuePressed` — emitem `ReactionWindowClosed` destravando o await.

**Guards anti-async-pendente (T-06-03):** `OnFleePressed` e o ramo de derrota em `ApplyDamageToPlayer` emitem `ReactionWindowClosed`.

## Verificação Final

```
Godot headless --quit: BUILD_OK (sem erros de compilação)
Todas 22 checagens de acceptance criteria: PASS
Magias não checam IsEnemyAdjacent (casos SimpleSpell/StrongSpell em switch)
```

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 1 - Refactor] Task 1 e Task 2 implementadas em commit único**
- **Found during:** Task 2 — ambas as tasks modificam exclusivamente CombatSignals.cs e CombatManager.cs
- **Issue:** O plano descreve 2 tasks separadas, mas as mudanças são contíguas nos mesmos arquivos (Task 2 adiciona métodos na mesma classe e extends o switch do Task 1)
- **Fix:** Implementação sequencial correta; commit único com mensagem detalhada cobrindo ambas as tasks
- **Files modified:** `Scripts/Combat/CombatSignals.cs`, `Scripts/Combat/CombatManager.cs`
- **Commit:** `7f1c027`

**2. [Rule 2 - Missing guard] Guard de fase após await ToSignal em StartEnemyTurn**
- **Found during:** Task 2 — threat model T-06-03
- **Issue:** Após `await ToSignal(this, SignalName.ReactionWindowClosed)`, o combate pode estar em Defeat/Victory (fuga ou derrota durante janela)
- **Fix:** `if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;` imediatamente após o await (já indicado no plano como Pitfall 1 guard, implementado conforme)
- **Commit:** `7f1c027`

## Known Stubs

Nenhum. Todos os métodos OnXPressed executam lógica real via AbilityResolver. Os signals emitidos aguardam Plan 03 (CombatHUD) para serem consumidos na UI — mas os caminhos de execução do CombatManager são completos.

## Threat Flags

Nenhuma nova superfície — lógica local single-player. T-06-03 (DoS por janela pendente) e T-06-05 (uso fora do turno) mitigados conforme threat model do plano:
- T-06-03: `OnFleePressed` + ramo derrota de `ApplyDamageToPlayer` emitem `ReactionWindowClosed`
- T-06-05: cada `OnXPressed` verifica `_state.Phase`, `_state.CanAct`, `_state.HasActed` e `CanUseAbility`

## Self-Check: PASSED

- [x] `Scripts/Combat/CombatManager.cs` contém `OnPowerfulStrikePressed`
- [x] `Scripts/Combat/CombatManager.cs` contém `OnOrcFuryPressed`
- [x] `Scripts/Combat/CombatManager.cs` contém `OnHumanDeterminationPressed`
- [x] `Scripts/Combat/CombatManager.cs` contém `OnHolyHealPressed`
- [x] `Scripts/Combat/CombatManager.cs` contém `OnSimpleSpellPressed`
- [x] `Scripts/Combat/CombatManager.cs` contém `OnStrongSpellPressed`
- [x] `Scripts/Combat/CombatManager.cs` contém `PlayerCastSpell`
- [x] `Scripts/Combat/CombatManager.cs` contém `enum TargetingMode`
- [x] `Scripts/Combat/CombatManager.cs` contém `_nextAttackRollBonus`
- [x] `Scripts/Combat/CombatManager.cs` contém `_opportunistUsed`
- [x] `Scripts/Combat/CombatManager.cs` contém `ResetCombatAbilities`
- [x] `Scripts/Combat/CombatManager.cs` contém `AbilityResolver.ResolveOpportunist`
- [x] `Scripts/Combat/CombatManager.cs` contém `AbilityResolver.ResolveSimpleSpell`
- [x] `Scripts/Combat/CombatManager.cs` contém `AbilityResolver.ResolveStrongSpell`
- [x] `Scripts/Combat/CombatManager.cs` contém `AbilityResolver.ResolveStoneBodyReduction`
- [x] `Scripts/Combat/CombatManager.cs` contém `ReactionWindowOpened`
- [x] `Scripts/Combat/CombatManager.cs` contém `await ToSignal(this, SignalName.ReactionWindowClosed)`
- [x] `Scripts/Combat/CombatManager.cs` contém `OnReactionElvenReflexesPressed`
- [x] `Scripts/Combat/CombatManager.cs` contém `OnReactionStoneBodyPressed`
- [x] `Scripts/Combat/CombatManager.cs` contém `OnReactionContinuePressed`
- [x] `Scripts/Combat/CombatSignals.cs` contém `ReactionWindowOpened`
- [x] `Scripts/Combat/CombatSignals.cs` contém `AbilityActivated`
- [x] Commit `7f1c027` existe
- [x] Godot headless build: BUILD_OK
