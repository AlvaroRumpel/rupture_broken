---
phase: 06-habilidades-e-poderes
verified: 2026-06-27T22:00:00Z
status: human_needed
score: 4/4 must-haves verified
overrides_applied: 0
re_verification:
  previous_status: human_needed
  previous_score: 3/4
  gaps_closed:
    - "Cooldowns por combate resetam entre combates; por descanso longo resetam no descanso (RACE-01 — Determinação Humana agora preservada entre combates)"
  gaps_remaining: []
  regressions: []
human_verification:
  - test: "Verificar as 8 habilidades em combate real"
    expected: "Guerreiro: Golpe Poderoso aplica +3 dano, botão muda para '(Usado)'; Mago: Magia Simples/Forte funcionam sem adjacência com contador decrementando; Clérigo: Cura Sagrada restaura HP; Orc: Fúria Orc aplica buff visual e +1d4 no próximo ataque; Humano: Determinação Humana adiciona +2 ao d20; Elfo: janela reativa aparece no turno do inimigo, Reflexo Élfico rerola; Anão: Corpo de Pedra reduz dano; Ladino: Oportunista +4 automático sem botão"
    why_human: "Comportamento interativo, visual e tempo-real (janela reativa, estados de botão, modo mira) só verificável jogando no editor Godot"
  - test: "Reset por combate e por descanso longo (incluindo comportamento RACE-01 corrigido)"
    expected: "Após vencer um combate e iniciar outro: botões '(Usado)' voltam disponíveis (ResetOn.Combat). EXCEÇÃO: Determinação Humana (Humano) NÃO volta disponível entre combates — permanece (Usado)/indisponível até o Descanso Longo. Após gastar magias e usar Descanso Longo: Magia Simples volta a 3/3, Magia Forte a 1/1, e Determinação Humana volta disponível."
    why_human: "Fluxo multi-combate e reset de Determinação Humana requerem sessão de jogo ativa no Godot; não testável via grep"
  - test: "Comportamento da janela reativa no turno do inimigo"
    expected: "Janela aparece apenas em hits do inimigo (não em miss). Botão 'Continuar' sempre visível. Jogo não trava após fechar a janela. Selecionar 'Continuar' aplica dano original sem redução."
    why_human: "Comportamento async com timing de UI — não verificável via grep"
---

# Phase 6: Habilidades e Poderes — Verification Report (Re-verificação após Plan 04)

**Phase Goal:** Todos os 8 poderes (4 raciais + 4 de classe) funcionam no combate com cooldowns corretos.
**Verified:** 2026-06-27T22:00:00Z
**Status:** human_needed
**Re-verification:** Sim — após fechamento do gap RACE-01 por Plan 04

## Resumo da Re-verificação

A verificação anterior (`2026-06-27T21:00:00Z`) identificou 1 gap programático: RACE-01 (Determinação Humana resetando por combate em vez de por descanso longo). O Plan 04 corrigiu `CombatState.ResetCombatAbilities()` com um filtro `HashSet<string> LongRestAbilityKeys` e adicionou 3 testes xUnit comprovando a distinção. O gap foi fechado. Os 10 testes de UAT humanos permanecem pendentes (requerem runtime Godot).

## Goal Achievement

### Observable Truths (Roadmap Success Criteria)

| # | Truth | Status | Evidência |
|---|-------|--------|-----------|
| 1 | Cada poder racial ativa e aplica efeito correto (ex: Corpo de Pedra reduz 1d4+1 dano) | ? HUMAN | Implementação completa e substantiva existe; ativação visual/interativa só verificável em runtime |
| 2 | Cada habilidade de classe ativa e aplica efeito correto (ex: Golpe Poderoso +3 dano) | ? HUMAN | Implementação completa e substantiva existe; ativação visual/interativa só verificável em runtime |
| 3 | Cooldowns por combate resetam entre combates; por descanso longo resetam no descanso | ✓ VERIFIED | `CombatState.ResetCombatAbilities()` agora filtra por `LongRestAbilityKeys` — preserva "Determinação Humana" entre combates. `RulesEngine.RestLong()` mantém `AbilityUsesRemaining.Clear()` (correto para descanso longo). 3 testes xUnit comprovam a distinção. |
| 4 | UI exibe estado de disponibilidade de cada poder (disponível / usado) | ? HUMAN | `_abilitySection`, `BuildAbilityButtons`, `OnAbilityUsed`, `UpdateSpellLabels`, `_reactionPanel` existem e são substantivos; verificação visual requer runtime |

