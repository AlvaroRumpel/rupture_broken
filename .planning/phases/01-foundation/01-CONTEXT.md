# Phase 1: Foundation - Context

**Gathered:** 2026-06-22
**Status:** Ready for planning

<domain>
## Phase Boundary

Configurar o projeto Godot 4.7 C#/.NET com arquitetura base que suporte as 7 fases seguintes: estrutura de cenas, singletons essenciais, TileMap isométrico placeholder, projeto de testes C#.

Esta fase NÃO inclui: conteúdo de gameplay, lógica de combate, arte real, personagem, inimigos.

</domain>

<decisions>
## Implementation Decisions

### Engine e Linguagem
- **D-01:** Godot **4.7** com **.NET / C#** (não GDScript — decisão mudada durante discuss)
- **D-02:** Namespace raiz: `RuptureBroken`. Subnamespaces: `RuptureBroken.Character`, `RuptureBroken.Combat`, `RuptureBroken.Systems`, `RuptureBroken.UI`

### Arquitetura de Cenas
- **D-03:** `SceneManager.cs` autoload singleton gerencia transições via `GetTree().ChangeSceneToFile()`
- **D-04:** Hierarquia raiz: `Main.tscn` (entry point) → carrega `WorldScene.tscn` via SceneManager
- **D-05:** **Sem `Combat.tscn` separada** — combate acontece in-place na `WorldScene.tscn` como um estado/modo da cena (CombatMode vs ExplorationMode). Estilo BG3 2D.
- **D-06:** UI como `CanvasLayer` filho do `Main.tscn` — persiste durante todas as transições de cena
- **D-07:** `GameState.cs` autoload singleton persiste estado do jogador (Character, HP atual, progresso) entre cenas e entre sessões

### Singletons a criar na Foundation
- **D-08:** Criar apenas 3 singletons agora: `SceneManager.cs`, `GameState.cs`, `DiceRoller.cs`
- **D-09:** `CombatManager.cs` e `RulesEngine.cs` criados nas fases que precisam deles (Phase 5 e Phase 2)

### Estrutura de Pastas (Híbrido)
- **D-10:** Estrutura:
  ```
  /Scripts/
    Character/    → CharacterData.cs, Race.cs, ClassData.cs
    Combat/       → CombatManager.cs, TurnSystem.cs
    Systems/      → DiceRoller.cs, GameState.cs, SceneManager.cs
    UI/           → HUD.cs, UIManager.cs
  /Scenes/        → Main.tscn, WorldScene.tscn, UI.tscn
  /Assets/        → Sprites/, Tiles/, Audio/
  /Resources/     → .tres files, data resources
  /Tests/         → Projeto xUnit separado
  ```

### TileMap Isométrico
- **D-11:** Tile size: **64x32 pixels** (isométrico 2:1 padrão)
- **D-12:** Placeholder art: **colored rectangles procedurais** gerados via código (sem dependência de arte externa na Foundation)
- **D-13:** Configurar `TileMap` com modo `Isometric` do Godot 4

### Configurações do Projeto
- **D-14:** Resolução base: **1920x1080**
- **D-15:** 60 FPS target, windowed por padrão
- **D-16:** Godot project settings configurados no `project.godot`

### Câmera
- **D-17:** `Camera2D` com smooth follow no jogador, com limites nas bordas do mapa
- **D-18:** Zoom fixo na Foundation (ajuste de zoom é responsabilidade da Phase 4)

### Movimento
- **D-19:** Movimento por **WASD** (não click-to-move) no mapa isométrico

### Design de Feedback (afeta UI e Requirements)
- **D-20:** **Rolagem de dados OCULTA do jogador** — sistema rola internamente mas não exibe os números
- **D-21:** Jogador vê apenas o resultado: animação de acerto/miss + número de dano flutuante (ex: "-8")
- **D-22:** Vantagem/Desvantagem mostrada como **ícone de estado** no personagem/inimigo, não como números de dado
- **D-23:** Sem log de rolagens visível — feedback é puramente visual/outcome-based

> ⚠️ **Impacto em Requirements:** COMBAT-02 success criteria "Log exibe cada rolagem com contexto" é inválido. Planner de Phase 5 deve ignorar esse critério e usar D-20 a D-23 como verdade.

### Flow do Jogo (afeta arquitetura de cenas)
- **D-24:** Inimigos visíveis no mapa com raio de detecção/aggro — quando detectam o jogador, iniciam combate automaticamente (sem trigger manual)
- **D-25:** Progressão **linear** — sequência de mapas exploráveis, cada um com encontros; jogador avança após completar área
- **D-26:** Character **persiste entre sessões** — GameState.cs serializa Character para disco (save simples)
- **D-27:** Cada mapa é explorável (não arena estática) — WorldScene renderiza mapa + inimigos + personagem

### Testes
- **D-28:** Projeto de testes **xUnit (.NET)** criado na Foundation — testar DiceRoller, cálculos de HP/Defesa, lógica de regras Guri sem depender do Godot editor
- **D-29:** Projeto de testes separado do projeto Godot principal (sem acoplamento com engine na camada de regras)

### Build/Export
- **D-30:** Export presets (Windows, Web) configurados na **Phase 8 (Demo)** — não na Foundation

### Claude's Discretion
- Detalhes de configuração do `.csproj` e solution Godot
- Layer order de TileMap (quantas layers de tile criar)
- Naming conventions de arquivos .tscn vs .cs (desde que siga RuptureBroken namespace)
- Smoothing speed da Camera2D

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Regras do Sistema
- `E:\Obsidian\claude brain\rupture_broken\data\sistema-guri.md` — Referência digital das regras Guri (DiceRoller deve implementar estas rolagens)

### Projeto
- `.planning/PROJECT.md` — Vision, constraints, decisões fechadas (Godot 4, isométrico, engine-first)
- `.planning/REQUIREMENTS.md` — Requirements SETUP-01, SETUP-02, SETUP-03 que esta fase cobre
- `.planning/ROADMAP.md` — Phase 1 success criteria e dependências

### Arquitetura
- `E:\Obsidian\claude brain\rupture_broken\architecture\decisions.md` — Decisões arquiteturais fechadas (contexto)

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- Nenhum — projeto zero, sem código existente

### Established Patterns
- Nenhum — Foundation é a primeira fase, estabelece os padrões

### Integration Points
- `GameState.cs` será o ponto central de integração para todas as fases seguintes
- `DiceRoller.cs` será consumido por RulesEngine (Phase 2) e CombatManager (Phase 5)
- `SceneManager.cs` será usado para: CharacterCreation → WorldScene (Phase 3 → Phase 4)

</code_context>

<specifics>
## Specific Ideas

- Visual reference: Baldur's Gate 3 / Divinity Original Sin 2 — combate in-place no mapa, câmera isométrica seguindo personagem
- Combate se parece com videogame RPG, não simulador de RPG de mesa — dados ocultos, feedback visual limpo
- Inimigos visíveis no mapa antes do combate (não random encounters escondidos)
- Progressão linear de mapas (não mundo aberto) simplifica state management em v1

</specifics>

<deferred>
## Deferred Ideas

- Export presets → Phase 8 (Demo Jogável)
- Zoom manual da câmera → Phase 4 (Mapa Isométrico)
- Arte real de tiles → fases posteriores à Foundation
- Sistema de save complexo → Phase 8 (save simples de GameState na Foundation)
- Diálogo com NPCs, mapa mundial, economia → Out of Scope v1

</deferred>

---

*Phase: 01-foundation*
*Context gathered: 2026-06-22*
