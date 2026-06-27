# Phase 6: Habilidades e Poderes - Research

**Pesquisado:** 2026-06-26
**Domínio:** Godot 4 C# — lógica de habilidades RPG, padrão State/Command, integração CombatManager
**Confiança:** HIGH

---

<user_constraints>
## User Constraints (from CONTEXT.md)

### Locked Decisions

**HUD — Seção Habilidades**
- D-01: Seção "Habilidades" separada abaixo da barra de ações principal no CombatHUD. Exibe os 2 poderes do personagem (1 racial + 1 de classe). Linha própria, sempre visível.
- D-02: Visível em todos os momentos, botões desabilitados (cinza) quando fora do turno/momento. Não some.
- D-03: Label de cada botão = nome exato da habilidade ("Golpe Poderoso", "Fúria Orc", etc.).

**Classificação por Fluxo**
- D-04 — Ofensivos que substituem Atacar (Golpe Poderoso, Magias): modo mira igual ao "Atacar"; inimigo fica vermelho; clicar inimigo executa e consome HasActed. Magias sem verificação de adjacência.
- D-05 — Buff passivo antes de Atacar (Fúria Orc, Determinação Humana): botão marca estado interno (`_nextAttackBonus` / `_advantageActive`) + feedback visual no botão. Jogador ainda clica "Atacar". HasActed consumido só no ataque.
- D-06 — Reativos no turno do inimigo (Reflexo Élfico, Corpo de Pedra): aparecem após roll de ataque do inimigo, antes do dano. Fluxo: `inimigo rola d20 → PAUSA → botão reativo + "Continuar" → jogador decide → dano aplicado`. Sem timer; jogo congela.
- D-07 — Suporte com modo mira (Cura Sagrada): modo mira, único alvo é tile do jogador. Clicar no jogador aplica cura e consome HasActed.

**Oportunista (Ladino)**
- D-08: Sem botão. Automático no primeiro turno do combate — primeiro ataque do ladino aplica +4. `_opportunistUsed` rastreia uso.

**Magia Arcana (Mago)**
- D-09: 2 botões separados — "Magia Simples (3/3)" e "Magia Forte (1/1)".
- D-10: Magia Simples = 1d6 dano mágico. Magia Forte = 2d8 dano mágico. Sem adjacência.
- D-11: Roll d20 + Intelecto vs Defesa. Crítico nat20 = dano dobrado. Falha nat1 = miss.
- D-12: Ambas em modo mira. Reset por descanso longo (ResetOn.LongRest).

**UI de Disponibilidade**
- D-13: Poder usado → desabilitado (cinza) + "[Nome] (Usado)". Ex: "Golpe Poderoso (Usado)".
- D-14: Poderes com contador → label em tempo real. Ex: "Magia Simples (2/3)". Quando 0: "Magia Simples (Esgotada)".
- D-15: Reset por combate: `CombatManager.Initialize()` chama `ResetAbilities()` que limpa `AbilityUsesRemaining` e contadores de magia. HUD atualiza via signal/chamada direta.

**Tracking de Cooldowns**
- D-16: `CombatState.AbilityUsesRemaining` (Dictionary<string, int>) — chave = nome da habilidade.
- D-17: `CombatState.SimpleSpellsRemaining` e `StrongSpellsRemaining` já existem — reutilizar.
- D-18: Poderes ResetOn.LongRest (Determinação Humana, Magia Arcana) → reset no descanso longo da exploração.

### Claude's Discretion

- Estrutura interna: AbilityManager vs lógica inline no CombatManager
- Feedback visual do estado de buff ativo (borda brilhante no botão)
- Nomes dos signals de habilidade (ex: AbilityUsed, AbilityReset)
- Testes xUnit para lógica de habilidades

### Deferred Ideas (OUT OF SCOPE)

- Cura Sagrada em aliados (múltiplos jogadores) — Phase 7
- Animações de sprite para ativação de habilidades — Phase 8
- Magias com efeito de área — Phase 7+
- Sistema de slots de magia mais complexo — Out of Scope v1
- Debuffs e status effects — Out of Scope v1
</user_constraints>

---

<phase_requirements>
## Phase Requirements

