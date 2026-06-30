# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

# rupture_broken

RPG narrativo isométrico pixel art em Godot 4, digitalizando o sistema **RPG dos Guri** (d20 homebrew).

## Regras Críticas

**Nunca inventar regras.** Toda mecânica vem do vault oficial:
- `E:\Obsidian\RPG dos Guri\90 Fontes Oficiais\rpg_dos_guri_sistema_oficial.md`
- `E:\Obsidian\RPG dos Guri\90 Fontes Oficiais\livro_racas_classes_rpg_dos_guri.md`
- Referência digital: `E:\Obsidian\claude brain\rupture_broken\data\sistema-guri.md`

## Sistema Guri — Quick Reference

```
Rolagem: 1d20 + atributo [+ perícia] >= dificuldade/Defesa
HP = 10 + Vigor
Defesa = 10 + armadura + escudo
Crítico = 20 natural (dano dobrado)
Falha = 1 natural
Vantagem = 2d20, usa melhor
Desvantagem = 2d20, usa pior
```

**Atributos:** Força, Agilidade, Intelecto, Presença, Vigor (5 pontos, min -1, max +3)

**Raças:** Humano (Determinação +2, 1x/longo), Elfo (Reflexo rerolar, 1x/combate), Anão (Corpo de Pedra 1d4+1, 1x/combate), Orc (Fúria +1d4, 1x/combate)

**Classes:** Guerreiro (Golpe Poderoso +3, 1x/combate), Ladino (Oportunista +4 se surpreso), Mago (3 simples + 1 forte), Clérigo (Cura 1d6+Presença, 1x/combate)

**Inimigos:** Fraco (Def 10, HP 5, 1d4) / Médio (Def 12, HP 10, 1d6) / Forte (Def 14, HP 16, 1d8) / Chefe (Def 16+, HP 22+, 1d8+)

## Projeto

**Obsidian vault:** `E:\Obsidian\claude brain\rupture_broken\`
**Planning:** `.planning/` — PROJECT.md, REQUIREMENTS.md, ROADMAP.md, STATE.md
**Engine:** Godot 4.7, C#/.NET (não GDScript — decisão mudada em discuss Phase 1)
**Namespace raiz:** `RuptureBroken` (subnamespaces: Character, Combat, Systems, UI)
**Visual:** Pixel art 2D isométrico 64x32px (2:1), 1920x1080, 60fps windowed

## Comandos

```bash
# Abrir projeto no editor Godot (Windows)
"C:\Users\alvar\Downloads\Godot_v4.7-stable_mono_win64\Godot_v4.7-stable_mono_win64\Godot_v4.7-stable_mono_win64.exe" --path "f:\_geral\Projetos\rupture_broken"

# Rodar projeto headless (CI / sem UI)
"C:\Users\alvar\Downloads\Godot_v4.7-stable_mono_win64\Godot_v4.7-stable_mono_win64\Godot_v4.7-stable_mono_win64.exe" --path "f:\_geral\Projetos\rupture_broken" --headless

# Rodar testes xUnit (projeto separado em /Tests/)
dotnet test Tests/

# Rodar teste específico
dotnet test Tests/ --filter "FullyQualifiedName~DiceRollerTests"

# Build export (apenas Phase 8)
# Export presets configurados em Phase 8 — não disponível antes
```

## Arquitetura

### Hierarquia de Cenas

```
Main.tscn (entry point)
├── CanvasLayer (UI — persiste em todas as transições)
│   └── UI.tscn
└── [cena ativa carregada via SceneManager]
    ├── WorldScene.tscn (exploração — WASD, aggro)
    │   ├── TileMap (isométrico 64x32)
    │   ├── Player
    │   └── Enemies[]  (aggro → transiciona p/ CombatScene)
    └── CombatScene.tscn (combate — cena separada, tático)
        ├── TileMapLayer (arena 13×11 gerada)
        ├── Highlights (markers de movimento/ataque)
        ├── CombatPlayer / CombatEnemy (spawns fixos)
        ├── Camera2D (estática, centrada)
        └── CombatManager + CombatHUD
