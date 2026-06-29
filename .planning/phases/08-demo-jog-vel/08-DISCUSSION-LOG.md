# Phase 8: Demo Jogável - Discussion Log

> **Audit trail only.** Do not use as input to planning, research, or execution agents.
> Decisions are captured in CONTEXT.md — this log preserves the alternatives considered.

**Date:** 2026-06-29
**Phase:** 08-demo-jogavel
**Areas discussed:** Arte/Visual, UX 'sem instrução', Conteúdo do mapa, Export build Windows, Descanso longo, Persistência, MainMenu, Som

---

## Arte/Visual da demo

| Option | Description | Selected |
|--------|-------------|----------|
| Placeholders — demo é gameplay | Retângulos coloridos já existem; foco em fluxo funcional | |
| Sprites simples pixel art | Assets básicos para player e inimigos | ✓ |
| Misturado | Player com sprite real, inimigos placeholder | |

**User's choice:** Sprites simples pixel art — free/open source (Kenney, OpenGameArt, itch.io)

---

### Origem dos sprites

| Option | Description | Selected |
|--------|-------------|----------|
| Tenho assets — importar e integrar | Sprites já prontos | |
| Criar do zero no Godot | Desenhar sprites dentro da fase | |
| Usar assets free/open source | Kenney, OpenGameArt, itch.io RPG isométrico | ✓ |

**User's choice:** Assets free/open source com licença permissiva

---

### Elementos visuais com sprite real

| Option | Description | Selected |
|--------|-------------|----------|
| Player (todas as raças) | Sprite isométrico do herói, diferenciado por raça | ✓ |
| Inimigos (tiers) | Sprites distintos por tier | ✓ |
| Tiles do mapa mundo | TileSet isométrico WorldScene | ✓ |
| Tiles da arena de combate | TileSet isométrico CombatScene | ✓ |

**User's choice:** Todos os 4 elementos

---

## UX 'sem instrução'

| Option | Description | Selected |
|--------|-------------|----------|
| Texto explicativo nas cenas | Label breve por cena (WASD, click, etc.) | |
| Tela de instruções separada | "Como Jogar" acessível no MainMenu | ✓ |
| Tutorial dirigido | Primeiro combate guiado com setas | |

**User's choice:** Tela "Como Jogar" separada

---

### Quando e como aparece

| Option | Description | Selected |
|--------|-------------|----------|
| Botão no MainMenu, texto + teclas | Manual, jogador clica para ver | |
| Aparece automático na 1ª vez | Flag FirstLaunch, antes do MainMenu | ✓ |
| Tela simples só com controles | Sem explicar regras Guri | |

**User's choice:** Automático na 1ª execução — flag GameState.FirstLaunch

---

## Conteúdo do mapa

| Option | Description | Selected |
|--------|-------------|----------|
| 1 inimigo por tier, linear | 4 EnemyControllers existentes (1 por tier) | |
| Mais inimigos, mesma progressão | 2-3 Fracos → 1-2 Médios → 1 Forte → 1 Chefe | ✓ |
| Livre, sem Chefe | Só Fraco/Médio/Forte | |

**User's choice:** Progressão completa com ~7 EnemyControllers

---

### Ao derrotar todos os inimigos

| Option | Description | Selected |
|--------|-------------|----------|
| Tela de vitória final + créditos | "DEMO COMPLETA" com menção ao RPG dos Guri | ✓ |
| Apenas popup e loop livre | Popup "Todos derrotados!", mapa vazio | |
| Volta ao MainMenu | Retorno direto sem tela especial | |

**User's choice:** Tela "DEMO COMPLETA" com botão "Voltar ao Menu"

---

### Game Over

| Option | Description | Selected |
|--------|-------------|----------|
| Game Over → volta ao MainMenu | Popup + botão "Menu Principal" (save preservado) | ✓ |
| Game Over → reload do mapa | Mesmo personagem, inimigos respawnados | |
| Game Over → recria personagem | Volta para CharacterCreation | |

**User's choice:** Game Over → MainMenu (save não resetado — jogador escolhe continuar ou nova partida)

---

## Export build Windows

| Option | Description | Selected |
|--------|-------------|----------|
| Standalone — .NET embutido | ~120MB, roda sem requisitos | ✓ |
| Assume .NET 8 instalado | Build menor, fricção para tester | |

**User's choice:** Standalone self-contained com .NET embutido

---

## Descanso longo no mapa

| Option | Description | Selected |
|--------|-------------|----------|
| Botão na UI persistente | CanvasLayer, sempre visível | |
| Tecla de atalho (ex: R) | Rápido mas não óbvio | |
| Objeto no mapa (acampamento) | Fogueira no WorldScene | ✓ |

**User's choice:** Objeto acampamento (fogueira)

---

### Interação com o acampamento

| Option | Description | Selected |
|--------|-------------|----------|
| Auto quando entra na zona | Area2D trigger, popup Sim/Não | |
| Tecla E ao chegar perto | Prompt "E — Descansar", mesmo padrão de interação | ✓ |

**User's choice:** Tecla E quando adjacente à fogueira

---

## Persistência entre sessões

| Option | Description | Selected |
|--------|-------------|----------|
| Tudo: personagem, HP, inimigos derrotados | CharacterData + HP + DefeatedEnemyIds + posição | ✓ |
| Só o personagem | Raça/classe/atributos, mapa reseta | |
| Nada — sem persistência | Demo curta, uma sessão | |

**User's choice:** Save completo por slot

---

## MainMenu — 3 Slots de Save

| Option | Description | Selected |
|--------|-------------|----------|
| Save único por playthrough | Um arquivo, sobrescreve | |
| 3 slots de save | 3 arquivos, seleção no menu | ✓ |

**User's choice:** 3 slots

---

### Informação exibida no slot

| Option | Description | Selected |
|--------|-------------|----------|
| Raça + Classe + % progresso | "Anão Guerreiro — 2/7 inimigos" | |
| Só raça e classe | "Elfo Mago" | |
| Nome + raça/classe | "Bjorn — Anão Guerreiro" | ✓ |

**User's choice:** Nome do personagem + raça/classe (CharacterData.Name já validado)

---

## Som

| Option | Description | Selected |
|--------|-------------|----------|
| Sem áudio — demo é muda | Foco em gameplay | |
| SFX básicos free/open source | Ataque, hit, miss, cura, morte | ✓ |
| SFX + trilha sonora | Maior escopo | |

**User's choice:** SFX free/open source (Kenney SFX, freesound.org CC0). Sem música de fundo.

---

## Claude's Discretion

- Arquitetura interna do SaveManager
- Formato JSON dos saves por slot
- Estrutura da tela de seleção de slot
- Pool de AudioStreamPlayer
- Posicionamento exato dos inimigos no WorldScene
- Timing/animação da tela "DEMO COMPLETA"

## Deferred Ideas

- Trilha sonora — pós-v1
- Export Linux/Mac/Web — pós-v1
- Sprites únicos por raça (arte original) — pós-v1
- Habilidades especiais do Chefe — pós-v1
