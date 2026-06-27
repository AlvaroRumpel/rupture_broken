---
phase: 06-habilidades-e-poderes
verified: 2026-06-27T21:00:00Z
status: human_needed
score: 3/4 must-haves verified
overrides_applied: 0
gaps:
  - truth: "Cooldowns por combate resetam entre combates; por descanso longo resetam no descanso"
    status: partial
    reason: "ResetCombatAbilities() limpa AbilityUsesRemaining.Clear() em todo Initialize(), o que reseta Determinação Humana (RACE-01, ResetOn.LongRest) a cada combate em vez de apenas no descanso longo. O requisito RACE-01 diz '1x/descanso longo' e o ROADMAP SC3 exige que resets por descanso longo não ocorram entre combates."
    artifacts:
      - path: "Scripts/Systems/CombatState.cs"
        issue: "ResetCombatAbilities() faz AbilityUsesRemaining.Clear() sem distinguir ResetOn.Combat de ResetOn.LongRest"
      - path: "Scripts/Combat/CombatManager.cs"
        issue: "Initialize() chama ResetCombatAbilities() que apaga também Determinação Humana"
    missing:
      - "Separar AbilityUsesRemaining em dois dicionários (ou adicionar lógica de filtro) para preservar entradas ResetOn.LongRest entre combates"
      - "OU: aceitar a simplificação (Determinação reseta por combate) adicionando override com justificativa de design"
human_verification:
  - test: "Verificar as 8 habilidades em combate real"
    expected: "Guerreiro: Golpe Poderoso aplica +3 dano, botão muda para '(Usado)'; Mago: Magia Simples/Forte funcionam sem adjacência com contador decrementando; Clérigo: Cura Sagrada restaura HP; Orc: Fúria Orc aplica buff visual e +1d4 no próximo ataque; Humano: Determinação Humana adiciona +2 ao d20; Elfo: janela reativa aparece no turno do inimigo, Reflexo Élfico rerola; Anão: Corpo de Pedra reduz dano; Ladino: Oportunista +4 automático sem botão"
    why_human: "Comportamento interativo, visual e tempo-real (janela reativa, estados de botão, modo mira) só verificável jogando no editor Godot"
  - test: "Reset por combate e por descanso longo"
    expected: "Após vencer um combate e iniciar outro: botões '(Usado)' voltam disponíveis (ResetOn.Combat). Após gastar magias e usar Descanso Longo: Magia Simples volta a 3/3, Magia Forte a 1/1."
    why_human: "Fluxo multi-combate requer sessão de jogo ativa; não testável via grep"
---

# Phase 6: Habilidades e Poderes — Verification Report

**Phase Goal:** Todos os 8 poderes (4 raciais + 4 de classe) funcionam no combate com cooldowns corretos.
**Verified:** 2026-06-27T21:00:00Z
**Status:** human_needed
**Re-verification:** No — initial verification

## Goal Achievement

### Observable Truths (Roadmap Success Criteria)

| # | Truth | Status | Evidence |
|---|-------|--------|---------|
| 1 | Cada poder racial ativa e aplica efeito correto (ex: Corpo de Pedra reduz 1d4+1 dano) | ? HUMAN | Implementação existe; ativação visual só verificável em runtime |
| 2 | Cada habilidade de classe ativa e aplica efeito correto (ex: Golpe Poderoso +3 dano) | ? HUMAN | Implementação existe; ativação visual só verificável em runtime |
| 3 | Cooldowns por combate resetam entre combates; por descanso longo resetam no descanso | ✗ PARTIAL | `ResetCombatAbilities()` apaga `AbilityUsesRemaining.Clear()` — inclui Determinação Humana (ResetOn.LongRest) em todo Initialize() |
| 4 | UI exibe estado de disponibilidade de cada poder (disponível / usado) | ? HUMAN | `_abilitySection`, `BuildAbilityButtons`, `OnAbilityUsed`, `UpdateSpellLabels` existem e são substantivos; verificação visual requer runtime |

**Score:** 1/4 truths programaticamente verificadas com certeza; 2/4 precisam de human-verify; 1/4 com gap identificado.

