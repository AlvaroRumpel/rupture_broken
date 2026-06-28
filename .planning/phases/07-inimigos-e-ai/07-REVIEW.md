---
phase: 07-inimigos-e-ai
reviewed: 2026-06-28T00:00:00Z
depth: standard
files_reviewed: 12
files_reviewed_list:
  - Scripts/Combat/CombatManager.cs
  - Scripts/Combat/CombatSignals.cs
  - Scripts/Combat/CombatantData.cs
  - Scripts/Combat/EnemyController.cs
  - Scripts/Systems/EnemyData.cs
  - Scripts/Systems/GameState.cs
  - Scripts/UI/CombatHUD.cs
  - Scripts/World/CombatScene.cs
  - Scripts/World/WorldScene.cs
  - Tests/Combat/CombatantDataTests.cs
  - Tests/Combat/MultiEnemyTests.cs
  - Tests/Systems/EnemyDataTests.cs
findings:
  critical: 2
  warning: 5
  info: 4
  total: 11
status: issues_found
---

# Phase 07: Code Review Report

**Reviewed:** 2026-06-28
**Depth:** standard
**Files Reviewed:** 12
**Status:** issues_found

## Summary

Phase 07 introduces multi-enemy combat with individual initiative per enemy, turn ordering with cursor adjustment on death, and a three-enemy spawn. The overall architecture is sound: `_enemies` is stable (no item removal), `_enemyHp` tracks liveness, `_turnOrder` shrinks via `TurnOrdering.RemoveAtAdjustingCursor`, and guards after `await` are consistently applied. Test coverage for the pure-logic POCOs (`CombatantData`, `MultiEnemyLogic`, `TurnOrdering`, `EnemyData`) is thorough and correct.

Two critical bugs were found. The first affects the template enemy spawn in `CombatScene`: the tier assignment happens after `_Ready()` has already run for the template node, so the first enemy always uses the default tier stats regardless of `PendingEncounterTier`. The second is an index-bounds crash in `GetEnemyCellPublic(int)` which is called from the highlight repaint path without any guard. Five warnings cover logic errors and silent failures. Four info items cover code smells and dead-code patterns.

---

## Critical Issues

### CR-01: Template enemy in CombatScene always spawns with default (Fraco) stats

**File:** `Scripts/World/CombatScene.cs:80-86`

**Issue:** For `i == 0`, the code assigns `ec.Tier = tier` to the template node (`GetNode<EnemyController>("CombatEnemy")`). But this node is already part of the scene tree — its `_Ready()` was called during scene load, before `CombatScene._Ready()` runs. At the point the assignment happens, `_Ready()` has already called `Data = EnemyData.ForTier(Tier)` using the exported default (`EnemyTier.Fraco`). Setting `ec.Tier` afterward does not re-invoke `_Ready()`, so `ec.Data` remains `EnemyData.Fraco` regardless of `GameState.Instance.PendingEncounterTier`. Only the two duplicates (`i == 1`, `i == 2`) correctly see the Tier assignment before their `_Ready()` runs (because `AddChild` triggers `_Ready`).

In practice this means the first "boss-tier" enemy always has Def 10, HP 5, 1d4 — the same stats as a Fraco. A Forte or Chefe encounter is never harder than a Fraco in slot 0.

**Fix:** Re-initialize `Data` on the template explicitly after setting the tier, or use the same Duplicate path for all three enemies and remove the template node from the scene:

```csharp
// Option A: call ForTier again after the tier assignment (for i==0 only)
ec.Tier = (i == 0) ? tier : EnemyTier.Fraco;
ec.Data = EnemyData.ForTier(ec.Tier);  // re-sync Data because _Ready() already ran

if (i != 0) AddChild(ec);
ec.GlobalPosition = _tileMap.ToGlobal(_tileMap.MapToLocal(EnemySpawns[i]));
_enemies.Add(ec);
```

