---
phase: 5
slug: sistema-de-combate
status: draft
nyquist_compliant: false
wave_0_complete: false
created: 2026-06-25
---

# Phase 5 — Validation Strategy

> Per-phase validation contract for feedback sampling during execution.

---

## Test Infrastructure

| Property | Value |
|----------|-------|
| **Framework** | xUnit 2.x |
| **Config file** | `Tests/RuptureBroken.Tests.csproj` |
| **Quick run command** | `dotnet test Tests/ --filter "FullyQualifiedName~Combat"` |
| **Full suite command** | `dotnet test Tests/` |
| **Estimated runtime** | ~5 seconds (quick) / ~30 seconds (full) |

---

## Sampling Rate

- **After every task commit:** Run `dotnet test Tests/ --filter "FullyQualifiedName~Combat"`
- **After every plan wave:** Run `dotnet test Tests/`
- **Before `/gsd-verify-work`:** Full suite must be green
- **Max feedback latency:** 30 seconds

---

## Per-Task Verification Map

| Task ID | Plan | Wave | Requirement | Threat Ref | Secure Behavior | Test Type | Automated Command | File Exists | Status |
|---------|------|------|-------------|------------|-----------------|-----------|-------------------|-------------|--------|
| 05-01-01 | 01 | 1 | COMBAT-01, COMBAT-02 | T-05-01, T-05-02, T-05-03 | HP clamp ≥ 0; dano nunca negativo | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CombatLogicTests"` | ❌ Wave 0 | ⬜ pending |
| 05-01-02 | 01 | 1 | COMBAT-01 | T-05-04 | MovementBudget = Agilidade+2, não negativo | unit | `dotnet test Tests/ --filter "FullyQualifiedName~TurnStateTests"` | ❌ Wave 0 | ⬜ pending |
| 05-01-03 | 01 | 1 | COMBAT-02, DICE-02 | — | IsAdjacentTo 8 direções; NextStep não vai para parede | unit | `dotnet test Tests/ --filter "FullyQualifiedName~EnemyAITests"` | ❌ Wave 0 | ⬜ pending |
| 05-02-01 | 02 | 2 | COMBAT-01, COMBAT-02, DICE-02 | T-05-05, T-05-06 | Fase de turno bloqueia input indevido; HP não vai negativo | manual | Build headless Godot compila sem erro | N/A | ⬜ pending |
| 05-02-02 | 02 | 2 | REST-01 | T-05-07 | Descanso curto não ultrapassa MaxHp | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CombatLogicTests"` | ❌ Wave 0 | ⬜ pending |
| 05-03-01 | 03 | 2 | COMBAT-02, DICE-02 | — | FloatingLabel não persiste além de 1s | manual | Verificação visual — Label some após animação | N/A | ⬜ pending |
| 05-03-02 | 03 | 2 | COMBAT-01 | — | HUD mostra HP/turno corretamente | manual | Verificação visual — HUD atualiza em combate | N/A | ⬜ pending |
| 05-04-01 | 04 | 3 | COMBAT-01, COMBAT-02 | T-05-08, T-05-09 | OnCombatTriggered não executa fora do ExplorationMode | manual | Iniciar combate via aggro — CombatManager instanciado | N/A | ⬜ pending |
| 05-04-02 | 04 | 3 | COMBAT-02 | T-05-10 | Game Over reinicia cena; HP resetado | manual | HP ≤ 0 → tela Derrota → reload | N/A | ⬜ pending |
| 05-04-03 | 04 | 3 | REST-01 | T-05-11, T-05-12 | Descanso longo bloqueado em combate; limpa usos de habilidade | manual | Botão descanso longo só visível em ExplorationMode | N/A | ⬜ pending |

*Status: ⬜ pending · ✅ green · ❌ red · ⚠️ flaky*

---

## Wave 0 Requirements

- [ ] `Tests/Combat/CombatLogicTests.cs` — stubs para COMBAT-01 (iniciativa, empate), COMBAT-02 (acerto, crítico, falha crítica, auto-dano), REST-01 (cura curto, clampe de HP)
- [ ] `Tests/Combat/TurnStateTests.cs` — MovementBudget = Agilidade+2; CanMove/CanAct por fase
- [ ] `Tests/Combat/EnemyAITests.cs` — NextStep move em direção ao jogador; IsAdjacentTo 8 direções
- [ ] Adicionar ao `Tests/RuptureBroken.Tests.csproj`:
  ```xml
  <Compile Include="../Scripts/Combat/CombatLogic.cs" />
  <Compile Include="../Scripts/Combat/TurnState.cs" />
  <Compile Include="../Scripts/Combat/EnemyAI.cs" />
  ```

*DICE-01 e DICE-02 (DiceRoller): já cobertos em `Tests/Systems/DiceRollerTests.cs` — sem Wave 0 necessário.*

---

## Manual-Only Verifications

| Behavior | Requirement | Why Manual | Test Instructions |
|----------|-------------|------------|-------------------|
| Click-to-tile seleciona célula correta | COMBAT-01 | Depende de Godot runtime (TileMapLayer.LocalToMap) | Iniciar combate, clicar tile, verificar Player move para célula correta |
| Dano flutuante aparece/some | COMBAT-02 | Animação de Tween depende de Godot runtime | Atacar inimigo, verificar Label2D aparece com cor correta e some após ~0.5s |
| Inimigo move em direção ao jogador | COMBAT-02 | Pathfind depende de posição de tiles no runtime | Deixar turno inimigo ocorrer, verificar que ele se aproxima |
| Pop-up vitória fecha corretamente | COMBAT-02 | UI interativa depende de runtime Godot | Matar inimigo, fechar pop-up, verificar volta para ExplorationMode |

---

## Validation Sign-Off

- [ ] All tasks have `<automated>` verify or Wave 0 dependencies
- [ ] Sampling continuity: no 3 consecutive tasks without automated verify
- [ ] Wave 0 covers all MISSING references
- [ ] No watch-mode flags
- [ ] Feedback latency < 30s
- [ ] `nyquist_compliant: true` set in frontmatter

**Approval:** pending
