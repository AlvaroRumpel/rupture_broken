---
phase: 03-criacao-de-personagem-ui
reviewed: 2026-06-24T00:00:00Z
depth: deep
files_reviewed: 9
files_reviewed_list:
  - Scripts/Character/CharacterCreationFlow.cs
  - Scripts/UI/CharacterCreationUI.cs
  - Scripts/UI/UILayer.cs
  - Scripts/UI/MainMenuUI.cs
  - Scripts/Character/CharacterResource.cs
  - Scenes/CharacterCreation.tscn
  - Scenes/MainMenu.tscn
  - Tests/UI/CharacterCreationFlowTests.cs
  - Tests/Character/CharacterResourceRoundTripTests.cs
findings:
  critical: 1
  warning: 4
  info: 1
  total: 6
status: issues_found
---

# Phase 03: Code Review Report

**Reviewed:** 2026-06-24
**Depth:** deep (cross-file, call-chain, scene/script consistency)
**Files Reviewed:** 9
**Status:** issues_found

## Summary

The Phase 3 implementation is well-structured. The POCO/Godot split is clean, signal connections are properly typed, and the wizard navigation logic is correct. Cross-referencing with `project.godot` confirmed autoload order is safe (GameState → SceneManager → UILayer all load before any scene `_Ready()` fires).

One critical logic error was found in the attribute point-spending guard that allows budget overruns with multi-point deltas. Four warnings cover: a null-forgiving operator inconsistency that will crash if a node path is wrong, an incomplete resume display when step 4 is skipped, a missing HUD restore on the "Continuar" path, and a test that asserts a partial character state rather than the final 4-skill composition. One info item flags a misleading test class name.

---

## Critical Issues

### CR-01: `TryAdjustAttribute` can overspend the 5-point budget with deltas > 1

**File:** `Scripts/Character/CharacterCreationFlow.cs:90`

**Issue:** The points-remaining guard is `delta > 0 && PointsRemaining <= 0`. This only blocks spending when the budget is already at zero. It does not block partial overspend when `delta > PointsRemaining`. Example: `PointsRemaining = 1`, caller passes `delta = 2`; the guard evaluates as `2 > 0 && 1 <= 0` = `false`, so the full 2-point increment is applied from a 1-point budget. The attribute bounds check (`next > 3`) only catches overflow at the top cap, not budget overflow.

The UI today only passes ±1, so this is not user-triggerable at present. However, the public API accepts arbitrary deltas (used deliberately in tests, e.g., `TryAdjustAttribute(0, 3)`), and the method's own contract says it "rejects if delta positive without points remaining" — a claim that is only partially true.

**Fix:**
```csharp
public bool TryAdjustAttribute(int index, int delta)
{
    int next = _attrs[index] + delta;
    if (next < -1 || next > 3)
        return false;
    // Guard against partial overspend for any positive delta
    if (delta > 0 && delta > PointsRemaining)
        return false;
    _attrs[index] = next;
    return true;
}
```

---

## Warnings

### WR-01: Null-forgiving operator `!` on `_resumoText` in `ShowStep` is inconsistent and will crash on a node-path mismatch

**File:** `Scripts/UI/CharacterCreationUI.cs:236`

**Issue:** Every other nullable field in this class is accessed with `?.` (null-conditional). Line 236 is the sole exception:
```csharp
if (step == 6)
    _resumoText!.Text = BuildResumoText();
```
The `!` suppresses the nullable warning but does not add a null check. If the node path `"StepContainer/Step6/ResumoScroll/ResumoText"` ever drifts from the scene file (e.g., a rename in the editor), `GetNode` returns null silently in Godot 4 C# and the `!` dereference throws `NullReferenceException` at runtime when the player reaches step 6. This is especially fragile because the path is the deepest in the file (3 levels).

**Fix:**
```csharp
if (step == 6 && _resumoText != null)
    _resumoText.Text = BuildResumoText();
```

---

### WR-02: "Continuar → Entrar no Mundo" path leaves HUD hidden in WorldScene

**File:** `Scripts/UI/MainMenuUI.cs:79`

**Issue:** `OnEntrarMundo()` calls `SceneManager.Instance.GoTo("res://Scenes/WorldScene.tscn")` without first calling `UILayer.Instance.SetHudVisible(true)`. The new-game path in `CharacterCreationUI.OnConfirmar()` (line 464) correctly restores the HUD before transitioning, but the returning-player path via MainMenu does not. A player using "Continuar" will enter WorldScene with an invisible HUD.

`UILayer` sets `Visible = false` in its own `_Ready()`, and nothing else restores it on the continue path.

**Fix:**
```csharp
private void OnEntrarMundo()
{
    UILayer.Instance.SetHudVisible(true); // restore HUD before entering world
    SceneManager.Instance.GoTo("res://Scenes/WorldScene.tscn");
}
```

---

### WR-03: Step 6 resume can display an incomplete skill list if the player navigated Próximo without going through Step 4