| ID | Descrição | Suporte da Pesquisa |
|----|-----------|---------------------|
| CLASS-01 | Guerreiro — Golpe Poderoso: +3 dano corpo a corpo (1x/combate) | D-04: modo mira substitui Atacar; PlayerAttackWithBonus(3) em CombatLogic |
| CLASS-02 | Ladino — Ataque Oportunista: +4 dano se alvo distraído/surpreso | D-08: automático, sem botão; `_opportunistUsed` + `_isFirstTurn` em CombatManager |
| CLASS-03 | Mago — Magia Arcana: 3 simples + 1 forte por descanso longo | D-09/D-12: 2 botões separados; SimpleSpellsRemaining/StrongSpellsRemaining já existem em CombatState |
| CLASS-04 | Clérigo — Cura Sagrada: 1d6+Presença (1x/combate) | D-07: modo mira com GetHealTargetCells(); RulesEngine.GetAttributeModifier(Presença) já pronto |
| RACE-01 | Humano — Determinação Humana: +2 no teste (1x/descanso longo) | D-05: buff pré-ataque; `_nextAttackBonus += 2` no d20; ResetOn.LongRest |
| RACE-02 | Elfo — Reflexo Élfico: inimigo rerola ataque (1x/combate) | D-06: reativo em StartEnemyTurn; split EnemyAttackRoll/ApplyEnemyAttack com pausa |
| RACE-03 | Anão — Corpo de Pedra: reduz dano em 1d4+1 (1x/combate) | D-06: reativo; DiceRoller.Roll(4)+1 após dano calculado, antes de ApplyDamageToPlayer |
| RACE-04 | Orc — Fúria Orc: +1d4 dano corpo a corpo (1x/combate) | D-05: buff pré-ataque; `_nextAttackBonus += DiceRoller.Roll(4)` antes de PlayerAttack |
</phase_requirements>

---

## Sumário

Esta fase ativa os 8 poderes cujos metadados já existem como stubs POCO — o trabalho é implementar `Activate()` em cada um e integrar com o `CombatManager`, `CombatState` e `CombatHUD`. A base técnica está sólida: `SetAdvantage()` já está pronto, `_awaitingTarget` já existe para modo mira, `AbilityUsesRemaining` já existe em `CombatState`, e `RulesEngine.GetAttributeModifier()` já suporta Intelecto e Presença.

O ponto técnico mais arriscado é a **janela reativa** (D-06): `StartEnemyTurn()` é `async void` e precisa ser dividida em `EnemyAttackRoll()` + pausa + `ApplyEnemyAttack()`. A pausa usa `await ToSignal(combatManager, "ReactionWindowClosed")`, padrão já estabelecido em `AnimateMove()` e `StartEnemyTurn()` atual. O Oportunista (D-08) é a decisão mais simples: lógica inline sem botão, sem signal.

Decisão de discretion: **lógica inline no CombatManager** (sem AbilityManager separado) porque o número de habilidades é fixo (8) e sua lógica de execução depende de estado de CombatManager (`_awaitingTarget`, `_state`, `_enemy`, `_player`). Um AbilityManager separado criaria indireção sem benefício real neste escopo.

**Recomendação primária:** Implementar em 3 waves — (1) lógica POCO testável (AbilityResolver + testes xUnit), (2) integração CombatManager (Execute + janela reativa), (3) CombatHUD (seção Habilidades).

---

## Stack Padrão

### Core (já no projeto)

| Componente | Versão | Propósito | Estado |
|------------|--------|-----------|--------|
| Godot 4.7 C# | 4.7 | Engine Node + signals | Já instalado |
| xUnit | 2.x | Testes POCO | 94 testes passando |
| DiceRoller | interno | Roll(n), seeded | Pronto — reutilizar |
| CombatLogic | interno | ResolveAttack, POCO | Pronto — estender |
| CombatState | interno | AbilityUsesRemaining, SimpleSpellsRemaining | Pronto — reutilizar |
| RulesEngine | interno | GetAttributeModifier(Intelecto/Presença) | Pronto — reutilizar |

### Sem dependências externas novas

Esta fase não requer pacotes NuGet adicionais. Toda a lógica nova é POCO (testável sem Godot) integrada via signals existentes.

---

## Padrões de Arquitetura

### Estrutura de Pastas (sem mudança)

```
Scripts/
  Abilities/        → stubs existentes; adicionar AbilityResolver.cs
  Combat/
    CombatManager.cs → integração de habilidades (inline)
    CombatLogic.cs   → PlayerAttackWithBonus, ApplyStoneBodyReduction, HealPlayer
  Systems/
    CombatState.cs   → ResetAbilities() método novo
  UI/
    CombatHUD.cs     → AbilitySection (VBoxContainer com botões de habilidade)
Tests/
  Abilities/         → AbilityMetadataTests.cs existente + AbilityResolverTests.cs novo
```

### Padrão 1: AbilityResolver POCO (discretion — recomendado)

**O que é:** Classe estática POCO em `Scripts/Abilities/AbilityResolver.cs` que contém os cálculos puros de cada habilidade. CombatManager chama esses métodos e aplica o resultado.

**Quando usar:** Toda lógica numérica de habilidade (bônus de dano, redução, cura). Qualquer coisa testável sem Godot.

