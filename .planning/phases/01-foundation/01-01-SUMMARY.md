---
phase: 01-foundation
plan: 01
subsystem: project-setup
tags: [godot, csharp, dotnet, project-structure, foundation]
dependency_graph:
  requires: []
  provides: [project.godot, rupture_broken.csproj, rupture_broken.sln, folder-structure]
  affects: [01-02, 01-03]
tech_stack:
  added: [Godot.NET.Sdk/4.4.0, net8.0]
  patterns: [RootNamespace=RuptureBroken, gitkeep-for-empty-dirs, Tests-excluded-from-Godot-glob]
key_files:
  created:
    - project.godot
    - .gitignore
    - rupture_broken.csproj
    - rupture_broken.sln
    - Scripts/Character/.gitkeep
    - Scripts/Combat/.gitkeep
    - Scripts/Systems/.gitkeep
    - Scripts/UI/.gitkeep
    - Scenes/.gitkeep
    - Assets/Sprites/.gitkeep
    - Assets/Tiles/.gitkeep
    - Assets/Audio/.gitkeep
    - Resources/.gitkeep
  modified: []
decisions:
  - "Godot.NET.Sdk/4.4.0 no csproj (versao minima compativel com Godot 4.7; editor pode ajustar ao abrir)"
  - "Tests/**/*.cs excluido do glob do projeto Godot para evitar dupla compilacao (Pitfall 6)"
  - "Tests/ pasta nao criada neste plano — criada no Plan 02 com o projeto xUnit"
metrics:
  duration_minutes: 3
  completed_date: "2026-06-23"
  tasks_completed: 2
  tasks_total: 2
  files_created: 13
  files_modified: 0
---

# Phase 1 Plan 01: Project Skeleton Summary

**One-liner:** Esqueleto Godot 4.7 C#/.NET com project.godot (1920x1080 windowed 60fps), solution compilavel e estrutura de pastas D-10 commitada.

## Tasks Completed

| Task | Name | Commit | Files |
|------|------|--------|-------|
| 1 | Criar projeto Godot e configurar project.godot | 328f8bf | project.godot, .gitignore |
| 2 | Criar estrutura de pastas e gerar solution C# | 856fe49 | rupture_broken.csproj, rupture_broken.sln, 9x .gitkeep |

## What Was Built

### project.godot
Arquivo de configuracao do projeto Godot 4.7 com:
- `config_version=5` (formato Godot 4.x)
- Resolucao base 1920x1080 (`viewport_width=1920`, `viewport_height=1080`)
- Modo windowed (`window/size/mode=0`)
- Target 60 FPS (`physics_ticks_per_second=60`)
- Assembly C# declarado: `project/assembly_name="rupture_broken"`
- Main scene apontada: `res://Scenes/Main.tscn` (criada no Plan 03)
- Renderer: Forward Plus

### .gitignore
Cobre artefatos Godot (`.godot/`, `/android/`) e .NET (`.mono/`, `data_*/`, `bin/`, `obj/`, `*.user`).

### rupture_broken.csproj
Projeto C# com:
- `Godot.NET.Sdk/4.4.0` como MSBuild SDK
- `TargetFramework=net8.0` (requisito Godot 4.4+)
- `RootNamespace=RuptureBroken` (D-02)
- `<Compile Remove="Tests/**/*.cs" />` para evitar dupla compilacao (Pitfall 6)
- `dotnet build` retorna `Build succeeded (0 erros)`

### rupture_broken.sln
Solution Visual Studio com configuracoes Debug, ExportDebug, ExportRelease para o projeto Godot.

### Estrutura de Pastas D-10
```
Scripts/Character/   — CharacterData.cs, Race.cs (Plan 02+)
Scripts/Combat/      — CombatManager.cs (Phase 5)
Scripts/Systems/     — DiceRoller.cs, GameState.cs, SceneManager.cs (Plan 02)
Scripts/UI/          — HUD.cs (Phase 3+)
Scenes/              — Main.tscn, WorldScene.tscn (Plan 03)
Assets/Sprites/
Assets/Tiles/
Assets/Audio/
Resources/           — .tres files
```
Todas as pastas com `.gitkeep` para versionamento git.

## Verification Results

- `project.godot` valido: config_version=5, resolucao 1920x1080, windowed, 60fps, main_scene correto
- Estrutura D-10 completa: 9 pastas com .gitkeep commitadas
- `dotnet build rupture_broken.csproj`: Build succeeded, 0 erros, 0 avisos
- `.gitignore` cobre `.godot/`, `bin/`, `obj/`
- `.godot/` gerado pelo build esta corretamente ignorado pelo git

## Deviations from Plan

None — plano executado exatamente como especificado.

## Known Stubs

None — este plano nao cria codigo de gameplay; apenas estrutura de projeto.

## Threat Flags

None — nenhuma surface de seguranca nova introduzida (projeto Godot local, sem endpoints de rede, sem auth paths).

## Self-Check: PASSED

Files exist:
- FOUND: F:/_geral/Projetos/rupture_broken/project.godot
- FOUND: F:/_geral/Projetos/rupture_broken/.gitignore
- FOUND: F:/_geral/Projetos/rupture_broken/rupture_broken.csproj
- FOUND: F:/_geral/Projetos/rupture_broken/rupture_broken.sln
- FOUND: F:/_geral/Projetos/rupture_broken/Scripts/Systems/.gitkeep
- FOUND: F:/_geral/Projetos/rupture_broken/Scenes/.gitkeep

Commits exist:
- FOUND: 328f8bf (chore(01-01): create project.godot and .gitignore)
- FOUND: 856fe49 (feat(01-01): create folder structure and C# solution)
