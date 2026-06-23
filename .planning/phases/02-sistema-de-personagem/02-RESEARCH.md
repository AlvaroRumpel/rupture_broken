# Phase 2: Sistema de Personagem - Research

**Pesquisado:** 2026-06-23
**Domínio:** C# puro (POCO) + Godot 4.7 C# Resource wrapper + xUnit
**Confiança geral:** HIGH

---

<user_constraints>
## User Constraints (from CONTEXT.md)

### Locked Decisions

**CharacterData (Modelo Principal)**
- D-01: `CharacterData` como POCO C# puro (source of truth) + `CharacterResource` como wrapper Godot Resource (para UI e serialização). `CharacterData` é canônico; `CharacterResource` é snapshot gerada sob demanda.
- D-02: Conversão explícita: `CharacterResource.FromData(CharacterData)` e método no `GameState` para reconverter na carga. Sem binding automático.
- D-03: 5 atributos como propriedades `int` com validação no POCO — setters lançam `ArgumentException` se fora dos limites do sistema Guri (min -1, max +3, soma = 5).
- D-04: Raça e Classe como objetos `RaceData` e `ClassData` (não enums simples).
- D-05: `CharacterData.Name` é `string` obrigatório — validado como não-vazio.
- D-06: Estado dinâmico separado: HP atual, usos de habilidade, spell counters ficam em `CombatState` no `GameState`.
- D-07: `EquipmentItem` genérico: `{ string Name; int DefenseBonus; int DamageDie }`. Três slots: `Armor`, `Shield`, `Weapon` (todos nullable).
- D-08: Slots de equipamento começam vazios (null).

**AttributeType**
- D-09: `AttributeType` enum `{ Forca, Agilidade, Intelecto, Presenca, Vigor }` em `RuptureBroken.Character` — `Scripts/Character/AttributeType.cs`.

**RaceData / ClassData**
- D-10: `RaceData` e `ClassData` são classes em `RuptureBroken.Character`. `RaceData` carrega `IRacialPower`; `ClassData` carrega `IClassAbility` e `List<SkillDefinition> AvailableSkills`.

**Poderes Raciais e Habilidades de Classe**
- D-11: `IRacialPower` e `IClassAbility` como interfaces C# em `RuptureBroken.Abilities` (`Scripts/Abilities/`). Implementações: `HumanDetermination`, `ElvenReflexes`, `DwarvenStoneBody`, `OrcFury`, `PowerfulStrike`, `Opportunist`, `ArcaneMagic`, `HolyHeal`.
- D-12: Phase 2 expõe só metadados: `string Name`, `string Description`, `PowerTrigger Trigger`, `ResetOn ResetOn`. Sem método `Execute()`.
- D-13: `CombatState` rastreia usos dinâmicos. Os poderes definem `MaxUses` e `ResetOn` (Combat | LongRest).
- D-14: Magia Arcana do Mago: `CombatState.SimpleSpellsRemaining` (3) e `CombatState.StrongSpellsRemaining` (1).
- D-15: Condição de ativação do Ataque Oportunista adiada para Phase 5.

**RulesEngine**
- D-16: `RulesEngine` como classe estática POCO (`public static class RulesEngine`) em `RuptureBroken.Systems`.
- D-17: `RulesEngine` calcula; `CharacterData` só armazena dados brutos.
- D-18: Métodos Phase 2: `CalculateMaxHp`, `CalculateDefense`, `GetAttributeModifier`, `HasSkill`, `SkillBonus`.
- D-19: `DiceRoller.Roll(0)` corrigido em Phase 2: guard clause `if (sides < 1) throw new ArgumentException(...)`.

**Perícias**
- D-20: `SkillDefinition`: `{ string Name; int Bonus; string Description }`. Em `RuptureBroken.Character`.
- D-21: Perícias = ações de gameplay, não combate. Atributos (não perícias) são usados em rolagens de combate.
- D-22: `SkillCatalog.All` = lista estática com as 9 perícias definidas.
- D-23: `ClassData.AvailableSkills` = subconjunto do catálogo. `CharacterData.SelectedSkills` = `List<SkillDefinition>` com as 2 escolhidas (Phase 3 seleciona).

**CombatState**
- D-24: `CombatState` vive no `GameState`. Contém: `int CurrentHp`, `int SimpleSpellsRemaining`, `int StrongSpellsRemaining`, `Dictionary<string, int> AbilityUsesRemaining`. Resetado conforme `ResetOn` de cada poder.

### Claude's Discretion
- Naming de arquivos .cs dentro de cada namespace
- Formato JSON para serialização de `CharacterData` para disco
- Comportamento de validação dos atributos: throw vs clamp (ArgumentException recomendado pela decisão)
- Estrutura interna completa de `CombatState` além dos campos definidos acima
- Quantidade e granularidade de testes xUnit por classe
- Nomes específicos em português vs inglês para propriedades do `SkillCatalog`

