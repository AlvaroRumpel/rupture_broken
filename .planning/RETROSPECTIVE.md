# Project Retrospective

*A living document updated after each milestone. Lessons feed forward into future planning.*

## Milestone: v1.0 — Demo Jogavel

**Shipped:** 2026-06-30
**Phases:** 8 | **Plans:** 34 | **Tasks:** 43

### What Was Built
- Engine Godot 4.7 C#/.NET com camada POCO testável (DiceRoller, RulesEngine, CombatLogic, AbilityResolver) sem dependência do editor
- Criação de personagem completa (4 raças, 4 classes, 5 atributos, 9 perícias) via wizard UI de 6 passos
- Exploração isométrica 2D com aggro automático → combate
- Combate turn-based fiel ao sistema Guri: iniciativa, movimento por alcance (BFS), ataque com vantagem/desvantagem, crítico/falha, 8 poderes raciais/classe
- 4 tiers de inimigo, combate 1-vs-3, IA básica
- Demo completo: save 3 slots, sprites/SFX CC0, build standalone Windows self-contained

### What Worked
- Camada POCO sem Godot (RulesEngine, CombatLogic, AbilityResolver) permitiu TDD rápido e 147 testes xUnit verdes sem precisar abrir o editor
- Decisão de rolagem oculta (D-20/D-23) simplificou UI e ficou estável do meio ao fim — nenhuma fricção depois de decidida
- Checkpoints human-verify pegaram bugs reais de layout (CombatHUD) antes de virarem dívida técnica

### What Was Inefficient
- Combate in-place na WorldScene (Phase 5, Plan 05-04) foi revertido inteiro na Phase 8 (D-26) — arena/câmera/grid nunca alinharam bem fora de uma cena dedicada. Esse retrabalho poderia ter sido evitado com um spike de arquitetura de cena antes da Phase 5.
- Plan 05-04 nunca gerou SUMMARY.md na execução original — só foi reconstruído retroativamente no fechamento da milestone (2026-06-30). REQUIREMENTS.md também nunca foi atualizado (todos os checkboxes ficaram "Pending" do dia 1 até o fechamento) e PROJECT.md tinha uma claim errada (descanso curto "não implementado", quando na verdade existia desde Phase 5).
- Key Decisions table do PROJECT.md ficou com Outcome "— Pending" em todas as linhas a milestone inteira — nunca foi preenchida durante o desenvolvimento, só no fechamento.

### Patterns Established
- CombatScene.tscn separada (estilo tático Dragon Quest) é o padrão para combate — não tentar in-place de novo
- Movimento de combate por alcance + BFS é o padrão de UX (não grid manual nem click-to-target livre)
- Checkpoints human-verify no fechamento de fase pegam bugs de integração que testes unitários não cobrem

### Key Lessons
1. Decisões de arquitetura de cena (in-place vs cena separada) deveriam ser validadas com um spike antes da primeira fase que depende delas — reverter no meio custa uma fase inteira de retrabalho.
2. SUMMARY.md e atualização de REQUIREMENTS.md/PROJECT.md deveriam ser parte do "definition of done" de cada plan, não deixados para o fechamento da milestone — gaps de doc viram trabalho arqueológico depois.
3. Quando um requisito muda de status (ex: REST-01 implementado), atualizar REQUIREMENTS.md e PROJECT.md no mesmo commit evita que a doc fique mentindo por dias/semanas.

### Cost Observations
- Sessions: não rastreado nesta milestone
- Notable: uso extensivo de worktrees para execução paralela de plans (branches `worktree-agent-*`), todas mergeadas com sucesso antes do fechamento

---

## Cross-Milestone Trends

### Process Evolution

| Milestone | Sessions | Phases | Key Change |
|-----------|----------|--------|------------|
| v1.0 | — | 8 | Primeira milestone — engine-first, sem história |

### Cumulative Quality

| Milestone | Tests | Coverage | Zero-Dep Additions |
|-----------|-------|----------|--------------------|
| v1.0 | 147 | — | Camada POCO completa (DiceRoller, RulesEngine, CombatLogic, AbilityResolver) |

### Top Lessons (Verified Across Milestones)

1. (Aguardando segunda milestone para validar cross-milestone)
