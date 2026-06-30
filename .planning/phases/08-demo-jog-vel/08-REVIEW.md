---
phase: 08-demo-jog-vel
reviewed: 2026-06-30T00:00:00Z
depth: standard
files_reviewed: 28
files_reviewed_list:
  - Assets/Audio/attack.wav.import
  - Assets/Audio/enemy_death.wav.import
  - Assets/Audio/heal.wav.import
  - Assets/Audio/hit.wav.import
  - Assets/Audio/miss.wav.import
  - Assets/Sprites/campfire.png.import
  - Assets/Sprites/enemy.png.import
  - Assets/Sprites/player.png.import
  - Assets/Tiles/iso_floor.png.import
  - Assets/Tiles/iso_wall.png.import
  - Resources/IsoTileSet.tres
  - Scenes/Bootstrap.tscn
  - Scenes/HowToPlay.tscn
  - Scenes/MainMenu.tscn
  - Scenes/SaveSlotScreen.tscn
  - Scenes/WorldScene.tscn
  - Scripts/Character/PlayerController.cs
  - Scripts/Combat/EnemyController.cs
  - Scripts/Systems/AudioManager.cs
  - Scripts/Systems/GameState.cs
  - Scripts/Systems/SaveData.cs
  - Scripts/Systems/SaveManager.cs
  - Scripts/Systems/SaveSerializer.cs
  - Scripts/UI/Bootstrap.cs
  - Scripts/UI/CharacterCreationUI.cs
  - Scripts/UI/DemoCompletePopup.cs
  - Scripts/UI/GameOverPopup.cs
  - Scripts/UI/HowToPlayScreen.cs
  - Scripts/UI/MainMenuUI.cs
  - Scripts/UI/SaveSlotScreen.cs
  - Scripts/World/CampfireInteraction.cs
  - Scripts/World/CombatScene.cs
  - Scripts/World/WorldScene.cs
  - Tests/RuptureBroken.Tests.csproj
  - Tests/Systems/GameStateSlotTests.cs
  - Tests/Systems/SaveSerializerTests.cs
  - project.godot
  - export_presets.cfg
findings:
  critical: 0
  warning: 3
  info: 4
  total: 7
status: issues_found
---

# Phase 8: Code Review Report

**Reviewed:** 2026-06-30
**Depth:** standard
**Files Reviewed:** 37 (28 distinct content files; several `.import` files are boilerplate metadata)
**Status:** issues_found

## Summary