### Deferred Ideas (OUT OF SCOPE)
- Execução de poderes raciais e habilidades de classe (Phase 5/6)
- Condição de ativação do Ataque Oportunista (Phase 5)
- UI de seleção de perícias e equipamento (Phase 3)
- Itens específicos nomeados / catálogo de armas (Phase 3/5)
- Progressão de nível / level-up (Out of Scope v1)
</user_constraints>

---

<phase_requirements>
## Phase Requirements

| ID | Descrição | Suporte da pesquisa |
|----|-----------|---------------------|
| CHAR-01 | Jogador escolhe raça (Humano, Elfo, Anão, Orc) com poder racial associado | RaceData + IRacialPower modelados como POCO; 4 implementações instanciáveis com metadados |
| CHAR-02 | Jogador escolhe classe (Guerreiro, Ladino, Mago, Clérigo) com habilidade nível 1 | ClassData + IClassAbility; 4 implementações; SkillCatalog com perícias de cada classe |
| CHAR-03 | Distribuição de 5 pontos entre atributos; min -1, max +3 | Validação no POCO: soma == 5, cada atributo in [-1..+3]; testes xUnit cobrem limites |
| CHAR-04 | HP = 10 + Vigor; Defesa base = 10; 2 perícias da classe | RulesEngine.CalculateMaxHp + CalculateDefense como métodos estáticos puros testáveis |
| DICE-01 | Rolagem de d4, d6, d8, d10, d20 com resultado correto | DiceRoller.Roll(0) corrigido; testes existentes já validam faixa; novo teste para Roll(0) |
</phase_requirements>

---

## Summary

Phase 2 é puramente uma fase de modelo de dados e lógica de regras. Todo o código novo (`CharacterData`, `RaceData`, `ClassData`, `RulesEngine`, `SkillCatalog`, interfaces de poderes) deve ser POCO C# puro — sem herança de Node ou Resource — exatamente seguindo o padrão já estabelecido pelo `DiceRoller` da Phase 1. A separação POCO + Resource wrapper (`CharacterResource`) é decisão fechada: `CharacterData` é a source of truth, `CharacterResource` é snapshot imutável gerada sob demanda para integração com o editor Godot.

A lógica de regras do Sistema Guri para HP e Defesa é simples e direta. O risco real da fase está na modelagem correta das interfaces de poderes (`IRacialPower`/`IClassAbility`) sem criar acoplamento com execução (Phase 5/6) e na validação dos atributos que tem uma regra de ponto-bônus sutil: cada atributo reduzido a -1 concede +1 ponto extra (máximo 2 pontos extras), o que significa que a soma dos atributos NÃO é sempre exatamente 5 — pode ir até 7 se dois atributos forem -1. A validação correta é: `sum_of_positives - sum_of_penalties == 5` ou, mais simples: cada atributo em [-1..+3] e a soma total == 5 (com negativos contribuindo -1 para a soma).

O `CharacterResource` (wrapper Godot) requer `public partial class` por causa do diagnóstico GD0001 — qualquer classe que herda de `GodotObject` (incluindo `Resource`) precisa de `partial` para que os source generators do Godot funcionem. As classes POCO puras não têm essa restrição.

**Recomendação principal:** Escrever cada tipo POCO primeiro, cobrindo-o com testes xUnit, e só então criar o wrapper `CharacterResource`. O projeto de testes precisa adicionar `Compile Include` para cada novo arquivo POCO.

---

## Standard Stack

### Core (Phase 2)

| Biblioteca/Tipo | Versão | Propósito | Por que é padrão |
|----------------|--------|-----------|-----------------|
| C# POCO classes | net8.0/net9.0 | `CharacterData`, `RuleEngine`, `SkillCatalog` | Sem dependência Godot, testáveis com xUnit — padrão já estabelecido pelo DiceRoller |
| xUnit | 2.* (já no projeto) | Testes de regras Guri sem engine | Já configurado; 8 testes passando |
| Godot `Resource` + `partial` | 4.7.0 | `CharacterResource` wrapper para UI/serialização | Requisito do editor para [Export] e source generators |
| `System.Text.Json` | net8.0 built-in | Serialização de `CharacterData` para disco | Zero dependência externa; GameState já salva em disco |

### Suporte

| Tipo | Propósito | Quando usar |
|------|-----------|-------------|
| `[GlobalClass]` atributo Godot | Faz `CharacterResource` aparecer no editor como tipo | Necessário para criar .tres no editor; não aplicável ao POCO |
| `Dictionary<string, int>` | `CombatState.AbilityUsesRemaining` | Mapeamento nome-de-poder → usos restantes |

### Instalação

Nenhum pacote novo necessário. O projeto de testes precisa adicionar `Compile Include` para cada novo .cs POCO:

