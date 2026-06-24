---
phase: 02-sistema-de-personagem
plan: 03
subsystem: character-domain
tags: [poco, character, skills, dice, bugfix]
dependency_graph:
  requires: [02-01]
  provides: [AttributeType, EquipmentItem, SkillDefinition, SkillCatalog, DiceRoller-guarded]
  affects: [02-04, 02-05, 02-06]
tech_stack:
  added: []
  patterns: [file-scoped-namespace, record-value-equality, static-catalog]
key_files:
  created:
    - Scripts/Character/AttributeType.cs
    - Scripts/Character/EquipmentItem.cs
    - Scripts/Character/SkillDefinition.cs
    - Scripts/Character/SkillCatalog.cs
  modified:
    - Scripts/Systems/DiceRoller.cs
    - Tests/Systems/DiceRollerTests.cs
decisions:
  - "SkillDefinition como record (não class) para igualdade estrutural em RulesEngine.HasSkill"
  - "SkillCatalog.All como IReadOnlyList<SkillDefinition> — single source of truth D-22"
  - "Guard clause DiceRoller.Roll com ArgumentException em sides < 1 — D-19"
metrics:
  duration: "~15min"
  completed_date: "2026-06-24"
  tasks_completed: 3
  tasks_total: 3
  files_changed: 6
---

# Phase 02 Plan 03: Tipos Primitivos de Personagem e Fix DiceRoller — Summary

**One-liner:** POCOs de domínio sem Godot (AttributeType enum, EquipmentItem, SkillDefinition record, SkillCatalog com 9 perícias) + guard clause ArgumentException no DiceRoller.Roll(sides < 1).

## Tasks Completed

| Task | Name | Commit | Files |
|------|------|--------|-------|
| 1 | Criar AttributeType, EquipmentItem, SkillDefinition | e91b467 | Scripts/Character/AttributeType.cs, EquipmentItem.cs, SkillDefinition.cs |
| 2 | Criar SkillCatalog com as 9 perícias oficiais | 30f017a | Scripts/Character/SkillCatalog.cs |
| 3 | Corrigir bug DiceRoller.Roll(0) com guard clause | 1f3176b | Scripts/Systems/DiceRoller.cs, Tests/Systems/DiceRollerTests.cs |

## Decisions Made

1. **SkillDefinition como record** — Igualdade estrutural por padrão, sem precisar implementar `IEquatable`. Necessário para `SelectedSkills.Contains(skill)` em `RulesEngine.HasSkill` funcionar corretamente com comparação por valor.

2. **using System.Collections.Generic adicionado no SkillCatalog** — `ImplicitUsings` não está habilitado no projeto Godot (`rupture_broken.csproj`), então o using explícito é necessário para `IReadOnlyList<T>`.

3. **Testes Roll_ThrowsForZeroSides e Roll_ThrowsForNegativeSides adicionados em DiceRollerTests** — O plan mencionava esses testes como existentes do Plan 01, mas não estavam presentes. Adicionados como parte desta task para validar o guard clause (Rule 2 — missing critical test coverage).

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 2 - Missing Tests] Adicionados testes de guard clause em DiceRollerTests.cs**
- **Found during:** Task 3
- **Issue:** O plan referenciava `Roll_ThrowsForZeroSides` e `Roll_ThrowsForNegativeSides` como testes existentes do Plan 01, mas não existiam em `Tests/Systems/DiceRollerTests.cs`
- **Fix:** Adicionados 2 testes que verificam `ArgumentException` para Roll(0) e Roll(-1)
- **Files modified:** Tests/Systems/DiceRollerTests.cs
- **Commit:** 1f3176b

## Verification Results

```
dotnet test Tests/ --filter "FullyQualifiedName~DiceRollerTests"
Passed! - Failed: 0, Passed: 8, Skipped: 0, Total: 8, Duration: 248ms
```

- SkillCatalog.All: `grep -c "new SkillDefinition" SkillCatalog.cs` = 9 (exato)
- AttributeType: enum sem acentos nos identificadores (D-09)
- EquipmentItem: DefenseBonus + DamageDie, nullable slots
- SkillDefinition: record com igualdade estrutural
- Nenhum dos 4 novos arquivos contém `using Godot`

## Known Stubs

Nenhum. Todos os tipos são POCO completos — SkillCatalog.All tem dados reais, não placeholders.

## Threat Flags

Nenhum. Nenhum endpoint de rede, auth path, file access ou schema novo introduzido.

## Self-Check: PASSED

- [x] Scripts/Character/AttributeType.cs — FOUND
- [x] Scripts/Character/EquipmentItem.cs — FOUND
- [x] Scripts/Character/SkillDefinition.cs — FOUND
- [x] Scripts/Character/SkillCatalog.cs — FOUND
- [x] Scripts/Systems/DiceRoller.cs — FOUND (guard clause presente)
- [x] Tests/Systems/DiceRollerTests.cs — FOUND (8 testes passando)
- [x] Commit e91b467 — FOUND (Task 1)
- [x] Commit 30f017a — FOUND (Task 2)
- [x] Commit 1f3176b — FOUND (Task 3)
