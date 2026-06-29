---
phase: 07-inimigos-e-ai
verified: 2026-06-29T12:00:00Z
status: human_needed
score: 5/5 must-haves verified
overrides_applied: 0
re_verification:
  previous_status: gaps_found
  previous_score: 3/5
  gaps_closed:
    - "CR-01: EnemyController.Tier é agora full property com setter que chama Data = EnemyData.ForTier(value) — template enemy (i==0) sincroniza Data ao receber ec.Tier = tier"
    - "CR-02: GetEnemyCellPublic(int index) tem guard if (index < 0 || index >= _enemies.Count) return Vector2I.Zero antes de acessar _enemies[index]"
  gaps_remaining: []
  regressions: []
human_verification:
  - test: "Combate completo 1-vs-3 no editor Godot"
    expected: "3 inimigos aparecem com cores distintas (1 do tier + 2 Fracos); lista de iniciativa mostra HP por combatente; cada inimigo age no seu turno; inimigo morto some da lista e da arena; vitória só quando 3 morrem; combate não trava nem crasha; fuga devolve triggerer ao mapa."
    why_human: "Loop async multi-inimigo, transição de cena, rendering e comportamento visual não são verificáveis sem o Godot runtime. Plan 04 Task 2 (checkpoint:human-verify, gate blocking) aguarda confirmação do usuário."
  - test: "Stats do inimigo principal do tier (slot 0 — fix CR-01 em produção)"
    expected: "Um encontro com inimigo Médio deve ter o inimigo principal com Def 12, HP 10, 1d6 — não Def 10, HP 5, 1d4 (Fraco). Verificar via floating damage numbers ou Inspector Godot."
    why_human: "Embora o setter de Tier agora sincronize Data automaticamente (CR-01 verificado por grep), a confirmação de que o runtime do Godot realmente exibe stats Médio/Forte/Chefe requer jogar o combate no editor."
---

# Phase 07: Inimigos e AI — Verification Report (Re-verificação)

**Phase Goal:** 4 tiers de inimigo com stats Guri e AI básica atacam no turno deles.
**Verified:** 2026-06-29T12:00:00Z
**Status:** human_needed
**Re-verification:** Sim — após fechamento dos gaps CR-01 e CR-02 pelo plano 07-05

---

## Goal Achievement

### Observable Truths (Success Criteria do ROADMAP)

| # | Truth | Status | Evidência |
|---|-------|--------|-----------|
| 1 | Fraco/Médio/Forte/Chefe têm stats corretos (Defesa, HP, dano por tier) | ✓ VERIFIED | EnemyData.cs: fábricas com stats Guri exatos. EnemyController.cs linha 17: setter de Tier chama `Data = EnemyData.ForTier(value)` — CR-01 FECHADO. CombatScene.cs linha 80: `ec.Tier = (i == 0) ? tier : EnemyTier.Fraco` agora sincroniza Data via setter. |
| 2 | AI move inimigo para perto do jogador e ataca no turno | ? UNCERTAIN | CombatManager.ExecuteSingleEnemyTurn implementado com EnemyAI.NextStep + IsWalkableForEnemy. Verificável somente no Godot runtime. |
| 3 | Inimigo morre quando HP <= 0, removido do combate | ✓ VERIFIED | RemoveDeadEnemy() chama TurnOrdering.RemoveAtAdjustingCursor + QueueFree. _enemies mantida estável; _enemyHp marca morte. Testado via MultiEnemyTests (8 testes verdes, 147/147 total). |
| 4 | Combate com 2-3 inimigos resolve sem travar ou crashar | ? UNCERTAIN | Plan 04 Task 2 (checkpoint:human-verify, gate blocking) aguarda confirmação do usuário. Não verificável automaticamente. |

**Score ROADMAP:** 2/4 verificáveis automaticamente (SC1 agora verificado após CR-01; SC3 verificado). SC2 e SC4 requerem runtime Godot.

---

### Must-Haves dos PLANs (merge de todas as 5 PLANs)

#### Plan 01 — Dados POCO

