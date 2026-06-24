---
phase: 02-sistema-de-personagem
reviewed: 2026-06-23T00:00:00Z
depth: standard
files_reviewed: 29
files_reviewed_list:
  - Scripts/Abilities/ArcaneMagic.cs
  - Scripts/Abilities/DwarvenStoneBody.cs
  - Scripts/Abilities/ElvenReflexes.cs
  - Scripts/Abilities/HolyHeal.cs
  - Scripts/Abilities/HumanDetermination.cs
  - Scripts/Abilities/IClassAbility.cs
  - Scripts/Abilities/IRacialPower.cs
  - Scripts/Abilities/Opportunist.cs
  - Scripts/Abilities/OrcFury.cs
  - Scripts/Abilities/PowerTrigger.cs
  - Scripts/Abilities/PowerfulStrike.cs
  - Scripts/Abilities/ResetOn.cs
  - Scripts/Character/AttributeType.cs
  - Scripts/Character/CharacterData.cs
  - Scripts/Character/CharacterResource.cs
  - Scripts/Character/ClassData.cs
  - Scripts/Character/EquipmentItem.cs
  - Scripts/Character/RaceData.cs
  - Scripts/Character/SkillCatalog.cs
  - Scripts/Character/SkillDefinition.cs
  - Scripts/Systems/CombatState.cs
  - Scripts/Systems/DiceRoller.cs
  - Scripts/Systems/GameState.cs
  - Scripts/Systems/RulesEngine.cs
  - Tests/Abilities/AbilityMetadataTests.cs
  - Tests/Character/CharacterDataTests.cs
  - Tests/RuptureBroken.Tests.csproj
  - Tests/Systems/DiceRollerTests.cs
  - Tests/Systems/RulesEngineTests.cs
findings:
  critical: 0
  warning: 4
  info: 4
  total: 8
status: issues_found
---

# Phase 02: Code Review Report

**Reviewed:** 2026-06-23
**Depth:** standard
**Files Reviewed:** 29
**Status:** issues_found

## Summary

Phase 2 introduces the character system: POCOs (`CharacterData`, `RaceData`, `ClassData`), ability interfaces and concrete implementations, `RulesEngine`, `CombatState`, and the Godot-integrated `CharacterResource`/`GameState` layer. The Godot boundary is correctly isolated — no `using Godot` appears in any POCO. All Godot-integrated classes (`CharacterResource`, `GameState`) are correctly declared `partial` and extend Godot base types.

No critical issues found. There are four warnings involving silent failure modes and an architectural mismatch between `ArcaneMagic.MaxUses` and its actual dual-counter behavior, plus four informational items.

---

## Warnings

### WR-01: `ClassData.Skill()` throws `InvalidOperationException` with no context on bad skill name

**File:** `Scripts/Character/ClassData.cs:14`

**Issue:** `SkillCatalog.All.First(s => s.Name == name)` throws `InvalidOperationException: Sequence contains no matching element` if a skill name is misspelled or missing from the catalog. The error message does not identify which name failed or which class was being constructed. Since this is called from the four static factory properties (`Guerreiro`, `Ladino`, `Mago`, `Clerigo`), a future contributor adding or renaming a skill in the catalog would get a cryptic runtime exception with no pointer to the offending name.

**Fix:**
```csharp
private static SkillDefinition Skill(string name)
{
    var skill = SkillCatalog.All.FirstOrDefault(s => s.Name == name);
    if (skill is null)
        throw new InvalidOperationException(
            $"Skill '{name}' not found in SkillCatalog. Available: {string.Join(", ", SkillCatalog.All.Select(s => s.Name))}");
    return skill;
}
```

---

### WR-02: `CharacterResource.ToData()` silently ignores validation errors on load

**File:** `Scripts/Character/CharacterResource.cs:26-42`

