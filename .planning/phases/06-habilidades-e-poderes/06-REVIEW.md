---
phase: 06-habilidades-e-poderes
reviewed: 2026-06-27T00:00:00Z
depth: standard
files_reviewed: 10
files_reviewed_list:
  - Scripts/Abilities/AbilityResolver.cs
  - Scripts/Combat/CombatLogic.cs
  - Scripts/Combat/CombatManager.cs
  - Scripts/Combat/CombatSignals.cs
  - Scripts/Systems/CombatState.cs
  - Scripts/UI/CombatHUD.cs
  - Scripts/World/WorldScene.cs
  - Tests/Abilities/AbilityResolverTests.cs
  - Tests/Combat/CombatLogicAbilityTests.cs
  - Tests/Systems/CombatStateResetTests.cs
findings:
  critical: 0
  warning: 5
  info: 4
  total: 9
status: issues_found
---

# Phase 06: Code Review Report

**Reviewed:** 2026-06-27
**Depth:** standard
**Files Reviewed:** 10
**Status:** issues_found

## Summary

Phase 6 introduces the 8 Guri system abilities across three layers: a pure-POCO `AbilityResolver`, extensions to `CombatLogic` (rollBonus/damageBonus overloads), and orchestration inside `CombatManager`. The reaction window (Reflexo Elfico / Corpo de Pedra) uses an `async void` + `await ToSignal` pattern to suspend enemy turn until player input, which is architecturally sound for Godot but has one real deadlock risk. The POCO layer and tests are clean. The main concerns are in `CombatManager`: a heal that can produce negative HP on the player, a subtle state consistency gap in the fumble path, a HolyHeal presenca modifier that can go negative silently, a dangling reaction window on Orc Fury activation (buff path leaves `_awaitingTarget = true` never reset), and a missing `_usedThisCombat` entry for spell counters on reset.

---

## Warnings

### WR-01: ResolveHolyHeal — Cura can produce net-negative result with presencaMod <= -6

**File:** `Scripts/Abilities/AbilityResolver.cs:30`
**Issue:** `ResolveHolyHeal` returns `dice.Roll(6) + presencaMod`. With a Presenca modifier of -1 the minimum roll is 1-1=0, which the test at line 94 acknowledges. However the comment says "pode chegar a 0" but the return value is passed unclamped into `ExecuteHolyHeal` (CombatManager line 551) which adds it to CurrentHp. If a future ruleset allows presencaMod < -6 (the floor d6=1 gives 1+(-6)=-5), healing would reduce HP. The consumer does not clamp the heal amount before applying it.

**Fix:**
```csharp
// AbilityResolver.cs
public static int ResolveHolyHeal(DiceRoller dice, int presencaMod)
    => Math.Max(0, dice.Roll(6) + presencaMod);
```
Alternatively, clamp at the call site in `ExecuteHolyHeal`:
```csharp
int heal = Math.Max(0, AbilityResolver.ResolveHolyHeal(...));
```

---

### WR-02: Fumble path — HasActed is not set, enabling a second action after self-damage

**File:** `Scripts/Combat/CombatManager.cs:619-627`
**Issue:** When `r.IsFumble` is true, `ApplyDamageToPlayer` is called and the method returns early (`if (_state.Phase is TurnPhase.Defeat) return;`) only if the player died. If the player survives a fumble, execution falls through past the `if (r.IsHit)` / `else` branches and reaches `_state.HasActed = true` at line 657 — this is correct. **However**, the early-return guard on line 626 only covers the defeat case. If the player survives the fumble, control drops into the `else if (r.IsHit)` check at line 629 — but `r.IsHit` is `false` when `r.IsFumble` is `true` (line 54: `isHit = isCrit || (!isFumble && ...)`), so it falls to the miss branch (line 641-644), which emits a spurious `AttackResolved` miss signal on the enemy position instead of having already emitted on the player position. The player also sees a second floating label (miss) on the enemy.

**Fix:** Add an explicit `return` after processing the fumble so the miss branch is not entered:
```csharp
if (r.IsFumble)
{
    ApplyDamageToPlayer(r.Damage);
    EmitSignal(SignalName.AttackResolved,
        _player.GlobalPosition, r.Damage, false, false, true, true);
    if (_state.Phase is TurnPhase.Defeat) return;
    _state.HasActed = true;   // <-- set here, then return
    return;
}
```

---

### WR-03: OrcFury activates `_nextAttackDamageBonus` but buff clears on death/flee without attacking

