# Phase 2: Sistema de Personagem - Discussion Log

> **Audit trail only.** Do not use as input to planning, research, or execution agents.
> Decisions are captured in CONTEXT.md — this log preserves the alternatives considered.

**Date:** 2026-06-23
**Phase:** 02-sistema-de-personagem
**Areas discussed:** Tipo de CharacterData, Modelagem de Poderes, Escopo do RulesEngine, Perícias (Skills), Sync/Equipment/AttributeType

---

## Tipo de CharacterData

| Option | Description | Selected |
|--------|-------------|----------|
| POCO C# puro | Testável com xUnit, serialização manual JSON | |
| Godot Resource | Serializa para .tres, editável no editor, não testável | |
| Híbrido (POCO + wrapper) | CharacterData POCO + CharacterResource Godot | ✓ |

**User's choice:** Híbrido — CharacterData POCO como source of truth, CharacterResource como snapshot para UI e serialização

---

| Option | Description | Selected |
|--------|-------------|----------|
| Só serialização em disco | Resource apenas para salvar/carregar | |
| UI e cenas também usam o Resource | Cenas Godot referenciam CharacterResource diretamente | ✓ |

**User's choice:** UI e cenas também usam o Resource

---

| Option | Description | Selected |
|--------|-------------|----------|
| Int simples, validação no RulesEngine | CharacterData apenas armazena | |
| Propriedades com validação no POCO | Setters validam min/max/soma | ✓ |

**User's choice:** Validação nos setters do POCO

---

| Option | Description | Selected |
|--------|-------------|----------|
| Enums simples | Race e CharacterClass como enums | |
| Objetos RaceData / ClassData | Objetos com metadados completos | ✓ |

**User's choice:** Objetos RaceData / ClassData

---

| Option | Description | Selected |
|--------|-------------|----------|
| Sim, string Name | Campo nome com validação | ✓ |
| Não, engine-first | Omitir nome na Phase 2 | |

**User's choice:** Sim, string Name

---

| Option | Description | Selected |
|--------|-------------|----------|
| Separado em CombatState no GameState | CharacterData estático, estado dinâmico separado | ✓ |
| Tudo no CharacterData | HP atual e usos de habilidade no CharacterData | |

**User's choice:** CombatState separado no GameState

---

| Option | Description | Selected |
|--------|-------------|----------|
| Slots com valores bônus int simples | DefenseBonus int em CharacterData | |
| Objetos EquipmentItem com nome + bônus | EquipmentItem genérico | ✓ |

**User's choice:** EquipmentItem { Name, DefenseBonus, DamageDie } com 3 slots (Armor, Shield, Weapon)
**Notes:** User especificou "equipamentos, não inventário" — slots tipados sem sistema de item completo

---

| Option | Description | Selected |
|--------|-------------|----------|
| Sim, arma também | 3 slots: Armor, Shield, Weapon | ✓ |
| Não, arma é definida pela classe | Dano fixo por classe | |

**User's choice:** Sim, weapon slot também

---

| Option | Description | Selected |
|--------|-------------|----------|
| EquipmentItem genérico com Bonus + DamageDie | Um tipo para tudo | ✓ |
| Hierarquia: ArmorItem / WeaponItem | Classes separadas | |

**User's choice:** EquipmentItem genérico com ambos os campos

---

## Modelagem de Poderes

| Option | Description | Selected |
|--------|-------------|----------|
| Interface com implementações | IRacialPower / IClassAbility com classes por poder | ✓ |
| Enum + dados no RulesEngine | Switch centralizado | |
| Data structs com campos tipados | Data-oriented | |

**User's choice:** Interfaces com implementações individuais por poder

---

| Option | Description | Selected |
|--------|-------------|----------|
| CombatState rastreia usos | Poder define MaxUses/ResetOn; CombatState conta | ✓ |
| Poder carrega seu próprio contador | Estado dinâmico encapsulado no poder | |

**User's choice:** CombatState rastreia usos

---

| Option | Description | Selected |
|--------|-------------|----------|
| Dois contadores separados no CombatState | SimpleSpellsRemaining + StrongSpellsRemaining | ✓ |
| Lista de magias específicas | SpellDefinition objects | |
| Adiar para Phase 6 | Slots modelados quando usados | |

**User's choice:** Dois contadores separados no CombatState

---

| Option | Description | Selected |
|--------|-------------|----------|
| RuptureBroken.Character | Junto com CharacterData | |
| RuptureBroken.Abilities (Scripts/Abilities/) | Namespace separado | ✓ |

**User's choice:** RuptureBroken.Abilities em pasta Scripts/Abilities/

---

| Option | Description | Selected |
|--------|-------------|----------|
| Só metadados | Name, Description, PowerTrigger, ResetOn | ✓ |
| Interface completa com Execute() | Execute(CombatContext ctx) em Phase 2 | |