**Issue:** `ToData()` reconstructs a `CharacterData` from disk-persisted values without calling `ValidatePointTotal()`. If the `.tres` file is manually edited, corrupted, or written by an older version with different defaults, the game will proceed with an invalid attribute sum (not equal to 5) without any error or log. This violates the invariant enforced by `CharacterData.ValidatePointTotal()`.

**Fix:** Call `ValidatePointTotal()` after reconstruction, and catch/log if it throws rather than propagating an unhandled exception:
```csharp
public CharacterData ToData()
{
    var c = new CharacterData { Name = CharacterName };
    c.Forca = Forca; c.Agilidade = Agilidade; c.Intelecto = Intelecto;
    c.Presenca = Presenca; c.Vigor = Vigor;
    c.Race = RaceName switch { ... };
    c.Class = ClassName switch { ... };
    c.ValidatePointTotal(); // throws InvalidOperationException on bad save data
    return c;
}
```
`GameState.LoadCharacter()` already null-checks the result (`res?.ToData()`), so an exception here will propagate to the caller — which is acceptable; the caller can decide to reset the character.

---

### WR-03: `GameState` singleton has no guard against duplicate registration

**File:** `Scripts/Systems/GameState.cs:20-22`

**Issue:** `_Ready()` unconditionally overwrites `Instance = this`. If the `GameState` node is added to the scene tree more than once (e.g., accidental double-registration of the Autoload, or a scene reload in a future phase), the second instance silently replaces the first. Any code holding a reference to the old instance, or `CombatState` accumulated in it, is lost with no error or warning.

**Fix:**
```csharp
public override void _Ready()
{
    if (Instance is not null)
    {
        GD.PrintErr("GameState: duplicate instance detected — destroying this node.");
        QueueFree();
        return;
    }
    Instance = this;
    GD.Print("GameState initialized");
}
```

---

### WR-04: `ArcaneMagic.MaxUses` value is architecturally misleading — mismatch with `CombatState`

**File:** `Scripts/Abilities/ArcaneMagic.cs:9` and `Scripts/Systems/CombatState.cs:8-9`

**Issue:** `ArcaneMagic` implements `IClassAbility.MaxUses = 1`, but it actually tracks two independent counters (`SimpleSpellsRemaining = 3` and `StrongSpellsRemaining = 1`) stored directly in `CombatState`. The `MaxUses` integer on the interface cannot represent this two-counter structure. When `CombatManager` (Phase 5) reads `MaxUses` to check if an ability can be used, it will get `1` — which doesn't match either actual counter. This is a latent logic error that will manifest as a bug in Phase 5 unless the `CombatManager` special-cases `ArcaneMagic` by name, which would be a code smell.

Additionally, `CombatState` hardcodes `3` and `1` independently of `ArcaneMagic`, creating a hidden coupling: if the spell quotas ever change, both files need updating in sync.

**Fix (two options):**

Option A — Make `ArcaneMagic` authoritative and remove the hardcoded values from `CombatState`:
```csharp
// In ArcaneMagic.cs, add typed properties
public class ArcaneMagic : IClassAbility
{
    public string Name => "Magia Arcana";
    public string Description => "3 magias simples + 1 magia forte por descanso longo";
    public PowerTrigger Trigger => PowerTrigger.OnActivation;
    public ResetOn ResetOn => ResetOn.LongRest;
    public int MaxUses => 0;           // 0 = special case; managed by sub-counters
    public int MaxSimpleSpells => 3;
    public int MaxStrongSpells => 1;
}

// In CombatState.cs, initialize from ArcaneMagic
var arcane = new ArcaneMagic();
public int SimpleSpellsRemaining { get; set; } = arcane.MaxSimpleSpells;
public int StrongSpellsRemaining { get; set; } = arcane.MaxStrongSpells;
```

Option B — Document the special case explicitly in both files with a cross-reference comment so Phase 5 implementors know not to use `MaxUses` for `ArcaneMagic`.

---

## Info

### IN-01: `IClassAbility` and `IRacialPower` are structurally identical interfaces