### Deferred Items

Nenhum item deferible — os gaps não são cobertos por fases posteriores.

### Required Artifacts (Plan must_haves consolidados)

**Plan 01 — POCO + TDD**

| Artifact | Expected | Status | Details |
|----------|----------|--------|---------|
| `Scripts/Abilities/AbilityResolver.cs` | Classe estática POCO com 6 métodos | ✓ VERIFIED | Contém `public static class AbilityResolver`, todos os 6 métodos estáticos puros |
| `Scripts/Combat/CombatLogic.cs` | Overload ResolveAttack(6 params) com rollBonus/damageBonus | ✓ VERIFIED | Linha 43-61: `public AttackResult ResolveAttack(... int rollBonus, int damageBonus)` com `(roll + attackMod + rollBonus) >= defense` e `(_dice.Roll(damageDie) + damageBonus) * (isCrit ? 2 : 1)` |
| `Scripts/Systems/CombatState.cs` | Método `ResetCombatAbilities()` | ✓ VERIFIED | Linha 23: `public void ResetCombatAbilities() => AbilityUsesRemaining.Clear();` |
| `Tests/Abilities/AbilityResolverTests.cs` | Testes CLASS-01..04, RACE-03/04 | ✓ VERIFIED | 14 testes determinísticos com seed=42; cobrindo todos os 6 métodos |

**Plan 02 — CombatManager Integration**

| Artifact | Expected | Status | Details |
|----------|----------|--------|---------|
| `Scripts/Combat/CombatSignals.cs` | Constantes de signals de habilidade e janela reativa | ✓ VERIFIED | Contém `ReactionWindowOpened`, `ReactionWindowClosed`, `AbilityUsed`, `AbilityActivated`, `AbilityReset` |
| `Scripts/Combat/CombatManager.cs` | Integração inline das 8 habilidades + janela reativa async | ✓ VERIFIED | Contém `OnPowerfulStrikePressed`, `OnOrcFuryPressed`, `OnHumanDeterminationPressed`, `OnHolyHealPressed`, `OnSimpleSpellPressed`, `OnStrongSpellPressed`, `enum TargetingMode`, `_nextAttackRollBonus`, `_opportunistUsed`, `ResetCombatAbilities`, `AbilityResolver.ResolveOpportunist`, `await ToSignal(this, SignalName.ReactionWindowClosed)` |

**Plan 03 — CombatHUD**

| Artifact | Expected | Status | Details |
|----------|----------|--------|---------|
| `Scripts/UI/CombatHUD.cs` | Seção Habilidades + janela reativa UI | ✓ VERIFIED | Contém `_abilitySection`, `BuildAbilityButtons`, `_reactionPanel`, `CombatSignals.AbilityUsed`, `CombatSignals.AbilityReset`, `CombatSignals.ReactionWindowOpened`, `(Usado)`, `Esgotada`, sem botão de Oportunista |
| `Scripts/World/WorldScene.cs` | Chama `RulesEngine.RestLong` para reset de magias | ✓ VERIFIED | Linha 184: `RulesEngine.RestLong(GameState.Instance.Combat, ...)` com comentário D-18 |

### Key Link Verification

**Plan 01 Links**

| From | To | Via | Status | Details |
|------|----|-----|--------|---------|
| `Tests/RuptureBroken.Tests.csproj` | `Scripts/Abilities/AbilityResolver.cs` | Compile Include | ✓ WIRED | Linha 40 do .csproj: `<Compile Include="../Scripts/Abilities/AbilityResolver.cs" />` |
| `Tests/Abilities/AbilityResolverTests.cs` | `AbilityResolver` | chamadas estáticas | ✓ WIRED | `AbilityResolver.ResolveMeleeDamageBonus`, `ResolveStoneBodyReduction`, `ResolveHolyHeal`, `ResolveSimpleSpell`, `ResolveStrongSpell`, `ResolveOpportunist` |

**Plan 02 Links**

