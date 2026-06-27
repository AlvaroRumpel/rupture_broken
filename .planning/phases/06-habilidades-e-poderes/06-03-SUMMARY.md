---
phase: 06-habilidades-e-poderes
plan: "03"
subsystem: combat-hud-abilities
tags: [hud, abilities, ui, reactive-window, spell-counter, combat]
dependency_graph:
  requires:
    - Scripts/Combat/CombatSignals.cs (AbilityUsed/AbilityActivated/AbilityReset/ReactionWindowOpened/ReactionWindowClosed — Plan 02)
    - Scripts/Combat/CombatManager.cs (OnXPressed métodos — Plan 02)
    - Scripts/Systems/GameState.cs (Combat.SimpleSpellsRemaining / StrongSpellsRemaining)
    - Scripts/Systems/RulesEngine.cs (RestLong — D-18)
  provides:
    - Scripts/UI/CombatHUD.cs (seção Habilidades + janela reativa)
    - CombatHUD._abilitySection (botões por raça/classe, estados D-13/D-14)
    - CombatHUD._reactionPanel (janela reativa D-06)
  affects:
    - Scripts/World/WorldScene.cs (comentário D-18 rastreabilidade)
tech_stack:
  added: []
  patterns:
    - VBoxContainer/_abilitySection posicionado com AnchorTop=1.0 acima de ActionButtons
    - Dictionary<string, Button> _abilityButtons + HashSet<string> _usedThisCombat para controle de estado
    - PanelContainer _reactionPanel oculto; exibido via OnReactionWindowOpened signal
    - SetAbilityRowEnabled(bool) respeita _usedThisCombat — não reativa botões já consumidos
key_files:
  created: []
  modified:
    - Scripts/UI/CombatHUD.cs
    - Scripts/World/WorldScene.cs
decisions:
  - "Botões de habilidade criados programaticamente em _Ready (sem .tscn) — padrão consistente com ActionButtons existente; raça/classe determina quais botões aparecem"
  - "Elfo e Anão não têm botão no turno do jogador — apenas janela reativa no turno do inimigo (D-06)"
  - "Ladino não tem botão de Oportunista — automático pelo CombatManager (D-08)"
  - "_usedThisCombat como HashSet<string> separa 'usado neste combate' de 'desabilitado pelo turno' — SetAbilityRowEnabled não reativa botões consumidos"
  - "Janela reativa usa PanelContainer sobre o layout existente; botão Continuar sempre visível (T-06-06)"
  - "OnReactionAbilityPressed() detecta método conforme raça em runtime — um único botão reutilizado para Reflexo Élfico e Corpo de Pedra"
metrics:
  duration: "~15 minutos"
  completed: "2026-06-27"
  tasks_completed: 2
  tasks_total: 3
  files_created: 0
  files_modified: 2
---

# Phase 6 Plan 03: CombatHUD Ability Section + Reactive Window Summary

**One-liner:** Seção "Habilidades" no CombatHUD com botões dinâmicos por raça/classe (estados D-13/D-14), janela reativa para Reflexo Élfico/Corpo de Pedra, e confirmação do reset de magias no descanso longo (D-18).

## Objetivo Cumprido

Fechado o loop de UX das habilidades: o jogador agora vê e aciona os 8 poderes do sistema Guri diretamente no HUD. A camada de apresentação consome os signals do Plan 02 e reflete estado de disponibilidade em tempo real.

## Tasks Executadas

### Task 1: Seção Habilidades no CombatHUD

**Commit:** `b64c059`

**CombatHUD.cs** — novos campos e métodos:

| Elemento | Tipo | Função |
|----------|------|--------|
| `_abilitySection` | VBoxContainer | Container da seção, âncora bottom, acima da ActionButtons |
| `_abilityRow` | HBoxContainer | Linha de botões de habilidade |
| `_abilityButtons` | Dictionary<string,Button> | Mapa label → botão para atualização de estado |
| `_abilityButtonLabels` | Dictionary<string,string> | Rótulos originais para restaurar após Reset |
| `_usedThisCombat` | HashSet<string> | Evita reativar botões já consumidos ao trocar turno |
| `BuildAbilityButtons()` | método | Cria botões conforme Class/Race (D-03) |
| `AddAbilityButton()` | método | Registra botão + wiring para `_combatManager.Call(method)` |
| `OnAbilityUsed()` | handler | Desabilita + label "(Usado)" ou atualiza contador magia (D-13/D-14) |
| `OnAbilityActivated()` | handler | Modulate amarelo-dourado + label "✓" para buffs (D-05) |
| `OnAbilityReset()` | handler | Restaura todos os botões ao estado inicial (D-15) |
| `UpdateSpellLabels()` | método | Exibe "Magia Simples (n/3)" / "(Esgotada)" via GameState.Combat |
| `SetAbilityRowEnabled()` | método | Habilita/desabilita por turno respeitando _usedThisCombat |

**Mapeamento raça/classe → botões:**

| Personagem | Botão | Método CombatManager |
|------------|-------|---------------------|
| Guerreiro | Golpe Poderoso | OnPowerfulStrikePressed |
| Clérigo | Cura Sagrada | OnHolyHealPressed |
| Mago | Magia Simples + Magia Forte | OnSimpleSpellPressed / OnStrongSpellPressed |
| Orc | Fúria Orc | OnOrcFuryPressed |
| Humano | Determinação Humana | OnHumanDeterminationPressed |
| Ladino | (sem botão — D-08) | — |
| Elfo | (sem botão no turno do jogador — D-06) | — |
| Anão | (sem botão no turno do jogador — D-06) | — |