```

**Combate é cena separada (`CombatScene.tscn`)** — estilo Dragon Quest/tático (reverte a decisão antiga D-20 de combate in-place). WorldScene salva estado de retorno em `GameState` e transiciona via `SceneManager`. Ao vencer, o inimigo entra em `GameState.DefeatedEnemyIds` e não respawna. Movimento por alcance (clica tile alcançável → caminha), highlights pintados pela CombatScene via `CombatManager.GetReachableCells()`.

### Singletons (Autoloads)

| Singleton | Fase | Responsabilidade |
|-----------|------|-----------------|
| `SceneManager.cs` | Phase 1 | Transições via `GetTree().ChangeSceneToFile()` |
| `GameState.cs` | Phase 1 | Character, HP atual, progresso — persiste entre cenas e sessões (serializa p/ disco) |
| `DiceRoller.cs` | Phase 1 | d4/d6/d8/d10/d20, vantagem, desvantagem |
| `RulesEngine.cs` | Phase 2 | Cálculos Guri (HP, Defesa, rolagem de ataque) |
| `CombatManager.cs` | Phase 5 | Iniciativa, ordem de turnos, resolução de ataques |

### Estrutura de Pastas (planejada)

```
Scripts/
  Character/    → CharacterData.cs, Race.cs, ClassData.cs
  Combat/       → CombatManager.cs, TurnSystem.cs
  Systems/      → DiceRoller.cs, GameState.cs, SceneManager.cs
  UI/           → HUD.cs, UIManager.cs
Scenes/         → Main.tscn, WorldScene.tscn, UI.tscn
Assets/         → Sprites/, Tiles/, Audio/
Resources/      → .tres files, data resources
Tests/          → projeto xUnit separado (sem acoplamento com Godot engine)
```

### Projeto de Testes

Projeto xUnit separado (`Tests/`) — testa `DiceRoller`, cálculos de HP/Defesa e lógica Guri **sem depender do Godot editor**. A camada de regras não acopla com a engine.

### Feedback Visual (sem log de rolagens)

Rolagem de dados é **oculta do jogador**. Jogador vê apenas:
- Animação de acerto/miss
- Número de dano flutuante (ex: "-8")
- Ícone de estado para Vantagem/Desvantagem

O critério "Log exibe rolagem com contexto" do COMBAT-02 no ROADMAP.md é **inválido** — foi superado pelas decisões D-20 a D-23 do discuss.

### Fluxo de Jogo

Inimigos visíveis no mapa com raio de aggro — ao detectar o jogador, iniciam combate automaticamente (sem trigger manual). Progressão linear de mapas (sem mundo aberto em v1).

## Decisões de Design

- **Combate em cena separada:** `CombatScene.tscn` (estilo Dragon Quest/tático) — reverte a decisão antiga de combate in-place. Transição via SceneManager, arena própria, câmera estática
- **Movimento de combate por alcance:** clica tile alcançável (budget = Agi+2) → player caminha; tiles válidos destacados (highlight). Ação única por turno (atacar/descansar), "Finalizar Turno" encerra
- **Rolagem oculta:** dados internos, jogador vê outcome (dano flutuante, hit/miss)
- **Progressão linear:** sequência de mapas exploráveis, não mundo aberto
- **WASD movement** no mapa de exploração isométrico (não click-to-move); combate usa click-to-move por alcance
- **Save simples:** GameState serializa Character para disco

## Escopo v1

**IN:** criação de personagem, combate turn-based, mapa isométrico, habilidades, inimigos básicos

**OUT:** história, NPCs, diálogos, economy, level-up, multiplayer, mapa mundial

## Workflow GSD

```
/gsd-plan-phase N → /gsd-execute-phase N → /gsd-transition
```

Sempre verificar `STATE.md` antes de cada fase. Config em `.planning/config.json`: `pt-BR`, research + plan_check + nyquist + auto_advance ativos, commit_docs true.
