# Roadmap: rupture_broken

## Overview

RPG narrativo isométrico pixel art em Godot 4 digitalizando o sistema RPG dos Guri. Engine-first: validar sistema Guri funcionando digitalmente antes de investir em história ou conteúdo narrativo. Meta: demo jogável com criação de personagem, mapa isométrico, e combate turn-based fiel ao sistema de mesa.

## Phases

- [ ] **Phase 1: Foundation** - Setup Godot 4, estrutura de cenas, arquitetura base
- [ ] **Phase 2: Sistema de Personagem** - Ficha Guri: atributos, raças, classes, perícias, HP, Defesa
- [x] **Phase 3: Criação de Personagem UI** - Tela de criação com regras Guri
- [x] **Phase 4: Mapa Isométrico** - Exploração, movimento, câmera, tiles (completed 2026-06-24)
- [ ] **Phase 5: Sistema de Combate** - Iniciativa, turnos, ataque d20, HP, defesa, críticos
- [ ] **Phase 6: Habilidades e Poderes** - Poderes raciais + habilidades de classe no combate
- [ ] **Phase 7: Inimigos e AI** - AI básica, stats Guri, encontros
- [ ] **Phase 8: Demo Jogável** - Arena completa com sistema funcionando, build exportável

## Phase Details

### Phase 1: Foundation
**Goal**: Projeto Godot 4 configurado, estrutura de cenas definida, arquitetura base estabelecida.
**Depends on**: Nothing
**Requirements**: [SETUP-01, SETUP-02, SETUP-03]
**Success Criteria** (what must be TRUE):
  1. Godot 4 abre o projeto sem erros de configuração
  2. Cena principal carrega com TileMap isométrico placeholder visível
  3. Singletons base (GameState, DiceRoller) instanciam sem erros
  4. Estrutura de pastas GDScript estabelecida e commitada
**Plans**: 3 plans
  - [x] 01-01-PLAN.md — Projeto Godot, estrutura de pastas, project.godot (resolucao/FPS)
  - [x] 01-02-PLAN.md — Singletons (DiceRoller POCO, GameState, SceneManager) + projeto de testes xUnit
  - [x] 01-03-PLAN.md — Cenas Main/WorldScene, TileMapLayer isometrico, Camera2D, movimento WASD

### Phase 2: Sistema de Personagem
**Goal**: Ficha Guri implementada em código — atributos, raças, classes, perícias, HP, Defesa, poderes.
**Depends on**: Phase 1
**Requirements**: [CHAR-01, CHAR-02, CHAR-03, CHAR-04, DICE-01]
**Success Criteria** (what must be TRUE):
  1. `Character` resource criado com raça/classe/atributos retorna HP e Defesa corretos
  2. Cada poder racial instanciável (Determinação Humana, Reflexo Élfico, Corpo de Pedra, Fúria Orc)
  3. Cada habilidade de classe instanciável (Golpe Poderoso, Ataque Oportunista, Magia Arcana, Cura Sagrada)
  4. DiceRoller rola d4/d6/d8/d10/d20 + vantagem/desvantagem com resultado correto
**Plans**: 6 plans
  - [x] 02-01-PLAN.md — Wave 0: stubs de teste xUnit (CharacterData, RulesEngine, Ability metadata, DiceRoller Roll(0)) + Compile Include no csproj
  - [x] 02-02-PLAN.md — Wave 1: namespace Abilities — interfaces + 8 poderes (4 raciais + 4 de classe), metadados-only
  - [x] 02-03-PLAN.md — Wave 1: primitivos POCO (AttributeType, EquipmentItem, SkillDefinition, SkillCatalog) + fix DiceRoller.Roll(0)
  - [x] 02-04-PLAN.md — Wave 2: CharacterData (validação de atributos) + RaceData + ClassData
  - [x] 02-05-PLAN.md — Wave 3: RulesEngine estático (HP, Defesa, modificador, perícias)
  - [x] 02-06-PLAN.md — Wave 3: CharacterResource (wrapper Godot) + CombatState + GameState expandido (checkpoint)

### Phase 3: Criação de Personagem UI
**Goal**: Jogador completa criação de personagem via UI antes de entrar no jogo.
**Depends on**: Phase 2
**Requirements**: [CHAR-01, CHAR-02, CHAR-03, CHAR-04]
**Success Criteria** (what must be TRUE):
  1. Fluxo completo (raça → classe → atributos → perícias → confirmar) sem crashes
  2. HP e Defesa exibidos corretamente em tempo real
  3. UI bloqueia criação de personagem inválido (exceder pontos, violar min/max)
  4. Personagem criado passa corretamente para o estado do jogo
