---
gsd_state_version: 1.0
milestone: v1.0
milestone_name: Demo Jogavel
current_phase: null
status: v1.0 milestone complete
last_updated: "2026-06-30T17:41:58.943Z"
progress:
  total_phases: 8
  completed_phases: 8
  total_plans: 34
  completed_plans: 34
  percent: 100
---

# Project State — rupture_broken

**Last updated:** 2026-06-30
**Current Phase:** none (milestone shipped)
**Milestone:** v1.0 Demo Jogável — SHIPPED 2026-06-30

## Status

```
Phase 1 Foundation        [x] Complete
Phase 2 Personagem        [x] Complete
Phase 3 Criação UI        [x] Complete
Phase 4 Mapa Isométrico   [x] Complete
Phase 5 Combate           [x] Complete
Phase 6 Habilidades       [x] Complete
Phase 7 Inimigos          [x] Complete
Phase 8 Demo Jogável      [x] Complete
```

## Project Reference

See: .planning/PROJECT.md (updated 2026-06-30)

**Core value:** Sistema Guri funcionando digitalmente — criar personagem, mover no mapa, combater em turnos com d20 + atributo contra Defesa do inimigo.
**Current focus:** Planejando próximo milestone (`/gsd-new-milestone`)

## Active Work

Milestone v1.0 fechada. 24/24 requirements completos. Archive em `.planning/milestones/v1.0-*`. Próximo passo: `/gsd-new-milestone`.

## Decisions Log

| Date | Decision | Context |
|------|----------|---------|
| 2026-06-22 | Engine-first sem história v1 | Validar sistema Guri digitalmente antes de conteúdo |
| 2026-06-22 | Godot 4.7 + C#/.NET | Free/OSS, ótimo 2D isométrico, exporta web; C# escolhido sobre GDScript |
| 2026-06-23 | ~~Combate in-place na WorldScene~~ | **REVERTIDO em 06-26** — ver abaixo |
| 2026-06-23 | Rolagem de dados oculta | Jogador vê outcome (-8 HP, hit/miss) mas não os dados rolados |
| 2026-06-23 | Progressão linear de mapas | Sequência de áreas exploráveis, não mundo aberto em v1 |
| 2026-06-22 | Mesmo universo tabletop | Lore existe no vault, jogadores reconhecem |
| 2026-06-22 | Single player v1 | Simplifica scope; multiplayer depois |
| 2026-06-26 | window/size/mode=2 (maximized) | Viewport 1080 vs área visível ~1008 causava ActionBar 8px abaixo da tela; maximized alinha viewport com área real |
| 2026-06-26 | CombatHUD via .tscn + Control (não Node) | Abordagem Node com BuildUI programático era workaround frágil; .tscn com Size=GetVisibleRect() é padrão Godot idiomático |
| 2026-06-26 | Fluxo de turno BG3: 1 ação + movimento livre + Finalizar Turno explícito | Atacar/Descansar consomem ação (HasActed=true) mas não encerram turno; apenas botão "Finalizar Turno" chama EndPlayerTurn() |
| 2026-06-26 | Não-adjacente no ataque: return silencioso (não encerra turno) | Player pode reposicionar e tentar de novo no mesmo turno |
| 2026-06-26 | **Combate em cena separada (reverte D-20)** | In-place quebrou: grid/câmera/arena desalinhados, sem saída. CombatScene.tscn estilo tático resolve tudo: transição via SceneManager, arena 13×11, câmera estática |
| 2026-06-26 | Movimento de combate por alcance + highlights | Clica tile alcançável (budget Agi+2) → caminha. EnemyAI.ReachableCells/FindPath (BFS, POCO testável); highlights pintados pela CombatScene |

## Blockers

Nenhum.

## Notes

- Regras Guri: sempre consultar vault em `E:\Obsidian\RPG dos Guri\90 Fontes Oficiais\`
- Não inventar regras — fidelidade ao sistema é requisito
- Referência visual: Baldur's Gate 3 / Divinity Original Sin 2 (escala indie pixel art)