Reviewed the Phase 8 "Demo Jogável" deliverables: the multi-slot save system (`SaveData`/`SaveSerializer`/`SaveManager`), the MainMenu → HowToPlay → SaveSlotScreen → CharacterCreation → WorldScene → CombatScene UI/scene flow, the 7-enemy WorldScene progression with campfire rest, the `AudioManager` SFX pool, sprite/tile import configs, and `export_presets.cfg`. No GDScript files are present (project is C#), so the `godot-best-practices` skill (GDScript-only) was used only as a general reference for signal/lifecycle conventions, not as a strict rule set.

Overall the code is clean, well-commented (in pt-BR matching project convention), and consistently applies defensive patterns (`IsInstanceValid`, `GetNodeOrNull`, deferred scene transitions to avoid mid-physics-callback issues). No critical security or correctness issues were found beyond what the accepted threat models (T-08-14/15/16) already cover. The issues below are robustness gaps around file I/O error handling and minor null-safety inconsistencies that are worth fixing before considering the save system fully hardened, plus a couple of code-quality nits.

## Warnings

### WR-01: `FileAccess.Open` failures are not checked before use — crash risk on I/O error

**File:** `Scripts/Systems/SaveManager.cs:26, 40, 52, 59`
**Issue:** In Godot C#, `FileAccess.Open(path, mode)` returns `null` on failure (e.g. disk full, permission denied, file locked by another process, antivirus interference, path too long) rather than throwing. All four call sites assign the result directly to a `using var f` and immediately call a member on it (`f.StoreString(...)` or `f.GetAsText()`), which will throw an unhandled `NullReferenceException` if `Open` fails. This is most likely to bite in `Save()` (line 26) — e.g. if `user://` is on a full or read-only volume, a player's combat victory/rest/character-creation save attempt would crash the game instead of degrading gracefully. The save system's own docstring promises resilience to corrupted JSON (T-08-02) but not to I/O failures, leaving an inconsistent reliability story.
**Fix:**
```csharp
public static void Save(int slot, SaveData data)
{
    SaveSerializer.ValidateSlot(slot);
    using var f = FileAccess.Open(string.Format(SlotPath, slot), FileAccess.ModeFlags.Write);
    if (f is null)
    {
        GD.PrintErr($"SaveManager.Save: falha ao abrir slot {slot} para escrita ({FileAccess.GetOpenError()}).");
        return; // ou lançar uma exceção dedicada que a UI possa capturar e exibir
    }
    f.StoreString(SaveSerializer.Serialize(data));
}
```
Apply the same `if (f is null) { ... return ...; }` guard to `Load()`, `FirstLaunchSeen()`, and `MarkFirstLaunchSeen()`.

### WR-02: `AudioManager.Play` never validates the loaded stream — silent failure with no diagnostics

**File:** `Scripts/Systems/AudioManager.cs:58`
**Issue:** `player.Stream = GD.Load<AudioStream>(_queue.Dequeue());` — `GD.Load<T>` returns `null` if the resource path is wrong or the file fails to import (no exception). Setting `Stream = null` and calling `Play()` is harmless at runtime (no crash), but a missing/renamed SFX file (e.g. typo in one of the `res://Assets/Audio/*.wav` paths used in `CombatScene.cs`) will fail completely silently — no sound, no log — making this class of bug very hard to catch during QA before the Windows export ships.
**Fix:**
```csharp
var stream = GD.Load<AudioStream>(path);
if (stream is null)
{
    GD.PrintErr($"AudioManager.Play: falha ao carregar '{path}'.");
    continue;
}
player.Stream = stream;
player.Play();
```
Optionally cache loaded `AudioStream`s in a `Dictionary<string, AudioStream>` to avoid re-loading the same clip from disk every time it plays.

### WR-03: `EnemyController.Tier` setter runs before `_Ready`, but `OnAggroAreaBodyEntered` connection happens only via the editor — Duplicate()'d enemies in `CombatScene` get scripted, not signal-table, but `_combatStarted` re-entrancy guard could race in `_Ready` ordering

**File:** `Scripts/World/CombatScene.cs:73-86`, `Scripts/Combat/EnemyController.cs:14-18`
**Issue:** `CombatScene._Ready()` duplicates `template` for enemies 1 and 2 via `(EnemyController)template.Duplicate()`, then sets `ec.Tier` **before** calling `AddChild(ec)` so that `_Ready()` reads the correct tier (per the code comment). This is correct for `Tier`/`Data`, but `Node.Duplicate()` also duplicates the `AggroArea`'s connected signals from the template node *if* `OnAggroAreaBodyEntered` was wired via the editor on the template — in `CombatScene` there is no aggro mechanic (combat already started), so this is currently inert, but it is a latent footgun: if `EnemyController` is ever reused inside `CombatScene` for any aggro-driven behavior, the duplicated nodes' signal connections would silently carry over assumptions from `WorldScene`. Not a present bug, but worth a comment for future maintainers since the duplication pattern is non-obvious.
**Fix:** Add a one-line comment near the `Duplicate()` call clarifying that `AggroArea`/`CombatTriggered` signals are not relevant inside `CombatScene` (combat is already active), so future reuse of `EnemyController` for other scenes doesn't assume aggro semantics survive duplication unexamined.

## Info

### IN-01: Nullable `Button?`/`LineEdit?` fields dereferenced without null checks in `_Ready`

**File:** `Scripts/UI/CharacterCreationUI.cs:92-93, 96`
**Issue:** `_btnProximo`, `_btnVoltar`, and `_nameEdit` are declared as nullable (`Button?`, `LineEdit?`) and assigned via `??= GetNode<...>(...)` / `GetNode<...>(...)`, but are then dereferenced directly (`_btnProximo.Pressed += ...`) without a null check, unlike the rest of the file which consistently guards every other nullable field access (e.g. lines 216, 223, 227, 339, 342, 345, 440). `GetNode<T>` throws if the path is wrong, so this is not reachable in practice, but it is inconsistent with the file's own defensive style and would trip a nullable-reference-type compiler warning.
**Fix:** Either declare these three fields non-nullable (since they are always required, unlike the optional step-specific nodes) or add the same `if (_btnProximo != null)` guard used elsewhere for consistency.

### IN-02: `SaveManager.MarkFirstLaunchSeen` writes a hand-built JSON literal instead of using `SaveSerializer`/`JsonSerializer`

**File:** `Scripts/Systems/SaveManager.cs:60`
**Issue:** `f.StoreString("{\"seen\":true}");` hardcodes a JSON string rather than serializing a typed object. `FirstLaunchSeen()` (line 53) then checks for the raw substring `"true"` rather than parsing JSON, so the round-trip is fragile to any future format change and inconsistent with how saves are handled elsewhere in this same file (JSON via `SaveSerializer`).
**Fix:** Either drop the JSON pretense and just write a sentinel string (`"1"`), or introduce a tiny typed DTO and reuse `JsonSerializer` for consistency with the rest of the file.

### IN-03: Magic literal `"EnemyChefe"` duplicated across files for boss-detection

**File:** `Scripts/World/CombatScene.cs:209`, `Scripts/World/WorldScene.cs:44`
**Issue:** The string `"EnemyChefe"` is used both as a hardcoded node name in `WorldScene.tscn`'s `EnemyNodeNames` array and as a magic-string comparison in `CombatScene.OnCombatEnded` to detect the boss fight (`GameState.Instance.PendingEnemyId == "EnemyChefe"`). A future rename of the boss node in the scene (without updating both spots) silently breaks the "Demo Completa" trigger with no compiler error. The code comment even flags this risk ("Pitfall 6: comparar node name exato").
**Fix:** Extract a shared constant, e.g. `public const string BossNodeName = "EnemyChefe";` in `EnemyController` or a small `EnemyNodeNames` static class, and reference it from both `WorldScene.EnemyNodeNames` and `CombatScene.OnCombatEnded` instead of repeating the literal.

### IN-04: `SaveSerializer.Deserialize` returns `null` on `ArgumentNullException` but `JsonSerializer.Deserialize<SaveData>` can also return `null` for the JSON literal `"null"` without throwing

**File:** `Scripts/Systems/SaveSerializer.cs:23-40`
**Issue:** A corrupted/truncated save file containing exactly the text `null` (4 bytes) would pass the `IsNullOrWhiteSpace` guard, parse successfully as valid JSON (`JsonSerializer.Deserialize<SaveData>("null")` returns `null` without throwing `JsonException`), and the method would correctly return `null` to the caller — so behavior here is actually correct. Documenting this as Info rather than a bug: the existing test suite (`SaveSerializerTests`) does not have a case for the literal `"null"` input, which is a plausible real-world corruption scenario (e.g. a crash during `StoreString` truncating to a partial write). Worth a regression test given this is a save-corruption-resilience surface (T-08-02).
**Fix:** Add a test case:
```csharp
[Fact]
public void Deserialize_NullLiteral_ReturnsNull()
{
    var result = SaveSerializer.Deserialize("null");
    Assert.Null(result);
}
```

---

_Reviewed: 2026-06-30_
_Reviewer: Claude (gsd-code-reviewer)_
_Depth: standard_
