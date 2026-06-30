# RPG dos Guri — Digital Edition

## What This Is

Videogame RPG narrativo isométrico em pixel art, construído no Godot 4, que digitaliza o sistema de regras do **RPG dos Guri** (sistema d20 homebrew). O jogo se passa no mesmo universo do RPG de mesa dos Guri — mesmo lore, mesmas raças, mesmas classes — mas conta histórias paralelas e originais. O jogador explora mapas, conversa com NPCs e entra em combate turn-based fiel ao sistema de mesa.

## Core Value

O sistema Guri funcionando digitalmente: criar personagem (raça + classe + atributos + perícias), mover no mapa e combater em turnos com d20 + atributo contra Defesa do inimigo.

## Requirements

### Validated

- [x] Engine Godot 4.7 C#/.NET funcional com build verde (Validado em Phase 01: foundation)
- [x] Estrutura de cenas Main.tscn → WorldScene.tscn + UI CanvasLayer persistente (Validado em Phase 01: foundation)
- [x] Singletons GameState + SceneManager como autoloads; DiceRoller POCO testável sem engine (Validado em Phase 01: foundation)
- [x] TileMapLayer isométrico 64x32 renderiza; PlayerController WASD com câmera smooth follow (Validado em Phase 01: foundation)
- [x] 4 raças com poderes raciais (IRacialPower): HumanDetermination, ElvenReflexes, DwarvenStoneBody, OrcFury (Validado em Phase 02: sistema-de-personagem)
- [x] 4 classes com habilidades (IClassAbility): PowerfulStrike, Opportunist, ArcaneMagic, HolyHeal + perícias do catálogo Guri (Validado em Phase 02: sistema-de-personagem)
- [x] CharacterData POCO com validação de atributos [-1..+3], soma=5, Name não-vazio (Validado em Phase 02: sistema-de-personagem)
- [x] RulesEngine estático: MaxHp=10+Vigor, Defense=10+armor+shield, GetAttributeModifier, HasSkill, SkillBonus (Validado em Phase 02: sistema-de-personagem)
- [x] CharacterResource (partial : Resource [GlobalClass]) + CombatState + GameState com Save/Load — domínio conectado à engine (Validado em Phase 02: sistema-de-personagem)
- [x] Exploração isométrica: personagem se move em mapa 2D isométrico pixel art com câmera, colisão e trigger de combate (Validado em Phase 04: mapa-isom-trico)
- [x] Habilidades de classe no combate: Golpe Poderoso, Ataque Oportunista, Magia Arcana, Cura Sagrada com cooldowns corretos (Validado em Phase 06: habilidades-e-poderes)
- [x] Poderes raciais no combate: Determinação Humana (1x/descanso longo), Reflexo Élfico, Corpo de Pedra, Fúria Orc com cooldowns corretos (Validado em Phase 06: habilidades-e-poderes)
- [x] 4 tiers de inimigo (Fraco/Médio/Forte/Chefe) com stats Guri corretos, AI básica de movimento+ataque, combate 1-vs-3 com HUD de iniciativa multi-inimigo (Validado em Phase 07: inimigos-e-ai)
- [x] Criação de personagem completa (raça/classe/atributos/perícias) integrada ao fluxo MainMenu → SaveSlotScreen → CharacterCreation, testada em playthrough humano de ponta a ponta (Validado em Phase 08: demo-jog-vel)
- [x] Sistema de dados (d4/d6/d8/d10/d20) confirmado em combate real durante demo completo (Validado em Phase 08: demo-jog-vel — base implementada em Phase 01)
- [x] Combate turn-based completo: iniciativa, movimento+ação por turno, ataque d20+atributo vs Defesa, HP, condições — confirmado em playthrough humano (Validado em Phase 08: demo-jog-vel — base implementada em Phases 05-07)
- [x] Vantagem e Desvantagem (2d20, melhor/pior) confirmado em uso real (Validado em Phase 08: demo-jog-vel — base implementada em Phase 01)
- [x] Críticos (20 natural / 1 natural) confirmado em uso real (Validado em Phase 08: demo-jog-vel — base implementada em Phases 05-06)
- [x] Descanso longo (cura total) via interação de fogueira (tecla E) no WorldScene (Validado em Phase 08: demo-jog-vel)
- [x] Build standalone Windows self-contained (.NET embutido), demo completo de ponta a ponta jogado fora do editor (Validado em Phase 08: demo-jog-vel)

- [x] Descanso curto (1d6 cura) e descanso longo (cura total + reset de usos) implementados — `CombatLogic.RestShort` (botão em combate) e `RulesEngine.RestLong` (fogueira diegética, Validado em Phase 08)

### Active

(Nenhum requisito ativo — definir escopo do próximo milestone via `/gsd-new-milestone`)

### Out of Scope

- História/campanha — engine-first, conteúdo narrativo vem depois
- Multiplayer — fora do escopo v1; single player definido
- Sistema de economia e compras — complexidade desnecessária para engine
- Sistema de progressão de nível — validar combate primeiro, level-up depois
- Diálogo com NPCs — sem engine narrativo em v1
- Mapa mundial — escopo de mundo vem depois do engine funcional

## Context

