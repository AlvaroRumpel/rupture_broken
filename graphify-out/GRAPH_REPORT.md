# Graph Report - F:\_geral\Projetos\rupture_broken  (2026-06-28)

## Corpus Check
- 65 files · ~55,879 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 471 nodes · 763 edges · 40 communities detected
- Extraction: 70% EXTRACTED · 30% INFERRED · 0% AMBIGUOUS · INFERRED: 232 edges (avg confidence: 0.8)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- [[_COMMUNITY_Community 0|Community 0]]
- [[_COMMUNITY_Community 1|Community 1]]
- [[_COMMUNITY_Community 2|Community 2]]
- [[_COMMUNITY_Community 3|Community 3]]
- [[_COMMUNITY_Community 4|Community 4]]
- [[_COMMUNITY_Community 5|Community 5]]
- [[_COMMUNITY_Community 6|Community 6]]
- [[_COMMUNITY_Community 7|Community 7]]
- [[_COMMUNITY_Community 8|Community 8]]
- [[_COMMUNITY_Community 9|Community 9]]
- [[_COMMUNITY_Community 10|Community 10]]
- [[_COMMUNITY_Community 11|Community 11]]
- [[_COMMUNITY_Community 12|Community 12]]
- [[_COMMUNITY_Community 13|Community 13]]
- [[_COMMUNITY_Community 14|Community 14]]
- [[_COMMUNITY_Community 15|Community 15]]
- [[_COMMUNITY_Community 16|Community 16]]
- [[_COMMUNITY_Community 17|Community 17]]
- [[_COMMUNITY_Community 18|Community 18]]
- [[_COMMUNITY_Community 19|Community 19]]
- [[_COMMUNITY_Community 20|Community 20]]
- [[_COMMUNITY_Community 21|Community 21]]
- [[_COMMUNITY_Community 22|Community 22]]
- [[_COMMUNITY_Community 23|Community 23]]
- [[_COMMUNITY_Community 24|Community 24]]
- [[_COMMUNITY_Community 25|Community 25]]
- [[_COMMUNITY_Community 26|Community 26]]
- [[_COMMUNITY_Community 27|Community 27]]
- [[_COMMUNITY_Community 28|Community 28]]
- [[_COMMUNITY_Community 29|Community 29]]
- [[_COMMUNITY_Community 30|Community 30]]
- [[_COMMUNITY_Community 31|Community 31]]
- [[_COMMUNITY_Community 32|Community 32]]
- [[_COMMUNITY_Community 33|Community 33]]
- [[_COMMUNITY_Community 34|Community 34]]
- [[_COMMUNITY_Community 35|Community 35]]
- [[_COMMUNITY_Community 36|Community 36]]
- [[_COMMUNITY_Community 37|Community 37]]
- [[_COMMUNITY_Community 38|Community 38]]
- [[_COMMUNITY_Community 39|Community 39]]

## God Nodes (most connected - your core abstractions)
1. `CombatManager` - 45 edges
2. `CombatHUD` - 24 edges
3. `CharacterCreationUI` - 19 edges
4. `CharacterCreationFlowTests` - 17 edges
5. `EnemyAITests` - 16 edges
6. `AbilityResolverTests` - 15 edges
7. `EnemyDataTests` - 15 edges
8. `CharacterCreationFlow` - 13 edges
9. `AbilityMetadataTests` - 11 edges
10. `CombatScene` - 10 edges

## Surprising Connections (you probably didn't know these)
- `rupture_broken Project` --references--> `Graph Report: rupture_broken Knowledge Graph (2026-06-27)`  [EXTRACTED]
  CLAUDE.md → graphify-out/GRAPH_REPORT.md

## Hyperedges (group relationships)
- **Godot Autoload Singletons** — claudemd_scenemanager, claudemd_gamestate, claudemd_diceroller, claudemd_rulesengine, claudemd_combatmanager [EXTRACTED 1.00]
- **Sistema Guri Core Rule Set (CLAUDE.md reference)** — claudemd_regra_rolagem_basica, claudemd_regra_atributos, claudemd_regra_racas, claudemd_regra_classes, claudemd_regra_inimigos [EXTRACTED 1.00]
- **Godot Scene Hierarchy** — claudemd_main_tscn, claudemd_worldscene_tscn, claudemd_combatscene_tscn, claudemd_ui_tscn [EXTRACTED 1.00]
- **Character Definition Files** — claudemd_characterdata, claudemd_classdata, claudemd_racedata [EXTRACTED 1.00]
- **Core Design Decisions** — claudemd_decision_combat_separate, claudemd_decision_csharp, claudemd_decision_hidden_dice, claudemd_decision_linear_progression, claudemd_decision_wasd [EXTRACTED 1.00]
- **Test Infrastructure Dependencies (net9.0)** — filelist_rupturebroken_tests_dll, filelist_xunit_framework, filelist_microsoft_testplatform, filelist_net9_target [EXTRACTED 1.00]