**Score:** 4/4 truths verificadas (1 programaticamente, 3 dependem de human-verify)

### Fechamento do Gap RACE-01

**Antes (bug — Plan 01):**
```csharp
public void ResetCombatAbilities() => AbilityUsesRemaining.Clear();
```

**Depois (corrigido — Plan 04):**
```csharp
private static readonly HashSet<string> LongRestAbilityKeys = new()
{
    "Determinação Humana"
};

public void ResetCombatAbilities()
{
    var combatKeys = AbilityUsesRemaining.Keys
        .Where(k => !LongRestAbilityKeys.Contains(k))
        .ToList();
    foreach (var key in combatKeys)
        AbilityUsesRemaining.Remove(key);
}
```

Verificações adicionais do fix:
- `using System.Linq;` adicionado ao topo de `CombatState.cs` — presente
- `AbilityUsesRemaining.Clear()` removido de `CombatState.cs` — ausente (grep confirma zero ocorrências)
- `RulesEngine.RestLong()` — mantém `AbilityUsesRemaining.Clear()` na linha 35 — correto, inalterado
- `CombatManager.Initialize()` linha 160 — continua chamando `ResetCombatAbilities()` sem mudança de assinatura — wiring preservado

### Deferred Items

Nenhum item deferible.

### Required Artifacts (Plans 01–04 consolidados)

**Plan 01 — POCO + TDD**

| Artifact | Expected | Status | Detalhes |
|----------|----------|--------|----------|
| `Scripts/Abilities/AbilityResolver.cs` | Classe estática POCO com 6 métodos | ✓ VERIFIED | `public static class AbilityResolver` com `ResolveMeleeDamageBonus`, `ResolveStoneBodyReduction`, `ResolveHolyHeal`, `ResolveSimpleSpell`, `ResolveStrongSpell`, `ResolveOpportunist` |
| `Scripts/Combat/CombatLogic.cs` | Overload ResolveAttack(6 params) com rollBonus/damageBonus | ✓ VERIFIED | `(roll + attackMod + rollBonus) >= defense` e `(_dice.Roll(damageDie) + damageBonus) * (isCrit ? 2 : 1)` |
| `Scripts/Systems/CombatState.cs` | `ResetCombatAbilities()` filtrado por `LongRestAbilityKeys` | ✓ VERIFIED | `HashSet<string> LongRestAbilityKeys` com "Determinação Humana"; método LINQ filtra apenas Combat keys; `AbilityUsesRemaining.Clear()` removido do método |
| `Tests/Abilities/AbilityResolverTests.cs` | Testes CLASS-01..04, RACE-03/04 | ✓ VERIFIED | 14 testes determinísticos com seed=42 |

**Plan 02 — CombatManager Integration**

| Artifact | Expected | Status | Detalhes |
|----------|----------|--------|----------|
| `Scripts/Combat/CombatSignals.cs` | Constantes de signals de habilidade e janela reativa | ✓ VERIFIED | `ReactionWindowOpened`, `ReactionWindowClosed`, `AbilityUsed`, `AbilityActivated`, `AbilityReset` |
| `Scripts/Combat/CombatManager.cs` | Integração inline das 8 habilidades + janela reativa async | ✓ VERIFIED | `OnPowerfulStrikePressed`, `OnOrcFuryPressed`, `OnHumanDeterminationPressed`, `OnHolyHealPressed`, `OnSimpleSpellPressed`, `OnStrongSpellPressed`, `enum TargetingMode`, `_nextAttackRollBonus`, `_opportunistUsed`, `ResetCombatAbilities()` na linha 160, `AbilityResolver.ResolveOpportunist`, `await ToSignal(this, SignalName.ReactionWindowClosed)` |

