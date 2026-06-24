# Phase 5: Sistema de Combate - Discussion Log

> **Audit trail only.** Do not use as input to planning, research, or execution agents.
> Decisions are captured in CONTEXT.md — this log preserves the alternatives considered.

**Date:** 2026-06-24
**Phase:** 05-sistema-de-combate
**Areas discussed:** Turno do Jogador (Ações/UI), Movimento em Combate, Feedback Visual, Falha Crítica e Fim de Combate, Iniciativa, Turno do Inimigo, Descanso

---

## Turno do Jogador — Ações e UI

| Option | Description | Selected |
|--------|-------------|----------|
| Atacar + Descanso Curto | Apenas 2 ações: atacar e descanso curto | |
| Atacar + Descanso Curto + Fugir | 3 ações: atacar, descanso curto, fugir | ✓ |
| Só Atacar | Apenas ataque nesta fase | |

**User's choice:** Atacar + Descanso Curto + Fugir
**Notes:** Fuga encerra combate sem vitória.

---

| Option | Description | Selected |
|--------|-------------|----------|
| Botões HUD sobrepostos na tela | CanvasLayer com botões, aparecem/somem por turno | ✓ |
| Teclas de atalho | A/D/F sem UI visual | |
| Botões HUD + teclas | Ambos simultaneamente | |

**User's choice:** Botões HUD sobrepostos (Recomendado)

---

| Option | Description | Selected |
|--------|-------------|----------|
| HP jogador + HP inimigo + indicador de turno | Info essencial | |
| Só HP jogador + indicador | HP inimigo oculto | |
| HP ambos + turno + lista de iniciativa | Inclui ordem de ação | ✓ |

**User's choice:** HP ambos + turno + lista de iniciativa

---

## Movimento em Combate

| Option | Description | Selected |
|--------|-------------|----------|
| Abstrato — só ação importa | Sem movimento real em combate | |
| WASD livre antes da ação | Movimento via WASD, depois confirma ação | |
| Grid-based com range | Movimento real tile a tile com budget | ✓ |

**User's choice:** Grid-based com range

---

| Option | Description | Selected |
|--------|-------------|----------|
| 3 tiles | Budget fixo | |
| Agilidade + 2 tiles | Budget variável por personagem | ✓ |
| 1 tile (adjacente) | Budget mínimo | |

**User's choice:** Agilidade + 2 tiles

---

| Option | Description | Selected |
|--------|-------------|----------|
| WASD move tile a tile | Input familiar, sem novo sistema | |
| Click no tile de destino | Requer raycasting isométrico | ✓ |

**User's choice:** Click no tile de destino
**Notes:** Ponto de maior complexidade técnica — planner deve incluir como tarefa explícita.

---

| Option | Description | Selected |
|--------|-------------|----------|
| Mover E atacar no mesmo turno | Fiel ao COMBAT-01 | ✓ |
| Mover OU atacar | Escolha entre um dos dois | |

**User's choice:** Mover então atacar (Recomendado)

---

| Option | Description | Selected |
|--------|-------------|----------|
| Automático ao esgotar / botão confirmar | Pode mover menos e agir | ✓ |
| Timer por turno | Tempo real dentro do turno | |

**User's choice:** Automático ao esgotar ou confirmar com botão

---

| Option | Description | Selected |
|--------|-------------|----------|
| Sim, adjacente | Ataque só funciona lado a lado com inimigo | ✓ |
| Não — range livre | Ataque de qualquer distância | |

**User's choice:** Sim, adjacente (Recomendado)

---

## Feedback Visual

| Option | Description | Selected |
|--------|-------------|----------|
| Label2D sobe e desaparece | Animação no mundo, cores por tipo | ✓ |
| Label no HUD | Texto no canto da tela | |
| Sem dano flutuante | Contradiz D-21 | |

**User's choice:** Label2D sobe e desaparece (Recomendado)
**Notes:** Vermelho = dano recebido, amarelo = dano causado, dourado = crítico. Timing/posição a cargo do Claude.

---

| Option | Description | Selected |
|--------|-------------|----------|
| Texto + shake do sprite | MISS cinza + CRÍTICO dourado maior + shake | ✓ |
| Só o número | Sem texto adicional | |
| Flash de cor no sprite | Sprite pisca por tipo | |

**User's choice:** Texto + shake do sprite (Recomendado)

---

| Option | Description | Selected |
|--------|-------------|----------|
| Sobre o sprite do combatente afetado | Ícone flutuante acima do sprite | ✓ |
| No HUD de combate | Texto na barra lateral | |
| Claude decide | Sem preferência | |

**User's choice:** Sobre o sprite do combatente afetado (Recomendado)

---

## Falha Crítica e Fim de Combate

| Option | Description | Selected |
|--------|-------------|----------|
| Perde próximo turno | Flag skipNextTurn | |
| Dano em si mesmo (1d4) | Ataque ricocheteia | ✓ |
| Inimigo ataca imediatamente | Ataque bônus fora de ordem | |

**User's choice:** Dano em si mesmo (1d4)

---

| Option | Description | Selected |
|--------|-------------|----------|
| Inimigo desaparece, volta para exploração | QueueFree + retorna modo exploração | |
| Tela de vitória/recompensa | Pop-up com botão continuar | ✓ |

**User's choice:** Tela de vitória/recompensa

---

| Option | Description | Selected |
|--------|-------------|----------|
| Recarrega a cena | ReloadCurrentScene() | |
| Tela de Game Over | Pop-up/cena de derrota com reiniciar | ✓ |
| HP nunca chega a 0 | Floor de 1 HP | |

**User's choice:** Tela de Game Over

---

## Iniciativa

| Option | Description | Selected |
|--------|-------------|----------|
| Lista visível — rola uma vez, mostra ordem | 1d20+Agi vs 1d20, exibe antes do turno 1 | ✓ |
| Sem exibir resultado | Só indica quem age primeiro | |

**User's choice:** Lista de iniciativa visível (Recomendado)

---

## Turno do Inimigo

| Option | Description | Selected |
|--------|-------------|----------|
| Move em direção ao jogador, ataca se adjacente | Pathfind simples + ataque | ✓ |
| Só ataca se já adjacente | Sem movimento de IA | |

**User's choice:** Move em direção ao jogador, ataca se adjacente (Recomendado)
**Notes:** Delay visual ~0.5s antes da ação do inimigo.

---

## Descanso

| Option | Description | Selected |
|--------|-------------|----------|
| Fora de combate — botão na exploração | Descanso longo na ExplorationMode | ✓ |
| Menu de pausa com opção de descanso | ESC → pausa → descanso | |
| Descanso longo só na Phase 6 | Adiar para quando habilidades existirem | |

**User's choice:** Fora de combate — botão na exploração (Recomendado)
**Notes:** Descanso curto é ação de combate. Descanso longo é fora de combate, limpa usos de habilidade para Phase 6.

---

## Claude's Discretion

- Estrutura interna do state machine de fases do turno
- Pathfind do inimigo (A* ou Bresenham simples)
- Conversão de coordenadas screen → tile para click-to-move isométrico
- Offset, timing e velocidade da Label2D flutuante
- Cor do auto-dano por falha crítica

## Deferred Ideas

- Múltiplos inimigos e AI avançada → Phase 7
- Habilidades raciais/classe em combate → Phase 6
- AI complexa com táticas → Phase 7
- Animações reais e efeitos de partícula → Phase 8
