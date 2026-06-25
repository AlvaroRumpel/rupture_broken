---
phase: 05-sistema-de-combate
plan: "02"
subsystem: Combat
tags: [combat, turn-based, initiative, enemy-ai, advantage, rest, signals]
dependency_graph:
  requires: [05-01]
  provides: [CombatManager orquestrador completo]
  affects: [05-03, 05-04, Phase-6]
tech_stack:
  added: []
  patterns:
    - async void + SceneTreeTimer para delay nao-bloqueante (D-11)
    - Guard de fase em _UnhandledInput (T-05-06)
    - Clamp HP com Math.Max/Min (T-05-05)
    - SetAdvantage infra para Phase 6 (DICE-02)
key_files:
  created: []
  modified:
    - Scripts/Combat/CombatManager.cs
decisions:
  - "CombatManager implementado como Node Godot consumindo exclusivamente a camada POCO do Plan 01"
  - "Task 2 foi implementada junto com Task 1 no mesmo commit (8c61907) — arquivo completo de 468 linhas"
  - "Delay de turno inimigo usa async void + SceneTreeTimer (nunca Thread.Sleep)"
  - "Ataque do jogador usa dado fixo 1d6 (sem arma definida em Phase 5)"
  - "IsFumble causa auto-dano ao jogador mesmo com adjacencia (falha critica D-15)"
metrics:
  duration_minutes: 0
  completed_date: "2026-06-25T18:47:48Z"
  tasks_completed: 2
  files_modified: 1
---

# Phase 05 Plan 02: CombatManager — Orquestrador de Combate Completo

**One-liner:** CombatManager.cs (468 linhas) orquestra combate Guri completo: iniciativa unica, movimento por click, ataque com vantagem/desvantagem (DICE-02), turno do inimigo assincrono via EnemyAI, descanso curto clampado e fim de combate por vitoria/derrota/fuga.

## O que foi construido

`Scripts/Combat/CombatManager.cs` — Node Godot que orquestra o loop de combate turn-based consumindo exclusivamente a camada POCO do Plan 01 (CombatLogic, TurnState, EnemyAI).

### Signals emitidos (contrato para Plans 03/04)

| Signal | Assinatura | Consumidor |
|--------|-----------|------------|
| `PlayerTurnStarted` | `()` | Plan 03 (HUD) |
| `EnemyTurnStarted` | `()` | Plan 03 (HUD) |
| `HpChanged` | `(int playerHp, int enemyHp)` | Plan 03 (barras HP) |
| `InitiativeRolled` | `(bool playerFirst)` | Plan 03 (display iniciativa) |
| `CombatEnded` | `(bool playerWon)` | Plan 04 (popup vitoria/derrota/fuga) |
| `AdvantageChanged` | `(bool isPlayer, int state)` | Plan 03 (icone D-14), Phase 6 |
| **`AttackResolved`** | `(Vector2 worldPos, int amount, bool isCrit, bool isMiss, bool isSelfDamage, bool targetIsPlayer)` | **Plan 03 (label flutuante)** |

> **IMPORTANTE para Plan 03:** O signal `AttackResolved` NAO esta nas constantes de `CombatSignals.cs` — foi adicionado diretamente como `[Signal] delegate` no CombatManager. Plan 03 deve conectar via `combatManager.Connect("AttackResolved", ...)` ou typed accessor.

### API publica exposta

```csharp
// Inicializacao (chamada pela WorldScene — Plan 04)
public void Initialize(TileMapLayer tileMap, CharacterBody2D player, EnemyController enemy)

// Botoes do HUD (Plan 03 conecta)
public void OnConfirmActionPressed()   // encerra movimemento e tenta ataque
public void OnAttackPressed()          // ataca se adjacente e CanAct
public void OnRestShortPressed()       // cura 1d6, consome acao, EndPlayerTurn
public void OnFleePressed()            // CombatEnded(false) + LastCombatWasFlee=true

// Phase 6: habilidades que dao vantagem/desvantagem
public void SetAdvantage(bool isPlayer, CombatantAdvantage state)

// Plan 04: distinguir fuga de derrota real
public bool LastCombatWasFlee { get; private set; }
```

### SetAdvantage e flag LastCombatWasFlee

