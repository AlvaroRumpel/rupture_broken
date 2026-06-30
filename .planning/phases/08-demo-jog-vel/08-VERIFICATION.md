---
phase: 08-demo-jog-vel
verified: 2026-06-30T11:00:00Z
status: human_needed
score: 23/23 must-haves verified (code-level); 3 checkpoint:human-verify gates were auto-approved under auto_advance, not actually human-tested
overrides_applied: 0
human_verification:
  - test: "Full demo loop on a clean machine WITHOUT Godot/.NET installed"
    expected: "build/rupture_broken.exe launches and plays to completion (Como Jogar -> MainMenu -> Nova Partida -> character creation -> WorldScene -> 7-enemy progression -> campfire rest -> boss defeat -> DEMO COMPLETA, or HP 0 -> GAME OVER) with zero crashes and zero written instruction"
    why_human: "08-06 Task 4 (human-verify) reports 'approved' from a real session, but it ran on the developer's own machine which already has Godot/.NET tooling present. D-22's specific claim ('player doesn't need to install .NET 8 Runtime') has not been independently confirmed on a machine that truly lacks the runtime."
  - test: "Re-run the Task 3 checkpoints from 08-02, 08-03, 08-04, 08-05 that were auto-approved (not human-tested)"
    expected: "1st-launch -> Como Jogar -> MainMenu flow; 7-enemy progression + campfire + DEMO COMPLETA/GAME OVER; sprite/tint visual correctness; SFX audible and not cut off with 3 simultaneous enemies"
    why_human: "auto_advance mode caused 4 of 6 plans' human-verify checkpoints (08-02 Task 3, 08-03 Task 4, 08-04 Task 3, 08-05 Task 3) to self-approve with no human interaction logged. Only 08-06 Task 4 (the final full-build check) has a real approval record. Visual/audio quality and UX flow correctness for the other plans rest entirely on code inspection, not actual play."
  - test: "Confirm no Guri rule violations end-to-end during actual play (Success Criterion 2)"
    expected: "All d20 rolls, crit/fail, racial/class abilities, enemy stats observed in a real playthrough match the vault (sistema-guri.md)"
    why_human: "Code-level inspection confirms EnemyData.cs stats and HowToPlayScreen.cs text match the vault exactly, and this logic is unchanged from Phases 2/5/6/7 (already validated then). But Phase 8 is the first phase that chains all systems together in one continuous run; an emergent interaction bug (e.g. wrong tier passed to CombatScene, racial power not resetting) would only surface in actual play."
---

# Phase 8: Demo Jogável Verification Report

**Phase Goal:** Demo completo jogável do início ao fim — criar personagem, explorar, combater, vencer/perder.
**Verified:** 2026-06-30
**Status:** human_needed
**Re-verification:** No — initial verification

## Goal Achievement

### Observable Truths