**Sistema de referência:** RPG dos Guri (vault: `E:/Obsidian/RPG dos Guri/90 Fontes Oficiais/`)
- Sistema d20: `1d20 + atributo [+ perícia]` vs dificuldade/Defesa
- 5 atributos: Força, Agilidade, Intelecto, Presença, Vigor
- 9 perícias: Atletismo, Furtividade, Percepção, Natureza, Conhecimento, Influência, Ofício, Combate, Misticismo
- 4 raças: Humano, Elfo, Anão, Orc (1 poder racial cada)
- 4 classes: Guerreiro, Ladino, Mago, Clérigo (2 perícias + habilidade nível 1)
- HP = 10 + Vigor | Defesa = 10 (base) + armadura + escudo
- Inimigos: Fraco (Def 10, HP 5, 1d4) / Médio (Def 12, HP 10, 1d6) / Forte (Def 14, HP 16, 1d8) / Chefe (Def 16, HP 22+, 1d8)

**Mundo:** Mesmo universo do tabletop — A Ruptura, A Cicatriz, as regiões documentadas no vault. Jogadores da mesa reconhecerão o mundo.

**Referências de gameplay:** Baldur's Gate 3, Divinity: Original Sin 2 (escala menor, escopo indie)

**Estado do código pós-v1.0:** ~7.100 linhas C# (Scripts/ + Tests/), 147 testes xUnit verdes, Godot 4.7-stable. Build standalone Windows self-contained funcional (Phase 08-06). Camada de regras (DiceRoller, RulesEngine, CombatLogic, AbilityResolver) é POCO testável sem dependência do editor Godot.

**Débito técnico conhecido:**
- `Scripts/UI/CombatHUD.cs` e wiring de combate da Phase 5 (`05-04`) ficaram obsoletos após Phase 8 reverter para `CombatScene.tscn` separada (D-26) — código morto não removido, só substituído no fluxo ativo.
- `.planning/phases/05-sistema-de-combate/05-04-SUMMARY.md` é retroativo (escrito no fechamento da milestone, não na execução original).

## Constraints

- **Engine**: Godot 4.7 C#/.NET — decisão fechada (migrado de GDScript em Phase 01, D-07)
- **Visual**: Pixel art 2D isométrico — define pipeline de arte
- **Sistema**: Fidelidade ao RPG dos Guri — não inventar regras novas sem consultar o vault
- **Escopo**: Engine-first — v1 sem história, sem diálogos, sem campanha

## Key Decisions

| Decision | Rationale | Outcome |
|----------|-----------|---------|
| Godot 4 como engine | Free/open source, excelente para 2D isométrico, exporta web/desktop | ✓ Good — build standalone Windows shipado em Phase 8 |
| C#/.NET em vez de GDScript | Tipagem forte, melhor para lógica de regras complexa (mudado em Phase 1, D-07) | ✓ Good — camada POCO testável sem dependência da engine, 147 testes xUnit verdes |
| Engine-first (sem história em v1) | Validar que o sistema Guri funciona bem digitalmente antes de investir em conteúdo | ✓ Good — demo completo validou sistema sem custo de conteúdo narrativo |
| Mesmo universo do tabletop | Jogadores reconhecem o mundo, lore já existe no vault, incentiva continuidade entre mesa e digital | — Pending — sem história em v1, será testado quando narrativa entrar |
| Single player v1 | Simplifica vastamente o scope; multiplayer avaliado após engine estável | ✓ Good — sem fricção, escopo cumprido |
| Pixel art 2D isométrico | Referência visual clara (BG/Divinity), viável para indie, consistente com estética RPG | ✓ Good — sprites CC0 64x32 integrados em Phase 8 |
| Rolagem de dados oculta (D-20/D-23) | Jogador vê outcome (dano flutuante, hit/miss) em vez de números brutos — mais imersivo, estilo BG3 | ✓ Good — invalidou critério antigo de "log de rolagem" do ROADMAP, mantido até o fim |
| Combate em cena separada (D-26, reverte decisão anterior in-place) | In-place quebrou grid/câmera/arena; CombatScene.tscn dedicada resolveu alinhamento e saída limpa | ✓ Good — corrigiu problema real, mas custou retrabalho (Plan 05-04 ficou obsoleto) |
| Movimento de combate por alcance (BFS) + highlights | Clica tile alcançável → caminha; mais natural que grid manual | ✓ Good — confirmado em playthrough humano de ponta a ponta |

## Evolution

Este documento evolui em transições de fase e marcos de milestone.

**Após cada fase** (via `/gsd-transition`):
1. Requisitos invalidados? → Mover para Out of Scope com razão
2. Requisitos validados? → Mover para Validated com referência da fase
3. Novos requisitos emergiram? → Adicionar em Active
4. Decisões a registrar? → Adicionar em Key Decisions
5. "What This Is" ainda preciso? → Atualizar se drifted

**Após cada milestone** (via `/gsd-complete-milestone`):
1. Revisão completa de todas as seções
2. Core Value check — ainda a prioridade certa?
3. Auditoria do Out of Scope — razões ainda válidas?
4. Atualizar Context com estado atual

---
*Last updated: 2026-06-30 — após v1.0 milestone (Demo Jogável) shipado*