**File:** `Scripts/Combat/CombatManager.cs:405-413`
**Issue:** `OnOrcFuryPressed` immediately resolves the d4 roll and stores it in `_nextAttackDamageBonus`. `ConsumeAbility` is also called immediately, marking it used for this combat. If the player subsequently flees (OnFleePressed) or the enemy kills the player before the player attacks, the d4 roll is lost and the ability slot is consumed — i.e., Furia Orc is spent for nothing. The `Initialize` reset at line 161-163 clears the bonus for the next combat, so there is no cross-combat contamination, but within the same combat the Orc loses the resource without benefit.

This is a design-accuracy issue: the Guri rulebook states the ability grants +1d4 on the next attack. If the attack never happens, the resource should arguably not be consumed. The current implementation is strictly "use-or-lose-it on activation."

**Fix (if rules require the resource only be spent on actual attack):** Delay `ConsumeAbility("Fúria Orc")` until `ExecutePlayerAttack` is called with a non-zero `_nextAttackDamageBonus`:
```csharp
// OnOrcFuryPressed: mark pending but do not consume
_nextAttackDamageBonus += AbilityResolver.ResolveMeleeDamageBonus(_dice, 0, 4);
// Do NOT ConsumeAbility here

// ExecutePlayerAttack: consume on actual use
if (_nextAttackDamageBonus > 0)
    ConsumeAbility("Fúria Orc");
```
If "activation = consumption" is the intended design, document it explicitly and the issue can be downgraded to Info.

---

### WR-04: Reaction window opened but `_reactionAbilityButton` state can mismatch when `CanUseReaction` returns true for wrong race

**File:** `Scripts/Combat/CombatManager.cs:747-749` and `Scripts/UI/CombatHUD.cs:452-469`
**Issue:** `CanUseReaction` (line 675-681) returns `true` for Elfo if "Reflexo Elfico" use < 1, OR for Anao if "Corpo de Pedra" use < 1. The `ReactionWindowOpened` signal is emitted with the raw `r.Roll` and `r.IsHit` values. In `CombatHUD.OnReactionWindowOpened`, the button is configured by checking `GameState.Instance.Character?.Race?.Name`. This is fine.

However, `OnReactionAbilityPressed` in `CombatHUD` (line 236-241) also reads the race at press-time. If `GameState.Instance.Character` is `null` at press-time (e.g., scene teardown race), `race` will be null and `method` defaults to `"OnReactionStoneBodyPressed"` — calling the Anao reaction for a non-Anao character. The null-path in the ternary on line 240 falls through to `"OnReactionStoneBodyPressed"` for any race that is not "Elfo", including null.

**Fix:**
```csharp
private void OnReactionAbilityPressed()
{
    var race = GameState.Instance.Character?.Race?.Name;
    if (race == null) return; // safety: no character, no reaction
    string method = race == "Elfo"
        ? "OnReactionElvenReflexesPressed"
        : "OnReactionStoneBodyPressed";
    _combatManager!.Call(method);
}
```

---

### WR-05: `EndTargeting` resets `_targetingMode` to `None` unconditionally — double-reset in `_Input` leaves mode stale on miss-click

**File:** `Scripts/Combat/CombatManager.cs:207-210` and `317-322`
**Issue:** In `_Input`, when `_awaitingTarget` is true, the code calls `EndTargeting()` first (which sets `_targetingMode = None` and emits `TargetingChanged(false)`), then reads `mode` from the already-saved `var mode = _targetingMode` — wait, actually `mode` is captured on line 208 before `EndTargeting()` is called on line 209. That part is correct.

But `EndTargeting` itself (line 317-322) also sets `_targetingMode = None` at line 320. Then on line 210, `_targetingMode = TargetingMode.None` is set again redundantly. This is harmless but is also the source of a subtle bug: `EndTargeting` is also callable from outside `_Input` (currently it is private, so only within the class). If `EndTargeting` is called when `_awaitingTarget` is already false (the early return at line 318 catches this), the mode is not reset. This means if a caller calls `EndTargeting` without having set `_awaitingTarget`, `_targetingMode` can remain non-None. Currently no such path exists, but the invariant is fragile.

More concretely: `OnAttackPressed`, `OnPowerfulStrikePressed`, `OnHolyHealPressed`, `OnSimpleSpellPressed`, `OnStrongSpellPressed` all set `_awaitingTarget = true` without checking if it was already true. If the player somehow triggers two ability buttons in quick succession (not possible in normal UI flow since buttons require CanAct checks, but possible in tests or via keyboard shortcut mapping), the second press overwrites `_targetingMode` but `EndTargeting` is already guarded by `_awaitingTarget` — which is already true. The old mode is silently discarded and `TargetingChanged(false)` is never emitted for the previous activation.

