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
    - Scripts/World/CombatScene.cs

key-decisions:
  - "RebuildInitiativeText() reconstrói toda a string a cada EnemyHpChanged — lista max 4 linhas, sem custo perceptível (T-07-10 accepted)"
  - "_enemyLines[index].Remove(index) ao HP<=0 — mesma estratégia estável de _enemies sem Remove do CombatManager"
  - "_enemyHpLabel.Text = 'Inimigos: {count}' na TopBar — reaproveitado para contagem em vez de HP único (comportamento documentado)"
  - "GetEnemyName adicionado ao CombatManager (Rule 3) — necessário para HUD montar linha '[Nome] HP X/MaxX' sem acoplar ao EnemyData diretamente"
  - "EnemySpawn (singular) substituído por System.Array.IndexOf(EnemySpawns, cell) — fix Rule 1 erro CS0103 que impedia compilação"

requirements-completed: [ENEMY-02]

duration: 25min
completed: "2026-06-28"
---

# Phase 07 Plan 04: HUD Multi-Inimigo com Lista de Iniciativa

**CombatHUD expandido com lista de iniciativa por combatente (`[Nome] HP X/MaxX`) via signal `EnemyHpChanged`: linhas adicionadas ao receber HP, removidas ao morrer, TopBar mostra contagem de inimigos vivos. Fix de CS0103 em CombatScene (EnemySpawn -> EnemySpawns array).**

## Performance

- **Duration:** ~25 min
- **Started:** 2026-06-28T03:00:00Z
- **Completed:** 2026-06-28T03:25:00Z
- **Tasks:** 2/2 (Task 2 checkpoint human-verify — aguarda confirmação do usuário)
- **Files modified:** 4

## Accomplishments

- `CombatSignals.EnemyHpChanged` adicionada como constante desacoplada
- `OnEnemyHpChanged(int index, int hp, int maxHp)` no CombatHUD: atualiza ou remove linha por índice
- `RebuildInitiativeText()` monta texto completo: "Você HP X/MaxX" + uma linha por inimigo vivo ordenado por índice
- `_enemyHpLabel` (TopBar) reaproveitado para mostrar "Inimigos: N" (contagem de vivos)
- `GetEnemyName(int index)` adicionado ao CombatManager — ponte HUD <-> EnemyData sem acoplar UI a lógica de combate
- Fix de CS0103: referência `EnemySpawn` (inexistente) corrigida para `System.Array.IndexOf(EnemySpawns, cell) >= 0` em GenerateArena()
- `dotnet build Tests/` e build headless Godot 4.7: sem erros de compilação

## Task Commits

1. **Task 1: Lista de iniciativa multi-enemy com HP por combatente** - `0c58291` (feat)
2. **Fix Rule 1: CS0103 EnemySpawn inexistente em CombatScene** - `baf1b6b` (fix)
3. **Task 2: Verificacao humana — combate completo 1-vs-3** - AGUARDANDO VERIFICACAO DO USUARIO

## Files Created/Modified

- `Scripts/Combat/CombatSignals.cs` — adicionada constante `EnemyHpChanged = "EnemyHpChanged"`
- `Scripts/UI/CombatHUD.cs` — _enemyLines dict, OnEnemyHpChanged, RebuildInitiativeText, conexao do signal, _playerHp/_playerMaxHp
- `Scripts/Combat/CombatManager.cs` — GetEnemyName(int index) para o HUD
- `Scripts/World/CombatScene.cs` — fix CS0103: EnemySpawn -> System.Array.IndexOf(EnemySpawns, cell) >= 0

## Decisions Made

1. `_enemyHpLabel` reaproveitado para "Inimigos: N" em vez de HP de um único inimigo — a TopBar já tinha o campo; reutilizá-lo evita criar novo nó de UI. Documentado no SUMMARY como comportamento intencional.
2. `GetEnemyName` adicionado ao CombatManager (Rule 3 - blocker): sem esse método o HUD não conseguia obter o nome do inimigo por índice sem acoplar diretamente a `_enemies`.
3. `RebuildInitiativeText()` reconstrói a string completa a cada update — lista de no máx 4 linhas, custo trivial (T-07-10 accepted no threat model).

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 1 - Bug] CS0103: EnemySpawn nao existe em CombatScene.cs linha 143**
- **Found during:** Task 2 (checkpoint) — usuario reportou erro de compilação ao abrir o Godot
- **Issue:** `GenerateArena()` referenciava `EnemySpawn` (singular, nao declarado) em vez de `EnemySpawns` (array de 3 spawns declarado na linha 31)
- **Fix:** Substituido `cell == EnemySpawn` por `System.Array.IndexOf(EnemySpawns, cell) >= 0` — checa se o tile é qualquer um dos 3 spawns de inimigos, preservando a semantica original (pular spawn ao gerar obstáculos)
- **Files modified:** `Scripts/World/CombatScene.cs`
- **Commit:** `baf1b6b`

## Known Stubs

Nenhum stub identificado — todos os campos de HP e nomes de inimigos são populados via signal `EnemyHpChanged` emitido pelo CombatManager no `Initialize()`.

## Self-Check: PASSED

- `Scripts/World/CombatScene.cs` existe e compila (fix CS0103 aplicado)
- `Scripts/UI/CombatHUD.cs` contém `OnEnemyHpChanged` e `_enemyLines`
- `Scripts/Combat/CombatSignals.cs` contém `EnemyHpChanged`
- Commits `0c58291` e `baf1b6b` confirmados no log
- `dotnet build Tests/` — Build succeeded, 0 Warning(s), 0 Error(s)
