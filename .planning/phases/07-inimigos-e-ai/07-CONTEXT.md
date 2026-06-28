# Phase 7: Inimigos e AI - Context

**Gathered:** 2026-06-28
**Status:** Ready for planning

<domain>
## Phase Boundary

Adicionar 4 tiers de inimigo (Fraco/Médio/Forte/Chefe) com stats Guri corretos, AI básica, e suporte a 3 inimigos simultâneos em combate com iniciativa individual e remoção de mortos da ordem de turnos.

Esta fase NÃO inclui: habilidades especiais do Chefe, arte de sprites reais, sistema de progressão de nível, ou economia de recompensas.

</domain>

<decisions>
## Implementation Decisions

### Composição dos Encontros

- **D-01:** Sempre **3 inimigos por combate**: 1 do tier que triggerou o combate + 2 Fracos como companheiros.
- **D-02:** **WorldScene → GameState → CombatScene**: ao disparar combate, EnemyController salva seu tier em `GameState.PendingEncounterTier`. CombatScene lê e spawna os 3 inimigos dinamicamente.
- **D-03:** **Posições hardcoded**: CombatScene posiciona os 3 inimigos em 3 tiles fixos no lado oposto ao jogador na arena. Sem spawn dinâmico de posições.

### EnemyControllers na WorldScene

- **D-04:** **4 EnemyControllers no mapa** — um por tier (Fraco, Médio, Forte, Chefe). Cada com `[Export] EnemyTier` para configurar tier no editor Godot.
- **D-05:** **Diferenciação visual por cor** (placeholder): Fraco = vermelho claro, Médio = laranja, Forte = vermelho escuro, Chefe = roxo. Usando `PlaceholderAssets.CreateSolidColorTexture()` existente.

### Ordem de Turnos (Múltiplos Inimigos)

- **D-06:** **Iniciativa individual** por combatente: jogador rola `1d20 + Agilidade`, cada inimigo rola `1d20` (sem modificador). Ordem de ação = decrescente por resultado.
- **D-07:** **Empate de iniciativa**: jogador vence empate com qualquer inimigo. Inimigos empatados entre si são desempatados por index na lista.
- **D-08:** **Morte → removido da ordem**: quando inimigo tem HP ≤ 0, é removido da lista de turnos e QueueFree'd do nó. Combate continua com os restantes.
- **D-09:** **Vitória = todos os inimigos mortos**: combate encerra (popup "Vitória!") somente quando todos os 3 inimigos têm HP ≤ 0.

### HUD com Múltiplos Inimigos

- **D-10:** **Lista de iniciativa expandida** com HP de cada combatente. Cada linha: `[Nome] HP X/MaxX`. Inimigos mortos são removidos da lista ao morrer. Lista gerada no início do combate com a ordem de iniciativa.
- **D-11:** **Modo mira existente expandido**: `GetAttackableCells()` retorna todos os inimigos adjacentes (não só 1). Player clica no inimigo adjacente desejado para atacar. Mesma lógica de highlight vermelho do modo mira atual.

### Stats dos Tiers de Inimigo

- **D-12:** **Fraco**: Def 10, HP 5, DamageDie d4 (já existe em `EnemyData.Fraco`)
- **D-13:** **Médio**: Def 12, HP 10, DamageDie d6
- **D-14:** **Forte**: Def 14, HP 16, DamageDie d8
- **D-15:** **Chefe**: Def 16, HP 22, DamageDie d8 — sem habilidade especial; diferença é só nos stats

### Fuga com Múltiplos Inimigos

- **D-16:** **Fuga não remove o triggerer do mapa**: ao clicar "Fugir", combate encerra mas o EnemyController que disparou o combate **volta ao mapa** (não entra em `DefeatedEnemyIds`). Jogador pode ser re-agredido ao re-entrar no raio de aggro. Somente **vitória completa** (todos os 3 inimigos mortos) marca o triggerer como derrotado.

### Descanso Curto

- **D-17:** Descanso curto mantido igual ao Phase 5 — sem mudança. Cura 1d6 HP, consome ação do turno.

### Claude's Discretion

- Refactor `CombatManager._enemy` → `List<EnemyController> _enemies`; `_state.EnemyCurrentHp` → `Dictionary<EnemyController, int>` ou lista paralela
- Refactor signal `HpChanged` para suportar múltiplos inimigos (array ou re-emit por inimigo)
- Enum `EnemyTier { Fraco, Medio, Forte, Chefe }` em `EnemyData`; `EnemyController` tem `[Export] EnemyTier Tier`
- `EnemyData.Medio`, `EnemyData.Forte`, `EnemyData.Chefe` como fábricas estáticas
- `IsWalkable()`: tiles de todos os inimigos vivos bloqueados (não só 1)
- `IsWalkableForEnemy()`: bloqueado por player + outros inimigos
- Testes xUnit para lógica de multi-enemy (iniciativa, remoção de mortos, vitória coletiva)

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Regras do Sistema Guri
- `E:\Obsidian\claude brain\rupture_broken\data\sistema-guri.md` — Stats de inimigos por tier; sistema de combate (iniciativa, ataque, dano)
- `E:\Obsidian\RPG dos Guri\90 Fontes Oficiais\rpg_dos_guri_sistema_oficial.md` — Fonte oficial (nunca inventar stats sem consultar)

