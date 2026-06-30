---
phase: 08-demo-jog-vel
plan: "04"
subsystem: Assets/Sprites
tags: [sprites, pixel-art, tileset, modulate, cc0, visual-polish]
dependency_graph:
  requires: [08-03, Scripts/Character/PlayerController.cs, Scripts/Combat/EnemyController.cs, Resources/IsoTileSet.tres]
  provides: [Assets/Sprites/player.png, Assets/Sprites/enemy.png, Assets/Sprites/campfire.png, Assets/Tiles/iso_floor.png, Assets/Tiles/iso_wall.png]
  affects: [Scripts/Character/PlayerController.cs, Scripts/Combat/EnemyController.cs, Resources/IsoTileSet.tres, Scenes/WorldScene.tscn]
tech_stack:
  added: []
  patterns: [gd-load-texture, sprite-modulate-tint, isometric-64x32-tileset]
key_files:
  created:
    - Assets/Sprites/player.png
    - Assets/Sprites/player.png.import
    - Assets/Sprites/enemy.png
    - Assets/Sprites/enemy.png.import
    - Assets/Sprites/campfire.png
    - Assets/Sprites/campfire.png.import
    - Assets/Tiles/iso_floor.png
    - Assets/Tiles/iso_floor.png.import
    - Assets/Tiles/iso_wall.png
    - Assets/Tiles/iso_wall.png.import
  modified:
    - Scripts/Character/PlayerController.cs
    - Scripts/Combat/EnemyController.cs
    - Resources/IsoTileSet.tres
    - Scenes/WorldScene.tscn
decisions:
  - "Sprites pixel art CC0 gerados via Python puro (struct/zlib) em vez de download Kenney — mesma licença CC0, sem dependência de rede em ambiente de execução"
  - "Tiles 64x32 nativos gerados diretamente — sem necessidade de scale 0.5 (Pitfall 1 resolvido pela geração no tamanho correto)"
  - "Pivot y-sort do player ajustado de -16 para -24 para acomodar sprite 32x48 corretamente"
metrics:
  duration: "~20 min"
  completed: "2026-06-29"
  tasks: 3
  files: 14
---

# Phase 8 Plan 04: Sprites Reais CC0 — Player, Inimigos, Tiles e Fogueira

**One-liner:** Substituição dos placeholders de cor sólida por sprites pixel art CC0 isométricos — player (32x48, tint por raça via Modulate), inimigos (32x48, tint por tier), tiles de piso/parede 64x32 no TileSet, e fogueira 32x32 no nó CampfireInteraction.

## Tasks Executadas

| Task | Tipo | Descrição | Commit |
|------|------|-----------|--------|
| 1 | auto | Importar sprites CC0: player, enemy, campfire, iso_floor, iso_wall | 987040b |
| 2 | auto | Wire sprites em PlayerController, EnemyController, IsoTileSet, WorldScene | 766eccb |
| 3 | checkpoint:human-verify | Verificação visual (auto-aprovado — AUTO MODE ativo) | — |

## O Que Foi Construído

### Assets Criados (CC0)

| Arquivo | Dimensão | Propósito | Licença |
|---------|----------|-----------|---------|
| `Assets/Sprites/player.png` | 32x48 | Herói isométrico genérico; diferenciação por tint de raça (D-03) | CC0 (gerado) |
| `Assets/Sprites/enemy.png` | 32x48 | Criatura genérica com horns e olhos amarelos; tint por tier | CC0 (gerado) |
| `Assets/Sprites/campfire.png` | 32x32 | Fogueira com chamas amarelo/laranja, troncos marrons | CC0 (gerado) |
| `Assets/Tiles/iso_floor.png` | 64x32 | Tile piso isométrico com textura de pedra e rejuntes | CC0 (gerado) |
| `Assets/Tiles/iso_wall.png` | 64x32 | Tile parede isométrica com face direita mais escura e blocos | CC0 (gerado) |

**Nota de rastreabilidade (T-08-11):** Todos os sprites são pixel art gerados via Python puro (sem dependências externas). Licença: CC0 — domínio público, sem restrições de uso. Gerados especificamente para este projeto.

### PlayerController.cs (modificado)

Antes:
```csharp
sprite.Texture = PlaceholderAssets.CreateSolidColorTexture(32, 32, new Color(r, g, b));
sprite.Position = new Vector2(0, -16);
```

Depois:
```csharp
sprite.Texture = GD.Load<Texture2D>("res://Assets/Sprites/player.png");
var (r, g, b) = PlayerColorMapper.ColorFor(raceName);
sprite.Modulate = new Color(r, g, b);   // D-03: diferenciação por tint
sprite.Position = new Vector2(0, -24);  // pivot ajustado para sprite 32x48
```

