---
phase: 08-demo-jog-vel
plan: 02
subsystem: UI/MenuFlow
tags: [bootstrap, main-menu, save-slots, how-to-play, first-launch]
dependency_graph:
  requires: [08-01]
  provides: [08-03]
  affects: [Scenes/Bootstrap.tscn, Scenes/MainMenu.tscn, Scenes/SaveSlotScreen.tscn, Scenes/HowToPlay.tscn]
tech_stack:
  added: []
  patterns: [Bootstrap-redirect, SharedSlotScreen, ConfirmationDialog-overwrite]
key_files:
  created:
    - Scenes/Bootstrap.tscn
    - Scripts/UI/Bootstrap.cs
    - Scenes/HowToPlay.tscn
    - Scripts/UI/HowToPlayScreen.cs
    - Scenes/SaveSlotScreen.tscn
    - Scripts/UI/SaveSlotScreen.cs
  modified:
    - Scenes/MainMenu.tscn
    - Scripts/UI/MainMenuUI.cs
    - Scripts/UI/CharacterCreationUI.cs
    - Scripts/Systems/GameState.cs
    - project.godot
decisions:
  - "Bootstrap.tscn definido como main_scene; roteia 1ª execução → HowToPlay, subsequentes → MainMenu"
  - "SaveSlotScreen compartilhada entre Nova Partida e Continuar via PendingSlotMode (0=NewGame, 1=Continue)"
  - "HowToPlayFromMenu bool em GameState diferencia abertura por Bootstrap (marca flag) vs MainMenu (não remarca)"
metrics:
  duration_minutes: ~310
  completed_date: 2026-06-29
  tasks_completed: 3
  files_changed: 11
---

# Phase 08 Plan 02: MainMenu + Bootstrap + HowToPlay + SaveSlotScreen Summary

**One-liner:** Bootstrap roteia 1ª execução para HowToPlay; MainMenu com 4 botões usa SaveSlotScreen compartilhada (3 slots, NewGame/Continue) integrada ao sistema multi-slot do Plan 01.

## What Was Built

### Task 1 — Bootstrap + HowToPlayScreen (commit 38ec2a8)

- `Scenes/Bootstrap.tscn` — Node raiz, `main_scene` do projeto
- `Scripts/UI/Bootstrap.cs` — Em `_Ready()` checa `SaveManager.FirstLaunchSeen()`: se falso → HowToPlay.tscn; se verdadeiro → MainMenu.tscn (D-04)
- `Scenes/HowToPlay.tscn` — Control fullscreen com `RichTextLabel`, `BtnFechar` e `BtnVoltar`
- `Scripts/UI/HowToPlayScreen.cs` — Exibe controles (WASD, clique, E) + regras Guri (d20, crítico, falha); em primeiro lançamento chama `SaveManager.MarkFirstLaunchSeen()` antes de navegar (D-06); `HowToPlayFromMenu` diferencia abertura manual
- `project.godot` — `run/main_scene` atualizado para `res://Scenes/Bootstrap.tscn`

### Task 2 — MainMenu reescrito + SaveSlotScreen (commit 6440eda)

- `Scripts/UI/MainMenuUI.cs` — 4 botões (D-18): `BtnNovaPartida`, `BtnContinuar`, `BtnComoJogar`, `BtnSair`; `BtnContinuar.Disabled = !GameState.Instance.AnySaveExists()`; Nova Partida / Continuar setam `PendingSlotMode` antes de navegar para SaveSlotScreen; Como Jogar seta `HowToPlayFromMenu = true`; Sair chama `GetTree().Quit()`
- `Scenes/MainMenu.tscn` — VBoxContainer com os 4 novos botões; legado `ResourceLoader.Exists("user://character.tres")` removido
- `Scripts/UI/SaveSlotScreen.cs` — `enum SlotMode { NewGame, Continue }`; em `_Ready()` lê `PendingSlotMode`, exibe `SlotLabel(N)` nos 3 botões; modo NewGame: slot vazio → CharacterCreation, slot ocupado → `ConfirmationDialog` de sobrescrita (D-16); modo Continue: slot vazio → `Disabled`, slot ocupado → `LoadSlot` + WorldScene (D-17)
- `Scenes/SaveSlotScreen.tscn` — Control com VBoxContainer (TitleLabel, BtnSlot1/2/3, BtnVoltar) + ConfirmationDialog
- `Scripts/Systems/GameState.cs` — Adicionado `public int PendingSlotMode { get; set; }` e `public bool HowToPlayFromMenu { get; set; }`

### Task 3 — Verificação visual (auto-aprovado)

⚡ Auto-aprovado: checkpoint humano marcado como aprovado no modo auto_advance.

## Deviations from Plan

None — plano executado exatamente conforme especificado.

## Known Stubs

None — `SlotLabel` retorna dados reais do `SaveManager`; botões são funcionais e roteiam para cenas reais.

## Threat Surface Scan

Nenhuma nova superfície além do já registrado no threat model do plano:
- `T-08-04`: `SlotLabel` passa por `SaveManager` → `SaveSerializer.Deserialize` com try/catch (Plan 01); slot corrompido aparece como "--- Vazio ---"
- `T-08-05`: índices de slot fixos em botões — sem input livre

## Self-Check: PASSED

- `F:\_geral\Projetos\rupture_broken\.claude\worktrees\agent-af10af354d9612045\Scenes\Bootstrap.tscn` — FOUND
- `F:\_geral\Projetos\rupture_broken\.claude\worktrees\agent-af10af354d9612045\Scripts\UI\Bootstrap.cs` — FOUND
- `F:\_geral\Projetos\rupture_broken\.claude\worktrees\agent-af10af354d9612045\Scenes\HowToPlay.tscn` — FOUND
- `F:\_geral\Projetos\rupture_broken\.claude\worktrees\agent-af10af354d9612045\Scripts\UI\HowToPlayScreen.cs` — FOUND
- `F:\_geral\Projetos\rupture_broken\.claude\worktrees\agent-af10af354d9612045\Scenes\SaveSlotScreen.tscn` — FOUND
- `F:\_geral\Projetos\rupture_broken\.claude\worktrees\agent-af10af354d9612045\Scripts\UI\SaveSlotScreen.cs` — FOUND
- `F:\_geral\Projetos\rupture_broken\.claude\worktrees\agent-af10af354d9612045\Scenes\MainMenu.tscn` — FOUND (4 botões)
- `F:\_geral\Projetos\rupture_broken\.claude\worktrees\agent-af10af354d9612045\Scripts\UI\MainMenuUI.cs` — FOUND
- Commit 38ec2a8 (Task 1) — FOUND
- Commit 6440eda (Task 2) — FOUND
