---
phase: 01-foundation
reviewed: 2026-06-23T00:00:00Z
depth: standard
files_reviewed: 9
files_reviewed_list:
  - Scripts/Systems/DiceRoller.cs
  - Scripts/Systems/GameState.cs
  - Scripts/Systems/SceneManager.cs
  - Scripts/Systems/PlaceholderAssets.cs
  - Scripts/Character/PlayerController.cs
  - Tests/Systems/DiceRollerTests.cs
  - Scenes/Main.tscn
  - Scenes/WorldScene.tscn
  - project.godot
findings:
  critical: 0
  warning: 5
  info: 4
  total: 9
status: issues_found
---

# Phase 01: Code Review Report

**Reviewed:** 2026-06-23  
**Depth:** standard  
**Files Reviewed:** 9  
**Status:** issues_found

## Summary

Foundation phase delivers a functional skeleton: `DiceRoller` (POCO, testable), `GameState` and `SceneManager` (autoload singletons), `PlaceholderAssets` (procedural textures), `PlayerController` (isometric WASD movement), and supporting scenes/config. The isometric math, dice distribution, and autoload registration are all correct.

Five warnings were found — none will cause silent data corruption, but three can cause crashes at runtime in readily-reachable code paths (`GetNode` without null check, `Roll` without bounds guard, `GoTo` without path validation). Two additional warnings flag a structural mismatch between the architecture spec and the scene setup. Four informational items are noted below.

No critical-severity issues (security vulnerabilities, authentication bypasses, or data loss) were found.

---

## Warnings

### WR-01: GetNode crash if Sprite2D child is absent or renamed

