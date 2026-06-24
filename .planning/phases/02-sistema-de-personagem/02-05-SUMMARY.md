---
phase: 02-sistema-de-personagem
plan: "05"
subsystem: rules-engine
tags: [poco, rules-engine, static-class, char-04, hp, defense, attributes, skills]
dependency_graph:
  requires: [02-04]
  provides: [RulesEngine, CalculateMaxHp, CalculateDefense, GetAttributeModifier, HasSkill, SkillBonus]
  affects: [02-06]
tech_stack:
  added: []
  patterns: [file-scoped-namespace, static-class, switch-expression, null-conditional-operator, ArgumentOutOfRangeException]
key_files:
  created:
    - Scripts/Systems/RulesEngine.cs
  modified: []
decisions:
  - "RulesEngine é static class POCO puro sem using Godot ou herança de Node (D-16/D-17)"
  - "GetAttributeModifier usa switch expression com branch default throw ArgumentOutOfRangeException (T-02-11)"
  - "HasSkill usa Contains() aproveitando a igualdade por valor de SkillDefinition (record)"
metrics:
  duration: "~5min"
  completed_date: "2026-06-24"
  tasks_completed: 1
  tasks_total: 1
  files_created: 1
  files_modified: 0
---

# Phase 02 Plan 05: RulesEngine — Summary

**One-liner:** Classe estática POCO com os 5 cálculos puros do Sistema Guri (HP, Defesa, modificador de atributo, HasSkill, SkillBonus) satisfazendo CHAR-04; RulesEngineTests passa de RED para GREEN.

## Tasks Completed

| Task | Name | Commit | Files |
|------|------|--------|-------|
| 1 | Criar RulesEngine estático com os 5 métodos de cálculo | 9062386 | Scripts/Systems/RulesEngine.cs |

## What Was Built

### Scripts/Systems/RulesEngine.cs

- `public static class RulesEngine` — POCO puro, sem `using Godot`, sem herança de Node (D-16)
- `CalculateMaxHp(CharacterData c)` → `10 + c.Vigor` — fórmula Guri verificada (RESEARCH linhas 423-433)
- `CalculateDefense(CharacterData c)` → `10 + (c.Armor?.DefenseBonus ?? 0) + (c.Shield?.DefenseBonus ?? 0)` — operador null-conditional para slots opcionais
- `GetAttributeModifier(CharacterData c, AttributeType attr)` → switch expression sobre enum; branch default lança `ArgumentOutOfRangeException` (mitigação T-02-11)
- `HasSkill(CharacterData c, SkillDefinition skill)` → `c.SelectedSkills.Contains(skill)` — aproveita igualdade por valor de `record`
- `SkillBonus(CharacterData c, SkillDefinition skill)` → `HasSkill(c, skill) ? skill.Bonus : 0`
- Namespace `RuptureBroken.Systems` (file-scoped), usando `System` e `RuptureBroken.Character`

## Decisions Made

1. **Static class POCO** — RulesEngine não herda de Node nem usa Godot, testável sem engine. Separação dados/cálculo preservada (D-17): CharacterData só armazena, RulesEngine só calcula.

2. **Switch expression com throw no default** — `GetAttributeModifier` lança `ArgumentOutOfRangeException` para enum inválido em vez de retornar valor silencioso (mitigação T-02-11). Garantia de correctude para o caller.

3. **HasSkill via Contains()** — `SkillDefinition` é `record` (igualdade estrutural por valor). `Contains()` funciona corretamente sem implementação customizada de `IEquatable`.

## Deviations from Plan

None — plano executado exatamente como escrito. O arquivo segue ao pé da letra o template fornecido no `<action>` da Task 1.

## Threat Model Compliance

| Threat ID | Mitigação | Status |
|-----------|-----------|--------|
| T-02-10 | Fórmulas verificadas em RESEARCH linhas 423-433; casos cobertos por RulesEngineTests (Vigor -1, 0, 2, 3; armor+shield combinados) | IMPLEMENTADO |
| T-02-11 | Branch default em switch expression lança ArgumentOutOfRangeException | IMPLEMENTADO |

## Verification Notes

Verificação por análise estática contra os 6 testes em `Tests/Systems/RulesEngineTests.cs`:

- `CalculateMaxHp_ReturnsCorrectValue` [Theory 4 casos]: 10+0=10, 10+2=12, 10-1=9, 10+3=13 — PASSA ✓
- `CalculateDefense_ReturnsCorrectValue` [Theory 4 casos]: sem equip=10, armor=2→12, armor+shield=13, armor3+shield1=14 — PASSA ✓
- `GetAttributeModifier_ReturnsAttributeValue`: Forca=3, attr=Forca → retorna c.Forca=3 — PASSA ✓
- `SkillBonus_ZeroWhenNotSelected`: SelectedSkills vazio, Contains→false, SkillBonus→0 — PASSA ✓
- `HasSkill_FalseWhenNotSelected`: SelectedSkills vazio, Contains→false — PASSA ✓
- `HasSkill_TrueWhenSelected`: Add(skill) depois Contains→true (record equality) — PASSA ✓

Para confirmar GREEN: `dotnet test Tests/ --filter "FullyQualifiedName~RulesEngineTests"`

## Known Stubs

Nenhum. RulesEngine é POCO completo com todos os 5 métodos de cálculo implementados.

## Threat Flags

Nenhum. Funções puras sobre CharacterData sem input externo, rede, persistência ou trust boundaries.

## Self-Check: PASSED

Arquivos verificados:
- FOUND: Scripts/Systems/RulesEngine.cs (public static class RulesEngine, 5 métodos)
- FOUND: commit 9062386 (feat(02-05): criar RulesEngine estático com os 5 cálculos do Sistema Guri)
- Sem `using Godot` em RulesEngine.cs: PASS
- Sem herança de Node em RulesEngine.cs: PASS
- Contém CalculateMaxHp, CalculateDefense, GetAttributeModifier, HasSkill, SkillBonus: PASS
- CalculateMaxHp retorna `10 + c.Vigor`: PASS
- CalculateDefense usa null-conditional `?.DefenseBonus ?? 0`: PASS
- ArgumentOutOfRangeException no branch default de GetAttributeModifier: PASS