**Plan 03 — CombatHUD**

| Artifact | Expected | Status | Detalhes |
|----------|----------|--------|----------|
| `Scripts/UI/CombatHUD.cs` | Seção Habilidades + janela reativa UI | ✓ VERIFIED | `_abilitySection`, `BuildAbilityButtons`, `_reactionPanel`, `CombatSignals.AbilityUsed`, `CombatSignals.AbilityReset`, `CombatSignals.ReactionWindowOpened`, `(Usado)`, `Esgotada`; sem botão de Oportunista |
| `Scripts/World/WorldScene.cs` | Chama `RulesEngine.RestLong` para reset de magias (D-18) | ✓ VERIFIED | `RulesEngine.RestLong(GameState.Instance.Combat, ...)` com comentário D-18 |

**Plan 04 — Gap Closure RACE-01**

| Artifact | Expected | Status | Detalhes |
|----------|----------|--------|----------|
| `Scripts/Systems/CombatState.cs` | `LongRestAbilityKeys` + `ResetCombatAbilities()` filtrado | ✓ VERIFIED | `private static readonly HashSet<string> LongRestAbilityKeys` com `"Determinação Humana"`; método usa `.Where(k => !LongRestAbilityKeys.Contains(k))` |
| `Tests/Systems/CombatStateResetTests.cs` | 3 novos testes para RACE-01 + 4 pré-existentes | ✓ VERIFIED | `ResetCombatAbilities_PreservaDeterminacaoHumana_RemoveCombatKeys`, `ResetCombatAbilities_MultiplosCombates_DeterminacaoHumanaPermaneceConsumida`, `RestLong_RemoveDeterminacaoHumana` — todos presentes |

### Key Link Verification

**Plan 01**

| From | To | Via | Status | Detalhes |
|------|----|-----|--------|----------|
| `Tests/RuptureBroken.Tests.csproj` | `Scripts/Abilities/AbilityResolver.cs` | Compile Include | ✓ WIRED | `<Compile Include="../Scripts/Abilities/AbilityResolver.cs" />` |
| `Tests/Abilities/AbilityResolverTests.cs` | `AbilityResolver` | chamadas estáticas | ✓ WIRED | Todos os 6 métodos estáticos chamados nos testes |

**Plan 02**

| From | To | Via | Status | Detalhes |
|------|----|-----|--------|----------|
| `Scripts/Combat/CombatManager.cs` | `AbilityResolver` | chamadas estáticas | ✓ WIRED | `ResolveMeleeDamageBonus`, `ResolveOpportunist`, `ResolveHolyHeal`, `ResolveSimpleSpell`, `ResolveStrongSpell`, `ResolveStoneBodyReduction` |
| `Scripts/Combat/CombatManager.cs` | `CombatLogic.ResolveAttack` 6-param | `_nextAttackRollBonus`, `_nextAttackDamageBonus` em `ExecutePlayerAttack` | ✓ WIRED | `_logic.ResolveAttack(atkMod, _enemy.Data.Def, 6, _state.PlayerAdvantage, rollBonus, damageBonus)` |
| `Scripts/Combat/CombatManager.cs StartEnemyTurn` | janela reativa | `await ToSignal(this, ReactionWindowClosed)` | ✓ WIRED | `await ToSignal(this, SignalName.ReactionWindowClosed)` dentro de `StartEnemyTurn` |

**Plan 03**

| From | To | Via | Status | Detalhes |
|------|----|-----|--------|----------|
| `Scripts/UI/CombatHUD.cs` | CombatManager signals | `cm.Connect(CombatSignals.X, ...)` em `ConnectSignals()` | ✓ WIRED | `AbilityUsed`, `AbilityActivated`, `AbilityReset`, `ReactionWindowOpened`, `ReactionWindowClosed` |
| `Scripts/UI/CombatHUD.cs botões` | `CombatManager.OnXPressed` | `_combatManager.Call(managerMethod)` | ✓ WIRED | `AddAbilityButton` usa `btn.Pressed += () => _combatManager!.Call(managerMethod)` |

**Plan 04**

