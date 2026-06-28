---
phase: 07-inimigos-e-ai
verified: 2026-06-28T04:00:00Z
status: gaps_found
score: 3/5 must-haves verified
overrides_applied: 0
gaps:
  - truth: "Fraco/Médio/Forte/Chefe têm stats corretos (Defesa, HP, dano por tier)"
    status: failed
    reason: "CR-01: o template enemy (i==0 em CombatScene) já teve _Ready() chamado quando a cena carregou. Atribuir ec.Tier depois não reinvoca _Ready, então ec.Data permanece EnemyData.Fraco (Def 10, HP 5, 1d4) para o slot do tier certo. Apenas os duplicados (i=1, i=2) recebem o tier antes de AddChild/_Ready. Na prática, um encontro Chefe/Forte/Médio sempre tem o inimigo principal com stats de Fraco."
    artifacts:
      - path: "Scripts/World/CombatScene.cs"
        issue: "Linha 80: ec.Tier = tier para i==0 ocorre após _Ready() do template — Data não é atualizado. Falta ec.Data = EnemyData.ForTier(ec.Tier) após a atribuição do tier para i==0."
    missing:
      - "Após 'ec.Tier = (i == 0) ? tier : EnemyTier.Fraco;' adicionar 'ec.Data = EnemyData.ForTier(ec.Tier);' para forçar a re-sincronização de Data no template (i==0)."
  - truth: "GetEnemyCellPublic(int index) — acesso indexado sem bounds check — crash latente"
    status: partial
    reason: "CR-02: GetEnemyCellPublic(int index) (linha 900 CombatManager.cs) chama GetEnemyCell(_enemies[index]) sem guard. GetEnemyName (linha 892) já tem o guard correto (index < 0 || index >= _enemies.Count). Se um índice inválido for passado, lança ArgumentOutOfRangeException e trava o loop de combate. Não é uma falha garantida em gameplay normal, mas é uma API pública sem proteção."
    artifacts:
      - path: "Scripts/Combat/CombatManager.cs"
        issue: "Linha 900: public Vector2I GetEnemyCellPublic(int index) => GetEnemyCell(_enemies[index]); — sem bounds check, diferente de GetEnemyName que tem guard."
    missing:
      - "Adicionar guard: 'if (index < 0 || index >= _enemies.Count) return Vector2I.Zero;' antes de GetEnemyCell(_enemies[index])."
human_verification:
  - test: "Combate completo 1-vs-3 no editor Godot"
    expected: "3 inimigos aparecem com cores distintas (1 do tier + 2 Fracos); lista de iniciativa mostra HP por combatente; cada inimigo age no seu turno; inimigo morto some da lista e da arena; vitória só quando 3 morrem; combate não trava nem crasha; fuga devolve triggerer ao mapa."
    why_human: "Loop async multi-inimigo, transição de cena, rendering e comportamento visual não são verificáveis sem o Godot runtime. Plan 04 Task 2 (checkpoint:human-verify, gate blocking) está em status AGUARDANDO VERIFICACAO DO USUARIO."
  - test: "Stats do inimigo principal do tier (após fix do CR-01)"
    expected: "Um inimigo Médio em slot 0 deve ter Def 12, HP 10, 1d6 — não Def 10, HP 5, 1d4 (Fraco). Verificar no Inspector do Godot ou via floating damage numbers."
    why_human: "O bug afeta Data em runtime (calculado em _Ready); confirmação visual ou de debug é necessária após aplicar o fix."
---

# Phase 07: Inimigos e AI — Verification Report

**Phase Goal:** 4 tiers de inimigo com stats Guri e AI básica atacam no turno deles.
**Verified:** 2026-06-28T04:00:00Z
**Status:** gaps_found
**Re-verification:** No — verificação inicial

---

## Goal Achievement

### Observable Truths (Success Criteria do ROADMAP)

