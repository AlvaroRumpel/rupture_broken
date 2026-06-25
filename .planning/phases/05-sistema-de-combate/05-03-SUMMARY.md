---
phase: 05-sistema-de-combate
plan: "03"
subsystem: UI
tags: [combat-ui, floating-label, tween, hud, signals]
dependency_graph:
  requires: [05-01]
  provides: [FloatingLabel, CombatHUD]
  affects: [05-04]
tech_stack:
  added: []
  patterns: [Godot Tween animate modulate+position, programmatic UI without .tscn, signal wiring via Callable.From]
key_files:
  created:
    - Scripts/UI/FloatingLabel.cs
    - Scripts/UI/CombatHUD.cs
  modified: []
decisions:
  - "FloatingLabel usa Label (não Label2D) com GlobalPosition no mundo — compat com CanvasLayer e Node2D como pai"
  - "CombatHUD construído programaticamente sem .tscn — consistente com placeholder pattern do projeto"
  - "Lista de iniciativa armazenada como List<string> para expansão com múltiplos inimigos em Phase 7"
  - "GetActionButton() busca por Text para evitar dependência de índice de filho — mais robusto"
metrics:
  duration: "~15min"
  completed_date: "2026-06-25"
  tasks_completed: 2
  tasks_total: 2
  files_created: 2
  files_modified: 0
---

# Phase 5 Plan 03: Camada Visual do Combate (FloatingLabel + CombatHUD) Summary

**One-liner:** FloatingLabel via Tween com 6 cores distintas por tipo de evento e CombatHUD com 4 botões, HP/turno/iniciativa, consumindo signals do CombatManager via CombatSignals.

## What Was Built

Dois arquivos novos em `Scripts/UI/`:

### FloatingLabel.cs

`FloatingLabel : Label` — label flutuante para feedback visual de combate (D-12, D-13, D-15).

- `Spawn(Node parent, string text, Color color, Vector2 worldPos, bool large)` — fábrica estática que cria o label, o adiciona como filho do `parent`, e anima via Tween: `global_position` sobe 50px e `modulate` faz fade-out para alpha 0 em 0.5s, com `QueueFree` no callback.
- `ProcessModeEnum.Always` — label não para se o jogo pausar (Pitfall 6 do RESEARCH).
- Modulate animado completo (não sub-property) para evitar falha de path (A4 do RESEARCH).
- `ShowAttack(Node worldParent, Vector2 worldPos, int amount, bool isCrit, bool isMiss, bool isSelfDamage, bool targetIsPlayer)` — conveniência que escolhe texto+cor: MISS cinza, auto-dano laranja, crítico dourado (large=true), dano no jogador vermelho, dano no inimigo amarelo.
- Rolagem do d20 **nunca** exposta — apenas o outcome (T-05-10, D-20/D-23).

Paleta de cores:

| Constante | Cor | Uso |
|-----------|-----|-----|
| `DamageToEnemy` | Amarelo `(1, 0.85, 0.2)` | Dano causado ao inimigo |
| `DamageToPlayer` | Vermelho `(0.9, 0.2, 0.2)` | Dano recebido pelo jogador |
| `Crit` | Dourado `(1, 0.78, 0)` | Crítico (também usa `large=true`) |
| `Miss` | Cinza `(0.7, 0.7, 0.7)` | MISS |
| `SelfDamage` | Laranja `(1, 0.5, 0.1)` | Auto-dano Natural 1 |
| `Heal` | Verde `(0.3, 0.9, 0.3)` | Cura (usado via Spawn direto) |

### CombatHUD.cs

`CombatHUD : Control` — HUD de combate construído programaticamente.

**API pública para Plan 04:**

```csharp
public void Bind(Node combatManager, Node2D worldParent)
```

Chame `Bind` após adicionar `CombatHUD` à cena (tipicamente no `UILayer` ou `WorldScene`). O método:
1. Guarda referências ao `CombatManager` e ao `worldParent` (Node2D do mundo para posicionar FloatingLabels).
2. Conecta 6 signals via `Callable.From`:
   - `CombatSignals.PlayerTurnStarted` → `OnPlayerTurnStarted`
   - `CombatSignals.EnemyTurnStarted` → `OnEnemyTurnStarted`
   - `CombatSignals.HpChanged` → `OnHpChanged(int, int)`
   - `CombatSignals.InitiativeRolled` → `OnInitiativeRolled(bool)`
   - `CombatSignals.CombatEnded` → `OnCombatEnded(bool)`
   - `"AttackResolved"` → `OnAttackResolved(Vector2, int, bool, bool, bool, bool)`