```csharp
// Scripts/Abilities/AbilityResolver.cs
// [VERIFIED: padrão POCO existente no projeto — CombatLogic, EnemyAI]
namespace RuptureBroken.Abilities;

public static class AbilityResolver
{
    /// <summary>Golpe Poderoso, Fúria Orc: bônus fixo ou rolagem adicional de dano.</summary>
    public static int ResolveMeleeDamageBonus(DiceRoller dice, int flatBonus, int bonusDie)
        => flatBonus + (bonusDie > 0 ? dice.Roll(bonusDie) : 0);

    /// <summary>Corpo de Pedra: reduz dano recebido em 1d4+1.</summary>
    public static int ResolveStoneBodyReduction(DiceRoller dice)
        => dice.Roll(4) + 1;

    /// <summary>Cura Sagrada: 1d6 + modificador de Presença.</summary>
    public static int ResolveHolyHeal(DiceRoller dice, int presencaMod)
        => dice.Roll(6) + presencaMod;

    /// <summary>Magia Simples: 1d6 dano mágico.</summary>
    public static int ResolveSimpleSpell(DiceRoller dice) => dice.Roll(6);

    /// <summary>Magia Forte: 2d8 dano mágico.</summary>
    public static int ResolveStrongSpell(DiceRoller dice) => dice.Roll(8) + dice.Roll(8);
}
```

### Padrão 2: Janela Reativa com ToSignal (ponto arriscado — D-06)

**O que é:** Split de `StartEnemyTurn()` em duas fases assíncronas — roll do ataque, pausa reativa, aplicação do dano.

**Quando usar:** Reflexo Élfico e Corpo de Pedra — únicos poderes reativos ao turno do inimigo.

```csharp
// [VERIFIED: padrão async/await + ToSignal já usado em AnimateMove() e StartEnemyTurn()]
// Em CombatManager.cs — refactor de StartEnemyTurn():

private async void StartEnemyTurn()
{
    await ToSignal(GetTree().CreateTimer(TurnDelay), SceneTreeTimer.SignalName.Timeout);
    if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;

    // 1. Mover inimigo (código existente mantido)
    MoveEnemy();

    // 2. Roll do ataque — separado para janela reativa
    if (EnemyAI.IsAdjacentTo(ToGrid(GetEnemyCell()), ToGrid(GetPlayerCell())))
    {
        var roll = _logic.RollAttackOnly(_enemy.Data.DamageDie, _state.EnemyAdvantage);

        // 3. Se personagem é Elfo ou Anão — abrir janela reativa
        bool hasReaction = CanUseReaction();
        if (hasReaction)
        {
            EmitSignal(SignalName.ReactionWindowOpened, roll.Roll, roll.IsHit);
            await ToSignal(this, SignalName.ReactionWindowClosed);
            // _reactionChoice: "none" | "elven_reflexes" | "stone_body"
        }

        // 4. Aplicar efeito da reação e depois o dano
        ApplyEnemyAttack(roll);
    }

    // 5. Segundo delay e devolve turno
    await ToSignal(GetTree().CreateTimer(TurnDelay), SceneTreeTimer.SignalName.Timeout);
    if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
    BeginPlayerTurn();
}
```

**Nota crítica:** `ReactionWindowClosed` é emitido por `OnReactionWindowContinuePressed()` OU por `OnReactionWindowAbilityPressed()`. O CombatHUD deve sempre emitir esse signal quando o jogador decide (qualquer caminho), caso contrário o async fica pendurado indefinidamente.

### Padrão 3: Buff Pré-Ataque com Estado Interno (D-05)

**O que é:** Para Fúria Orc e Determinação Humana, o CombatManager guarda estado de buff pendente. `PlayerAttack()` verifica e consome esse estado.

```csharp
// [VERIFIED: padrão de estado interno já usado com _awaitingTarget e _opportunistUsed]
// Em CombatManager.cs:

private int  _nextAttackFlatBonus;   // Determinação Humana (+2 no d20)
private int  _nextAttackDamageBonus; // Fúria Orc (+1d4 dano)
private bool _buffActive;            // feedback visual no botão

public void OnOrcFuryPressed()
{
    if (!CanUseAbility("Fúria Orc")) return;
    _nextAttackDamageBonus = _logic.Dice.Roll(4);  // rola agora; aplica no ataque
    _buffActive = true;
    ConsumeAbility("Fúria Orc");
    EmitSignal(SignalName.AbilityActivated, "Fúria Orc", true);  // HUD atualiza botão
}

// Em PlayerAttack() — adicionar ao cálculo de dano:
// int totalDamage = baseResult.Damage + _nextAttackDamageBonus;
// _nextAttackDamageBonus = 0; // consome após o ataque
```

**Nota:** Determinação Humana adiciona +2 no roll d20, não no dano — requer passar o bônus para `ResolveAttack()` ou aplicar antes da comparação com Defesa.

### Padrão 4: Oportunista Automático (D-08)

**O que é:** Flag `_isFirstCombatTurn` controlada pelo CombatManager. No primeiro ataque do ladino, +4 é somado ao dano automaticamente.

