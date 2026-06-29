---
phase: 08-demo-jog-vel
plan: "03"
subsystem: WorldScene/CombatFlow
tags: [world, enemies, campfire, rest, demo-complete, game-over, persistence]
dependency_graph:
  requires: [08-01, Scripts/Systems/GameState.cs, Scripts/Systems/RulesEngine.cs, Scripts/World/CombatScene.cs, Scripts/UI/CombatEndPopup.cs]
  provides: [Scripts/World/WorldScene.cs, Scripts/World/CampfireInteraction.cs, Scripts/UI/DemoCompletePopup.cs, Scripts/UI/GameOverPopup.cs]
  affects: [Scripts/World/CombatScene.cs, Scenes/WorldScene.tscn, project.godot]
tech_stack:
  added: []
  patterns: [multi-enemy-list, campfire-area2d-interaction, static-factory-popup, combat-end-routing]
key_files:
  created:
    - Scripts/World/CampfireInteraction.cs
    - Scripts/UI/DemoCompletePopup.cs
    - Scripts/UI/GameOverPopup.cs
  modified:
    - Scripts/World/WorldScene.cs
    - Scenes/WorldScene.tscn
    - Scripts/World/CombatScene.cs
    - project.godot
decisions:
  - "OnCombatTriggered parametrizado: lambda captura EnemyController específico de cada inimigo, evitando closures compartilhadas"
  - "SaveCurrentSlot somente no ramo de vitória — ramo de derrota preserva save em disco (T-08-08/D-10)"
  - "DemoCompletePopup/GameOverPopup seguem padrão CombatEndPopup.Show (factory estática, ProcessMode.Always)"
  - "Fogueira em Node2D simples (não CharacterBody2D): sem física própria, só Area2D para detecção de proximidade"
metrics:
  duration: "~25 min"
  completed: "2026-06-29"
  tasks: 4
  files: 7
---

# Phase 8 Plan 03: WorldScene Multi-Inimigo, Fogueira e Telas de Fim

**One-liner:** WorldScene refatorada com 7 inimigos em progressão de tier (Fraco→Médio→Forte→Chefe), fogueira diegética E para descanso longo, popup DEMO COMPLETA ao vencer Chefe e GAME OVER ao perder — com persistência por slot.

## Tasks Executadas

| Task | Tipo | Descrição | Commit |
|------|------|-----------|--------|
| 1 | auto | WorldScene multi-inimigo (7), remove botão legado, SaveCurrentSlot | dd06a96 |
| 2 | auto | CampfireInteraction Area2D + tecla E + action "interact" no project.godot | d397ed8 |
| 3 | auto | DemoCompletePopup + GameOverPopup + CombatScene integrado | 4f75a14 |
| 4 | checkpoint:human-verify | Verificação humana do percurso completo (auto-aprovado) | — |

## O Que Foi Construído

### WorldScene.cs (refatorado)

- `_enemy` único substituído por `List<EnemyController> _enemies`
- 7 inimigos carregados por nome fixo: `EnemyFraco1/2/3`, `EnemyMedio1/2`, `EnemyForte1`, `EnemyChefe`
- Em `_Ready()`: inimigos em `DefeatedEnemyIds` recebem `QueueFree()`; os vivos recebem lambda individualizada em `CombatTriggered`
- `OnCombatTriggered(EnemyController triggerer)` — parametrizado para identificar qual inimigo disparou
- `_restLongButton` e `OnRestLong()` removidos (substituídos pela fogueira diegética D-11)
- `SaveCurrentSlot()` chamado ao final de `_Ready()` para persistir estado após restauração (D-15)
- `RestorePlayerOnReturn()` itera `_enemies` para anti-aggro pós-fuga

### Scenes/WorldScene.tscn (atualizado)

- 7 nós `EnemyController` com node-names exatos e tiers: Fraco(0)×3, Medio(1)×2, Forte(2)×1, Chefe(3)×1
- Nó `Campfire` (Node2D + CampfireInteraction.cs) com `Area2D` + `CircleShape2D` raio 40 + `Label "Prompt"`
- Posições espaciais: Fracos na área inicial, Médios no centro, Forte antes do Chefe, Chefe ao final

### CampfireInteraction.cs (novo)

- `Area2D.BodyEntered/BodyExited` detecta player pelo `body.Name == "Player"`
- `_UnhandledInput`: `IsActionPressed("interact")` → `RulesEngine.RestLong` + `SaveCurrentSlot`
- Guard `IsInCombat` impede descanso durante combate (T-08-07)

### project.godot (atualizado)

- Action `interact` adicionada mapeada para `physical_keycode:69` (tecla E)

### DemoCompletePopup.cs (novo)

- `public static DemoCompletePopup Show(Node parent, Action? onConfirm)`
- Título "DEMO COMPLETA", mensagem "Você completou a demo do RPG dos Guri!"
- Botão "Voltar ao Menu" → `onConfirm` → `QueueFree`
- `ProcessMode = ProcessModeEnum.Always`

### GameOverPopup.cs (novo)

- `public static GameOverPopup Show(Node parent, Action? onConfirm)`
- Título "GAME OVER", botão "Menu Principal"
- `ProcessMode = ProcessModeEnum.Always`

### CombatScene.cs (editado)

- `OnCombatEnded(bool playerWon)` reestruturado:
  - **Vitória**: adiciona `PendingEnemyId` a `DefeatedEnemyIds`, chama `SaveCurrentSlot()`; se `PendingEnemyId == "EnemyChefe"` → `DemoCompletePopup` → `MainMenu`; senão → `CombatEndPopup` padrão + `ReturnToWorld()`
  - **Derrota**: reseta HP em memória (sessão), `HasReturnPosition = false`; `GameOverPopup` → `IsInCombat = false` → `MainMenu`; **NÃO chama `SaveCurrentSlot`** (save preservado — T-08-08)

## Deviations from Plan

None — plano executado exatamente como especificado.

## Known Stubs

None — todos os 7 inimigos têm Tier exportado e stats reais via `EnemyData.ForTier()`; fogueira executa `RestLong` real; popups navegam para cenas reais.

## Threat Surface Scan

Nenhuma nova superfície além do que o plano modelou:
- T-08-07: guard `IsInCombat` presente em `CampfireInteraction._UnhandledInput`
- T-08-08: ramo de derrota não chama `SaveCurrentSlot` nem limpa `DefeatedEnemyIds`; save preservado para "Continuar"

## Self-Check: PASSED

Arquivos criados/modificados:
- `Scripts/World/WorldScene.cs` — FOUND (List<EnemyController>, SaveCurrentSlot, OnCombatTriggered parametrizado)
- `Scenes/WorldScene.tscn` — FOUND (7 EnemyControllers, Campfire com Label Prompt)
- `Scripts/World/CampfireInteraction.cs` — FOUND (IsActionPressed, RestLong, guard IsInCombat)
- `project.godot` — FOUND (interact, physical_keycode:69)
- `Scripts/UI/DemoCompletePopup.cs` — FOUND (Show, RPG dos Guri)
- `Scripts/UI/GameOverPopup.cs` — FOUND (Show, Menu Principal)
- `Scripts/World/CombatScene.cs` — FOUND (EnemyChefe, DemoCompletePopup.Show, GameOverPopup.Show, SaveCurrentSlot no ramo de vitória)

Commits:
- dd06a96: FOUND
- d397ed8: FOUND
- 4f75a14: FOUND

Testes: 161/161 passando.