**File:** `Scripts/UI/CharacterCreationUI.cs:476` and `Scripts/Character/CharacterCreationFlow.cs:186`

**Issue:** `BuildResumoText()` calls `_flow.BuildCharacter()`, which adds both `_pendingSkills` (class skills) and `_historySkills` (history skills) to `SelectedSkills`. Step 4 is skipped if the player uses the "Back / Forward" buttons to jump from step 3 directly to step 5 without entering step 4 — `ShowStep` does not enforce sequential validation, only `IsStepValid` enforces the Próximo button state.

If a player opens step 4 but closes it without selecting history skills, then backtracks and uses Próximo again, `IsStepValid(4)` will disable Próximo. However, if `_historySkills` is non-empty but stale from a previous class change (note: `SelectClass` correctly clears `_historySkills`), the resume at step 6 could briefly show the wrong skill set before `OnConfirmar` is reached.

More concretely: `IsStepValid(4)` requires `_historySkills.Count == 2`, and Próximo is gated on this — so the confirmed character always has 2 history skills. The risk is specifically in `BuildResumoText()` being called before all steps are confirmed. No crash occurs, but the displayed resume may show 2 class skills + fewer than 2 history skills if the player somehow reaches step 6 with partial history skill state (which the current button gating makes difficult but not impossible if `_currentStep` tracking is externally manipulated or the wizard is extended).

**Recommendation:** Make `BuildResumoText` assert (or silently handle) the expected 4-skill count, to future-proof step reordering:
```csharp
// In BuildResumoText, before using c.SelectedSkills:
// Expected: 2 class skills + 2 history skills = 4 total
// If count != 4, display a warning line rather than asserting
if (c.SelectedSkills.Count > 0)
{
    sb.AppendLine("[b]Perícias[/b]");
    foreach (var skill in c.SelectedSkills)
        sb.AppendLine($"  [color=#88ff88]✓[/color] {skill.Name}  [color=#aaaaaa](+{skill.Bonus})[/color]");
    if (c.SelectedSkills.Count < 4)
        sb.AppendLine("  [color=#ff8888](escolha de perícias incompleta)[/color]");
    sb.AppendLine();
}
```

---

### WR-04: `BuildCharacter_PopulatesSelectedSkills` test asserts 2 skills but the final character should have 4

**File:** `Tests/UI/CharacterCreationFlowTests.cs:183`

**Issue:**
```csharp
[Fact]
public void BuildCharacter_PopulatesSelectedSkills()
{
    var flow = new CharacterCreationFlow();
    flow.SelectClass(ClassData.Guerreiro);
    var cd = flow.BuildCharacter();

    Assert.Equal(2, cd.SelectedSkills.Count); // asserts 2 — only class skills
}
```
This test never selects 2 history skills before calling `BuildCharacter`. The real production path (after completing the wizard) always adds 2 class skills + 2 history skills = 4 total. The test is asserting the partial/incomplete state (class-only), which means `BuildCharacter` with a fully valid character would produce 4 skills — but this is never tested. A regression in skill accumulation logic (e.g., `_historySkills` not being added) would not be caught.

**Fix:** Add a complementary test that covers the full composition:
```csharp
[Fact]
public void BuildCharacter_FullWizard_HasFourSkills()
{
    var flow = new CharacterCreationFlow();
    flow.SelectClass(ClassData.Guerreiro);

    // Add 2 history skills (not class skills)
    flow.TryToggleHistorySkill(SkillCatalog.All.First(s => s.Name == "Percepção"));
    flow.TryToggleHistorySkill(SkillCatalog.All.First(s => s.Name == "Influência"));

    var cd = flow.BuildCharacter();
    Assert.Equal(4, cd.SelectedSkills.Count);
}
```

---

## Info

### IN-01: `CharacterResourceRoundTripTests` tests `BuildCharacter` output, not the actual round-trip

**File:** `Tests/Character/CharacterResourceRoundTripTests.cs:1`

**Issue:** The test class name and file name promise "round-trip" coverage (CharacterData → CharacterResource → CharacterData), but every test only validates the output of `flow.BuildCharacter()` — the `FromData` / `ToData` conversion path is not exercised. The class comment acknowledges this explicitly ("A serialização Godot real (.tres) é verificada manualmente"), but the class name is misleading for anyone scanning test coverage.

The actual round-trip logic — especially the `SkillNames` reconstruction from `SkillCatalog` in `ToData()`, and the equipment slot null-slot handling — is untested in automation. A future change to `SkillCatalog.All` entries or skill name strings could silently break save/load without a failing test.

**Fix:** If `CharacterResource` cannot be instantiated without the Godot engine (as stated in the comment), at minimum rename the class to `CharacterCreationOutputTests` to reflect what it actually tests. If the project later stubs `CharacterResource` (or uses an interface), add real `FromData → ToData` assertions.

---

_Reviewed: 2026-06-24_
_Reviewer: Claude (gsd-code-reviewer)_
_Depth: deep_