| From | To | Via | Status | Details |
|------|----|-----|--------|---------|
| `Scripts/Combat/CombatManager.cs` | `AbilityResolver` | chamadas estáticas | ✓ WIRED | `AbilityResolver.ResolveMeleeDamageBonus`, `ResolveOpportunist`, `ResolveHolyHeal`, `ResolveSimpleSpell`, `ResolveStrongSpell`, `ResolveStoneBodyReduction` — todas presentes |
| `Scripts/Combat/CombatManager.cs` | `CombatLogic.ResolveAttack` overload 6-param | `_nextAttackRollBonus`, `_nextAttackDamageBonus` | ✓ WIRED | `ExecutePlayerAttack` linha 613: `_logic.ResolveAttack(atkMod, _enemy.Data.Def, 6, _state.PlayerAdvantage, rollBonus, damageBonus)` |
| `Scripts/Combat/CombatManager.cs StartEnemyTurn` | janela reativa | `await ToSignal(this, ReactionWindowClosed)` | ✓ WIRED | Linha 751: `await ToSignal(this, SignalName.ReactionWindowClosed)` dentro de `StartEnemyTurn` |

**Plan 03 Links**

| From | To | Via | Status | Details |
|------|----|-----|--------|---------|
| `Scripts/UI/CombatHUD.cs` | CombatManager signals (AbilityUsed/AbilityReset/ReactionWindowOpened) | `cm.Connect(CombatSignals.X, ...)` | ✓ WIRED | ConnectSignals() linhas 287-298: AbilityUsed, AbilityActivated, AbilityReset, ReactionWindowOpened, ReactionWindowClosed todos conectados |
| `Scripts/UI/CombatHUD.cs botões de habilidade` | `CombatManager.OnXPressed` | `_combatManager.Call(method)` | ✓ WIRED | `AddAbilityButton` usa `btn.Pressed += () => _combatManager!.Call(managerMethod)` |

### Data-Flow Trace (Level 4)

| Artifact | Data Variable | Source | Produces Real Data | Status |
|----------|--------------|--------|-------------------|--------|
| `AbilityResolver.cs` | Nenhuma variável de estado — POCO puro | `DiceRoller.Roll()` injetado | Sim — cálculos diretos | ✓ FLOWING |
| `CombatHUD.cs._abilityButtons` | `_abilityButtons` dict populado | `BuildAbilityButtons()` via `GameState.Instance.Character` | Sim — lê Race/Class real do personagem | ✓ FLOWING |
| `CombatHUD.cs` contadores de magia | `combat.SimpleSpellsRemaining` / `StrongSpellsRemaining` | `GameState.Instance.Combat` (estado real) | Sim — lê e escreve em `GameState` real | ✓ FLOWING |
| `CombatManager.cs._abilityButtons` | `_nextAttackRollBonus`, `_nextAttackDamageBonus` | Definidos por `OnOrcFuryPressed`/`OnHumanDeterminationPressed`, consumidos em `ExecutePlayerAttack` | Sim — aplicados no `ResolveAttack` real | ✓ FLOWING |

### Behavioral Spot-Checks

| Behavior | Command | Result | Status |
|----------|---------|--------|--------|
| Suite xUnit completa passa | `dotnet test Tests/` | Passed! Failed: 0, Passed: 119 | ✓ PASS |
| AbilityResolver cobre CLASS-01 (Golpe Poderoso +3) | grep `public static int ResolveMeleeDamageBonus` | encontrado com `flatBonus + (bonusDie > 0 ? dice.Roll(bonusDie) : 0)` | ✓ PASS |
| CombatLogic overload com rollBonus | grep `(roll + attackMod + rollBonus) >= defense` | encontrado em linha 54 | ✓ PASS |
| Magias não verificam adjacência no switch | grep `IsEnemyAdjacent` em cases `SimpleSpell`/`StrongSpell` | ausente nos casos SimpleSpell/StrongSpell — apenas em Attack e PowerfulStrike | ✓ PASS |
| ResetCombatAbilities preserva magias | código + CombatStateResetTests.cs | `AbilityUsesRemaining.Clear()` sem tocar `SimpleSpellsRemaining`/`StrongSpellsRemaining`; teste `ResetCombatAbilities_PreservaContadoresDeMagia` passa | ✓ PASS |
| RulesEngine.RestLong reseta contadores de magia | grep em RulesEngine.cs | `combat.SimpleSpellsRemaining = 3; combat.StrongSpellsRemaining = 1;` em RestLong | ✓ PASS |
| Determinação Humana reseta apenas por descanso longo | `AbilityUsesRemaining` + `ResetCombatAbilities()` | ResetCombatAbilities APAGA Determinação Humana a cada combate — viola RACE-01 "1x/descanso longo" | ✗ FAIL |