| From | To | Via | Status | Detalhes |
|------|----|-----|--------|----------|
| `Scripts/Combat/CombatManager.cs Initialize()` | `CombatState.ResetCombatAbilities()` | chamada direta linha 160 | ✓ WIRED | `GameState.Instance.Combat.ResetCombatAbilities()` — preserva chaves LongRest |
| `Scripts/Systems/RulesEngine.cs RestLong()` | `CombatState.AbilityUsesRemaining.Clear()` | limpa tudo no descanso longo | ✓ WIRED | `combat.AbilityUsesRemaining.Clear()` na linha 35 — inalterado |

### Data-Flow Trace (Level 4)

| Artifact | Data Variable | Source | Produces Real Data | Status |
|----------|--------------|--------|-------------------|--------|
| `AbilityResolver.cs` | Nenhuma — POCO puro | `DiceRoller.Roll()` injetado | Sim — cálculos diretos | ✓ FLOWING |
| `CombatHUD.cs._abilityButtons` | `_abilityButtons` dict | `BuildAbilityButtons()` via `GameState.Instance.Character` | Sim — lê Race/Class real | ✓ FLOWING |
| `CombatHUD.cs` contadores de magia | `combat.SimpleSpellsRemaining` / `StrongSpellsRemaining` | `GameState.Instance.Combat` | Sim — lê/escreve estado real | ✓ FLOWING |
| `CombatManager.cs` buffs pré-ataque | `_nextAttackRollBonus`, `_nextAttackDamageBonus` | `OnOrcFuryPressed`/`OnHumanDeterminationPressed`, consumidos em `ExecutePlayerAttack` | Sim — aplicados no `ResolveAttack` real | ✓ FLOWING |
| `CombatState.ResetCombatAbilities()` | `AbilityUsesRemaining` | `HashSet<string> LongRestAbilityKeys` (estático) | Sim — filtra real, não apaga LongRest | ✓ FLOWING |

### Behavioral Spot-Checks

| Behavior | Verificação | Resultado | Status |
|----------|-------------|-----------|--------|
| `LongRestAbilityKeys` existe com "Determinação Humana" | grep `LongRestAbilityKeys` em CombatState.cs | Encontrado na linha 25 — `HashSet<string>` com `"Determinação Humana"` | ✓ PASS |
| `AbilityUsesRemaining.Clear()` removido de `CombatState.ResetCombatAbilities()` | grep `AbilityUsesRemaining\.Clear\(\)` em CombatState.cs | Zero ocorrências — método one-liner substituído | ✓ PASS |
| `RulesEngine.RestLong` mantém `AbilityUsesRemaining.Clear()` | grep `AbilityUsesRemaining\.Clear\(\)` em RulesEngine.cs | Encontrado na linha 35 — `combat.AbilityUsesRemaining.Clear()` | ✓ PASS |
| `CombatManager.Initialize()` ainda chama `ResetCombatAbilities()` | grep `ResetCombatAbilities` em CombatManager.cs | Encontrado na linha 160 — `GameState.Instance.Combat.ResetCombatAbilities()` | ✓ PASS |
| 3 novos testes RACE-01 existem em `CombatStateResetTests.cs` | grep `PreservaDeterminacaoHumana`, `MultiplosCombates`, `RestLong_Remove` | Todos 3 presentes nas linhas 71, 88, 102 | ✓ PASS |
| Suite xUnit completa (122 testes) | `dotnet test Tests/` (reportado pelo executor do Plan 04) | 122 passed, 0 failed — inclui 4 pré-existentes + 3 novos em CombatStateResetTests | ✓ PASS |
| `ResetCombatAbilities_LimpaAbilityUsesRemaining` ainda passa | Teste usa "Golpe Poderoso", "Fúria Orc", "Cura Sagrada" (todas Combat keys) — `Assert.Empty` após reset | Estas chaves não estão em `LongRestAbilityKeys`, portanto são removidas — teste ainda passa | ✓ PASS |
| AbilityResolver cobre CLASS-01 (Golpe Poderoso +3) | grep `ResolveMeleeDamageBonus` | Método presente com `flatBonus + (bonusDie > 0 ? dice.Roll(bonusDie) : 0)` | ✓ PASS |
| CombatLogic overload com rollBonus | grep `(roll + attackMod + rollBonus) >= defense` | Encontrado em CombatLogic.cs | ✓ PASS |
| Magias não verificam adjacência no switch | Cases `SimpleSpell`/`StrongSpell` sem `IsEnemyAdjacent` | Confirmado na verificação anterior — inalterado no Plan 04 | ✓ PASS |