`EnemyData` is a plain POCO — assigning it directly is safe and avoids re-architecting the spawn flow.

---

### CR-02: `GetEnemyCellPublic(int index)` has no bounds check — crashes when index is invalid

**File:** `Scripts/Combat/CombatManager.cs:900`

**Issue:** `GetEnemyCellPublic(int index)` calls `GetEnemyCell(_enemies[index])` directly. `GetEnemyName(int index)` (line 892) correctly guards with `if (index < 0 || index >= _enemies.Count) return "Inimigo"`. The cell overload has no such guard. The call sites in `CombatScene.RepaintHighlights()` (via `GetAttackableCells()`) do not pass raw indices, but the method is public API. If a stale index is ever passed — e.g., from `GetEnemyCellPublic` called at line 157 with a dead enemy whose cell may have been QueueFreed — this throws `ArgumentOutOfRangeException` and crashes the combat loop.

Additionally, line 157 in `CombatScene.cs` calls the no-arg overload `GetEnemyCellPublic()` inside `RepaintHighlights`, but only after checking `IsEnemyAdjacent()`. The no-arg overload (line 906) iterates enemies safely. However the indexed overload remains a latent crash.

**Fix:**
```csharp
public Vector2I GetEnemyCellPublic(int index)
{
    if (index < 0 || index >= _enemies.Count) return Vector2I.Zero;
    return GetEnemyCell(_enemies[index]);
}
```

---

## Warnings

### WR-01: Oportunista check reads stale turn-order position after enemy removals

**File:** `Scripts/Combat/CombatManager.cs:629`

**Issue:** The Ladino Oportunist bonus fires when `_turnOrder[0].IsPlayer` is true — that is, when the player is first in the *current* turn order. After one or more enemies die and are removed from `_turnOrder`, the element at index 0 may change. If the original first-place enemy dies before the Oportunista window is checked, the player's entry shifts to index 0, making the bonus trigger when it should not (the player did not act first in the original initiative roll). Conversely, if the player was first at combat start, the check is correct — but the condition is evaluated at attack-time, not at initiative-time.

**Fix:** Capture the initial first-mover flag in `Initialize` and store it as a boolean field:

```csharp
// In Initialize(), after TurnOrdering.Sort:
private bool _playerActedFirst;  // field

// set it once:
_playerActedFirst = _turnOrder[0].IsPlayer;

// In ExecutePlayerAttack, replace:
// if (c.Class?.Name == "Ladino" && !_opportunistUsed && _turnOrder[0].IsPlayer)
if (c.Class?.Name == "Ladino" && !_opportunistUsed && _playerActedFirst)
```

---

### WR-02: `GetActionButton` silently returns a detached `new Button()` on lookup failure

**File:** `Scripts/UI/CombatHUD.cs:320-329`

**Issue:** `GetActionButton(string label)` iterates children, and if none matches, calls `GD.PushError(...)` and returns `new Button()`. The caller immediately wires `.Pressed += ...` on this detached button — the lambda is connected but will never fire because the button is not in the scene tree. Errors in combat HUD wiring will be invisible at runtime (no exception, just silent no-ops). This can mask bugs introduced by button label changes.

**Fix:** Return `null` and null-check at call sites, or throw an `InvalidOperationException`:

```csharp
private Button? GetActionButton(string label)
{
    foreach (var child in _actionButtons.GetChildren())
        if (child is Button btn && btn.Text == label) return btn;

    GD.PushError($"CombatHUD: botão '{label}' não encontrado");
    return null;
}

// In ConnectSignals:
GetActionButton("Atacar")?.Pressed += () => _combatManager!.Call("OnAttackPressed");
```

---

### WR-03: `EndTargeting()` resets `_targetingMode` to `None`, but the caller also sets it to `None` after calling `EndTargeting()` — double-assignment masks ordering bug

**File:** `Scripts/Combat/CombatManager.cs:263-268` and `395-401`

