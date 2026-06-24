---
phase: 02-sistema-de-personagem
verified: 2026-06-24T00:00:00Z
status: human_needed
score: 7/7 must-haves verified
overrides_applied: 0
human_verification:
  - test: "Abrir Godot editor e confirmar que CharacterResource aparece na lista de tipos ao criar um novo Resource"
    expected: "[GlobalClass] CharacterResource visível no Inspector com campos exportados: CharacterName, Forca, Agilidade, Intelecto, Presenca, Vigor, RaceName, ClassName"
    why_human: "SUMMARY 06 documenta Task 4 checkpoint aprovado com build headless verde e CharacterResource visível no Inspector. Verificação automatizada não consegue abrir o editor Godot para confirmar a visibilidade de [GlobalClass]. O checkpoint já foi aprovado pelo usuário (evidência no SUMMARY)."
---

# Phase 02: Sistema de Personagem — Verification Report

**Phase Goal:** Ficha Guri implementada em código — atributos, raças, classes, perícias, HP, Defesa, poderes.
**Verified:** 2026-06-24
**Status:** human_needed
**Re-verification:** No — initial verification

---

## Goal Achievement

### Observable Truths

| # | Truth | Status | Evidence |
|---|-------|--------|----------|
| 1 | Cada poder racial (Humano, Elfo, Anão, Orc) é instanciável e expõe metadados corretos | VERIFIED | 4 arquivos Scripts/Abilities/ implementam `: IRacialPower`; valores pt-BR verificados (ex: "Determinação Humana", ResetOn.LongRest) |
| 2 | Cada habilidade de classe (Guerreiro, Ladino, Mago, Clérigo) é instanciável e expõe metadados corretos | VERIFIED | 4 arquivos Scripts/Abilities/ implementam `: IClassAbility`; Opportunist.MaxUses=0 (ilimitado/condicional) conforme A2 do RESEARCH |
| 3 | Nenhum poder tem método Execute() — só metadados (Phase 5/6 executa) | VERIFIED | grep "Execute(" nas interfaces e implementações retorna 0 ocorrências |
| 4 | AttributeType enum lista os 5 atributos Guri em pt-BR; SkillCatalog.All contém exatamente 9 perícias oficiais | VERIFIED | `enum AttributeType { Forca, Agilidade, Intelecto, Presenca, Vigor }`; `grep -c "new SkillDefinition" SkillCatalog.cs` = 9 |
| 5 | CharacterData valida atributos [-1..+3] nos setters e ValidatePointTotal() exige soma == 5 | VERIFIED | Método `Validate()` com ArgumentException; `ValidatePointTotal()` com InvalidOperationException quando total != 5 |
| 6 | RulesEngine calcula HP (10+Vigor), Defesa (10+armor+shield), modificador de atributo, HasSkill e SkillBonus | VERIFIED | `CalculateMaxHp(c) => 10 + c.Vigor`; `CalculateDefense` usa `?.DefenseBonus ?? 0`; 5 métodos estáticos puros presentes |
| 7 | Suite xUnit completa verde — 37/37 testes passando | VERIFIED | `dotnet test Tests/` → Passed! Failed: 0, Passed: 37, Total: 37, Duration: 46ms |

**Score: 7/7 truths verified**

---

### Deferred Items

Nenhum item foi identificado como adiado para fases posteriores. CHAR-01 a CHAR-04 constam como "Phase 2, 3" no REQUIREMENTS.md — a porção da Phase 3 refere-se à UI de criação de personagem, que está corretamente fora do escopo desta fase.

---

### Required Artifacts

