---
phase: 03-cria-o-de-personagem-ui
plan: "01"
subsystem: character-creation
tags: [tdd, poco, wizard, serialization, char-creation]
dependency_graph:
  requires:
    - 02-sistema-de-personagem (CharacterData, RaceData, ClassData, RulesEngine, CharacterResource)
  provides:
    - CharacterCreationFlow POCO (wizard state + logic, Godot-free)
    - CharacterResource expanded (SkillNames + 3 equipment slots)
  affects:
    - 03-02 (UI Godot drives CharacterCreationFlow)
    - GameState.SaveCharacter / LoadCharacter (now serializes skills + equipment)
tech_stack:
  added: []
  patterns:
    - TDD (RED commit before GREEN)
    - POCO extraction (wizard logic decoupled from Godot)
    - Flat serialization (individual [Export] fields per equipment slot, no nested Resource)
key_files:
  created:
    - Scripts/Character/CharacterCreationFlow.cs
    - Tests/UI/CharacterCreationFlowTests.cs
    - Tests/Character/CharacterResourceRoundTripTests.cs
  modified:
    - Scripts/Character/CharacterResource.cs
    - Tests/RuptureBroken.Tests.csproj
decisions:
  - "CharacterCreationFlow é POCO puro (sem using Godot) — permite testes xUnit sem engine"
  - "Round-trip tests validam o contrato de dados via BuildCharacter() em vez de instanciar CharacterResource (que depende de Godot.Resource)"
  - "Equipment serializado em campos individuais por slot (WeaponName/Die/Def, ArmorName/Def, ShieldName/Def) — sem Resource aninhado (Open Question 2)"
  - "ToData() descarta nomes de perícia desconhecidos via SkillCatalog.All.FirstOrDefault (mitiga T-03-02)"
metrics:
  duration: "~25 minutos"
  completed: "2026-06-24T03:38:14Z"
  tasks_completed: 2
  files_changed: 5
---

# Phase 03 Plan 01: CharacterCreationFlow POCO + CharacterResource Expandido

**One-liner:** POCO wizard sem Godot com lógica completa de raça/classe/pontos/equipamento preset e serialização expandida de perícias e equipamento em CharacterResource.

## Tasks Completed

| Task | Name | Commit | Files |
|------|------|--------|-------|
| 1 | CharacterCreationFlow POCO + testes (CHAR-01/02/03) | b3bd091 | Scripts/Character/CharacterCreationFlow.cs, Tests/UI/CharacterCreationFlowTests.cs, Tests/RuptureBroken.Tests.csproj |
| 2 | Expandir CharacterResource + round-trip tests (CHAR-04) | 1693ab8 | Scripts/Character/CharacterResource.cs, Tests/Character/CharacterResourceRoundTripTests.cs |

TDD RED commit: d73a82e (testes falhando antes da implementação)

## What Was Built

### CharacterCreationFlow.cs (novo)

Classe POCO pura (`namespace RuptureBroken.Character`, sem `using Godot`) que encapsula toda a lógica do wizard de criação de personagem:

- `SelectRace(RaceData)` — armazena raça escolhida (CHAR-01)
- `SelectClass(ClassData)` — armazena classe, aplica equipamento preset via `ApplyClassEquipment`, popula `PendingSkills` com `AvailableSkills` da classe (CHAR-02)
- `TryAdjustAttribute(index, delta)` — distribui pontos com budget=5, clamp [-1,+3], sem exceção vazando para UI (CHAR-03)
- `IsStepValid(int step)` — valida cada passo do wizard (raça, classe, pontos gastos, nome)
- `PreviewHp()` / `PreviewDefense()` — cálculo em tempo real via RulesEngine
- `BuildCharacter()` — produz `CharacterData` completo com raça, classe, atributos, perícias e equipamento

Equipamento preset por classe (D-17):
- Guerreiro: Espada (d8) + Couro (Def+2)
- Ladino: Adaga (d4) + Couro (Def+2)
- Mago: Cajado (d6), sem armadura/escudo
- Clérigo: Maça (d6) + Couro (Def+2) + Escudo (Def+1)

### CharacterResource.cs (expandido)

Novos campos `[Export]`:
- `string[] SkillNames` — nomes das perícias selecionadas
- `WeaponName`, `WeaponDie`, `WeaponDef` — slot de arma
- `ArmorName`, `ArmorDef` — slot de armadura
- `ShieldName`, `ShieldDef` — slot de escudo

`FromData()` serializa todos os campos novos. `ToData()` reconstrói perícias via `SkillCatalog.All.FirstOrDefault` (nomes desconhecidos descartados — mitiga T-03-02) e reconstrói equipamento (slot null se nome vazio).

### Testes (21 novos)

- `Tests/UI/CharacterCreationFlowTests.cs` — 15 testes cobrindo CHAR-01, CHAR-02, CHAR-03
- `Tests/Character/CharacterResourceRoundTripTests.cs` — 6 testes validando contrato de dados

## Test Results

```
58 tests passed, 0 failed (37 original + 21 novos) em ~800ms
```

## Deviations from Plan

### Auto-fixed Issues

Nenhum. Plano executado exatamente como escrito.

### Nota sobre round-trip tests

Conforme indicado no plano, os testes de round-trip não instanciam `CharacterResource` diretamente (herda de `Godot.Resource`, não compila no projeto de testes). Em vez disso, validam o contrato de dados que `FromData()` consome: `CharacterCreationFlow.BuildCharacter()` → `CharacterData` com skills e equipamento corretos. Comportamento documentado na action do Task 2.

## Known Stubs

Nenhum. Toda a lógica está implementada e funcional.

## Threat Surface

Nenhuma nova superfície além do que estava no `<threat_model>` do plano:
- T-03-01: `TryAdjustAttribute` clamp [-1,+3] + PointsRemaining implementado e coberto por testes
- T-03-02: `ToData()` descarta nomes desconhecidos via `FirstOrDefault` — implementado
- T-03-03: aceito por design (save local single-player)

## Self-Check: PASSED

- [x] `Scripts/Character/CharacterCreationFlow.cs` existe
- [x] `Tests/UI/CharacterCreationFlowTests.cs` existe
- [x] `Tests/Character/CharacterResourceRoundTripTests.cs` existe
- [x] `Scripts/Character/CharacterResource.cs` contém `SkillNames`, `WeaponName`, `ArmorDef`, `ShieldDef`
- [x] Commits b3bd091 e 1693ab8 existem no log
- [x] 58/58 testes verdes