**Issue:** In `_Input`, when `_awaitingTarget` is true, the code calls:
```csharp
var mode = _targetingMode;
EndTargeting();                      // sets _targetingMode = None, _awaitingTarget = false
_targetingMode = TargetingMode.None; // redundant — already set inside EndTargeting()
switch (mode) { ... }
```
`EndTargeting()` (lines 395-401) already sets both `_awaitingTarget = false` and `_targetingMode = TargetingMode.None` and emits `TargetingChanged`. The caller reassigns `_targetingMode = TargetingMode.None` on line 268, which is dead code. More importantly, `EndTargeting()` has its own guard (`if (!_awaitingTarget) return;`) — if for any reason `_awaitingTarget` is already false when `_Input` enters this branch (race condition with button presses arriving in the same frame), `EndTargeting()` becomes a no-op and the `TargetingChanged` signal is never emitted, leaving the highlight state dirty.

**Fix:** Remove the redundant assignment and ensure the no-op guard in `EndTargeting` covers the signal emission:

```csharp
// In _Input, replace:
var mode = _targetingMode;
EndTargeting();
_targetingMode = TargetingMode.None; // REMOVE this line

// In EndTargeting(), the guard is safe but document the assumption:
private void EndTargeting()
{
    if (!_awaitingTarget) return; // caller already cleared — no signal needed
    _awaitingTarget = false;
    _targetingMode  = TargetingMode.None;
    EmitSignal(SignalName.TargetingChanged, false);
}
```

---

### WR-04: `AnimateMove` does not guard against Victory/Defeat phase after `await`

**File:** `Scripts/Combat/CombatManager.cs:355-369`

**Issue:** `AnimateMove` is an `async void` method that awaits a `SceneTreeTimer` in a loop. During the walk animation, if a combat-ending event fires (e.g., a reaction ability callback during the animation), `_state.Phase` may transition to `Victory` or `Defeat`. After `AnimateMove` resumes, it unconditionally sets `_state.Phase = TurnPhase.Acting` (line 366) and emits `PlayerMoved` (line 368). If the combat has already ended, this state write corrupts the phase and the `PlayerMoved` signal causes `RepaintHighlights` to run on a dead combat scene.

Other post-`await` sites (e.g., lines 718-719, 755-756) consistently guard with:
```csharp
if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
```
`AnimateMove` is missing this guard.

**Fix:**
```csharp
private async void AnimateMove(List<GridCell> path)
{
    _isMoving = true;
    foreach (var cell in path)
    {
        _player.GlobalPosition = _tileMap.ToGlobal(_tileMap.MapToLocal(new Vector2I(cell.X, cell.Y)));
        await ToSignal(GetTree().CreateTimer(0.12f), SceneTreeTimer.SignalName.Timeout);

        // Guard: combat may have ended during walk animation
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat)
        {
            _isMoving = false;
            return;
        }
    }
    _isMoving = false;

    if (_state.MovementUsed >= _state.MovementBudget)
        _state.Phase = TurnPhase.Acting;

    EmitSignal(SignalName.PlayerMoved);
}
```

---

### WR-05: `CombatScene._Ready()` does not guard against `_enemies.Count < EnemySpawns.Length` if `template.Duplicate()` fails

**File:** `Scripts/World/CombatScene.cs:73-86`

**Issue:** `template.Duplicate()` returns a `GodotObject` that is cast via `(EnemyController)`. In Godot 4 C#, `Duplicate()` returns `GodotObject` — if the duplication fails (e.g., script not duplicated), the cast throws `InvalidCastException` crashing `_Ready`. There is no null-check or type-check after `Duplicate()`. While this is unlikely in practice, a defensive check would prevent a hard crash with an unhelpful callstack.

**Fix:**
```csharp
var duplicated = template.Duplicate();
if (duplicated is not EnemyController ec2)
{
    GD.PushError($"CombatScene: Duplicate() failed for enemy slot {i}");
    continue;
}
EnemyController ec = ec2;
```

