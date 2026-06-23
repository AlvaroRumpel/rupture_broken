---
phase: 2
slug: sistema-de-personagem
status: draft
nyquist_compliant: false
wave_0_complete: false
created: 2026-06-23
---

# Phase 2 — Validation Strategy

> Per-phase validation contract for feedback sampling during execution.

---

## Test Infrastructure

| Property | Value |
|----------|-------|
| **Framework** | xUnit 2.* |
| **Config file** | `Tests/RuptureBroken.Tests.csproj` |
| **Quick run command** | `dotnet test Tests/ --filter "FullyQualifiedName~Phase2"` |
| **Full suite command** | `dotnet test Tests/` |
| **Estimated runtime** | ~15 seconds |

---

## Sampling Rate

- **After every task commit:** Run `dotnet test Tests/`
- **After every plan wave:** Run `dotnet test Tests/`
- **Before `/gsd-verify-work`:** Full suite must be green
- **Max feedback latency:** 15 seconds

---

## Per-Task Verification Map

| Task ID | Plan | Wave | Requirement | Threat Ref | Secure Behavior | Test Type | Automated Command | File Exists | Status |
|---------|------|------|-------------|------------|-----------------|-----------|-------------------|-------------|--------|
| CHAR-01 | TBD | W0 | CHAR-01 | — | N/A | unit | `dotnet test Tests/ --filter "FullyQualifiedName~AbilityMetadataTests"` | ❌ Wave 0 | ⬜ pending |
| CHAR-02 | TBD | W0 | CHAR-02 | — | N/A | unit | `dotnet test Tests/ --filter "FullyQualifiedName~AbilityMetadataTests"` | ❌ Wave 0 | ⬜ pending |
| CHAR-03 | TBD | W0 | CHAR-03 | — | N/A | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CharacterDataTests"` | ❌ Wave 0 | ⬜ pending |
| CHAR-04 | TBD | W0 | CHAR-04 | — | N/A | unit | `dotnet test Tests/ --filter "FullyQualifiedName~RulesEngineTests"` | ❌ Wave 0 | ⬜ pending |
| DICE-01 | TBD | W0 | DICE-01 | — | N/A | unit | `dotnet test Tests/ --filter "FullyQualifiedName~DiceRollerTests"` | ✅ parcial | ⬜ pending |

*Status: ⬜ pending · ✅ green · ❌ red · ⚠️ flaky*

---

## Wave 0 Requirements

- [ ] `Tests/Character/CharacterDataTests.cs` — stubs para CHAR-03
- [ ] `Tests/Systems/RulesEngineTests.cs` — stubs para CHAR-04
- [ ] `Tests/Abilities/AbilityMetadataTests.cs` — stubs para CHAR-01, CHAR-02
- [ ] Adicionar `Roll_ThrowsForZeroSides` em `Tests/Systems/DiceRollerTests.cs` — DICE-01
- [ ] Adicionar todos os `Compile Include` novos em `Tests/RuptureBroken.Tests.csproj`

---

## Manual-Only Verifications

| Behavior | Requirement | Why Manual | Test Instructions |
|----------|-------------|------------|-------------------|
| CharacterResource.tres carrega no Godot Editor sem erros | CHAR-01 | Requer engine runtime | Abrir Godot, inspecionar resource no Inspector |

---

## Validation Sign-Off

- [ ] All tasks have `<automated>` verify or Wave 0 dependencies
- [ ] Sampling continuity: no 3 consecutive tasks without automated verify
- [ ] Wave 0 covers all MISSING references
- [ ] No watch-mode flags
- [ ] Feedback latency < 15s
- [ ] `nyquist_compliant: true` set in frontmatter

**Approval:** pending
