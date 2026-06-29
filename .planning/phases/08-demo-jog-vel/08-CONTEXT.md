# Phase 8: Demo Jogável - Context

**Gathered:** 2026-06-29
**Status:** Ready for planning

<domain>
## Phase Boundary

Integrar tudo construído nas fases 1-7 num demo jogável completo — do MainMenu ao créditos finais. Inclui: sprites pixel art reais via assets free/open source, 3 slots de save com seleção no menu, tela "Como Jogar" automática na primeira execução, progressão de inimigos no mapa (2-3 Fracos → Médios → Forte → Chefe), objeto de acampamento para descanso longo, SFX básicos e build Windows standalone com .NET embutido.

Esta fase NÃO inclui: trilha sonora, história/narrativa, progressão de nível, diálogos com NPCs, multiplayer, arte criada do zero (usa assets livres).

</domain>

<decisions>
## Implementation Decisions

### Arte e Visual

- **D-01:** Assets **free/open source** para todo o visual (Kenney, OpenGameArt, itch.io RPG isométrico). Pesquisador deve mapear opções compatíveis com isométrico 64x32 e licença permissiva (CC0/CC-BY).
- **D-02:** Sprites reais obrigatórios para 4 elementos: player (diferenciado por raça), inimigos (diferenciados por tier), tiles do WorldScene (piso + obstáculos), tiles da CombatScene arena.
- **D-03:** Sprites por raça do jogador não precisam ser únicos — 1 sprite genérico de herói isométrico é aceitável se o asset pack não tiver variação. Diferenciação por cor de tint é válida se os sprites forem iguais.

### UX — Tela "Como Jogar"

- **D-04:** Tela "Como Jogar" aparece **automaticamente na 1ª execução** (antes do MainMenu). Flag `GameState.FirstLaunch` (bool, salvo em arquivo separado ou como parte do save) controla se já foi exibida.
- **D-05:** Conteúdo da tela: controles (WASD explorar, click mover em combate, E interagir, botões HUD para atacar/habilidades) + regras básicas Guri (d20 vs Defesa, crítico natural 20, falha natural 1). Não precisa explicar stats — só o que o jogador fará na sessão.
- **D-06:** Botão "Fechar" retorna ao MainMenu. Botão "Jogar" acessível no MainMenu relança a tela manualmente.

### Conteúdo do Mapa

- **D-07:** Progressão de inimigos no WorldScene: **2-3 Fracos** na área inicial → **1-2 Médios** na área central → **1 Forte** antes do chefe → **1 Chefe** no final do mapa. Total: ~7 EnemyControllers.
- **D-08:** Inimigos já vencidos entram em `GameState.DefeatedEnemyIds` e não respawnam (comportamento já implementado). Save inclui esse estado.
- **D-09:** **Tela "DEMO COMPLETA"** ao derrotar o Chefe (último inimigo): exibe mensagem de conclusão com menção ao RPG dos Guri e botão "Voltar ao Menu". Pode ser scene ou popup — planner decide o mais simples.
- **D-10:** **Game Over** (HP jogador ≤ 0 em combate): tela/popup "GAME OVER" com botão "Menu Principal". Ao clicar: `GameState` NÃO é resetado automaticamente — jogador volta ao MainMenu e pode escolher "Continuar" (carrega save) ou "Nova Partida" (sobrescreve slot com aviso).

### Descanso Longo no Mapa

- **D-11:** **Objeto "acampamento"** (fogueira) posicionado no WorldScene. Jogador pressiona **tecla E** quando adjacente para ativar descanso longo: recupera HP total + reseta usos de habilidade (já implementado em `CombatState.RestoreLongRest()`).
- **D-12:** Interação E usa `Area2D` (mesmo padrão de aggro do inimigo). Prompt visual "E — Descansar" aparece quando player está na zona.

### Sistema de Save — 3 Slots