## Communities

### Community 0 - "Community 0"
Cohesion: 0.11
Nodes (1): CombatManager

### Community 1 - "Community 1"
Cohesion: 0.09
Nodes (4): AbilityResolver, AbilityResolverTests, DiceRoller, DiceRollerTests

### Community 2 - "Community 2"
Cohesion: 0.11
Nodes (3): CharacterCreationFlow, CharacterCreationFlowTests, CharacterResourceRoundTripTests

### Community 3 - "Community 3"
Cohesion: 0.09
Nodes (6): CanvasLayer, CharacterCreationUI, CombatEndPopup, Control, MainMenuUI, UILayer

### Community 4 - "Community 4"
Cohesion: 0.1
Nodes (3): CombatHUD, FloatingLabel, Label

### Community 5 - "Community 5"
Cohesion: 0.13
Nodes (4): MultiEnemyLogic, TurnOrdering, CombatantDataTests, MultiEnemyTests

### Community 6 - "Community 6"
Cohesion: 0.1
Nodes (6): CharacterBody2D, EnemyController, PlaceholderAssets, PlayerColorMapper, PlayerColorMapperTests, PlayerController

### Community 7 - "Community 7"
Cohesion: 0.12
Nodes (3): CombatLogic, CombatLogicAbilityTests, CombatLogicTests

### Community 8 - "Community 8"
Cohesion: 0.13
Nodes (2): EnemyAI, EnemyAITests

### Community 9 - "Community 9"
Cohesion: 0.13
Nodes (3): CombatState, CombatStateResetTests, WorldScene

### Community 10 - "Community 10"
Cohesion: 0.12
Nodes (2): EnemyData, EnemyDataTests

### Community 11 - "Community 11"
Cohesion: 0.17
Nodes (3): CombatGridOverlay, CombatScene, Node2D

### Community 12 - "Community 12"
Cohesion: 0.15
Nodes (5): CharacterResource, GameState, Node, Resource, SceneManager

### Community 13 - "Community 13"
Cohesion: 0.23
Nodes (2): RulesEngine, RulesEngineTests

### Community 14 - "Community 14"
Cohesion: 0.15
Nodes (13): C# / .NET Language Choice, Decision: C# over GDScript, Godot 4.7 Engine, livro_racas_classes_rpg_dos_guri.md, Regra: Atributos (Forca, Agilidade, Intelecto, Presenca, Vigor), Regra: Classes (Guerreiro, Ladino, Mago, Clerigo), Regra: Inimigos (Fraco/Medio/Forte/Chefe) with stats, Regra: Racas (Humano, Elfo, Anao, Orc) (+5 more)

### Community 15 - "Community 15"
Cohesion: 0.17
Nodes (1): AbilityMetadataTests

### Community 16 - "Community 16"
Cohesion: 0.2
Nodes (2): CharacterData, CharacterDataTests

### Community 17 - "Community 17"
Cohesion: 0.22
Nodes (5): ArcaneMagic, HolyHeal, IClassAbility, Opportunist, PowerfulStrike

### Community 18 - "Community 18"
Cohesion: 0.22
Nodes (5): DwarvenStoneBody, ElvenReflexes, HumanDetermination, IRacialPower, OrcFury

### Community 19 - "Community 19"
Cohesion: 0.22
Nodes (2): TurnState, TurnStateTests

### Community 20 - "Community 20"
Cohesion: 0.67
Nodes (1): ClassData

### Community 21 - "Community 21"
Cohesion: 1.0
Nodes (1): IClassAbility

### Community 22 - "Community 22"
Cohesion: 1.0
Nodes (1): IRacialPower

### Community 23 - "Community 23"
Cohesion: 1.0
Nodes (1): EquipmentItem

### Community 24 - "Community 24"
Cohesion: 1.0
Nodes (1): RaceData

