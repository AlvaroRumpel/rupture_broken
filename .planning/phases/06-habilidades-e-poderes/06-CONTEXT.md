# Phase 6: Habilidades e Poderes - Context

**Gathered:** 2026-06-26
**Status:** Ready for planning

<domain>
## Phase Boundary

Fazer os 8 poderes (4 raciais + 4 de classe) funcionarem no combate com lógica real, cooldowns corretos e UI de disponibilidade. Os stubs de Phase 2 ganham `Activate()` e integração com `CombatManager`.

Esta fase NÃO inclui: múltiplos aliados para Cura Sagrada (Phase 7), novas magias além das definidas aqui, arte de sprites para animações de habilidade.

</domain>

<decisions>
## Implementation Decisions

### HUD — Seção Habilidades

- **D-01:** Seção **"Habilidades"** separada abaixo da barra de ações principal no `CombatHUD`. Exibe os 2 poderes do personagem atual (1 racial + 1 de classe). Não é submenu nem expansão — é uma linha própria, sempre visível.
- **D-02:** Seção visível em todos os momentos do combate, mas **botões desabilitados** (cinza) quando não é o turno/momento relevante. Não some como a barra de ações.
- **D-03:** Label de cada botão = **nome exato da habilidade** ("Golpe Poderoso", "Fúria Orc", "Magia Simples", etc.), não tipo genérico.

### Classificação de Poderes por Fluxo

- **D-04 — Ofensivos que substituem Atacar** (Golpe Poderoso, Magias):
  Clicar o botão entra em **modo mira** igual ao "Atacar". Inimigo fica vermelho. Clicar inimigo executa o poder e consome `HasActed`. Para magias, inimigo fica vermelho em qualquer tile (sem verificação de adjacência).

- **D-05 — Buff passivo antes de Atacar** (Fúria Orc, Determinação Humana):
  Clicar o botão **marca um estado** (`_nextAttackBonus` ou `_advantageActive`) e ativa feedback visual no botão (ex: borda brilhante). Depois o jogador ainda clica "Atacar" normalmente — o bônus é aplicado nesse ataque. `HasActed` só é consumido no ataque, não ao ativar o buff.
  - *Fúria Orc*: +1d4 dano no próximo ataque.
  - *Determinação Humana*: +2 no próximo roll d20. Só disponível no turno do jogador.

- **D-06 — Reativos no turno do inimigo** (Reflexo Élfico, Corpo de Pedra):
  Não aparecem no turno do jogador. Aparecem durante `StartEnemyTurn()` após o **roll de ataque do inimigo**, antes do dano ser aplicado. Fluxo:
  `inimigo rola d20 → PAUSA → botão reativo aparece + botão "Continuar" → jogador decide → dano aplicado`.
  Janela manual: sem timer. Jogo fica congelado até jogador clicar "Continuar" ou o poder.
  - *Reflexo Élfico*: Inimigo **rerola** o ataque. Usa o novo resultado.
  - *Corpo de Pedra*: Reduz dano em **1d4+1** (após dano calculado, antes de aplicar).

- **D-07 — Suporte com modo mira** (Cura Sagrada do Clérigo):
  Entra em modo mira, mas nesta fase o único alvo é o próprio tile do jogador (forward-compat para múltiplos aliados em Phase 7). Clicar no jogador aplica 1d6+Presença de cura e consome `HasActed`.

### Oportunista (Ladino)

- **D-08:** Oportunista **não tem botão**. Ativa automaticamente: no **primeiro turno do combate**, o primeiro ataque do ladino aplica +4 dano automaticamente. `CombatManager` rastreia `_opportunistUsed` e aplica o bônus sem input do jogador. Depois do primeiro uso, não ativa mais naquele combate.

### Magia Arcana (Mago)

- **D-09:** **2 botões separados**: "Magia Simples (3/3)" e "Magia Forte (1/1)". Cada um exibe seu contador de usos. Desabilita quando contador chega a 0.
- **D-10:** Magia Simples = **1d6 dano mágico**, sem adjacência. Magia Forte = **2d8 dano mágico**, sem adjacência.
- **D-11:** Roll **d20 + Intelecto vs Defesa** inimigo (fiel ao sistema Guri). Se acerta, aplica dano. Crítico (nat20) = dano dobrado. Falha (nat1) = miss.
- **D-12:** Ambas usam **modo mira** (inimigo vermelho em qualquer tile). Reset por descanso longo (`ResetOn.LongRest`).