```xml
<!-- Tests/RuptureBroken.Tests.csproj — adicionar ao ItemGroup existente -->
<Compile Include="../Scripts/Systems/RulesEngine.cs" />
<Compile Include="../Scripts/Character/CharacterData.cs" />
<Compile Include="../Scripts/Character/AttributeType.cs" />
<Compile Include="../Scripts/Character/RaceData.cs" />
<Compile Include="../Scripts/Character/ClassData.cs" />
<Compile Include="../Scripts/Character/SkillDefinition.cs" />
<Compile Include="../Scripts/Character/SkillCatalog.cs" />
<Compile Include="../Scripts/Character/EquipmentItem.cs" />
<Compile Include="../Scripts/Abilities/IRacialPower.cs" />
<Compile Include="../Scripts/Abilities/IClassAbility.cs" />
<Compile Include="../Scripts/Abilities/PowerTrigger.cs" />
<Compile Include="../Scripts/Abilities/ResetOn.cs" />
<Compile Include="../Scripts/Abilities/HumanDetermination.cs" />
<Compile Include="../Scripts/Abilities/ElvenReflexes.cs" />
<Compile Include="../Scripts/Abilities/DwarvenStoneBody.cs" />
<Compile Include="../Scripts/Abilities/OrcFury.cs" />
<Compile Include="../Scripts/Abilities/PowerfulStrike.cs" />
<Compile Include="../Scripts/Abilities/Opportunist.cs" />
<Compile Include="../Scripts/Abilities/ArcaneMagic.cs" />
<Compile Include="../Scripts/Abilities/HolyHeal.cs" />
```

[VERIFIED: Tests/RuptureBroken.Tests.csproj inspecionado — padrão de Compile Include já existe para DiceRoller.cs]

---

## Architecture Patterns

### Estrutura de Pastas (Phase 2 additions)

```
Scripts/
  Character/          ← já existe (PlayerController.cs está aqui)
    AttributeType.cs  ← enum dos 5 atributos
    CharacterData.cs  ← POCO puro, source of truth
    RaceData.cs       ← carrega IRacialPower
    ClassData.cs      ← carrega IClassAbility + AvailableSkills
    SkillDefinition.cs
    SkillCatalog.cs   ← static, SkillCatalog.All lista as 9 perícias
    EquipmentItem.cs  ← record ou class simples
  Systems/
    DiceRoller.cs     ← corrigir bug Roll(0)
    GameState.cs      ← expandir: adicionar CharacterData + CombatState
    RulesEngine.cs    ← nova, static class POCO
  Abilities/          ← novo namespace/pasta
    IRacialPower.cs
    IClassAbility.cs
    PowerTrigger.cs   ← enum: OnActivation
    ResetOn.cs        ← enum: Combat, LongRest
    HumanDetermination.cs
    ElvenReflexes.cs
    DwarvenStoneBody.cs
    OrcFury.cs
    PowerfulStrike.cs
    Opportunist.cs
    ArcaneMagic.cs
    HolyHeal.cs
  Scenes/
    CharacterResource.cs  ← wrapper Godot, partial class : Resource
Tests/
  Character/
    CharacterDataTests.cs
    RulesEngineTests.cs
    SkillCatalogTests.cs
  Systems/
    DiceRollerTests.cs    ← já existe, adicionar Roll(0)
  Abilities/
    AbilityMetadataTests.cs
```

### Padrão 1: POCO Puro Testável (padrão DiceRoller)

**O que é:** Classe C# sem herança de Node/Resource/GodotObject. Pode ser compilada e testada pelo projeto xUnit sem a engine Godot.
**Quando usar:** Todo modelo de dados e lógica de regras de Phase 2.

```csharp
// Fonte: padrão já estabelecido em Scripts/Systems/DiceRoller.cs [VERIFIED]
namespace RuptureBroken.Systems;

public static class RulesEngine
{
    public static int CalculateMaxHp(CharacterData c) => 10 + c.Vigor;

    public static int CalculateDefense(CharacterData c)
        => 10 + (c.Armor?.DefenseBonus ?? 0) + (c.Shield?.DefenseBonus ?? 0);

    public static int GetAttributeModifier(CharacterData c, AttributeType attr) => attr switch
    {
        AttributeType.Forca    => c.Forca,
        AttributeType.Agilidade => c.Agilidade,
        AttributeType.Intelecto => c.Intelecto,
        AttributeType.Presenca  => c.Presenca,
        AttributeType.Vigor     => c.Vigor,
        _ => throw new ArgumentOutOfRangeException(nameof(attr))
    };

    public static bool HasSkill(CharacterData c, SkillDefinition skill)
        => c.SelectedSkills.Contains(skill);

    public static int SkillBonus(CharacterData c, SkillDefinition skill)
        => HasSkill(c, skill) ? skill.Bonus : 0;
}
```

### Padrão 2: CharacterData com Validação nos Setters

**O que é:** POCO com propriedades que jogam `ArgumentException` em valores inválidos.
**Quando usar:** Enforce invariantes do sistema Guri em tempo de construção.

```csharp
// [ASSUMED] — padrão C# padrão, sem source específico
namespace RuptureBroken.Character;

public class CharacterData
{
    private int _forca;
    public int Forca
    {
        get => _forca;
        set => _forca = Validate(value, nameof(Forca));
    }
    // ... idem para os outros 4 atributos

    private static int Validate(int v, string name)
    {
        if (v < -1 || v > 3)
            throw new ArgumentException($"{name} deve estar entre -1 e +3. Recebido: {v}");
        return v;
    }

    // Validação de soma chamada explicitamente após distribuição completa
    public void ValidatePointTotal()
    {
        int total = Forca + Agilidade + Intelecto + Presenca + Vigor;
        if (total != 5)
            throw new InvalidOperationException($"Soma de atributos deve ser 5. Atual: {total}");
    }
}
```

