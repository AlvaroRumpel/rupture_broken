---
phase: 05-sistema-de-combate
plan: "01"
subsystem: combat-logic
tags: [tdd, combat, poco, rules-engine, enemy-ai]
dependency_graph:
  requires:
    - Scripts/Systems/DiceRoller.cs
    - Scripts/Systems/RulesEngine.cs
    - Scripts/Systems/CombatState.cs
    - Scripts/Character/CharacterData.cs
  provides:
    - Scripts/Combat/CombatLogic.cs
    - Scripts/Combat/TurnState.cs
    - Scripts/Combat/EnemyAI.cs
    - Scripts/Combat/CombatSignals.cs
  affects:
    - Plans 02, 03, 04 (consomem CombatLogic, TurnState, EnemyAI, CombatSignals)
tech_stack:
  added: []
  patterns:
    - TDD red-green (xUnit, DiceRoller seed determinístico)
    - POCO puro sem dependência Godot (testável em dotnet test)
    - Record imutável para resultado de ataque (AttackResult)
    - GridCell struct local para desacoplar EnemyAI de Godot.Vector2I
key_files:
  created:
    - Scripts/Combat/CombatLogic.cs
    - Scripts/Combat/TurnState.cs
    - Scripts/Combat/EnemyAI.cs
    - Scripts/Combat/CombatSignals.cs
    - Tests/Combat/CombatLogicTests.cs
    - Tests/Combat/TurnStateTests.cs
    - Tests/Combat/EnemyAITests.cs
  modified:
    - Scripts/Systems/CombatState.cs
    - Scripts/Systems/RulesEngine.cs
    - Tests/RuptureBroken.Tests.csproj
decisions:
  - "CombatState.cs adicionado ao csproj de testes: POCO puro necessário para compilar RulesEngine.RestLong"
  - "EnemyAI criado junto com Task 2 para resolver blocker de compilação do csproj antes de rodar testes GREEN"
metrics:
  duration_minutes: 25
  completed_date: "2026-06-25"
  tasks_completed: 3
  tasks_total: 3
  files_created: 7
  files_modified: 3
  tests_added: 16
  tests_total: 86
---

# Phase 05 Plan 01: Lógica Pura de Combate — SUMMARY

**One-liner:** Camada POCO de combate Guri (CombatLogic, TurnState, EnemyAI, CombatSignals) com TDD xUnit — 16 novos testes, 86 total, zero regressão.

## O Que Foi Construído

Fundação de lógica de combate isolada da engine Godot, seguindo o mesmo padrão dos Plans anteriores (DiceRoller, RulesEngine). Quatro arquivos POCO em `Scripts/Combat/`, dois arquivos expandidos em `Scripts/Systems/`, três arquivos de teste, csproj atualizado.

### CombatLogic.cs
Resolve iniciativa (`1d20 + agilityMod`), ataque (`1d20 + attackMod >= defense`), crítico (nat20 = dano dobrado), fumble (nat1 = auto-dano 1d4) e descanso curto (`1d6`). Recebe `DiceRoller` via construtor para resultados determinísticos em testes. Retorna `AttackResult` record imutável.

### TurnState.cs
Estado de turno: `TurnPhase` enum (Moving/Acting/EnemyTurn/Victory/Defeat), `MovementBudget` (Agilidade+2), `MovementUsed`, `CanMove`, `CanAct`, `BeginPlayerTurn()` que reseta movement e retorna à fase Moving.

### EnemyAI.cs
Pathfind greedy em 8 direções para o tile mais próximo do jogador. `IsAdjacentTo` cobre diagonal isométrica. Usa `GridCell(int X, int Y)` struct local em vez de `Godot.Vector2I` — testável em xUnit puro. O `CombatManager` (Plan 02) converte entre `GridCell` e `Vector2I`.

### CombatSignals.cs
Cinco constantes de nomes de signal (`PlayerTurnStarted`, `EnemyTurnStarted`, `HpChanged`, `InitiativeRolled`, `CombatEnded`) que desacoplam Plans 02 e 03, permitindo execução paralela.

### CombatState.cs (expandido)
Adicionados `EnemyCurrentHp` e `IsInCombat` preservando todos os campos existentes (`CurrentHp`, `SimpleSpellsRemaining`, `StrongSpellsRemaining`, `AbilityUsesRemaining`).

### RulesEngine.cs (expandido)
Adicionado `RestLong(CombatState, CharacterData)` que restaura HP máximo e reseta usos de habilidades/magias.

## Testes

| Arquivo | Casos |
|---------|-------|
| CombatLogicTests.cs | 6 (iniciativa, hit, miss, crítico nat20 seed=10, fumble nat1 seed=14, descanso curto) |
| TurnStateTests.cs | 4 (MovementBudget, BeginPlayerTurn reset, CanMove esgotado, CanAct por fase) |
| EnemyAITests.cs | 6 (NextStep rumo ao jogador, evita bloqueados, sem vizinho retorna própria célula, adjacência diagonal, mesma célula falso, dois tiles falso) |
| **Total novos** | **16** |
| **Suite completa** | **86 (zero falhas)** |

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 3 - Blocker] CombatState.cs ausente do csproj de testes**
- **Found during:** Task 2 (primeiro run GREEN)
- **Issue:** `RulesEngine.RestLong` referencia `CombatState`, mas `CombatState.cs` não estava no `Compile Include` do csproj de testes — erro CS0246.
- **Fix:** Adicionada linha `<Compile Include="../Scripts/Systems/CombatState.cs" />` ao csproj. O arquivo é POCO puro (sem Godot), elegível para inclusão.
- **Files modified:** `Tests/RuptureBroken.Tests.csproj`
- **Commit:** c4b5e75

**2. [Rule 3 - Blocker] EnemyAI.cs criado em Task 2 para desbloquear compilação**
- **Found during:** Task 2 (primeiro run GREEN de CombatLogicTests/TurnStateTests)
- **Issue:** csproj referenciava `Scripts/Combat/EnemyAI.cs` (adicionado na Task 1) mas o arquivo ainda não existia, bloqueando compilação.
- **Fix:** EnemyAI.cs criado em Task 2 (antes do previsto em Task 3) para permitir a compilação e verificação GREEN de CombatLogic/TurnState. O commit de Task 3 incluiu apenas CombatSignals.cs (arquivo restante).
- **Files modified:** `Scripts/Combat/EnemyAI.cs`
- **Commit:** c4b5e75

## Known Stubs

Nenhum. Todos os arquivos implementam lógica real sem placeholders ou hardcoded empties.

## Threat Flags

Nenhuma superfície nova além do previsto no `<threat_model>` do plano.

## Self-Check: PASSED

| Item | Status |
|------|--------|
| Scripts/Combat/CombatLogic.cs | FOUND |
| Scripts/Combat/TurnState.cs | FOUND |
| Scripts/Combat/EnemyAI.cs | FOUND |
| Scripts/Combat/CombatSignals.cs | FOUND |
| Tests/Combat/CombatLogicTests.cs | FOUND |
| Tests/Combat/TurnStateTests.cs | FOUND |
| Tests/Combat/EnemyAITests.cs | FOUND |
| Commit 14d0424 (RED tests) | FOUND |
| Commit c4b5e75 (GREEN impl) | FOUND |
| Commit ccf86eb (EnemyAI+CombatSignals) | FOUND |
| dotnet test Tests/ — 86 passed, 0 failed | PASSED |
