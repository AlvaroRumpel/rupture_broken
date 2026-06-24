---
phase: 04-mapa-isom-trico
plan: 02
subsystem: ui
tags: [godot, csharp, player, enemy, isometric, aggro, signal]

# Dependency graph
requires:
  - phase: 04-mapa-isom-trico
    plan: 01
    provides: "PlayerColorMapper (ColorFor), EnemyData (Fraco), PlaceholderAssets"
provides:
  - "PlayerController expandido: cor por raca via PlayerColorMapper, flip horizontal, zoom scroll clamp 0.5-3.0"
  - "EnemyController: CharacterBody2D + Area2D aggro + signal CombatTriggered sem payload + Data=EnemyData.Fraco"
affects:
  - "04-03 (WorldScene — instancia e conecta ambos os nos)"
  - "05-combate (CombatManager — reusa signal CombatTriggered)"

# Tech tracking
tech-stack:
  added: []
  patterns:
    - "Signal sem payload para tipos customizados (Godot C# nao suporta non-GodotObject em signal)"
    - "FlipH condicional somente quando ha movimento (evita flicker ao parar)"
    - "Zoom em _UnhandledInput (nao _Input) para nao consumir eventos de UI"
    - "Pivot de sprite nos pes (sprite.Position.Y negativo) para y-sort isometrico correto"
    - "Flag _combatStarted para impedir re-trigger de aggro em loop"

key-files:
  created:
    - "Scripts/Combat/EnemyController.cs"
  modified:
    - "Scripts/Character/PlayerController.cs"

key-decisions:
  - "Signal CombatTriggered declarado sem payload — Godot C# falha em runtime com tipo customizado nao-GodotObject (Pitfall 1)"
  - "Zoom via _UnhandledInput para nao consumir scroll quando UI esta aberta (Pitfall 5)"
  - "FlipH condicional ao movimento (isoDirection.Length() > 0) para evitar flicker ao parar"
  - "AggroRadius exportavel (128f ~2 tiles) permite ajuste no editor sem recompilacao"

patterns-established:
  - "PlayerColorMapper.ColorFor: chamada estatica em _Ready para resolver cor por raca"
  - "EnemyController.OnAggroAreaBodyEntered: nome exato para conexao no WorldScene.tscn do Plan 03"

requirements-completed: [MAP-01, MAP-02]

# Metrics
duration: 35min
completed: 2026-06-24
---

# Phase 4 Plan 02: PlayerController (cor/flip/zoom) + EnemyController (aggro/signal) Summary

**PlayerController expandido com cor por raca, flip isometrico e zoom scroll; EnemyController criado como CharacterBody2D com Area2D de aggro e signal CombatTriggered sem payload — contratos que Plan 03 e Phase 5 consomem diretamente.**

## Performance

- **Duration:** ~35 min
- **Started:** 2026-06-24
- **Completed:** 2026-06-24
- **Tasks:** 3 (2 auto + 1 checkpoint humano — aprovado)
- **Files modified:** 2

## Accomplishments

- PlayerController: substituicao do sprite azul fixo por cor dinamica via `PlayerColorMapper.ColorFor(raceName)`, com fallback azul quando `Character` e null
- PlayerController: flip horizontal (`FlipH = isoDirection.X < 0`) aplicado apenas durante movimento para evitar flicker ao parar
- PlayerController: zoom por scroll em `_UnhandledInput` com `Camera.Zoom.Clamp(0.5, 3.0)`, passo 0.1
- EnemyController criado: `CharacterBody2D` com `Area2D AggroArea`, `AggroRadius` exportavel, `Data = EnemyData.Fraco`, `[Signal] CombatTriggeredEventHandler` sem payload, flag `_combatStarted` contra re-trigger, guard `body is not CharacterBody2D`
- Checkpoint humano aprovado: movimento isometrico, cor por raca, flip e zoom verificados em runtime

## Task Commits

1. **Task 1: Expandir PlayerController — cor por raca, flip, zoom** - `ff78886` (feat)
2. **Task 2: Criar EnemyController — CharacterBody2D + aggro + signal sem payload** - `8810f6a` (feat)
3. **Task 3: Checkpoint humano** - aprovado (sem commit adicional — gate de verificacao)

## Files Created/Modified

- `Scripts/Character/PlayerController.cs` — expandido com `PlayerColorMapper.ColorFor`, `FlipH`, `_UnhandledInput` zoom, pivot `new Vector2(0, -16)`
- `Scripts/Combat/EnemyController.cs` — novo: `CharacterBody2D`, `[Signal] CombatTriggeredEventHandler()`, `EnemyData Fraco`, `AggroRadius` exportavel, `OnAggroAreaBodyEntered`

## Decisions Made

- Signal sem payload e contrato explicito (Plan 03 acessa `_enemy.Data` via referencia ao no diretamente)
- Zoom em `_UnhandledInput` para preservar eventos de UI acima
- `AggroRadius` exportavel para facilitar balanceamento no editor Godot sem recompilar

## Deviations from Plan

Nenhuma — plano executado exatamente como escrito.

## Issues Encountered

Nenhum — ambas as tarefas compilaram na primeira tentativa e o checkpoint humano foi aprovado sem ressalvas.

## User Setup Required

Nenhum — sem dependencias externas ou variaveis de ambiente.

## Threat Mitigations Implementadas

| Threat ID | Mitigacao |
|-----------|-----------|
| T-04-03 | `if (body is not CharacterBody2D) return;` — somente player dispara combate |
| T-04-04 | Flag `_combatStarted` impede re-emit em loop ao reentrar na Area2D |
| T-04-05 | `Camera.Zoom.Clamp(0.5, 3.0)` impede zoom extremo inutilizavel |
| T-04-06 | `GameState.Instance?.Character?.Race?.Name` null-conditional + fallback azul evita crash |

## Next Phase Readiness

- Plan 03 pode instanciar `PlayerController` e `EnemyController` na `WorldScene.tscn` e conectar o signal `CombatTriggered`
- EnemyController expoe `OnAggroAreaBodyEntered` com nome exato para conexao no `.tscn`
- Sem blockers para Plan 03

---
*Phase: 04-mapa-isom-trico*
*Completed: 2026-06-24*

## Self-Check: PASSED

- `Scripts/Character/PlayerController.cs` — FOUND (worktree)
- `Scripts/Combat/EnemyController.cs` — FOUND (worktree)
- Commit `ff78886` — FOUND (git log --all)
- Commit `8810f6a` — FOUND (git log --all)
