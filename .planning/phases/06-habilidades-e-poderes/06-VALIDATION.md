---
phase: 06
slug: habilidades-e-poderes
status: draft
nyquist_compliant: false
wave_0_complete: false
created: 2026-06-27
---

# Phase 06 — Validation Strategy

> Per-phase validation contract for feedback sampling during execution.

---

## Test Infrastructure

| Property | Value |
|----------|-------|
| **Framework** | xUnit (projeto Tests/ separado) |
| **Config file** | Tests/Tests.csproj |
| **Quick run command** | `dotnet test Tests/ --filter "FullyQualifiedName~Ability"` |
| **Full suite command** | `dotnet test Tests/` |
| **Estimated runtime** | ~5 seconds (94 testes existentes + ~15 novos) |

---

## Sampling Rate

- **After every task commit:** Run `dotnet test Tests/ --filter "FullyQualifiedName~Ability"`
- **After every plan wave:** Run `dotnet test Tests/`
- **Before `/gsd-verify-work`:** Full suite must be green
- **Max feedback latency:** ~5 seconds

---

## Per-Task Verification Map

| Task ID | Plan | Wave | Requirement | Threat Ref | Secure Behavior | Test Type | Automated Command | File Exists | Status |
|---------|------|------|-------------|------------|-----------------|-----------|-------------------|-------------|--------|
| 06-01-01 | 01 | 1 | CLASS-01, CLASS-02, CLASS-03, CLASS-04, RACE-01, RACE-02, RACE-03, RACE-04 | — | N/A (local game logic) | unit | `dotnet test Tests/ --filter "FullyQualifiedName~AbilityResolver"` | ❌ W0 | ⬜ pending |
| 06-01-02 | 01 | 1 | CLASS-01, CLASS-02, CLASS-03, CLASS-04, RACE-01, RACE-02, RACE-03, RACE-04 | — | N/A | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CombatState"` | ❌ W0 | ⬜ pending |
| 06-02-01 | 02 | 2 | CLASS-01, CLASS-02, CLASS-03, CLASS-04, RACE-01, RACE-02 | T-06-03 | Async reativo emite ReactionWindowClosed em flee/derrota | integration (build) | `dotnet build` | ✅ | ⬜ pending |
| 06-02-02 | 02 | 2 | RACE-02, RACE-03 | T-06-03 | Janela reativa nunca trava; guards garantem emissão | integration (build) | `dotnet build` | ✅ | ⬜ pending |
| 06-03-01 | 03 | 3 | CLASS-01..04, RACE-01..04 | — | N/A | manual | Abrir CombatScene, verificar seção Habilidades visível | N/A | ⬜ pending |
| 06-03-02 | 03 | 3 | RACE-02, RACE-03 | — | N/A | manual | Simular turno inimigo, verificar janela reativa aparece | N/A | ⬜ pending |
| 06-03-03 | 03 | 3 | CLASS-03 (magias) | — | N/A | manual | Usar descanso longo, verificar contadores resetam | N/A | ⬜ pending |

*Status: ⬜ pending · ✅ green · ❌ red · ⚠️ flaky*

---

## Wave 0 Requirements

- [ ] `Tests/Abilities/AbilityResolverTests.cs` — cobre CLASS-01 a CLASS-04, RACE-01 a RACE-04 (criado no Plan 01 Task 1)
- [ ] `Tests/Systems/CombatStateResetTests.cs` — cobre D-15, D-16, D-17 (criado no Plan 01 Task 2)
- [ ] `Scripts/Abilities/AbilityResolver.cs` — POCO puro sem Godot; prerequisito para os testes acima

*Framework xUnit já instalado; Tests.csproj já configurado com 94 testes passando.*

---

## Manual-Only Verifications

| Behavior | Requirement | Why Manual | Test Instructions |
|----------|-------------|------------|-------------------|
| Seção Habilidades visível no HUD | CLASS-01..04, RACE-01..04 | Godot UI — sem headless render | Abrir projeto, iniciar combate, verificar painel "Habilidades" abaixo da ActionButtons |
| Botões desabilitam após uso | CLASS-01..04, RACE-01..04 | State visual — não testável sem Godot | Usar habilidade, verificar botão fica cinza com "(Usado)" |
| Janela reativa congela turno do inimigo | RACE-02, RACE-03 | async flow com UI — não testável headless | Aguardar ataque inimigo, verificar pausa + botões reativos aparecem |
| Reset de magias no descanso longo | CLASS-03 | WorldScene + GameState integração | Usar todas as magias, descansar longo, verificar contadores voltam a 3/3 e 1/1 |

---

## Validation Sign-Off

- [ ] All tasks have `<automated>` verify or Wave 0 dependencies
- [ ] Sampling continuity: no 3 consecutive tasks without automated verify
- [ ] Wave 0 covers all MISSING references (AbilityResolver.cs + 2 test files)
- [ ] No watch-mode flags
- [ ] Feedback latency < 10s
- [ ] `nyquist_compliant: true` set in frontmatter

**Approval:** pending
