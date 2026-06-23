# Phase 2: Sistema de Personagem - Context

**Gathered:** 2026-06-23
**Status:** Ready for planning

<domain>
## Phase Boundary

Implementar a ficha de personagem do sistema Guri em C# — modelos de dados, cálculos de HP/Defesa, poderes raciais, habilidades de classe, perícias. Tudo testável via xUnit sem engine Godot.

Esta fase NÃO inclui: UI de criação de personagem (Phase 3), combate real (Phase 5), execução de habilidades no combate (Phase 6). Também inclui correção do bug DiceRoller.Roll(0) identificado no code review da Phase 1.

</domain>

<decisions>
## Implementation Decisions

### CharacterData (Modelo Principal)

- **D-01:** `CharacterData` como **POCO C# puro** (source of truth) + `CharacterResource` como wrapper Godot Resource (para UI das cenas e serialização). `CharacterData` é canônico; `CharacterResource` é snapshot gerada sob demanda.
- **D-02:** Conversão explícita: `CharacterResource.FromData(CharacterData)` e método no `GameState` para reconverter na carga. Sem binding automático.
- **D-03:** 5 atributos (`Força`, `Agilidade`, `Intelecto`, `Presença`, `Vigor`) como propriedades `int` com **validação no POCO** — setters lançam exceção ou clampam se fora dos limites do sistema Guri (min -1, max +3, soma = 5).
- **D-04:** Raça e Classe como **objetos** `RaceData` e `ClassData` (não enums simples). Cada objeto carrega metadados (nome, poder racial/habilidade de classe, perícias disponíveis).
- **D-05:** `CharacterData.Name` é `string` obrigatório — validado como não-vazio.
- **D-06:** **Estado dinâmico separado:** HP atual, usos restantes de habilidade, spell counters ficam em `CombatState` no `GameState` — não em `CharacterData`. `CharacterData` é estático/imutável após criação do personagem.
- **D-07:** `EquipmentItem` genérico: `{ string Name; int DefenseBonus; int DamageDie }`. Três slots em `CharacterData`: `Armor`, `Shield`, `Weapon` (todos `EquipmentItem?`, nullable). `Armor`/`Shield` usam `DefenseBonus`; `Weapon` usa `DamageDie` (4=d4, 6=d6, 8=d8).
- **D-08:** Slots de equipamento **começam vazios (null)**. Phase 3 (UI) equipa o personagem durante criação.

### AttributeType

- **D-09:** `AttributeType` enum `{ Forca, Agilidade, Intelecto, Presenca, Vigor }` em `RuptureBroken.Character` namespace — `Scripts/Character/AttributeType.cs`.

### RaceData / ClassData

- **D-10:** `RaceData` e `ClassData` são classes em `RuptureBroken.Character`. `RaceData` carrega a referência para o `IRacialPower` da raça. `ClassData` carrega `IClassAbility` e `List<SkillDefinition> AvailableSkills`.

### Poderes Raciais e Habilidades de Classe

- **D-11:** `IRacialPower` e `IClassAbility` como **interfaces C#** em `RuptureBroken.Abilities` (`Scripts/Abilities/`). Cada poder tem implementação própria: `HumanDetermination`, `ElvenReflexes`, `DwarvenStoneBody`, `OrcFury`, `PowerfulStrike`, `Opportunist`, `ArcaneMagic`, `HolyHeal`.
- **D-12:** Phase 2 expõe **só metadados** nas interfaces: `string Name`, `string Description`, `PowerTrigger Trigger`, `ResetOn ResetOn`. Sem método `Execute()` — execução é responsabilidade de Phase 5/6.
- **D-13:** `CombatState` rastreia usos dinâmicos. Os poderes definem `MaxUses` e `ResetOn` (Combat | LongRest); `CombatState` mantém o contador.
- **D-14:** Magia Arcana do Mago: `CombatState.SimpleSpellsRemaining` (3) e `CombatState.StrongSpellsRemaining` (1). Slots específicos por tipo de magia.
- **D-15:** Condição de ativação do Ataque Oportunista (alvo surpreso/distraído) **adiada para Phase 5** — Phase 2 só define que o poder existe com seus metadados.

### RulesEngine

- **D-16:** `RulesEngine` como **classe estática POCO** (`public static class RulesEngine`) em `RuptureBroken.Systems`. Métodos estáticos puros, sem estado interno, testável com xUnit sem engine.
- **D-17:** `RulesEngine` calcula; `CharacterData` só armazena dados brutos.
- **D-18:** Métodos expostos em Phase 2:
  - `CalculateMaxHp(CharacterData c)` → `10 + c.Vigor`
  - `CalculateDefense(CharacterData c)` → `10 + (c.Armor?.DefenseBonus ?? 0) + (c.Shield?.DefenseBonus ?? 0)`
  - `GetAttributeModifier(CharacterData c, AttributeType attr)` → valor do atributo
  - `HasSkill(CharacterData c, SkillDefinition skill)` → bool
  - `SkillBonus(CharacterData c, SkillDefinition skill)` → int (bônus da perícia se selecionada, 0 se não)
