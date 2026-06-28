# Phase 1: Foundation - Discussion Log

> **Audit trail only.** Do not use as input to planning, research, or execution agents.
> Decisions are captured in CONTEXT.md — this log preserves the alternatives considered.

**Date:** 2026-06-22
**Phase:** 01-foundation
**Areas discussed:** Arquitetura de cenas, Estrutura de pastas, Singletons/Autoloads, TileMap isométrico, Configurações do projeto, Câmera, Build/export, Testing, Sistema de feedback, Game design

---

## Engine e Linguagem

| Option | Description | Selected |
|--------|-------------|----------|
| GDScript | Linguagem padrão Godot | |
| C#/.NET | Linguagem .NET integrada ao Godot 4 | ✓ |

**User's choice:** Godot 4.7 com .NET/C# — anunciado durante discussão de arquitetura.
**Notes:** Muda convenções de pastas, namespace, e projeto de testes vs GDScript.

---

## Arquitetura de Cenas

### Gerenciamento de transições

| Option | Description | Selected |
|--------|-------------|----------|
| SceneManager autoload | Singleton C# gerencia change_scene_to_file() | ✓ |
| Main scene com nós filhos | Main.tscn persistente com filhos adicionados/removidos | |
| Você decide | Deixar para implementação | |

**User's choice:** SceneManager autoload

### Hierarquia raiz

| Option | Description | Selected |
|--------|-------------|----------|
| Main → World / Combat / UI | Entry point + cenas separadas por contexto | ✓ |
| Game → Map → Battle | Raiz única com subcenas acopladas | |
| Você decide | Implementação escolhe | |

**User's choice:** Main → World / Combat / UI (mas Combat em-place dentro de WorldScene, sem Combat.tscn separado)

### UI persistence

| Option | Description | Selected |
|--------|-------------|----------|
| CanvasLayer persistente no Main | UI filho do Main, sobrevive a todas as transições | ✓ |
| UI recriada em cada cena | World e Combat têm seu próprio CanvasLayer | |
| Você decide | | |

**User's choice:** CanvasLayer persistente no Main

### GameState

| Option | Description | Selected |
|--------|-------------|----------|
| Autoload GameState.cs singleton | Persiste Character e estado entre cenas | ✓ |
| Resource salvo em disco | Serializar entre cenas via .tres | |
| Você decide | | |

**User's choice:** Autoload GameState.cs singleton

---

## Estrutura de Pastas

| Option | Description | Selected |
|--------|-------------|----------|
| Por tipo | /Scripts/, /Scenes/, /Assets/ separados | |
| Por feature/domínio | /Character/, /Combat/, /Map/ cada um com tudo | |
| Híbrido | /Scripts/ por namespace, /Scenes/ e /Assets/ separados | ✓ |

**User's choice:** Híbrido

### Namespace C#

| Option | Description | Selected |
|--------|-------------|----------|
| RuptureBroken | Namespace raiz limpo | ✓ |
| Guri.Digital | Referencia o domínio tabletop | |
| Você decide | | |

**User's choice:** RuptureBroken

---

## Singletons/Autoloads

| Option | Description | Selected |
|--------|-------------|----------|
| Só o essencial agora | GameState, DiceRoller, SceneManager | ✓ |
| Tudo agora | Todos os 4 singletons incluindo CombatManager e RulesEngine | |
| Só SceneManager agora | Mínimo absoluto | |

**User's choice:** Só o essencial — GameState.cs, DiceRoller.cs, SceneManager.cs

### SceneManager: quando criar?

| Option | Description | Selected |
|--------|-------------|----------|
| Criar na Foundation | Infraestrutura base necessária desde o início | ✓ |
| Defer para Phase 4 | Chega junto com a cena que ele navega | |

**User's choice:** Criar na Foundation

---

## TileMap Isométrico

### Tile size

| Option | Description | Selected |
|--------|-------------|----------|
| 64x32 pixels | Padrão isométrico 2:1 | ✓ |
| 32x16 pixels | Menor, mapas maiores na tela | |
| 128x64 pixels | Maior, mais detalhe por tile | |

**User's choice:** 64x32 pixels

### Placeholder art

| Option | Description | Selected |
|--------|-------------|----------|
| Colored rectangles procedurais | Gerados via código, zero dependência | ✓ |
| Baixar tileset gratuito | Arte real desde o dia 1 | |
| Você decide | | |

**User's choice:** Colored rectangles procedurais

---

## Configurações do Projeto

### Resolução

| Option | Description | Selected |
|--------|-------------|----------|
| 1280x720 | HD padrão Godot 4 | |
| 1920x1080 | Full HD nativo | ✓ |
| 1024x576 | Visual retro | |

**User's choice:** 1920x1080

### FPS e display

| Option | Description | Selected |
|--------|-------------|----------|
| 60fps, windowed por padrão | Padrão para turn-based, fácil de testar | ✓ |
| Sem limite, fullscreen | Deixar engine decidir | |
| Você decide | | |

**User's choice:** 60fps, windowed

---

## Câmera

| Option | Description | Selected |
|--------|-------------|----------|
| Camera2D segue personagem com limites | Smooth follow + border limits | ✓ |
| Visão fixa do mapa inteiro | Mapa completo visível, sem scroll | |
| Zoom out manual | Segue por padrão, jogador controla zoom | |

**User's choice:** Camera2D com smooth follow e limites

---

## Movimento

| Option | Description | Selected |
|--------|-------------|----------|
| Click-to-move | Clicar no tile destino | |
| WASD / teclado | Movimento direto por tecla | ✓ |
| Ambos | Click-to-move E WASD | |

**User's choice:** WASD

---

## Testing Strategy

| Option | Description | Selected |
|--------|-------------|----------|
| xUnit na Foundation | Projeto .NET separado para regras Guri | ✓ |
| Só testes manuais no editor | Testar via gameplay | |
| Você decide | | |

**User's choice:** xUnit criado na Foundation

---

## Sistema de Feedback de Combate

**Context:** User decidiu que rolagem de dados é oculta — sistema interno, não exibido ao jogador.

### O que o jogador vê

| Option | Description | Selected |
|--------|-------------|----------|
| Só o resultado | Animação + número de dano flutuante. Sem mencionar dados. | ✓ |
| Resultado + texto | "Acertou! -8 HP" sem expor mecânica | |
| Log de combate com outcomes | Painel lateral mostrando outcomes narrativos | |

**User's choice:** Só o resultado — "-8" flutuante, animação de hit/miss

### Vantagem/Desvantagem

| Option | Description | Selected |
|--------|-------------|----------|
| Só ícone de estado | Ícone visível, dados ocultos | ✓ |
| Não mostrar nada | Totalmente invisível | |
| Mostrar os dois dados | Transparência completa | |

**User's choice:** Só ícone de estado

---

## Game Design (esclarecimentos durante discussão)

**Não era área formal — informação trazida pelo usuário durante a sessão.**

- Combate in-place na mesma tela (sem transição de cena) — confirmado
- Inimigos visíveis no mapa com aggro radius — confirmado
- Progressão linear de mapas — confirmado
- Personagem persiste entre sessões — confirmado

---

## Claude's Discretion

- Detalhes de .csproj e solution Godot
- Layer order do TileMap
- Naming conventions de arquivos
- Smoothing speed da Camera2D

## Deferred Ideas

- Export presets → Phase 8
- Zoom manual → Phase 4
- Arte real de tiles → fases posteriores