**User's choice:** Só metadados — Execute() adicionado em Phase 5/6

---

| Option | Description | Selected |
|--------|-------------|----------|
| Deixar para Phase 5 | Phase 2 só define o poder, não a condição | ✓ |
| Adicionar campo ActivationCondition | Enum de condição de ativação | |

**User's choice:** Condição de ativação deferred para Phase 5

---

## Escopo do RulesEngine

| Option | Description | Selected |
|--------|-------------|----------|
| Classe estática POCO | Métodos estáticos, sem estado, testável | ✓ |
| Singleton Godot autoload | Node no lifecycle Godot | |

**User's choice:** Classe estática POCO
**Notes:** Usuário pediu explicação detalhada antes de decidir — após explicação do padrão POCO vs autoload, escolheu estático

---

| Option | Description | Selected |
|--------|-------------|----------|
| RulesEngine calcula, CharacterData só armazena | Separação dados/lógica | ✓ |
| CharacterData tem propriedades computadas | Logic nos getters | |

**User's choice:** RulesEngine calcula

---

| Option | Description | Selected |
|--------|-------------|----------|
| Apenas HP, Defesa e modifiers | Core da ficha | |
| Também verificações de perícia | HasSkill e SkillBonus | ✓ |

**User's choice:** HP, Defesa, modifiers + HasSkill e SkillBonus

---

| Option | Description | Selected |
|--------|-------------|----------|
| Corrigir em Phase 2 | Guard clause para Roll(0) | ✓ |
| Deixar para depois | Bug ticket separado | |

**User's choice:** Corrigir em Phase 2

---

## Perícias (Skills)

| Option | Description | Selected |
|--------|-------------|----------|
| Enum Skill com 9 valores | Simples | |
| Objetos SkillDefinition com metadados | Name, Bonus, Description | ✓ |

**User's choice:** SkillDefinition com metadados

---

| Option | Description | Selected |
|--------|-------------|----------|
| Atributo vinculado fixo por perícia | Atletismo = Força | |
| Perícia sem atributo vinculado | Perícias são para ações, não atributos | ✓ |

**User's choice:** Perícias são independentes de atributos
**Notes:** "Perícias são para ações específicas do gameplay, como atletismo para pular, e atributos são para combate"

---

| Option | Description | Selected |
|--------|-------------|----------|
| Bônus fixo +2 por ter a perícia | Simples | |
| Perícia define próprio bônus no SkillDefinition | Bônus por perícia | ✓ |

**User's choice:** SkillDefinition.Bonus

---

| Option | Description | Selected |
|--------|-------------|----------|
| Ações não-combate sobre combate | Perícia Combate = identificar inimigos | ✓ |
| Bônus em ataques | Mistura com lógica de combate | |

**User's choice:** Perícia Combate = ações não-combate (identificar inimigos, táticas)

---

| Option | Description | Selected |
|--------|-------------|----------|
| Lista estática em SkillCatalog | SkillCatalog.All | ✓ |
| Inline em cada ClassData | Duplicação possível | |

**User's choice:** SkillCatalog com lista estática das 9 perícias

---

| Option | Description | Selected |
|--------|-------------|----------|
| ClassData define as disponíveis, CharacterData guarda as selecionadas | Separação clara | ✓ |
| ClassData já define as 2 fixas | Sem escolha do jogador | |

**User's choice:** ClassData.AvailableSkills + CharacterData.SelectedSkills (2 escolhidas)

---

## Sync / Equipment / AttributeType

| Option | Description | Selected |
|--------|-------------|----------|
| Conversão explícita | FromData / método em GameState | |
| CharacterResource é source of truth | Resource canônico | |
| CharacterData é source of truth | Resource é snapshot sob demanda | ✓ |

**User's choice:** CharacterData source of truth — Resource gerado sob demanda

---

| Option | Description | Selected |
|--------|-------------|----------|
| Padrão por classe | Armor/Weapon defaults em ClassData | |
| Slots vazios | null até Phase 3 equipar | ✓ |

**User's choice:** Slots vazios — Phase 3 UI equipa

---

| Option | Description | Selected |
|--------|-------------|----------|
| RuptureBroken.Character | Scripts/Character/ | ✓ |
| RuptureBroken.Systems | Scripts/Systems/ | |

**User's choice:** AttributeType em RuptureBroken.Character

---

## Claude's Discretion

- Naming conventions de arquivos .cs
- Formato JSON para serialização
- Throw vs clamp na validação de atributos
- Estrutura interna completa do CombatState
- Granularidade de testes xUnit

## Deferred Ideas

- Execute() nas interfaces de poder → Phase 5/6
- Condição Ataque Oportunista → Phase 5
- Catálogo de itens nomeados → Phase 3/5
- Level-up → Out of Scope v1
