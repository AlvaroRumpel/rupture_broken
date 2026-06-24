---
phase: 4
slug: mapa-isom-trico
status: draft
nyquist_compliant: false
wave_0_complete: false
created: 2026-06-24
---

# Phase 4 — Validation Strategy

> Per-phase validation contract for feedback sampling during execution.

---

## Test Infrastructure

| Property | Value |
|----------|-------|
| **Framework** | xUnit 2.x (.NET 9) |
| **Config file** | `Tests/RuptureBroken.Tests.csproj` |
| **Quick run command** | `dotnet test Tests/ --filter "FullyQualifiedName~EnemyData"` |
| **Full suite command** | `dotnet test Tests/` |
| **Estimated runtime** | ~5 seconds |

---

## Sampling Rate

- **After every task commit:** Run `dotnet test Tests/ --filter "FullyQualifiedName~EnemyData"`
- **After every plan wave:** Run `dotnet test Tests/`
- **Before `/gsd-verify-work`:** Full suite must be green
- **Max feedback latency:** 10 seconds

---

## Per-Task Verification Map

| Task ID | Plan | Wave | Requirement | Threat Ref | Secure Behavior | Test Type | Automated Command | File Exists | Status |
|---------|------|------|-------------|------------|-----------------|-----------|-------------------|-------------|--------|
| 4-01-01 | 01 | 0 | MAP-02 | — | N/A | unit | `dotnet test Tests/ --filter "FullyQualifiedName~EnemyDataTests"` | ❌ W0 | ⬜ pending |
| 4-01-02 | 01 | 0 | MAP-01 | — | N/A | unit (opcional) | `dotnet test Tests/ --filter "FullyQualifiedName~PlayerColorMappingTests"` | ❌ W0 | ⬜ pending |
| 4-01-03 | 01 | 1 | MAP-01 | — | N/A | manual | — (TileSet source manual no editor) | — | ⬜ pending |
| 4-01-04 | 01 | 1 | MAP-01 | — | N/A | manual | — (geração procedural do mapa) | — | ⬜ pending |
| 4-01-05 | 01 | 1 | MAP-01 | — | N/A | manual | — (PlayerController cor + flip) | — | ⬜ pending |
| 4-01-06 | 01 | 2 | MAP-02 | — | N/A | manual | — (EnemyController + Area2D aggro) | — | ⬜ pending |
| 4-01-07 | 01 | 2 | MAP-02 | — | N/A | manual | — (Signal CombatTriggered + freeze player) | — | ⬜ pending |

*Status: ⬜ pending · ✅ green · ❌ red · ⚠️ flaky*

---

## Wave 0 Requirements

- [ ] `Tests/Systems/EnemyDataTests.cs` — stubs para stats de `EnemyData.Fraco` (MAP-02 via dados)
- [ ] `Tests/Character/PlayerColorMappingTests.cs` — cobre D-11 (cor por raça) — opcional
- [ ] Verificar `Tests/RuptureBroken.Tests.csproj` inclui `Scripts/Systems/EnemyData.cs`

*Nota: Não há Wave 0 de editor Godot — TileSet sources é task manual obrigatória antes da geração procedural.*

---

## Manual-Only Verifications

| Behavior | Requirement | Why Manual | Test Instructions |
|----------|-------------|------------|-------------------|
| Personagem se move sem atravessar obstáculos | MAP-01 | Requer engine Godot (CharacterBody2D + MoveAndSlide) | Executar jogo, mover com WASD, verificar colisão com tiles de parede |
| Câmera segue com smooth e zoom por scroll | MAP-01 | Camera2D node Godot | Executar jogo, mover personagem, testar scroll do mouse para zoom |
| Area2D detecta entrada do jogador | MAP-02 | Area2D signal Godot | Caminhar até inimigo, verificar GD.Print no output e player para |
| Y-sort visual correto (inimigo atrás/na frente de obstáculos) | MAP-01 | Inspeção visual | Mover personagem na diagonal em relação ao inimigo, verificar sobreposição correta |
| TileSet com tiles de piso e parede criados no editor | MAP-01 | Editor Godot (Wave 0) | Abrir IsoTileSet.tres no painel TileSet, verificar source ID 0 (piso) e 1 (parede) |

---

## Validation Sign-Off

- [ ] All tasks have `<automated>` verify or Wave 0 dependencies
- [ ] Sampling continuity: no 3 consecutive tasks without automated verify
- [ ] Wave 0 covers all MISSING references
- [ ] No watch-mode flags
- [ ] Feedback latency < 10s
- [ ] `nyquist_compliant: true` set in frontmatter

**Approval:** pending