- **D-13:** **3 slots de save** gerenciados pelo MainMenu. Cada slot é um arquivo separado (`save_slot_1.json`, `save_slot_2.json`, `save_slot_3.json`).
- **D-14:** Slot exibe no MainMenu: **Nome do personagem + Raça/Classe** (ex: "Bjorn — Anão Guerreiro"). Slot vazio exibe "--- Vazio ---".
- **D-15:** **Save completo por slot**: CharacterData (nome, raça, classe, atributos, perícias), HP atual, `DefeatedEnemyIds`, posição do player no mapa.
- **D-16:** "Nova Partida" → tela de seleção de slot → se slot vazio, vai para CharacterCreation. Se slot tem save, popup "Sobrescrever save?" (Sim/Não).
- **D-17:** "Continuar" → tela de seleção de slot → se slot tem save, carrega e vai direto ao WorldScene. Se slot vazio, desabilitado ou mostra aviso.

### MainMenu

- **D-18:** MainMenu tem: **"Nova Partida"**, **"Continuar"** (ativo se existe ≥1 save), **"Como Jogar"**, **"Sair"**.
- **D-19:** `GameState.CurrentSlot` (int 1-3) rastreia qual slot está ativo durante a sessão. Save e load usam esse slot.

### Áudio

- **D-20:** **SFX básicos via assets free/open source** (Kenney SFX, freesound.org CC0): ataque, acerto (hit), miss, cura, morte de inimigo. Sem trilha sonora/música de fundo nesta fase.
- **D-21:** AudioStreamPlayer em autoload (`AudioManager`) para centralizar reprodução de SFX. Claude decide arquitetura de pool de sons.

### Export Build Windows

- **D-22:** Build Windows **standalone self-contained** com .NET embutido. Player não precisa instalar .NET 8 Runtime. Build size ~120MB — aceitável para demo.
- **D-23:** Godot 4 export requer: export templates instalados (`Godot_v4.7.exe --export-release`), `.export_presets.cfg` configurado, e `dotnet publish` self-contained. Planner deve detalhar o pipeline de export.

### Claude's Discretion

- Arquitetura interna do `SaveManager` (static class, autoload, ou Service em `GameState`)
- Formato JSON dos arquivos de save por slot
- Estrutura da tela de seleção de slot (cards, lista, ou botões simples)
- Pool de AudioStreamPlayer (quantos players simultâneos, retrigger policy)
- Posicionamento exato dos inimigos no WorldScene (desde que siga a progressão D-07)
- Timing e animação da tela "DEMO COMPLETA"

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Regras do Sistema Guri
- `E:\Obsidian\claude brain\rupture_broken\data\sistema-guri.md` — Sistema completo (verificar fidelidade para critério 2 da fase)
- `E:\Obsidian\RPG dos Guri\90 Fontes Oficiais\rpg_dos_guri_sistema_oficial.md` — Fonte oficial (nunca inventar regras)

### Requirements e Roadmap
- `.planning/REQUIREMENTS.md` — Todos os requisitos de v1 (Phase 8 cobre TODOS)
- `.planning/ROADMAP.md` — Phase 8 success criteria (4 itens)

### Decisões de Fases Anteriores
- `.planning/phases/05-sistema-de-combate/05-CONTEXT.md` — D-17/D-20 (fuga, LastCombatWasFlee), D-19 (descanso longo fora de combate)
- `.planning/phases/06-habilidades-e-poderes/06-CONTEXT.md` — D-15 (reset de habilidades no Initialize), D-18 (ResetOn.LongRest)
- `.planning/phases/07-inimigos-e-ai/07-CONTEXT.md` — D-01 (3 inimigos por combate), D-02 (PendingEncounterTier), D-03 (posições hardcoded), D-09 (vitória = todos mortos), D-16 (fuga não remove triggerer)

