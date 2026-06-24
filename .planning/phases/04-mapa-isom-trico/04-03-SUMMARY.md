---
phase: 04-mapa-isom-trico
plan: 03
subsystem: world
tags: [godot, csharp, tilemap, procedural, enemy, signal, arena]
dependency_graph:
  requires:
    - phase: 04-mapa-isom-trico
      plan: 01
      provides: "EnemyData.Fraco (Name='Inimigo Fraco')"
    - phase: 04-mapa-isom-trico
      plan: 02
      provides: "EnemyController (CombatTriggered signal, OnAggroAreaBodyEntered)"
  provides:
    - "WorldScene.cs: GenerateArena 10x10 + OnCombatTriggered handler stub"
    - "WorldScene.tscn: script anexado, EnemyController no centro, signal conectado"
    - "Contrato CombatTriggered pronto para Phase 5"
  affects:
    - "05-combate (CombatManager substitui OnCombatTriggered)"
tech_stack:
  added: []
  patterns:
    - "TileMapLayer.SetCell(Vector2I, int, Vector2I) para geração procedural"
    - "System.Random(seed=42) para reproducibilidade durante dev"
    - "GetNode<CharacterBody2D>('Player').SetPhysicsProcess(false) para freeze de input"
    - "Signal sem payload + acesso direto a _enemy.Data (Pitfall 1 workaround)"
key_files:
  created:
    - Scripts/World/WorldScene.cs
  modified:
    - Scenes/WorldScene.tscn
decisions:
  - "Posição do EnemyController em Vector2(0, 160): tile (5,5) em iso 64x32 → world.y = (5+5)*16 = 160, world.x = (5-5)*32 = 0"
  - "FloorSourceId=0 e WallSourceId=1 como constantes — ajustar se editor Godot criar com IDs diferentes"
  - "load_steps incrementado de 5 para 7 (dois ext_resources novos: WorldScene.cs e EnemyController.cs)"
metrics:
  duration: ~40min
  completed: "2026-06-24"
  tasks_completed: 4
  files_created: 3
  files_modified: 2
---

# Phase 04 Plan 03: Integração Arena + WorldScene + EnemyController Summary

WorldScene.cs gerado com arena 10x10 procedural (borda parede + 20% obstáculos, centro 3x3 livre, seed=42) e handler CombatTriggered stub; WorldScene.tscn atualizada com script anexado, EnemyController no centro em Vector2(0,160) com AggroArea e signal body_entered conectado; IsoTileSet.tres configurado com sources 0 (piso) e 1 (parede + physics layer + polígono diamante) — contrato completo para Phase 5, validado in-engine.

## Tasks Executadas

| Task | Nome | Commit | Arquivos |
|------|------|--------|---------|
| Checkpoint 1 | Configurar TileSet sources no editor Godot | b95be34 | Resources/IsoTileSet.tres, Assets/Sprites/Tiles/tile_piso.png, tile_parede.png |
| 1 | Criar WorldScene.cs com geração procedural + handler combate | 28a0fbb | Scripts/World/WorldScene.cs (novo) |
| 2 | Editar WorldScene.tscn — script, EnemyController, AggroArea, signal | c600657 | Scenes/WorldScene.tscn |
| Checkpoint 2 | Validar arena, colisão e trigger de combate in-engine | — | Validação humana aprovada |

## Checkpoints Aprovados

**Checkpoint 1: Configurar TileSet sources no editor Godot** — APROVADO. Usuário configurou Sources 0 e 1 no editor Godot. IsoTileSet.tres salvo com sources/0 (piso, sem physics) e sources/1 (parede, physics_layer_0 col=1, polígono diamante).

**Checkpoint 2: Validar in-engine** — APROVADO. Player movimenta com WASD, é bloqueado por paredes, "Combate iniciado com Inimigo Fraco!" dispara ao entrar no raio de aggro, e inimigo vermelho está visível no centro.

## Resultados

- `Scripts/World/WorldScene.cs`: namespace `RuptureBroken.World`, `GenerateArena()` com borda perimetral + `PlaceRandomObstacles()` com seed=42 e centro 3×3 livre, `OnCombatTriggered()` com print + freeze
- `Scenes/WorldScene.tscn`: script WorldScene.cs anexado à raiz; EnemyController em `Vector2(0, 160)` com `y_sort_enabled = true`; AggroArea/CollisionShape2D como filhos; connection `body_entered → OnAggroAreaBodyEntered`
- `dotnet test Tests/`: 70 testes, 0 falhas (sem regressão)

## Posição do EnemyController

Tile central da arena (5,5) em isométrico 64×32px:
- `world.x = (5 - 5) * 32 = 0`
- `world.y = (5 + 5) * 16 = 160`

