---
plan: 07-05
phase: 07-inimigos-e-ai
status: complete
gap_closure: true
completed: 2026-06-29
---

## Summary

Gap closure plan — dois fixes cirúrgicos identificados na VERIFICATION.md da Phase 07.

## Fixes Aplicados

### CR-01 (BLOCKER) — Tier setter auto-sincroniza Data

**Arquivo:** `Scripts/Combat/EnemyController.cs`

Converteu `Tier` de auto-property para full property com backing field `_tier` e setter que chama `Data = EnemyData.ForTier(value)`. Qualquer atribuição a `ec.Tier` (incluindo `CombatScene ec.Tier = (i == 0) ? tier : EnemyTier.Fraco`) agora sincroniza `Data` imediatamente — inimigos do slot 0 com tier Médio/Forte/Chefe recebem os stats corretos em runtime.

### CR-02 (WARNING) — Bounds check em GetEnemyCellPublic

**Arquivo:** `Scripts/Combat/CombatManager.cs`

Converteu `GetEnemyCellPublic(int index)` de expression-body para block-body com guard `if (index < 0 || index >= _enemies.Count) return Vector2I.Zero;`. Padrão idêntico ao já presente em `GetEnemyName`. API pública não lança `ArgumentOutOfRangeException` para índices inválidos.

## Resultado dos Testes

```
dotnet test Tests/
Passed! - Failed: 0, Passed: 147, Skipped: 0, Total: 147
```

Nenhuma regressão — os fixes não alteram lógica de negócio testada.

## Verificação Humana Pendente

Plan 04 Task 2 (checkpoint human-verify) ainda aguarda:
1. Rodar combate 1-vs-3 completo no editor Godot e confirmar que não trava
2. Após CR-01: verificar que o inimigo principal do tier (ex: Chefe roxo) tem Def 16 / HP 22 — não Def 10 / HP 5 (Fraco)

## key-files

### created
(nenhum arquivo novo)

### modified
- Scripts/Combat/EnemyController.cs — Tier: full property com setter CR-01
- Scripts/Combat/CombatManager.cs — GetEnemyCellPublic: bounds guard CR-02