| # | Truth | Status | Evidence |
|---|-------|--------|----------|
| 1 | Fraco/Médio/Forte/Chefe têm stats corretos (Defesa, HP, dano por tier) | ✗ FAILED | EnemyData.cs contém todas as fábricas com stats corretos; enum EnemyTier com 4 valores; ForTier despacha corretamente. Porém CombatScene.cs linha 80 atribui ec.Tier ao template (i==0) DEPOIS de _Ready() ter rodado — ec.Data permanece Fraco. CR-01 do code review. |
| 2 | AI move inimigo para perto do jogador e ataca no turno | ? UNCERTAIN | CombatManager.ExecuteSingleEnemyTurn implementado com EnemyAI.NextStep + IsWalkableForEnemy. Verificável somente no Godot runtime. |
| 3 | Inimigo morre quando HP <= 0, removido do combate | ✓ VERIFIED | RemoveDeadEnemy() chama TurnOrdering.RemoveAtAdjustingCursor + QueueFree. _enemies mantida estável; _enemyHp marca morte. Testado via MultiEnemyTests (8 testes verdes). |
| 4 | Combate com 2-3 inimigos resolve sem travar ou crashar | ? UNCERTAIN | Plan 04 Task 2 (checkpoint:human-verify, gate blocking) está AGUARDANDO confirmação do usuário. Não pode ser verificado automaticamente. |

**Score:** 1/4 truths verificadas automaticamente com segurança (SC3). SC1 falhou. SC2 e SC4 requerem verificação humana.

**Nota sobre pontuação:** As must-haves dos PLANs são mais granulares; avaliadas abaixo.

---

### Must-Haves dos PLANs (merge de todas as 4 PLANs)

#### Plan 01 — Dados POCO

| # | Truth | Status | Evidence |
|---|-------|--------|----------|
| 1 | EnemyData.Medio retorna Def 12, HP 10, DamageDie 6 | ✓ VERIFIED | EnemyData.cs linha 30-37; 14/14 testes EnemyDataTests verdes |
| 2 | EnemyData.Forte retorna Def 14, HP 16, DamageDie 8 | ✓ VERIFIED | EnemyData.cs linha 39-45 |
| 3 | EnemyData.Chefe retorna Def 16, HP 22, DamageDie 8 | ✓ VERIFIED | EnemyData.cs linha 47-52 |
| 4 | EnemyData.ForTier(EnemyTier) retorna instância correta | ✓ VERIFIED | EnemyData.cs linha 55-62; switch expression completo |
| 5 | Ordenação de iniciativa coloca jogador acima de inimigos empatados | ✓ VERIFIED | TurnOrdering.Sort em CombatantData.cs; 8/8 CombatantDataTests verdes |
| 6 | Remover combatente antes do cursor decrementa índice corretamente | ✓ VERIFIED | TurnOrdering.RemoveAtAdjustingCursor; testes RemoveBeforeCursor_DecrementsCursor |

#### Plan 02 — Pipeline de Tier e Spawn

| # | Truth | Status | Evidence |
|---|-------|--------|----------|
| 7 | EnemyControllers configuráveis com tier via [Export] | ✓ VERIFIED | EnemyController.cs linha 13: [Export] public EnemyTier Tier |
| 8 | Cor do sprite reflete o tier | ✓ VERIFIED | GetTierColor() com 4 branches; Chefe = new Color(0.5f, 0.1f, 0.8f) |
| 9 | Ao disparar combate, tier salvo em GameState.PendingEncounterTier | ✓ VERIFIED | WorldScene.cs linha 165: GameState.Instance.PendingEncounterTier = _enemy.Tier |
| 10 | CombatScene spawna 3 inimigos: 1 do tier + 2 Fracos | ✗ FAILED (parcial) | Estrutura de spawn correta (loop i<3, EnemySpawns fixos, EnemyTier.Fraco para i>0). Mas i==0 usa template node cujo _Ready já rodou — ec.Data = EnemyData.Fraco, não ForTier(tier). CR-01. |

#### Plan 03 — CombatManager Multi-Inimigo

| # | Truth | Status | Evidence |
|---|-------|--------|----------|
| 11 | Initialize aceita List<EnemyController>, rola iniciativa individual | ✓ VERIFIED | CombatManager.cs linha 143; TurnOrdering.Sort na linha 169; 147/147 testes verdes |
| 12 | Cada inimigo vivo age no seu turno | ? UNCERTAIN | ExecuteSingleEnemyTurn implementado; requer runtime Godot |
| 13 | Inimigo com HP<=0 removido da ordem; cursor não desalinha | ✓ VERIFIED | RemoveDeadEnemy + TurnOrdering.RemoveAtAdjustingCursor; testado em MultiEnemyTests |
| 14 | Vitória só quando TODOS os inimigos têm HP<=0 | ✓ VERIFIED | MultiEnemyLogic.AllEnemiesDead; CombatManager.cs linha 835 |
| 15 | GetAttackableCells retorna inimigos vivos adjacentes | ✓ VERIFIED | CombatManager.cs linha 929-941; filtra HP>0 |
| 16 | IsWalkable/IsWalkableForEnemy bloqueiam todos os inimigos vivos | ✓ VERIFIED | CombatManager.cs linha 967-1007; iteração sobre _enemies com filtro HP>0 |