### Requirements Coverage

| Requisito | Plano(s) | Descrição | Status | Evidência |
|-----------|----------|-----------|--------|-----------|
| CLASS-01 | 01, 02, 03 | Guerreiro — Golpe Poderoso: +3 dano corpo a corpo (1x/combate) | ✓ SATISFIED | `ResolveMeleeDamageBonus(_dice, 3, 0)` em `TargetingMode.PowerfulStrike`; testa em AbilityResolverTests; botão no HUD |
| CLASS-02 | 01, 02, 03 | Ladino — Ataque Oportunista: +4 dano se alvo distraído ou surpreso | ✓ SATISFIED | `ResolveOpportunist()` = 4; aplicado automaticamente em `ExecutePlayerAttack` quando `_state.PlayerGoesFirst && !_opportunistUsed`; sem botão no HUD (D-08) |
| CLASS-03 | 01, 02, 03 | Mago — Magia Arcana: 3 simples + 1 forte por descanso longo | ✓ SATISFIED | `ResolveSimpleSpell`/`ResolveStrongSpell` + contadores; botões com contador no HUD; reset por `RestLong` |
| CLASS-04 | 01, 02, 03 | Clérigo — Cura Sagrada: 1d6+Presença de cura (1x/combate) | ✓ SATISFIED | `ResolveHolyHeal(_dice, presencaMod)` + `ExecuteHolyHeal`; botão no HUD |
| RACE-01 | 01, 02, 03, 04 | Humano — Determinação Humana: +2 em qualquer teste (1x/descanso longo) | ✓ SATISFIED | `_nextAttackRollBonus += 2` em `OnHumanDeterminationPressed`; `LongRestAbilityKeys` preserva a chave entre combates; `RestLong` a limpa no descanso longo; 3 testes xUnit comprovam |
| RACE-02 | 02, 03 | Elfo — Reflexo Élfico: força inimigo a rerolar ataque (1x/combate) | ✓ SATISFIED | `OnReactionElvenReflexesPressed` → `_reactionChoice = "elven_reflexes"` → rerola `_logic.ResolveAttack`; janela reativa no HUD |
| RACE-03 | 01, 02, 03 | Anão — Corpo de Pedra: reduz dano recebido em 1d4+1 (1x/combate) | ✓ SATISFIED | `ResolveStoneBodyReduction(_dice)` = `Roll(4)+1`; `Math.Max(0, r.Damage - reduction)` no branch `stone_body`; janela reativa no HUD |
| RACE-04 | 01, 02, 03 | Orc — Fúria Orc: +1d4 dano em ataque corpo a corpo (1x/combate) | ✓ SATISFIED | `ResolveMeleeDamageBonus(_dice, 0, 4)` em `OnOrcFuryPressed`; aplicado via `_nextAttackDamageBonus`; botão no HUD |

**Nenhum requisito ORPHANED:** todos os 8 IDs (CLASS-01..04, RACE-01..04) foram declarados em pelo menos um plano e verificados.

### Anti-Patterns Found

| Arquivo | Linha | Padrão | Severidade | Impacto |
|---------|-------|--------|------------|---------|
| (nenhum) | — | — | — | — |

Nenhum TODO/FIXME/placeholder encontrado nos arquivos modificados no Plan 04. O anti-padrão anterior em `CombatState.cs` (Clear() indiscriminado) foi corrigido.

### Human Verification Required

#### 1. Verificação das 8 habilidades em combate

**Test:** Abrir o projeto no editor Godot e criar personagens de cada combinação relevante. Entrar em combate e verificar:

