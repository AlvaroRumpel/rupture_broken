---
phase: 07-inimigos-e-ai
plan: 01
subsystem: combat-data
tags: [enemy, tiers, initiative, poco, tdd, xunit]
dependency_graph:
  requires: []
  provides: [EnemyTier, EnemyData.ForTier, CombatantData, TurnOrdering]
  affects: [Plans 02/03/04 — consomem EnemyTier e CombatantData]
tech_stack:
  added: []
  patterns: [POCO-puro-sem-Godot, TDD-red-green, switch-expression-dispatch, record-C#]
key_files:
  created:
    - Scripts/Combat/CombatantData.cs
    - Tests/Combat/CombatantDataTests.cs
  modified:
    - Scripts/Systems/EnemyData.cs
    - Tests/Systems/EnemyDataTests.cs
    - Tests/RuptureBroken.Tests.csproj
decisions:
  - "EnemyTier enum no mesmo arquivo EnemyData.cs (namespace RuptureBroken.Systems) — co-localização para facilitar descoberta"
  - "TurnOrdering como classe estática separada do record CombatantData — separa dados de comportamento"
  - "CombatantData.cs adicionado explicitamente ao csproj (Rule 3) — projeto de testes usa Compile Include explícito para excluir arquivos Godot"
metrics:
  duration_minutes: 20
  completed_date: "2026-06-28"
  tasks_completed: 2
  tasks_total: 2
  files_created: 2
  files_modified: 3
---

# Phase 07 Plan 01: Dados POCO de Inimigos e Ordem de Iniciativa

**One-liner:** `EnemyTier` enum + fábricas Medio/Forte/Chefe com `ForTier` dispatch + `CombatantData` POCO com `TurnOrdering` (sort DESC + ajuste de cursor por remoção), cobertos por 22 testes xUnit sem dependência Godot.

## Tasks Completed

| Task | Name | Commit | Files |
|------|------|--------|-------|
| 1 | Expandir EnemyData com tiers Medio/Forte/Chefe + ForTier | `2653793` | Scripts/Systems/EnemyData.cs, Tests/Systems/EnemyDataTests.cs |
| 2 | CombatantData record + ordenação de iniciativa + remoção | `ad4d6f0` | Scripts/Combat/CombatantData.cs, Tests/Combat/CombatantDataTests.cs, Tests/RuptureBroken.Tests.csproj |

## Decisions Made

1. `EnemyTier` co-localizado em `EnemyData.cs` — sem arquivo extra para um enum de 4 valores do mesmo domínio.
2. `TurnOrdering` estática separada do `record CombatantData` — separa responsabilidade de dados e comportamento.
3. `CombatantData.cs` adicionado via `<Compile Include>` explícito no `.csproj` — padrão estabelecido no projeto para excluir código Godot dos testes.

## Verification

```
dotnet test Tests/ --filter "FullyQualifiedName~EnemyDataTests"   → 14/14 passed
dotnet test Tests/ --filter "FullyQualifiedName~CombatantDataTests" → 8/8 passed
dotnet test Tests/                                                  → 139/139 passed
```

- `EnemyData.cs` compila com 4 tiers e `ForTier`
- `CombatantData.cs` é POCO puro (sem `using Godot`)

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 3 - Blocker] Adicionado CombatantData.cs ao csproj de testes**
- **Found during:** Task 2 (GREEN)
- **Issue:** O projeto de testes usa `<Compile Include>` explícito para cada POCO — novo arquivo não foi automaticamente incluído, causando erro de compilação CS0246.
- **Fix:** Adicionada linha `<Compile Include="../Scripts/Combat/CombatantData.cs" />` em `Tests/RuptureBroken.Tests.csproj`.
- **Files modified:** Tests/RuptureBroken.Tests.csproj
- **Commit:** `ad4d6f0`

## Known Stubs

Nenhum — todos os valores são dados reais do sistema Guri (D-12 a D-15). Sem placeholders ou TODOs.

## Threat Flags

Nenhum — camada POCO interna sem input externo, rede, persistência ou autenticação (conforme threat model do plano).

## Self-Check: PASSED

- [x] `Scripts/Systems/EnemyData.cs` existe e contém `enum EnemyTier`, `Def = 12`, `Def = 14`, `MaxHp = 22`, `ForTier`
- [x] `Scripts/Combat/CombatantData.cs` existe e contém `record CombatantData`, `RemoveAtAdjustingCursor`
- [x] `Tests/Systems/EnemyDataTests.cs` contém `Medio`, `Forte`, `Chefe`, `ForTier`
- [x] `Tests/Combat/CombatantDataTests.cs` contém `Sort_PlayerWinsTieWithEnemy`, `RemoveBeforeCursor_DecrementsCursor`
- [x] Commit `2653793` existe (Task 1)
- [x] Commit `ad4d6f0` existe (Task 2)
- [x] 139 testes passando (suite completa)
