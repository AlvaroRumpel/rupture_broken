---
status: partial
phase: 07-inimigos-e-ai
source: [07-VERIFICATION.md]
started: 2026-06-29T00:00:00Z
updated: 2026-06-29T00:00:00Z
---

## Current Test

[aguardando verificação humana]

## Tests

### 1. Combate completo 1-vs-3 no editor Godot
expected: 3 inimigos aparecem (1 do tier + 2 Fracos); lista de iniciativa mostra HP X/MaxX por combatente; cada inimigo age no seu turno (move + ataca quando adjacente); inimigo morto some da lista e da arena; "VITÓRIA" apenas quando 3 morrem; combate não trava; fuga devolve jogador ao mapa.
result: [pending]

### 2. Stats do inimigo principal do tier (pós-fix CR-01)
expected: Provocar combate com Chefe (roxo) — o inimigo no slot 0 deve ter HP 22 / Def 16 visível via floating damage ou Inspector do Godot. NÃO deve mostrar HP 5 / Def 10 (stats de Fraco).
result: [pending]

## Summary

total: 2
passed: 0
issues: 0
pending: 2
skipped: 0
blocked: 0

## Gaps