### Community 25 - "Community 25"
Cohesion: 1.0
Nodes (1): SkillCatalog

### Community 26 - "Community 26"
Cohesion: 1.0
Nodes (1): CombatSignals

### Community 27 - "Community 27"
Cohesion: 1.0
Nodes (2): Wall Tile (tile_parede), Tile Sprites Asset Folder

### Community 28 - "Community 28"
Cohesion: 1.0
Nodes (0): 

### Community 29 - "Community 29"
Cohesion: 1.0
Nodes (0): 

### Community 30 - "Community 30"
Cohesion: 1.0
Nodes (0): 

### Community 31 - "Community 31"
Cohesion: 1.0
Nodes (0): 

### Community 32 - "Community 32"
Cohesion: 1.0
Nodes (0): 

### Community 33 - "Community 33"
Cohesion: 1.0
Nodes (0): 

### Community 34 - "Community 34"
Cohesion: 1.0
Nodes (1): Decision: Combat as Separate Scene (Dragon Quest style)

### Community 35 - "Community 35"
Cohesion: 1.0
Nodes (1): Decision: Hidden Dice Rolls (Visual Feedback Only)

### Community 36 - "Community 36"
Cohesion: 1.0
Nodes (1): Decision: Linear Map Progression (No Open World)

### Community 37 - "Community 37"
Cohesion: 1.0
Nodes (1): Decision: WASD Movement in Exploration

### Community 38 - "Community 38"
Cohesion: 1.0
Nodes (1): GSD Workflow (plan-phase to execute-phase to transition)

### Community 39 - "Community 39"
Cohesion: 1.0
Nodes (1): Floor Tile Sprite (tile_piso.png)

## Knowledge Gaps
- **23 isolated node(s):** `IClassAbility`, `IRacialPower`, `EquipmentItem`, `RaceData`, `SkillCatalog` (+18 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **Thin community `Community 21`** (2 nodes): `IClassAbility.cs`, `IClassAbility`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 22`** (2 nodes): `IRacialPower.cs`, `IRacialPower`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 23`** (2 nodes): `EquipmentItem`, `EquipmentItem.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 24`** (2 nodes): `RaceData.cs`, `RaceData`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 25`** (2 nodes): `SkillCatalog.cs`, `SkillCatalog`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 26`** (2 nodes): `CombatSignals`, `CombatSignals.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 27`** (2 nodes): `Wall Tile (tile_parede)`, `Tile Sprites Asset Folder`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 28`** (1 nodes): `PowerTrigger.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 29`** (1 nodes): `ResetOn.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 30`** (1 nodes): `AttributeType.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 31`** (1 nodes): `SkillDefinition.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 32`** (1 nodes): `RuptureBroken.Tests.AssemblyInfo.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 33`** (1 nodes): `RuptureBroken.Tests.GlobalUsings.g.cs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 34`** (1 nodes): `Decision: Combat as Separate Scene (Dragon Quest style)`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 35`** (1 nodes): `Decision: Hidden Dice Rolls (Visual Feedback Only)`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 36`** (1 nodes): `Decision: Linear Map Progression (No Open World)`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 37`** (1 nodes): `Decision: WASD Movement in Exploration`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 38`** (1 nodes): `GSD Workflow (plan-phase to execute-phase to transition)`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 39`** (1 nodes): `Floor Tile Sprite (tile_piso.png)`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `CombatManager` connect `Community 0` to `Community 8`, `Community 11`, `Community 12`, `Community 7`?**
  _High betweenness centrality (0.170) - this node is a cross-community bridge._
- **Why does `CharacterCreationUI` connect `Community 3` to `Community 2`?**
  _High betweenness centrality (0.159) - this node is a cross-community bridge._
- **Why does `CombatHUD` connect `Community 4` to `Community 3`?**
  _High betweenness centrality (0.086) - this node is a cross-community bridge._
- **What connects `IClassAbility`, `IRacialPower`, `EquipmentItem` to the rest of the system?**
  _23 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Community 0` be split into smaller, more focused modules?**
  _Cohesion score 0.11 - nodes in this community are weakly interconnected._
- **Should `Community 1` be split into smaller, more focused modules?**
  _Cohesion score 0.09 - nodes in this community are weakly interconnected._
- **Should `Community 2` be split into smaller, more focused modules?**
  _Cohesion score 0.11 - nodes in this community are weakly interconnected._