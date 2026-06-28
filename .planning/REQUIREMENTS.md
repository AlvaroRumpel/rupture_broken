# Requirements: rupture_broken

**Defined:** 2026-06-22
**Core Value:** Sistema Guri funcionando digitalmente — criar personagem, mover no mapa, combater em turnos com d20 + atributo contra Defesa do inimigo.

## v1 Requirements

### Setup

- [ ] **SETUP-01**: Projeto Godot 4 configurado com GDScript e estrutura de cenas (Main, World, Combat, UI)
- [ ] **SETUP-02**: Singletons base instanciam: GameState, DiceRoller, RulesEngine
- [ ] **SETUP-03**: TileMap isométrico 2D renderiza corretamente no editor e em build

### Personagem

- [ ] **CHAR-01**: Jogador escolhe raça (Humano, Elfo, Anão, Orc) com poder racial associado
- [ ] **CHAR-02**: Jogador escolhe classe (Guerreiro, Ladino, Mago, Clérigo) com habilidade nível 1 associada
- [ ] **CHAR-03**: Jogador distribui 5 pontos entre 5 atributos (Força, Agilidade, Intelecto, Presença, Vigor); min -1, max +3
- [ ] **CHAR-04**: HP calculado = 10 + Vigor; Defesa base = 10; seleção de 2 perícias da classe

### Dados

- [ ] **DICE-01**: Rolagem de d4, d6, d8, d10, d20 com resultado numérico correto
- [ ] **DICE-02**: Vantagem (2d20, usa maior) e Desvantagem (2d20, usa menor) implementadas; Vantagem + Desvantagem = cancela

### Mapa

- [ ] **MAP-01**: Personagem se move em mapa 2D isométrico pixel art por input; câmera segue com zoom
- [ ] **MAP-02**: Colisão com obstáculos funcionando; zona de trigger inicia combate ao entrar

### Combate

- [ ] **COMBAT-01**: Iniciativa: 1d20+Agilidade; turnos em ordem decrescente; cada turno = 1 movimento + 1 ação
- [ ] **COMBAT-02**: Ataque: 1d20+atributo >= Defesa → acerto, aplica dano; 20 natural = crítico (dano dobrado); 1 natural = falha crítica

### Classes

- [ ] **CLASS-01**: Guerreiro — Golpe Poderoso: +3 dano corpo a corpo (1x/combate)
- [ ] **CLASS-02**: Ladino — Ataque Oportunista: +4 dano se alvo distraído ou surpreso
- [ ] **CLASS-03**: Mago — Magia Arcana: 3 magias simples + 1 magia forte disponíveis por descanso longo
- [ ] **CLASS-04**: Clérigo — Cura Sagrada: 1d6+Presença de cura para aliado (1x/combate)

### Raças

- [ ] **RACE-01**: Humano — Determinação Humana: +2 em qualquer teste (1x/descanso longo)
- [ ] **RACE-02**: Elfo — Reflexo Élfico: força inimigo a rerolar ataque (1x/combate)
- [ ] **RACE-03**: Anão — Corpo de Pedra: reduz dano recebido em 1d4+1 (1x/combate)
- [ ] **RACE-04**: Orc — Fúria Orc: +1d4 dano em ataque corpo a corpo (1x/combate)

### Inimigos

- [ ] **ENEMY-01**: 4 tiers de inimigo com stats Guri: Fraco (Def 10, HP 5, 1d4), Médio (Def 12, HP 10, 1d6), Forte (Def 14, HP 16, 1d8), Chefe (Def 16+, HP 22+, 1d8+)
- [ ] **ENEMY-02**: AI básica: inimigo move para adjacente ao jogador e ataca no seu turno; morre quando HP ≤ 0

### Descanso

- [ ] **REST-01**: Descanso curto recupera 1d6 HP; descanso longo recupera HP total e reseta usos de habilidade por descanso longo

## Out of Scope

| Feature | Reason |
|---------|--------|
| História/campanha/narrativa | Engine-first — conteúdo narrativo vem após engine validado |
| Multiplayer | Simplifica scope v1; avaliado após engine estável |
| Sistema de economia/compras | Complexidade desnecessária para validação do engine |
| Progressão de nível (level-up) | Validar combate primeiro |
| Diálogo com NPCs | Sem engine narrativo em v1 |
| Mapa mundial | Escopo de mundo vem após engine funcional |
| Inventário complexo | Fora do escopo de combate básico |

## Traceability

| Requirement | Phase | Status |
|-------------|-------|--------|
| SETUP-01 | Phase 1 | Pending |
| SETUP-02 | Phase 1 | Pending |
| SETUP-03 | Phase 1 | Pending |
| CHAR-01 | Phase 2, 3 | Pending |
| CHAR-02 | Phase 2, 3 | Pending |
| CHAR-03 | Phase 2, 3 | Pending |
| CHAR-04 | Phase 2, 3 | Pending |
| DICE-01 | Phase 2, 5 | Pending |
| DICE-02 | Phase 5 | Pending |
| MAP-01 | Phase 4 | Pending |
| MAP-02 | Phase 4 | Pending |
| COMBAT-01 | Phase 5 | Pending |
| COMBAT-02 | Phase 5 | Pending |
| CLASS-01 | Phase 6 | Pending |
| CLASS-02 | Phase 6 | Pending |
| CLASS-03 | Phase 6 | Pending |
| CLASS-04 | Phase 6 | Pending |
| RACE-01 | Phase 6 | Pending |
| RACE-02 | Phase 6 | Pending |
| RACE-03 | Phase 6 | Pending |
| RACE-04 | Phase 6 | Pending |
| ENEMY-01 | Phase 7 | Pending |
| ENEMY-02 | Phase 7 | Pending |
| REST-01 | Phase 5 | Pending |
