---
phase: 06-habilidades-e-poderes
plan: "04"
subsystem: Systems/Combat
tags: [gap-closure, RACE-01, CombatState, xUnit, reset-logic]
dependency_graph:
  requires: [06-01, 06-02, 06-03]
  provides: [RACE-01-fix]
  affects: [Scripts/Systems/CombatState.cs, Tests/Systems/CombatStateResetTests.cs]
tech_stack:
  added: []
  patterns: [HashSet-for-LongRest-keys, LINQ-filter-on-dictionary-keys]
key_files:
  modified:
    - Scripts/Systems/CombatState.cs
    - Tests/Systems/CombatStateResetTests.cs
    - .planning/phases/06-habilidades-e-poderes/06-HUMAN-UAT.md
decisions:
  - "LongRestAbilityKeys HashSet estático em CombatState — abordagem defensiva: novas habilidades LongRest devem ser adicionadas explicitamente"
  - "RulesEngine.RestLong não alterado — Clear() é correto para descanso longo (limpa tudo)"
  - "CharacterData { Vigor = 2 } instanciável sem Name no teste RestLong — backing field _name = '' não aciona validação, RestLong só usa Vigor"
metrics:
  duration_minutes: 15
  completed_date: "2026-06-27"
  tasks_completed: 3
  files_changed: 3
---

# Phase 6 Plan 04: Gap Closure RACE-01 — CombatState Reset Fix Summary

Gap RACE-01 fechado: `CombatState.ResetCombatAbilities()` agora filtra por `ResetOn.Combat`, preservando "Determinação Humana" (ResetOn.LongRest) entre combates; 3 testes xUnit comprovam a distinção; suite completa verde (122 testes, 0 falhas).

## Tasks Completed

| Task | Name | Commit | Files |
|------|------|--------|-------|
| 1 | Filtrar ResetCombatAbilities por ResetOn.Combat | 45b7c67 | Scripts/Systems/CombatState.cs |
| 2 | Testes xUnit distinção Combat vs LongRest | 2aef157 | Tests/Systems/CombatStateResetTests.cs |
| 3 | Suite completa verde + UAT atualizado | 25eacd6 | .planning/phases/06-habilidades-e-poderes/06-HUMAN-UAT.md |

## What Was Built

### Problema (RACE-01)

`CombatState.ResetCombatAbilities()` chamado por `CombatManager.Initialize()` a cada combate fazia `AbilityUsesRemaining.Clear()` — limpando indiscriminadamente todas as habilidades, incluindo "Determinação Humana" (`ResetOn.LongRest`, "1x/descanso longo"). Isso permitia ao Humano usar Determinação Humana em todo combate, violando o sistema Guri.

### Solução Aplicada

`Scripts/Systems/CombatState.cs` — substituição do método one-liner:

**Antes (bug):**
```csharp
public void ResetCombatAbilities() => AbilityUsesRemaining.Clear();
```

**Depois (corrigido):**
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

`using System.Linq;` adicionado ao topo do arquivo.

### Por que RestLong não foi alterado

`RulesEngine.RestLong()` chama `AbilityUsesRemaining.Clear()` — isso é **correto** para descanso longo, que deve resetar tudo (incluindo Determinação Humana). Nenhuma alteração necessária.

### Testes Adicionados (3 novos em CombatStateResetTests.cs)

| Teste | O que prova |
|-------|-------------|
| `ResetCombatAbilities_PreservaDeterminacaoHumana_RemoveCombatKeys` | ResetCombatAbilities remove Golpe Poderoso e Corpo de Pedra, preserva Determinação Humana |
| `ResetCombatAbilities_MultiplosCombates_DeterminacaoHumanaPermaneceConsumida` | Múltiplos ResetCombatAbilities() não apagam Determinação Humana consumida |
| `RestLong_RemoveDeterminacaoHumana` | RestLong limpa tudo inclusive Determinação Humana (comportamento correto) |

Suite final: **122 testes, Failed: 0** (119 pré-existentes + 3 novos).

### UAT Atualizado

`06-HUMAN-UAT.md` atualizado com instruções específicas para validação humana do fix RACE-01:
- Teste #5: verificar que Determinação Humana permanece indisponível após vencer combate
- Teste #9: verificar EXCEÇÃO — Determinação Humana não volta entre combates
- Teste #10: verificar que Determinação Humana volta após Descanso Longo

Os 10 testes humanos permanecem `pending` — exigem runtime Godot.

## Deviations from Plan

Nenhuma — plano executado exatamente como escrito.

## Known Stubs

Nenhum — correção é lógica pura em camada POCO, sem UI ou dados flutuantes.

## Threat Flags

Nenhum — sem novos endpoints, auth paths ou superfície de rede.

## Self-Check: PASSED

- [x] `Scripts/Systems/CombatState.cs` existe e contém `LongRestAbilityKeys`
- [x] `Tests/Systems/CombatStateResetTests.cs` existe e contém os 3 novos testes
- [x] Commits 45b7c67, 2aef157, 25eacd6 existem no log
- [x] `dotnet test Tests/` — 122 passed, 0 failed