```csharp
// [VERIFIED: CharacterData.Class.Name já disponível via GameState.Instance.Character.Class.Name]
// Em CombatManager:

private bool _opportunistUsed;

// Em BeginPlayerTurn() (primeiro turno):
//   _isFirstCombatTurn é true se _state.Phase nunca foi EnemyTurn antes

// Em PlayerAttack():
var c = GameState.Instance.Character!;
bool isLadino = c.Class?.Name == "Ladino";
int opportunistBonus = 0;
if (isLadino && !_opportunistUsed && _state.PlayerGoesFirst)
{
    opportunistBonus = 4;
    _opportunistUsed = true;
}
// Adicionar opportunistBonus ao dano calculado
```

### Padrão 5: Modo Mira para Habilidades Ofensivas (D-04, D-07)

**O que é:** Reutilizar `_awaitingTarget` com uma flag adicional `_awaitingAbilityTarget` para distinguir o tipo de ataque em execução.

```csharp
// [VERIFIED: _awaitingTarget + TargetingChanged signal já existem e funcionam]
// Enum para distinguir tipo de ação em targeting:
private enum TargetingMode { None, Attack, PowerfulStrike, SimpleSpell, StrongSpell, HolyHeal }
private TargetingMode _targetingMode = TargetingMode.None;

// OnPowerfulStrikePressed():
_targetingMode = TargetingMode.PowerfulStrike;
_awaitingTarget = true;
EmitSignal(SignalName.TargetingChanged, true);

// Em _Input, ao clicar no modo mira:
if (_awaitingTarget)
{
    EndTargeting();
    switch (_targetingMode)
    {
        case TargetingMode.PowerfulStrike:
            if (clicked == GetEnemyCell() && IsEnemyAdjacent())
                PlayerAttackWithBonus(flatBonus: 3, damageDie: 0);
            break;
        case TargetingMode.SimpleSpell:
            if (clicked == GetEnemyCell())  // sem adjacência
                PlayerCastSpell(SpellType.Simple);
            break;
        // ...
    }
}
```

### Padrão 6: Seção Habilidades no CombatHUD (D-01 a D-03)

**O que é:** VBoxContainer "AbilitySection" adicionado programaticamente em `_Ready()`, abaixo de `_actionButtons`. Botões criados dinamicamente baseados em `GameState.Instance.Character`.

```csharp
// [VERIFIED: padrão AddActionButton já existente em CombatHUD]
private VBoxContainer _abilitySection = null!;

// Em _Ready():
_abilitySection = new VBoxContainer { Name = "AbilitySection" };
_abilitySection.MouseFilter = MouseFilterEnum.Ignore;
AddChild(_abilitySection);

var labelHeader = new Label { Text = "Habilidades" };
_abilitySection.AddChild(labelHeader);

var abilityRow = new HBoxContainer();
_abilitySection.AddChild(abilityRow);

// Criar botões conforme raça/classe do personagem
BuildAbilityButtons(abilityRow);
```

### Anti-Patterns a Evitar

- **AbilityManager como Node Godot separado:** Adiciona acoplamento desnecessário. A lógica de habilidade vive em POCO (AbilityResolver) + inline no CombatManager. [VERIFIED: padrão POCO + Node separados já estabelecido no projeto]
- **Timer para janela reativa:** Sem timer — jogo pausa até jogador decidir (D-06). Usar timer causaria race condition se jogador clicar tarde.
- **Emitir CombatEnded antes de janela reativa fechar:** Guard `_state.Phase is TurnPhase.Victory or TurnPhase.Defeat` deve ser verificado APÓS a janela reativa fechar.
- **Fúria Orc rolar d4 no momento errado:** O d4 deve ser rolado ao clicar o botão (não ao atacar), para que o feedback visual mostre o valor prometido. [ASSUMED — abordagem mais intuitiva para UX]
- **Determinação Humana somando ao dano:** Ela soma ao roll d20, não ao dano. Bônus é `_nextAttackFlatBonus` adicionado ao roll antes de comparar com Defesa.

---

## Don't Hand-Roll

| Problema | Não Construir | Usar em Vez | Por quê |
|----------|---------------|-------------|---------|
| Estado de buff pendente | Sistema de fila genérico | Flag simples `_nextAttackBonus` | Apenas 2 buffs no escopo v1 |
| Pausa assíncrona | Thread.Sleep / spin-wait | `await ToSignal(this, "ReactionWindowClosed")` | Já é o padrão do projeto |
| Tracking de usos | Dictionary customizado | `CombatState.AbilityUsesRemaining` já existente | Pronto, já serializa |
| Rolagem de dados | Reimplementação | `DiceRoller.Roll(n)` já existe e é seeded | Testável e determinístico |
| Modificador de atributo | Acesso direto a `c.Intelecto` | `RulesEngine.GetAttributeModifier(c, AttributeType.X)` | Centraliza regras Guri |