> **NOTA CRÍTICA sobre a regra de pontos:** A regra oficial diz "5 pontos para distribuir; cada -1 concede +1 ponto extra (máximo 2)". Na prática, **a soma dos 5 atributos sempre deve ser igual a 5**. Um atributo -1 "empresta" 1 ponto, então outro atributo recebe +1. A soma total invariavelmente fecha em 5. A validação correta é apenas: cada atributo em [-1..+3] E a soma dos 5 == 5. [VERIFIED: lido no rpg_dos_guri_sistema_oficial.md seção 4]

### Padrão 3: Interface de Poder (apenas metadados)

**O que é:** Interface sem `Execute()` — define identidade e regras de reset. Execução é Phase 5/6.

```csharp
// [ASSUMED] — segue D-11 e D-12 do CONTEXT.md
namespace RuptureBroken.Abilities;

public interface IRacialPower
{
    string Name { get; }
    string Description { get; }
    PowerTrigger Trigger { get; }
    ResetOn ResetOn { get; }
    int MaxUses { get; }
}

public enum ResetOn { Combat, LongRest }
public enum PowerTrigger { OnActivation }

// Exemplo de implementação
public class HumanDetermination : IRacialPower
{
    public string Name => "Determinação Humana";
    public string Description => "+2 em qualquer teste (1x/descanso longo)";
    public PowerTrigger Trigger => PowerTrigger.OnActivation;
    public ResetOn ResetOn => ResetOn.LongRest;
    public int MaxUses => 1;
}
```

### Padrão 4: CharacterResource (wrapper Godot)

**O que é:** Godot `Resource` subclass que é snapshot de um `CharacterData`. Obrigatoriamente `partial`.

```csharp
// [VERIFIED: GD0001 docs — qualquer subclasse de GodotObject deve ser partial]
using Godot;
using RuptureBroken.Character;

namespace RuptureBroken.Scenes;

[GlobalClass]
public partial class CharacterResource : Resource
{
    [Export] public string CharacterName { get; set; } = "";
    [Export] public int Forca { get; set; }
    [Export] public int Agilidade { get; set; }
    [Export] public int Intelecto { get; set; }
    [Export] public int Presenca { get; set; }
    [Export] public int Vigor { get; set; }
    // ... outros campos serializáveis

    public static CharacterResource FromData(CharacterData data) => new()
    {
        CharacterName = data.Name,
        Forca = data.Forca,
        // ...
    };

    public CharacterData ToData() => new CharacterData
    {
        Name = CharacterName,
        // ...
    };
}
```

### Padrão 5: GameState expandido

```csharp
// Expansão de Scripts/Systems/GameState.cs [VERIFIED: arquivo lido]
public partial class GameState : Node
{
    public static GameState Instance { get; private set; } = null!;

    // Phase 2: adicionar
    public CharacterData? Character { get; set; }
    public CombatState Combat { get; set; } = new();

    // CurrentHp / MaxHp removidos — vivem em CombatState / RulesEngine
    public string CurrentScene { get; set; } = "res://Scenes/WorldScene.tscn";
}

public class CombatState
{
    public int CurrentHp { get; set; }
    public int SimpleSpellsRemaining { get; set; } = 3;
    public int StrongSpellsRemaining { get; set; } = 1;
    public Dictionary<string, int> AbilityUsesRemaining { get; set; } = new();
}
```

### Anti-Patterns a Evitar

- **Colocar lógica de regras no CharacterData:** `CharacterData` só armazena, `RulesEngine` calcula. Mesmo para HP e Defesa — não adicionar `GetMaxHp()` no `CharacterData`.
- **Herdar de Node ou Resource nos POCOs:** Rompe testabilidade xUnit. Todo POCO deve ser classe C# pura.
- **Esquecer `partial` no CharacterResource:** Causa GD0001 e falha de source generator em runtime. [VERIFIED: docs Godot]
- **Esquecer `Compile Include` no .csproj de testes:** Cada novo POCO deve ser incluído explicitamente — o projeto de testes tem seu próprio SDK (`Microsoft.NET.Sdk`) e não enxerga arquivos do projeto Godot automaticamente. [VERIFIED: Tests/RuptureBroken.Tests.csproj inspecionado]

---

## Don't Hand-Roll

| Problema | Não construir | Usar em vez disso | Motivo |
|----------|--------------|-------------------|--------|
| Serialização de CharacterData para disco | Formato binário customizado | `System.Text.Json` (built-in net8) | Legível, debugável, sem dependência |
| Conversão POCO ↔ Resource | Binding reativo/observável | `FromData()` / `ToData()` explícitos (D-02) | Simples, rastreável, sem magia |
| Catálogo de perícias | Banco de dados / ScriptableObjects | `SkillCatalog.All` — lista estática em C# (D-22) | Zero overhead, totalmente testável |
| Validação de atributos | Biblioteca de validação externa | Setters com `ArgumentException` + `ValidatePointTotal()` | 5 atributos, regras triviais |

