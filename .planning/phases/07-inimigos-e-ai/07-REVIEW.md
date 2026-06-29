---
phase: 07-inimigos-e-ai
reviewed: 2026-06-29T00:00:00Z
depth: standard
files_reviewed: 2
files_reviewed_list:
  - Scripts/Combat/EnemyController.cs
  - Scripts/Combat/CombatManager.cs
findings:
  critical: 0
  warning: 1
  info: 1
  total: 2
status: issues_found
---

# Phase 07: Code Review Report (Gap-Closure 07-05 — Targeted Re-Review)

**Reviewed:** 2026-06-29
**Depth:** standard
**Files Reviewed:** 2 (EnemyController.cs, CombatManager.cs — gap-closure scope only)
**Status:** issues_found

## Summary

This is a targeted re-review of the two files modified by gap-closure plan 07-05, which addressed the two critical findings from the original Phase 07 review (CR-01 and CR-02). Both fixes are confirmed correct. No new critical issues were introduced by the changes.

One pre-existing warning is promoted from the original review (it was present before but is now more exposed by the CR-02 fix making `GetEnemyCellPublic(int)` a valid entry point). One new info item documents a redundancy introduced by the CR-01 fix.

The remaining findings from the original Phase 07 review (WR-01 through WR-05, IN-01 through IN-04) were not re-reviewed in this pass — they are unchanged and still open.

---

## CR-01 — FIXED: Tier setter now auto-syncs Data

**File:** `Scripts/Combat/EnemyController.cs:17`

The setter now calls `Data = EnemyData.ForTier(value)` directly:

```csharp
set { _tier = value; Data = EnemyData.ForTier(value); }
```

Any external assignment to `Tier` (including from `CombatScene._Ready()` after the template node is already in the tree) immediately updates `Data`. The original bug — where the first enemy always had `EnemyData.Fraco` stats because `_Ready()` had already run before `Tier` was assigned — is eliminated. Fix is correct and complete.

---

## CR-02 — FIXED: GetEnemyCellPublic(int) now has bounds check

**File:** `Scripts/Combat/CombatManager.cs:900-904`

```csharp
public Vector2I GetEnemyCellPublic(int index)
{
    if (index < 0 || index >= _enemies.Count) return Vector2I.Zero;
    return GetEnemyCell(_enemies[index]);
}
```

The guard pattern now matches `GetEnemyName(int)` at line 892. Out-of-range indices no longer throw `ArgumentOutOfRangeException`. Fix is correct and complete.

---

## Warnings

### WR-06: `GetEnemyCellPublic(int)` returns stale position for freed enemies — ObjectDisposedException risk

**File:** `Scripts/Combat/CombatManager.cs:900-904` and `850-861`

**Issue:** The bounds check added by CR-02 guards against out-of-range indices, but does not guard against in-range indices that point to already-freed nodes. `RemoveDeadEnemy` (line 860) calls `enemy.QueueFree()` while leaving the enemy in `_enemies` (the stable-list design: "NÃO remover itens"). After `QueueFree`, `_enemies[idx]` still holds a reference to the freed `GodotObject`. If any caller passes that index to `GetEnemyCellPublic(int)`, the call reaches `GetEnemyCell(e)` → `e.GlobalPosition`, which dereferences a freed Godot node and throws `ObjectDisposedException` (or silently returns garbage in some Godot 4 builds, depending on the GC collection timing).

Today's call sites do not trigger this path — `GetEnemyCellPublic(int)` is called from `CombatScene.RepaintHighlights` using loop indices over live enemies only. But the method is public API and the hazard is structural: the bounds check implies "valid index → safe call," which is false for dead enemies.

**Fix:** Add a liveness check using `_enemyHp` before delegating to `GetEnemyCell`:

```csharp
public Vector2I GetEnemyCellPublic(int index)
{
    if (index < 0 || index >= _enemies.Count) return Vector2I.Zero;
    var e = _enemies[index];
    // Guard: enemy may have been QueueFree'd (still in _enemies per stable-list design)
    if (_enemyHp.TryGetValue(e, out int hp) && hp <= 0) return Vector2I.Zero;
    return GetEnemyCell(e);
}
```

This is consistent with the existing pattern used in `FindAliveEnemyAtCell` (line 327), `IsEnemyAdjacent` (line 923), and `GetAttackableCells` (line 939), all of which skip dead enemies before accessing their position.

---

## Info

### IN-05: `_Ready()` line 29 is now redundant after the CR-01 Tier setter fix

**File:** `Scripts/Combat/EnemyController.cs:29`

**Issue:** `_Ready()` contains:
```csharp
Data = EnemyData.ForTier(Tier);
```

Before the CR-01 fix this was the only place `Data` was correctly initialized for the runtime tier. After the fix, the `Tier` setter already calls `Data = EnemyData.ForTier(value)` on every assignment. Godot calls exported property setters during scene deserialization (before `_Ready`), so by the time `_Ready` runs, `Data` already reflects the correct tier. The line 29 assignment is a no-op — it re-computes and reassigns the same value that the setter already set.

The redundancy is harmless: `EnemyData.ForTier` is a pure factory with no side effects, so calling it twice does not corrupt state. It can be left as defensive documentation, or removed to keep `_Ready()` responsible only for visual/scene-tree setup.

**Fix (optional):** Remove line 29 from `_Ready()` and rely solely on the setter:

```csharp
public override void _Ready()
{
    // Data is already correct — Tier setter called by Godot during deserialization
    var sprite = GetNode<Sprite2D>("Sprite2D");
    sprite.Texture = PlaceholderAssets.CreateSolidColorTexture(32, 48, GetTierColor(Tier));
    sprite.Position = new Vector2(0, -24);

    var shape = GetNode<CollisionShape2D>("AggroArea/CollisionShape2D");
    shape.Shape = new CircleShape2D { Radius = AggroRadius };
}
```

---

_Reviewed: 2026-06-29_
_Reviewer: Claude (gsd-code-reviewer)_
_Depth: standard_
