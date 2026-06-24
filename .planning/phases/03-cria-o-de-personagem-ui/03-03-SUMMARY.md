---
phase: "03"
plan: "03-03"
subsystem: CharacterCreation Wizard
status: human_verification_pending
tags: [ui, wizard, character-creation, godot-scene]
key-files:
  created:
    - Scenes/CharacterCreation.tscn
    - Scripts/UI/CharacterCreationUI.cs
  modified: []
metrics:
  tasks_total: 3
  tasks_auto: 2
  tasks_checkpoint: 1
  tests_before: 58
  tests_after: 58
---

# Plan 03-03 Summary — CharacterCreation Wizard

## Commits

| Task | Commit | Description |
|------|--------|-------------|
| 1 | 913a13c | feat(03-03): create CharacterCreation.tscn — 6-step wizard scene structure |
| 2 | b6c9542 | feat(03-03): implement CharacterCreationUI.cs — wizard view driving CharacterCreationFlow |
| CP | — | Human verification pending |

## What Was Built

**CharacterCreation.tscn** — cena Godot com 6 containers de passo (Step1–Step6) dentro de um MarginContainer. Cada step tem os nós necessários: listas de raça/classe (populadas em código), linhas de atributo com +/-, label de perícias, LineEdit de nome, e label de resumo. Footer com BtnVoltar + BtnProximo (desabilitado por padrão). Pathnames corretos no formato .tscn (caminhos completos desde a raiz).

**CharacterCreationUI.cs** — script mestre que dirige `CharacterCreationFlow` sem duplicar lógica:
- `ShowStep(int)` — alterna visibilidade, atualiza header "Passo N de 6: X", muda texto do BtnProximo para "Entrar no Mundo" no passo 6
- `PopulateRaceList/ClassList/AttrRows` — nós dinâmicos criados em código (evita hardcoding na cena)
- `RefreshAttributeStep` — atualiza valores, desabilita +/- nos limites [-1,+3], preview HP/Defesa em tempo real
- `RefreshSkillsStep` — exibe perícias com "✓ " prefix
- `UpdateNextButton` — usa `flow.IsStepValid()` (não ValidatePointTotal que lança exceção)
- `OnConfirmar` — BuildCharacter → GameState → SaveCharacter → UILayer.SetHudVisible(true) → GoTo(WorldScene)

## Decisions Honored

| Decision | Status |
|----------|--------|
| D-05 Wizard linear 6 passos | ✓ ShowStep() + _currentStep |
| D-07 Header "Passo N de 6: X" | ✓ ShowStep() atualiza header |
| D-08 Passo 6 = Resumo + "Entrar no Mundo" | ✓ BtnProximo.Text muda no passo 6 |
| D-09 Raça com descrição + placeholder cor | ✓ OnRaceSelected + PlaceholderAssets |
| D-10 Classe com equipamento silencioso | ✓ flow.SelectClass() aplica preset |
| D-11 Atributos +/- com preview HP/Defesa | ✓ RefreshAttributeStep |
| D-12 Perícias auto com checkmarks | ✓ RefreshSkillsStep com "✓ " |
| D-13 Nome via LineEdit | ✓ OnNameChanged → flow.SetName |
| D-14 BtnProximo desabilitado se inválido | ✓ UpdateNextButton + IsStepValid |
| D-15 Sem mensagens de erro verbais | ✓ só estado do botão comunica |
| D-19 HUD oculto durante criação | ✓ _Ready → SetHudVisible(false) |
| D-20 SaveCharacter antes de GoTo | ✓ OnConfirmar ordem correta |
| D-23 Placeholder cor por raça | ✓ ColorForRace() + CreateSolidColorTexture |

## Deviations

Nenhum.

## Self-Check: PASSED (automated)

- 58/58 testes xUnit verdes
- CharacterCreation.tscn com pathnames corretos (lição do fix do MainMenu.tscn)
- CharacterCreationUI.cs compila sem erros

## Pending: Human Verification

Verificar no Godot:
1. Clicar "Novo Jogo" no MainMenu → CharacterCreation.tscn carrega sem crash
2. Passo 1 (Raça): 4 botões de raça aparecem; ao clicar, descrição do poder exibe e "Próximo" habilita
3. Passo 3 (Atributos): labels de valor atualizam, HP/Defesa atualizam em tempo real; botão "+" desabilita com pontos esgotados
4. Passo 5 (Nome): campo de texto aceita input; "Próximo" só habilita com nome não-vazio
5. Passo 6 (Resumo): texto completo exibe raça/classe/atributos/HP/Defesa/equipamento; botão diz "Entrar no Mundo"
6. Clicar "Entrar no Mundo": salva e navega para WorldScene.tscn (erro esperado se WorldScene não existe ainda)
