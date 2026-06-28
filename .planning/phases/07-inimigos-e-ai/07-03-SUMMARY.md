---
phase: 07-inimigos-e-ai
plan: 03
subsystem: combat-engine
tags: [enemy, multi-enemy, initiative, turn-order, combat-manager, tdd, xunit]
dependency_graph:
  requires: [07-01 — CombatantData + TurnOrdering, 07-02 — EnemyController.Tier + spawn 3 inimigos]
  provides: [CombatManager multi-inimigo, MultiEnemyLogic.AllEnemiesDead, MultiEnemyTests]
  affects: [Plan 04 — HUD multi-inimigo consome EnemyHpChanged e GetEnemyCellPublic(int)]
tech_stack:
  added: []
  patterns: [lista-estavel-com-hp-zero, cursor-circular-com-ajuste, async-com-guard-pos-await, alvo-explícito-por-clique]
key_files:
  created:
    - Tests/Combat/MultiEnemyTests.cs
  modified:
    - Scripts/Combat/CombatantData.cs
    - Scripts/Combat/CombatManager.cs
decisions:
  - "_enemies lista estavel (sem Remove): mortos marcados com HP=0 e filtrados em toda iteracao — evita reindexacao de EnemyIndex em _turnOrder"
  - "AdvanceTurn() substitui StartEnemyTurn(): incremento circular com modulo, chama ExecuteSingleEnemyTurn() async Task e aguarda antes de avancar"
  - "FindAliveEnemyAtCell() valida alvo antes de atacar: HP>0 + celula coincide + adjacencia (T-07-06)"
  - "IsWalkableForEnemy recebe EnemyController como parametro (nao captura _currentEnemy de campo) — evita captura mutavel em lambda"
  - "GetEnemyCellPublic() sem args mantido para compat de CombatScene legada (highlights)"
  - "HpChanged mantem assinatura (int playerHp, int enemyHp) — Pitfall 5; novo EnemyHpChanged(int idx, int hp, int maxHp) para HUD multi-inimigo"
metrics:
  duration_minutes: 25
  completed_date: "2026-06-28"
  tasks_completed: 2
  tasks_total: 2
  files_created: 1
  files_modified: 2
---

# Phase 07 Plan 03: CombatManager Multi-Inimigo

**One-liner:** Refatoração 1-vs-1 → 1-vs-3 no CombatManager: iniciativa individual por inimigo via TurnOrdering.Sort, turno circular com AdvanceTurn(), remoção de mortos sem desalinhar cursor, vitória coletiva via AllEnemiesDead, ataque ao alvo clicado; 8 novos testes xUnit, suíte 147/147 verde.

## Tasks Completed

| Task | Name | Commit | Files |
|------|------|--------|-------|
| 1 | MultiEnemyLogic.AllEnemiesDead + MultiEnemyTests | `8e3e6d0` | Scripts/Combat/CombatantData.cs, Tests/Combat/MultiEnemyTests.cs |
| 2 | Refatorar CombatManager para List\<EnemyController\> | `63c9ada` | Scripts/Combat/CombatManager.cs |

## Decisions Made

1. **Lista estável `_enemies` (sem `Remove`)**: HP=0 marca morte; inimigos mortos são filtrados em toda iteração (`_enemyHp[e] <= 0`). Apenas `_turnOrder` encolhe via `RemoveAtAdjustingCursor`. Isso evita o problema de reindexação — `EnemyIndex` em `CombatantData` continua válido para mapear de volta ao inimigo.

2. **`AdvanceTurn()` circular async void**: incrementa `_turnIndex % _turnOrder.Count`, detecta se é jogador ou inimigo, aguarda `ExecuteSingleEnemyTurn()` (que é `async Task`). Guard de fase após cada `await` (Pitfall 1).

3. **`FindAliveEnemyAtCell()`** para resolução de alvo por clique (T-07-06): percorre `_enemies`, filtra mortos (`HP > 0`), verifica célula e adjacência antes de atacar. Cliques inválidos = no-op.

