---
phase: 3
slug: cria-o-de-personagem-ui
status: draft
nyquist_compliant: false
wave_0_complete: false
created: 2026-06-24
---

# Phase 3 — Validation Strategy

> Per-phase validation contract for feedback sampling during execution.

---

## Test Infrastructure

| Property | Value |
|----------|-------|
| **Framework** | xUnit 2.* em .NET 9.0 |
| **Config file** | `Tests/RuptureBroken.Tests.csproj` |
| **Quick run command** | `dotnet test Tests/` |
| **Full suite command** | `dotnet test Tests/` |
| **Estimated runtime** | ~5 seconds (37 testes existentes) |

---

## Sampling Rate

- **After every task commit:** Run `dotnet test Tests/`
- **After every plan wave:** Run `dotnet test Tests/`
- **Before `/gsd-verify-work`:** Full suite must be green (37+ testes)
- **Max feedback latency:** ~5 seconds

---

## Per-Task Verification Map

| Task ID | Plan | Wave | Requirement | Threat Ref | Secure Behavior | Test Type | Automated Command | File Exists | Status |
|---------|------|------|-------------|------------|-----------------|-----------|-------------------|-------------|--------|
| 3-W0-01 | W0 | 0 | CHAR-01, CHAR-02, CHAR-04 | — | N/A | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CharacterCreationFlow"` | ❌ W0 | ⬜ pending |
| 3-01-01 | 01 | 1 | CHAR-01 | — | N/A | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CharacterCreation"` | ❌ W0 | ⬜ pending |
| 3-01-02 | 01 | 1 | CHAR-02 | — | N/A | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CharacterCreation"` | ❌ W0 | ⬜ pending |
| 3-01-03 | 01 | 1 | CHAR-03 | T-V5 | Distribuição de pontos rejeita soma > 5 ou valor fora [-1, +3] | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CharacterDataTests"` | ✅ | ⬜ pending |
| 3-01-04 | 01 | 1 | CHAR-04 | — | N/A | unit | `dotnet test Tests/ --filter "FullyQualifiedName~RulesEngineTests"` | ✅ | ⬜ pending |

*Status: ⬜ pending · ✅ green · ❌ red · ⚠️ flaky*

---

## Wave 0 Requirements

- [ ] `Tests/UI/CharacterCreationFlowTests.cs` — stubs para CHAR-01 (raça popula CharacterData), CHAR-02 (classe popula CharacterData + equipamento), CHAR-04 (SelectedSkills populado)
- [ ] Expandir `CharacterResource.FromData()`/`ToData()` para serializar `SelectedSkills` e `EquipmentItem` — cobertos indiretamente via round-trip test

*CHAR-03 e CHAR-04 parcialmente cobertos por testes existentes (`CharacterDataTests`, `RulesEngineTests`).*

---

## Manual-Only Verifications

| Behavior | Requirement | Why Manual | Test Instructions |
|----------|-------------|------------|-------------------|
| Wizard exibe HP/Defesa em tempo real ao mudar Vigor | CHAR-04 | Depende de Godot UI (Label nodes) | Abrir Godot, rodar cena, ajustar Vigor no passo de atributos, verificar Label atualiza sem confirmar |
| Botão Confirmar desabilitado quando pontos inválidos | CHAR-03 | Depende de Godot UI (Button.Disabled) | Abrir Godot, tentar distribuir 6 pontos, verificar botão permanece desabilitado |
| Fluxo completo raça→classe→atributos→perícias→confirmar sem crashes | CHAR-01..04 | Requer Godot runtime | Rodar cena CharacterCreation.tscn, completar cada passo, verificar transição para WorldScene |

---

## Validation Sign-Off

- [ ] All tasks have `<automated>` verify or Wave 0 dependencies
- [ ] Sampling continuity: no 3 consecutive tasks without automated verify
- [ ] Wave 0 covers all MISSING references
- [ ] No watch-mode flags
- [ ] Feedback latency < 10s
- [ ] `nyquist_compliant: true` set in frontmatter

**Approval:** pending
