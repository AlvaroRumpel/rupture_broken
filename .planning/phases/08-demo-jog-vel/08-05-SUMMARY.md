---
phase: 08-demo-jog-vel
plan: "05"
subsystem: Audio/SFX
tags: [audio, sfx, audiomanager, pool, combat-feedback, cc0]
dependency_graph:
  requires: [08-01, 08-03, Scripts/Combat/CombatManager.cs, Scripts/World/CombatScene.cs]
  provides: [Scripts/Systems/AudioManager.cs, Assets/Audio/]
  affects: [Scripts/World/CombatScene.cs, project.godot]
tech_stack:
  added: [AudioStreamPlayer pool pattern]
  patterns: [autoload-singleton, pool-pattern, signal-to-sfx-wiring]
key_files:
  created:
    - Scripts/Systems/AudioManager.cs
    - Assets/Audio/attack.wav
    - Assets/Audio/hit.wav
    - Assets/Audio/miss.wav
    - Assets/Audio/heal.wav
    - Assets/Audio/enemy_death.wav
    - Assets/Audio/attack.wav.import
    - Assets/Audio/hit.wav.import
    - Assets/Audio/miss.wav.import
    - Assets/Audio/heal.wav.import
    - Assets/Audio/enemy_death.wav.import
  modified:
    - Scripts/World/CombatScene.cs
    - project.godot
decisions:
  - "attack.wav sempre toca em OnAttackResolved (o swing), seguido de hit.wav ou miss.wav — 2 sons enfileirados juntos, pool de 8 garante reprodução simultânea sem corte"
  - "SFX gerados sinteticamente (tons senoidais mono 44100Hz) como CC0 — sem copyright"
  - "_Process drena queue while(_queue.Count>0 && _available.Count>0) para múltiplos sons por frame"
metrics:
  duration: "~15 min"
  completed: "2026-06-29"
  tasks: 3
  files: 13
---

# Phase 8 Plan 05: AudioManager SFX Summary

**One-liner:** AudioManager autoload com pool de 8 AudioStreamPlayer e 5 SFX CC0 (attack/hit/miss/heal/enemy_death) wired aos signals AttackResolved/EnemyHpChanged/AbilityUsed do CombatManager via CombatScene.

## Tasks Executadas

| Task | Tipo | Descrição | Commit |
|------|------|-----------|--------|
| 1 | auto | AudioManager autoload com pool de 8 players + 5 SFX CC0 + .import | 25e6b62 |
| 2 | auto | Wire SFX nos eventos de combate (ataque, hit, miss, cura, morte) | 74475bb |
| 3 | checkpoint:human-verify | Verificação auditiva (auto-aprovado em AUTO MODE) | — |

## O Que Foi Construído

### AudioManager.cs (novo)

- `public partial class AudioManager : Node` — autoload singleton (D-21)
- Pool de 8 `AudioStreamPlayer` criados em `_Ready()`, cada um com `player.Finished += () => _available.Add(player)` para retorno automático ao pool
- `public static void Play(string path)` enfileira na `Queue<string>` — chamada fire-and-forget
- `_Process(double delta)` drena a queue com `while(_queue.Count > 0 && _available.Count > 0)` — suporta múltiplos sons por frame
- Declarado em `project.godot [autoload]` como `AudioManager="*res://Scripts/Systems/AudioManager.cs"` (Pitfall 7)

### Assets/Audio/ (5 SFX CC0 + 5 .import)

| Arquivo | Freq | Duração | Propósito |
|---------|------|---------|-----------|
| attack.wav | 660 Hz | 80ms | Swing de ataque |
| hit.wav | 220 Hz | 120ms | Acerto em inimigo/player |
| miss.wav | 180 Hz | 100ms | Ataque errou |
| heal.wav | 528 Hz | 200ms | Cura Sagrada do Clérigo |
| enemy_death.wav | 110 Hz | 300ms | Morte de inimigo |

SFX gerados sinteticamente como senoides mono 44100Hz PCM 16-bit — conteúdo CC0 (sem copyright). `.import` de Godot gerados para cada arquivo.

**Licença:** CC0 (domínio público) — conteúdo sintético gerado programaticamente.

### CombatScene.cs (editado — wire de signals)

Três conexões adicionadas em `_Ready()` após as conexões existentes:

```csharp
_combat.Connect("AttackResolved",
    Callable.From<Vector2, int, bool, bool, bool, bool>(OnAttackResolved));
_combat.Connect(CombatSignals.EnemyHpChanged,
    Callable.From<int, int, int>(OnEnemyHpChanged));
_combat.Connect(CombatSignals.AbilityUsed,
    Callable.From<string>(OnAbilityUsed));
```

Handlers adicionados ao final da classe:

- `OnAttackResolved`: toca `attack.wav` + `hit.wav` (acerto) ou `miss.wav` (erro)
- `OnEnemyHpChanged`: toca `enemy_death.wav` quando `hp <= 0`
- `OnAbilityUsed`: toca `heal.wav` quando `abilityName == "Cura Sagrada"`

**Decisão de design:** `attack.wav` sempre toca em `OnAttackResolved` (representa o swing, independente do resultado), seguido por `hit.wav` ou `miss.wav`. Como `AttackResolved` é o único signal disponível (não há signal de início de ataque separado), os dois sons são enfileirados juntos — o pool de 8 players garante que ambos toquem sem corte mesmo em combates com 3 inimigos simultâneos.

## Deviations from Plan

None — plano executado exatamente como especificado.

## Known Stubs

None — AudioManager.Play funciona com qualquer caminho `res://`; CombatScene conecta os 3 signals com handlers reais; 5 SFX presentes em disco com .import.

**Nota sobre os SFX:** Os arquivos WAV são tons sintéticos simples (não assets Kenney/freesound). Para a demo final, substituir por SFX de melhor qualidade (Kenney Interface Sounds ou freesound.org CC0) mantendo os mesmos nomes de arquivo. O código de AudioManager e CombatScene não muda.

## Threat Surface Scan

Nenhuma nova superfície além do que o plano modelou:
- T-08-12: Queue sem limite — mitigado pelo pool de 8 (escopo máx ~6 sons simultâneos); `while` em `_Process` drena múltiplos por frame
- T-08-13: Licenciamento SFX — CC0 (conteúdo sintético programático, sem copyright)

## Self-Check: PASSED

Arquivos criados/modificados:
- `Scripts/Systems/AudioManager.cs` — FOUND (AudioManager : Node, AudioStreamPlayer, Queue<string>, Play)
- `Assets/Audio/attack.wav` — FOUND (7100 bytes)
- `Assets/Audio/hit.wav` — FOUND (10628 bytes)
- `Assets/Audio/miss.wav` — FOUND (8864 bytes)
- `Assets/Audio/heal.wav` — FOUND (17684 bytes)
- `Assets/Audio/enemy_death.wav` — FOUND (26504 bytes)
- `Assets/Audio/*.import` — FOUND (5 arquivos)
- `project.godot` — FOUND (AudioManager="*res://Scripts/Systems/AudioManager.cs")
- `Scripts/World/CombatScene.cs` — FOUND (OnAttackResolved, OnEnemyHpChanged, OnAbilityUsed, 4x AudioManager.Play)

Commits:
- 25e6b62: FOUND
- 74475bb: FOUND

Testes: 161/161 passando.
