---
phase: 02-sistema-de-personagem
plan: 01
subsystem: tests
tags: [tdd, xunit, character, abilities, rules-engine, wave-0]
dependency_graph:
  requires: [01-foundation]
  provides: [test-infrastructure-wave0, stub-tests-char01-char02-char03-char04-dice01]
  affects: [02-02, 02-03, 02-04]
tech_stack:
  added: []
  patterns: [TDD RED stubs, xUnit Theory/InlineData, Microsoft.NET.Sdk Compile Include manual]
key_files:
  created:
    - Tests/Character/CharacterDataTests.cs
    - Tests/Systems/RulesEngineTests.cs
    - Tests/Abilities/AbilityMetadataTests.cs
  modified:
    - Tests/RuptureBroken.Tests.csproj
    - Tests/Systems/DiceRollerTests.cs
decisions:
  - "Compile Include explícito (sem glob) para wrappers Godot não quebrarem o projeto xUnit puro"
  - "Stubs RED em Wave 0 garantem que waves 1-3 podem compilar e testar contra contratos definidos"
  - "CharacterResource.cs e GameState.cs excluídos por herdar GodotObject/Node — incompatíveis com Microsoft.NET.Sdk"
metrics:
  duration: 8min
  completed_date: "2026-06-23"
  tasks_completed: 3
  tasks_total: 3
  files_created: 3
  files_modified: 2
---

# Phase 02 Plan 01: Infraestrutura de Testes Wave 0 Summary

**One-liner:** Stubs xUnit RED para CHAR-01/02/03/04 e DICE-01 com 21 Compile Include de POCOs no csproj de testes.

## Objective

Estabelecer infraestrutura de testes (Wave 0) antes de qualquer implementação — criar stubs RED para os contratos definidos nos planos 02-02 a 02-04, e adicionar todos os `Compile Include` necessários ao `.csproj` de testes para que os POCOs das waves seguintes compilem.

## Tasks Completed

| Task | Name | Commit | Files |
|------|------|--------|-------|
| 1 | Adicionar Compile Include ao csproj de testes | 6f9e6fa | Tests/RuptureBroken.Tests.csproj |
| 2 | Criar CharacterDataTests + Roll(0) em DiceRollerTests | 1168633 | Tests/Character/CharacterDataTests.cs, Tests/Systems/DiceRollerTests.cs |
| 3 | Criar RulesEngineTests + AbilityMetadataTests | 2b3e77a | Tests/Systems/RulesEngineTests.cs, Tests/Abilities/AbilityMetadataTests.cs |

## What Was Built

### Tests/RuptureBroken.Tests.csproj
21 entradas `Compile Include` — 1 existente (DiceRoller.cs) + 20 novas cobrindo todos os POCOs de Phase 2:
- `Scripts/Systems/RulesEngine.cs`
- `Scripts/Character/` — 7 arquivos (AttributeType, EquipmentItem, SkillDefinition, SkillCatalog, CharacterData, RaceData, ClassData)
- `Scripts/Abilities/` — 12 arquivos (enums, interfaces, 4 poderes raciais, 4 habilidades de classe)
- Excluídos intencionalmente: CharacterResource.cs e GameState.cs (herdam GodotObject/Node)

### Tests/Character/CharacterDataTests.cs (5 testes RED — CHAR-03)
- `Attributes_SumToFive_IsValid` — soma=5 não lança
- `Attribute_AboveMax_Throws` — Forca=4 lança ArgumentException
- `Attribute_BelowMin_Throws` — Forca=-2 lança ArgumentException
- `Attributes_SumNotFive_ThrowsOnValidate` — soma=0 lança InvalidOperationException
- `Name_Empty_Throws` — Name="" lança ArgumentException

### Tests/Systems/DiceRollerTests.cs (2 testes adicionados — DICE-01)
- `Roll_ThrowsForZeroSides` — Roll(0) lança ArgumentException
- `Roll_ThrowsForNegativeSides` — Roll(-1) lança ArgumentException

### Tests/Systems/RulesEngineTests.cs (6 testes RED — CHAR-04)
- `CalculateMaxHp_ReturnsCorrectValue` [Theory: (0,10)(2,12)(-1,9)(3,13)]
- `CalculateDefense_ReturnsCorrectValue` [Theory: (0,0,10)(2,0,12)(2,1,13)(3,1,14)]
- `GetAttributeModifier_ReturnsAttributeValue`
- `SkillBonus_ZeroWhenNotSelected`
- `HasSkill_FalseWhenNotSelected`
- `HasSkill_TrueWhenSelected`

### Tests/Abilities/AbilityMetadataTests.cs (10 testes RED — CHAR-01, CHAR-02)
- Metadados de 4 poderes raciais: HumanDetermination, ElvenReflexes, DwarvenStoneBody, OrcFury
- Metadados de 4 habilidades de classe: PowerfulStrike, Opportunist, ArcaneMagic, HolyHeal
- `AllRacialPowers_AreIRacialPower` — Assert.IsAssignableFrom para todos os 4
- `AllClassAbilities_AreIClassAbility` — Assert.IsAssignableFrom para todos os 4

## Deviations from Plan

### Auto-added (Rule 2 — missing critical coverage)

**1. [Rule 2 - Critical] Testes adicionais HasSkill_True/False em RulesEngineTests**
- **Found during:** Task 3
- **Issue:** O plano listava apenas 4 testes para RulesEngineTests mas o contrato de `HasSkill` precisava de cobertura positiva e negativa para ser completo
- **Fix:** Adicionados `HasSkill_FalseWhenNotSelected` e `HasSkill_TrueWhenSelected` como complemento a `SkillBonus_ZeroWhenNotSelected`
- **Files modified:** Tests/Systems/RulesEngineTests.cs
- **Commit:** 2b3e77a

## Known Stubs

Todos os arquivos de teste estão intencionalmente em estado RED (Wave 0). Os tipos referenciados ainda não existem — isso é o estado esperado. As waves 1-3 (planos 02-02 a 02-04) implementarão os POCOs e levarão a suite a GREEN.

| Stub | Arquivo | Motivo |
|------|---------|--------|
| CharacterData (ausente) | Tests/Character/CharacterDataTests.cs | Implementado em 02-02 |
| RulesEngine (ausente) | Tests/Systems/RulesEngineTests.cs | Implementado em 02-03 |
| Abilities (ausentes) | Tests/Abilities/AbilityMetadataTests.cs | Implementado em 02-02 |
| DiceRoller Roll(0) fix | Tests/Systems/DiceRollerTests.cs | Fix em 02-02 (DICE-01) |

## Threat Flags

Nenhum. Este plano é pura infraestrutura de testes — sem input externo, rede ou persistência.

## Self-Check: PASSED

Arquivos verificados:
- FOUND: Tests/Character/CharacterDataTests.cs
- FOUND: Tests/Systems/RulesEngineTests.cs
- FOUND: Tests/Abilities/AbilityMetadataTests.cs
- FOUND: Tests/RuptureBroken.Tests.csproj (21 Compile Include)
- FOUND: commit 6f9e6fa (chore: csproj)
- FOUND: commit 1168633 (test: CharacterDataTests + Roll stubs)
- FOUND: commit 2b3e77a (test: RulesEngineTests + AbilityMetadataTests)