#### Plan 04 — HUD Multi-Inimigo

| # | Truth | Status | Evidence |
|---|-------|--------|----------|
| 17 | Lista de iniciativa mostra [Nome] HP X/MaxX por combatente | ✓ VERIFIED | CombatHUD.cs RebuildInitiativeText() linha 530-540; formato "$"{kv.Value.name} HP {kv.Value.hp}/{kv.Value.maxHp}"" |
| 18 | Linha de inimigo some quando morre | ✓ VERIFIED | OnEnemyHpChanged linha 517: _enemyLines.Remove(index) quando hp<=0 |
| 19 | HP de cada inimigo atualiza via EnemyHpChanged | ✓ VERIFIED | CombatHUD.cs linha 309-310: Connect EnemyHpChanged; OnEnemyHpChanged atualiza _enemyLines |
| 20 | Combate completo sem travar ou crashar | ? UNCERTAIN | Checkpoint humano pendente (Plan 04 Task 2) |

**Score consolidado dos PLANs:** 13/20 truths verificadas automaticamente; 1 falhou (CR-01); 4 incertas (requerem runtime); 2 incertas (requerem runtime + dependem do fix do CR-01).

---

### Required Artifacts

| Artifact | Expected | Status | Details |
|----------|----------|--------|---------|
| `Scripts/Systems/EnemyData.cs` | enum EnemyTier + fábricas + ForTier | ✓ VERIFIED | 64 linhas, todos os 4 tiers com stats Guri exatos |
| `Scripts/Combat/CombatantData.cs` | record CombatantData + TurnOrdering + MultiEnemyLogic | ✓ VERIFIED | 51 linhas, POCO puro sem using Godot |
| `Tests/Systems/EnemyDataTests.cs` | testes Medio/Forte/Chefe/ForTier | ✓ VERIFIED | Contém Medio, Forte, Chefe, ForTier; 14 testes |
| `Tests/Combat/CombatantDataTests.cs` | testes Sort e RemoveAtAdjustingCursor | ✓ VERIFIED | Sort_PlayerWinsTieWithEnemy presente; 8 testes |
| `Tests/Combat/MultiEnemyTests.cs` | testes multi-inimigo | ✓ VERIFIED | Initiative_PlayerWinsTie, AllEnemiesDead_OneAlive_False; 8 testes |
| `Scripts/Systems/GameState.cs` | campo PendingEncounterTier | ✓ VERIFIED | Linha 32: public EnemyTier PendingEncounterTier |
| `Scripts/Combat/EnemyController.cs` | [Export] EnemyTier Tier + cor por tier | ✓ VERIFIED | Linha 13, GetTierColor() com 4 branches |
| `Scripts/World/WorldScene.cs` | salva tier antes de mudar de cena | ✓ VERIFIED | Linha 165: PendingEncounterTier = _enemy.Tier |
| `Scripts/World/CombatScene.cs` | spawn de 3 inimigos com tiles fixos | ✗ PARTIAL | Estrutura correta; bug CR-01 no template (i==0) não re-sincroniza Data |
| `Scripts/Combat/CombatManager.cs` | List<EnemyController>, multi-turno, vitória coletiva | ✓ VERIFIED | Completo; TurnOrdering.Sort, AllEnemiesDead, EnemyHpChanged |
| `Scripts/UI/CombatHUD.cs` | lista de iniciativa com EnemyHpChanged | ✓ VERIFIED | OnEnemyHpChanged, _enemyLines, RebuildInitiativeText |
| `Scripts/Combat/CombatSignals.cs` | constante EnemyHpChanged | ✓ VERIFIED | Linha 41: public const string EnemyHpChanged = "EnemyHpChanged" |

---