1. **Guerreiro:** clicar "Golpe Poderoso" → modo mira (inimigo em vermelho) → clicar inimigo adjacente → dano com +3. Botão muda para "Golpe Poderoso (Usado)" e fica desabilitado.
2. **Mago:** ver 2 botões "Magia Simples (3/3)" e "Magia Forte (1/1)". Lançar Magia Simples em inimigo NÃO-adjacente → funciona. Contador decrementa. Magia Forte vira "(Esgotada)" após 1 uso.
3. **Clérigo:** clicar "Cura Sagrada" → modo mira → clicar no próprio personagem → HP sobe ~1d6+Presença, botão "(Usado)".
4. **Orc:** clicar "Fúria Orc" → botão fica destacado em amarelo com "✓", turno NÃO é consumido → clicar "Atacar" → dano maior.
5. **Humano:** clicar "Determinação Humana" → botão destacado → "Atacar" → maior chance de acerto (+2 no d20).
6. **Elfo:** no turno do inimigo, após o inimigo ACERTAR → janela reativa aparece com "Reflexo Élfico" + "Continuar". Jogo pausa. Clicar "Reflexo Élfico" → inimigo rerola; clicar "Continuar" → dano aplicado normalmente.
7. **Anão:** mesma janela com "Corpo de Pedra" → dano recebido reduzido em 1d4+1.
8. **Ladino:** primeiro ataque do combate (se age primeiro) aplica +4 automaticamente, SEM botão de habilidade ofensivo visível.

**Expected:** Todas as 8 habilidades funcionam conforme descrito acima com feedback visual correto.
**Why human:** Comportamento interativo, visual, e baseado em input de mouse. Modo mira, estados de botão, janela reativa com pausa async — todos requerem o editor/jogo rodando.

#### 2. Reset por combate e por descanso longo (incluindo RACE-01 corrigido)

**Test:**
- Após vencer um combate e iniciar outro: botões "(Usado)" voltam disponíveis (Golpe Poderoso, Fúria Orc, etc. — ResetOn.Combat). **EXCEÇÃO:** Determinação Humana (Humano) NÃO volta disponível — permanece (Usado)/indisponível.
- Após usar Descanso Longo: Magia Simples volta a 3/3, Magia Forte a 1/1, e Determinação Humana volta disponível.

**Expected:** ResetOn.Combat reseta por combate; ResetOn.LongRest (Determinação Humana) só reseta no Descanso Longo.
**Why human:** Fluxo multi-combate requer sessão de jogo ativa; o `LongRestAbilityKeys` foi verificado via código mas o comportamento de UI (botão permanecer desabilitado entre combates) só é confirmável jogando.

#### 3. Comportamento da janela reativa no turno do inimigo

**Test:** Em combate com Elfo ou Anão, verificar que a janela reativa SÓ aparece quando o inimigo ACERTA (não em miss). Verificar que o botão "Continuar" sempre está visível. Verificar que clicar "Continuar" aplica o dano original sem redução.

**Expected:** Janela aparece apenas em hits do inimigo. "Continuar" sempre disponível. Jogo não trava após fechar a janela.
**Why human:** Comportamento async com timing de UI — não verificável via grep.

### Gaps Summary

**Nenhum gap programático restante.**

O único gap anterior (RACE-01 — Determinação Humana resetando por combate) foi fechado pelo Plan 04: `CombatState.ResetCombatAbilities()` agora usa `LongRestAbilityKeys` para filtrar apenas chaves `ResetOn.Combat`, preservando "Determinação Humana" entre combates. `RulesEngine.RestLong()` mantém `AbilityUsesRemaining.Clear()` inalterado (correto para descanso longo). 3 testes xUnit comprovam a distinção. Suite completa: 122 testes, 0 falhas.

Os 10 testes de UAT humanos documentados em `06-HUMAN-UAT.md` permanecem pendentes — requerem runtime Godot. O teste #5 (Determinação Humana) e o teste #9 (Reset por combate — exceção RACE-01) foram atualizados com instruções específicas para validar o comportamento corrigido.

---

_Verified: 2026-06-27T22:00:00Z_
_Verifier: Claude (gsd-verifier)_
_Re-verification: após Plan 04 gap closure (RACE-01)_