4. **`IsWalkableForEnemy` com parâmetro explícito**: recebe `EnemyController movingEnemy` em vez de capturar `_currentEnemy` do campo — evita race condition em closure async.

5. **Overload de compatibilidade `GetEnemyCellPublic()`** sem args: retorna célula do primeiro inimigo vivo. `CombatScene` legada chama este overload para highlights; `GetEnemyCellPublic(int index)` é o novo acesso por índice.

6. **`HpChanged(int, int)` inalterado** (Pitfall 5): segundo parâmetro agora emitido como 0 quando irrelevante. Novo signal `EnemyHpChanged(int enemyIndex, int hp, int maxHp)` para Plan 04 atualizar HP por inimigo no HUD.

## Verification

```
dotnet test Tests/ --filter "FullyQualifiedName~MultiEnemyTests"  → 8/8 passed
dotnet test Tests/                                                 → 147/147 passed
Build headless Godot                                               → NO_BUILD_ERRORS
HpChanged assinatura                                               → (int playerHp, int enemyHp) — inalterada
```

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 2 - Segurança] IsWalkableForEnemy recebe inimigo como parâmetro em vez de capturar campo**
- **Found during:** Task 2
- **Issue:** O plano sugeriu `e != _currentEnemy` capturando o campo. Em lambda async isso pode ler campo já nulo após `await`. Passando `movingEnemy` explicitamente elimina dependência de estado mutável em closure.
- **Fix:** `IsWalkableForEnemy(GridCell gc, EnemyController movingEnemy)` com chamada `gc => IsWalkableForEnemy(gc, e)` na chamada de `EnemyAI.NextStep`.
- **Files modified:** Scripts/Combat/CombatManager.cs
- **Commit:** `63c9ada`

**2. [Rule 2 - Correção] Guard adicional em ExecuteSingleEnemyTurn para inimigo com HP=0**
- **Found during:** Task 2
- **Issue:** Entre o incremento de turno e o delay inicial, outro inimigo poderia ter morrido ou o combate terminado. Guard `if (_enemyHp[e] <= 0) return;` logo após o primeiro await previne ação de inimigo morto.
- **Fix:** Guard adicionado após o primeiro `await ToSignal(timer)`.
- **Files modified:** Scripts/Combat/CombatManager.cs
- **Commit:** `63c9ada`

## Known Stubs

Nenhum — CombatManager multi-inimigo completamente implementado. O stub da Plan 02 foi substituído pelo body real.

## Threat Flags

Nenhum — sem novos endpoints de rede, autenticação, acesso a arquivos ou schema changes além do escopo planejado.

## Self-Check: PASSED

- [x] `Scripts/Combat/CombatantData.cs` contém `MultiEnemyLogic.AllEnemiesDead`
- [x] `Tests/Combat/MultiEnemyTests.cs` contém `Initiative_PlayerWinsTie` e `AllEnemiesDead_OneAlive_False`
- [x] `Scripts/Combat/CombatManager.cs` contém `List<EnemyController> _enemies`
- [x] `Scripts/Combat/CombatManager.cs` contém `Dictionary<EnemyController, int> _enemyHp`
- [x] `Scripts/Combat/CombatManager.cs` contém `EnemyHpChangedEventHandler`
- [x] `Scripts/Combat/CombatManager.cs` contém `TurnOrdering.Sort`
- [x] `Scripts/Combat/CombatManager.cs` contém `AllEnemiesDead`
- [x] `Scripts/Combat/CombatManager.cs` contém `public void Initialize(` com `List<EnemyController>`
- [x] `HpChangedEventHandler` mantém `(int playerHp, int enemyHp)` — sem 3 params
- [x] Commit `8e3e6d0` existe (Task 1)
- [x] Commit `63c9ada` existe (Task 2)
- [x] 147/147 testes passando
- [x] Build headless: NO_BUILD_ERRORS
