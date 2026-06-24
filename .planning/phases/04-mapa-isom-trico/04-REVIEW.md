---
phase: 04-mapa-isometrico
reviewed: 2026-06-24T00:00:00Z
depth: standard
files_reviewed: 8
files_reviewed_list:
  - Scripts/Character/PlayerColorMapper.cs
  - Scripts/Character/PlayerController.cs
  - Scripts/Combat/EnemyController.cs
  - Scripts/Systems/EnemyData.cs
  - Scripts/World/WorldScene.cs
  - Tests/Character/PlayerColorMapperTests.cs
  - Tests/Systems/EnemyDataTests.cs
  - Tests/RuptureBroken.Tests.csproj
findings:
  critical: 0
  warning: 2
  info: 2
  total: 4
status: issues_found
---

# Phase 4: Code Review Report

**Reviewed:** 2026-06-24
**Depth:** standard
**Files Reviewed:** 8
**Status:** issues_found

## Summary

Revisão do código da Phase 4 (mapa isométrico, movimento WASD, câmera, inimigo placeholder com aggro Area2D e trigger de combate via signal). O código está bem estruturado e segue os padrões do projeto: separação clara entre POCO (testável em xUnit) e nós Godot, guarda de null em exportações, sem dependências circulares.

Dois avisos foram identificados: (1) o guard de identidade do player no aggro é implementado via tipo `CharacterBody2D`, o que é frágil para evolução futura; (2) o handler `OnCombatTriggered` acessa o nó Player por string literal sem guard de null, podendo lançar `NullReferenceException` em runtime se o nó não existir na cena. Dois itens informativos menores completam o relatório.

---

## Warnings

### WR-01: Guard de aggro identifica player por tipo, não por identidade

**File:** `Scripts/Combat/EnemyController.cs:37`

**Issue:** O método `OnAggroAreaBodyEntered` usa `body is not CharacterBody2D` como guard negativo para filtrar colisões. A intenção documentada é disparar combate somente quando o player entra na área. Contudo, qualquer `CharacterBody2D` na cena — inclusive um segundo inimigo ou projectile futuro — também passará pelo guard e emitirá `CombatTriggered`. Em Phase 4 com um único inimigo e um único player isso funciona, mas a lógica é semanticamente incorreta e quebrará assim que um segundo `CharacterBody2D` (e.g. outro inimigo, summon, NPC) for adicionado à WorldScene.

**Fix:** Identificar o player via grupo Godot ou via checagem de tipo mais específica. A abordagem mais leve sem adicionar dependências:

```csharp
// Em PlayerController._Ready() (ou no WorldScene ao instanciar):
//   AddToGroup("Player");

private void OnAggroAreaBodyEntered(Node2D body)
{
    if (_combatStarted) return;
    // Guard por grupo em vez de tipo genérico
    if (!body.IsInGroup("Player")) return;

    _combatStarted = true;
    EmitSignal(SignalName.CombatTriggered);
}
```

Alternativamente, `body is PlayerController` (importando o namespace) fornece type-safety em tempo de compilação sem depender de string de grupo.

---

### WR-02: Acesso a nó "Player" por string literal sem guard em OnCombatTriggered

**File:** `Scripts/World/WorldScene.cs:90`

**Issue:** `GetNode<CharacterBody2D>("Player")` é chamado dentro de `OnCombatTriggered`, que é invocado via signal do EnemyController (fora do controle direto de `_Ready`). Se o nó filho chamado `"Player"` não existir na cena (renomeação, refactor de cena, testes headless), o método lança `InvalidCastException` ou `NullReferenceException` em runtime sem mensagem amigável. O restante de `_Ready` já usa o padrão `null!` + `GetNode` sem guard, o que é aceitável para nós obrigatórios, mas um nó acessado dentro de um handler de signal merece tratamento explícito.

**Fix:** Cachear o player em `_Ready` (como já é feito com `_tileMap` e `_enemy`), ou adicionar um guard com log antes do acesso:

```csharp
// Opção 1 — caching em _Ready (preferível):
private EnemyController _enemy = null!;
private CharacterBody2D _player = null!;   // adicionar campo

public override void _Ready()
{
    _tileMap = GetNode<TileMapLayer>("TileMapLayer");
    _enemy   = GetNode<EnemyController>("EnemyController");
    _player  = GetNode<CharacterBody2D>("Player");   // cache aqui

    GenerateArena();
    _enemy.CombatTriggered += OnCombatTriggered;
}

private void OnCombatTriggered()
{
    GD.Print($"Combate iniciado com {_enemy.Data.Name}!");
    _player.SetPhysicsProcess(false);   // sem GetNode em signal handler
}
```

Isso também torna o handler de combate mais eficiente (sem busca de nó por string em cada invocação).

---

## Info

### IN-01: Typo no nome do método de teste EnemyDataTests

**File:** `Tests/Systems/EnemyDataTests.cs:9`

**Issue:** O método está nomeado `Fraco_Name_IsInimigFraco` — falta o "o" em "Inimigo". O valor esperado `"Inimigo Fraco"` está correto; apenas o nome do método está errado. Não afeta a execução do teste, mas prejudica a leitura dos relatórios de teste.

**Fix:**
```csharp
// Antes:
public void Fraco_Name_IsInimigFraco()

// Depois:
public void Fraco_Name_IsInimigoFraco()
```

---

### IN-02: `isoDirection.Length()` calculado duas vezes em _PhysicsProcess

**File:** `Scripts/Character/PlayerController.cs:40,47`

**Issue:** `isoDirection.Length()` é avaliado na linha 40 (para calcular `Velocity`) e novamente na linha 47 (para decidir o flip do sprite). Para a frequência de execução de `_PhysicsProcess` (60× por segundo), o custo é desprezível, mas o valor intermediário poderia ser cacheado para clareza.

**Fix:**
```csharp
float len = isoDirection.Length();

Velocity = len > 0.0f
    ? isoDirection.Normalized() * Speed
    : Vector2.Zero;

MoveAndSlide();

if (len > 0.0f)
    GetNode<Sprite2D>("Sprite2D").FlipH = isoDirection.X < 0;
```

---

_Reviewed: 2026-06-24_
_Reviewer: Claude (gsd-code-reviewer)_
_Depth: standard_
