---
phase: 08-demo-jog-vel
plan: "01"
subsystem: save-system
tags: [save, serialization, gamestate, json, tdd, poco]
dependency_graph:
  requires: [Scripts/Systems/GameState.cs, Scripts/Character/CharacterData.cs, Scripts/Character/RaceData.cs, Scripts/Character/ClassData.cs, Scripts/Character/SkillCatalog.cs]
  provides: [Scripts/Systems/SaveData.cs, Scripts/Systems/SaveSerializer.cs, Scripts/Systems/SaveManager.cs]
  affects: [Scripts/Systems/GameState.cs, Tests/Systems/SaveSerializerTests.cs, Tests/Systems/GameStateSlotTests.cs]
tech_stack:
  added: [System.Text.Json (.NET 9 built-in)]
  patterns: [POCO/Godot separation, record DTO, static serializer, ValidateSlot path-traversal guard]
key_files:
  created:
    - Scripts/Systems/SaveData.cs
    - Scripts/Systems/SaveSerializer.cs
    - Scripts/Systems/SaveManager.cs
    - Tests/Systems/SaveSerializerTests.cs
    - Tests/Systems/GameStateSlotTests.cs
  modified:
    - Scripts/Systems/GameState.cs
    - Tests/RuptureBroken.Tests.csproj
decisions:
  - "SaveData como record (não class): imutabilidade natural para DTO, equality e deconstruct grátis"
  - "SaveSerializer separado de SaveManager: lógica pura testável via xUnit sem Godot"
  - "ValidateSlot(int) lança antes de string.Format — bloqueia path traversal por índice (T-08-01)"
  - "Deserialize retorna null em falha (não lança) — carregamento defensivo slot inválido (T-08-02)"
  - "SaveCharacter/LoadCharacter marcados [Obsolete] — mantidos para não quebrar código Phase 3"
metrics:
  duration: "~15 min"
  completed: "2026-06-29"
  tasks: 3
  files: 7
---

# Phase 8 Plan 01: Save Multi-Slot Summary

**One-liner:** Sistema de save 3 slots JSON (SaveData record + SaveSerializer POCO testável + SaveManager Godot FileAccess) com GameState expandido e flag de primeira execução.

## Tasks Executadas

| Task | Tipo | Descrição | Commit |
|------|------|-----------|--------|
| 1 | TDD (RED+GREEN) | SaveData DTO + SaveSerializer POCO + 12 testes xUnit | 4f78621 |
| 2 | auto | SaveManager Godot FileAccess + first_launch.json | d69f10e |
| 3 | TDD (RED+GREEN) | GameState: CurrentSlot + SaveCurrentSlot/LoadSlot/AnySaveExists/SlotLabel + 2 testes | 7199741 |

## O Que Foi Construído

### SaveData.cs (record)
DTO serializável com 13 campos: `CharacterName`, `RaceName`, `ClassName`, atributos (5), `Skills[]`, `CurrentHp`, `DefeatedEnemyIds[]`, `PlayerX`, `PlayerY`. Sem dependência Godot — compila no projeto xUnit puro.

### SaveSerializer.cs (POCO estático)
- `Serialize(SaveData)` → JSON via `System.Text.Json`
- `Deserialize(string)` → null em falha/JSON corrompido/string vazia (T-08-02)
- `ValidateSlot(int)` → `ArgumentOutOfRangeException` fora de [1,3] (T-08-01)
- `ToSaveData(CharacterData, ...)` → mapeia para DTO (replica padrão CharacterResource.FromData)
- `FromSaveData(SaveData)` → reconstrói CharacterData via switch Race/Class por nome + SkillCatalog

### SaveManager.cs (Godot I/O)
- `SlotExists(int)` / `Save(int, SaveData)` / `Load(int)` → `user://save_slot_N.json`
- `FirstLaunchSeen()` / `MarkFirstLaunchSeen()` → `user://first_launch.json`
- Todos os acessos em `using var f = FileAccess.Open(...)` (fecha arquivo automaticamente)
- Delega toda serialização a SaveSerializer; delega validação de slot a ValidateSlot

### GameState.cs (expandido)
- `CurrentSlot` (int, default 1) — slot ativo da sessão
- `SaveCurrentSlot()` → SaveSerializer.ToSaveData + SaveManager.Save(CurrentSlot)
- `LoadSlot(int)` → SaveManager.Load + SaveSerializer.FromSaveData + restore completo de estado
- `AnySaveExists()` → verifica slots 1/2/3 — habilita botão "Continuar" (D-18)
- `SlotLabel(int)` → texto de exibição para UI ("Nome — Raça Classe" ou "--- Vazio ---")
- `SaveCharacter`/`LoadCharacter` marcados `[Obsolete]` — backward compat Phase 3

## Testes

| Suite | Testes | Status |
|-------|--------|--------|
| SaveSerializerTests | 12 (6 casos + Theory expansions) | Passando |
| GameStateSlotTests | 2 | Passando |
| Suite completa | 161 | Passando |

Cobertura: round-trip completo, slot inválido (4 valores), JSON corrompido, string vazia, ToSaveData campos, FromSaveData Race/Class/Skills, round-trip DefeatedEnemyIds/posição float.

## Deviations from Plan

None — plano executado exatamente como escrito.

## Known Stubs

None — SaveData, SaveSerializer e SaveManager são implementações completas. GameState.SaveCurrentSlot e LoadSlot delegam a SaveManager que usa FileAccess real. Nenhum campo hardcoded vazio ou placeholder.

## Threat Flags

Nenhuma superfície nova além do que o plano modelou. T-08-01 e T-08-02 mitigados conforme threat register.

## Self-Check: PASSED

Arquivos criados:
- Scripts/Systems/SaveData.cs: FOUND
- Scripts/Systems/SaveSerializer.cs: FOUND
- Scripts/Systems/SaveManager.cs: FOUND
- Tests/Systems/SaveSerializerTests.cs: FOUND
- Tests/Systems/GameStateSlotTests.cs: FOUND

Commits:
- 4f78621: FOUND (feat(08-01): SaveData DTO + SaveSerializer POCO com testes)
- d69f10e: FOUND (feat(08-01): SaveManager Godot FileAccess + first_launch)
- 7199741: FOUND (feat(08-01): expandir GameState com CurrentSlot e métodos multi-slot)

Testes: 161/161 passando.