**File:** `Scripts/Abilities/IClassAbility.cs:1-10`, `Scripts/Abilities/IRacialPower.cs:1-10`

**Issue:** Both interfaces declare the exact same five members (`Name`, `Description`, `Trigger`, `ResetOn`, `MaxUses`). They exist as separate types for semantic distinction (class vs. racial ability), which is the correct approach. However, since they share no common base interface, utility code in Phase 5 that needs to handle "any power" will need to duplicate logic or use reflection. If a shared base interface (`IPower`) were introduced, it would allow generic use-tracking code without changing the semantic separation.

**Fix:** Consider introducing a base interface — only if Phase 5 logic requires it:
```csharp
public interface IPower
{
    string Name { get; }
    string Description { get; }
    PowerTrigger Trigger { get; }
    ResetOn ResetOn { get; }
    int MaxUses { get; }
}

public interface IClassAbility : IPower { }
public interface IRacialPower : IPower { }
```
This is not urgent — defer to Phase 5 when the consumer pattern is known.

---

### IN-02: `RulesEngineTests` constructs `SkillDefinition` with different bonus values than the catalog

**File:** `Tests/Systems/RulesEngineTests.cs:50,66`

**Issue:** `RulesEngineTests` creates `new SkillDefinition("Atletismo", 0, ...)` (Bonus=0 on line 50) and `new SkillDefinition("Atletismo", 2, ...)` (Bonus=2 on line 66). The catalog has `Bonus=1` for "Atletismo". Since `SkillDefinition` is a `record`, these are distinct values — the tests pass, but they test skills that don't exist in the catalog. If someone later writes `SkillBonus` tests using catalog-sourced entries, the inconsistency could cause confusion. The tests should either use `SkillCatalog.All.First(...)` or match the catalog's bonus values.

**Fix:**
```csharp
// Use the actual catalog entry for realistic tests
var someSkill = SkillCatalog.All.First(s => s.Name == "Atletismo");
```

---

### IN-03: `CombatState.AbilityUsesRemaining` key is a `string` (ability name) — fragile coupling

**File:** `Scripts/Systems/CombatState.cs:10`

**Issue:** `Dictionary<string, int> AbilityUsesRemaining` keys abilities by their Portuguese display name (e.g., `"Golpe Poderoso"`). If an ability's `Name` is ever localized, refactored, or corrected for a typo, all runtime lookups silently break (the key is not found, so the ability appears to have unlimited uses). Ability names are user-facing strings, not stable identifiers.

**Fix:** Key by a stable identifier — either the concrete type name or an enum:
```csharp
// Option A: type name (no new types needed)
public Dictionary<string, int> AbilityUsesRemaining { get; set; } = new();
// Populate as: AbilityUsesRemaining[typeof(PowerfulStrike).Name] = ability.MaxUses;

// Option B: introduce an enum AbilityId { PowerfulStrike, Opportunist, ... }
// and key by AbilityId
```

---

### IN-04: `PowerTrigger` enum has only one value

**File:** `Scripts/Abilities/PowerTrigger.cs:3`

**Issue:** `public enum PowerTrigger { OnActivation }` currently has a single value. All ability implementations set `Trigger = PowerTrigger.OnActivation`, making the field non-discriminating. If the intent is to support passive triggers (e.g., `OnHit`, `OnReceiveDamage`) in future phases, this is fine as scaffolding. If passive powers are not planned, the field adds noise to the interface.

**Fix:** No action required now. Add a comment to indicate this is forward scaffolding for Phase 5:
```csharp
/// <summary>
/// Conditions under which a power activates.
/// OnActivation = player-triggered. Passive triggers (OnHit, OnDamageTaken) reserved for Phase 5.
/// </summary>
public enum PowerTrigger { OnActivation }
```

---

_Reviewed: 2026-06-23_
_Reviewer: Claude (gsd-code-reviewer)_
_Depth: standard_