---

## Info

### IN-01: `CombatSignals` string constants are not actually used by `CombatHUD.ConnectSignals` for all signals

**File:** `Scripts/UI/CombatHUD.cs:291`

**Issue:** `ConnectSignals` uses `CombatSignals.PlayerTurnStarted`, `CombatSignals.EnemyTurnStarted`, etc. from the constants class — but for `AttackResolved`, `TargetingChanged`, `CombatEnded`, and `PlayerMoved`, it uses string literals directly (e.g., `"AttackResolved"`, `"CombatEnded"`, `"PlayerMoved"`, `"TargetingChanged"`). This means those four signals bypass the constants class entirely. A future rename of a signal constant won't update these literal call sites, creating a typo risk.

**Fix:** Add missing constants to `CombatSignals.cs` and use them:
```csharp
public const string AttackResolved   = "AttackResolved";
public const string PlayerMoved      = "PlayerMoved";
public const string TargetingChanged = "TargetingChanged";

// In CombatHUD.ConnectSignals:
cm.Connect(CombatSignals.AttackResolved, Callable.From<...>(OnAttackResolved));
```

---

### IN-02: `_bindPending` flag check uses misleading `null!` syntax

**File:** `Scripts/UI/CombatHUD.cs:273`

**Issue:** `if (_actionButtons == null!)` uses the null-forgiving operator on a null check. `null!` suppresses the nullable warning but is semantically confusing — the intent is `if (_actionButtons is null)`. It does not affect runtime behavior, but reads as if the null check is being deliberately suppressed.

**Fix:**
```csharp
if (_actionButtons is null)
{
    _bindPending = true;
    return;
}
```

---

### IN-03: `OnInitiativeRolled` builds a two-entry initiative order that is always wrong for 4 combatants

**File:** `Scripts/UI/CombatHUD.cs:542-549`

**Issue:** `OnInitiativeRolled(bool playerFirst)` builds a two-entry list (`"Você"` and `"Inimigo"`), which was correct for single-enemy combat but is now inaccurate for three enemies. The comment acknowledges this ("apenas registramos a ordem textual legada aqui"), but the resulting `_initiativeOrder` list is then never read anywhere — it is populated and discarded. The real initiative display now uses `_enemyLines` in `RebuildInitiativeText`. The `_initiativeOrder` list and its logic in `OnInitiativeRolled` are dead code.

**Fix:** Remove `_initiativeOrder` field and its population in `OnInitiativeRolled`, or populate it correctly from the full turn order (requires adding a new signal payload).

---

### IN-04: `WorldScene` has a single `_enemy` field while combat always spawns 3 enemies

**File:** `Scripts/World/WorldScene.cs:26`

**Issue:** `WorldScene` tracks a single `_enemy` for aggro detection, which is intentional per the current design (one patrol enemy per world scene triggers a 3-enemy encounter). However the field name and all the single-enemy code (restore push-back, alive check in `RestorePlayerOnReturn`) will need updating when multi-enemy world maps are added. The code comment at line 37 says "Posição do inimigo no centro da grid (tile 5,5)" and references a hardcoded `Center = 5` for a 10x10 grid — this matches the current single-enemy setup. No action required for v1, but the design asymmetry (1 world enemy → 3 combat enemies) should be documented.

**Fix:** Add a comment documenting the intentional asymmetry so future phases don't inadvertently try to generalize `WorldScene._enemy` to match the combat spawn count:

```csharp
// WorldScene tracks one patrol enemy per scene.
// CombatScene always spawns 3 enemies (1 of PendingEncounterTier + 2 Fraco).
// This asymmetry is intentional for v1 — see Phase 07 DISCUSSION-LOG D-01.
private EnemyController _enemy = null!;
```

---

_Reviewed: 2026-06-28_
_Reviewer: Claude (gsd-code-reviewer)_
_Depth: standard_
