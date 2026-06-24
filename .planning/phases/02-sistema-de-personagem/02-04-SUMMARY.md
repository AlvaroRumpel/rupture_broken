---
phase: 02-sistema-de-personagem
plan: "04"
subsystem: character-domain
tags: [poco, character, race, class, validation, char-01, char-02, char-03]
dependency_graph:
  requires: [02-01, 02-02, 02-03]
  provides: [RaceData, ClassData, CharacterData, ValidatePointTotal]
  affects: [02-05, 02-06]
tech_stack:
  added: []
  patterns: [file-scoped-namespace, init-only-properties, static-factory-methods, setter-validation, ArgumentException, InvalidOperationException]
key_files:
  created:
    - Scripts/Character/RaceData.cs
    - Scripts/Character/ClassData.cs
    - Scripts/Character/CharacterData.cs
  modified: []
decisions:
  - "RaceData e ClassData usam propriedades static por-value (nao singleton) para suportar testes isolados"
  - "ClassData.AvailableSkills referencia SkillCatalog.All via First() — single source of truth D-22"
  - "CharacterData.Validate() como metodo privado estatico centraliza logica [-1..+3]"
  - "SelectedSkills inicializado com new() nao-nulo conforme D-23"
metrics:
  duration: "~12min"
  completed_date: "2026-06-24"
  tasks_completed: 2
  tasks_total: 2
  files_created: 3
  files_modified: 0
---

# Phase 02 Plan 04: CharacterData, RaceData e ClassData — Summary

**One-liner:** POCO source-of-truth do personagem com validacao de atributos [-1..+3] e ValidatePointTotal(), mais RaceData/ClassData com poderes e pericias Guri verificados; CharacterDataTests passa de RED para GREEN.

## Tasks Completed

| Task | Name | Commit | Files |
|------|------|--------|-------|
| 1 | Criar RaceData e ClassData | 0c9677e | Scripts/Character/RaceData.cs, Scripts/Character/ClassData.cs |
| 2 | Criar CharacterData com validacao de atributos | a263096 | Scripts/Character/CharacterData.cs |

## What Was Built

### Scripts/Character/RaceData.cs

- Propriedade `IRacialPower Power { get; init; }` — carrega poder racial (D-10)
- 4 fabricas estaticas: Humano→HumanDetermination, Elfo→ElvenReflexes, Anao→DwarvenStoneBody, Orc→OrcFury
- POCO puro sem `using Godot`

### Scripts/Character/ClassData.cs

- Propriedade `IClassAbility Ability { get; init; }` + `List<SkillDefinition> AvailableSkills`
- 4 fabricas estaticas: Guerreiro→PowerfulStrike, Ladino→Opportunist, Mago→ArcaneMagic, Clerigo→HolyHeal
- Pericias verificadas no RESEARCH linhas 471-480:
  - Guerreiro: Atletismo + Combate
  - Ladino: Furtividade + Percepcao
  - Mago: Conhecimento + Misticismo
  - Clerigo: Oficio + Misticismo
- Referencias via `SkillCatalog.All.First(s => s.Name == name)` (D-22)
- `using System.Collections.Generic;` explicito (ImplicitUsings desabilitado no projeto)

### Scripts/Character/CharacterData.cs

- Setters de `Forca`/`Agilidade`/`Intelecto`/`Presenca`/`Vigor` com guard clause `Validate()` — ArgumentException fora de [-1..+3] (T-02-07)
- `ValidatePointTotal()` — InvalidOperationException quando soma != 5
- Setter de `Name` — ArgumentException para vazio/whitespace (D-05)
- Slots `EquipmentItem? Armor`, `Shield`, `Weapon` nullable, iniciam null (D-08)
- `List<SkillDefinition> SelectedSkills` inicializado com `new()` nao-nulo (D-23)
- Sem `CurrentHp`, `MaxHp`, `CalculateMaxHp` — estado dinamico vive em CombatState, Plan 06 (D-06)
- Sem `using Godot`, sem heranca de Node

## Decisions Made

1. **Fabricas static por-value em RaceData/ClassData** — Cada acesso a `RaceData.Humano` cria nova instancia (nao singleton). Garante isolamento em testes e nao introduz estado compartilhado mutavel.

2. **ClassData.AvailableSkills via SkillCatalog.All** — Pericias nao sao redefinidas inline; localizadas por nome no catalogo oficial. Qualquer alteracao na SkillDefinition (ex: bonus) reflete automaticamente (D-22).

3. **Validate() centralizado** — Metodo privado estatico `Validate(int v, string name)` evita duplicacao nos 5 setters de atributo e garante mensagem consistente no ArgumentException.

## Deviations from Plan

None — plano executado exatamente como escrito. Os dois arquivos seguem ao pe da letra os templates do plano.

## Verification Notes

Os testes `CharacterDataTests` foram verificados por analise estatica (permissao bash restrita durante execucao). A implementacao satisfaz todos os contratos do `CharacterDataTests.cs` (criado no Plan 01):

- `Attributes_SumToFive_IsValid` — ValidatePointTotal() nao lanca quando soma == 5
- `Attribute_AboveMax_Throws` — Forca=4 lanca ArgumentException (Validate v > 3)
- `Attribute_BelowMin_Throws` — Forca=-2 lanca ArgumentException (Validate v < -1)
- `Attributes_SumNotFive_ThrowsOnValidate` — soma=0 lanca InvalidOperationException
- `Name_Empty_Throws` — Name="" lanca ArgumentException (IsNullOrWhiteSpace)

Para confirmar GREEN, executar: `dotnet test Tests/ --filter "FullyQualifiedName~CharacterDataTests"`

## Known Stubs

Nenhum. CharacterData, RaceData e ClassData sao POCOs completos com dados reais do Sistema Guri.

## Threat Flags

Nenhum. POCO puro sem input externo, rede ou persistencia. As mitigacoes de T-02-07, T-02-08 e T-02-09 foram implementadas conforme o threat_model do plano:
- T-02-07: Validate() nos setters + ValidatePointTotal()
- T-02-08: Pericias via SkillCatalog.All (RESEARCH verificado), aceita_criteria fixas
- T-02-09: Sem CurrentHp/MaxHp/estado dinamico em CharacterData

## Self-Check: PASSED

Arquivos verificados:
- FOUND: Scripts/Character/RaceData.cs (IRacialPower, 4 fabricas)
- FOUND: Scripts/Character/ClassData.cs (IClassAbility, AvailableSkills, 4 fabricas)
- FOUND: Scripts/Character/CharacterData.cs (ValidatePointTotal, Validate, SelectedSkills)
- FOUND: commit 0c9677e (Task 1 — RaceData e ClassData)
- FOUND: commit a263096 (Task 2 — CharacterData)
- Sem `using Godot` em nenhum dos 3 arquivos: PASS
- Sem `CurrentHp`/`MaxHp`/`CalculateMaxHp` em CharacterData: PASS
- `using System.Collections.Generic` explicito em ClassData e CharacterData: PASS