### UI de Disponibilidade

- **D-13:** Poder **usado**: botão desabilitado (cinza) + label muda para "[Nome] (Usado)". Ex: "Golpe Poderoso (Usado)".
- **D-14:** Poderes com contador (magias): label atualiza em tempo real. Ex: "Magia Simples (2/3)". Quando 0: "Magia Simples (Esgotada)" + desabilitado.
- **D-15:** Reset por combate: `CombatManager.Initialize()` chama `ResetAbilities()` que limpa `AbilityUsesRemaining` e `SimpleSpellsRemaining`/`StrongSpellsRemaining`. HUD atualiza via signal/chamada direta na inicialização.

### Tracking de Cooldowns

- **D-16:** `CombatState.AbilityUsesRemaining` (Dictionary<string, int>) — chave = `IClassAbility.Name` ou `IRacialPower.Name`. Valor = usos restantes.
- **D-17:** `CombatState.SimpleSpellsRemaining` e `StrongSpellsRemaining` já existem para Magia Arcana — reutilizar.
- **D-18:** Poderes `ResetOn.LongRest` (Determinação Humana, Magia Arcana) → reset apenas quando descanso longo ativado na exploração.

### Claude's Discretion

- Estrutura interna de `AbilityManager` vs lógica inline no `CombatManager` — escolher o mais simples
- Feedback visual do estado de buff ativo (Fúria Orc, Determinação prestes a aplicar)
- Nome dos signals para eventos de habilidade (ex: `AbilityUsed`, `AbilityReset`)
- Testes xUnit para lógica de habilidades (sem Godot engine)

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Regras do Sistema Guri
- `E:\Obsidian\claude brain\rupture_broken\data\sistema-guri.md` — Regras de poderes raciais e habilidades de classe; cooldowns; interações com combate
- `E:\Obsidian\RPG dos Guri\90 Fontes Oficiais\livro_racas_classes_rpg_dos_guri.md` — Descrição oficial de cada poder racial e habilidade de classe (fonte primária)
- `E:\Obsidian\RPG dos Guri\90 Fontes Oficiais\rpg_dos_guri_sistema_oficial.md` — Sistema completo (nunca inventar regras sem consultar)

### Requirements
- `.planning/REQUIREMENTS.md` — CLASS-01 a CLASS-04, RACE-01 a RACE-04, REST-01

### Codebase — Stubs Existentes (Point de Partida)
- `Scripts/Abilities/IClassAbility.cs` — Interface com Name, Description, Trigger, ResetOn, MaxUses
- `Scripts/Abilities/IRacialPower.cs` — Mesma interface para poderes raciais
- `Scripts/Abilities/PowerTrigger.cs` e `ResetOn.cs` — Enums de trigger e reset
- `Scripts/Abilities/PowerfulStrike.cs` — Guerreiro: +3 dano, ResetOn.Combat, MaxUses=1
- `Scripts/Abilities/Opportunist.cs` — Ladino: +4 dano se surpreso, MaxUses=0 (condicional)
- `Scripts/Abilities/ArcaneMagic.cs` — Mago: ResetOn.LongRest, MaxUses=1
- `Scripts/Abilities/HolyHeal.cs` — Clérigo: 1d6+Presença, ResetOn.Combat, MaxUses=1
- `Scripts/Abilities/HumanDetermination.cs` — Humano: +2 teste, ResetOn.LongRest, MaxUses=1
- `Scripts/Abilities/ElvenReflexes.cs` — Elfo: rerolar ataque inimigo, ResetOn.Combat, MaxUses=1
- `Scripts/Abilities/DwarvenStoneBody.cs` — Anão: -1d4+1 dano, ResetOn.Combat, MaxUses=1
- `Scripts/Abilities/OrcFury.cs` — Orc: +1d4 dano, ResetOn.Combat, MaxUses=1

### Codebase — Integração (Ponto de Conexão)
- `Scripts/Combat/CombatManager.cs` — Onde lógica de habilidades será adicionada. `SetAdvantage()` já pronto. `_state.PlayerAdvantage` já passa para `ResolveAttack()`.
- `Scripts/Systems/CombatState.cs` — `AbilityUsesRemaining`, `SimpleSpellsRemaining`, `StrongSpellsRemaining` já existem
- `Scripts/UI/CombatHUD.cs` — Adicionar seção "Habilidades" abaixo da ActionButtons existente
- `Scripts/Systems/RulesEngine.cs` — `GetAttributeModifier(c, AttributeType.Intelecto)` para roll de magia; `GetAttributeModifier(c, AttributeType.Presença)` para cura