3. Conecta os 4 botões ao CombatManager via `combatManager.Call("OnXxxPressed")`.

**Comportamento dos handlers:**

| Signal | Handler | Comportamento |
|--------|---------|---------------|
| PlayerTurnStarted | `OnPlayerTurnStarted` | `_actionButtons.Visible = true`; `_turnLabel.Text = "SEU TURNO"` |
| EnemyTurnStarted | `OnEnemyTurnStarted` | `_actionButtons.Visible = false`; `_turnLabel.Text = "TURNO DO INIMIGO"` |
| HpChanged(int, int) | `OnHpChanged` | Atualiza `_playerHpLabel` e `_enemyHpLabel` |
| InitiativeRolled(bool) | `OnInitiativeRolled` | Monta `_initiativeLabel.Text` de `List<string>` (ex: "Iniciativa: Você → Inimigo") |
| CombatEnded(bool) | `OnCombatEnded` | Oculta botões; `_turnLabel` = "VITÓRIA" ou "FIM" (popups reais no Plan 04) |
| AttackResolved(...) | `OnAttackResolved` | Delega para `FloatingLabel.ShowAttack(...)` |

**Botões de ação (D-01, D-02):**

| Botão | Método chamado |
|-------|---------------|
| Atacar | `OnAttackPressed` |
| Descanso Curto | `OnRestShortPressed` |
| Fugir | `OnFleePressed` |
| Confirmar Ação | `OnConfirmActionPressed` |

Botões ocultos por padrão em `_Ready` — aparecem apenas em `OnPlayerTurnStarted` (defesa em profundidade T-05-09; CombatManager valida fase internamente também).

## Tasks Completed

| Task | Name | Commit | Files |
|------|------|--------|-------|
| 1 | FloatingLabel — texto flutuante com Tween | 015e345 | Scripts/UI/FloatingLabel.cs |
| 2 | CombatHUD — botões, HP/turno/iniciativa, signal wiring | 4d3f981 | Scripts/UI/CombatHUD.cs |

## Verification

- Build `dotnet build rupture_broken.csproj` — **Build succeeded. 0 Warnings. 0 Errors.**
- FloatingLabel nunca exibe o valor do d20 — apenas outcome (rolagem oculta preservada).
- Botões ocultos por padrão em `_Ready`; visíveis apenas em `OnPlayerTurnStarted`.
- Plano não modificou nenhum arquivo fora de `Scripts/UI/` — zero overlap com Plan 02 (`Scripts/Combat/`).
- 6 signals conectados: 5 via `CombatSignals.*` + 1 literal `"AttackResolved"`.

## Deviations from Plan

None — plan executed exactly as written.

## Known Stubs

- `OnCombatEnded`: exibe texto "VITÓRIA"/"FIM" no `_turnLabel` mas não abre popup modal — popups de vitória/derrota são responsabilidade do Plan 04 (documentado no plano).

## Threat Surface Scan

Nenhuma superfície nova não contemplada no threat model do plano.

| Ameaça | Mitigação aplicada |
|--------|--------------------|
| T-05-09: botão clicado fora do turno | `_actionButtons.Visible = false` em `OnEnemyTurnStarted` + CombatManager valida fase |
| T-05-10: exibir valor do d20 | `ShowAttack` recebe apenas `amount/isCrit/isMiss` — nunca o roll bruto |
| T-05-11: Tween acumula labels sem liberar | `QueueFree` no `TweenCallback` após 0.5s |

## Self-Check

Arquivos criados verificados:

- `Scripts/UI/FloatingLabel.cs` — FOUND
- `Scripts/UI/CombatHUD.cs` — FOUND

Commits verificados:

- `015e345` feat(05-03): FloatingLabel — FOUND
- `4d3f981` feat(05-03): CombatHUD — FOUND

## Self-Check: PASSED