---

## Common Pitfalls

### Pitfall 1: Validação de Pontos de Atributo com Sinal Errado

**O que dá errado:** Implementar "soma dos pontos gastos deve ser 5" em vez de "soma dos valores dos atributos deve ser 5".
**Por que acontece:** A regra diz "5 pontos para distribuir; -1 em atributo = +1 ponto". Isso leva a pensar que é preciso rastrear pontos gastos separadamente.
**Como evitar:** A soma `Forca + Agilidade + Intelecto + Presenca + Vigor == 5` é equivalente e mais simples. Exemplo: Forca=3, Agi=2, Int=-1, Pre=-1, Vig=2 → soma = 5. [VERIFIED: rpg_dos_guri_sistema_oficial.md seção 4]
**Sinal de alerta:** Testes de CharacterData com atributos negativos falhando quando deveriam passar.

### Pitfall 2: Esquecer `partial` no CharacterResource

**O que dá errado:** Godot source generators não conseguem adicionar código à classe; o projeto compila mas falha em runtime ou apresenta GD0001.
**Por que acontece:** `CharacterResource : Resource` herda de `GodotObject`; a regra GD0001 exige `partial`.
**Como evitar:** Toda classe que herda de Node, Resource ou GodotObject deve declarar `partial`. [VERIFIED: docs.godotengine.org/en/stable — GD0001]
**Sinal de alerta:** Warning GD0001 no build do projeto Godot.

### Pitfall 3: Esquecer `Compile Include` no .csproj de Testes

**O que dá errado:** O projeto de testes não enxerga os novos POCOs. Build falha com "type not found".
**Por que acontece:** `Tests/RuptureBroken.Tests.csproj` usa `Microsoft.NET.Sdk` e inclui fontes explicitamente (padrão existente: `<Compile Include="../Scripts/Systems/DiceRoller.cs" />`). Não há glob automático.
**Como evitar:** Adicionar cada novo POCO ao `ItemGroup` de `Compile Include` no csproj de testes. [VERIFIED: Tests/RuptureBroken.Tests.csproj inspecionado]
**Sinal de alerta:** `dotnet build Tests/` falha com erros de tipo desconhecido.

### Pitfall 4: `[Export]` em Tipos não Variant-Compatíveis no CharacterResource

**O que dá errado:** Tentar exportar `RaceData` ou `ClassData` diretamente como propriedades `[Export]` do `CharacterResource`.
**Por que acontece:** `[Export]` só suporta tipos Variant-compatíveis (primitivos, string, Resource subclasses, arrays deles). POCOs arbitrários não são serializados automaticamente.
**Como evitar:** O `CharacterResource` serializa apenas campos primitivos (int, string). `RaceData`/`ClassData` ficam no POCO `CharacterData`; o wrapper armazena apenas índice/nome da raça e classe como string para reconstrução. [CITED: docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/c_sharp_exports.html]
**Sinal de alerta:** Erro em runtime "The type is not supported for conversion to/from Variant".

### Pitfall 5: Bug DiceRoller.Roll(0) — Já Identificado

**O que dá errado:** `Roll(0)` chama `_rng.Next(1, 1)` que sempre retorna... nada de correto — `Next(min, max)` com `max == min` lança `ArgumentOutOfRangeException` em algumas implementações ou retorna sempre o mesmo valor.
**Como evitar:** Guard clause no início de `Roll()`: `if (sides < 1) throw new ArgumentException("sides deve ser >= 1", nameof(sides));` [VERIFIED: DiceRoller.cs lido — guard ausente confirmado]
**Teste a adicionar:** `Roll_ThrowsForZeroSides` e `Roll_ThrowsForNegativeSides`.

### Pitfall 6: CombatState em CharacterData (violação D-06)

**O que dá errado:** Colocar `CurrentHp`, spell slots ou `AbilityUsesRemaining` dentro do `CharacterData`.
**Por que acontece:** Parece natural ter "HP do personagem" no personagem.
**Como evitar:** `CharacterData` é imutável após criação — dados de criação apenas. HP atual e usos vivem em `CombatState` dentro de `GameState`. [Decisão D-06, D-24]

---

## Regras do Sistema Guri — Referência Verificada

Todos os valores abaixo foram verificados contra `rpg_dos_guri_sistema_oficial.md` e `sistema-guri.md`. [VERIFIED: arquivos lidos]

### HP e Defesa

| Cálculo | Fórmula |
|---------|---------|
| HP máximo | 10 + Vigor |
| Defesa base (sem armadura) | 10 |
| Defesa com armadura leve | 11 |
| Defesa com armadura média | 12 |
| Defesa com armadura pesada | 13 |
| Bônus de escudo | +1 |
| Defesa total (Phase 2) | 10 + Armor.DefenseBonus + Shield.DefenseBonus |

