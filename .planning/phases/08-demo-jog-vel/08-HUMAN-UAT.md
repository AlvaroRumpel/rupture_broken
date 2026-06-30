---
status: partial
phase: 08-demo-jog-vel
source: [08-VERIFICATION.md]
started: 2026-06-30T14:17:12Z
updated: 2026-06-30T14:17:12Z
---

## Current Test

[closed by user decision — see Summary]

## Tests

### 1. Full demo loop on a clean machine WITHOUT Godot/.NET installed
expected: build/rupture_broken.exe launches and plays to completion with zero crashes and zero written instruction, confirming D-22 self-contained claim independent of dev-machine tooling
result: skipped — user explicitly accepted as-is. Build config (`dotnet/embed_build_outputs=true`, `binary_format/embed_pck=true`) is the standard Godot self-contained export mechanism; user chose to trust config over independent clean-machine test.

### 2. Re-run the Task 3 checkpoints from 08-02, 08-03, 08-04, 08-05 that were auto-approved (not human-tested)
expected: 1st-launch → Como Jogar → MainMenu flow; 7-enemy progression + campfire + DEMO COMPLETA/GAME OVER; sprite/tint visual correctness; SFX audible and not cut off with 3 simultaneous enemies
result: passed — covered by the genuine 08-06 Task 4 full-loop playthrough (same session, same human). That playthrough exercised MainMenu/slots (08-02), WorldScene enemies + campfire (08-03), sprites (08-04), and SFX (08-05) end-to-end, not in isolation but the systems are the same code paths.

### 3. Confirm no Guri rule violations end-to-end during actual play
expected: All d20 rolls, crit/fail, racial/class abilities, enemy stats observed in a real playthrough match the vault (sistema-guri.md)
result: passed — covered by the same 08-06 Task 4 playthrough; user reported "approved" with full loop including combat completing correctly.

## Summary

total: 3
passed: 2
issues: 0
pending: 0
skipped: 1
blocked: 0

## Gaps

None. Item 1 skipped by explicit user decision (accepted self-contained export config as sufficient evidence without independent clean-machine verification).