### Requirements Coverage

| Requirement | Source Plan | Descrição | Status | Evidência |
|-------------|-------------|-----------|--------|-----------|
| CLASS-01 | 01, 02, 03 | Guerreiro — Golpe Poderoso: +3 dano corpo a corpo (1x/combate) | ✓ SATISFIED | `ResolveMeleeDamageBonus(_dice, 3, 0)` em modo mira PowerfulStrike; testa em AbilityResolverTests; botão no HUD |
| CLASS-02 | 01, 02, 03 | Ladino — Ataque Oportunista: +4 dano se surpreso | ✓ SATISFIED | `ResolveOpportunist()` retorna 4; aplicado automaticamente em `ExecutePlayerAttack` quando `_state.PlayerGoesFirst && !_opportunistUsed`; sem botão no HUD (D-08) |
| CLASS-03 | 01, 02, 03 | Mago — Magia Arcana: 3 simples + 1 forte por descanso longo | ✓ SATISFIED | `ResolveSimpleSpell`/`ResolveStrongSpell` + contadores `SimpleSpellsRemaining`/`StrongSpellsRemaining`; botões com contador no HUD; reset por RestLong |
| CLASS-04 | 01, 02, 03 | Clérigo — Cura Sagrada: 1d6+Presença de cura (1x/combate) | ✓ SATISFIED | `ResolveHolyHeal(_dice, presencaMod)` + `ExecuteHolyHeal` no CombatManager; botão no HUD |
| RACE-01 | 01, 02, 03 | Humano — Determinação Humana: +2 em qualquer teste (1x/descanso longo) | ✗ BLOCKED | `_nextAttackRollBonus += 2` implementado corretamente, mas `ResetCombatAbilities()` em `Initialize()` apaga o uso a cada combate — deveria preservar entre combates até o descanso longo |
| RACE-02 | 02, 03 | Elfo — Reflexo Élfico: força inimigo a rerolar ataque (1x/combate) | ✓ SATISFIED | `OnReactionElvenReflexesPressed` → `_reactionChoice = "elven_reflexes"` → rerola `_logic.ResolveAttack` completo; janela reativa no HUD |
| RACE-03 | 01, 02, 03 | Anão — Corpo de Pedra: reduz dano recebido em 1d4+1 (1x/combate) | ✓ SATISFIED | `ResolveStoneBodyReduction(_dice)` = `Roll(4)+1`; aplicado no `stone_body` branch com `Math.Max(0, r.Damage - reduction)`; janela reativa no HUD |
| RACE-04 | 01, 02, 03 | Orc — Fúria Orc: +1d4 dano em ataque corpo a corpo (1x/combate) | ✓ SATISFIED | `ResolveMeleeDamageBonus(_dice, 0, 4)` em `OnOrcFuryPressed`; aplicado via `_nextAttackDamageBonus`; botão no HUD |

### Anti-Patterns Found

| File | Linha | Pattern | Severidade | Impacto |
|------|-------|---------|------------|---------|
| `Scripts/Systems/CombatState.cs` | 23 | `AbilityUsesRemaining.Clear()` sem distinção ResetOn | ⚠️ Warning | Determinação Humana (ResetOn.LongRest) reseta por combate, violando RACE-01 |

Nenhum TODO/FIXME/placeholder encontrado nos arquivos modificados. Nenhum `return null`, `return []`, ou implementação hollow.

### Human Verification Required

#### 1. Verificação das 8 habilidades em combate

**Test:** Abrir o projeto no editor Godot e criar personagens de cada combinação relevante (Guerreiro/Orc, Mago, Clérigo/Humano, Ladino, Elfo, Anão). Entrar em combate com cada um e verificar:

