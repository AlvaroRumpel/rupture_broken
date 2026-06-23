---
phase: 01-foundation
plan: 02
subsystem: systems-singletons
tags: [godot, csharp, dotnet, singletons, xunit, tdd, dice-roller, game-state, scene-manager]
dependency_graph:
  requires: [01-01]
  provides: [DiceRoller.cs, GameState.cs, SceneManager.cs, Tests/RuptureBroken.Tests.csproj, autoloads]
  affects: [01-03, 02-01, 05-01]
tech_stack:
  added: [xunit/2.x, xunit.runner.visualstudio/2.x, Microsoft.NET.Test.Sdk/17.x]
  patterns: [POCO-testavel-sem-Godot, autoload-static-Instance, null-forgiving-operator-CS8618, Compile-Include-para-POCO-no-teste]
key_files:
  created:
    - Scripts/Systems/DiceRoller.cs
    - Scripts/Systems/GameState.cs
    - Scripts/Systems/SceneManager.cs
    - Tests/RuptureBroken.Tests.csproj
    - Tests/Systems/DiceRollerTests.cs
  modified:
    - project.godot
    - rupture_broken.sln
decisions:
  - "DiceRoller como POCO puro (sem Node) permite testes xUnit desacoplados do engine (D-28/D-29)"
  - "null! (null-forgiving operator) em static Instance suprime CS8618 sem quebrar o padrao Godot autoload"
  - "Compile Include no .csproj de testes inclui DiceRoller.cs diretamente sem referenciar o projeto Godot"
  - "dotnet restore requer PowerShell no ambiente (DNS falha em Git Bash — workaround documentado)"
metrics:
  duration_minutes: 12
  completed_date: "2026-06-23"
  tasks_completed: 2
  tasks_total: 2
  files_created: 5
  files_modified: 2
---

# Phase 1 Plan 02: Singletons e Testes xUnit Summary

**One-liner:** DiceRoller POCO testavel (8 testes xUnit verdes), GameState e SceneManager como autoloads partial Node com static Instance, registrados no project.godot.

## Tasks Completed

| Task | Name | Commit | Files |
|------|------|--------|-------|
| 1 | Criar DiceRoller POCO + projeto de testes xUnit | f32884d | Scripts/Systems/DiceRoller.cs, Tests/RuptureBroken.Tests.csproj, Tests/Systems/DiceRollerTests.cs, rupture_broken.sln |
| 2 | Criar singletons GameState e SceneManager e registrar autoloads | f699c32 | Scripts/Systems/GameState.cs, Scripts/Systems/SceneManager.cs, project.godot |

## What Was Built

### DiceRoller.cs (POCO puro)
Classe C# sem heranca de Node, sem partial — testavel por xUnit sem dependencia do Godot engine (D-28, D-29, Pitfall 3).
- `DiceRoller(int? seed = null)` — seed opcional para testes deterministicos
- `Roll(int sides)` — retorna `[1, sides]` via `System.Random.Next(1, sides + 1)`
- `RollD4() / RollD6() / RollD8() / RollD10() / RollD20()` — wrappers convenientes
- `RollWithAdvantage()` — 2d20, retorna o maior (Sistema Guri: vantagem)
- `RollWithDisadvantage()` — 2d20, retorna o menor (Sistema Guri: desvantagem)

### Tests/RuptureBroken.Tests.csproj
Projeto xUnit desacoplado do Godot usando `Microsoft.NET.Sdk` (nao `Godot.NET.Sdk`).
- Targets `net9.0`
- Inclui DiceRoller.cs via `<Compile Include="../Scripts/Systems/DiceRoller.cs" />` sem referenciar o projeto Godot
- 8 testes: 5 `[Theory]` para Roll em cada dado (100 iteracoes cada), 3 `[Fact]` para Advantage/Disadvantage range e reproducibilidade com seed