**Fix:** Add a guard at the entry of all targeting methods:
```csharp
public void OnPowerfulStrikePressed()
{
    if (_awaitingTarget) return; // already in targeting mode
    // ...
}
```
Apply the same guard to all five `On*Pressed` methods that set `_awaitingTarget`.

---

## Info

### IN-01: `CombatState.ResetCombatAbilities` does not reset `SimpleSpellsRemaining` or `StrongSpellsRemaining` — magic counters leak across combats if `RestLong` is never called

**File:** `Scripts/Systems/CombatState.cs:23`
**Issue:** The comment is accurate: spell counters are `ResetOn.LongRest`, not `ResetOn.Combat`. If the player fights 4 combats without a long rest, `SimpleSpellsRemaining` can reach 0 and stay there permanently until `RulesEngine.RestLong` is called. This is by design. However, `CombatState` initializes `SimpleSpellsRemaining = 3` and `StrongSpellsRemaining = 1` only at object construction (line 8-9). If `GameState` reuses the same `CombatState` instance across sessions (persisted to disk), the initial values are only set once ever. This is intentional but should be verified when serialization is added: loading a saved file should restore the correct remaining counts, not reset them to 3/1.

**Fix:** No code change required now. Add a TODO comment:
```csharp
// TODO (Phase 8 / serialization): ensure SimpleSpellsRemaining and StrongSpellsRemaining
// are serialized and deserialized correctly; default init values apply only to new games.
```

---

### IN-02: `CombatHUD.UpdateSpellLabels` adds spell names to `_usedThisCombat` when count reaches 0, but `OnAbilityReset` clears `_usedThisCombat` before calling `UpdateSpellLabels` — spell buttons remain enabled even when exhausted after combat reset

**File:** `Scripts/UI/CombatHUD.cs:384-396` and `402-420`
**Issue:** `OnAbilityReset` (line 383) clears `_usedThisCombat`, restores button states, then calls `UpdateSpellLabels` (line 395). `UpdateSpellLabels` (line 411, 419) adds the spell name to `_usedThisCombat` if the counter is 0. So after a long rest sets counts back to 3/1, the buttons are correctly enabled. However if a new combat starts without a long rest and `SimpleSpellsRemaining == 0`, `OnAbilityReset` is emitted by `Initialize`, which calls `ResetCombatAbilities` (only clears `AbilityUsesRemaining`, not spell counts), then `OnAbilityReset` in HUD clears `_usedThisCombat`, then `UpdateSpellLabels` sees count=0 and re-adds to `_usedThisCombat`, disabling the button. This is actually correct behavior.

The real issue is that `SetAbilityRowEnabled(true)` on `PlayerTurnStarted` (line 437-440) also checks `_usedThisCombat` — so the flow is consistent. No bug here, just a non-obvious interaction worth documenting.

**Fix:** Add a comment in `SetAbilityRowEnabled` noting the spell entry is populated by `UpdateSpellLabels`:
```csharp
// Note: spell ability names ("Magia Simples", "Magia Forte") are added to _usedThisCombat
// by UpdateSpellLabels when their counters reach 0. This correctly prevents re-enabling them.
```

---

### IN-03: `GetActionButton` falls back to `new Button()` on not-found — silently swallows wiring errors

**File:** `Scripts/UI/CombatHUD.cs:308-316`
**Issue:** If a button label is not found (e.g., scene not correctly wired or label string changed), `GetActionButton` logs an error via `GD.PushError` but returns a freshly allocated `Button` that is never added to the scene. The lambda subscriptions in `ConnectSignals` (lines 300-303) then attach to this orphan button — which will never fire. The bug would be silent during gameplay: clicking "Atacar" does nothing, no crash.

**Fix:** Return `null` and let the caller throw, or use `GetNode` with a required path instead of searching by text:
```csharp
private Button GetActionButton(string label)
{
    foreach (var child in _actionButtons.GetChildren())
        if (child is Button btn && btn.Text == label) return btn;
    throw new System.InvalidOperationException($"CombatHUD: botão '{label}' não encontrado");
}
```

---

### IN-04: `WorldScene.PlaceRandomObstacles` uses `new Random(42)` — fixed seed exposed as a named constant would aid readability and future changeability

**File:** `Scripts/World/WorldScene.cs:137`
**Issue:** The literal `42` is a magic number. The comment explains the intent ("Seed fixa 42 garante reproducibilidade durante dev") but a named constant would make it easier to change for release:

**Fix:**
```csharp
private const int ObstacleSeed = 42; // fixa para reproducibilidade durante dev (Pitfall 4)

private void PlaceRandomObstacles()
{
    var rng = new Random(ObstacleSeed);
    // ...
}
```

---

_Reviewed: 2026-06-27_
_Reviewer: Claude (gsd-code-reviewer)_
_Depth: standard_
