---
phase: 8
slug: demo-jog-vel
status: draft
nyquist_compliant: false
wave_0_complete: false
created: 2026-06-29
---

# Phase 8 — Validation Strategy

> Per-phase validation contract for feedback sampling during execution.

---

## Test Infrastructure

| Property | Value |
|----------|-------|
| **Framework** | xUnit 2.x (.NET) |
| **Config file** | `Tests/Tests.csproj` |
| **Quick run command** | `dotnet test Tests/ --no-build` |
| **Full suite command** | `dotnet test Tests/` |
| **Estimated runtime** | ~10 seconds |

---

## Sampling Rate

- **After every task commit:** Run `dotnet test Tests/ --no-build`
- **After every plan wave:** Run `dotnet test Tests/`
- **Before `/gsd-verify-work`:** Full suite must be green
- **Max feedback latency:** 10 seconds

---

## Per-Task Verification Map

| Task ID | Plan | Wave | Requirement | Threat Ref | Secure Behavior | Test Type | Automated Command | File Exists | Status |
|---------|------|------|-------------|------------|-----------------|-----------|-------------------|-------------|--------|
| 08-01-01 | 01 | 1 | SETUP-01 | — | N/A | unit | `dotnet test Tests/ --filter SaveManagerTests` | ❌ W0 | ⬜ pending |
| 08-01-02 | 01 | 1 | SETUP-02 | — | N/A | unit | `dotnet test Tests/ --filter GameStateTests` | ❌ W0 | ⬜ pending |
| 08-02-01 | 02 | 2 | CHAR-01 | — | N/A | manual | Run game, verify 3 slots display correctly in MainMenu | ✅ | ⬜ pending |
| 08-03-01 | 03 | 3 | MAP-01 | — | N/A | manual | Verify 7 enemies placed in WorldScene with correct tiers | ✅ | ⬜ pending |
| 08-04-01 | 04 | 4 | SETUP-03 | — | N/A | manual | Verify tiles render correctly in editor and runtime | ✅ | ⬜ pending |
| 08-05-01 | 05 | 5 | SETUP-01 | — | N/A | manual | Verify SFX play on hit/miss/heal/death | ✅ | ⬜ pending |
| 08-06-01 | 06 | 6 | SETUP-01 | — | N/A | manual | Build Windows .exe runs outside Godot editor | ✅ | ⬜ pending |

*Status: ⬜ pending · ✅ green · ❌ red · ⚠️ flaky*

---

## Wave 0 Requirements

- [ ] `Tests/SaveManagerTests.cs` — stubs para SaveManager (3 slots, save/load/overwrite)
- [ ] `Tests/GameStateTests.cs` — stubs para campos expandidos (CurrentSlot, FirstLaunch, posição)

*Existing xUnit infrastructure (147 tests) covers all other phase requirements — Wave 0 adds only save system tests.*

---

## Manual-Only Verifications

| Behavior | Requirement | Why Manual | Test Instructions |
|----------|-------------|------------|-------------------|
| Fluxo completo sem instrução | Critério 1 | Requer interação humana em toda a cadeia de cenas | Criar personagem → explorar → combater → vencer; sem ler instruções |
| Fidelidade às regras Guri | Critério 2 | Verificação semântica contra vault | Checar rolagens, stats inimigos, habilidades vs sistema-guri.md |
| Build Windows standalone | Critério 3 | Requer SO Windows sem Godot instalado | Executar .exe em máquina sem Godot; verificar que roda |
| Sprites visualmente corretos | D-01/D-02 | Inspecção visual no editor | Abrir WorldScene e CombatScene no editor; verificar sprites por raça/tier |
| SFX audível no contexto | D-20 | Verificação auditiva | Jogar combate; verificar hit, miss, heal, morte têm som |
| Acampamento interação E | D-11/D-12 | Runtime behavior | Aproximar do acampamento; pressionar E; verificar descanso longo ativa |

---

## Validation Sign-Off

- [ ] All tasks have `<automated>` verify or Wave 0 dependencies
- [ ] Sampling continuity: no 3 consecutive tasks without automated verify
- [ ] Wave 0 covers all MISSING references
- [ ] No watch-mode flags
- [ ] Feedback latency < 10s
- [ ] `nyquist_compliant: true` set in frontmatter

**Approval:** pending