| # | Truth | Status | Evidência |
|---|-------|--------|-----------|
| 1 | EnemyData.Medio retorna Def 12, HP 10, DamageDie 6 | ✓ VERIFIED | EnemyData.cs linhas 30-37; 14/14 testes EnemyDataTests verdes |
| 2 | EnemyData.Forte retorna Def 14, HP 16, DamageDie 8 | ✓ VERIFIED | EnemyData.cs linhas 39-45 |
| 3 | EnemyData.Chefe retorna Def 16, HP 22, DamageDie 8 | ✓ VERIFIED | EnemyData.cs linhas 47-52 |
| 4 | EnemyData.ForTier(EnemyTier) retorna instância correta | ✓ VERIFIED | EnemyData.cs linhas 55-62; switch expression completo |
| 5 | Ordenação de iniciativa coloca jogador acima de inimigos empatados | ✓ VERIFIED | TurnOrdering.Sort em CombatantData.cs; 8/8 CombatantDataTests verdes |
| 6 | Remover combatente antes do cursor decrementa índice corretamente | ✓ VERIFIED | TurnOrdering.RemoveAtAdjustingCursor; testes RemoveBeforeCursor_DecrementsCursor |

#### Plan 02 — Pipeline de Tier e Spawn

| # | Truth | Status | Evidência |
|---|-------|--------|-----------|
| 7 | EnemyControllers configuráveis com tier via [Export] | ✓ VERIFIED | EnemyController.cs linha 14: `[Export] public EnemyTier Tier` (full property com backing field) |
| 8 | Cor do sprite reflete o tier | ✓ VERIFIED | GetTierColor() com 4 branches; Chefe = new Color(0.5f, 0.1f, 0.8f) |
| 9 | Ao disparar combate, tier salvo em GameState.PendingEncounterTier | ✓ VERIFIED | WorldScene.cs: `GameState.Instance.PendingEncounterTier = _enemy.Tier` |
| 10 | CombatScene spawna 3 inimigos: 1 do tier + 2 Fracos | ✓ VERIFIED | CombatScene.cs linha 80: `ec.Tier = (i == 0) ? tier : EnemyTier.Fraco`; setter de Tier agora sincroniza Data automaticamente (CR-01 fechado) |

#### Plan 03 — CombatManager Multi-Inimigo

| # | Truth | Status | Evidência |
|---|-------|--------|-----------|
| 11 | Initialize aceita List<EnemyController>, rola iniciativa individual | ✓ VERIFIED | CombatManager.cs: TurnOrdering.Sort; 147/147 testes verdes |
| 12 | Cada inimigo vivo age no seu turno | ? UNCERTAIN | ExecuteSingleEnemyTurn implementado; requer runtime Godot |
| 13 | Inimigo com HP<=0 removido da ordem; cursor não desalinha | ✓ VERIFIED | RemoveDeadEnemy + TurnOrdering.RemoveAtAdjustingCursor; MultiEnemyTests verdes |
| 14 | Vitória só quando TODOS os inimigos têm HP<=0 | ✓ VERIFIED | MultiEnemyLogic.AllEnemiesDead; confirmado em CombatManager.cs |
| 15 | GetAttackableCells retorna inimigos vivos adjacentes | ✓ VERIFIED | CombatManager.cs: filtra HP>0 + adjacência |
| 16 | IsWalkable/IsWalkableForEnemy bloqueiam todos os inimigos vivos | ✓ VERIFIED | CombatManager.cs: iteração sobre _enemies com filtro HP>0 |

#### Plan 04 — HUD Multi-Inimigo

| # | Truth | Status | Evidência |
|---|-------|--------|-----------|
| 17 | Lista de iniciativa mostra [Nome] HP X/MaxX por combatente | ✓ VERIFIED | CombatHUD.cs RebuildInitiativeText(): formato `{name} HP {hp}/{maxHp}` |
| 18 | Linha de inimigo some quando morre | ✓ VERIFIED | OnEnemyHpChanged: `_enemyLines.Remove(index)` quando hp<=0 |
| 19 | HP de cada inimigo atualiza via EnemyHpChanged | ✓ VERIFIED | CombatHUD.cs: Connect EnemyHpChanged; OnEnemyHpChanged atualiza _enemyLines |
| 20 | Combate completo sem travar ou crashar | ? UNCERTAIN | Checkpoint humano pendente (Plan 04 Task 2) |

#### Plan 05 — Gap Closure (CR-01, CR-02)

