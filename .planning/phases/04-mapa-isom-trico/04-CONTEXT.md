# Phase 4: Mapa Isométrico - Context

**Gathered:** 2026-06-24
**Status:** Ready for planning

<domain>
## Phase Boundary

Implementar o mapa isométrico exploratório onde o personagem criado em Phase 3 se move, colide com obstáculos e ativa um trigger de combate. Phase 4 entrega a camada de exploração completa — movimento, câmera, colisão, inimigo placeholder com dados Guri e sinal de transição para Phase 5.

Esta fase NÃO inclui: combate real (Phase 5), AI de inimigo (Phase 7), arte de sprites real, múltiplos mapas.

</domain>

<decisions>
## Implementation Decisions

### Mapa — Estrutura e Tamanho

- **D-01:** Arena única **10×10 tiles** (isométrico 64×32px). Suficiente para validar movimento + colisão + trigger. Expansível em phases futuras.
- **D-02:** Layout gerado **proceduralmente via script** em `_Ready()` do WorldScene: borda perimetral toda como tiles de parede (bloqueiam saída) + ~20% dos tiles internos como obstáculos distribuídos aleatoriamente (não bloqueiam o centro onde o inimigo fica).
- **D-03:** TileSet precisa de dois tipos de tile: **piso** (passável, sem física) e **parede/obstáculo** (com CollisionPolygon2D isométrico). Claude define a geometria de colisão adequada para tiles 64×32.

### Câmera e Zoom

- **D-04:** Zoom **ajustável por scroll do mouse**. Min/max a critério do Claude (valor razoável para arena 10×10 na resolução 1920×1080). Camera2D já existe no WorldScene com smooth follow ativo.

### Inimigo Placeholder

- **D-05:** Um único inimigo posicionado no centro da arena. Representação visual: **retângulo vermelho** gerado via `PlaceholderAssets.CreateSolidColorTexture()` (mesmo padrão da CharacterCreation).
- **D-06:** Inimigo é um `CharacterBody2D` com `Area2D` circular de aggro. Raio de aggro a critério do Claude (ex: ~128px, 2 tiles) — exportável como `[Export]` para fácil ajuste.
- **D-07:** `EnemyController.cs` carrega um **`EnemyData` POCO** com stats de Fraco do sistema Guri: `Def = 10`, `MaxHp = 5`, `DamageDie = 4` (1d4). Phase 5 usa esses dados para combate sem reescrever o node.
- **D-08:** `EnemyData` em `Scripts/Systems/` ou `Scripts/Character/` — Claude decide localização adequada dado o namespace existente.

### Resposta ao Trigger (Stub para Phase 5)

- **D-09:** Quando o jogador entra no aggro range: `GD.Print("Combate iniciado com [EnemyData.Name]!")` + **freeze do input do jogador** (`SetPhysicsProcess(false)` no PlayerController).
- **D-10:** `EnemyController` emite **Signal Godot `CombatTriggered(EnemyData enemy)`**. `WorldScene` assina o signal. Phase 5 substitui o handler para iniciar o CombatManager — sem reescrever o EnemyController.

### Visual do Personagem no Mapa

- **D-11:** `PlayerController._Ready()` lê `GameState.Instance.Character?.Race` e usa a **cor correspondente à raça** via `PlaceholderAssets` (consistente com o wizard da Phase 3). Fallback para azul se Character for null (entry direta sem criação de personagem).
- **D-12:** **Flip horizontal do sprite** quando o componente X da direção isométrica é negativo (movimento para esquerda/baixo-esquerda). `Sprite2D.FlipH = isoDirection.X < 0`.

### Y-Sorting e Profundidade

- **D-13:** Y-sort já ativo em `TileMapLayer` e `Player` (Phase 1). `EnemyController` node também recebe `y_sort_enabled = true`. Claude ajusta `position` do `Sprite2D` dentro dos nodes para que o pivot de Y-sorting fique nos "pés" do sprite (base isométrica), garantindo ordenação correta.

### Claude's Discretion

- Valor exato de zoom mínimo/máximo e velocidade do scroll
- Raio exato do aggro (CollisionShape2D do Area2D), desde que seja export
- Localização de `EnemyData.cs` no namespace (Systems vs Character vs novo Combat namespace)
- Geometria de colisão isométrica dos tiles de parede no TileSet
- Distribuição aleatória dos obstáculos internos (seed, densidade, garantia de que o caminho ao inimigo não é bloqueado)
- Nome e cor específica por raça no PlayerController (desde que use PlaceholderAssets)
- Quantidade e granularidade de testes xUnit (se houver lógica testável sem engine nesta phase)

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Regras do Sistema Guri
- `E:\Obsidian\claude brain\rupture_broken\data\sistema-guri.md` — Inimigo Fraco: Def 10, HP 5, dano 1d4. Referência para EnemyData.
- `E:\Obsidian\RPG dos Guri\90 Fontes Oficiais\rpg_dos_guri_sistema_oficial.md` — Fonte oficial (nunca inventar stats sem consultar)