### Poderes Raciais (metadados completos)

| Raça | Poder | Efeito | Reset |
|------|-------|--------|-------|
| Humano | Determinação Humana | +2 em qualquer teste | LongRest (1x) |
| Elfo | Reflexo Élfico | Força inimigo rerolar ataque contra o elfo | Combat (1x) |
| Anão | Corpo de Pedra | Reduz dano recebido em 1d4+1 | Combat (1x) |
| Orc | Fúria Orc | +1d4 dano em ataque corpo a corpo | Combat (1x) |

### Habilidades de Classe (metadados completos)

| Classe | Habilidade | Efeito | Reset |
|--------|------------|--------|-------|
| Guerreiro | Golpe Poderoso | +3 dano corpo a corpo ao acertar | Combat (1x) |
| Ladino | Ataque Oportunista | +4 dano se alvo distraído/surpreso | Sem limite (contexto) |
| Mago | Magia Arcana | 3 simples + 1 forte por descanso longo | LongRest |
| Clérigo | Cura Sagrada | 1d6+Presença de cura para aliado | Combat (1x) |

> **Nota sobre Ladino:** Ataque Oportunista não tem limite de usos — é condicional (requer alvo em condição adequada). `MaxUses` deve ser 0 ou `int.MaxValue` para indicar "ilimitado, condicional". A condição de ativação é avaliada em Phase 5.

### Perícias do SkillCatalog (9 perícias, fonte oficial)

| Nome | Atributos relacionados | Disponível para |
|------|----------------------|-----------------|
| Atletismo | Força, Agilidade | Guerreiro (classe), todos (história) |
| Furtividade | Agilidade | Ladino (classe), todos (história) |
| Percepção | Intelecto | Ladino (classe), todos (história) |
| Natureza | Intelecto | todos (história) |
| Conhecimento | Intelecto | Mago (classe), todos (história) |
| Influência | Presença | todos (história) |
| Ofício | Intelecto, Presença | Clérigo (classe), todos (história) |
| Combate | Intelecto | Guerreiro (classe), todos (história) |
| Misticismo | Intelecto, Presença | Mago (classe), Clérigo (classe), todos (história) |

> **Notar:** Mago e Clérigo compartilham Misticismo. Isso é correto conforme o sistema oficial. [VERIFIED]

### Perícias por Classe (para ClassData.AvailableSkills)

| Classe | Perícias de classe (obrigatórias) |
|--------|----------------------------------|
| Guerreiro | Atletismo, Combate |
| Ladino | Furtividade, Percepção |
| Mago | Conhecimento, Misticismo |
| Clérigo | Ofício, Misticismo |

Além das 2 de classe, o jogador escolhe 2 quaisquer do catálogo completo (Phase 3 UI seleciona). Portanto `ClassData.AvailableSkills` deve ser o catálogo completo (ou pelo menos as não-de-classe), e `CharacterData.SelectedSkills` = as 2 de classe + 2 livres = 4 total. [VERIFIED: rpg_dos_guri_sistema_oficial.md seção 5]

---

## Code Examples

### Teste xUnit para RulesEngine

```csharp
// [ASSUMED] — padrão segue DiceRollerTests.cs existente [VERIFIED: arquivo lido]
using RuptureBroken.Character;
using RuptureBroken.Systems;
using Xunit;

namespace RuptureBroken.Tests.Systems;

public class RulesEngineTests
{
    private static CharacterData MakeChar(int vigor = 0, int armor = 0, int shield = 0)
    {
        var c = new CharacterData { Name = "Test", Vigor = vigor };
        if (armor > 0)
            c.Armor = new EquipmentItem { Name = "Armadura", DefenseBonus = armor, DamageDie = 0 };
        if (shield > 0)
            c.Shield = new EquipmentItem { Name = "Escudo", DefenseBonus = shield, DamageDie = 0 };
        return c;
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(2, 12)]
    [InlineData(-1, 9)]
    [InlineData(3, 13)]
    public void CalculateMaxHp_ReturnsCorrectValue(int vigor, int expected)
        => Assert.Equal(expected, RulesEngine.CalculateMaxHp(MakeChar(vigor)));

    [Theory]
    [InlineData(0, 0, 10)]   // sem armadura
    [InlineData(2, 0, 12)]   // armadura média
    [InlineData(2, 1, 13)]   // armadura média + escudo
    [InlineData(3, 1, 14)]   // armadura pesada + escudo
    public void CalculateDefense_ReturnsCorrectValue(int armor, int shield, int expected)
        => Assert.Equal(expected, RulesEngine.CalculateDefense(MakeChar(armor: armor, shield: shield)));
}
```

### Teste para validação de atributos