**Plans**: 3 plans
  - [x] 03-01-PLAN.md — Wave 0: CharacterCreationFlow POCO + expandir serialização CharacterResource + testes (CHAR-01..04)
  - [x] 03-02-PLAN.md — Arquitetura de cena (UILayer autoload, MainMenu) resolvendo Pitfall 1 (checkpoint)
  - [x] 03-03-PLAN.md — CharacterCreation.tscn wizard de 6 passos dirigindo o Flow (checkpoint)

### Phase 4: Mapa Isométrico
**Goal**: Personagem se move em mapa 2D isométrico pixel art com câmera e colisão.
**Depends on**: Phase 1
**Requirements**: [MAP-01, MAP-02]
**Success Criteria** (what must be TRUE):
  1. Personagem se move por input sem atravessar obstáculos
  2. Câmera segue personagem suavemente com zoom correto
  3. Visual isométrico renderiza sem distorção
  4. Zona de trigger de combate detecta entrada do personagem
**Plans**: 3 plans
  - [x] 04-01-PLAN.md — Wave 0: POCOs testáveis (EnemyData stats Fraco + PlayerColorMapper) + testes xUnit
  - [x] 04-02-PLAN.md — PlayerController (cor por raça, flip, zoom) + EnemyController (Area2D aggro + signal sem payload)
  - [x] 04-03-PLAN.md — TileSet sources + geração procedural 10×10 + wiring WorldScene (signal + freeze)

### Phase 5: Sistema de Combate
**Goal**: Combate turn-based completo fiel ao sistema Guri com log de rolagens visível.
**Depends on**: Phase 2, Phase 4
**Requirements**: [COMBAT-01, COMBAT-02, DICE-01, DICE-02, REST-01]
**Success Criteria** (what must be TRUE):
  1. Iniciativa calculada corretamente (1d20+Agilidade), ordem resolvida
  2. Ataque rola 1d20+atributo vs Defesa, acerto/miss calculado corretamente
  3. Crítico (20 natural) dobra dano; falha crítica (1 natural) dispara efeito negativo
  4. Log exibe cada rolagem com contexto ("🎲 1d20+2=17 vs Def 12 → Acerto")
  5. Descanso curto recupera 1d6 HP; descanso longo recupera HP total
**Plans**: 4 plans
  - [x] 05-01-PLAN.md — Camada POCO testável (CombatLogic, TurnState, EnemyAI, CombatSignals) + CombatState/RulesEngine
  - [ ] 05-02-PLAN.md — CombatManager Node (iniciativa, turnos, click-to-move, ataque, IA inimigo, vitória/derrota)
  - [x] 05-03-PLAN.md — Feedback visual: FloatingLabel + CombatHUD (botões, HP, turno, iniciativa)
  - [ ] 05-04-PLAN.md — Integração WorldScene + popups vitória/derrota + descanso longo (checkpoint)

### Phase 6: Habilidades e Poderes
**Goal**: Todos os 8 poderes (4 raciais + 4 de classe) funcionam no combate com cooldowns corretos.
**Depends on**: Phase 5
**Requirements**: [CLASS-01, CLASS-02, CLASS-03, CLASS-04, RACE-01, RACE-02, RACE-03, RACE-04]
**Success Criteria** (what must be TRUE):
  1. Cada poder racial ativa e aplica efeito correto (ex: Corpo de Pedra reduz 1d4+1 dano)
  2. Cada habilidade de classe ativa e aplica efeito correto (ex: Golpe Poderoso +3 dano)
  3. Cooldowns por combate resetam entre combates; por descanso longo resetam no descanso
  4. UI exibe estado de disponibilidade de cada poder (disponível / usado)
**Plans**: 4 plans
  - [x] 06-01-PLAN.md — Camada POCO testável: AbilityResolver + overload ResolveAttack (rollBonus/damageBonus) + ResetCombatAbilities + testes xUnit
  - [x] 06-02-PLAN.md — Integração CombatManager: 8 habilidades inline (buffs, ofensivos em modo mira, magias, Oportunista, janela reativa)
  - [x] 06-03-PLAN.md — CombatHUD seção Habilidades + janela reativa UI + reset de magias no descanso longo (checkpoint)
  - [x] 06-04-PLAN.md — Gap closure RACE-01: ResetCombatAbilities filtra ResetOn.Combat, preserva Determinação Humana entre combates + testes xUnit