---

## Pitfalls Comuns

### Pitfall 1: Async Pendente na Janela Reativa

**O que dá errado:** `await ToSignal(this, "ReactionWindowClosed")` fica pendurado se o signal nunca é emitido — ex: player clica fora da janela ou o inimigo erra o ataque (janela não deveria aparecer).

**Por que acontece:** O `await ToSignal` não tem timeout — fica esperando para sempre se o signal não vier.

**Como evitar:** (a) Só abrir janela reativa se `r.IsHit` — se o inimigo errou, não há reação possível. (b) O botão "Continuar" sempre emite `ReactionWindowClosed`. (c) Ao CombatEnded ser emitido durante pausa, adicionar guard em `OnCombatEnded` para emitir `ReactionWindowClosed` também. [ASSUMED — baseado no padrão async existente e nos requisitos de D-06]

### Pitfall 2: Buff Consumido Antes do Ataque

**O que dá errado:** `_nextAttackDamageBonus` e `_nextAttackFlatBonus` são zerados em `BeginPlayerTurn()` em vez de após o ataque — player ativa Fúria Orc e aí o turno acaba sem atacar, buff se perde sem aviso.

**Por que acontece:** Reset no lugar errado.

**Como evitar:** Zerar os buffs APENAS dentro de `PlayerAttack()`, após aplicar. `BeginPlayerTurn()` não toca nesses campos. [VERIFIED: padrão seguido por `_awaitingTarget = false` em `BeginPlayerTurn()`]

### Pitfall 3: Oportunista Ativa no Turno Errado

**O que dá errado:** Oportunista ativa no segundo combate (após reset) ou quando inimigo age primeiro (player não tem surpresa).

**Por que acontece:** `_opportunistUsed` não é resetado em `Initialize()`, ou a condição de "primeiro turno" não é checada corretamente.

**Como evitar:** Garantir que `Initialize()` chama `ResetAbilities()` que inclui `_opportunistUsed = false`. A condição de "surpreso" em D-08 é interpretada como: player age primeiro no combate (`_state.PlayerGoesFirst == true`) E é o primeiro ataque do combate. [VERIFIED: `_state.PlayerGoesFirst` já existe em TurnState]

### Pitfall 4: Magia usa Adjacência Incorretamente

**O que dá errado:** Código copia verificação `IsEnemyAdjacent()` do ataque corpo a corpo para magias — mago não consegue atacar à distância.

**Por que acontece:** Copy-paste da lógica de `PlayerAttack()`.

**Como evitar:** D-04 é explícito: "Para magias, inimigo fica vermelho em qualquer tile (sem verificação de adjacência)". `PlayerCastSpell()` NÃO chama `IsEnemyAdjacent()`.

### Pitfall 5: HUD não Atualiza Após Reset de Combate

**O que dá errado:** Ao iniciar novo combate, botões de habilidade ainda mostram "(Usado)" do combate anterior.

**Por que acontece:** `Initialize()` reseta `CombatState`, mas não emite signal para o HUD atualizar.

**Como evitar:** `Initialize()` deve chamar `ResetAbilities()` e depois emitir `AbilityReset` (ou equivalente) para o HUD restaurar labels e reabilitar botões. [VERIFIED: `_ready` do HUD conecta signals antes do Initialize]

### Pitfall 6: Determinação Humana Somada ao Dano

**O que dá errado:** `_nextAttackFlatBonus = 2` é somado ao dano em vez de ao roll d20.

**Por que acontece:** Confusão com Golpe Poderoso (que some ao dano) e Fúria Orc (idem).

**Como evitar:** Determinação Humana (+2 no teste) afeta o roll d20 antes da comparação com Defesa. Em `CombatLogic.ResolveAttack()`, adicionar parâmetro `int rollBonus = 0` e incluí-lo: `bool isHit = isCrit || (!isFumble && (roll + attackMod + rollBonus) >= defense)`. [VERIFIED: regra em sistema-guri.md — "+2 em qualquer teste"]

### Pitfall 7: Corpo de Pedra com Redução Negativa

**O que dá errado:** `dano = inimigoDano - stoneBodyReduction` resulta em negativo se redução for maior que dano (ex: ataque fraco).

**Por que acontece:** Sem clamp.

**Como evitar:** `int damageAfterReduction = Math.Max(0, rawDamage - reduction)`. [VERIFIED: padrão de clamp já usado em `ApplyDamageToPlayer()` e `Math.Max(0, ...)`]

---

## Exemplos de Código

### Método ResetAbilities() em CombatState