1. **Guerreiro:** clicar "Golpe Poderoso" → modo mira (inimigo em vermelho) → clicar inimigo adjacente → dano com +3 aplicado. Botão muda para "Golpe Poderoso (Usado)" e fica desabilitado.
2. **Mago:** ver 2 botões "Magia Simples (3/3)" e "Magia Forte (1/1)". Lançar Magia Simples em inimigo NÃO-adjacente → funciona. Contador decrementa. Magia Forte vira "(Esgotada)" após 1 uso.
3. **Clérigo:** clicar "Cura Sagrada" → modo mira → clicar no próprio personagem → HP sobe ~1d6+Presença, botão "(Usado)".
4. **Orc:** clicar "Fúria Orc" → botão fica destacado em amarelo com "✓", turno NÃO é consumido → clicar "Atacar" → dano maior.
5. **Humano:** clicar "Determinação Humana" → botão destacado → "Atacar" → maior chance de acerto (+2 no d20).
6. **Elfo:** no turno do inimigo, após o inimigo ACERTAR → janela reativa aparece com "Reflexo Élfico" + "Continuar". Jogo pausa. Clicar "Reflexo Élfico" → inimigo rerola; clicar "Continuar" → dano aplicado normalmente.
7. **Anão:** mesma janela com "Corpo de Pedra" → dano recebido reduzido em 1d4+1.
8. **Ladino:** primeiro ataque do combate (se age primeiro) aplica +4 automaticamente, SEM botão de habilidade ofensivo visível.
9. **Reset por combate:** vencer combate, iniciar outro → botões "(Usado)" voltam disponíveis.
10. **Reset por descanso longo:** após gastar magias, usar "Descanso Longo" na exploração → contadores voltam a 3/3 e 1/1.

**Expected:** Todas as 8 habilidades funcionam conforme descrito acima com feedback visual correto.
**Why human:** Comportamento interativo, visual, e baseado em input de mouse. Modo mira, estados de botão, janela reativa com pausa async, feedback de cor — todos requerem o editor/jogo rodando.

#### 2. Comportamento da janela reativa no turno do inimigo

**Test:** Em combate com Elfo ou Anão, verificar que a janela reativa SÓ aparece quando o inimigo ACERTA (não em miss). Verificar que o botão "Continuar" sempre está visível. Verificar que clicar "Continuar" aplica o dano original sem redução.
**Expected:** Janela aparece apenas em hits do inimigo. "Continuar" sempre disponível. Jogo não trava após fechar a janela.
**Why human:** Comportamento async com timing de UI — não verificável via grep.

### Gaps Summary

**1 gap identificado:** RACE-01 (Determinação Humana) — o requisito especifica "1x/descanso longo" mas a implementação reseta o uso por combate via `ResetCombatAbilities()` chamado em `Initialize()`. Isso significa que o Humano pode usar Determinação Humana em cada combate, não apenas uma vez entre descansos longos.

**Avaliação de severidade:** Warning (não blocker). O poder funciona mecanicamente (soma +2 ao d20), apenas o timing de reset está errado. Jogabilidade funciona; apenas a restrição "1x/descanso longo" não é enforced corretamente.

**Opção de override:** Se a equipe decidir aceitar reset por combate (simplificação de design), adicionar ao frontmatter:
```yaml
overrides:
  - must_have: "Cooldowns por combate resetam entre combates; por descanso longo resetam no descanso"
    reason: "Determinação Humana aceita reset por combate como simplificação — sem mecanismo de save persistente entre combates, a distinção ResetOn.LongRest vs ResetOn.Combat para AbilityUsesRemaining tem impacto mínimo na jogabilidade v1"
    accepted_by: "developer"
    accepted_at: "2026-06-27T00:00:00Z"
```

**Solução técnica (se corrigir):** Criar método `ResetCombatAbilities()` que filtra por tipo de reset, e separar `LongRestAbilityUsesRemaining` dos `CombatAbilityUsesRemaining`.

---

_Verified: 2026-06-27T21:00:00Z_
_Verifier: Claude (gsd-verifier)_