**SetAdvantage(bool isPlayer, CombatantAdvantage state):**
- Atualiza `_state.PlayerAdvantage` ou `_state.EnemyAdvantage`
- Emite `AdvantageChanged(isPlayer, (int)state)` para HUD desenhar icone D-14
- Em Phase 5 ninguem chama — infra pronta para Phase 6 sem alterar CombatManager

**LastCombatWasFlee:**
- `true` quando `OnFleePressed()` — nao e derrota, jogador fugiu
- `false` em vitoria ou derrota real (HP<=0)
- Plan 04 le este campo para exibir popup correto (fuga nao mostra tela de "voce morreu")

### Logica de combate implementada

**Task 1 — Inicializacao + movimento por click:**
- `Initialize()`: iniciativa unica `1d20+Agi vs 1d20` — empate favorece jogador
- `MovementBudget = agiMod + 2` (D-05)
- `_UnhandledInput`: click-to-move 1 tile adjacente por click, guard de fase (T-05-06)
- `SetPhysicsProcess(false)` no player para desabilitar WASD (Pitfall 3)

**Task 2 — Ataque, IA, descanso, fim de combate:**
- `PlayerAttack()`: requer adjacencia; usa `Forca` modifier; `ResolveAttack(atkMod, Def, 6, PlayerAdvantage)`
  - Nat1 (IsFumble): auto-dano 1d4 ao jogador (D-15)
  - Acerto: dano clampado `Math.Max(0, EnemyHp - damage)` (T-05-05)
  - Critico: dano dobrado via CombatLogic (COMBAT-02)
  - Emit `AttackResolved` em todos os casos (hit/miss/crit/fumble)
- `StartEnemyTurn()` async: `await SceneTreeTimer(TurnDelay)` → mover via `EnemyAI.NextStep` → atacar se adjacente → segundo delay → `BeginPlayerTurn()`
- `OnRestShortPressed()`: `RestShort()` = `1d6`; clamp `Math.Min(CurrentHp + healed, maxHp)` (REST-01)
- Vitoria: `EnemyHp <= 0` → `CombatEnded(true)`
- Derrota: `CurrentHp <= 0` em `ApplyDamageToPlayer` → `CombatEnded(false)`

## Integracoes para Plans subsequentes

### Plan 03 (CombatHUD)
- Conectar todos os 7 signals do CombatManager
- `AttackResolved` e o sinal extra (nao em CombatSignals.cs — usar nome string `"AttackResolved"`)
- `AdvantageChanged(bool isPlayer, int state)` — `state` e `(int)CombatantAdvantage` (0=None, 1=Advantage, 2=Disadvantage)

### Plan 04 (WorldScene wiring)
- Chamar `combatManager.Initialize(tileMap, player, enemy)` no `OnCombatTriggered`
- Ler `combatManager.LastCombatWasFlee` apos `CombatEnded(false)` para exibir popup correto
- NAO chamar `QueueFree` no inimigo dentro de `PlayerAttack` (Pitfall 7 — Plan 04 e responsavel)

### Phase 6 (Habilidades)
- Chamar `combatManager.SetAdvantage(isPlayer: true, CombatantAdvantage.Advantage)` para ativar vantagem
- O sinal `AdvantageChanged` ja esta conectado ao HUD (Plan 03) para exibir icone automaticamente

## Desviacoes do plano

**Nenhuma desviacoes de design.** O arquivo CombatManager.cs foi implementado completamente (Tasks 1 e 2) em um unico commit `8c61907` pelo agente executor paralelo. O estado encontrado ao executar esta instrucao ja tinha toda a implementacao pronta e compilando sem erros.

- Build headless verificado: sem erros C# (apenas aviso de UID em MainMenu.tscn — pre-existente)
- Todos os 12 criterios de aceitacao da Task 2 verificados com `grep` e passando

## Known Stubs

Nenhum stub que impeca o objetivo do plano. O dado de ataque do jogador usa `1d6` fixo (sem sistema de armas em Phase 5) — comportamento intencional documentado no plano.

## Self-Check: PASSED

- `Scripts/Combat/CombatManager.cs` existe com 468 linhas
- Commit `8c61907` verificado via `git log`
- Build headless compila sem erros C#
- Todos os criterios de aceitacao passam