| Artifact | Provides | Status | Details |
|----------|----------|--------|---------|
| `Scripts/Abilities/IRacialPower.cs` | Contrato de poder racial (5 propriedades) | VERIFIED | `interface IRacialPower` com Name, Description, Trigger, ResetOn, MaxUses |
| `Scripts/Abilities/IClassAbility.cs` | Contrato de habilidade de classe | VERIFIED | Idêntico a IRacialPower mas tipagem separada |
| `Scripts/Abilities/HumanDetermination.cs` | Poder racial Humano com ResetOn.LongRest | VERIFIED | `Determinação Humana`, `ResetOn.LongRest`, `MaxUses => 1` |
| `Scripts/Abilities/ElvenReflexes.cs` | Poder racial Elfo com ResetOn.Combat | VERIFIED | `Reflexo Élfico`, `ResetOn.Combat`, `MaxUses => 1` |
| `Scripts/Abilities/DwarvenStoneBody.cs` | Poder racial Anão | VERIFIED | `Corpo de Pedra`, `1d4+1`, `ResetOn.Combat` |
| `Scripts/Abilities/OrcFury.cs` | Poder racial Orc | VERIFIED | `Fúria Orc`, `+1d4`, `ResetOn.Combat` |
| `Scripts/Abilities/PowerfulStrike.cs` | Habilidade Guerreiro | VERIFIED | `Golpe Poderoso`, `+3`, `ResetOn.Combat`, `MaxUses => 1` |
| `Scripts/Abilities/Opportunist.cs` | Habilidade Ladino (ilimitado/condicional) | VERIFIED | `Ataque Oportunista`, `MaxUses => 0` |
| `Scripts/Abilities/ArcaneMagic.cs` | Habilidade Mago | VERIFIED | `Magia Arcana`, `ResetOn.LongRest`, `MaxUses => 1` |
| `Scripts/Abilities/HolyHeal.cs` | Habilidade Clérigo | VERIFIED | `Cura Sagrada`, `1d6+Presença`, `ResetOn.Combat` |
| `Scripts/Character/AttributeType.cs` | Enum dos 5 atributos | VERIFIED | `enum AttributeType { Forca, Agilidade, Intelecto, Presenca, Vigor }` sem acentos |
| `Scripts/Character/EquipmentItem.cs` | POCO de equipamento | VERIFIED | `DefenseBonus`, `DamageDie`; sem Godot |
| `Scripts/Character/SkillDefinition.cs` | Record de perícia (igualdade por valor) | VERIFIED | `public record SkillDefinition(string Name, int Bonus, string Description)` |
| `Scripts/Character/SkillCatalog.cs` | 9 perícias oficiais Guri | VERIFIED | `IReadOnlyList<SkillDefinition> All` com 9 entradas verificadas |
| `Scripts/Character/CharacterData.cs` | POCO source-of-truth com validação de atributos | VERIFIED | `ValidatePointTotal`, `Validate`, setters [-1..+3], Name não-vazio, min_lines >= 40 |
| `Scripts/Character/RaceData.cs` | RaceData carregando IRacialPower | VERIFIED | `IRacialPower Power`; 4 fábricas estáticas: Humano/Elfo/Anao/Orc |
| `Scripts/Character/ClassData.cs` | ClassData carregando IClassAbility + AvailableSkills | VERIFIED | `IClassAbility Ability`; `List<SkillDefinition> AvailableSkills`; 4 fábricas estáticas |
| `Scripts/Systems/RulesEngine.cs` | Cálculos puros do Sistema Guri | VERIFIED | `public static class RulesEngine`; 5 métodos: CalculateMaxHp, CalculateDefense, GetAttributeModifier, HasSkill, SkillBonus |
| `Scripts/Systems/CombatState.cs` | Estado dinâmico de combate (D-06, D-24) | VERIFIED | `CurrentHp`, `SimpleSpellsRemaining=3`, `StrongSpellsRemaining=1`, `AbilityUsesRemaining` (Dictionary) |
| `Scripts/Character/CharacterResource.cs` | Wrapper Godot Resource (snapshot serializável) | VERIFIED | `public partial class CharacterResource : Resource`; `[GlobalClass]`; `FromData` e `ToData` |
| `Scripts/Systems/GameState.cs` | Autoload com Character + Combat + Save/Load | VERIFIED | `CharacterData? Character`; `CombatState Combat = new()`; `SaveCharacter`; `LoadCharacter`; sem CurrentHp/MaxHp diretos |
| `Tests/Character/CharacterDataTests.cs` | Testes de validação de atributos (CHAR-03) | VERIFIED | 5 testes cobrindo ValidatePointTotal, limites [-1..+3], Name vazio |
| `Tests/Systems/RulesEngineTests.cs` | Testes de HP/Defesa/atributo/perícia (CHAR-04) | VERIFIED | 6 testes Theory/Fact incluindo InlineData(-1, 9) para Vigor negativo |
| `Tests/Abilities/AbilityMetadataTests.cs` | Testes de metadados de poderes (CHAR-01, CHAR-02) | VERIFIED | 10 testes cobrindo todos os 8 poderes + IsAssignableFrom<IRacialPower/IClassAbility> |
| `Tests/RuptureBroken.Tests.csproj` | 21 Compile Include de POCOs | VERIFIED | `grep -c "Compile Include"` = 21; sem CharacterResource.cs ou GameState.cs |