### Requirements e Roadmap
- `.planning/REQUIREMENTS.md` — ENEMY-01 (4 tiers com stats Guri), ENEMY-02 (AI básica)
- `.planning/ROADMAP.md` — Phase 7 success criteria (4 itens)

### Decisões de Fases Anteriores
- `.planning/phases/05-sistema-de-combate/05-CONTEXT.md` — D-11 (AI inimigo: pathfind + ataque adjacente), D-16 (vitória: popup + QueueFree), D-17/D-20 (fuga via LastCombatWasFlee), D-05 (budget movimento Agi+2)
- `.planning/phases/06-habilidades-e-poderes/06-CONTEXT.md` — D-07 (Cura Sagrada com forward-compat para múltiplos alvos)

### Codebase Existente (Point de Partida)
- `Scripts/Systems/EnemyData.cs` — `EnemyData.Fraco` já existe; adicionar Médio/Forte/Chefe
- `Scripts/Combat/EnemyAI.cs` — `NextStep`, `FindPath`, `ReachableCells`, `IsAdjacentTo` — todos POCO prontos, sem mudança
- `Scripts/Combat/EnemyController.cs` — Adicionar `[Export] EnemyTier`, salvar em `GameState.PendingEncounterTier` antes de emitir `CombatTriggered`
- `Scripts/Combat/CombatManager.cs` — Refactor principal: `_enemy` → `_enemies`, multi-enemy turn loop, `GetAttackableCells()` multi-enemy, `GetEnemyCellPublic()` por índice
- `Scripts/Systems/GameState.cs` — Adicionar `PendingEncounterTier` para passar tier WorldScene → CombatScene

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- `EnemyAI.NextStep(enemy, player, isWalkable)` — pathfind greedy 8-direções; POCO, sem mudança
- `EnemyAI.FindPath(origin, target, budget, isWalkable)` — BFS com reconstrução de caminho; reutilizado no turno de cada inimigo
- `EnemyAI.IsAdjacentTo(a, b)` — verificação de adjacência; reutilizado para cada inimigo
- `EnemyAI.ReachableCells(origin, budget, isWalkable)` — highlights de movimento; sem mudança
- `DiceRoller.Roll(sides)` — usado na iniciativa de cada inimigo
- `PlaceholderAssets.CreateSolidColorTexture()` — para cores de placeholder por tier
- `CombatManager.GetAttackableCells()` — já tem comentário "forward-compat para múltiplos inimigos"
- `CombatManager.LastCombatWasFlee` — diferencia fuga de derrota (D-16: fuga não remove triggerer)

### Established Patterns
- **POCO + Node separados**: EnemyAI é POCO puro, CombatManager é Node Godot. Manter separação.
- **Signal sem payload**: `CombatTriggered` não tem payload — WorldScene/CombatScene leem dados via GameState. Seguir para `PendingEncounterTier`.
- **GameState como verdade**: tier do encontro, HP dos inimigos — tudo em GameState, não em estado local
- **async void + ToSignal**: padrão já usado no turno do inimigo; loop de múltiplos inimigos pode usar o mesmo padrão

### Integration Points
- `WorldScene.OnCombatTriggered()`: salvar `GameState.PendingEncounterTier` antes de chamar `SceneManager.GoCombat()`
- `CombatScene._Ready()`: ler `GameState.PendingEncounterTier`, instanciar 3 EnemyControllers nas posições hardcoded, passar `List<EnemyController>` para `CombatManager.Initialize()`
- `CombatManager.Initialize()`: assinatura muda para aceitar `List<EnemyController>`; rolar iniciativa individual para cada inimigo
- `CombatHUD`: atualizar lista de iniciativa com HP de cada combatente via novo signal multi-enemy
- `GameState.DefeatedEnemyIds`: adicionar triggerer ID **somente** em vitória (não em fuga)

</code_context>

<specifics>
## Specific Ideas

- `GetAttackableCells()` já tem o comentário "forward-compat para múltiplos inimigos" — é literalmente o ponto de extensão planejado desde Phase 5.
- `StartEnemyTurn()` atual usa `await ToSignal(timer)` — para múltiplos inimigos, o loop de turnos de inimigos pode iterar sobre a lista e chamar um `ExecuteEnemyTurn(enemy)` que usa o mesmo padrão async.
- O signal `HpChanged(int playerHp, int enemyHp)` precisará de refactor para N inimigos. Opção mais limpa: `HpChanged(int playerHp, EnemyHpData[] enemies)` ou emitir `EnemyHpChanged(int enemyIndex, int hp)` separadamente.
- Para a iniciativa individual, a estrutura natural é uma `List<Combatant>` onde Combatant é um record com (ref Node, InitiativeRoll, IsPlayer). O TurnState pode guardar o índice atual nessa lista.

</specifics>

<deferred>
## Deferred Ideas

- Remoção do descanso curto do combate — usuário mencionou como possível mudança mas preferiu manter para Phase 7. Revisão na transição ou Phase 8.
- Habilidades especiais do Chefe (ex: Vantagem em ataques, dois ataques por turno) — Phase 8 ou expansão pós-v1
- Stats com modificadores de Agilidade por tier de inimigo — Phase 7 usa 1d20 sem modificador para todos os inimigos
- Magias com efeito de área (atingir múltiplos inimigos) — Phase 7+
- Arte de sprites reais diferenciando os tiers — Phase 8

</deferred>

---

*Phase: 07-inimigos-e-ai*
*Context gathered: 2026-06-28*