```csharp
// [ASSUMED]
public class CharacterDataTests
{
    [Fact]
    public void Attributes_SumToFive_IsValid()
    {
        var c = new CharacterData { Name = "Raul" };
        c.Forca = 3; c.Agilidade = 1; c.Intelecto = -1; c.Presenca = 1; c.Vigor = 1;
        // soma = 5 — não deve lançar
        c.ValidatePointTotal(); // OK
    }

    [Fact]
    public void Attribute_OutOfRange_Throws()
    {
        var c = new CharacterData { Name = "Test" };
        Assert.Throws<ArgumentException>(() => c.Forca = 4); // > max +3
        Assert.Throws<ArgumentException>(() => c.Forca = -2); // < min -1
    }

    [Fact]
    public void DiceRoller_Roll_ZeroSides_Throws()
    {
        var r = new DiceRoller();
        Assert.Throws<ArgumentException>(() => r.Roll(0));
    }
}
```

### SkillCatalog

```csharp
// [ASSUMED] — singleton estático, testável
namespace RuptureBroken.Character;

public static class SkillCatalog
{
    public static readonly IReadOnlyList<SkillDefinition> All = new[]
    {
        new SkillDefinition("Atletismo",   1, "Força física, corrida, escalada"),
        new SkillDefinition("Furtividade", 1, "Movimento silencioso, esconder-se"),
        new SkillDefinition("Percepção",   1, "Notar perigo, achar pistas"),
        new SkillDefinition("Natureza",    1, "Sobrevivência, animais, rastreio"),
        new SkillDefinition("Conhecimento",1, "História, magia, lendas"),
        new SkillDefinition("Influência",  1, "Persuasão, intimidação, enganação"),
        new SkillDefinition("Ofício",      1, "Ferramentas, medicina, consertos"),
        new SkillDefinition("Combate",     1, "Tática, identificar inimigos/fraquezas"),
        new SkillDefinition("Misticismo",  1, "Magia prática, rituais, fé"),
    };
}
```

---

## Validation Architecture

### Test Framework

| Propriedade | Valor |
|-------------|-------|
| Framework | xUnit 2.* |
| Config | `Tests/RuptureBroken.Tests.csproj` |
| Comando rápido | `dotnet test Tests/ --filter "FullyQualifiedName~Phase2"` |
| Suite completa | `dotnet test Tests/` |

### Mapeamento de Requisitos → Testes

| Req ID | Comportamento | Tipo | Comando automatizado | Arquivo existe? |
|--------|--------------|------|---------------------|----------------|
| CHAR-01 | RaceData instanciável para cada raça; IRacialPower tem Name/Description/ResetOn corretos | unit | `dotnet test Tests/ --filter "FullyQualifiedName~AbilityMetadataTests"` | ❌ Wave 0 |
| CHAR-02 | ClassData instanciável; IClassAbility metadados corretos; AvailableSkills não-vazio | unit | `dotnet test Tests/ --filter "FullyQualifiedName~AbilityMetadataTests"` | ❌ Wave 0 |
| CHAR-03 | Atributos fora de [-1..3] jogam ArgumentException; soma != 5 detectada | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CharacterDataTests"` | ❌ Wave 0 |
| CHAR-04 | HP = 10 + Vigor para todos os valores de Vigor válidos; Defesa com/sem armadura/escudo | unit | `dotnet test Tests/ --filter "FullyQualifiedName~RulesEngineTests"` | ❌ Wave 0 |
| DICE-01 | Roll(0) e Roll(-1) jogam ArgumentException; Roll(d20) ainda em [1..20] | unit | `dotnet test Tests/ --filter "FullyQualifiedName~DiceRollerTests"` | ✅ parcial (falta Roll(0)) |

### Taxa de Amostragem

- **Por task commit:** `dotnet test Tests/` (suite completa — 8 testes, ~15ms — rápida o suficiente)
- **Por wave merge:** `dotnet test Tests/` (idem)
- **Phase gate:** Suite completa verde antes de `/gsd-verify-work`

### Wave 0 Gaps (arquivos a criar antes da implementação)

- [ ] `Tests/Character/CharacterDataTests.cs` — cobre CHAR-03
- [ ] `Tests/Systems/RulesEngineTests.cs` — cobre CHAR-04
- [ ] `Tests/Abilities/AbilityMetadataTests.cs` — cobre CHAR-01, CHAR-02
- [ ] Adicionar `Roll_ThrowsForZeroSides` em `Tests/Systems/DiceRollerTests.cs` — cobre DICE-01
- [ ] Adicionar todos os `Compile Include` novos em `Tests/RuptureBroken.Tests.csproj`

---

## Environment Availability

| Dependência | Requerida por | Disponível | Versão | Fallback |
|------------|--------------|-----------|--------|---------|
| .NET SDK | xUnit, build | ✓ | 9.0.302 | — |
| xUnit 2.* | testes | ✓ | 2.* (csproj) | — |
| Godot 4.7 | CharacterResource (wrapper) | ✓ | 4.7.0 (csproj) | — |
| Sistema Guri oficial | regras | ✓ | arquivo local lido | — |

[VERIFIED: `dotnet --version` = 9.0.302; `dotnet test Tests/` passou 8 testes; rupture_broken.csproj usa Godot.NET.Sdk/4.7.0]

**Nenhuma dependência bloqueante ou faltante.**

---

## Security Domain