### Task 2: Janela Reativa + Confirmar Reset D-18

**Commit:** `90aced7`

**_reactionPanel (PanelContainer):**
- Criado oculto em `BuildReactionPanel()` durante `_Ready`
- Contém: `_reactionLabel` (exibe roll do inimigo), `_reactionAbilityButton` (Reflexo Élfico ou Corpo de Pedra), `_reactionContinueButton` (sempre visível — T-06-06)
- `OnReactionWindowOpened(enemyRoll, isHit)`: exibe painel com texto dinâmico e configura botão reativo conforme raça
- `OnReactionWindowClosed()`: oculta painel
- `OnReactionAbilityPressed()`: detecta raça em runtime → chama `OnReactionElvenReflexesPressed` ou `OnReactionStoneBodyPressed`

**RulesEngine.RestLong — D-18 confirmado:**
```
combat.CurrentHp = CalculateMaxHp(c);          // HP total
combat.AbilityUsesRemaining.Clear();            // poderes Combat reset
combat.SimpleSpellsRemaining = 3;               // Magia Simples
combat.StrongSpellsRemaining = 1;               // Magia Forte
```
Nenhuma duplicação necessária — lógica já existia. Comentário `// D-18: magias resetadas...` adicionado em WorldScene.OnRestLong para rastreabilidade.

## Verificação Automatizada

```
dotnet build rupture_broken.csproj
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

Acceptance criteria Task 1 e Task 2: PASS (verificados via grep nas linhas do CombatHUD.cs).

## Task 3: Verificação Humana Diferida

**Status:** Diferida — registrada em `06-HUMAN-UAT.md` no branch principal.

O teste humano das 8 habilidades (janela reativa, estados de botão, contadores, resets) foi diferido para execução posterior. As Tasks 1 e 2 estão completas e commitadas. A verificação visual/interativa só é possível jogando.

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 3 - Blocking] Seção Habilidades e Janela Reativa implementadas em commit único (Task 1)**
- **Found during:** Task 1 — ambas as features são métodos do mesmo arquivo CombatHUD.cs
- **Issue:** O plano descreve Task 1 (botões) e Task 2 (janela reativa) como tasks separadas, mas BuildReactionPanel() é chamado em _Ready no mesmo fluxo que BuildAbilityButtons()
- **Fix:** Implementação da estrutura da janela reativa incluída no commit b64c059; commit 90aced7 captura apenas WorldScene.cs (comentário D-18) + segunda build verify
- **Commit:** b64c059 (principal), 90aced7 (WorldScene)

## Known Stubs

Nenhum. Todos os botões fazem chamadas reais ao CombatManager via `Call(method)`. O `_reactionPanel` é exibido/ocultado por signals reais do CombatManager. Os contadores de magia leem `GameState.Instance.Combat` real.

## Threat Flags

Nenhuma nova superfície. T-06-06 (janela sem Continuar trava o jogo) mitigado: `_reactionContinueButton` sempre visível e chama `OnReactionContinuePressed` que emite `ReactionWindowClosed`.

## Self-Check: PASSED

- [x] `Scripts/UI/CombatHUD.cs` contém `_abilitySection`
- [x] `Scripts/UI/CombatHUD.cs` contém `BuildAbilityButtons`
- [x] `Scripts/UI/CombatHUD.cs` contém `OnPowerfulStrikePressed` (via `Call("OnPowerfulStrikePressed")`)
- [x] `Scripts/UI/CombatHUD.cs` contém `OnSimpleSpellPressed` e `OnStrongSpellPressed`
- [x] `Scripts/UI/CombatHUD.cs` contém `OnOrcFuryPressed`
- [x] `Scripts/UI/CombatHUD.cs` contém `OnHumanDeterminationPressed`
- [x] `Scripts/UI/CombatHUD.cs` contém `CombatSignals.AbilityUsed`
- [x] `Scripts/UI/CombatHUD.cs` contém `CombatSignals.AbilityReset`
- [x] `Scripts/UI/CombatHUD.cs` contém `(Usado)` e `Esgotada`
- [x] `Scripts/UI/CombatHUD.cs` NÃO contém botão "Oportunista" (comentário apenas, não botão)
- [x] `Scripts/UI/CombatHUD.cs` contém `_reactionPanel`
- [x] `Scripts/UI/CombatHUD.cs` contém `CombatSignals.ReactionWindowOpened`
- [x] `Scripts/UI/CombatHUD.cs` contém `OnReactionElvenReflexesPressed` (via `Call(method)`)
- [x] `Scripts/UI/CombatHUD.cs` contém `OnReactionStoneBodyPressed` (via `Call(method)`)
- [x] `Scripts/UI/CombatHUD.cs` contém `OnReactionContinuePressed`
- [x] `Scripts/UI/CombatHUD.cs` contém `"Continuar"`
- [x] `Scripts/Systems/RulesEngine.cs` contém `SimpleSpellsRemaining = 3` e `StrongSpellsRemaining = 1`
- [x] `dotnet build` retorna 0 errors, 0 warnings
- [x] Commits `b64c059` e `90aced7` existem