---

### Key Link Verification

| From | To | Via | Status | Details |
|------|----|-----|--------|---------|
| `Scripts/Abilities/*.cs (8 impls)` | `IRacialPower / IClassAbility` | implementação de interface | WIRED | Todos os 8 arquivos contêm `: IRacialPower` ou `: IClassAbility` |
| `Scripts/Character/SkillCatalog.cs` | `SkillDefinition` | lista estática de SkillDefinition | WIRED | `new SkillDefinition(...)` × 9; IReadOnlyList<SkillDefinition> All |
| `Scripts/Character/CharacterData.cs` | `RaceData / ClassData / EquipmentItem / SkillDefinition` | propriedades tipadas | WIRED | `RaceData? Race`, `ClassData? Class`, `EquipmentItem? Armor/Shield/Weapon`, `List<SkillDefinition> SelectedSkills` |
| `Scripts/Character/RaceData.cs` | `Scripts/Abilities/IRacialPower` | propriedade Power | WIRED | `public IRacialPower Power { get; init; }`; fábricas instanciam HumanDetermination/ElvenReflexes/etc. |
| `Scripts/Systems/RulesEngine.cs` | `Scripts/Character/CharacterData` | parâmetro CharacterData nos métodos | WIRED | Todos os 5 métodos recebem `CharacterData c` como parâmetro |
| `Scripts/Character/CharacterResource.cs` | `Scripts/Character/CharacterData` | FromData / ToData | WIRED | `FromData(CharacterData data)` e `CharacterData ToData()` explícitos |
| `Scripts/Systems/GameState.cs` | `CombatState / CharacterData` | propriedades Character e Combat | WIRED | `CharacterData? Character`; `CombatState Combat`; SaveCharacter/LoadCharacter via CharacterResource |
| `Tests/RuptureBroken.Tests.csproj` | `Scripts/Character + Scripts/Abilities + Scripts/Systems` | Compile Include | WIRED | 21 entradas cobrindo RulesEngine, todos os POCOs de Character e Abilities |

---

### Data-Flow Trace (Level 4)

Esta fase produz POCOs de domínio e infraestrutura de testes — não renderiza dados dinâmicos em componentes de UI. Level 4 não se aplica: os artefatos são bibliotecas de classes e projeto de testes xUnit, não componentes que consomem dados de um store/API.

---

### Behavioral Spot-Checks

| Behavior | Command | Result | Status |
|----------|---------|--------|--------|
| Suite completa xUnit passa (37 testes) | `dotnet test Tests/` | Passed! Failed: 0, Passed: 37, Total: 37, Duration: 46ms | PASS |
| DiceRoller.Roll(0) lança ArgumentException | Verificado via testes (`Roll_ThrowsForZeroSides`) | Teste passa dentro dos 37 | PASS |
| RulesEngine.CalculateMaxHp(Vigor=-1) = 9 | Verificado via `CalculateMaxHp_ReturnsCorrectValue [InlineData(-1, 9)]` | Teste passa dentro dos 37 | PASS |
| CharacterData rejeita Forca=4 com ArgumentException | Verificado via `Attribute_AboveMax_Throws` | Teste passa dentro dos 37 | PASS |

---

### Requirements Coverage