### GameState.cs (Autoload Singleton)
`public partial class GameState : Node` com padrao static Instance (D-07, Pitfall 1).
- `public static GameState Instance { get; private set; } = null!;` — null-forgiving suprime CS8618
- `CurrentHp`, `MaxHp`, `CurrentScene` — estado expandido na Phase 2
- `_Ready()` atribui `Instance = this` e imprime confirmacao

### SceneManager.cs (Autoload Singleton)
`public partial class SceneManager : Node` com padrao static Instance (D-03).
- `public static SceneManager Instance { get; private set; } = null!;`
- `GoTo(string scenePath)` — wrapper de `GetTree().ChangeSceneToFile(scenePath)`

### project.godot — Secao [autoload]
```
[autoload]

GameState="*res://Scripts/Systems/GameState.cs"
SceneManager="*res://Scripts/Systems/SceneManager.cs"
```
Prefixo `*` habilita singleton. DiceRoller NAO registrado como autoload (e POCO instanciado por quem precisar, D-08/Pitfall 3).

## Verification Results

- `dotnet test Tests/RuptureBroken.Tests.csproj`: Aprovado! — Com falha: 0, Aprovado: 8, Total: 8
- `dotnet build rupture_broken.csproj`: Compilacao com exito — 0 erros, 0 avisos
- `project.godot` contem secao `[autoload]` com GameState e SceneManager (prefixo `*`)
- DiceRoller permanece POCO (sem Node, sem partial) — testavel de forma isolada

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 1 - Bug] CS8618 warnings em static Instance**
- **Found during:** Task 2, primeira build
- **Issue:** `public static GameState Instance { get; private set; }` e `SceneManager Instance` geravam warning CS8618 ("non-nullable property must contain a non-null value when exiting constructor") com `Nullable=enable` no csproj
- **Fix:** Adicionado `= null!` (null-forgiving operator) para expressar intencao: propriedade sera atribuida em `_Ready()` antes de qualquer uso, nao no construtor
- **Files modified:** Scripts/Systems/GameState.cs, Scripts/Systems/SceneManager.cs
- **Commit:** f699c32 (incluido no mesmo commit da Task 2)

**2. [Rule 3 - Blocking] DNS falha para NuGet em Git Bash**
- **Found during:** Task 1, `dotnet restore`
- **Issue:** `dotnet restore` em Git Bash falha com `NU1301: Este host nao e conhecido (api.nuget.org:443)` — DNS nao resolucao no contexto do shell do agente
- **Fix:** Todos os comandos `dotnet restore/test/build` do projeto de testes executados via `powershell.exe -Command "..."`. O workaround nao afeta nenhum arquivo do projeto
- **Files modified:** Nenhum (ajuste de execucao, nao de codigo)

## Known Stubs

None — DiceRoller e totalmente funcional; GameState e SceneManager tem campos minimos conforme especificado no plano, expandidos intencionalmente na Phase 2.

## Threat Flags

None — nenhuma surface de seguranca nova introduzida (logica local de dados, sem endpoints de rede, sem auth paths, sem file I/O neste plano).

## Self-Check: PASSED

Files exist:
- FOUND: F:/_geral/Projetos/rupture_broken/Scripts/Systems/DiceRoller.cs
- FOUND: F:/_geral/Projetos/rupture_broken/Scripts/Systems/GameState.cs
- FOUND: F:/_geral/Projetos/rupture_broken/Scripts/Systems/SceneManager.cs
- FOUND: F:/_geral/Projetos/rupture_broken/Tests/RuptureBroken.Tests.csproj
- FOUND: F:/_geral/Projetos/rupture_broken/Tests/Systems/DiceRollerTests.cs

Commits exist:
- FOUND: f32884d (feat(01-02): add DiceRoller POCO e projeto de testes xUnit)
- FOUND: f699c32 (feat(01-02): add GameState e SceneManager singletons, registrar autoloads)