### Decisões de Fases Anteriores
- `.planning/phases/05-sistema-de-combate/05-CONTEXT.md` — D-14 (vantagem/desvantagem ícone flutuante), D-18 (descanso longo reseta habilidades), arquitetura CombatManager
- `.planning/phases/02-sistema-de-personagem/02-CONTEXT.md` — Metadados dos 8 poderes

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- `CombatManager.SetAdvantage(bool isPlayer, CombatantAdvantage state)` — pronto para Phase 6; Reflexo Élfico usaria `SetAdvantage(false, Disadvantage)` ou rerola inline
- `CombatManager._awaitingTarget` + `TargetingChanged` signal — reutilizar para modo mira de magias e Golpe Poderoso
- `CombatManager.PlayerAttack()` — base para `PlayerAttackWithBonus(int extraDamage)`
- `DiceRoller.Roll(sides)` — reutilizar para Fúria Orc (1d4) e Corpo de Pedra (1d4+1)
- `RulesEngine.GetAttributeModifier(c, AttributeType.X)` — para Intelecto (magia) e Presença (cura)
- `CombatState.AbilityUsesRemaining` — pronto para rastrear usos de cada poder
- `CombatHUD._actionButtons` (HBoxContainer) — referência para adicionar seção de habilidades abaixo

### Established Patterns
- **POCO + Node separados**: Lógica de habilidades em POCO puro (`AbilityResolver` ou inline em `CombatLogic`), sem acoplamento Godot
- **Signal para UI**: CombatManager emite signals; CombatHUD atualiza. Adicionar `AbilityUsedEventHandler(string abilityName)` e `AbilityResetEventHandler()`.
- **async void + ToSignal**: Pausa não-bloqueante já usada em `StartEnemyTurn()` e `AnimateMove()`. A janela reativa de Reflexo Élfico/Corpo de Pedra pode usar o mesmo padrão.
- **GameState como verdade**: Usos de habilidade ficam em `GameState.Instance.Combat.AbilityUsesRemaining`, não em estado local do CombatManager

### Integration Points
- `StartEnemyTurn()`: SPLIT em `EnemyAttackRoll()` → (pausa reativa) → `ApplyEnemyAttack(roll)`. A pausa precisa de signal para CombatHUD mostrar botões reativos.
- `CombatHUD.Bind(_combat, this)`: CombatHUD conecta-se a novos signals de habilidade
- `WorldScene.OnLongRestPressed()`: Já chama `CombatState.RestoreLongRest()` — garantir que `SimpleSpellsRemaining` e `StrongSpellsRemaining` são resetados

</code_context>

<specifics>
## Specific Ideas

- A janela reativa (D-06) é o ponto técnico mais arriscado: o `StartEnemyTurn()` é `async void` e já tem `await`. A pausa reativa pode ser implementada como `await ToSignal(_combat, "ReactionWindowClosed")` — CombatManager emite o signal quando jogador clica "Continuar" ou ativa o poder.
- Oportunista sem botão (D-08) é a decisão mais simples e elegante para o ladino: CombatManager verifica `_isFirstTurn && character.Class == ClassType.Ladino` e aplica +4 automaticamente.
- Mago com 2 botões no HUD (D-09): `CombatHUD` só renderiza esses botões se `GameState.Instance.Character.Class == ClassType.Mago`.
- Cura Sagrada em modo mira (D-07): O "alvo" é o próprio tile do jogador. `GetHealTargetCells()` retorna apenas `[GetPlayerCell()]`.

</specifics>

<deferred>
## Deferred Ideas

- Cura Sagrada em aliados (múltiplos jogadores) — Phase 7
- Animações de sprite para ativação de habilidades (flash, partículas) — Phase 8
- Magias com efeito de área — Phase 7+
- Sistema de slots de magia mais complexo (Mago escolhe quais magias conhece) — Out of Scope v1
- Debuffs e status effects aplicados por habilidades — Out of Scope v1

</deferred>

---

*Phase: 06-habilidades-e-poderes*
*Context gathered: 2026-06-26*
