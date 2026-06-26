# Phase 6: Habilidades e Poderes - Discussion Log

> **Audit trail only.** Do not use as input to planning, research, or execution agents.
> Decisions are captured in CONTEXT.md — this log preserves the alternatives considered.

**Date:** 2026-06-26
**Phase:** 06-habilidades-e-poderes
**Areas discussed:** Ativação via HUD, Magia Arcana, Reflexo Élfico + Oportunista, UI de disponibilidade

---

## Ativação via HUD

| Option | Description | Selected |
|--------|-------------|----------|
| 2 botões fixos na barra de ações | Barra já tem 4 botões; adiciona mais 2 ao lado | |
| Seção separada 'Habilidades' no HUD | Linha nova abaixo da barra de ações | ✓ |
| Botão único 'Habilidades' que expande | Submenu com os poderes disponíveis | |

**User's choice:** Seção separada "Habilidades" abaixo da barra de ações principal

| Option | Description | Selected |
|--------|-------------|----------|
| Sim, consome a ação | Fiel ao sistema Guri: 1 ação por turno | ✓ |
| Depende: algumas são bonus action | Passivos/reativos não consomem ação | |

**User's choice:** Ativar habilidade consome HasActed = true (exceto reativos)

| Option | Description | Selected |
|--------|-------------|----------|
| Some no turno do inimigo | Consistente com barra de ações atual | |
| Permanece visível mas desabilitada | Sempre visível para referência, cinza quando inativo | ✓ |

**User's choice:** Seção permanece visível mas desabilitada fora do turno relevante

| Option | Description | Selected |
|--------|-------------|----------|
| Na seção Habilidades, no turno do inimigo | Botão ativo durante turno do inimigo | ✓ |
| Sempre visível, clica quando necessário | Botão sempre ativo quando disponível | |
| Você decide | Claude define fluxo mais simples | |

**User's choice:** Reativos aparecem na seção Habilidades, durante turno do inimigo

| Option | Description | Selected |
|--------|-------------|----------|
| Poder substitui Atacar | Entra em modo mira diretamente | |
| Poder é buff, ainda precisa clicar Atacar | Dois passos | |
| Depende do poder | Ofensivos substituem, defensivos são separados | ✓ |

**User's choice:** Depende do poder — ofensivos substituem Atacar, defensivos/reativos são separados

---

## Magia Arcana (Mago)

| Option | Description | Selected |
|--------|-------------|----------|
| Dano mágico direto (simples 1d6, forte 2d8) | Simples e direto, sem adjacência | ✓ |
| Simples = dano, forte = efeito especial | Diferencia com imobilização ou área | |
| Você decide os efeitos | Claude define efeitos fiel ao Guri | |

**User's choice:** Simples = 1d6 dano mágico; Forte = 2d8 dano mágico

| Option | Description | Selected |
|--------|-------------|----------|
| Não, ataca à distância | Magia de qualquer tile da arena | ✓ |
| Sim, mesmo alcance do ataque físico | Mesma lógica, menos interessante | |

**User's choice:** Magia ataca à distância, sem verificação de adjacência

| Option | Description | Selected |
|--------|-------------|----------|
| 2 botões separados: 'Magia Simples' e 'Magia Forte' | Contador próprio por tipo | ✓ |
| 1 botão automático | Usa simples primeiro, forte quando esgotadas | |
| 1 botão com submenu | Mais controle, mais cliques | |

**User's choice:** 2 botões separados com contador individual

| Option | Description | Selected |
|--------|-------------|----------|
| Sim, mesmo fluxo do Atacar | Modo mira, reutiliza código existente | ✓ |
| Não precisa de mira, aplica direto | Com 1 inimigo, mira é desnecessária | |

**User's choice:** Magia usa modo mira (inimigo vermelho em qualquer tile)

| Option | Description | Selected |
|--------|-------------|----------|
| Acerta automaticamente | Mais simples para v1 | |
| Roll d20 + Intelecto vs Defesa | Fiel ao sistema Guri | ✓ |
| Você decide | Claude define abordagem | |