### Phase 7: Inimigos e AI
**Goal**: 4 tiers de inimigo com stats Guri e AI básica atacam no turno deles.
**Depends on**: Phase 5
**Requirements**: [ENEMY-01, ENEMY-02]
**Success Criteria** (what must be TRUE):
  1. Fraco/Médio/Forte/Chefe têm stats corretos (Defesa, HP, dano por tier)
  2. AI move inimigo para perto do jogador e ataca no turno
  3. Inimigo morre quando HP ≤ 0, removido do combate
  4. Combate com 2-3 inimigos resolve sem travar ou crashar
**Plans**: 5 plans
  - [x] 07-01-PLAN.md — Wave 1 (TDD): enum EnemyTier + fábricas Medio/Forte/Chefe/ForTier + record CombatantData (ordenação de iniciativa, remoção de cursor) + testes xUnit
  - [x] 07-02-PLAN.md — Wave 2: GameState.PendingEncounterTier + EnemyController [Export] Tier/cor + WorldScene salva tier + CombatScene spawna 3 inimigos (1 do tier + 2 Fracos)
  - [x] 07-03-PLAN.md — Wave 3: refactor CombatManager para List&lt;EnemyController&gt; (iniciativa individual, loop multi-turno, remoção de mortos, vitória coletiva, ataque ao alvo clicado) + testes MultiEnemy
  - [x] 07-04-PLAN.md — Wave 4: CombatHUD lista de iniciativa com HP por combatente (EnemyHpChanged) + checkpoint verificação humana combate 1-vs-3
  - [x] 07-05-PLAN.md — Wave 5 (gap closure): CR-01 re-sincroniza ec.Data no template spawn + CR-02 bounds check em GetEnemyCellPublic


### Phase 8: Demo Jogável
**Goal**: Demo completo jogável do início ao fim — criar personagem, explorar, combater, vencer/perder.
**Depends on**: Phase 6, Phase 7
**Requirements**: [SETUP-01, SETUP-02, SETUP-03, CHAR-01, CHAR-02, CHAR-03, CHAR-04, DICE-01, DICE-02, MAP-01, MAP-02, COMBAT-01, COMBAT-02, CLASS-01, CLASS-02, CLASS-03, CLASS-04, RACE-01, RACE-02, RACE-03, RACE-04, ENEMY-01, ENEMY-02, REST-01]
**Success Criteria** (what must be TRUE):
  1. Alguém sem contexto completa o fluxo do início ao fim sem instrução
  2. Nenhuma regra do sistema Guri violada (verificado contra vault)
  3. Build desktop (Windows) roda fora do Godot editor
  4. Arena com 2-3 inimigos configurados e funcionando
**Plans**: 6 plans
  - [x] 08-01-PLAN.md — Infra de save multi-slot (SaveData/SaveSerializer POCO + SaveManager + GameState expandido)
  - [x] 08-02-PLAN.md — Bootstrap 1ª execução + MainMenu 4 botões + SaveSlotScreen + Como Jogar
  - [x] 08-03-PLAN.md — WorldScene 7 inimigos + fogueira (descanso E) + telas DEMO COMPLETA/GAME OVER
  - [x] 08-04-PLAN.md — Sprites reais CC0 (player tint/raça, inimigo tint/tier, tiles isométricos, fogueira)
  - [x] 08-05-PLAN.md — AudioManager autoload (pool) + SFX CC0 (ataque/hit/miss/cura/morte)
  - [x] 08-06-PLAN.md — Export Windows standalone self-contained (.NET embutido)

## Progress

| Phase | Plans Complete | Status | Completed |
|-------|----------------|--------|-----------|
| 1. Foundation | 0/3 | Not started | - |
| 2. Sistema de Personagem | 0/6 | Not started | - |
| 3. Criação de Personagem UI | 0/3 | Not started | - |
| 4. Mapa Isométrico | 3/3 | Complete    | 2026-06-24 |
| 5. Sistema de Combate | 0/4 | Not started | - |
| 6. Habilidades e Poderes | 0/3 | Not started | - |
| 7. Inimigos e AI | 0/5 | Planned | - |
| 8. Demo Jogável | 0/6 | Planned | - |
