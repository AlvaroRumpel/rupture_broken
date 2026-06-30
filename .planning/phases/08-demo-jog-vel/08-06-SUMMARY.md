---
phase: 08-demo-jog-vel
plan: 06
status: complete
---

# 08-06 Summary — Windows Standalone Export

## What shipped

- `export_presets.cfg` — Windows Desktop preset, self-contained .NET embed (`dotnet/embed_build_outputs=true`, `binary_format/embed_pck=true`).
- `.gitignore` — `build/` excluded; `export_presets.cfg` committed (per RESEARCH Runtime State Inventory).
- `build/rupture_broken.exe` — 192MB self-contained build, generated via headless CLI export.

## Deviations from plan

- **Godot.exe location**: CLAUDE.md's documented path (`C:\Program Files\Godot_v4.7\Godot.exe`) no longer existed. Actual install was an extracted zip in Downloads: `C:\Users\alvar\Downloads\Godot_v4.7-stable_mono_win64\Godot_v4.7-stable_mono_win64\Godot_v4.7-stable_mono_win64.exe`. CLAUDE.md needs updating (tracked separately, not in this plan's scope).
- **Stale `.godot/mono/temp` cache**: First editor launch threw `Failed to create an autoload, script '...AudioManager.cs' is not compiling` — `dotnet build` showed 0 errors, so this was a stale incremental-build cache from before the 08-05 wave's AudioManager.cs landed. Fixed by deleting `.godot/mono/temp` and reopening. Same transient `not compiling` warnings reappeared during headless export's `first_scan_filesystem` step (before `dotnet_publish_project` runs) — confirmed harmless: `dotnet_publish_project` and `savepack` both completed `DONE` afterward, and the .exe was produced successfully.

## Verification

- Task 2 automated verify: `Test-Path export_presets.cfg` + Windows Desktop pattern match — OK.
- Task 3 automated verify: `Test-Path build/rupture_broken.exe` — OK (192,710,640 bytes).
- Task 4 human-verify: **approved**. Build runs standalone outside editor; full demo loop (Como Jogar → MainMenu → Nova Partida → criar personagem → explorar → combater → fogueira E → derrotar Chefe → DEMO COMPLETA) completed end-to-end; close/reopen confirmed Continuar loads save correctly.

## Threat model disposition

T-08-14, T-08-15, T-08-16 — all `accept` per plan (local single-player demo, no network input, no PII in saves). No changes required.
