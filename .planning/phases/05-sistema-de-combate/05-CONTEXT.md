# Phase 5: Sistema de Combate - Context

**Gathered:** 2026-06-24
**Status:** Ready for planning

<domain>
## Phase Boundary

Implementar o sistema de combate turn-based completo fiel ao sistema Guri: CombatManager, iniciativa, turnos alternados (jogador ↔ inimigo), movimento grid-based, ataque d20, críticos/falhas, feedback visual e telas de vitória/derrota.

Esta fase NÃO inclui: habilidades raciais/de classe (Phase 6), múltiplos inimigos/AI avançada (Phase 7), arte real.

> ⚠️ **Success Criteria 4 do ROADMAP é inválido:** "Log exibe cada rolagem com contexto" foi superado por D-20–D-23 da Phase 1. Rolagem é oculta — jogador vê apenas outcome visual. Planner deve ignorar esse critério.

</domain>

<decisions>
## Implementation Decisions

### Ações do Jogador no Turno

- **D-01:** Três ações disponíveis por turno: **Atacar**, **Descanso Curto** (1d6 HP — REST-01) e **Fugir** (encerra combate sem vitória).
- **D-02:** Input por **botões HUD em CanvasLayer** — aparecem durante o turno do jogador, somem durante o turno do inimigo. Sem teclas de atalho nesta fase.

### HUD de Combate

- **D-03:** HUD exibe durante todo o combate: HP do jogador + HP do inimigo + indicador de turno ("SEU TURNO" / "TURNO DO INIMIGO") + **lista de iniciativa** (ordem de ação). Lista é gerada uma vez no início do combate e mantida até o fim.

### Movimento em Combate (Grid-Based)

- **D-04:** Movimento é **grid-based real** — jogador move tile a tile, cada tile consome 1 do budget.
- **D-05:** Budget de movimento por turno = **Agilidade + 2 tiles**.
- **D-06:** Seleção de tile destino via **click no tile** — requer mapeamento de coordenadas isométricas para tile (raycasting ou conversão matemática de screen → tile). Planner deve resolver implementação.
- **D-07:** Jogador pode **mover E atacar no mesmo turno** (fiel ao COMBAT-01: "1 movimento + 1 ação").
- **D-08:** Fase de movimento termina quando: budget esgotado OU jogador clica botão "Confirmar Ação" (pode mover menos tiles e ainda agir).
- **D-09:** Ataque corpo a corpo exige **adjacência** ao inimigo (tile imediatamente ao lado, incluindo diagonal isométrica).

### Iniciativa

- **D-10:** Rolagem **uma única vez** no início do combate: `1d20 + Agilidade` do jogador vs `1d20` do inimigo (sem modificador). Resultado determina quem age primeiro. Ordem exibida na lista de iniciativa do HUD antes do primeiro turno.

### Turno do Inimigo

- **D-11:** IA do inimigo (Fraco): (1) pathfind simples para o tile adjacente mais próximo do jogador; (2) se adjacente, ataca — `1d20 vs Defesa do jogador`, dano `1d4`. Delay visual de ~0.5s entre ação do inimigo e próximo turno do jogador.

### Feedback Visual

- **D-12:** Dano flutuante: **Label2D no mundo** na posição do alvo. Anima +Y por ~0.5s, depois fade out. Cores: vermelho = dano recebido pelo jogador, amarelo = dano causado no inimigo, dourado = crítico. Claude define posição de offset, timing e velocidade de animação.
- **D-13:** Hit/Miss/Crítico: MISS = texto "MISS" cinza flutuante. CRÍTICO = texto dourado maior + shake do sprite do alvo.
- **D-14:** Vantagem/Desvantagem: **ícone flutuante acima do sprite** do combatente afetado (confirma D-22 da Phase 1).

### Falha Crítica (1 Natural)

- **D-15:** Rolagem natural 1 no ataque = **dano em si mesmo (1d4)** — ataque ricocheteia. Feedback visual: número de auto-dano em cor diferente (roxo ou laranja). Claude define cor.

### Fim de Combate

- **D-16:** Inimigo HP ≤ 0 → **pop-up de vitória** ("Vitória!" com botão "Continuar"). EnemyController.QueueFree() após fechar pop-up. Volta para ExplorationMode.
- **D-17:** Jogador HP ≤ 0 → **tela de Game Over** (cena ou pop-up "Derrota!" com opção de reiniciar cena). `GetTree().ReloadCurrentScene()` ao reiniciar. GameState.Combat.CurrentHp resetado.

### Descanso

- **D-18:** Descanso curto = **ação no turno de combate** (1d6 HP de cura — REST-01). Disponível via botão HUD durante o turno do jogador.
- **D-19:** Descanso longo = **fora de combate**, botão na exploração (ExplorationMode). Recupera HP total. Limpa usos de habilidade (estrutura para Phase 6). NÃO disponível durante combate.

### Arquitetura do CombatManager

- **D-20:** `CombatManager.cs` em `Scripts/Combat/` — instanciado/ativado pelo WorldScene quando `CombatTriggered` é emitido. Substitui o stub `OnCombatTriggered`. Gerencia: estado do combate (quem é o turno, fase movimento/ação, HP do inimigo), sequência de turnos, vitória/derrota.
- **D-21:** WorldScene mantém referência ao `_enemy` (já existente). CombatManager acessa `_enemy.Data` via referência passada ao iniciar.

### Claude's Discretion