| Requirement | Source Plan | Descrição | Status | Evidence |
|-------------|-------------|-----------|--------|----------|
| CHAR-01 | 02-02, 02-04, 02-06 | Jogador escolhe raça (Humano, Elfo, Anão, Orc) com poder racial associado | SATISFIED (Phase 2 scope) | RaceData com 4 fábricas; 4 implementações IRacialPower com metadados corretos; AbilityMetadataTests GREEN. UI de escolha é Phase 3. |
| CHAR-02 | 02-02, 02-04, 02-06 | Jogador escolhe classe (Guerreiro, Ladino, Mago, Clérigo) com habilidade nível 1 | SATISFIED (Phase 2 scope) | ClassData com 4 fábricas + AvailableSkills; 4 implementações IClassAbility; AbilityMetadataTests GREEN. UI de escolha é Phase 3. |
| CHAR-03 | 02-04 | Jogador distribui 5 pontos entre 5 atributos; min -1, max +3 | SATISFIED | CharacterData com Validate() [-1..+3] + ValidatePointTotal() soma==5; CharacterDataTests GREEN (5 testes). |
| CHAR-04 | 02-03, 02-05 | HP = 10 + Vigor; Defesa base = 10; seleção de 2 perícias da classe | SATISFIED | RulesEngine.CalculateMaxHp = 10+Vigor; CalculateDefense = 10+armor+shield; HasSkill/SkillBonus funcionando; SkillCatalog com 9 perícias. |
| DICE-01 | 02-03 | Rolagem de d4, d6, d8, d10, d20 com resultado numérico correto | SATISFIED | DiceRoller.Roll(sides) com guard clause sides<1; métodos d4..d20 intactos; DiceRollerTests GREEN (8 testes). |

**Nota CHAR-01/CHAR-02/CHAR-03/CHAR-04:** O REQUIREMENTS.md mapeia estes IDs para "Phase 2, 3". A porção de Phase 2 cobre o modelo de domínio (POCOs, validação, cálculos, integração Godot). A porção de Phase 3 cobre a UI de criação — escopo correto e não pendente desta fase.

---

### Anti-Patterns Found

| File | Linha | Padrão | Severidade | Impacto |
|------|-------|--------|-----------|---------|
| `Scripts/Abilities/ArcaneMagic.cs` | 9 | `MaxUses => 1` — não representa dual-counter (SimpleSpells=3, StrongSpells=1) | Info | Latente para Phase 5: CombatManager não deve usar MaxUses para ArcaneMagic. Documentado em WR-04 do REVIEW.md. Não é bloqueador de Phase 2 (Phase 2 expõe apenas metadados; execução é Phase 5/6). |
| `Scripts/Systems/CombatState.cs` | 10 | `Dictionary<string, int> AbilityUsesRemaining` keyed por nome em português — frágil | Info | Latente: refactoring de nomes de poder quebraria lookup silenciosamente. Documentado em IN-03 do REVIEW.md. Mitigação na Phase 5 quando CombatManager for implementado. |
| `Scripts/Character/ClassData.cs` | 14 | `SkillCatalog.All.First(s => s.Name == name)` — sem mensagem de erro contextual | Warning | Erro cryptico se nome de perícia for inválido. Documentado em WR-01 do REVIEW.md. Não quebra funcionalidade atual; FirstOrDefault com mensagem contextual recomendado antes da Phase 3. |

Todos os anti-patterns identificados são warnings/info sem impacto bloqueador no objetivo da fase. O REVIEW.md já documentou e categorizou todos eles.

---

### Human Verification Required

#### 1. Confirmacao de CharacterResource no Editor Godot

**Test:** Abrir o Godot editor (`"C:\Program Files\Godot_v4.7\Godot.exe" --path "F:\_geral\Projetos\rupture_broken"`), navegar ao FileSystem, e criar um novo Resource procurando por `CharacterResource`.

**Expected:** `CharacterResource` aparece na lista de tipos disponíveis (graças a `[GlobalClass]`). Ao criar, o Inspector exibe os campos: CharacterName (string), Forca (int), Agilidade (int), Intelecto (int), Presenca (int), Vigor (int), RaceName (string), ClassName (string).

**Why human:** Verificação automatizada não consegue abrir o editor Godot interativo. O SUMMARY 06 documenta que "Task 4: Checkpoint aprovado — build Godot + testes verificados + CharacterResource visível no Inspector" e que "Godot headless build sem GD0001; 37/37 testes xUnit GREEN" foram validados pelo usuário. Esta é uma confirmacao de regressao para garantir que a implementacao permanece intacta.

---

### Gaps Summary

Nenhum gap bloqueador identificado. Todos os 7 truths observáveis foram verificados. A suite xUnit de 37/37 testes passa. Todos os artefatos existem, são substantivos e estão conectados. O único item pendente é a confirmação humana do editor Godot (já aprovada no checkpoint do Plan 06, listada aqui como regressão de segurança).

---

_Verified: 2026-06-24_
_Verifier: Claude (gsd-verifier)_