| # | Truth | Status | Evidência |
|---|-------|--------|-----------|
| 21 | Template enemy (slot 0) usa stats do tier correto — não Fraco | ✓ VERIFIED | EnemyController.cs linha 17: setter `{ _tier = value; Data = EnemyData.ForTier(value); }` — grep confirmado |
| 22 | GetEnemyCellPublic(int index) nunca lança ArgumentOutOfRangeException | ✓ VERIFIED | CombatManager.cs linha 902: `if (index < 0 || index >= _enemies.Count) return Vector2I.Zero;` — grep confirmado |

**Score consolidado dos PLANs:** 18/22 truths verificadas automaticamente; 4 incertas (requerem runtime Godot). 0 falhas.

---

### Required Artifacts

| Artifact | Expected | Status | Detalhes |
|----------|----------|--------|----------|
| `Scripts/Systems/EnemyData.cs` | enum EnemyTier + fábricas + ForTier | ✓ VERIFIED | 63 linhas; 4 tiers com stats Guri exatos |
| `Scripts/Combat/CombatantData.cs` | record CombatantData + TurnOrdering + MultiEnemyLogic | ✓ VERIFIED | POCO puro sem using Godot |
| `Tests/Systems/EnemyDataTests.cs` | testes Medio/Forte/Chefe/ForTier | ✓ VERIFIED | Contém Medio, Forte, Chefe, ForTier; 14 testes |
| `Tests/Combat/CombatantDataTests.cs` | testes Sort e RemoveAtAdjustingCursor | ✓ VERIFIED | Sort_PlayerWinsTieWithEnemy presente; 8 testes |
| `Tests/Combat/MultiEnemyTests.cs` | testes multi-inimigo | ✓ VERIFIED | Initiative_PlayerWinsTie, AllEnemiesDead_OneAlive_False; 8 testes |
| `Scripts/Systems/GameState.cs` | campo PendingEncounterTier | ✓ VERIFIED | `public EnemyTier PendingEncounterTier` |
| `Scripts/Combat/EnemyController.cs` | full property Tier com setter CR-01 + cor por tier | ✓ VERIFIED | backing field `_tier`; setter chama `Data = EnemyData.ForTier(value)`; GetTierColor() com 4 branches |
| `Scripts/World/WorldScene.cs` | salva tier antes de mudar de cena | ✓ VERIFIED | `GameState.Instance.PendingEncounterTier = _enemy.Tier` |
| `Scripts/World/CombatScene.cs` | spawn de 3 inimigos com tiles fixos + tier correto para slot 0 | ✓ VERIFIED | Loop i<3; EnemySpawns (10,5)/(10,4)/(10,6); `ec.Tier = (i == 0) ? tier : EnemyTier.Fraco`; setter sincroniza Data (CR-01) |
| `Scripts/Combat/CombatManager.cs` | List<EnemyController>, multi-turno, vitória coletiva, GetEnemyCellPublic com bounds check | ✓ VERIFIED | TurnOrdering.Sort; AllEnemiesDead; EnemyHpChanged; guard CR-02 linha 902 |
| `Scripts/UI/CombatHUD.cs` | lista de iniciativa com EnemyHpChanged | ✓ VERIFIED | OnEnemyHpChanged; _enemyLines; RebuildInitiativeText |
| `Scripts/Combat/CombatSignals.cs` | constante EnemyHpChanged | ✓ VERIFIED | `public const string EnemyHpChanged = "EnemyHpChanged"` |

---

### Key Link Verification

