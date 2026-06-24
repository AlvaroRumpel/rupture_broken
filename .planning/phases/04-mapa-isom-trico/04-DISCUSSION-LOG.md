# Phase 4: Mapa Isométrico - Discussion Log

> **Audit trail only.** Do not use as input to planning, research, or execution agents.
> Decisions are captured in CONTEXT.md — this log preserves the alternatives considered.

**Date:** 2026-06-24
**Phase:** 04-mapa-isom-trico
**Areas discussed:** Tamanho e layout do mapa, Inimigo placeholder no mapa, Resposta ao trigger em Phase 4, Visual do personagem (cor por raça, flip, y-sort)

---

## Tamanho e Layout do Mapa

| Option | Description | Selected |
|--------|-------------|----------|
| Arena pequena (10×10 tiles) | Rápido de configurar, foco em validar movimentação + colisão + trigger. Expansível em Phase 8. | ✓ |
| Mapa exploratório médio (20×20 tiles) | Mais espaço para explorar, corredor com obstáculos variados. Mais trabalho de layout. | |
| Claude decide | O tamanho e layout fica a critério da implementação. | |

**User's choice:** Arena pequena (10×10 tiles)

---

| Option | Description | Selected |
|--------|-------------|----------|
| Tiles de parede hardcoded na cena | Borda perimetral + 2-3 obstáculos internos fixos definidos no editor Godot. | |
| Padrão programático (grid procedural) | Script preenche a grade com tiles de piso/parede seguindo uma lógica. | ✓ |
| Claude decide | Critério de implementação. | |

**User's choice:** Padrão programático (grid procedural)

---

| Option | Description | Selected |
|--------|-------------|----------|
| Borda perimetral + obstáculos aleatórios internos | Paredes na borda toda + ~20% dos tiles internos vira obstáculo. | ✓ |
| Padrão fixo por seed | Seed determinística produz o mesmo mapa sempre. | |
| Claude decide a lógica | Desde que borda bloqueie saída e haja alguns obstáculos internos. | |

**User's choice:** Borda perimetral + obstáculos aleatórios internos

---

| Option | Description | Selected |
|--------|-------------|----------|
| Zoom fixo — Claude decide o valor | Valor adequado para mapa 10×10 na tela 1920×1080. | |
| Zoom ajustável pelo jogador (scroll do mouse) | Jogador pode aproximar/afastar. | ✓ |
| Zoom fixo — eu escolho o valor | Usuário especifica o zoom. | |

**User's choice:** Zoom ajustável por scroll do mouse

---

| Option | Description | Selected |
|--------|-------------|----------|
| Claude decide os limites | Min/max zoom razoáveis ex: 0.5× a 2×. | ✓ |
| Quero definir os limites | Usuário especifica o range. | |

**User's choice:** Claude decide os limites

---

## Inimigo Placeholder no Mapa

| Option | Description | Selected |
|--------|-------------|----------|
| Sprite colorido estático com Area2D | Retângulo vermelho (PlaceholderAssets) parado no mapa. Area2D circular detecta o jogador. | ✓ |
| Patrulha ida-e-volta simples | Inimigo move entre dois pontos. AI básica pertence mais a Phase 7. | |
| Claude decide | Desde que haja um node visível que detecta entrada do jogador. | |

**User's choice:** Sprite colorido estático com Area2D

---

| Option | Description | Selected |
|--------|-------------|----------|
| 1 inimigo | Suficiente para validar o trigger. Fácil de posicionar no centro. | ✓ |
| 2-3 inimigos | Mais próximo do gameplay real. Mas combate não existe ainda. | |

**User's choice:** 1 inimigo no centro da arena

---

| Option | Description | Selected |
|--------|-------------|----------|
| Claude decide o raio | Raio visível no gameplay sem ser enorme. Ex: 128px. Ajustável por [Export]. | ✓ |
| Raio visível como círculo no mapa | Desenha o raio como debug shape sempre visível. | |
| Quero definir o raio | Usuário especifica o valor. | |

**User's choice:** Claude decide o raio (export no node)

---

| Option | Description | Selected |
|--------|-------------|----------|
| Sim, carrega stats de Fraco | EnemyData POCO com Tier Fraco (Def 10, HP 5, dano 1d4). Phase 5 usa esses dados. | ✓ |
| Não, só visual — stats em Phase 7 | Node puramente visual em Phase 4. | |

**User's choice:** Sim, EnemyController carrega EnemyData com stats de Fraco

---

## Resposta ao Trigger em Phase 4

| Option | Description | Selected |
|--------|-------------|----------|
| Log de debug + freeze do movimento | GD.Print + congelar input do jogador. Claro que o trigger funcionou. Fácil de substituir em Phase 5. | ✓ |
| Só log de debug | GD.Print sem alterar nada. Jogador continua movendo. | |

**User's choice:** Log de debug + freeze do movimento do jogador

---

| Option | Description | Selected |
|--------|-------------|----------|
| Signal Godot emitido pelo EnemyController | EnemyController emite `CombatTriggered(EnemyData enemy)`. WorldScene assina. Phase 5 conecta CombatManager. | ✓ |
| GameState.PendingCombat flag | EnemyController seta flag no GameState. Phase 5 lê ao iniciar. Mais simples, mais acoplado. | |

**User's choice:** Signal `CombatTriggered(EnemyData enemy)` no EnemyController

---

## Visual do Personagem — Cor por Raça

| Option | Description | Selected |
|--------|-------------|----------|
| Cor por raça | PlayerController lê GameState.Character.Race e usa cor da raça. Consistente com wizard. | ✓ |
| Azul fixo (manter atual) | Mais simples, mas jogador não vê a raça refletida no mapa. | |

**User's choice:** Cor por raça via PlaceholderAssets

---

## Flip de Sprite

| Option | Description | Selected |
|--------|-------------|----------|
| Flip quando move para esquerda/baixo-esquerda | Sprite espelha quando componente X do movimento isométrico é negativo. | ✓ |
| Sem flip | Sprite sempre voltado para direita. Placeholder retangular não precisa de direção. | |

**User's choice:** Flip horizontal quando `isoDirection.X < 0`

---

## Y-Sorting e Profundidade

| Option | Description | Selected |
|--------|-------------|----------|
| Y-sort no WorldScene — Claude ajusta | TileMapLayer e Player já têm y_sort_enabled=true. EnemyController também recebe. Claude ajusta pivot. | ✓ |
| Sem preocupação com y-sort agora | Placeholder não tem profundidade visível. Ignorar para Phase 4. | |

**User's choice:** Y-sort ativo em todos os nodes, Claude ajusta origin/pivot

---

## Claude's Discretion

- Zoom min/max e velocidade do scroll
- Raio exato do aggro (exportável via [Export])
- Localização de EnemyData.cs no namespace
- Geometria de colisão isométrica dos tiles de parede
- Lógica de distribuição aleatória de obstáculos internos
- Cor específica por raça no PlayerController
- Quantidade de testes xUnit para lógica testável sem engine

## Deferred Ideas

- Múltiplos mapas — Phase 8
- AI de patrulha — Phase 7
- 2-3 inimigos simultâneos — Phase 7
- Arte real de sprites — fases posteriores
