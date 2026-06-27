---
phase: 06-habilidades-e-poderes
plan: "01"
subsystem: abilities-logic
tags: [tdd, poco, abilities, combat-logic, xunit]
dependency_graph:
  requires:
    - Scripts/Systems/DiceRoller.cs
    - Scripts/Combat/CombatLogic.cs
    - Scripts/Systems/CombatState.cs
  provides:
    - Scripts/Abilities/AbilityResolver.cs
    - CombatLogic.ResolveAttack (overload rollBonus/damageBonus)
    - CombatState.ResetCombatAbilities()
  affects:
    - Tests/RuptureBroken.Tests.csproj
    - Tests/Abilities/AbilityResolverTests.cs
    - Tests/Combat/CombatLogicAbilityTests.cs
    - Tests/Systems/CombatStateResetTests.cs
tech_stack:
  added: []
  patterns:
    - POCO estático com DiceRoller injetado (sem estado)
    - TDD xUnit: RED (build error) → GREEN (implementação mínima) → verificação
    - Overload chain: 3-param → 4-param → 6-param (retrocompatibilidade)
key_files:
  created:
    - Scripts/Abilities/AbilityResolver.cs
    - Tests/Abilities/AbilityResolverTests.cs
    - Tests/Combat/CombatLogicAbilityTests.cs
    - Tests/Systems/CombatStateResetTests.cs
  modified:
    - Scripts/Combat/CombatLogic.cs
    - Scripts/Systems/CombatState.cs
    - Tests/RuptureBroken.Tests.csproj
decisions:
  - "AbilityResolver como classe estática POCO (não AbilityManager como Node Godot) — lógica numérica pura sem estado, totalmente testável sem engine"
  - "rollBonus NÃO afeta nat20/nat1 — apenas a comparação isHit; damageBonus incluído no multiplicador de crítico (dieRoll+bonus)*2"
  - "ResetCombatAbilities() limpa somente AbilityUsesRemaining; SimpleSpellsRemaining/StrongSpellsRemaining são ResetOn.LongRest, não tocados"
  - "Overload chain 3-param → 4-param → 6-param preserva retrocompatibilidade: 4-param delega para 6-param com rollBonus=0, damageBonus=0"
metrics:
  duration: "~20 minutos"
  completed: "2026-06-27"
  tasks_completed: 2
  tasks_total: 2
  files_created: 4
  files_modified: 3
---

# Phase 6 Plan 01: Ability Layer POCO + TDD Summary

**One-liner:** Camada POCO testável das 8 habilidades Guri — AbilityResolver estático, overload ResolveAttack com rollBonus/damageBonus para RACE-01, e ResetCombatAbilities() para D-15.

## Objetivo Cumprido

Implementada a fundação testável de habilidades que Plans 02 (CombatManager) e 03 (CombatHUD) consumirão. Todos os cálculos numéricos dos 8 poderes vivem em POCO puro (sem Godot), com 25 novos testes determinísticos (seed fixo) sobre os 94 pré-existentes.

## Tasks Executadas

### Task 1: AbilityResolver POCO + Tests (CLASS-01..04, RACE-03/04)

**Commit:** `33f93b4`

Criado `Scripts/Abilities/AbilityResolver.cs` com 6 métodos estáticos puros:

| Método | Poder | Regra |
|--------|-------|-------|
| `ResolveMeleeDamageBonus(dice, flatBonus, bonusDie)` | Golpe Poderoso / Fúria Orc | flatBonus + (bonusDie>0 ? Roll(bonusDie) : 0) |
| `ResolveStoneBodyReduction(dice)` | Corpo de Pedra | Roll(4)+1 |
| `ResolveHolyHeal(dice, presencaMod)` | Cura Sagrada | Roll(6)+presencaMod |
| `ResolveSimpleSpell(dice)` | Magia Simples | Roll(6) |
| `ResolveStrongSpell(dice)` | Magia Forte | Roll(8)+Roll(8) |
| `ResolveOpportunist()` | Oportunista | constante 4 |

14 testes em `Tests/Abilities/AbilityResolverTests.cs` — todos passando com seed=42.

### Task 2: CombatLogic overload + CombatState.ResetCombatAbilities

**Commit:** `932ddf7`

**CombatLogic.cs** — novo overload de 6 parâmetros:
```
ResolveAttack(attackMod, defense, damageDie, advantage, rollBonus, damageBonus)
```
- `rollBonus` soma ao d20 ANTES de comparar com Defesa (RACE-01 Determinação Humana +2)
- `damageBonus` soma ao dano base ANTES do multiplicador de crítico: `(Roll(die)+bonus)*(crit?2:1)`
- nat20/nat1 não são afetados por rollBonus
- Overloads de 3 e 4 parâmetros preservados via chain de delegação

**CombatState.cs** — método `ResetCombatAbilities()`:
- Limpa `AbilityUsesRemaining.Clear()` (poderes ResetOn.Combat)
- NÃO toca `SimpleSpellsRemaining` / `StrongSpellsRemaining` (ResetOn.LongRest)

7 testes em `Tests/Combat/CombatLogicAbilityTests.cs` + 4 testes em `Tests/Systems/CombatStateResetTests.cs`.

## Verificação Final

```
dotnet test Tests/
Passed! - Failed: 0, Passed: 119, Skipped: 0, Total: 119
```

94 testes pré-existentes + 25 novos = 119 total.

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 1 - Bug] Comentário errado sobre seed=42 → Roll(20)**
- **Found during:** Task 2 — escrevendo teste `RollBonus_TransformaMissEmHit`
- **Issue:** O comentário em `CombatLogicTests.cs` afirmava "seed=42 → Roll(20)=6", mas o valor real é 14 (verificado com teste diagnóstico inline). Meu teste inicial usava attackMod=2, defense=10 esperando miss (8<10), mas roll=14 sempre dava hit.
- **Fix:** Usado seed=1 (Roll(20)=5) com attackMod=3, defense=9: miss quando 5+3=8<9, hit com rollBonus=1 (5+3+1=9>=9).
- **Files modified:** `Tests/Combat/CombatLogicAbilityTests.cs`
- **Commit:** incluso em `932ddf7`

## Known Stubs

Nenhum. AbilityResolver retorna valores calculados diretamente — sem placeholders, TODOs ou dados hardcoded vazios.

## Threat Flags

Nenhuma nova superfície de segurança introduzida — toda a lógica é POCO local sem rede, sem entrada de usuário não confiável, sem persistência sensível. T-06-02 (DiceRoller.Roll com sides inválido): AbilityResolver só passa constantes positivas (4, 6, 8) para Roll(); DiceRoller já lança ArgumentException para sides<1.

## Self-Check: PASSED

- [x] `Scripts/Abilities/AbilityResolver.cs` existe e contém `public static class AbilityResolver`
- [x] `Tests/Abilities/AbilityResolverTests.cs` existe e contém `AbilityResolver.ResolveMeleeDamageBonus`
- [x] `Tests/Combat/CombatLogicAbilityTests.cs` existe e contém `rollBonus`
- [x] `Tests/Systems/CombatStateResetTests.cs` existe e contém `ResetCombatAbilities`
- [x] `Scripts/Combat/CombatLogic.cs` contém `(roll + attackMod + rollBonus) >= defense`
- [x] `Scripts/Systems/CombatState.cs` contém `public void ResetCombatAbilities()`
- [x] `Tests/RuptureBroken.Tests.csproj` contém `Scripts/Abilities/AbilityResolver.cs`
- [x] Commits `33f93b4` e `932ddf7` existem
- [x] `dotnet test Tests/` retorna 119 passed, 0 failed
