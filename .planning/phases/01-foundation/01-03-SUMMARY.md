---
plan: 01-03
phase: 01-foundation
status: complete
completed: 2026-06-23
commits:
  - 0d482a3
  - f750eab
  - 5bf81cd
---

# Summary: 01-03 — Cenas + TileMap + PlayerController

## O que foi entregue

- `Scenes/Main.tscn` — entry point: instancia WorldScene + UI CanvasLayer persistente (D-04, D-06)
- `Scenes/WorldScene.tscn` — mapa isométrico com TileMapLayer 64x32 (Y-Sort), Player (CharacterBody2D + Sprite2D azul + CollisionShape2D + Camera2D), fundo ColorRect
- `Scripts/Character/PlayerController.cs` — WASD com conversão isométrica 2:1, Camera2D smooth follow
- `Scripts/Systems/PlaceholderAssets.cs` — geração de textura sólida procedural
- `Resources/IsoTileSet.tres` — TileSet isométrico tile_shape=1, tile_size=64x32

## Verificação humana (Task 3)

**Resultado:** approved

- Player visível (quadrado azul) na tela
- WASD move nas 4 diagonais isométricas
- Camera2D segue com smooth follow
- Console: `GameState initialized` (singleton ativo)

## Desvios

- CollisionShape2D precisou de shape inline no .tscn (agente inicial omitiu)
- Sprite2D textura criada em `_Ready()` via PlaceholderAssets (não configurada no .tscn)
- ColorRect background adicionado para feedback visual (TileMapLayer sem atlas source pintado)

## key-files

### created
- Scenes/Main.tscn
- Scenes/WorldScene.tscn
- Scripts/Character/PlayerController.cs
- Scripts/Systems/PlaceholderAssets.cs
- Resources/IsoTileSet.tres

### modified
- project.godot (input map WASD)