| From | To | Via | Status | Detalhes |
|------|----|-----|--------|----------|
| EnemyData.ForTier | EnemyTier | switch expression | ✓ WIRED | EnemyData.cs: EnemyTier.Chefe presente |
| CombatantData ordering | InitiativeRoll | comparador descendente | ✓ WIRED | TurnOrdering.Sort usa b.InitiativeRoll - a.InitiativeRoll |
| WorldScene.OnCombatTriggered | GameState.PendingEncounterTier | atribuição antes de cena | ✓ WIRED | `GameState.Instance.PendingEncounterTier = _enemy.Tier` |
| CombatScene._Ready | List<EnemyController> | instanciação em loop | ✓ WIRED | Loop i<3 com Duplicate() |
| CombatManager.Initialize | TurnOrdering.Sort | ordenação da lista | ✓ WIRED | CombatManager.cs: TurnOrdering.Sort |
| CombatManager.RemoveDeadEnemy | TurnOrdering.RemoveAtAdjustingCursor | remoção com ajuste | ✓ WIRED | CombatManager.cs: RemoveAtAdjustingCursor |
| GetAttackableCells | _enemyHp | filtro HP>0 + adjacência | ✓ WIRED | CombatManager.cs: filtro `_enemyHp[e] > 0` |
| CombatManager.EnemyHpChanged | CombatHUD initiative list | Connect + OnEnemyHpChanged | ✓ WIRED | CombatHUD.cs: Callable.From<int,int,int>(OnEnemyHpChanged) |
| CombatHUD | lista de combatentes | _enemyLines.Remove ao HP<=0 | ✓ WIRED | CombatHUD.cs: `_enemyLines.Remove(index)` |
| ec.Tier (i==0) setter | ec.Data | Data = EnemyData.ForTier(value) | ✓ WIRED | EnemyController.cs linha 17: setter auto-sincroniza Data — CR-01 FECHADO |
| GetEnemyCellPublic(int) | _enemies[index] | guard antes do acesso | ✓ WIRED | CombatManager.cs linha 902: `if (index < 0 || index >= _enemies.Count) return Vector2I.Zero` — CR-02 FECHADO |

---

### Data-Flow Trace (Level 4)

| Artifact | Data Variable | Source | Produz dados reais | Status |
|----------|---------------|--------|--------------------|--------|
| CombatHUD._initiativeLabel | _enemyLines | EnemyHpChanged emitido em Initialize e ApplyDamageToEnemy | Sim — HP de _enemyHp[e] real | ✓ FLOWING |
| CombatScene._enemies[0] | EnemyController template | tier lido de GameState; setter Tier sincroniza Data | Sim — Data agora reflete o tier correto via setter CR-01 | ✓ FLOWING |
| CombatManager._enemyHp | Dictionary<EnemyController,int> | Initialize usando e.Data.MaxHp | Sim — Data correto para todos os slots após CR-01 | ✓ FLOWING |

---

### Behavioral Spot-Checks

| Behavior | Command | Resultado | Status |
|----------|---------|-----------|--------|
| 147 testes xUnit verdes (POCOs) | dotnet test Tests/ | 147/147 passed (documentado em 07-05-SUMMARY.md) | ✓ PASS |
| EnemyData stats Guri exatos | grep "Def = 12\|Def = 14\|MaxHp = 22" em EnemyData.cs | encontrado nas linhas 32, 40, 50 | ✓ PASS |
| CR-01: setter de Tier sincroniza Data | grep "Data = EnemyData.ForTier(value)" em EnemyController.cs | linha 17 — presente | ✓ PASS |
| CR-02: bounds check em GetEnemyCellPublic | grep "if (index < 0 \|\| index >= _enemies.Count) return Vector2I.Zero" em CombatManager.cs | linha 902 — presente | ✓ PASS |
| Combate 1-vs-3 runtime | Godot editor (manual) | PENDENTE | ? SKIP |

---

### Requirements Coverage

| Requirement | Planos | Descrição | Status | Evidência |
|-------------|--------|-----------|--------|-----------|
| ENEMY-01 | 07-01, 07-02, 07-05 | 4 tiers com stats Guri (Fraco Def10/HP5/1d4, Médio Def12/HP10/1d6, Forte Def14/HP16/1d8, Chefe Def16/HP22/1d8) | ✓ VERIFIED | Stats corretos em EnemyData.cs e propagados para CombatScene via setter Tier (CR-01 fechado). Template slot 0 agora recebe Data correto para qualquer tier. |
| ENEMY-02 | 07-01, 07-03, 07-04 | AI básica: inimigo move para adjacente e ataca; morre quando HP<=0 | ? NEEDS HUMAN | Lógica implementada e testada como POCO; remoção/vitória verificadas em MultiEnemyTests; comportamento runtime requer verificação humana no Godot. |

---

### Anti-Patterns Encontrados

