---
phase: 07-inimigos-e-ai
plan: 02
subsystem: combat-spawn
tags: [enemy, tiers, spawn, gamestate, combat-scene, world-scene]
dependency_graph:
  requires: [07-01 — EnemyTier enum + EnemyData.ForTier]
  provides: [PendingEncounterTier, EnemyController.Tier, CombatScene 3-enemy spawn]
  affects: [Plan 03 — CombatManager multi-inimigo consome _enemies list]
tech_stack:
  added: []
  patterns: [Node.Duplicate() para spawn dinâmico, tier-dispatch via switch expression, stub overload como ponte temporária]
key_files:
  created: []
  modified:
    - Scripts/Systems/GameState.cs
    - Scripts/Combat/EnemyController.cs
    - Scripts/World/WorldScene.cs
    - Scripts/World/CombatScene.cs
    - Scripts/Combat/CombatManager.cs
decisions:
  - "Node.Duplicate() como estratégia de spawn — preserva filhos (Sprite2D, AggroArea) do template da .tscn sem reacoplar com PackedScene"
  - "Tier setado ANTES de AddChild — _Ready do duplicado lê ec.Tier com valor correto ao ser adicionado à árvore"
  - "EnemySpawns[1] e [2] forçados para piso antes do posicionamento (SetCell FloorSourceId) — GenerateArena pode ter colocado parede em y=4 ou y=6"
  - "Stub overload Initialize(TileMap, Player, List<EnemyController>) em CombatManager delega para o overload single-enemy com enemies[0] — ponte temporária até Plan 03"
metrics:
  duration_minutes: 15
  completed_date: "2026-06-28"
  tasks_completed: 2
  tasks_total: 2
  files_created: 0
  files_modified: 5
---

# Phase 07 Plan 02: Pipeline de Tier e Spawn Dinâmico de Inimigos

**One-liner:** Pipeline WorldScene → GameState.PendingEncounterTier → CombatScene implementado: EnemyController configurável por `[Export] EnemyTier Tier` com cor/stats por tier, spawn dinâmico de 3 inimigos (1 do tier + 2 Fracos) em tiles fixos (10,5)/(10,4)/(10,6).

## Tasks Completed

| Task | Name | Commit | Files |
|------|------|--------|-------|
| 1 | PendingEncounterTier no GameState + Tier/cor no EnemyController | `cbe96ca` | Scripts/Systems/GameState.cs, Scripts/Combat/EnemyController.cs |
| 2 | WorldScene salva tier + CombatScene spawna 3 inimigos em tiles fixos | `da52ccf` | Scripts/World/WorldScene.cs, Scripts/World/CombatScene.cs, Scripts/Combat/CombatManager.cs |

## Decisions Made

1. `Node.Duplicate()` para spawn dinâmico — o nó "CombatEnemy" da `.tscn` serve de template; duplicar preserva filhos (Sprite2D, AggroArea, CollisionShape2D) sem necessidade de carregar uma `PackedScene` separada. Evita Pitfall 6 (instanciar sem hierarquia).
2. `ec.Tier` setado **antes** de `AddChild(ec)` — o `_Ready` do duplicado executa ao ser inserido na árvore. Setar o tier antes garante que `EnemyData.ForTier(Tier)` e `GetTierColor(Tier)` recebem o valor correto.
3. Força piso nos tiles `(10,4)` e `(10,6)` via `SetCell(FloorSourceId)` antes do posicionamento — `GenerateArena` usa seed fixa 7 com 12% de obstáculos internos; as células em `y≠PlayerSpawn.Y` podem ser paredes. A lane `y==5` já é garantida por `GenerateArena` (Pitfall 7 mitigado).
4. Stub overload `Initialize(TileMapLayer, CharacterBody2D, List<EnemyController>)` em `CombatManager` — delega para o overload single-enemy existente com `enemies[0]`. Fechamento de build nesta plan; body completo (multi-inimigo) vem na Plan 03.

## Verification

```
Build headless: NO_BUILD_ERRORS (ambas as tasks)

Acceptance criteria confirmados:
- GameState.cs contém public EnemyTier PendingEncounterTier
- EnemyController.cs contém [Export] public EnemyTier Tier
- EnemyController.cs contém Data = EnemyData.ForTier(Tier)
- EnemyController.cs contém EnemyTier.Chefe => new Color(0.5f, 0.1f, 0.8f)
- WorldScene.cs contém GameState.Instance.PendingEncounterTier = _enemy.Tier
- CombatScene.cs contém List<EnemyController> _enemies
- CombatScene.cs contém PendingEncounterTier
- CombatScene.cs contém EnemyTier.Fraco na atribuição dos 2 companheiros
- CombatScene.cs contém new(10, 5), new(10, 4), new(10, 6)
```

## Deviations from Plan

### Auto-fixed Issues

Nenhuma desvio necessário — plan executado exatamente como escrito.

## Known Stubs

**1. CombatManager.Initialize stub (overload multi-inimigo)**
- **Arquivo:** `Scripts/Combat/CombatManager.cs`
- **Stub:** Overload `Initialize(TileMapLayer, CharacterBody2D, List<EnemyController>)` delega para single-enemy com `enemies[0]`
- **Razão:** Intencional por design do plano — Plan 03 substitui o body pelo loop de combate multi-inimigo completo
- **Plano que resolve:** 07-03

## Threat Flags

Nenhum — sem novos endpoints de rede, autenticação, acesso a arquivos ou schema changes. PendingEncounterTier é estado interno single-player (T-07-03: accepted). Spawn fixo de 3 nós com guard `i < 3` literal (T-07-05: mitigado).

## Self-Check: PASSED

- [x] `Scripts/Systems/GameState.cs` contém `public EnemyTier PendingEncounterTier`
- [x] `Scripts/Combat/EnemyController.cs` contém `[Export] public EnemyTier Tier`, `Data = EnemyData.ForTier(Tier)`, `EnemyTier.Chefe => new Color(0.5f, 0.1f, 0.8f)`
- [x] `Scripts/World/WorldScene.cs` contém `GameState.Instance.PendingEncounterTier = _enemy.Tier`
- [x] `Scripts/World/CombatScene.cs` contém `List<EnemyController> _enemies`, `PendingEncounterTier`, `EnemyTier.Fraco`, `new(10, 5)`, `new(10, 4)`, `new(10, 6)`
- [x] `Scripts/Combat/CombatManager.cs` contém stub overload `Initialize(..., List<EnemyController>)`
- [x] Commit `cbe96ca` existe (Task 1)
- [x] Commit `da52ccf` existe (Task 2)
- [x] Build headless sem erros após ambas as tasks