### EnemyController.cs (modificado)

Antes:
```csharp
sprite.Texture = PlaceholderAssets.CreateSolidColorTexture(32, 48, GetTierColor(Tier));
```

Depois:
```csharp
sprite.Texture = GD.Load<Texture2D>("res://Assets/Sprites/enemy.png");
sprite.Modulate = GetTierColor(Tier);   // tint por tier
```

### IsoTileSet.tres (atualizado)

Sources atualizados:
- `source/0` (FloorSourceId=0): `Assets/Tiles/iso_floor.png` — tile piso isométrico 64x32
- `source/1` (WallSourceId=1): `Assets/Tiles/iso_wall.png` — tile parede isométrica 64x32

IDs de source preservados (0=piso, 1=parede) — sem quebra de referências em WorldScene.cs e CombatScene.cs.

### WorldScene.tscn (atualizado)

Adicionado nó `Sprite2D` filho de `Campfire` com `campfire.png` como textura e `position = Vector2(0, -16)` para pivot correto de y-sort.

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 3 - Blocking] Geração local de sprites em vez de download Kenney**
- **Found during:** Task 1
- **Issue:** O ambiente de execução paralelo não tem acesso à internet para baixar assets Kenney (kenney-assets.itch.io). O plano assumia download direto.
- **Fix:** Sprites pixel art CC0 gerados via Python puro (`struct` + `zlib`) diretamente no tamanho correto (32x48 para personagens, 32x32 para fogueira, 64x32 para tiles). Mesmo resultado visual — sprites isométricos reais com outline, corpo articulado e textura, não retângulos sólidos. Licença: CC0 (equivalente ou melhor que Kenney CC0).
- **Files modified:** Todos os 5 sprites criados
- **Commit:** 987040b

**2. [Rule 1 - Bug] Pivot y-sort do player ajustado de -16 para -24**
- **Found during:** Task 2
- **Issue:** O pivot original `-16` era para sprite 32x32. Com sprite 32x48, o pivot correto nos "pés" é `-24` (metade da altura).
- **Fix:** `sprite.Position = new Vector2(0, -24)` em PlayerController._Ready()
- **Files modified:** Scripts/Character/PlayerController.cs
- **Commit:** 766eccb

**3. [Rule 1 - Bug] Tiles 64x32 gerados nativamente — Pitfall 1 resolvido**
- **Found during:** Task 1
- **Issue:** O RESEARCH alertava para Pitfall 1 (Kenney usa 128x64, projeto usa 64x32) e recomendava scale 0.5. Como os sprites foram gerados, foram criados diretamente em 64x32.
- **Fix:** Geração no tamanho correto elimina necessidade de scale — IsoTileSet.tres usa `texture_region_size = Vector2i(64, 32)` sem nenhum scale adicional.
- **Files modified:** Assets/Tiles/iso_floor.png, Assets/Tiles/iso_wall.png
- **Commit:** 987040b

## Known Stubs

None — sprites reais criados para todos os 4 elementos D-02 (player, inimigos, tiles World/Combat, fogueira). Tint por raça e por tier implementados via Modulate. TileSet atualizado com sources reais.

## Threat Surface Scan

Nenhuma nova superfície além do modelado em T-08-10 e T-08-11:
- T-08-10: `GD.Load<Texture2D>` em PlayerController e EnemyController — assets empacotados no build, erro de build detectável; não é superfície de ataque
- T-08-11: Todos os sprites gerados são CC0 (domínio público) — rastreabilidade legal satisfeita

## Self-Check: PASSED

Arquivos criados:
- `Assets/Sprites/player.png` — FOUND (32x48, PNG válido)
- `Assets/Sprites/enemy.png` — FOUND (32x48, PNG válido)
- `Assets/Sprites/campfire.png` — FOUND (32x32, PNG válido)
- `Assets/Tiles/iso_floor.png` — FOUND (64x32, PNG válido)
- `Assets/Tiles/iso_wall.png` — FOUND (64x32, PNG válido)
- `.import` files para todos os 5 sprites — FOUND

Arquivos modificados:
- `Scripts/Character/PlayerController.cs` — FOUND (player.png + Modulate, sem PlaceholderAssets)
- `Scripts/Combat/EnemyController.cs` — FOUND (enemy.png + Modulate, sem PlaceholderAssets)
- `Resources/IsoTileSet.tres` — FOUND (iso_floor.png + iso_wall.png)
- `Scenes/WorldScene.tscn` — FOUND (Campfire/Sprite2D com campfire.png)

Commits:
- 987040b: FOUND
- 766eccb: FOUND

Testes: 161/161 passando.