| Arquivo | Linha | Padrão | Severidade | Impacto |
|---------|-------|--------|------------|---------|
| Scripts/UI/CombatHUD.cs | ~320 | GetActionButton retorna new Button() detached em falha | AVISO | Lambdas .Pressed conectadas a botão fora da árvore — falhas silenciosas (WR-02). Não bloqueia o goal da fase. |
| Scripts/Combat/CombatManager.cs | ~355 | AnimateMove async void sem guard pós-await | AVISO | _state.Phase = TurnPhase.Acting pode ser escrito após combate encerrar (WR-04). Não bloqueia; loop de turno tem outros guards. |
| Scripts/Combat/CombatManager.cs | ~629 | Oportunista lê _turnOrder[0].IsPlayer em vez de flag capturada | AVISO | Após remoção de inimigo, índice 0 pode mudar — bônus Ladino pode disparar incorretamente (WR-01). Comportamento de edge case, não bloqueia combate normal. |
| Scripts/UI/CombatHUD.cs | ~542 | _initiativeOrder legado populado mas nunca lido | INFO | Dead code após migração para _enemyLines (IN-03). Sem impacto funcional. |

Nenhum dos anti-patterns acima é bloqueador para o goal da Phase 07. São candidatos para limpeza em fase futura.

---

### Human Verification Required

#### 1. Combate completo 1-vs-3 no Godot

**Test:** Abrir o projeto no editor Godot (`"C:\Program Files\Godot_v4.7\Godot.exe" --path "f:\_geral\Projetos\rupture_broken"`), criar personagem, entrar no mapa, provocar combate com inimigo de tier diferente de Fraco (ex: laranja=Médio), observar:
- 3 inimigos aparecem no lado oposto (1 do tier + 2 vermelho-claro/Fracos)
- Lista de iniciativa no HUD mostra 4 linhas com HP X/MaxX
- Cada inimigo age no seu turno (move e ataca quando adjacente)
- Inimigo morto some da lista e do mapa; combate continua com os restantes
- "VITÓRIA" só ao matar os 3
- Combate não trava (turnos sempre avançam; nenhum await fica pendente)
- Fuga devolve o triggerer ao mapa sem sumir

**Expected:** Todos os critérios acima atendidos sem crash.

**Why human:** Loop async multi-inimigo, rendering, transições de cena e animações requerem o Godot runtime. Plan 04 Task 2 (checkpoint:human-verify, gate blocking) aguarda confirmação.

#### 2. Stats do inimigo principal do tier (confirmação pós-CR-01)

**Test:** Após confirmar que o setter CR-01 está ativo, provocar combate com um inimigo Chefe (roxo). Verificar via floating damage numbers ou debug print que o Chefe tem HP 22 e Defesa 16 — não HP 5 e Defesa 10 (stats de Fraco).

**Expected:** Inimigo Chefe no slot 0 exibe HP 22 na lista de iniciativa do HUD e sobrevive visivelmente mais golpes que um Fraco.

**Why human:** Embora o grep confirme que o setter chama `Data = EnemyData.ForTier(value)`, a confirmação de que o Godot invoca o setter corretamente ao setar `ec.Tier` em CombatScene requer observação em runtime — especialmente porque o nó template já teve `_Ready()` chamado antes da atribuição.

---

## Gaps Summary

**Nenhum gap automaticamente verificável permanece.**

Os dois gaps identificados na verificação inicial foram fechados pelo plano 07-05:

- **CR-01 (FECHADO):** `EnemyController.Tier` é agora full property com setter `{ _tier = value; Data = EnemyData.ForTier(value); }`. Qualquer atribuição a `ec.Tier` — incluindo `CombatScene ec.Tier = (i == 0) ? tier : EnemyTier.Fraco` — sincroniza `Data` imediatamente. Verificado por grep na linha 17 de `EnemyController.cs`.

- **CR-02 (FECHADO):** `GetEnemyCellPublic(int index)` tem guard `if (index < 0 || index >= _enemies.Count) return Vector2I.Zero;` antes de acessar `_enemies[index]`. Verificado por grep na linha 902 de `CombatManager.cs`.

**O único item pendente é a verificação humana** do combate 1-vs-3 no editor Godot (Plan 04 Task 2, checkpoint:human-verify, gate blocking). Isso representa ENEMY-02 no runtime e o success criterion 4 do ROADMAP. Todos os checks automatizáveis passam — 147/147 testes xUnit verdes.

---

_Verified: 2026-06-29T12:00:00Z_
_Verifier: Claude (gsd-verifier)_
_Re-verification: Sim — após gap closure 07-05 (CR-01 + CR-02)_