**File:** `Scripts/Character/PlayerController.cs:12`  
**Issue:** `GetNode<Sprite2D>("Sprite2D")` throws a `NullReferenceException` (Godot returns null and C# dereferences it immediately on `.Texture =`) if the child node does not exist or has been renamed in the scene tree. There is no null check.  
**Fix:**
```csharp
var sprite = GetNodeOrNull<Sprite2D>("Sprite2D");
if (sprite == null)
{
    GD.PushError("PlayerController: Sprite2D child not found");
    return;
}
sprite.Texture = PlaceholderAssets.CreateSolidColorTexture(32, 32, new Color(0.2f, 0.6f, 1.0f));
```

---

### WR-02: DiceRoller.Roll accepts invalid sides values

**File:** `Scripts/Systems/DiceRoller.cs:12`  
**Issue:** `Roll(int sides)` calls `_rng.Next(1, sides + 1)`. When `sides <= 0`, `System.Random.Next(1, 1)` returns 0 (outside the intended 1–N range) and `Next(1, 0)` throws `ArgumentOutOfRangeException`. Any upstream code that passes an untrusted sides value (e.g., data-driven enemy damage dice) will either silently produce 0 or crash.  
**Fix:**
```csharp
public int Roll(int sides)
{
    if (sides < 1) throw new ArgumentOutOfRangeException(nameof(sides), "sides must be >= 1");
    return _rng.Next(1, sides + 1);
}
```
Also add a test case in `DiceRollerTests.cs`:
```csharp
[Fact]
public void Roll_InvalidSides_Throws()
{
    var roller = new DiceRoller(seed: 0);
    Assert.Throws<ArgumentOutOfRangeException>(() => roller.Roll(0));
}
```

---

### WR-03: SceneManager.GoTo has no input validation

**File:** `Scripts/Systems/SceneManager.cs:14-17`  
**Issue:** `GoTo(string scenePath)` passes the argument directly to `GetTree().ChangeSceneToFile()` without checking for null, empty string, or an obviously invalid path. Godot's `ChangeSceneToFile` will print an engine error and abort the transition silently, leaving the game in an undefined in-between state.  
**Fix:**
```csharp
public void GoTo(string scenePath)
{
    if (string.IsNullOrWhiteSpace(scenePath))
    {
        GD.PushError("SceneManager.GoTo: scenePath is null or empty");
        return;
    }
    GetTree().ChangeSceneToFile(scenePath);
}
```

---

### WR-04: PlaceholderAssets.CreateSolidColorTexture accepts invalid dimensions

**File:** `Scripts/Systems/PlaceholderAssets.cs:8-12`  
**Issue:** `Image.CreateEmpty(width, height, ...)` throws inside Godot's native layer when `width` or `height` is 0 or negative. Because the method is `static` and called from other utility methods, a bad call produces an opaque engine-level exception instead of a clear C# error.  
**Fix:**
```csharp
public static ImageTexture CreateSolidColorTexture(int width, int height, Color color)
{
    if (width <= 0 || height <= 0)
        throw new ArgumentOutOfRangeException($"Invalid texture dimensions: {width}x{height}");
    var image = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
    image.Fill(color);
    return ImageTexture.CreateFromImage(image);
}
```

---

### WR-05: Main.tscn directly instances WorldScene, bypassing SceneManager

**File:** `Scenes/Main.tscn:7`  
**Issue:** `WorldScene` is statically instanced as a child of `Main` in the scene file. The architecture doc (CLAUDE.md) specifies "WorldScene.tscn carregado via SceneManager". With a static instance, `SceneManager.GoTo()` later calling `ChangeSceneToFile("res://Scenes/WorldScene.tscn")` would replace `Main.tscn` entirely (including the `UI` CanvasLayer), breaking the intended persistent-UI pattern.  
**Fix:** Remove the static WorldScene instance from `Main.tscn` and load it at runtime from `Main`'s `_Ready`:
```csharp
// In a new Scripts/Main.cs
public partial class Main : Node
{
    public override void _Ready()
    {
        SceneManager.Instance.GoTo("res://Scenes/WorldScene.tscn");
    }
}
```
Alternatively, use `AddChild(GD.Load<PackedScene>("res://Scenes/WorldScene.tscn").Instantiate())` and manage transitions by swapping that child — which is the BG3-style in-place approach noted in the design doc.

---

## Info

### IN-01: GameState.Instance is null before _Ready fires

**File:** `Scripts/Systems/GameState.cs:7`  
**Issue:** `Instance` is declared as `null!` (null-forgiving). If any code accesses `GameState.Instance` before Godot calls `_Ready()` (e.g., from another autoload's `_Ready` that runs first), it receives `null` with no compile-time warning, producing a `NullReferenceException` at runtime. This is a common Godot singleton pattern, but the ordering risk is worth noting.  
**Fix:** Document the known initialization order in a comment, or add a defensive accessor:
```csharp
public static GameState Instance
{
    get
    {
        // Initialized by Godot autoload in _Ready. Always registered before game scenes load.
        return _instance ?? throw new InvalidOperationException("GameState accessed before _Ready");
    }
    private set => _instance = value;
}
private static GameState? _instance;
```

---

### IN-02: Camera2D smoothing configured in both scene and code

**File:** `Scenes/WorldScene.tscn:38-39` and `Scripts/Character/PlayerController.cs:17-18`  
**Issue:** `position_smoothing_enabled = true` and `position_smoothing_speed = 8.0` are set in both the `.tscn` and in `PlayerController._Ready()`. The code overwrite is harmless (same values) but creates a maintenance hazard: changing the value in `_Ready` won't reflect in the editor preview, and vice versa.  
**Fix:** Remove the duplicate assignment from `PlayerController._Ready()` and manage smoothing settings exclusively in the scene file (or exclusively in code via `[Export]`).

---

### IN-03: GD.Print debug call left in GameState

**File:** `Scripts/Systems/GameState.cs:17`  
**Issue:** `GD.Print("GameState initialized")` is a debug artifact. In a shipped build it produces noise in the output log.  
**Fix:** Remove the line, or replace with `GD.PrintRich("[color=gray]GameState initialized[/color]")` guarded by `OS.IsDebugBuild()` if a startup confirmation is genuinely useful.

---

### IN-04: DiceRollerTests does not cover edge cases for Roll

**File:** `Tests/Systems/DiceRollerTests.cs`  
**Issue:** Tests cover the happy path (valid sides, seeded reproducibility, advantage/disadvantage range). There is no test asserting that `Roll(0)` or `Roll(-1)` throws. Once the guard from WR-02 is added, a corresponding test should be added to lock in the contract.  
**Fix:** Add the test shown in WR-02.

---

_Reviewed: 2026-06-23_  
_Reviewer: Claude (gsd-code-reviewer)_  
_Depth: standard_
