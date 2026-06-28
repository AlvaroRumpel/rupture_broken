---
phase: 7
slug: inimigos-e-ai
status: draft
nyquist_compliant: false
wave_0_complete: false
created: 2026-06-28
---

# Phase 7 — Validation Strategy

> Per-phase validation contract for feedback sampling during execution.

---

## Test Infrastructure

| Property | Value |
|----------|-------|
| **Framework** | xUnit (RuptureBroken.Tests.csproj) |
| **Config file** | `Tests/RuptureBroken.Tests.csproj` |
| **Quick run command** | `dotnet test Tests/ --filter "FullyQualifiedName~EnemyDataTests or FullyQualifiedName~MultiEnemyTests"` |
| **Full suite command** | `dotnet test Tests/` |
| **Estimated runtime** | ~10 seconds |

---

## Sampling Rate

- **After every task commit:** Run `dotnet test Tests/ --filter "FullyQualifiedName~EnemyDataTests or FullyQualifiedName~MultiEnemyTests"`
- **After every plan wave:** Run `dotnet test Tests/`
- **Before `/gsd-verify-work`:** Full suite must be green
- **Max feedback latency:** ~10 seconds

---

## Per-Task Verification Map

| Task ID | Plan | Wave | Requirement | Threat Ref | Secure Behavior | Test Type | Automated Command | File Exists | Status |
|---------|------|------|-------------|------------|-----------------|-----------|-------------------|-------------|--------|
| 07-01-01 | 01 | 1 | ENEMY-01 | — | N/A | unit/tdd | `dotnet test Tests/ --filter "FullyQualifiedName~EnemyDataTests"` | ❌ W0 (expandir) | ⬜ pending |
| 07-01-02 | 01 | 1 | ENEMY-02 | — | N/A | unit/tdd | `dotnet test Tests/ --filter "FullyQualifiedName~MultiEnemyTests"` | ❌ W0 (criar) | ⬜ pending |
| 07-02-01 | 02 | 2 | ENEMY-01 | — | N/A | headless build | `"C:\Program Files\Godot_v4.7\Godot.exe" --path . --headless --quit` | N/A | ⬜ pending |
| 07-02-02 | 02 | 2 | ENEMY-01 | — | N/A | headless build | `"C:\Program Files\Godot_v4.7\Godot.exe" --path . --headless --quit` | N/A | ⬜ pending |
| 07-03-01 | 03 | 3 | ENEMY-02 | — | N/A | unit | `dotnet test Tests/ --filter "FullyQualifiedName~MultiEnemyTests"` | ❌ W0 (criar) | ⬜ pending |
| 07-03-02 | 03 | 3 | ENEMY-02 | — | N/A | unit + build | `dotnet test Tests/` | N/A | ⬜ pending |
| 07-04-01 | 04 | 4 | ENEMY-02 | — | N/A | headless build | `"C:\Program Files\Godot_v4.7\Godot.exe" --path . --headless --quit` | N/A | ⬜ pending |
| 07-04-02 | 04 | 4 | ENEMY-02 | — | N/A | manual/checkpoint | Rodada completa no Godot editor | N/A | ⬜ pending |

*Status: ⬜ pending · ✅ green · ❌ red · ⚠️ flaky*

---

## Wave 0 Requirements

- [ ] `Tests/Systems/EnemyDataTests.cs` — expandir com casos Médio/Forte/Chefe/ForTier (arquivo existe; adicionar novos test cases)
- [ ] `Tests/Combat/MultiEnemyTests.cs` — criar novo arquivo: iniciativa multi-enemy, empate jogador vence, remoção de mortos com cursor correto, AllEnemiesDead
- [ ] `Tests/Combat/CombatantDataTests.cs` — opcional: testar ordenação POCO da lista de iniciativa sem dependência Godot

---

## Manual-Only Verifications

| Behavior | Requirement | Why Manual | Test Instructions |
|----------|-------------|------------|-------------------|
| Fuga não remove triggerer do mapa; volta ao WorldScene | ENEMY-02 (D-16) | Envolve transição de cena e GameState no Godot runtime | No Godot editor: iniciar combate, usar Fugir, verificar que inimigo NÃO está em DefeatedEnemyIds e continua no WorldScene |
| Combate com 3 inimigos resolve sem travar ou crashar | ENEMY-02 | Loop async multi-enemy requer runtime Godot real | No Godot editor: iniciar combate com 3 inimigos (1 tier + 2 Fracos), jogar até vitória, verificar nenhum hang/crash |
| Lista de iniciativa no HUD mostra todos os combatentes com HP | ENEMY-02 (D-10) | Requer inspeção visual da UI em runtime | No Godot editor: verificar que CombatHUD exibe `[Nome] HP X/MaxX` para cada combatente; inimigos somem ao morrer |

---

## Validation Sign-Off

- [ ] All tasks have `<automated>` verify or Wave 0 dependencies
- [ ] Sampling continuity: no 3 consecutive tasks without automated verify
- [ ] Wave 0 covers all MISSING references
- [ ] No watch-mode flags
- [ ] Feedback latency < 10s
- [ ] `nyquist_compliant: true` set in frontmatter

**Approval:** pending