- Estrutura interna do CombatState durante combate (fase enum: Moving/Acting/EnemyTurn/etc.)
- Pathfind do inimigo (A* ou Bresenham simples — arena 10×10, obstáculos existem)
- Conversão de coordenadas screen → tile para click-to-move isométrico
- Offset e timing exatos da Label2D flutuante (posição, velocidade, duração)
- Cor do auto-dano por falha crítica
- Quantidade e granularidade dos testes xUnit (lógica de CombatManager testável sem engine)

### Folded Todos

Nenhum todo pendente identificado para esta fase.

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Regras do Sistema Guri
- `E:\Obsidian\claude brain\rupture_broken\data\sistema-guri.md` — Regras de combate: iniciativa (1d20+Agi), ataque (1d20+attr vs Def), crítico (20 natural = dano dobrado), falha (1 natural), descanso curto/longo
- `E:\Obsidian\RPG dos Guri\90 Fontes Oficiais\rpg_dos_guri_sistema_oficial.md` — Fonte oficial (nunca inventar regras sem consultar)

### Requirements e Roadmap
- `.planning/REQUIREMENTS.md` — COMBAT-01 (iniciativa, turnos), COMBAT-02 (ataque, crítico, falha), DICE-02 (vantagem/desvantagem), REST-01 (descanso curto/longo)
- `.planning/ROADMAP.md` — Phase 5 success criteria (⚠️ critério 4 inválido — ver domain acima)

### Decisões de Fases Anteriores
- `.planning/phases/01-foundation/01-CONTEXT.md` — D-05 (combate in-place na WorldScene), D-20–D-23 (rolagem oculta, feedback apenas visual/outcome)
- `.planning/phases/04-mapa-isom-trico/04-CONTEXT.md` — D-09/D-10 (signal CombatTriggered sem payload, WorldScene acessa _enemy.Data diretamente), D-06/D-07 (EnemyData, stats Fraco)

### Codebase Existente
- `Scripts/Systems/CombatState.cs` — HP atual + usos de habilidade (estrutura já em GameState.Combat)
- `Scripts/Systems/RulesEngine.cs` — CalculateMaxHp, CalculateDefense, GetAttributeModifier (reutilizar diretamente)
- `Scripts/Systems/DiceRoller.cs` — Roll(sides), RollWithAdvantage(), RollWithDisadvantage() (prontos)
- `Scripts/Systems/EnemyData.cs` — EnemyData.Fraco: Def=10, MaxHp=5, DamageDie=4
- `Scripts/Systems/GameState.cs` — GameState.Instance.Character (CharacterData) + GameState.Instance.Combat (CombatState)
- `Scripts/Combat/EnemyController.cs` — Signal CombatTriggered (sem payload); acesso a Data via referência
- `Scripts/World/WorldScene.cs` — OnCombatTriggered stub que Phase 5 substitui; _enemy referência

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- `DiceRoller` — Roll(20), RollWithAdvantage(), RollWithDisadvantage() prontos. Instanciar em CombatManager.
- `RulesEngine.CalculateDefense(character)` — Defesa do jogador já calculada.
- `RulesEngine.GetAttributeModifier(character, AttributeType.Agilidade)` — Modificador de iniciativa/movimento.
- `GameState.Instance.Combat.CurrentHp` — HP atual já persiste em GameState.
- `EnemyData.Fraco` — Stats do inimigo desta fase já definidos.
- `PlaceholderAssets.CreateSolidColorTexture()` — Para ícones de vantagem/desvantagem placeholder.

### Established Patterns
- **POCO + Godot Node separados**: Lógica de regras em POCO puro (testável xUnit), nodes Godot só para visualização. CombatManager deve seguir este padrão.
- **Signal sem payload**: EnemyController.CombatTriggered não tem payload — WorldScene acessa _enemy diretamente. Manter padrão.
- **GameState como truth**: HP atual vai em GameState.Combat.CurrentHp (já estruturado). Não criar estado paralelo.
- **Export para configuração**: Valores como AggroRadius são [Export]. CombatManager pode exportar valores como MovementBase, TurnDelay para ajuste no editor.

### Integration Points
- `WorldScene.OnCombatTriggered()` stub → Phase 5 substitui com inicialização do CombatManager.
- `PlayerController.SetPhysicsProcess(false)` já é chamado no stub — CombatManager controla isso.
- `UILayer` (autoload) — HUD de combate pode ser filho de UILayer ou CanvasLayer instanciado dinamicamente.
- `EnemyController._combatStarted = true` já previne re-trigger — não alterar.

</code_context>

<specifics>
## Specific Ideas

- Lista de iniciativa no HUD é reusável quando houver múltiplos inimigos (Phase 7) — projetar a estrutura para N combatentes mesmo que só 1 exista agora.
- Click-to-tile em isométrico: conversão de coordenadas de mouse → tile é o ponto de maior risco técnico desta fase. Planner deve incluir como tarefa explícita.
- Pop-up de vitória é simples nesta fase — Phase 8 expande com recompensas reais.
- Descanso longo na exploração prepara infra para Phase 6 (usos de habilidade resetados).

</specifics>

<deferred>
## Deferred Ideas

- Múltiplos inimigos simultâneos — Phase 7 (Inimigos e AI)
- Habilidades raciais e de classe em combate — Phase 6
- AI de inimigo complexa (patrulha, fuga, táticas) — Phase 7
- Inventário/equipamento durante combate — Out of Scope v1
- Animações de sprite reais (hit, idle, attack) — Phase 8 ou posterior
- Efeitos de partícula/flash em dano — Phase 8
- Sistema de fuga com consequências (inimigo persegue, cooldown) — pode expandir na Phase 7

</deferred>

---

*Phase: 05-sistema-de-combate*
*Context gathered: 2026-06-24*