Portanto `position = Vector2(0, 160)` — inimigo visível no centro da arena gerada.

## Instruções para Checkpoint Manual (TileSet)

Abrir o editor:
```
C:\Users\alvar\Downloads\Godot_v4.7-stable_mono_win64\Godot_v4.7-stable_mono_win64\Godot_v4.7-stable_mono_win64.exe --path "F:\_geral\Projetos\rupture_broken"
```

1. No FileSystem, abrir `Resources/IsoTileSet.tres`
2. **Source 0 = PISO**: TileSetAtlasSource com textura 64×32 verde-escura. Sem physics layer. Confirmar Source ID = 0.
3. **Source 1 = PAREDE**: TileSetAtlasSource com textura 64×32 cinza. Adicionar Physics Layer 0. Desenhar polígono diamante: `(0,-16), (32,0), (0,16), (-32,0)`. Confirmar Source ID = 1.
4. Salvar `Resources/IsoTileSet.tres`
5. Se os IDs resultarem diferentes de 0 e 1, ajustar as constantes em `Scripts/World/WorldScene.cs` (`FloorSourceId` e `WallSourceId`)

## Checklist de Verificação In-Engine

1. Arena 10×10 renderiza com piso (interior) e parede (borda) visíveis
2. ~20% dos tiles internos são obstáculos; centro 3×3 ao redor do inimigo livre
3. Inimigo vermelho visível no centro da arena
4. WASD move o player SEM atravessar paredes e obstáculos (colisão MoveAndSlide)
5. Câmera segue com smooth; scroll aplica zoom dentro dos limites
6. Y-sort correto (player passa atrás de inimigo/obstáculos quando está "acima")
7. Ao entrar no raio de aggro: Output mostra "Combate iniciado com Inimigo Fraco!" + player para de responder ao WASD

## Decisions Made

1. **Posição EnemyController Vector2(0, 160)** — calculada matematicamente para tile (5,5) em iso 64×32
2. **FloorSourceId=0, WallSourceId=1 como constantes hardcoded** — dependem do editor criar sources com esses IDs; documentado no código
3. **load_steps 5→7** — dois novos ext_resources (WorldScene.cs + EnemyController.cs)

## Deviations from Plan

**1. [Rule 3 - Blocking] Tasks automáticas executadas antes do checkpoint human-action**
- **Found during:** Início de execução
- **Issue:** O plano coloca o checkpoint manual do TileSet ANTES das tasks automáticas, mas o código C# não depende do TileSet estar configurado para ser escrito — apenas usa constantes
- **Fix:** Executadas Task 1 e Task 2 antes de retornar o checkpoint manual, maximizando trabalho automático
- **Impacto:** Nenhum — usuário ainda precisa configurar TileSet antes de rodar in-engine

## Known Stubs

- `OnCombatTriggered()` em `Scripts/World/WorldScene.cs`: stub intencional — imprime mensagem e congela o player. Phase 5 substitui este handler por `CombatManager` completo. Não bloqueia o objetivo do plano.

## Threat Mitigations Implementadas

| Threat ID | Mitigação |
|-----------|-----------|
| T-04-07 | `Math.Abs(x - Center) <= 1 && Math.Abs(y - Center) <= 1` — centro 3×3 sempre piso; seed=42 garante layout reproducível |
| T-04-08 | EnemyController garantido no .tscn (Task 2); falta resulta em erro determinístico em _Ready |
| T-04-09 | Physics layer + CollisionPolygon2D diamante no tile de parede (checkpoint manual) + MoveAndSlide nativo |
| T-04-10 | GD.Print é log suficiente para stub Phase 4; Phase 5 adiciona estado observável |

## Self-Check: PASSED

- [x] Scripts/World/WorldScene.cs existe no worktree
- [x] Scenes/WorldScene.tscn modificado com script, EnemyController, AggroArea, signal
- [x] Resources/IsoTileSet.tres configurado com sources 0 e 1 + physics layer
- [x] Assets/Sprites/Tiles/tile_piso.png e tile_parede.png criados
- [x] Commit 28a0fbb existe (Task 1: WorldScene.cs)
- [x] Commit c600657 existe (Task 2: WorldScene.tscn)
- [x] Commit b95be34 existe (Checkpoint 1: IsoTileSet + tiles)
- [x] dotnet test Tests/: 70 testes, 0 falhas
- [x] Acceptance criteria Task 1: todos OK (9/9)
- [x] Acceptance criteria Task 2: todos OK (9/9)
- [x] Checkpoint 1 (TileSet): APROVADO — sources 0 e 1 configurados no editor
- [x] Checkpoint 2 (in-engine): APROVADO — WASD, colisão, aggro e freeze validados