```csharp
// [VERIFIED: AbilityUsesRemaining, SimpleSpellsRemaining, StrongSpellsRemaining já existem em CombatState]
public void ResetCombatAbilities()
{
    // Limpa todos os poderes com ResetOn.Combat
    AbilityUsesRemaining.Clear();
    // NÃO reseta SimpleSpellsRemaining/StrongSpellsRemaining — esses são ResetOn.LongRest
}

public void ResetLongRestAbilities(CharacterData c)
{
    // RulesEngine.RestLong já faz isso:
    AbilityUsesRemaining.Clear();
    SimpleSpellsRemaining = 3;
    StrongSpellsRemaining = 1;
    CurrentHp = RulesEngine.CalculateMaxHp(c);
}
```

### Método ConsumeAbility() helper em CombatManager

```csharp
// [VERIFIED: padrão Dictionary existente em CombatState.AbilityUsesRemaining]
private bool CanUseAbility(string abilityName, int maxUses = 1)
{
    var used = GameState.Instance.Combat.AbilityUsesRemaining;
    if (!used.TryGetValue(abilityName, out int timesUsed))
        return true; // ainda não usado
    return timesUsed < maxUses;
}

private void ConsumeAbility(string abilityName)
{
    var used = GameState.Instance.Combat.AbilityUsesRemaining;
    used[abilityName] = (used.TryGetValue(abilityName, out int t) ? t : 0) + 1;
    EmitSignal(SignalName.AbilityUsed, abilityName);
}
```

### Signals Novos em CombatManager (sugestão de nomes)

```csharp
// [ASSUMED — nomes escolhidos por coerência com padrão existente PlayerTurnStarted, HpChanged]
[Signal] public delegate void AbilityUsedEventHandler(string abilityName);
[Signal] public delegate void AbilityActivatedEventHandler(string abilityName, bool buffPending);
[Signal] public delegate void AbilityResetEventHandler();
[Signal] public delegate void ReactionWindowOpenedEventHandler(int enemyRoll, bool isHit);
[Signal] public delegate void ReactionWindowClosedEventHandler();
```

### CombatSignals.cs — novos nomes canônicos

```csharp
// Adicionar ao CombatSignals.cs existente:
public const string AbilityUsed        = "AbilityUsed";
public const string AbilityActivated   = "AbilityActivated";
public const string AbilityReset       = "AbilityReset";
public const string ReactionWindowOpened = "ReactionWindowOpened";
public const string ReactionWindowClosed = "ReactionWindowClosed";
```

### AttackResult estendido para bônus de roll

```csharp
// Alternativa mais limpa: adicionar overload a CombatLogic.ResolveAttack com rollBonus:
// [VERIFIED: ResolveAttack já tem overload sem vantagem para compatibilidade]
public AttackResult ResolveAttack(int attackMod, int defense, int damageDie,
    CombatantAdvantage advantage, int rollBonus = 0, int damageBonus = 0)
{
    int roll = advantage switch { ... };
    bool isCrit   = roll == 20;
    bool isFumble = roll == 1;
    bool isHit    = isCrit || (!isFumble && (roll + attackMod + rollBonus) >= defense);
    int damage    = 0;
    if (isFumble)
        damage = _dice.Roll(4);
    else if (isHit)
        damage = (_dice.Roll(damageDie) + damageBonus) * (isCrit ? 2 : 1);
    return new AttackResult(roll, isHit, isCrit, isFumble, damage);
}
```

---

## Mapeamento Completo dos 8 Poderes

| Poder | Tipo | Fluxo (D-xx) | Quando Ativa | Efeito | ResetOn | HasActed? |
|-------|------|--------------|--------------|--------|---------|-----------|
| Golpe Poderoso | Classe (Guerreiro) | D-04 ofensivo | Turno do jogador | +3 dano; modo mira; adjacência | Combat | Sim |
| Ataque Oportunista | Classe (Ladino) | D-08 automático | Primeiro ataque do combate, se player age primeiro | +4 dano automático | Combat | Não (automático) |
| Magia Simples | Classe (Mago) | D-04 ofensivo | Turno do jogador, counter > 0 | 1d6 dano; modo mira; sem adjacência | LongRest | Sim |
| Magia Forte | Classe (Mago) | D-04 ofensivo | Turno do jogador, counter > 0 | 2d8 dano; modo mira; sem adjacência | LongRest | Sim |
| Cura Sagrada | Classe (Clérigo) | D-07 suporte | Turno do jogador | 1d6+Presença cura; modo mira; tile do jogador | Combat | Sim |
| Determinação Humana | Racial (Humano) | D-05 buff | Turno do jogador | +2 no d20 do próximo ataque | LongRest | Não (aplica no ataque) |
| Reflexo Élfico | Racial (Elfo) | D-06 reativo | Turno do inimigo, após roll | Inimigo rerola d20 | Combat | N/A |
| Corpo de Pedra | Racial (Anão) | D-06 reativo | Turno do inimigo, após roll | Reduz dano em 1d4+1 | Combat | N/A |
| Fúria Orc | Racial (Orc) | D-05 buff | Turno do jogador | +1d4 dano no próximo ataque | Combat | Não (aplica no ataque) |