### Codebase Existente (Ponto de Partida)
- `Scripts/Systems/GameState.cs` — Save/Load já implementado; adicionar CurrentSlot + FirstLaunch + DefeatedEnemyIds + player position
- `Scripts/Systems/CombatState.cs` — `RestoreLongRest()` já implementado para descanso longo
- `Scripts/World/WorldScene.cs` — Base para acampamento (E interaction) e posicionamento de inimigos
- `Scripts/World/CombatScene.cs` — Arena 13×11 já funcional com 3 enemy spawns
- `Scenes/MainMenu.tscn` — Exists; adicionar 3 slots + Como Jogar + Sair
- `Scenes/CharacterCreation.tscn` — Wizard de 6 passos; verificar se campo Nome já está exposto na UI
- `project.godot` — Configurar export presets para Windows standalone

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- `GameState.Save()` / `GameState.Load()` — já serializa CharacterData para JSON; expandir para multi-slot e campos adicionais
- `GameState.DefeatedEnemyIds` — já existe (HashSet<string>); incluir no save por slot
- `CombatState.RestoreLongRest()` — já reseta HP total + usos de habilidade; chamar ao interagir com acampamento
- `PlaceholderAssets.CreateSolidColorTexture()` — remover quando sprites reais estiverem integrados
- `EnemyController._Export_ EnemyTier` — já suporta configuração por tier no editor Godot
- `DiceRoller`, `RulesEngine`, `CombatManager` — todos funcionais, sem mudança necessária

### Established Patterns
- **Signal sem payload**: CombatTriggered não tem payload; manter para acampamento também (`RestRequested` sem payload)
- **Area2D para triggers**: EnemyController.AggroArea2D já usa Area2D + `body_entered`. Acampamento usa mesmo padrão.
- **async void + ToSignal**: padrão de pausa não-bloqueante para popup "E — Descansar?"
- **GameState como verdade**: todos os estados persistentes passam pelo GameState, não por estado local de nodes

### Integration Points
- `MainMenu.tscn`: adicionar 3 SaveSlot buttons, "Como Jogar" button, "Sair" button
- `WorldScene._Ready()`: verificar `GameState.CurrentSlot` para restaurar posição e `DefeatedEnemyIds`
- `CharacterCreation.tscn`: garantir que campo `Name` está na step 1 (CharacterData.Name já validado como não-vazio)
- `project.godot`: adicionar AudioManager como autoload; configurar export preset Windows

</code_context>

<specifics>
## Specific Ideas

- Kenney tem pacote "Isometric Roads", "Isometric Dungeon", "RPG Audio" e "Creature Mixer" — pesquisador deve verificar compatibilidade com resolução 64x32 e licença CC0.
- `GameState.FirstLaunch` pode ser salvo num arquivo separado (`user://first_launch.json`) independente dos 3 slots — evita que resetar um slot reapareça a tela de Como Jogar.
- O `SaveManager` é o maior risco de escopo nesta fase — salvar/carregar 3 slots com posição do player no tilemap isométrico requer serialização de `Vector2I`. Planner deve checar se `CharacterResource` atual já serializa isso ou se é necessário expandir.
- A tela de seleção de slot pode ser uma cena separada (`SaveSlotScreen.tscn`) chamada tanto pelo "Nova Partida" quanto pelo "Continuar" do MainMenu — com diferença de comportamento via flag (modo criação vs modo carregamento).

</specifics>

<deferred>
## Deferred Ideas

- Trilha sonora (música de exploração e combate) — pós-v1
- Sprites únicos por raça (se asset pack não tiver variação) — pós-v1 com arte original
- Progressão de nível (level-up) — Out of Scope v1
- Export para Linux/Mac/Web — pós-v1 (foco no Windows standalone)
- Habilidades especiais do Chefe — pós-v1
- Sistema de descanso curto no mapa (sem combate) — não discutido, deixado para planner decidir se é necessário

</deferred>

---

*Phase: 08-demo-jog-vel*
*Context gathered: 2026-06-29*