- **D-19:** `DiceRoller.Roll(0)` bug **corrigido em Phase 2**: guard clause `if (sides < 1) throw new ArgumentException(...)`.

### Perícias (Skills)

- **D-20:** `SkillDefinition` como objeto rico: `{ string Name; int Bonus; string Description }`. Em `RuptureBroken.Character`.
- **D-21:** **Perícias = ações de gameplay**, não combate. A perícia "Combate" = identificar inimigos/táticas/fraquezas — não dá bônus em ataques. Atributos (não perícias) são usados em rolagens de combate.
- **D-22:** `SkillCatalog.All` = lista estática com as 9 perícias definidas (single source of truth).
- **D-23:** `ClassData.AvailableSkills` = subconjunto do catálogo disponível para a classe. `CharacterData.SelectedSkills` = `List<SkillDefinition>` com as 2 escolhidas pelo jogador (Phase 3 seleciona).

### CombatState

- **D-24:** `CombatState` vive no `GameState`. Contém: `int CurrentHp`, `int SimpleSpellsRemaining`, `int StrongSpellsRemaining`, `Dictionary<string, int> AbilityUsesRemaining`. Resetado em descanso conforme `ResetOn` de cada poder.

### Claude's Discretion

- Naming de arquivos .cs dentro de cada namespace
- Formato JSON para serialização de `CharacterData` para disco
- Comportamento de validação dos atributos: throw vs clamp (ArgumentException recomendado)
- Estrutura interna completa de `CombatState` além dos campos definidos acima
- Quantidade e granularidade de testes xUnit por classe
- Nomes específicos em português vs inglês para propriedades do `SkillCatalog`

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Regras do Sistema Guri
- `E:\Obsidian\claude brain\rupture_broken\data\sistema-guri.md` — Referência digital completa das regras (atributos, HP, Defesa, raças, classes, perícias, poderes raciais)
- `E:\Obsidian\RPG dos Guri\90 Fontes Oficiais\rpg_dos_guri_sistema_oficial.md` — Fonte oficial do sistema (nunca inventar regras sem consultar)

### Projeto
- `.planning/PROJECT.md` — Vision, constraints, decisões fechadas
- `.planning/REQUIREMENTS.md` — CHAR-01 a CHAR-04, DICE-01 que esta fase cobre
- `.planning/ROADMAP.md` — Phase 2 success criteria
- `.planning/phases/01-foundation/01-CONTEXT.md` — Decisões D-01 a D-30 da Foundation (namespace raiz, padrão POCO testável, DiceRoller já implementado)

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- `Scripts/Systems/DiceRoller.cs` — POCO completo com Roll(d4-d20), RollWithAdvantage, RollWithDisadvantage. **Bug a corrigir:** `Roll(0)` não tem guard clause.
- `Scripts/Systems/GameState.cs` — Stub com `CurrentHp`, `MaxHp`, `CurrentScene`. Comment "expandido na Phase 2" — adicionar `CombatState` e referência a `CharacterData`.

### Established Patterns
- **POCO testável:** DiceRoller estabeleceu o padrão — classes de regras sem herança de Node, testáveis com xUnit. RulesEngine e CharacterData seguem este padrão.
- **Namespace RuptureBroken:** Subnamespaces Character, Systems já estabelecidos. Phase 2 adiciona `RuptureBroken.Abilities`.
- **Static Instance para autoloads:** GameState usa `public static GameState Instance`. CharacterResource (wrapper Godot) seguirá este padrão se necessário.

### Integration Points
- `GameState.cs` será expandido para carregar/salvar `CharacterData` e manter `CombatState`
- `DiceRoller.cs` será corrigido (bug Roll(0)) — não reestruturado
- `Scripts/Character/` já existe — adicionar `CharacterData.cs`, `RaceData.cs`, `ClassData.cs`, `SkillDefinition.cs`, `SkillCatalog.cs`, `AttributeType.cs`, `EquipmentItem.cs`
- `Scripts/Abilities/` novo namespace para interfaces e implementações de poderes
- Projeto `Tests/` xUnit existente — adicionar testes de CharacterData, RulesEngine, SkillCatalog, poderes

</code_context>

<specifics>
## Specific Ideas

- Padrão DiceRoller = referência para como CharacterData e RulesEngine devem ser estruturados: POCO puro, sem herança de Node, testável sem Godot
- CharacterResource como snapshot imutável é análogo ao padrão DTO — CharacterData muta em runtime, Resource é gerado para cenas/serialização
- Separação clara: dados estáticos (CharacterData, imutável após criação) vs dados dinâmicos (CombatState, muda durante combate/jogo)

</specifics>

<deferred>
## Deferred Ideas

- Execução de poderes raciais e habilidades de classe — Phase 5 (combate) e Phase 6 (habilidades)
- Condição de ativação do Ataque Oportunista — Phase 5 avalia no contexto de combate
- UI de seleção de perícias e equipamento — Phase 3 (Criação de Personagem UI)
- Itens específicos nomeados (catálogo de armas/armaduras) — Phase 3 equipa, Phase 5 usa em combate
- Progressão de nível / level-up — Out of Scope v1

</deferred>

---

*Phase: 02-sistema-de-personagem*
*Context gathered: 2026-06-23*