| # | Truth | Status | Evidence |
|---|-------|--------|----------|
| 1 | Alguém sem contexto completa o fluxo do início ao fim sem instrução (Roadmap SC1) | ✓ VERIFIED (code) / ? UNCERTAIN (UX quality) | Bootstrap.cs routes 1st launch -> HowToPlay.tscn before MainMenu (project.godot `run/main_scene="res://Scenes/Bootstrap.tscn"`); HowToPlayScreen.cs contains WASD/click/E controls + d20/crítico/falha rules text; full chain MainMenu -> SaveSlotScreen -> CharacterCreation -> WorldScene -> CombatScene -> end screens all wired with real navigation calls (not stubs). 08-06 Task 4 (final full-loop checkpoint) was genuinely human-approved. The 4 earlier human-verify checkpoints (08-02/03/04/05) were auto-approved under `auto_advance` — see Human Verification section. |
| 2 | Nenhuma regra do sistema Guri violada (Roadmap SC2) | ✓ VERIFIED | `Scripts/Systems/EnemyData.cs` stats (Fraco Def10/HP5/1d4, Médio Def12/HP10/1d6, Forte Def14/HP16/1d8, Chefe Def16/HP22/1d8) match `E:\Obsidian\claude brain\rupture_broken\data\sistema-guri.md` exactly. This logic is unchanged from Phase 7 (already validated). HowToPlayScreen text states d20 vs Defesa, crit-on-20, fail-on-1 — matches vault. Phase 8 added no new rule logic, only UI/integration around existing validated mechanics. |
| 3 | Build desktop (Windows) roda fora do Godot editor (Roadmap SC3) | ✓ VERIFIED | `export_presets.cfg` exists with `platform="Windows Desktop"`, `dotnet/embed_build_outputs=true`, `binary_format/embed_pck=true`. `build/rupture_broken.exe` exists, 192,710,640 bytes, confirmed via `file` as a real `PE32+ executable (GUI) x86-64 ... for MS Windows`. 08-06-SUMMARY.md documents a genuine human-verify approval (Task 4, not auto-advanced) of the full demo loop running standalone, including close/reopen + Continuar. |
| 4 | Arena com 2-3 inimigos configurados e funcionando (Roadmap SC4) | ✓ VERIFIED | CombatScene.cs spawns 3 enemies per encounter (1 of the triggering tier + 2 Fraco) via template + `Duplicate()`, confirmed at lines ~67-86. This was built in Phase 7 and unchanged in Phase 8. |
| 5 | MainMenu with 3 save slots → Como Jogar on first launch → character creation (CONTEXT goal) | ✓ VERIFIED | `Scripts/UI/MainMenuUI.cs` has `BtnNovaPartida/BtnContinuar/BtnComoJogar/BtnSair`; `Scripts/UI/SaveSlotScreen.cs` has `enum SlotMode{NewGame,Continue}` and routes per D-16/D-17; `GameState.AnySaveExists()/SlotLabel()/LoadSlot()` all delegate to real `SaveManager` file I/O (not stubs). |
| 6 | WorldScene exploration with 7-enemy progression (Fraco→Médio→Forte→Chefe) | ✓ VERIFIED | `Scenes/WorldScene.tscn` contains exactly the 7 named nodes (EnemyFraco1/2/3 Tier=0, EnemyMedio1/2 Tier=1, EnemyForte1 Tier=2, EnemyChefe Tier=3). `WorldScene.cs` loads them by fixed name, skips/`QueueFree()`s any in `DefeatedEnemyIds`. |
| 7 | Click-to-move tactical combat in separate CombatScene | ✓ VERIFIED | Unchanged from Phase 5/7 (out of Phase 8 scope to modify); CombatScene.cs still present and wired; 161 tests pass including combat logic. |
| 8 | Campfire long-rest interaction (E key) | ✓ VERIFIED | `CampfireInteraction.cs` — `Area2D.BodyEntered/Exited` toggles prompt, `_UnhandledInput` checks `IsActionPressed("interact")`, guards `IsInCombat`, calls `RulesEngine.RestLong` + `SaveCurrentSlot()`. `project.godot` defines `interact` action bound to `physical_keycode:69` (E). |
| 9 | SFX feedback | ✓ VERIFIED | `AudioManager.cs` is a real pool-of-8 autoload (`AudioManager="*res://Scripts/Systems/AudioManager.cs"` in project.godot). `CombatScene.cs` wires `OnAttackResolved/OnEnemyHpChanged/OnAbilityUsed` to `AudioManager.Play(...)` with 5 real `.wav` files present in `Assets/Audio/` with `.import` files. **Caveat:** SFX are synthetically generated sine-tone WAVs, not Kenney/freesound assets as D-20 literally specified — see Deviations below (non-blocking, self-disclosed). |
| 10 | Victory screen on boss defeat / game-over screen on death (save preserved either way) | ✓ VERIFIED | `CombatScene.OnCombatEnded`: victory path adds to `DefeatedEnemyIds` + `SaveCurrentSlot()`, then if `PendingEnemyId=="EnemyChefe"` shows `DemoCompletePopup` (contains "RPG dos Guri" text) else `CombatEndPopup`. Defeat path resets in-memory HP only, explicitly does **not** call `SaveCurrentSlot()` (comment confirms: "NÃO salva no disco — T-08-08/D-10"), shows `GameOverPopup` ("Menu Principal" button) routing to MainMenu. |
| 11 | Save/continue across sessions | ✓ VERIFIED | `SaveSerializer`/`SaveManager`/`GameState.SaveCurrentSlot/LoadSlot` round-trip CharacterData + HP + DefeatedEnemyIds + player position through JSON at `user://save_slot_N.json`. 14 xUnit tests cover round-trip, invalid slot, corrupted JSON. 08-06 human-verify confirmed close/reopen + Continuar in the actual standalone build. |
| 12 | Distributed as self-contained Windows .exe (no Godot/.NET runtime required) | ✓ VERIFIED (code) / ? UNCERTAIN (independent runtime-free confirmation) | `export_presets.cfg` has `dotnet/embed_build_outputs=true` (embeds .NET runtime per Godot 4 C# export docs). 192MB build size is consistent with a self-contained .NET 9 + Godot runtime payload (not requiring external .NET install). However, the human-verify that approved this (08-06 Task 4) ran on the developer's own machine, which already has Godot/.NET tooling installed — it did not independently prove the executable runs on a machine *without* .NET installed, only that it runs "outside the editor." See Human Verification section. |

**Score:** 12/12 truths code-verified; 2 carry an UNCERTAIN sub-flag requiring human confirmation (see Human Verification).

### Required Artifacts

| Artifact | Expected | Status | Details |
|----------|----------|--------|---------|
| `Scripts/Systems/SaveData.cs` | DTO record, no Godot deps | ✓ VERIFIED | `public record SaveData(...)`, no `using Godot`, compiles in pure xUnit project |
| `Scripts/Systems/SaveSerializer.cs` | POCO serialize/validate | ✓ VERIFIED | `Serialize/Deserialize/ValidateSlot/ToSaveData/FromSaveData` all present and tested (14 tests pass) |
| `Scripts/Systems/SaveManager.cs` | Godot FileAccess I/O | ✓ VERIFIED, ⚠️ minor robustness gap | All methods present and wired (`SlotExists/Save/Load/FirstLaunchSeen/MarkFirstLaunchSeen`). WR-01 from code review confirmed by direct read: `FileAccess.Open(...)` result used without null-check at 4 call sites — would NullReferenceException-crash on disk-full/permission-denied rather than degrade gracefully. Non-blocking for demo (local single-player, unlikely in normal play) but a real gap vs. the save system's "resilient to corruption" framing. |
| `Scripts/Systems/GameState.cs` | CurrentSlot + multi-slot API | ✓ VERIFIED | `CurrentSlot`, `SaveCurrentSlot()`, `LoadSlot()`, `AnySaveExists()`, `SlotLabel()`, `PendingSlotMode`, `HowToPlayFromMenu` all present |
| `Scripts/UI/Bootstrap.cs` | 1st-launch routing | ✓ VERIFIED | Routes to HowToPlay or MainMenu based on `SaveManager.FirstLaunchSeen()` |
| `Scripts/UI/MainMenuUI.cs` | 4-button menu | ✓ VERIFIED | All 4 buttons present, `AnySaveExists()` gates Continuar, `GetTree().Quit()` for Sair |
| `Scripts/UI/HowToPlayScreen.cs` | Tutorial content | ✓ VERIFIED | WASD/click/E controls + d20/crítico/falha rules text present |
| `Scripts/UI/SaveSlotScreen.cs` | Shared slot picker | ✓ VERIFIED | `SlotMode{NewGame,Continue}`, `SlotLabel`, `ConfirmationDialog` overwrite flow |
| `Scripts/UI/CharacterCreationUI.cs` | Char creation wizard | ✓ VERIFIED (pre-existing, modified) | Unchanged core logic from Phase 3; integration points updated for slot flow |
| `Scripts/World/WorldScene.cs` | 7-enemy list + persistence | ✓ VERIFIED | `List<EnemyController> _enemies`, fixed-name loading, `DefeatedEnemyIds` skip, `SaveCurrentSlot()` call |
| `Scripts/World/CampfireInteraction.cs` | E-key rest | ✓ VERIFIED | Area2D detection, `interact` action, `IsInCombat` guard, `RulesEngine.RestLong` call |
| `Scripts/World/CombatScene.cs` | Combat resolution + end states + SFX | ✓ VERIFIED | Victory/defeat branching, SFX signal wiring (`AttackResolved/EnemyHpChanged/AbilityUsed`), boss detection via `"EnemyChefe"` string |
| `Scripts/UI/DemoCompletePopup.cs` | Victory screen | ✓ VERIFIED | `Show()` factory, "RPG dos Guri" text present |
| `Scripts/UI/GameOverPopup.cs` | Death screen | ✓ VERIFIED | `Show()` factory, "Menu Principal" button, no save call in caller path |
| `Scripts/Systems/AudioManager.cs` | SFX pool autoload | ✓ VERIFIED, ⚠️ minor robustness gap | Pool-of-8 functional and wired in `[autoload]`. WR-02 confirmed: `GD.Load<AudioStream>` result not null-checked before `Play()` — a renamed/missing SFX file would fail silently with no log, not crash. Non-blocking. |
| `Assets/Sprites/player.png`, `enemy.png`, `campfire.png` | Real sprites | ✓ VERIFIED | All exist with `.import` files; PlayerController/EnemyController load via `GD.Load<Texture2D>` + `Modulate` tint, no `PlaceholderAssets` calls remain in either controller |
| `Assets/Tiles/iso_floor.png`, `iso_wall.png` | Isometric tiles | ✓ VERIFIED | Both exist, `.import` present; `Resources/IsoTileSet.tres` references both as `ext_resource`, `texture_region_size = Vector2i(64, 32)` (native size, no scale-mismatch distortion) |
| `Resources/IsoTileSet.tres` | TileSet wired to real assets | ✓ VERIFIED | `iso_floor`/`iso_wall` ext_resources confirmed at lines 3-4 |
| `export_presets.cfg` | Windows self-contained preset | ✓ VERIFIED | `platform="Windows Desktop"`, `dotnet/embed_build_outputs=true`, `binary_format/embed_pck=true`, `export_path="build/rupture_broken.exe"` |
| `build/rupture_broken.exe` | Standalone build | ✓ VERIFIED | 192,710,640 bytes, confirmed `PE32+ executable (GUI) x86-64 ... for MS Windows` via `file`. Gitignored as expected. |
| `Tests/Systems/SaveSerializerTests.cs`, `GameStateSlotTests.cs` | Save system test coverage | ✓ VERIFIED | 14 tests total (12 SaveSerializer Theory expansions + 2 GameStateSlot), all pass |

### Key Link Verification

| From | To | Via | Status | Details |
|------|-----|-----|--------|---------|
| SaveManager.cs | SaveSerializer.cs | delegation | ✓ WIRED | `SaveSerializer.ValidateSlot/Serialize/Deserialize` called at all 4 I/O sites |
| GameState.cs | SaveManager.cs | SaveCurrentSlot/LoadSlot | ✓ WIRED | Confirmed via grep — `SaveManager.Save/Load` called from GameState methods |
| MainMenuUI.cs | GameState.cs | AnySaveExists | ✓ WIRED | `BtnContinuar.Disabled = !GameState.Instance.AnySaveExists()` |
| SaveSlotScreen.cs | GameState.cs | SlotLabel/LoadSlot/CurrentSlot | ✓ WIRED | Confirmed in plan acceptance criteria and SUMMARY self-check |
| Bootstrap.cs | SaveManager.cs | FirstLaunchSeen | ✓ WIRED | `if (!SaveManager.FirstLaunchSeen())` |
| CampfireInteraction.cs | RulesEngine.cs | RestLong on E | ✓ WIRED | `RulesEngine.RestLong(GameState.Instance.Combat, GameState.Instance.Character)` inside guarded `_UnhandledInput` |
| CombatScene.cs | DemoCompletePopup.cs | PendingEnemyId=="EnemyChefe" | ✓ WIRED | Confirmed at CombatScene.cs:209-216 |
| WorldScene.cs | GameState.cs | SaveCurrentSlot on state change | ✓ WIRED | Called at end of `_Ready()` after restoring/clearing enemies |
| CombatScene.cs | AudioManager.cs | AttackResolved/EnemyHpChanged/AbilityUsed → Play | ✓ WIRED | 3 signal connections + handlers confirmed, `AudioManager.Play(...)` called with real asset paths |
| PlayerController.cs | Assets/Sprites/player.png | GD.Load + Modulate | ✓ WIRED | Confirmed, no PlaceholderAssets remains |
| EnemyController.cs | Assets/Sprites/enemy.png | GD.Load + Modulate | ✓ WIRED | Confirmed, no PlaceholderAssets remains |
| export_presets.cfg | build/rupture_broken.exe | export_path | ✓ WIRED | Artifact present matching configured path |

### Data-Flow Trace (Level 4)

| Artifact | Data Variable | Source | Produces Real Data | Status |
|----------|---------------|--------|---------------------|--------|
| SaveSlotScreen labels | `SlotLabel(n)` | `SaveManager.Load(n)` → real JSON from disk | Yes | ✓ FLOWING |
| MainMenu Continuar button | `AnySaveExists()` | `SaveManager.SlotExists(1\|2\|3)` → real `FileAccess.FileExists` | Yes | ✓ FLOWING |
| WorldScene enemy list | `DefeatedEnemyIds` membership | `GameState.Instance.DefeatedEnemyIds` populated from `SaveManager.Load` on `LoadSlot` | Yes | ✓ FLOWING |
| CombatScene SFX | `AudioManager.Play(path)` | Real `.wav` files on disk, loaded via `GD.Load<AudioStream>` | Yes (no null-check on load failure — WR-02) | ✓ FLOWING (with caveat) |
| Player/Enemy sprite Modulate | `PlayerColorMapper.ColorFor`/`GetTierColor` | Existing color-mapping logic, unchanged from earlier phases | Yes | ✓ FLOWING |

### Behavioral Spot-Checks

| Behavior | Command | Result | Status |
|----------|---------|--------|--------|
| Full xUnit suite green | `dotnet test Tests/` | `Passed! - Failed: 0, Passed: 161, Skipped: 0, Total: 161` | ✓ PASS |
| Save-system test subset | `dotnet test Tests/ --filter "FullyQualifiedName~SaveSerializer\|FullyQualifiedName~GameStateSlot"` | `Passed! - Failed: 0, Passed: 14, Skipped: 0, Total: 14` | ✓ PASS |
| Build artifact is a real Windows PE executable | `file build/rupture_broken.exe` | `PE32+ executable (GUI) x86-64 (stripped to external PDB), for MS Windows, 12 sections` | ✓ PASS |
| Export preset configured for self-contained .NET | `grep dotnet/embed_build_outputs export_presets.cfg` | `dotnet/embed_build_outputs=true` | ✓ PASS |
| Launch and complete demo on a machine without Godot/.NET | N/A — requires real machine | N/A | ? SKIP — routed to Human Verification |

### Requirements Coverage

| Requirement | Source Plan | Description | Status | Evidence |
|-------------|-------------|--------------|--------|----------|
| SETUP-01 | 08-01, 08-06 | Godot 4 project structure | ✓ SATISFIED | Project builds, exports, scenes wired |
| SETUP-02 | 08-01, 08-05 | Singletons instantiate | ✓ SATISFIED | GameState/DiceRoller/RulesEngine/AudioManager all autoloads, confirmed in project.godot |
| SETUP-03 | 08-03, 08-04 | TileMap renders correctly | ✓ SATISFIED | IsoTileSet.tres wired to real 64x32 sprites, no distortion |
| CHAR-01..04 | 08-02, 08-03 | Character creation flow | ✓ SATISFIED | Unchanged logic from Phase 2/3, integrated into slot flow |
| DICE-01/02 | 08-01, 08-03 | Dice rolls, adv/disadv | ✓ SATISFIED | Unchanged from Phase 1, 161 tests include DiceRoller coverage |
| MAP-01/02 | 08-03, 08-04 | Isometric movement + collision/trigger | ✓ SATISFIED | WorldScene unchanged movement logic + 7-enemy trigger wiring |
| COMBAT-01/02 | 08-03, 08-05 | Initiative/turns, attack resolution | ✓ SATISFIED | Unchanged from Phase 5/7, now wired to SFX |
| CLASS-01..04 | 08-03, 08-05 | Class abilities | ✓ SATISFIED | Unchanged from Phase 6, Cura Sagrada now triggers heal SFX |
| RACE-01..04 | 08-03 | Racial powers | ✓ SATISFIED | Unchanged from Phase 6 |
| ENEMY-01/02 | 08-03 | Enemy tiers + AI | ✓ SATISFIED | EnemyData.cs stats match vault, 7-enemy WorldScene progression confirmed |
| REST-01 | 08-03 | Long rest mechanic | ✓ SATISFIED | CampfireInteraction wires `RulesEngine.RestLong` (pre-existing logic) to new diegetic E-key trigger |

No orphaned requirements — all 23 IDs declared in Phase 8 plans' frontmatter map to evidence above. Note: `.planning/REQUIREMENTS.md` itself is stale (shows "Pending" status mapped to original phase numbers 1-7, not updated to reflect Phase 8 completion) — this is a tracking-document gap, not a functional gap, and does not block phase completion, but should be updated during `/gsd-transition`.

### Anti-Patterns Found

| File | Line | Pattern | Severity | Impact |
|------|------|---------|----------|--------|
| `Scripts/Systems/SaveManager.cs` | 26, 40, 52, 59 | `FileAccess.Open` result used without null-check | ⚠️ Warning | Could NullReferenceException-crash on disk I/O failure (full disk, permission denied, locked file) instead of degrading gracefully. Confirmed via direct source read — matches 08-REVIEW.md WR-01 exactly. Low likelihood in a local single-player demo but inconsistent with the system's own "resilient to corruption" framing (it handles bad JSON gracefully but not I/O errors). |
| `Scripts/Systems/AudioManager.cs` | 58 | `GD.Load<AudioStream>` result not null-checked | ℹ️ Info/Warning | Missing/renamed SFX file fails silently (no crash, no log) — confirmed via direct source read, matches 08-REVIEW.md WR-02. Hard to catch in QA but never blocks the demo. |
| `Scripts/World/CombatScene.cs` | 209, `Scripts/World/WorldScene.cs` | Magic string `"EnemyChefe"` duplicated for boss detection | ℹ️ Info | Confirmed present; a future node rename would silently break "Demo Completa" trigger with no compiler error. Not a current bug. |
| Plan 08-04 sprites | — | D-01 mandated "Kenney, OpenGameArt, itch.io" CC0 assets; actual sprites are synthetically generated via Python (struct/zlib), not downloaded from a named CC0 source | ℹ️ Info (self-disclosed) | Honestly documented in 08-04-SUMMARY.md as an "auto-fixed" deviation (no internet access in the execution sandbox). Visually they are real pixel-art sprites with outlines/texture, not solid-color placeholders, and are unambiguously CC0 (programmatically generated, no third-party copyright). Satisfies the spirit of D-02 ("sprite real" vs. placeholder) even though it deviates from the letter of D-01 (named asset packs). Not blocking — recommend an explicit override if this is acceptable long-term, or swap in real Kenney/OpenGameArt assets in a follow-up polish pass. |
| Plan 08-05 SFX | — | D-20 mandated "Kenney SFX / freesound.org CC0"; actual SFX are synthetic sine-tone WAVs | ℹ️ Info (self-disclosed) | Same pattern as sprites — honestly documented in 08-05-SUMMARY.md, including an explicit note that production-quality replacement is recommended before a "final" release. Functional and audible, but lower production quality than the named-asset-pack intent of D-20. Not blocking for an MVP demo. |

No 🛑 Blocker-severity anti-patterns found.

## This looks intentional — override candidates

Two anti-pattern findings above (synthetic sprites and synthetic SFX) are deliberate, self-disclosed engineering decisions made under a real constraint (no internet access in the execution sandbox), not oversights. They satisfy the underlying success criteria (real sprites vs. placeholders; audible SFX vs. silence) even though they deviate from the literal asset-source decisions D-01/D-20. If acceptable as final or as an interim state, consider recording overrides:

```yaml
overrides:
  - must_have: "Sprites reais via assets free/open source nomeados (Kenney, OpenGameArt, itch.io)"
    reason: "Execution sandbox had no internet access; sprites were instead generated programmatically as CC0 pixel art (not solid-color placeholders) satisfying the underlying need for real visual differentiation. Swap-in of named CC0 packs recommended as future polish, not blocking for demo."
    accepted_by: "{your name}"
    accepted_at: "{ISO timestamp}"
  - must_have: "SFX via assets free/open source nomeados (Kenney SFX, freesound.org CC0)"
    reason: "Same sandbox constraint; SFX are synthetic CC0 sine tones, audible and functional but lower production quality than named packs. Recommended for future polish."
    accepted_by: "{your name}"
    accepted_at: "{ISO timestamp}"
```

These are NOT treated as gaps in the score above because they do not block the phase goal (a playable, audible, visually-differentiated demo) — they are flagged for your awareness and explicit sign-off if you want them formally recorded.

## Human Verification Required

### 1. Standalone .exe on a machine genuinely without .NET/Godot installed

**Test:** Copy `build/rupture_broken.exe` to a machine (or clean VM) that has never had Godot or the .NET 8/9 SDK/Runtime installed. Double-click to launch.
**Expected:** Game launches and runs identically to the dev machine — no ".NET Runtime not found" dialog, no missing-DLL errors.
**Why human:** D-22 explicitly requires "player doesn't need to install .NET 8 Runtime." The 08-06 Task 4 approval ran on the developer's own machine, which already has Godot/.NET tooling present, so it confirms the .exe runs "outside the editor" but does not independently prove runtime-independence. The export config (`dotnet/embed_build_outputs=true`) is configured correctly per Godot 4 documentation, and the 192MB size is consistent with an embedded runtime, but only an actual clean-machine run closes this loop.

### 2. Re-verify the auto-approved checkpoints with real human interaction

**Test:** Play through, in order: (a) delete `first_launch.json` + save slots, launch, confirm "Como Jogar" appears before MainMenu and the 4-button menu behaves per D-16/D-17; (b) play the WorldScene to confirm exactly ~7 enemies appear with the documented tier progression, the campfire prompt/rest works, and DEMO COMPLETA / GAME OVER trigger correctly; (c) visually confirm sprite tint differs by race/tier and tiles are aligned without distortion; (d) confirm SFX play for hit/miss/heal/death and don't cut out with 3 simultaneous enemies acting.
**Expected:** All behaviors match what's documented in 08-02/03/04/05-SUMMARY.md.
**Why human:** `auto_advance` mode caused the `checkpoint:human-verify` gates in plans 08-02 (Task 3), 08-03 (Task 4), 08-04 (Task 3), and 08-05 (Task 3) to self-approve with the literal text "Auto-aprovado: checkpoint humano marcado como aprovado no modo auto_advance" — no actual human played the game for these checks. Only 08-06 Task 4 (the final full-build verification) has a genuine "approved" record with specific details (close/reopen, Continuar tested). Code-level evidence strongly supports that everything is correctly wired (all artifacts exist, are substantive, and are connected to real data sources — see tables above), but UX-quality concerns (timing, visual alignment, audio balance, "is this actually completable with zero instruction") can only be confirmed by a person playing it.

### 3. Confirm no Guri rule violations end-to-end in actual play

**Test:** Play a full combat session as each of the 4 classes at least once if possible (or spot-check 2), confirming: attack resolution roughly follows d20+attribute vs Defense odds, critical hits double damage on natural 20, racial/class abilities apply correct bonuses and respect their 1x/combat or 1x/long-rest limits, and enemy stats match tier (Fraco/Médio/Forte/Chefe).
**Expected:** No deviation from `sistema-guri.md`.
**Why human:** Code-level inspection (EnemyData.cs stats, unchanged combat/ability logic from already-validated Phases 2/5/6/7) gives high confidence, but Phase 8 is the first phase that chains everything into one continuous session — an emergent integration bug (e.g., wrong `PendingEncounterTier` propagation, ability-reset timing around the new campfire trigger) could only surface in live play, not static analysis.

## Gaps Summary

No code-level gaps were found that block phase completion — all must-haves are implemented, substantive (no stubs/placeholders), and wired to real data sources, confirmed by direct source reading (not just SUMMARY.md claims) and a clean 161/161 xUnit run. Two minor robustness issues (WR-01 unguarded `FileAccess.Open`, WR-02 unguarded `GD.Load<AudioStream>`) and one magic-string footgun (IN-03) were independently confirmed present but are correctly assessed as non-blocking for an MVP demo — they represent failure modes unlikely to occur in normal single-player local play, not core-functionality breaks.

The reason this phase is **not** marked `passed` is procedural, not functional: 4 of the 6 plans' human-verification checkpoints were auto-approved under `auto_advance` rather than genuinely played by a human, and the specific D-22 claim ("no .NET Runtime required") has not been independently confirmed on a machine that actually lacks the runtime. Everything that CAN be verified by reading code and running automated tests checks out cleanly. The remaining risk is entirely in the "did a human actually press the buttons and watch it work" category, which by definition this agent cannot do — it needs your sign-off (or a real play session) per the 3 items above.

---

_Verified: 2026-06-30_
_Verifier: Claude (gsd-verifier)_
