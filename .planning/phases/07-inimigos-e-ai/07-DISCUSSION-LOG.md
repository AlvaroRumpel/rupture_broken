# Phase 7: Inimigos e AI - Discussion Log

> **Audit trail only.** Do not use as input to planning, research, or execution agents.
> Decisions are captured in CONTEXT.md — this log preserves the alternatives considered.

**Date:** 2026-06-28
**Phase:** 07-inimigos-e-ai
**Areas discussed:** Composição dos Encontros, Ordem de Turnos, HUD Múltiplos Inimigos, Stats do Chefe, Tiers na WorldScene, Diferenciação Visual, Fuga, Descanso Curto

---

## Composição dos Encontros

| Option | Description | Selected |
|--------|-------------|----------|
| Sempre 2 inimigos | 1 do tier + 1 Fraco | |
| Sempre 3 inimigos | 1 do tier + 2 Fracos | ✓ |
| Configurável por encontro | Número e tier via [Export] | |

**User's choice:** Sempre 3 inimigos (1 do tier que triggerou + 2 Fracos)

---

| Option | Description | Selected |
|--------|-------------|----------|
| WorldScene passa tier via GameState | EnemyController salva tier antes da transição | ✓ |
| CombatScene.tscn com 3 nodos pré-configurados | Tiers definidos no editor | |
| Hardcoded todos Fracos | Sem tiers em Phase 7 | |

**User's choice:** WorldScene → GameState → CombatScene (tier salvo, CombatScene spawna)

---

| Option | Description | Selected |
|--------|-------------|----------|
| Posições hardcoded | 3 tiles fixos no lado oposto | ✓ |
| Aleatórias na metade do mapa | Spawn dinâmico de posições | |

**User's choice:** Posições hardcoded

---

## Ordem de Turnos

| Option | Description | Selected |
|--------|-------------|----------|
| Grupo | Todos inimigos agem juntos após o jogador | |
| Individual | Cada inimigo tem slot próprio na iniciativa | ✓ |

**User's choice:** Iniciativa individual — cada combatente tem seu próprio slot na ordem

---

| Option | Description | Selected |
|--------|-------------|----------|
| 1d20 sem modificador (todos inimigos) | Igual ao atual | ✓ |
| 1d20 + modificador por tier | Inimigos com Agilidade diferente | |

**User's choice:** 1d20 sem modificador para todos os inimigos

---

| Option | Description | Selected |
|--------|-------------|----------|
| Remove da ordem, combate continua | Morte → QueueFree, próximo slot | ✓ |
| Popup de mini-vitória por inimigo | Feedback por morte | |

**User's choice:** Remove da ordem imediatamente, combate continua até todos morrerem

---

## HUD com Múltiplos Inimigos

| Option | Description | Selected |
|--------|-------------|----------|
| Lista de iniciativa expandida com HP | HP de cada combatente na lista existente | ✓ |
| Label flutuante acima do sprite | HP no mundo, acima do sprite | |
| Só inimigo ativo exibe HP | HP aparece apenas do inimigo no turno | |

**User's choice:** Lista de iniciativa expandida com HP de cada combatente

---

| Option | Description | Selected |
|--------|-------------|----------|
| Modo mira existente expandido | GetAttackableCells() retorna todos adjacentes | ✓ |
| Próximo inimigo na lista automaticamente | Sem seleção manual de alvo | |

**User's choice:** Modo mira expandido — player clica no inimigo adjacente desejado

---

## Stats do Chefe

| Option | Description | Selected |
|--------|-------------|----------|
| Def 18, HP 30, 1d8+2 | Boss visivelmente mais forte | |
| Def 16, HP 22, 1d8 (mínimos) | Valores mínimos do requirement | ✓ |
| Def 18, HP 25, 1d10 | Dado maior, mais imprevisível | |

**User's choice:** Def 16, HP 22, DamageDie d8 — mínimos definidos em REQUIREMENTS.md

---

| Option | Description | Selected |
|--------|-------------|----------|
| Só stats maiores | Sem habilidade especial | ✓ |
| Vantagem nos ataques | Boss usa 2d20, pega maior | |
| Dois ataques por turno | Boss ataca duas vezes | |

**User's choice:** Sem habilidade especial — Chefe = bloco de stats com valores maiores

---

## Tiers na WorldScene

| Option | Description | Selected |
|--------|-------------|----------|
| 4 EnemyControllers (um por tier) | Todos os tiers representados no mapa | ✓ |
| 2 EnemyControllers (Fraco e Médio) | Subconjunto para Phase 7 | |
| 1 EnemyController, mudar tier via Export | WorldScene simples | |

**User's choice:** 4 EnemyControllers no mapa, cada um com [Export] EnemyTier

---

## Diferenciação Visual

| Option | Description | Selected |
|--------|-------------|----------|
| Cores diferentes de placeholder | Fraco/Médio/Forte/Chefe por cor | ✓ |
| Tamanhos diferentes de sprite | Diferenciação por tamanho | |
| Label de nome acima do sprite | Texto identificando o tier | |

**User's choice:** Cores de placeholder diferentes por tier

---

## Fuga com Múltiplos Inimigos

| Option | Description | Selected |
|--------|-------------|----------|
| Só o triggerer some | EnemyController entra em DefeatedEnemyIds | |
| Triggerer volta ao mapa | Fuga sem consequência — re-aggro possível | ✓ |

**User's choice:** Triggerer volta ao mapa após fuga. Somente vitória completa remove o inimigo.

---

## Descanso Curto

| Option | Description | Selected |
|--------|-------------|----------|
| Manter igual (Phase 5) | Sem mudança em Phase 7 | ✓ |
| Remover o botão de descanso curto | Phase 7 inclui remoção | |

**User's choice:** Manter. A ideia de remover foi anotada como deferida.
**Notes:** Usuário disse "não estou vendo utilidade pra ele" mas concordou em não mudar em Phase 7.

---

## Claude's Discretion

- Refactor de `_enemy` → `_enemies` (List<EnemyController>) no CombatManager
- Refactor do signal `HpChanged` para múltiplos inimigos
- Enum EnemyTier e fábricas EnemyData por tier
- Estrutura de tests xUnit para multi-enemy

## Deferred Ideas

- Remoção do descanso curto do combate — revisão na transição ou Phase 8
- Habilidades especiais do Chefe — Phase 8 ou pós-v1
- Stats com modificadores de Agilidade por tier de inimigo
