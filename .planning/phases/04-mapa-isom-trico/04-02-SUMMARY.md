---
phase: 04-mapa-isom-trico
plan: 02
subsystem: gameplay-nodes
tags: [playercontroller, enemycontroller, color-mapper, flip, zoom, aggro, signal, godot-csharp]
dependency_graph:
  requires: [EnemyData.Fraco, PlayerColorMapper.ColorFor]
  provides: [PlayerController expandido, EnemyController com signal CombatTriggered]
  affects:
    - Scripts/Character/PlayerController.cs
    - Scripts/Combat/EnemyController.cs
tech_stack:
  added: []
  patterns:
    - PlayerColorMapper.ColorFor consumido em nó Godot (tupla RGB → Godot.Color)
    - Signal Godot C# sem payload (workaround Pitfall 1 — tipo customizado não-GodotObject)
    - _UnhandledInput para zoom (evita consumir eventos de UI)
    - Guard CharacterBody2D + flag _combatStarted para aggro idempotente
key_files:
  created:
    - Scripts/Combat/EnemyController.cs
  modified:
    - Scripts/Character/PlayerController.cs
decisions:
  - "Signal CombatTriggered sem payload — Godot C# não suporta tipo customizado em signal; WorldScene acessa _enemy.Data via referência direta ao nó"
  - "Zoom em _UnhandledInput (não _Input) para não consumir eventos de UI sobreposta"
  - "FlipH atualizado apenas quando há movimento (isoDirection.Length() > 0) para evitar flicker ao parar"
metrics:
  duration: ~5min
  completed: "2026-06-24"
  tasks_completed: 2
  files_created: 1
  files_modified: 1
---

# Phase 04 Plan 02: PlayerController + EnemyController Summary

PlayerController expandido com cor por raça via PlayerColorMapper, flip horizontal condicional e zoom por scroll com clamp 0.5–3.0; EnemyController criado como CharacterBody2D com Area2D de aggro, signal CombatTriggered sem payload e Data=EnemyData.Fraco.

## Tasks Executadas

| Task | Nome | Commit | Arquivos |
|------|------|--------|---------|
| 1 | Expandir PlayerController — cor por raça, flip, zoom | ff78886 | Scripts/Character/PlayerController.cs |
| 2 | Criar EnemyController — CharacterBody2D + aggro + signal | 8810f6a | Scripts/Combat/EnemyController.cs |
| 3 | Checkpoint: Verificar visual e controles do player | — | aguardando verificação humana |

## Resultados

- **PlayerController:** consome `PlayerColorMapper.ColorFor(raceName)` em `_Ready()`, pivot nos pés `(0, -16)`, flip em `_PhysicsProcess()` quando `isoDirection.X < 0`, zoom `_UnhandledInput` com clamp 0.5–3.0 (step 0.1f)
- **EnemyController:** signal `CombatTriggered` sem payload, `AggroRadius = 128f` exportável, `Data = EnemyData.Fraco`, sprite vermelho 32×48 com pivot `(0, -24)`, guard `CharacterBody2D` + flag `_combatStarted`
- **Suite xUnit:** 70 testes, 0 falhas (sem regressões — POCOs não tocados)

## Decisions Made

1. **Signal sem payload** — Godot 4 C# não suporta tipos customizados não-GodotObject como parâmetro de signal em runtime. A opção mais simples é o signal vazio; WorldScene acessa `_enemy.Data` diretamente via referência ao nó após receber o signal.
2. **Zoom em `_UnhandledInput`** — `_Input()` recebe eventos antes de a UI marcá-los como handled; `_UnhandledInput()` garante que scroll de menus futuros não aplique zoom inadvertidamente.
3. **FlipH condicional ao movimento** — atualizar `FlipH` apenas quando `isoDirection.Length() > 0` evita o "flicker" (sprite inverte ao parar na última direção esquerda).

## Deviations from Plan

Nenhuma — plano executado exatamente como especificado.

## Known Stubs

- **EnemyController** não está instanciado em cena ainda — será colocado no WorldScene.tscn em Plan 03. O checkpoint humano desta plan cobre apenas o PlayerController (cor, flip, zoom) que já existe na cena.

## Checkpoint Pendente

O **Checkpoint: Verificar visual e controles do player** (Task 3) requer verificação humana no editor Godot. Ver `04-02-PLAN.md` seção `<how-to-verify>` para passos detalhados.

## Self-Check: PASSED

- [x] Scripts/Character/PlayerController.cs existe e contém `PlayerColorMapper.ColorFor`
- [x] Scripts/Combat/EnemyController.cs existe e contém `CombatTriggeredEventHandler()`
- [x] Commit ff78886 existe (Task 1)
- [x] Commit 8810f6a existe (Task 2)
- [x] Suite xUnit: 70 testes, 0 falhas
- [x] Signal sem parâmetros (Pitfall 1 respeitado)
- [x] Guard CharacterBody2D presente (T-04-03)
- [x] Flag _combatStarted presente (T-04-04)
- [x] Zoom com Clamp presente (T-04-05)
- [x] Null-conditional em GameState?.Character?.Race?.Name (T-04-06)
