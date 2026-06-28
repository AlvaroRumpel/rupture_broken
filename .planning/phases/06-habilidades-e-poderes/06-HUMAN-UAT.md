---
status: passed
phase: 06-habilidades-e-poderes
source: [06-03-PLAN.md]
started: 2026-06-27T00:00:00Z
updated: 2026-06-27T00:00:00Z
---

## Current Test

Verificação humana completa — 2026-06-27

## Tests

### 1. Guerreiro — Golpe Poderoso
expected: clicar "Golpe Poderoso" → inimigo vermelho → atacar adjacente → dano +3, botão "(Usado)"
result: passed

### 2. Mago — Magias com contador
expected: 2 botões (Simples 3/3, Forte 1/1); uso decrementa contador; Forte fica "(Esgotada)"
result: passed

### 3. Clérigo — Cura Sagrada
expected: modo mira → próprio tile → HP sobe, botão "(Usado)"
result: passed

### 4. Orc — Fúria Orc
expected: botão dourado ✓ → próximo ataque com +1d4 dano
result: passed

### 5. Humano — Determinação Humana
expected: botão dourado ✓ → próximo ataque com +2 no roll. Após usar Determinação Humana e VENCER o combate, iniciar novo combate: o botão Determinação Humana deve permanecer (Usado)/indisponível (1x/descanso longo, RACE-01) — diferente das outras habilidades que voltam disponíveis.
result: passed

### 6. Elfo — Reflexo Élfico (janela reativa)
expected: turno inimigo após acerto → janela aparece → "Reflexo Élfico" rerola d20 do inimigo
result: passed

### 7. Anão — Corpo de Pedra (janela reativa)
expected: mesma janela → "Corpo de Pedra" reduz dano recebido em 1d4+1
result: passed

### 8. Ladino — Oportunista automático
expected: +4 automático no 1º ataque, sem botão visível
result: passed

### 9. Reset por combate
expected: vencer combate → novo combate → botões "(Usado)" voltam disponíveis. EXCEÇÃO: Determinação Humana (Humano) NÃO volta disponível entre combates — só após Descanso Longo (RACE-01).
result: passed

### 10. Reset por descanso longo
expected: gastar magias → "Descanso Longo" no mapa → Magia Simples volta 3/3, Forte 1/1. Determinação Humana também volta disponível após o Descanso Longo.
result: passed

## Summary

total: 10
passed: 10
issues: 0
pending: 0
skipped: 0
blocked: 0

## Gaps
