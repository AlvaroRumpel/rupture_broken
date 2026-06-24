---
phase: 04-mapa-isom-trico
plan: 01
subsystem: data-layer
tags: [poco, tdd, enemy-data, color-mapper, xunit]
dependency_graph:
  requires: []
  provides: [EnemyData.Fraco, PlayerColorMapper.ColorFor]
  affects: [Scripts/Systems/EnemyData.cs, Scripts/Character/PlayerColorMapper.cs]
tech_stack:
  added: []
  patterns: [POCO factory static property, value tuple RGB, TDD RED-GREEN]
key_files:
  created:
    - Scripts/Systems/EnemyData.cs
    - Scripts/Character/PlayerColorMapper.cs
    - Tests/Systems/EnemyDataTests.cs
    - Tests/Character/PlayerColorMapperTests.cs
  modified:
    - Tests/RuptureBroken.Tests.csproj
decisions:
  - "EnemyData usa propriedade => (arrow) para garantir nova instância a cada acesso — sem singleton mutável"
  - "ColorFor retorna tupla (float R, float G, float B) em vez de Godot.Color para manter POCO testável sem engine"
  - "Fallback azul (0.2f, 0.6f, 1.0f) para raça null/desconhecida alinhado com D-11"
metrics:
  duration: ~10min
  completed: "2026-06-24"
  tasks_completed: 3
  files_created: 4
  files_modified: 1
---

# Phase 04 Plan 01: POCOs Testáveis — EnemyData + PlayerColorMapper Summary

EnemyData POCO com stats Guri (Fraco: Def=10, HP=5, DamageDie=4) e PlayerColorMapper com mapeamento raça→RGB via tupla, ambos sem dependência Godot, cobertos por 11 novos testes xUnit (suite: 59→70 verdes).

## Tasks Executadas

| Task | Nome | Commit | Arquivos |
|------|------|--------|---------|
| 1 | EnemyData POCO + testes (RED→GREEN) | 385d5b0 | Scripts/Systems/EnemyData.cs, Tests/Systems/EnemyDataTests.cs, Tests/RuptureBroken.Tests.csproj |
| 2 | PlayerColorMapper POCO + testes (RED→GREEN) | f9d12b0 | Scripts/Character/PlayerColorMapper.cs, Tests/Character/PlayerColorMapperTests.cs, Tests/RuptureBroken.Tests.csproj |
| 3 | Suite completa sem regressão | (validação) | — |

## Resultados

- **EnemyData.Fraco:** Name="Inimigo Fraco", Def=10, MaxHp=5, DamageDie=4 — fiel ao sistema Guri
- **PlayerColorMapper.ColorFor:** 4 raças + fallback azul para null/desconhecido
- **Suite xUnit:** 70 testes, 0 falhas (59 pré-existentes + 11 novos)
- **Acoplamento Godot:** zero — ambos os POCOs sem `using Godot`

## Decisions Made

1. **EnemyData como propriedade arrow (`=>`)** — garante nova instância a cada acesso, sem risco de mutação compartilhada entre testes
2. **ColorFor retorna tupla `(float R, float G, float B)`** — evita dependência de `Godot.Color` no projeto de testes; Plan 02 converte para `Godot.Color` na camada da engine
3. **Fallback azul `(0.2f, 0.6f, 1.0f)`** — alinhado com D-11 (cor padrão para raça não configurada)

## Deviations from Plan

**1. [Rule 1 - Bug] Comentário em XML doc continha "using Godot" causando falso positivo no acceptance check**
- **Found during:** Task 1 — verificação acceptance criteria
- **Issue:** O comentário `// POCO de dados de inimigo (sem using Godot)` fazia o `grep -q "using Godot"` retornar exit 0 (encontrado), violando o critério
- **Fix:** Reescreveu o comentário para "sem dependência da engine Godot" — sem alterar comportamento
- **Files modified:** Scripts/Systems/EnemyData.cs
- **Commit:** incluído em 385d5b0

## Known Stubs

Nenhum — ambos os POCOs expõem dados reais do sistema Guri sem placeholders.

## Self-Check: PASSED

- [x] Scripts/Systems/EnemyData.cs existe
- [x] Scripts/Character/PlayerColorMapper.cs existe
- [x] Tests/Systems/EnemyDataTests.cs existe
- [x] Tests/Character/PlayerColorMapperTests.cs existe
- [x] Commit 385d5b0 existe
- [x] Commit f9d12b0 existe
- [x] Suite: 70 testes, 0 falhas
