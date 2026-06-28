---
phase: 07-inimigos-e-ai
plan: 04
subsystem: ui
tags: [combat-hud, initiative-list, multi-enemy, enemy-hp, signals, godot-csharp]

requires:
  - phase: 07-inimigos-e-ai
    plan: 03
    provides: [CombatManager multi-inimigo, EnemyHpChanged signal, GetEnemyName]

provides:
  - CombatHUD com lista de iniciativa por combatente com HP atual/máximo (D-10)
  - Handler OnEnemyHpChanged remove linha de inimigo morto da lista
  - _enemyHpLabel mostra contagem de inimigos vivos
  - GetEnemyName(int index) no CombatManager para nome por índice

affects: [Phase 08 — demo jogável consome HUD multi-enemy como base visual do combate]

tech-stack:
  added: []
  patterns: [signal-driven-ui-update, dictionary-keyed-by-enemy-index, stable-list-filter-dead]

key-files:
  created: []
  modified:
    - Scripts/Combat/CombatSignals.cs
    - Scripts/UI/CombatHUD.cs
    - Scripts/Combat/CombatManager.cs

key-decisions:
  - "RebuildInitiativeText() reconstrói toda a string a cada EnemyHpChanged — lista max 4 linhas, sem custo perceptível (T-07-10 accepted)"
  - "_enemyLines[index].Remove(index) ao HP<=0 — mesma estratégia estável de _enemies sem Remove do CombatManager"
  - "_enemyHpLabel.Text = 'Inimigos: {count}' na TopBar — reaproveitado para contagem em vez de HP único (comportamento documentado)"
  - "GetEnemyName adicionado ao CombatManager (Rule 3) — necessário para HUD montar linha '[Nome] HP X/MaxX' sem acoplar ao EnemyData diretamente"

requirements-completed: [ENEMY-02]

duration: 20min
completed: "2026-06-28"
---

# Phase 07 Plan 04: HUD Multi-Inimigo com Lista de Iniciativa

**CombatHUD expandido com lista de iniciativa por combatente (`[Nome] HP X/MaxX`) via signal `EnemyHpChanged`: linhas adicionadas ao receber HP, removidas ao morrer, TopBar mostra contagem de inimigos vivos.**

## Performance

- **Duration:** ~20 min
- **Started:** 2026-06-28T03:00:00Z
- **Completed:** 2026-06-28T03:20:00Z
- **Tasks:** 1/2 (Task 2 é checkpoint humano — pendente verificação)
- **Files modified:** 3

## Accomplishments

- `CombatSignals.EnemyHpChanged` adicionada como constante desacoplada
- `OnEnemyHpChanged(int index, int hp, int maxHp)` no CombatHUD: atualiza ou remove linha por índice
- `RebuildInitiativeText()` monta texto completo: "Você HP X/MaxX" + uma linha por inimigo vivo ordenado por índice
- `_enemyHpLabel` (TopBar) reaproveitado para mostrar "Inimigos: N" (contagem de vivos)
- `GetEnemyName(int index)` adicionado ao CombatManager — ponte HUD ↔ EnemyData sem acoplar UI a lógica de combate
- Build headless Godot 4.7: sem erros de compilação

## Task Commits

1. **Task 1: Lista de iniciativa multi-enemy com HP por combatente** - `0c58291` (feat)
2. **Task 2: Verificação humana — combate completo 1-vs-3** - PENDENTE (checkpoint)

## Files Created/Modified

- `Scripts/Combat/CombatSignals.cs` — adicionada constante `EnemyHpChanged = "EnemyHpChanged"`
- `Scripts/UI/CombatHUD.cs` — _enemyLines dict, OnEnemyHpChanged, RebuildInitiativeText, conexão do signal, _playerHp/_playerMaxHp
- `Scripts/Combat/CombatManager.cs` — GetEnemyName(int index) para o HUD

## Decisions Made

1. `_enemyHpLabel` reaproveitado para "Inimigos: N" em vez de HP de um único inimigo — a TopBar já tinha o campo; reutilizá-lo evita criar novo nó de UI. Documentado no SUMMARY como comportamento intencional.
2. `GetEnemyName` adicionado ao CombatManager (Rule 3 - blocker): sem esse método o HUD não conseguia obter o nome do inimigo por índice sem acoplar diretamente a `_enemies`.
3. `RebuildInitiativeText()` reconstrói a string completa a cada update — lista de no máx 4 linhas, custo trivial (T-07-10 accepted no threat model).

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 3 - Blocker] GetEnemyName ausente no CombatManager**
- **Found during:** Task 1 (implementação de OnEnemyHpChanged)
- **Issue:** O plano especificava `_combatManager.Call("GetEnemyName", index)` mas o método não existia no CombatManager após Plan 03.
- **Fix:** Adicionado `public string GetEnemyName(int index)` que retorna `_enemies[index].Data.Name` com guard de índice inválido.
- **Files modified:** Scripts/Combat/CombatManager.cs
- **Verification:** Build headless sem erros; grep confirma método presente.
- **Committed in:** `0c58291` (Task 1)

---

**Total deviations:** 1 auto-fixed (1 blocking)
**Impact on plan:** Fix necessário para compilação; sem escopo adicional.

## Issues Encountered

Nenhum além da ausência de `GetEnemyName` (tratado como Rule 3 acima).

## User Setup Required

Nenhum — verificação humana descrita no checkpoint Task 2.

## Next Phase Readiness

- HUD multi-enemy pronto para fase 8 (demo jogável)
- Verificação humana (Task 2) pendente: combate 1-vs-3 no editor Godot

## Known Stubs

Nenhum — todos os dados são reais (EnemyData.Name vem de EnemyData.ForTier).

## Threat Flags

Nenhum — sem novos endpoints de rede, autenticação ou schema changes. HP de inimigo visível ao jogador por design (T-07-09 accepted).

## Self-Check: PASSED

- [x] `Scripts/Combat/CombatSignals.cs` contém `EnemyHpChanged = "EnemyHpChanged"`
- [x] `Scripts/UI/CombatHUD.cs` contém `OnEnemyHpChanged`
- [x] `Scripts/UI/CombatHUD.cs` contém `Callable.From<int, int, int>`
- [x] `Scripts/UI/CombatHUD.cs` contém `HP ` com `/` (linha Nome HP X/MaxX)
- [x] `Scripts/UI/CombatHUD.cs` contém `_enemyLines.Remove`
- [x] `Scripts/Combat/CombatManager.cs` contém `GetEnemyName`
- [x] Commit `0c58291` existe (Task 1)
- [x] Build headless: sem erros