### Key Link Verification

| From | To | Via | Status | Details |
|------|----|-----|--------|---------|
| EnemyData.ForTier | EnemyTier | switch expression | ✓ WIRED | EnemyData.cs linha 55-62; EnemyTier.Chefe presente |
| CombatantData ordering | InitiativeRoll | comparador descendente | ✓ WIRED | TurnOrdering.Sort usa b.InitiativeRoll - a.InitiativeRoll |
| WorldScene.OnCombatTriggered | GameState.PendingEncounterTier | atribuição antes de cena | ✓ WIRED | WorldScene.cs linha 165 |
| CombatScene._Ready | List<EnemyController> | instanciação em loop | ✓ WIRED | Loop i<3 com Duplicate() |
| CombatManager.Initialize | TurnOrdering.Sort | ordenação da lista | ✓ WIRED | CombatManager.cs linha 169 |
| CombatManager.RemoveDeadEnemy | TurnOrdering.RemoveAtAdjustingCursor | remoção com ajuste | ✓ WIRED | CombatManager.cs linha 857 |
| GetAttackableCells | _enemyHp | filtro HP>0 + adjacência | ✓ WIRED | CombatManager.cs linha 935 |
| CombatManager.EnemyHpChanged | CombatHUD initiative list | Connect + OnEnemyHpChanged | ✓ WIRED | CombatHUD.cs linha 309-310 |
| CombatHUD | lista de combatentes | _enemyLines.Remove ao HP<=0 | ✓ WIRED | CombatHUD.cs linha 517 |
| ec.Tier (i==0) | ec.Data | ForTier após _Ready | ✗ NOT_WIRED | CombatScene.cs: ec.Data = EnemyData.ForTier(ec.Tier) ausente para template — CR-01 |

---

### Data-Flow Trace (Level 4)

| Artifact | Data Variable | Source | Produz dados reais | Status |
|----------|---------------|--------|--------------------|--------|
| CombatHUD._initiativeLabel | _enemyLines | EnemyHpChanged emitido em Initialize e ApplyDamageToEnemy | Sim — HP de _enemyHp[e] real | ✓ FLOWING |
| CombatScene._enemies | EnemyController list | template.Duplicate() + tier de GameState | Parcial — tier correto para i=1,2; Data errado para i=0 | ✗ HOLLOW (i==0) |
| CombatManager._enemyHp | Dictionary<EnemyController,int> | Initialize usando e.Data.MaxHp | Depende de Data — se Data = Fraco incorretamente, HP inicial = 5 para template | ✗ HOLLOW (i==0) |

---

### Behavioral Spot-Checks

| Behavior | Command | Result | Status |
|----------|---------|--------|--------|
| 147 testes xUnit verdes (POCOs) | dotnet test Tests/ | 147/147 passed | ✓ PASS |
| EnemyData stats Guri exatos | grep "Def = 12\|Def = 14\|MaxHp = 22" Scripts/Systems/EnemyData.cs | encontrado | ✓ PASS |
| TurnOrdering.Sort usa InitiativeRoll | grep "InitiativeRoll" Scripts/Combat/CombatantData.cs | encontrado | ✓ PASS |
| Combate 1-vs-3 runtime | Godot editor (manual) | PENDENTE | ? SKIP |

---

### Requirements Coverage

| Requirement | Planos | Descrição | Status | Evidência |
|-------------|--------|-----------|--------|-----------|
| ENEMY-01 | 07-01, 07-02 | 4 tiers com stats Guri (Fraco Def10/HP5/1d4, Médio Def12/HP10/1d6, Forte Def14/HP16/1d8, Chefe Def16+/HP22+/1d8+) | ✗ PARCIAL | Stats corretos em EnemyData.cs e no EnemyController._Ready via ForTier; mas CombatScene CR-01 faz slot 0 sempre usar Fraco em combat |
| ENEMY-02 | 07-01, 07-03, 07-04 | AI básica: inimigo move para adjacente e ataca; morre quando HP<=0 | ? INCERTO | Lógica implementada e testada como POCO; runtime requer verificação humana |

---

### Anti-Patterns Encontrados