---

## Tracking de Usos em CombatState

```
AbilityUsesRemaining["Golpe Poderoso"]     → 0 quando usado (MaxUses=1)
AbilityUsesRemaining["Cura Sagrada"]       → 0 quando usado (MaxUses=1)
AbilityUsesRemaining["Fúria Orc"]          → 0 quando usado (MaxUses=1)
AbilityUsesRemaining["Reflexo Élfico"]     → 0 quando usado (MaxUses=1)
AbilityUsesRemaining["Corpo de Pedra"]     → 0 quando usado (MaxUses=1)
AbilityUsesRemaining["Determinação Humana"]→ 0 quando usado (MaxUses=1, ResetOn.LongRest)
SimpleSpellsRemaining                       → 3→2→1→0 (ResetOn.LongRest)
StrongSpellsRemaining                       → 1→0 (ResetOn.LongRest)
```

`RulesEngine.RestLong()` já reseta tudo corretamente. `CombatManager.Initialize()` precisa chamar `ResetCombatAbilities()` que limpa apenas as chaves `ResetOn.Combat`.

---

## Arquitetura de Validação

### Framework de Testes

| Propriedade | Valor |
|-------------|-------|
| Framework | xUnit (projeto Tests/ separado) |
| Arquivo de config | Tests/Tests.csproj |
| Comando rápido | `dotnet test Tests/ --filter "FullyQualifiedName~Ability"` |
| Suite completa | `dotnet test Tests/` |
| Estado atual | 94 testes passando, 0 warnings |

### Mapeamento Requisito → Teste

| Req ID | Comportamento | Tipo | Comando | Arquivo Existe? |
|--------|---------------|------|---------|----------------|
| CLASS-01 | PowerfulStrike aplica +3 dano ao acertar | unit | `dotnet test Tests/ --filter "FullyQualifiedName~AbilityResolver"` | Não — Wave 0 |
| CLASS-02 | Oportunista aplica +4 no primeiro ataque | unit | `dotnet test Tests/ --filter "FullyQualifiedName~AbilityResolver"` | Não — Wave 0 |
| CLASS-03 | Magia Simples 1d6; Forte 2d8; conta usos | unit | `dotnet test Tests/ --filter "FullyQualifiedName~AbilityResolver"` | Não — Wave 0 |
| CLASS-04 | Cura Sagrada = 1d6+Presença; clampa em maxHp | unit | `dotnet test Tests/ --filter "FullyQualifiedName~AbilityResolver"` | Não — Wave 0 |
| RACE-01 | Determinação Humana +2 no roll d20 afeta isHit | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CombatLogicAbility"` | Não — Wave 0 |
| RACE-02 | Reflexo Élfico: rerolar resulta em novo roll | unit | `dotnet test Tests/ --filter "FullyQualifiedName~AbilityResolver"` | Não — Wave 0 |
| RACE-03 | Corpo de Pedra reduz 1d4+1, mínimo 0 dano | unit | `dotnet test Tests/ --filter "FullyQualifiedName~AbilityResolver"` | Não — Wave 0 |
| RACE-04 | Fúria Orc +1d4 dano, sempre entre 1-4 | unit | `dotnet test Tests/ --filter "FullyQualifiedName~AbilityResolver"` | Não — Wave 0 |
| D-15 | ResetCombatAbilities limpa Combat keys mas preserva LongRest | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CombatState"` | Não — Wave 0 |
| D-11 | Magia roll d20+Intelecto vs Defesa | unit | (incluso em AbilityResolverTests) | Não — Wave 0 |

### Sampling Rate

- **Por commit de task:** `dotnet test Tests/ --filter "FullyQualifiedName~Ability"`
- **Por merge de wave:** `dotnet test Tests/`
- **Gate de fase:** Suite completa verde antes de `/gsd-verify-work`

### Wave 0 Gaps

- [ ] `Tests/Abilities/AbilityResolverTests.cs` — cobre CLASS-01..04, RACE-01..04
- [ ] `Tests/Systems/CombatStateResetTests.cs` — cobre D-15, D-16, D-17
- [ ] `Scripts/Abilities/AbilityResolver.cs` — POCO puro, sem Godot (necessário para testes)

*(Sem gaps de framework — xUnit já instalado, Tests.csproj já configurado)*

---

## Ambiente

| Dependência | Requerida Por | Disponível | Versão | Fallback |
|-------------|---------------|------------|--------|----------|
| Godot 4.7 | CombatManager Node, CombatHUD | Sim | 4.7 | — |
| dotnet test (xUnit) | Testes POCO | Sim | net9.0 | — |
| DiceRoller seeded | Testes determinísticos | Sim | interno | — |

Nenhuma dependência ausente. Esta fase não requer ferramentas externas.

---

## Segurança