**User's choice:** Roll d20 + Intelecto vs Defesa (fiel ao Guri)

---

## Reflexo Élfico + Oportunista

| Option | Description | Selected |
|--------|-------------|----------|
| Janela após o inimigo decidir atacar, antes do dano | Dramático, pausa manual | ✓ |
| Pré-ativa no turno do jogador | Mais simples, sem janela reativa | |
| Você decide o timing | Claude define fluxo mais simples | |

**User's choice:** Janela manual após roll do inimigo, antes do dano. Sem timer — jogo congela aguardando.

| Option | Description | Selected |
|--------|-------------|----------|
| Primeiro turno do combate | Inimigo surpreendido no início | ✓ |
| Quando jogador age antes (alta iniciativa) | Usa dado de iniciativa existente | |
| Botão manual sem cooldown | Jogador decide quando é "surpresa" | |

**User's choice:** Oportunista ativa automaticamente no primeiro ataque do primeiro turno do combate

| Option | Description | Selected |
|--------|-------------|----------|
| Mesma janela reativa que Reflexo Élfico | Reutiliza mecanismo | ✓ |
| Pré-ativa no turno do jogador | Mais simples | |

**User's choice:** Corpo de Pedra usa a mesma janela reativa que Reflexo Élfico

| Option | Description | Selected |
|--------|-------------|----------|
| Janela manual: botão + Continuar | Sem timer, sem pressão | ✓ |
| Timer visual (3 segundos) | Mais tensão, mais complexo | |
| Você decide | Claude define mais simples | |

**User's choice:** Janela manual sem timer — botão reativo + "Continuar"

| Option | Description | Selected |
|--------|-------------|----------|
| Substitui Atacar (modo mira com +1d4) | Um clique, uma ação | |
| Buff antes de Atacar (+1d4 no próximo ataque) | Dois passos — ativa buff, depois Atacar | ✓ |

**User's choice:** Fúria Orc = buff antes de Atacar

| Option | Description | Selected |
|--------|-------------|----------|
| Antes de qualquer roll (ataque ou defesa) | Versatilidade total | |
| Só no turno do jogador, para atacar com +2 | Simplifica | ✓ |
| Você decide | Claude consulta vault | |

**User's choice:** Determinação Humana = +2 no próximo ataque, só no turno do jogador

---

## UI de Disponibilidade

| Option | Description | Selected |
|--------|-------------|----------|
| Botão desabilitado + texto '(Usado)' | Mais claro e acessível | ✓ |
| Botão desabilitado sem texto extra | Só cor cinza | |

**User's choice:** Botão cinza + label muda para "[Nome] (Usado)"

| Option | Description | Selected |
|--------|-------------|----------|
| Nome exato da habilidade | "Golpe Poderoso", "Fúria Orc" | ✓ |
| Tipo genérico + nome | "[Racial] Fúria Orc" | |

**User's choice:** Nome exato da habilidade no botão

| Option | Description | Selected |
|--------|-------------|----------|
| Botão volta automaticamente ao iniciar novo combate | CombatManager.Initialize() reseta e atualiza UI | ✓ |
| Não precisa ser explícito | Jogador percebe naturalmente | |

**User's choice:** Reset explícito ao iniciar combate

| Option | Description | Selected |
|--------|-------------|----------|
| Aplica diretamente no jogador | Nesta fase só existe 1 aliado | |
| Modo mira (forward-compat Phase 7) | Seleciona alvo, hoje só o próprio jogador | ✓ |

**User's choice:** Cura Sagrada entra em modo mira (forward-compat para múltiplos aliados em Phase 7)

---

## Claude's Discretion

- Estrutura interna: AbilityManager vs lógica inline no CombatManager
- Feedback visual de buff ativo (borda brilhante, cor do botão)
- Nomes exatos dos signals de habilidade
- Granularidade de testes xUnit para lógica de habilidades

## Deferred Ideas

- Cura Sagrada em múltiplos aliados — Phase 7
- Magias com efeito de área — Phase 7+
- Animações de ativação de habilidades — Phase 8
