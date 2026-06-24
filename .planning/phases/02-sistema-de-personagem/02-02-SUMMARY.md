---
phase: 02-sistema-de-personagem
plan: "02"
subsystem: Abilities
tags: [abilities, racial-powers, class-abilities, interfaces, POCO]
dependency_graph:
  requires: []
  provides: [IRacialPower, IClassAbility, PowerTrigger, ResetOn, HumanDetermination, ElvenReflexes, DwarvenStoneBody, OrcFury, PowerfulStrike, Opportunist, ArcaneMagic, HolyHeal]
  affects: [Scripts/Character/RaceData.cs, Scripts/Character/ClassData.cs]
tech_stack:
  added: [RuptureBroken.Abilities namespace]
  patterns: [POCO puro file-scoped namespace, expression-bodied properties, interface sem Execute()]
key_files:
  created:
    - Scripts/Abilities/PowerTrigger.cs
    - Scripts/Abilities/ResetOn.cs
    - Scripts/Abilities/IRacialPower.cs
    - Scripts/Abilities/IClassAbility.cs
    - Scripts/Abilities/HumanDetermination.cs
    - Scripts/Abilities/ElvenReflexes.cs
    - Scripts/Abilities/DwarvenStoneBody.cs
    - Scripts/Abilities/OrcFury.cs
    - Scripts/Abilities/PowerfulStrike.cs
    - Scripts/Abilities/Opportunist.cs
    - Scripts/Abilities/ArcaneMagic.cs
    - Scripts/Abilities/HolyHeal.cs
  modified: []
decisions:
  - "Opportunist.MaxUses = 0 documenta poder ilimitado/condicional — condição avaliada na Phase 5"
  - "Interfaces sem Execute() conforme D-12: execução delegada para Phase 5/6"
  - "Todos os valores string usam pt-BR exatos do sistema Guri verificados no RESEARCH"
metrics:
  duration: "131s (~2min)"
  completed_date: "2026-06-24"
  tasks_completed: 3
  tasks_total: 3
  files_created: 12
  files_modified: 0
---

# Phase 02 Plan 02: Abilities — Interfaces e Implementações de Poder

Namespace `RuptureBroken.Abilities` completo: 2 enums + 2 interfaces + 8 implementações de poder (4 raciais + 4 de classe) com metadados fiéis ao Sistema Guri, POCO puro sem dependência Godot.

## Tasks Completed

| Task | Name | Commit | Files |
|------|------|--------|-------|
| 1 | Criar enums e interfaces de poder | 676d76f | PowerTrigger.cs, ResetOn.cs, IRacialPower.cs, IClassAbility.cs |
| 2 | Implementar os 4 poderes raciais | 5120079 | HumanDetermination.cs, ElvenReflexes.cs, DwarvenStoneBody.cs, OrcFury.cs |
| 3 | Implementar as 4 habilidades de classe | efc95b8 | PowerfulStrike.cs, Opportunist.cs, ArcaneMagic.cs, HolyHeal.cs |

## What Was Built

### Enums (2)

- `PowerTrigger { OnActivation }` — tipo de gatilho de poder
- `ResetOn { Combat, LongRest }` — quando os usos se resetam

### Interfaces (2)

- `IRacialPower` — contrato com 5 propriedades: Name, Description, Trigger, ResetOn, MaxUses
- `IClassAbility` — idêntico a IRacialPower mas tipagem separada para raça vs. classe

### Poderes Raciais (4)

| Classe | Name | ResetOn | MaxUses |
|--------|------|---------|---------|
| HumanDetermination | Determinação Humana | LongRest | 1 |
| ElvenReflexes | Reflexo Élfico | Combat | 1 |
| DwarvenStoneBody | Corpo de Pedra (1d4+1) | Combat | 1 |
| OrcFury | Fúria Orc (+1d4) | Combat | 1 |

### Habilidades de Classe (4)

| Classe | Name | ResetOn | MaxUses |
|--------|------|---------|---------|
| PowerfulStrike | Golpe Poderoso (+3) | Combat | 1 |
| Opportunist | Ataque Oportunista (+4 condicional) | Combat | 0 |
| ArcaneMagic | Magia Arcana (3+1 magias) | LongRest | 1 |
| HolyHeal | Cura Sagrada (1d6+Presença) | Combat | 1 |

## Deviations from Plan

None — plano executado exatamente como escrito.

## Known Stubs

None — todos os valores são metadados completos e corretos do Sistema Guri.

## Threat Flags

None — POCO puro sem input externo, sem rede, sem persistência.

## Self-Check: PASSED

Verificações:
- `[ -f "Scripts/Abilities/IRacialPower.cs" ]` → FOUND
- `[ -f "Scripts/Abilities/IClassAbility.cs" ]` → FOUND
- `[ -f "Scripts/Abilities/HumanDetermination.cs" ]` → FOUND
- `[ -f "Scripts/Abilities/Opportunist.cs" ]` → FOUND
- `git log | grep 676d76f` → FOUND: feat(02-02): criar enums e interfaces de poder
- `git log | grep 5120079` → FOUND: feat(02-02): implementar 4 poderes raciais
- `git log | grep efc95b8` → FOUND: feat(02-02): implementar 4 habilidades de classe
- Nenhum arquivo contém `Execute(` → PASS
- Nenhum arquivo contém `using Godot` → PASS
- Todos os 12 arquivos em `namespace RuptureBroken.Abilities` → PASS