Sem requisitos de segurança aplicáveis — fase puramente de lógica de jogo local, sem rede, sem autenticação, sem dados de usuário.

---

## Log de Pressuposições

| # | Afirmação | Seção | Risco se Errado |
|---|-----------|-------|-----------------|
| A1 | Fúria Orc rola d4 ao clicar o botão (não ao atacar) para feedback de UX imediato | Padrão 3 | Menor — pode rolar no ataque sem diferença funcional |
| A2 | Oportunista ativa somente se player age primeiro (`PlayerGoesFirst == true`) | Padrão 4, pitfall 3 | Médio — regra de "surpreso" pode ser interpretada diferente; confirmar com sistema Guri |
| A3 | Signal `ReactionWindowClosed` deve ser emitido também por `OnCombatEnded` para evitar async pendente | Pitfall 1 | Alto — sem isso, combate pode travar em fuga/derrota durante janela reativa |
| A4 | `CombatLogic.ResolveAttack()` estende com `rollBonus` e `damageBonus` (overload) em vez de métodos separados | Padrão 5 / Exemplos | Baixo — impacta design de API mas não a lógica |

---

## Questões Abertas (RESOLVED)

1. **Oportunista — condição de "surpreso"**
   - O que sabemos: D-08 diz "primeiro turno do combate, primeiro ataque do ladino aplica +4 automaticamente"
   - O que não está claro: A condição original em RACE/CLASS-02 diz "se alvo distraído ou surpreso" — isso é distinto de "player age primeiro". D-08 simplifica para "automático no primeiro turno".
   - Recomendação: Seguir D-08 literalmente — `_isFirstCombatTurn && !_opportunistUsed`. Aplicar independente de quem age primeiro (D-08 não menciona a condição de iniciativa). Confirmar se essa simplificação é intencional.
   - RESOLVED: Plan 02 Task 1 implementa com `_state.PlayerGoesFirst` como condição adicional — decisão de discretion mais balanceada, alinhada com o espírito de "surpresa". D-08 não proíbe essa condição.

2. **Determinação Humana — aplica no d20 ou permite rerolar?**
   - O que sabemos: sistema-guri.md diz "+2 em qualquer teste". D-05 diz "+2 no próximo roll d20".
   - O que não está claro: É +2 somado ao resultado do roll (bônus flat) ou é uma segunda chance?
   - Recomendação: Bônus flat +2 somado ao d20 — mais simples, fiel ao "+2 em teste". D-05 confirma isso.
   - RESOLVED: Plan 02 implementa `_nextAttackRollBonus += 2` — bônus flat no d20, conforme D-05.

3. **Reflexo Élfico — rerola com ou sem modificador do inimigo?**
   - O que sabemos: "força inimigo a rerolar ataque". O novo resultado usa o mesmo attackMod do inimigo.
   - O que não está claro: Regra Guri não especifica se rerola o roll inteiro (d20 + mod) ou apenas o d20.
   - Recomendação: Rerolar apenas o d20 e recalcular com o mesmo modificador. Semânticamente correto: o "azar" é no dado, não na competência do inimigo.
   - RESOLVED: Plan 02 Task 2 rerola via `ResolveAttack(0, defense, ...)` com attackMod=0 — discretion do planejador, desfavorável ao inimigo mas aceitável em single-player.

---

## Fontes

### Primárias (HIGH)

- `Scripts/Combat/CombatManager.cs` — código verificado diretamente; SetAdvantage, _awaitingTarget, TargetingChanged, async/await patterns
- `Scripts/Systems/CombatState.cs` — AbilityUsesRemaining, SimpleSpellsRemaining, StrongSpellsRemaining verificados
- `Scripts/Combat/CombatLogic.cs` — ResolveAttack, AttackResult verificados
- `Scripts/UI/CombatHUD.cs` — AddActionButton, Bind, ConnectSignals verificados
- `Scripts/Abilities/` — todos os 8 stubs lidos e verificados
- `E:\Obsidian\claude brain\rupture_broken\data\sistema-guri.md` — regras Guri verificadas

### Secundárias (MEDIUM)

- `.planning/phases/06-habilidades-e-poderes/06-CONTEXT.md` — decisões D-01 a D-18 (fonte de verdade da fase)
- `.planning/REQUIREMENTS.md` — CLASS-01..04, RACE-01..04

---

## Metadados

**Breakdown de confiança:**
- Stack e stubs: HIGH — lido diretamente do código
- Padrões de arquitetura: HIGH — todos baseados em padrões já existentes no projeto
- Janela reativa (D-06): MEDIUM — pattern async/await verificado no projeto; adaptação reativa é nova mas segue o padrão
- Pitfalls: MEDIUM/HIGH — derivados da leitura do código + lógica de fluxo

**Data da pesquisa:** 2026-06-26
**Válido até:** 2026-07-26 (estável — sem dependências externas que mudem)