> security_enforcement não está explicitamente configurado em .planning/config.json — tratado como habilitado.

### Categorias ASVS Aplicáveis

| Categoria ASVS | Aplica | Controle padrão |
|----------------|--------|----------------|
| V2 Authentication | não | — (sem auth em v1) |
| V3 Session Management | não | — |
| V4 Access Control | não | — |
| V5 Input Validation | sim | ArgumentException nos setters de atributos; guard clause em DiceRoller.Roll() |
| V6 Cryptography | não | — |

### Padrões de Ameaça

| Padrão | STRIDE | Mitigação padrão |
|--------|--------|-----------------|
| CharacterData inválido (stats fora de range) | Tampering | Validação nos setters + ValidatePointTotal() |
| DiceRoller com sides=0 causando exceção não tratada | Denial of Service | Guard clause `if (sides < 1) throw ArgumentException` |

> Esta fase não possui superfície de rede ou persistência de dados sensíveis. O risco de segurança é mínimo — limitado a inputs inválidos no modelo de dados.

---

## Assumptions Log

| # | Afirmação | Seção | Risco se errado |
|---|-----------|-------|----------------|
| A1 | `ValidatePointTotal()` chamado explicitamente (não no construtor) é o padrão adequado | Architecture Patterns | Baixo — se no construtor, testes com construção parcial podem falhar; solução: usar builder ou construtor com todos os parâmetros |
| A2 | `Ladino.MaxUses = 0` (ou `int.MaxValue`) para indicar "ilimitado/condicional" | Regras Guri | Baixo — Phase 5 decide como avaliar a condição; metadado não é consumido até lá |
| A3 | `CharacterResource` fica em `Scripts/Scenes/` (não em `Scripts/Character/`) para separar POCOs de wrappers Godot | Architecture Patterns | Baixo — naming convention, sem impacto funcional |
| A4 | `System.Text.Json` é suficiente para serializar `CharacterData` para disco | Don't Hand-Roll | Médio — se `CharacterData` tiver tipos não-suportados (ex: interfaces), serialização precisará de conversor customizado |

---

## Open Questions

1. **Localização do CharacterResource.cs**
   - O que sabemos: deve ser wrapper Godot (precisa de partial + Resource)
   - O que está incerto: pasta `Scripts/Scenes/` vs `Scripts/Character/`
   - Recomendação: colocar em `Scripts/Character/CharacterResource.cs` já que é parte do domínio de personagem; ou criar `Scripts/Godot/` para todos os wrappers Godot. O planner decide.

2. **Serialização de CharacterData via GameState**
   - O que sabemos: GameState.cs deve "carregar/salvar CharacterData" (CONTEXT.md)
   - O que está incerto: Phase 2 deve implementar o save/load efetivo em disco, ou apenas expor a estrutura para Phase 3 fazer?
   - Recomendação: Phase 2 implementa `GameState.SaveCharacter()` e `LoadCharacter()` como stubs que validam serialização JSON mas não são chamados pelo jogo até Phase 3. Garante testabilidade sem bloquear.

---

## Sources

### Primary (HIGH confidence)
- `E:\Obsidian\RPG dos Guri\90 Fontes Oficiais\rpg_dos_guri_sistema_oficial.md` — regras completas do Sistema Guri (atributos, HP, Defesa, raças, classes, perícias, poderes)
- `E:\Obsidian\claude brain\rupture_broken\data\sistema-guri.md` — referência digital condensada
- `F:\_geral\Projetos\rupture_broken\Scripts\Systems\DiceRoller.cs` — padrão POCO estabelecido
- `F:\_geral\Projetos\rupture_broken\Tests\RuptureBroken.Tests.csproj` — estrutura de testes e padrão Compile Include
- `F:\_geral\Projetos\rupture_broken\.planning\phases\02-sistema-de-personagem\02-CONTEXT.md` — todas as decisões D-01 a D-24
- [GD0001 Docs](https://docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/diagnostics/GD0001.html) — regra de partial class obrigatória
- [C# Exports Docs](https://docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/c_sharp_exports.html) — tipos suportados pelo [Export]

### Secondary (MEDIUM confidence)
- `dotnet test Tests/` executado — confirmou 8 testes passando, .NET 9.0.302
- `rupture_broken.csproj` lido — confirmou Godot.NET.Sdk/4.7.0

### Tertiary (LOW confidence)
- Nenhum

---

## Metadata

**Breakdown de confiança:**
- Regras do Sistema Guri: HIGH — fontes primárias lidas diretamente
- Stack padrão: HIGH — baseado em código existente verificado
- Padrões de arquitetura: HIGH — extensão direta do padrão DiceRoller já funcionando
- Pitfalls: HIGH — GD0001 e Compile Include verificados contra arquivos reais; Roll(0) verificado no código
- Testes: MEDIUM — padrões xUnit seguem DiceRollerTests.cs existente, novos arquivos ainda não escritos

**Data de pesquisa:** 2026-06-23
**Válido até:** 2026-09-23 (stack estável — Godot 4.7 + .NET 9 sem mudanças previstas)