| Arquivo | Linha | Padrão | Severidade | Impacto |
|---------|-------|--------|------------|---------|
| Scripts/World/CombatScene.cs | 80 | ec.Tier atribuído ao template após _Ready(); ec.Data não re-sincronizado | BLOQUEADOR | Template enemy sempre usa stats Fraco independente do tier (CR-01) |
| Scripts/Combat/CombatManager.cs | 900 | GetEnemyCellPublic(int index) sem bounds check | AVISO | Crash latente se índice inválido for passado; GetEnemyName tem guard mas esta sobrecarga não |
| Scripts/UI/CombatHUD.cs | 320 | GetActionButton retorna new Button() detached em falha | AVISO | Lambdas .Pressed conectadas a botão fora da árvore — falhas silenciosas (WR-02) |
| Scripts/Combat/CombatManager.cs | 355 | AnimateMove async void sem guard pós-await | AVISO | _state.Phase = TurnPhase.Acting escrito após combate encerrar (WR-04) |
| Scripts/Combat/CombatManager.cs | 629 | Oportunista lê _turnOrder[0].IsPlayer em vez de flag capturada no Initialize | AVISO | Após remoção de inimigo, índice 0 pode mudar — bônus dispara incorretamente (WR-01) |
| Scripts/UI/CombatHUD.cs | 542-549 | _initiativeOrder legado populado mas nunca lido | INFO | Dead code após migração para _enemyLines (IN-03) |

---

### Human Verification Required

#### 1. Combate completo 1-vs-3 no Godot

**Test:** Abrir o projeto no editor (`"C:\Program Files\Godot_v4.7\Godot.exe" --path "f:\_geral\Projetos\rupture_broken"`), criar personagem, entrar no mapa, provocar combate com inimigo de qualquer tier diferente de Fraco (ex: laranja=Médio), observar:
- 3 inimigos aparecem no lado oposto (1 do tier + 2 vermelho-claro)
- Lista de iniciativa no HUD mostra 4 linhas com HP X/MaxX
- Cada inimigo age no seu turno (move e ataca quando adjacente)
- Inimigo morto some da lista e do mapa; combate continua
- "VITÓRIA" só ao matar os 3
- Combate não trava (turnos sempre avançam)

**Expected:** Todos os critérios acima atendidos sem crash.

**Why human:** Loop async multi-inimigo, rendering, transições de cena — requerem Godot runtime. Plan 04 Task 2 checkpoint:human-verify (gate blocking) aguarda confirmação.

#### 2. Stats do inimigo principal do tier (post-fix CR-01)

**Test:** Após aplicar o fix de CR-01 (`ec.Data = EnemyData.ForTier(ec.Tier)` para i==0 em CombatScene), provocar combate com Chefe (roxo). Verificar via floating damage numbers ou via debug print que o Chefe tem HP 22, Def 16 — não HP 5, Def 10.

**Expected:** Chefe com Def 16, HP 22 em slot 0 da arena.

**Why human:** Bug afeta `Data` calculado em `_Ready()` — requer inspeção no runtime Godot após o fix.

---

## Gaps Summary

**1 gap bloqueador crítico** (CR-01) e **1 gap de aviso** (CR-02):

**Gap crítico (CR-01):** O template enemy em `CombatScene.cs` (slot i=0) sempre spawna com stats de Fraco porque `_Ready()` já foi invocado quando a cena carregou. Atribuir `ec.Tier = tier` depois não reinvoca `_Ready()` nem atualiza `ec.Data`. A correção é uma única linha após a atribuição do tier:

```csharp
ec.Tier = (i == 0) ? tier : EnemyTier.Fraco;
ec.Data = EnemyData.ForTier(ec.Tier);  // re-sincroniza Data para o template
```

Isso faz com que ENEMY-01 ("4 tiers com stats corretos") e success criterion 1 do ROADMAP falhem para qualquer encontro com tier != Fraco.

**Gap de aviso (CR-02):** `GetEnemyCellPublic(int index)` é uma API pública sem bounds check. Adicionar `if (index < 0 || index >= _enemies.Count) return Vector2I.Zero;` elimina o risco de crash.

**Verificação humana pendente:** Plan 04 Task 2 (checkpoint:human-verify, gate blocking) ainda aguarda o usuário rodar o combate 1-vs-3 completo no Godot editor e confirmar que não trava.

---

_Verified: 2026-06-28T04:00:00Z_
_Verifier: Claude (gsd-verifier)_
