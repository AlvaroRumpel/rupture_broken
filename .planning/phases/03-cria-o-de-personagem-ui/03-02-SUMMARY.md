---
phase: 03-cria-o-de-personagem-ui
plan: "02"
subsystem: UI / Scene Architecture
tags: [mainmenu, autoload, ui-layer, scene-management, pitfall-resolution]
dependency_graph:
  requires: [Scripts/Systems/SceneManager.cs, Scripts/Systems/GameState.cs, Scripts/Character/CharacterData.cs, Scripts/Character/RaceData.cs, Scripts/Character/ClassData.cs]
  provides: [Scenes/MainMenu.tscn, Scripts/UI/MainMenuUI.cs, Scripts/UI/UILayer.cs, Scenes/UI.tscn]
  affects: [project.godot, Scenes/Main.tscn]
tech_stack:
  added: []
  patterns: [autoload-canvaslayer, getnode-fallback-for-handcrafted-tscn, delegate-signal-connection]
key_files:
  created:
    - Scripts/UI/UILayer.cs
    - Scenes/UI.tscn
    - Scenes/MainMenu.tscn
    - Scripts/UI/MainMenuUI.cs
  modified:
    - project.godot
    - Scenes/Main.tscn
decisions:
  - "Opção B do Pitfall 1: CanvasLayer movido para autoload UILayer registrado em project.godot; sobrevive a ChangeSceneToFile"
  - "GetNode fallback em _Ready() para nós não atribuídos via [Export]: compatível com .tscn hand-crafted sem editor"
  - "Botão Continuar inicia oculto na cena e é controlado por ResourceLoader.Exists em runtime (não depende do editor)"
metrics:
  duration_seconds: 188
  completed_date: "2026-06-24"
  tasks_completed: 2
  tasks_total: 3
  files_created: 4
  files_modified: 2
---

# Phase 03 Plan 02: MainMenu + UILayer Autoload Summary

**One-liner:** CanvasLayer persistente movida para autoload `UILayer` (resolve Pitfall 1 do ChangeSceneToFile) e `MainMenu.tscn` implementado como ponto de entrada com Novo Jogo + Continuar com resumo de save.

## Tasks Completed

| Task | Nome | Commit | Arquivos |
|------|------|--------|---------|
| 1 | Mover UI para autoload UILayer e ajustar Main.tscn + project.godot | e434189 | Scripts/UI/UILayer.cs, Scenes/UI.tscn, Scenes/Main.tscn, project.godot |
| 2 | Criar MainMenu.tscn + MainMenuUI.cs | 1d63368 | Scenes/MainMenu.tscn, Scripts/UI/MainMenuUI.cs |

## Task Pending (Checkpoint)

| Task | Nome | Status |
|------|------|--------|
| 3 | Verificação humana — MainMenu carrega e navega | Aguardando verificação |

## What Was Built

### UILayer (autoload persistente)
- `Scripts/UI/UILayer.cs`: `public partial class UILayer : CanvasLayer` com singleton `Instance`, `SetHudVisible(bool v)`, inicia `Visible = false` (D-19), imprime "UILayer initialized" ao carregar.
- `Scenes/UI.tscn`: cena raiz `CanvasLayer` com script `UILayer.cs` anexado.
- `project.godot`: `UILayer="*res://Scenes/UI.tscn"` adicionado aos autoloads (após SceneManager).
- Pitfall 1 resolvido: autoloads sobrevivem a `ChangeSceneToFile` — o CanvasLayer não é mais destruído ao trocar de cena.

### Main.tscn simplificado
- Removida instância de `WorldScene.tscn` (filho) — já não é ponto de entrada direto.
- Removido nó `UI` CanvasLayer — movido para autoload.
- `run/main_scene` alterado de `Main.tscn` para `MainMenu.tscn`.

### MainMenu.tscn + MainMenuUI.cs
- Cena `Control` full-rect com `VBoxContainer` centralizado contendo: `TitleLabel` ("RUPTURE BROKEN"), `BtnNovoJogo`, `BtnContinuar` (hidden), `ResumoPanel` (hidden) com `ResumoLabel` e `BtnEntrarMundo`.
- `MainMenuUI._Ready()`: oculta HUD (`UILayer.Instance.SetHudVisible(false)`), verifica save (`ResourceLoader.Exists`), conecta sinais com delegates tipados.
- `OnNovoJogo()`: `SceneManager.Instance.GoTo("res://Scenes/CharacterCreation.tscn")` (D-02).
- `OnContinuar()`: `GameState.Instance.LoadCharacter()` + guard `Character is CharacterData c` → exibe resumo (T-03-04).
- `OnEntrarMundo()`: `SceneManager.Instance.GoTo("res://Scenes/WorldScene.tscn")` (D-03).

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 1 - Bug] Propriedades incorretas de RaceData e ClassData no BuildResumo**
- **Found during:** Task 2 — leitura de RaceData.cs e ClassData.cs antes de escrever MainMenuUI.cs
- **Issue:** Plan referenciava `c.Race?.RacialPower` e `c.Class?.ClassAbility`, mas as propriedades reais são `Power` e `Ability` respectivamente.
- **Fix:** Usado `c.Race?.Power?.Description` e `c.Class?.Ability?.Description` no método `BuildResumo`.
- **Files modified:** Scripts/UI/MainMenuUI.cs
- **Commit:** incluído em 1d63368

**2. [Rule 2 - Missing] GetNode fallback para .tscn criado sem editor**
- **Found during:** Task 2 — ao criar MainMenu.tscn manualmente (sem Godot editor), os `[Export]` fields não são automaticamente vinculados aos nós da cena.
- **Fix:** Adicionado padrão `??=` em `_Ready()` para resolver nós via `GetNode<T>()` quando não atribuídos via `[Export]`. Ambas as formas funcionam — editor atribui via Export, código usa GetNode como fallback.
- **Files modified:** Scripts/UI/MainMenuUI.cs
- **Commit:** incluído em 1d63368

## Known Stubs

Nenhum. Os dois botões funcionais têm lógica implementada. `CharacterCreation.tscn` ainda não existe (criada no Plan 03), mas é apenas um caminho de string passado a `GoTo` — sem dependência de compilação. O clique em "Novo Jogo" vai disparar um erro de cena não encontrada no runtime até Plan 03 ser executado (comportamento esperado e documentado no checkpoint de verificação Task 3).

## Threat Flags

Nenhuma superfície nova além das documentadas no `<threat_model>` do plano.

- T-03-04 mitigado: `OnContinuar()` usa pattern matching `Character is CharacterData c` — save nulo ou corrompido não abre o resumo (falha silenciosa).

## Self-Check: PASSED

| Item | Status |
|------|--------|
| Scripts/UI/UILayer.cs | FOUND |
| Scenes/UI.tscn | FOUND |
| Scenes/MainMenu.tscn | FOUND |
| Scripts/UI/MainMenuUI.cs | FOUND |
| Commit e434189 (Task 1) | FOUND |
| Commit 1d63368 (Task 2) | FOUND |
