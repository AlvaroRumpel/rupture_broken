---
phase: 05-sistema-de-combate
plan: "04"
subsystem: World
tags: [combat-wiring, popup, long-rest, checkpoint, superseded]
dependency_graph:
  requires: [05-02, 05-03]
  provides: [CombatEndPopup, WorldScene combat wiring (in-place), long rest button]
  affects: []
tech_stack:
  added: []
  patterns: [popup modal via fábrica estática Show(), QueueFree só após callback de popup (Pitfall 7)]
key_files:
  created:
    - Scripts/UI/CombatEndPopup.cs
  modified:
    - Scripts/World/WorldScene.cs
    - Scripts/Combat/CombatManager.cs
decisions:
  - "CombatManager e CombatHUD instanciados como filhos da WorldScene (combate in-place) — única forma de fechar o loop com o que existia até Phase 5"
  - "QueueFree do inimigo só dentro do callback onConfirm do popup de vitória (Pitfall 7, T-05-13)"
  - "Derrota: reset CurrentHp=MaxHp ANTES de ReloadCurrentScene (D-17, T-05-14) — evita estado inconsistente pós-reload"
  - "Descanso Longo: defesa dupla — guard IsInCombat no handler + botão oculto durante combate (T-05-12)"
metrics:
  duration: "~40min (incl. 6 commits de fix pós-checkpoint)"
  completed_date: "2026-06-25"
  tasks_completed: 3
  tasks_total: 3
  files_created: 1
  files_modified: 2
---

# Phase 5 Plan 04: Fechamento da Fase — Wiring de Combate + Descanso Longo Summary

**SUMMARY RETROATIVO** — escrito em 2026-06-30 durante fechamento da Milestone v1.0, reconstruído a partir do PLAN.md e dos commits reais (nenhum SUMMARY foi gerado no momento da execução original em 2026-06-25).

**One-liner:** Combate in-place na WorldScene (CombatManager+CombatHUD como filhos diretos) com popups de vitória/derrota e botão de Descanso Longo na exploração; checkpoint humano aprovado validando o loop completo.

## What Was Built

Task 1 — `Scripts/UI/CombatEndPopup.cs` (novo) + wiring em `Scripts/World/WorldScene.cs`:
- `CombatEndPopup.Show(parent, playerWon, onConfirm)` — popup modal com título "Vitória!"/"Derrota!" e botão "Continuar"/"Reiniciar".
- `OnCombatTriggered` reescrito: instancia `CombatManager` como filho da WorldScene, `CombatHUD` sob `UILayer.Instance`, conecta `CombatEnded` e chama `Initialize`.
- `OnCombatEnded`: fuga retorna direto à exploração sem popup; vitória libera o inimigo (`QueueFree`) só após fechar o popup; derrota reseta HP e recarrega a cena.
- Fix incidental em `CombatManager.cs`: `GetGlobalMousePosition()` → `GetViewport().GetMousePosition()`.

Task 2 — Botão de Descanso Longo (mesma commit `eb45472`, não separado):
- Botão "Descanso Longo" adicionado a `UILayer.Instance`, oculto durante combate.
- `OnRestLong` chama `RulesEngine.RestLong` com guard `IsInCombat`.

Task 3 — Checkpoint humano aprovado, mas revelou bugs de layout que geraram 6 commits de fix adicionais:
`8dd1ebe`, `32b6ba7`, `51b4da4`, `7099691`, `75341de`, `8f430cc` — todos sobre HP inicial/botões invisíveis e layout responsivo do `CombatHUD` (anchors → Position/Size absolutos → `DisplayServer.WindowGetSize` → `GetVisibleRect` sem stretch).

## Tasks Completed

| Task | Name | Commit | Files |
|------|------|--------|-------|
| 1 | CombatEndPopup + wiring CombatManager/CombatHUD | eb45472 | CombatEndPopup.cs, WorldScene.cs, CombatManager.cs |
| 2 | Botão Descanso Longo (mesma commit que Task 1) | eb45472 | WorldScene.cs |
| 3 | Checkpoint human-verify — aprovado após 6 fixes de layout | 8dd1ebe…8f430cc | WorldScene.cs, CombatHUD.cs |

## Verification

- Build Godot headless compilou (confirmado pelos commits subsequentes que dependem do mesmo wiring).
- Checkpoint humano aprovado (loop completo: aggro → combate → vitória/derrota → exploração).
- `_enemy.QueueFree()` confirmado apenas dentro do callback do popup de vitória.
- Descanso Longo bloqueado em combate (guard + visibilidade).

## Deviations from Plan

- Task 2 não gerou commit próprio — foi incluída na mesma commit `eb45472` de Task 1 (plano previa commits separados).
- Checkpoint humano (Task 3) não aprovou de primeira — gerou 6 iterações de fix sobre layout do `CombatHUD` antes da aprovação final.

## Known Stubs

Nenhum identificado além dos já documentados no Plan.

## ⚠️ SUPERSEDED — Phase 8

A arquitetura **in-place** desta plan (CombatManager/CombatHUD como filhos diretos da WorldScene) foi **revertida na Phase 8** (decisão D-26, ver `.planning/STATE.md`): grid/câmera/arena desalinhavam e não havia saída limpa do combate. Phase 8 substituiu por `CombatScene.tscn` — cena separada, estilo tático, transição via `SceneManager`, arena 13×11 própria, câmera estática.

`CombatEndPopup.cs` e a lógica de Descanso Longo (`RulesEngine.RestLong`) permanecem válidos e em uso; o wiring in-place de `OnCombatTriggered` em `WorldScene.cs` foi substituído pelo fluxo via `SceneManager` da Phase 8.

## Threat Surface Scan

Threats T-05-12, T-05-13, T-05-14 do Plan mitigados conforme descrito acima. T-05-15 (save tampering) aceito como no Plan original.

## Self-Check

Commits verificados:
- `eb45472` feat(05-04): CombatEndPopup + WorldScene combat wiring — FOUND
- `8dd1ebe`…`8f430cc` fix(05-04) ×6 — FOUND

## Self-Check: PASSED (retroativo)