### Projeto e Decisões Anteriores
- `.planning/PROJECT.md` — Constraints: Godot 4.7 C#/.NET, visual isométrico 64×32, engine-first
- `.planning/REQUIREMENTS.md` — MAP-01 (movimento + câmera), MAP-02 (colisão + trigger de combate)
- `.planning/ROADMAP.md` — Phase 4 success criteria e dependências
- `.planning/phases/01-foundation/01-CONTEXT.md` — D-05 (combate in-place na WorldScene como estado), D-17/D-18 (Camera2D smooth follow, zoom adiado para Phase 4), D-19 (WASD), D-24 (inimigo visível com aggro radius), D-25 (progressão linear)
- `.planning/phases/03-cria-o-de-personagem-ui/03-CONTEXT.md` — D-23 (PlaceholderAssets por raça), D-08/D-09 (passo de confirmação → GameState.SaveCharacter() → SceneManager.GoTo WorldScene)

### Codebase Existente
- `Scripts/Character/PlayerController.cs` — Implementação atual: WASD + conversão isométrica + Camera2D smooth. Phase 4 expande com cor por raça, flip e zoom.
- `Scenes/WorldScene.tscn` — TileMapLayer + Player (CharacterBody2D + Sprite2D + CollisionShape2D + Camera2D). Phase 4 adiciona tiles de colisão, inimigo, geração procedural.

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- `Scripts/Character/PlayerController.cs` — WASD + isometric conversion + MoveAndSlide() já funcionando. Adicionar: cor por raça, flip H, zoom via scroll.
- `Scripts/Systems/PlaceholderAssets.cs` — `CreateSolidColorTexture(w, h, color)` — reutilizar para cor do jogador por raça e sprite do inimigo.
- `Scripts/Systems/GameState.cs` — `GameState.Instance.Character` expõe `CharacterData` com `Race` (RaceData). PlayerController lê aqui.
- `Scripts/Systems/SceneManager.cs` — `GoTo(string path)` — não usado diretamente nesta phase, mas WorldScene é o destino final do fluxo.
- `Scenes/WorldScene.tscn` — Já tem TileMapLayer com `IsoTileSet.tres` referenciado, `y_sort_enabled = true` em TileMapLayer e Player. Camera2D filha do Player.

### Established Patterns
- **PlaceholderAssets por cor**: CharacterCreation usa retângulos coloridos por raça. PlayerController seguirá o mesmo padrão.
- **Partial Node + POCO**: Scripts Godot em `partial class : Node2D/CharacterBody2D`, lógica de regras em POCO puro testável. EnemyData será POCO.
- **Signal para desacoplamento**: Pattern Godot padrão. EnemyController → Signal → WorldScene → (futuro) CombatManager.
- **Export para configuração**: `[Export]` em Speed já em PlayerController. AggroRadius no EnemyController seguirá o mesmo padrão.

### Integration Points
- `PlayerController` precisa acessar `GameState.Instance.Character.Race` no `_Ready()` para cor por raça.
- `WorldScene` assina `EnemyController.CombatTriggered` e implementa handler stub (freeze + print).
- `CombatManager` (Phase 5) substituirá o handler stub sem alterar EnemyController.
- `IsoTileSet.tres` precisa ter tiles de piso e parede com física configurada para colisão funcionar via `MoveAndSlide()`.

</code_context>

<specifics>
## Specific Ideas

- Arena 10×10 como "sala de teste" para validar o engine antes de criar mapas reais em Phase 8
- Inimigo vermelho estático no centro — visualmente óbvio, sem ambiguidade sobre onde está o trigger
- Signal `CombatTriggered(EnemyData)` como contrato explícito entre exploração e combate — Phase 5 só precisa assinar
- Cor do personagem por raça mantém continuidade visual do wizard para o jogo

</specifics>

<deferred>
## Deferred Ideas

- Múltiplos mapas / progressão entre áreas — Phase 8 (Demo Jogável)
- AI de patrulha do inimigo — Phase 7 (Inimigos e AI)
- Arte real de tiles e sprites — fases posteriores (placeholder suficiente até Phase 8)
- 2-3 inimigos simultâneos — Phase 7 (escopo desta phase é 1 inimigo para validar trigger)
- Seleção de equipamento no inventário — Out of Scope v1
- Efeitos visuais de combate no mapa (flash, particles) — Phase 5+

</deferred>

---

*Phase: 04-mapa-isom-trico*
*Context gathered: 2026-06-24*
