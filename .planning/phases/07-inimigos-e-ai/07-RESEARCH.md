# Phase 7: Inimigos e AI - Research

**Pesquisado:** 2026-06-28
**Domínio:** C# / Godot 4.7 — multi-enemy combat, turn ordering, AI loop, HUD expansion
**Confiança:** HIGH

---

<user_constraints>
## User Constraints (from CONTEXT.md)

### Locked Decisions

**Composição dos Encontros**
- D-01: Sempre 3 inimigos por combate: 1 do tier que triggerou o combate + 2 Fracos como companheiros.
- D-02: WorldScene → GameState → CombatScene: EnemyController salva tier em `GameState.PendingEncounterTier`. CombatScene lê e spawna os 3 inimigos dinamicamente.
- D-03: Posições hardcoded: 3 tiles fixos no lado oposto ao jogador. Sem spawn dinâmico de posições.

**EnemyControllers na WorldScene**
- D-04: 4 EnemyControllers no mapa, um por tier com `[Export] EnemyTier`.
- D-05: Diferenciação visual por cor placeholder: Fraco=vermelho claro, Médio=laranja, Forte=vermelho escuro, Chefe=roxo.

**Ordem de Turnos**
- D-06: Iniciativa individual: jogador rola `1d20 + Agilidade`, cada inimigo rola `1d20` (sem modificador).
- D-07: Empate: jogador vence empate com qualquer inimigo; inimigos empatados desempatados por index.
- D-08: Morte → removido da ordem: HP ≤ 0 remove inimigo da lista e QueueFree'd.
- D-09: Vitória = todos os 3 inimigos com HP ≤ 0.

**HUD**
- D-10: Lista de iniciativa expandida com HP de cada combatente: `[Nome] HP X/MaxX`. Inimigos removidos ao morrer.
- D-11: `GetAttackableCells()` retorna todos os inimigos adjacentes. Player clica no inimigo desejado.

**Stats dos Tiers**
- D-12: Fraco — Def 10, HP 5, DamageDie d4 (já existe como `EnemyData.Fraco`)
- D-13: Médio — Def 12, HP 10, DamageDie d6
- D-14: Forte — Def 14, HP 16, DamageDie d8
- D-15: Chefe — Def 16, HP 22, DamageDie d8 (sem habilidade especial em Phase 7)

**Fuga**
- D-16: Fuga não remove o triggerer do mapa; volta ao mapa. Somente vitória completa marca como derrotado.

**Descanso Curto**
- D-17: Mantido igual ao Phase 5, sem mudança.

### Claude's Discretion

- Refactor `CombatManager._enemy` → `List<EnemyController> _enemies`; `_state.EnemyCurrentHp` → `Dictionary<EnemyController, int>` ou lista paralela
- Refactor signal `HpChanged` para suportar múltiplos inimigos (array ou re-emit por inimigo)
- Enum `EnemyTier { Fraco, Medio, Forte, Chefe }` em `EnemyData`; `EnemyController` tem `[Export] EnemyTier Tier`
- `EnemyData.Medio`, `EnemyData.Forte`, `EnemyData.Chefe` como fábricas estáticas
- `IsWalkable()`: tiles de todos os inimigos vivos bloqueados (não só 1)
- `IsWalkableForEnemy()`: bloqueado por player + outros inimigos
- Testes xUnit para lógica de multi-enemy (iniciativa, remoção de mortos, vitória coletiva)

### Deferred Ideas (OUT OF SCOPE)

- Remoção do descanso curto do combate
- Habilidades especiais do Chefe
- Stats com modificadores de Agilidade por tier
- Magias com efeito de área
- Arte de sprites reais
</user_constraints>

---

<phase_requirements>
## Phase Requirements

| ID | Descrição | Suporte na Research |
|----|-----------|---------------------|
| ENEMY-01 | 4 tiers de inimigo com stats Guri: Fraco (Def 10, HP 5, 1d4), Médio (Def 12, HP 10, 1d6), Forte (Def 14, HP 16, 1d8), Chefe (Def 16+, HP 22+, 1d8+) | EnemyData.cs precisa de 3 novas fábricas estáticas; EnemyTier enum para configuração no editor |
| ENEMY-02 | AI básica: inimigo move para adjacente ao jogador e ataca no seu turno; morre quando HP ≤ 0 | EnemyAI.cs POCO já implementado e testado; refactor do loop em StartEnemyTurn() para iterar `_enemies` |
</phase_requirements>

---

## Resumo

Esta fase expande o combate de 1-vs-1 para 1-vs-3, mantendo toda a lógica POCO já testada (EnemyAI) intacta. O trabalho central é um refactor do `CombatManager` — trocar o campo `_enemy` singular por `List<EnemyController> _enemies` e construir um loop de turnos que processa cada inimigo vivo em ordem de iniciativa. Três componentes novos são necessários: o enum `EnemyTier`, as fábricas de dados (`Medio`/`Forte`/`Chefe` em `EnemyData`), e o mecanismo de spawn dinâmico na `CombatScene` via `GameState.PendingEncounterTier`.

O maior risco de implementação é a reestruturação do sinal `HpChanged(int playerHp, int enemyHp)` — que hoje tem assinatura de inimigo único — para suportar N inimigos. A alternativa mais limpa e compatível com o HUD existente é emitir um sinal separado `EnemyHpChanged(int enemyIndex, int hp, int maxHp)` em vez de alterar o sinal já conectado, evitando quebrar os handlers existentes do CombatHUD. O sinal original `HpChanged` pode ser mantido apenas para o HP do jogador, ou substituído por `PlayerHpChanged`.

O loop async de turnos de inimigos requer atenção especial: cada inimigo executa `StartEnemyTurn(enemy)` sequencialmente (não em paralelo), com guards de estado após cada `await ToSignal(timer)` para detectar morte, fuga ou fim de combate durante a espera. Esse padrão já existe no código atual — o refactor é uma extensão, não uma reescrita.

**Recomendação principal:** Refatorar em duas camadas limpas — (1) dados/POCO novos (`EnemyTier`, fábricas, `CombatantData` record para a lista de iniciativa), e (2) Node Godot (`CombatManager`, `CombatScene`, `CombatHUD`) que consome esses dados. Todos os novos POCOs devem ter testes xUnit antes dos nós Godot.

---

## Project Constraints (from CLAUDE.md)

| Diretiva | Impacto na Phase 7 |
|----------|--------------------|
| Nunca inventar regras Guri | Stats de todos os tiers confirmados via vault (`sistema-guri.md`) antes de qualquer código |
| Engine: Godot 4.7 + C#/.NET | Sem GDScript; signals via `[Signal]` C#; `async void` + `ToSignal` para delays não-bloqueantes |
| Namespace raiz `RuptureBroken` | Novos arquivos: `Character.EnemyTier` em `Systems`, ou subnamespace consistente com o existente |
| Testes xUnit em `Tests/` separado | Toda lógica nova sem dependência Godot deve ter testes; `EnemyData.Medio/Forte/Chefe`, lógica de iniciativa multi-enemy |
| POCO + Node separados | `EnemyAI` (POCO) não muda; refactor só nos Nodes (`CombatManager`, `CombatScene`) |
| Signal sem payload para dados críticos | `PendingEncounterTier` passa pelo GameState, não como payload do signal |

---

## Stack Padrão

### Core (confirmado via leitura do codebase)
| Componente | Versão/Local | Propósito | Status |
|-----------|-------------|-----------|--------|
| `EnemyData.cs` | `Scripts/Systems/` | POCO de stats por tier | Existe (Fraco); adicionar Médio/Forte/Chefe |
| `EnemyAI.cs` | `Scripts/Combat/` | Pathfinding + adjacência (POCO) | Completo, sem mudança necessária |
| `EnemyController.cs` | `Scripts/Combat/` | Node Godot com aggro radius | Refactor: adicionar `EnemyTier`, cores por tier |
| `CombatManager.cs` | `Scripts/Combat/` | Orquestra loop de combate | Refactor principal desta fase |
| `GameState.cs` | `Scripts/Systems/` | Singleton: transfere dados entre cenas | Adicionar `PendingEncounterTier` |
| `CombatHUD.cs` | `Scripts/UI/` | HUD do combate | Expandir: lista de iniciativa multi-enemy, HP por inimigo |
| `CombatScene.tscn` | `Scenes/` | Cena tática separada | Ler tier, instanciar 3 inimigos, passar lista para Initialize() |
| `TurnState.cs` | `Scripts/Combat/` | Estado mutável do turno (POCO) | Expandir ou criar `CombatantData` record para lista de iniciativa |

### Novos Artefatos Necessários
| Artefato | Tipo | Propósito |
|---------|------|-----------|
| `EnemyTier` enum | POCO em `Systems` ou `Combat` | Configuração exportável no editor; escolha de cor e stats |
| `CombatantData` record | POCO | Estrutura de iniciativa: (Node referência, int InitRoll, bool IsPlayer, EnemyData?) |
| `EnemyHpChanged` signal | Signal em `CombatManager` | Payload: `(int enemyIndex, int hp, int maxHp)` — substitui o campo enemyHp do HpChanged |

---

## Architecture Patterns

### Estrutura de Dados da Lista de Iniciativa

O padrão mais limpo para a lista de N combatentes é um `record` POCO:

```csharp
// [VERIFIED: leitura do TurnState.cs e CombatManager.cs existentes]
// Colocado em Scripts/Combat/ junto ao TurnState.cs
public record CombatantData(
    bool   IsPlayer,
    int    InitiativeRoll,
    EnemyController? Enemy  // null para o jogador
);
```

`CombatManager` mantém `List<CombatantData> _turnOrder` ordenada por `InitiativeRoll` descendente após a rolagem inicial. O índice atual no loop é `_turnIndex`. A cada início de turno, avança para o próximo combatente vivo.

### Loop de Turno Multi-Enemy

```csharp
// [VERIFIED: extensão do padrão async void + ToSignal já usado em StartEnemyTurn()]
private async void AdvanceTurn()
{
    _turnIndex = (_turnIndex + 1) % _turnOrder.Count;

    // Pular combatentes mortos (removidos da lista ou com HP=0)
    // Alternativa mais simples: remover da lista ao morrer e não precisar pular
    var current = _turnOrder[_turnIndex];

    if (current.IsPlayer)
    {
        BeginPlayerTurn();
    }
    else
    {
        EmitSignal(SignalName.EnemyTurnStarted);
        await ExecuteEnemyTurn(current.Enemy!);
    }
}
```

**Decisão de discretion:** Remover inimigo morto da `_turnOrder` ao morrer (D-08) é mais simples do que pular na iteração. O índice deve ser decrementado ao remover um item antes do índice atual para manter consistência.

### Remoção de Inimigo Morto da Lista

```csharp
// [VERIFIED: padrão C# List<T> para remoção com ajuste de índice]
private void RemoveDeadEnemy(EnemyController enemy)
{
    int idx = _turnOrder.FindIndex(c => c.Enemy == enemy);
    if (idx < 0) return;

    _turnOrder.RemoveAt(idx);

    // Ajusta índice atual se o item removido era antes ou igual ao cursor
    if (idx <= _turnIndex)
        _turnIndex = Math.Max(0, _turnIndex - 1);

    enemy.QueueFree();
    _enemies.Remove(enemy);
}
```

### Spawn Dinâmico na CombatScene

```csharp
// [VERIFIED: extensão do _Ready() atual da CombatScene — leitura do padrão GameState.PendingEnemyId existente]
public override void _Ready()
{
    var tier = GameState.Instance.PendingEncounterTier; // novo campo

    // Posições fixas hardcoded (D-03): 3 tiles no lado direito da arena 13x11
    Vector2I[] spawnTiles = new[] {
        new Vector2I(10, 3),
        new Vector2I(10, 5),
        new Vector2I(10, 7)
    };

    var enemies = new List<EnemyController>();
    for (int i = 0; i < 3; i++)
    {
        var ec = EnemyControllerScene.Instantiate<EnemyController>();
        ec.Tier = (i == 0) ? tier : EnemyTier.Fraco; // 1 do tier + 2 Fracos (D-01)
        ec.GlobalPosition = _tileMap.ToGlobal(_tileMap.MapToLocal(spawnTiles[i]));
        AddChild(ec);
        enemies.Add(ec);
    }

    _combatManager.Initialize(_tileMap, _player, enemies);
}
```

### Refactor do Signal HpChanged para Multi-Enemy

O sinal `HpChanged(int playerHp, int enemyHp)` está hardcoded no CombatHUD com um único `enemyHp`. A estratégia de menor impacto:

**Opção A (recomendada):** Manter `HpChanged` apenas para o HP do jogador (renomear para `PlayerHpChanged`) e adicionar `EnemyHpChanged(int index, int hp, int maxHp)`. CombatHUD assina `EnemyHpChanged` e atualiza a linha correspondente na lista de iniciativa.

**Opção B (alternativa):** Emitir `HpChanged(playerHp, 0)` como compat e adicionar `InitiativeOrderUpdated(string[] lines)` — mais simples para o HUD mas menos granular.

Recomendação: **Opção A** — mais fiel ao padrão de signals granulares já usado no projeto.

### Cores Placeholder por Tier

```csharp
// [VERIFIED: PlaceholderAssets.CreateSolidColorTexture() já usado em EnemyController existente]
private Color GetTierColor(EnemyTier tier) => tier switch
{
    EnemyTier.Fraco  => new Color(1f, 0.4f, 0.4f),  // vermelho claro (D-05)
    EnemyTier.Medio  => new Color(1f, 0.6f, 0.2f),  // laranja
    EnemyTier.Forte  => new Color(0.6f, 0.1f, 0.1f), // vermelho escuro
    EnemyTier.Chefe  => new Color(0.5f, 0.1f, 0.8f), // roxo
    _ => Colors.Red
};
```

### Walkability Multi-Enemy

```csharp
// [VERIFIED: extensão de IsWalkable() e IsWalkableForEnemy() existentes no CombatManager]
private bool IsWalkable(GridCell gc)
{
    var cell = new Vector2I(gc.X, gc.Y);
    if (_tileMap.GetCellSourceId(cell) == -1) return false;
    if (_tileMap.GetCellSourceId(cell) == WallSourceId) return false;
    // Bloquear tiles de TODOS os inimigos vivos (antes bloqueava apenas _enemy)
    foreach (var e in _enemies)
        if (ToGrid(GetEnemyCell(e)) == gc) return false;
    return true;
}

private bool IsWalkableForEnemy(GridCell gc)
{
    var cell = new Vector2I(gc.X, gc.Y);
    if (_tileMap.GetCellSourceId(cell) == -1) return false;
    if (_tileMap.GetCellSourceId(cell) == WallSourceId) return false;
    if (ToGrid(GetPlayerCell()) == gc) return false;
    // Bloquear tiles de outros inimigos vivos
    foreach (var e in _enemies)
        if (e != _currentEnemy && ToGrid(GetEnemyCell(e)) == gc) return false;
    return true;
}
```

### Anti-Patterns a Evitar

- **Não usar `async void` paralelo para múltiplos inimigos:** Os turnos de inimigos devem ser sequenciais. `await ExecuteEnemyTurn(e1)` → `await ExecuteEnemyTurn(e2)` — nunca disparar todos simultaneamente.
- **Não reusar `_state.EnemyCurrentHp` int singular:** A Phase 7 precisa de HP por inimigo, não um escalar. Usar `Dictionary<EnemyController, int>` ou lista paralela.
- **Não checar vitória só após o ataque do jogador:** Inimigos podem morrer de magia, falha crítica (auto-dano não aplica) ou outras fontes. Verificação de `AllEnemiesDead()` deve ocorrer em todo ponto de mudança de HP de inimigo.
- **Não emitir `EnemyTurnStarted` uma vez para todos os inimigos:** Emitir por inimigo individual para que o HUD possa atualizar quem está agindo agora.

---

## Don't Hand-Roll

| Problema | Não construir | Usar em vez disso | Por que |
|---------|--------------|-------------------|---------|
| Pathfinding para cada inimigo | Algoritmo BFS customizado | `EnemyAI.FindPath()` e `NextStep()` existentes | Já testado com 14 testes; suporta N-direções e budget |
| Adjacência multi-enemy | Loop manual de distância | `EnemyAI.IsAdjacentTo()` para cada par | Já lida com diagonal isométrica, mesma célula |
| Células alcançáveis por inimigo | BFS inline | `EnemyAI.ReachableCells()` | Já testado; resultado é `Dictionary<GridCell, int>` com custo |
| Delay não-bloqueante | `Thread.Sleep` ou `Task.Delay` | `await ToSignal(GetTree().CreateTimer(t), ...)` | Padrão Godot — não trava a thread de renderização |
| Conversão de posição global → tile | Cálculo matemático isométrico | `_tileMap.ToLocal()` + `_tileMap.LocalToMap()` | Já encapsulado em `GetEnemyCell()` — estender para lista |

---

## Pitfalls Comuns

### Pitfall 1: Guard após cada `await ToSignal` no loop de inimigos

**O que dá errado:** Um inimigo ataca, o jogador usa reação (Reflexo Élfico) durante o `await`, o combate termina (fuga), mas o loop continua processando o próximo inimigo.

**Raiz:** `async void` não propaga exceções; o estado do combate muda assincronamente.

**Como evitar:** Após cada `await ToSignal(timer)` e após `await ToSignal(this, SignalName.ReactionWindowClosed)`, verificar:
```csharp
if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
```

**Sinais de alerta:** Combate continua após exibir popup de vitória/derrota; inimigos mortos agem.

### Pitfall 2: Índice de `_turnOrder` fica inválido após remoção

**O que dá errado:** Remover um item da lista enquanto itera por índice desalinha o cursor. Se o item removido estava antes do `_turnIndex`, o próximo a agir é pulado.

**Raiz:** `List<T>.RemoveAt(idx)` shifts todos os elementos após `idx` para baixo.

**Como evitar:** Sempre decrementar `_turnIndex` quando o item removido tem `idx <= _turnIndex`:
```csharp
if (idx <= _turnIndex) _turnIndex = Math.Max(0, _turnIndex - 1);
```

**Sinais de alerta:** Turno pula um combatente após morte de inimigo.

### Pitfall 3: Tiles de inimigos mortos ainda bloqueiam o pathfinding

**O que dá errado:** `IsWalkable()` itera `_enemies` que ainda contém o EnemyController morto (antes do `QueueFree`). O tile onde o inimigo morreu fica inacessível.

**Raiz:** `QueueFree()` não remove imediatamente — o nó é destruído no final do frame.

**Como evitar:** Remover o inimigo de `_enemies` **antes** de chamar `QueueFree()`. Ou marcar como morto com flag e filtrar na iteração de walkability.

### Pitfall 4: `GetAttackableCells()` retornando célula de inimigo morto

**O que dá errado:** Após um inimigo morrer mas antes do próximo frame, `GetAttackableCells()` ainda inclui sua célula. Player pode clicar em inimigo morto e o ataque não resolve.

**Como evitar:** Filtrar inimigos com HP > 0 ao construir a lista de alvos atacáveis:
```csharp
public List<Vector2I> GetAttackableCells()
{
    var result = new List<Vector2I>();
    foreach (var e in _enemies)
        if (_enemyHp[e] > 0 && EnemyAI.IsAdjacentTo(ToGrid(GetPlayerCell()), ToGrid(GetEnemyCell(e))))
            result.Add(GetEnemyCell(e));
    return result;
}
```

### Pitfall 5: Signal `HpChanged` com assinatura incompatível no CombatHUD

**O que dá errado:** `CombatHUD.ConnectSignals()` conecta `HpChanged` com `Callable.From<int, int>(OnHpChanged)`. Se o sinal for alterado para 3+ parâmetros, a conexão falha silenciosamente em Godot C# (ou gera erro de runtime).

**Como evitar:** Não alterar a assinatura do `HpChanged` existente. Adicionar novo sinal (`EnemyHpChanged`, `PlayerHpChanged`) em vez de modificar o existente. Atualizar as conexões no CombatHUD correspondentemente.

### Pitfall 6: Instanciar EnemyController na CombatScene sem cena .tscn

**O que dá errado:** Código como `new EnemyController()` não cria a hierarquia de nós (Sprite2D, AggroArea, CollisionShape2D). O `_Ready()` falha com NullReferenceException.

**Como evitar:** Usar `ResourceLoader.Load<PackedScene>("res://Scenes/EnemyController.tscn").Instantiate<EnemyController>()`. O EnemyController.tscn deve existir ou ser criado como parte desta fase. Alternativamente, construir a hierarquia de nós programaticamente no `_Ready()` do EnemyController (padrão já usado com `PlaceholderAssets`).

**Verificar:** Se EnemyController.tscn existe, ou se EnemyController é sempre adicionado via código (como em WorldScene).

### Pitfall 7: Posições hardcoded de spawn colidindo com paredes da arena

**O que dá errado:** Os tiles hardcoded (D-03) para spawn dos 3 inimigos podem coincidir com tiles de parede na arena gerada da CombatScene.

**Como evitar:** Verificar os tiles de spawn escolhidos contra o layout atual da arena 13×11 e confirmar que são tiles de piso (source_id != WallSourceId). Documentar os tiles escolhidos no plano.

---

## Exemplos de Código

### Fábricas Estáticas para Novos Tiers

```csharp
// [VERIFIED: extensão direta de EnemyData.cs existente]
// Scripts/Systems/EnemyData.cs
public enum EnemyTier { Fraco, Medio, Forte, Chefe }

public class EnemyData
{
    // ... campos existentes ...

    public static EnemyData Fraco => new() { Name = "Inimigo Fraco", Def = 10, MaxHp = 5,  DamageDie = 4 };
    public static EnemyData Medio => new() { Name = "Inimigo Médio", Def = 12, MaxHp = 10, DamageDie = 6 };
    public static EnemyData Forte => new() { Name = "Inimigo Forte", Def = 14, MaxHp = 16, DamageDie = 8 };
    public static EnemyData Chefe => new() { Name = "Chefe",         Def = 16, MaxHp = 22, DamageDie = 8 };

    public static EnemyData ForTier(EnemyTier tier) => tier switch
    {
        EnemyTier.Fraco => Fraco,
        EnemyTier.Medio => Medio,
        EnemyTier.Forte => Forte,
        EnemyTier.Chefe => Chefe,
        _               => Fraco
    };
}
```

### EnemyController com Tier Exportável

```csharp
// [VERIFIED: extensão de EnemyController.cs existente]
public partial class EnemyController : CharacterBody2D
{
    [Export] public EnemyTier Tier { get; set; } = EnemyTier.Fraco;
    [Export] public float AggroRadius { get; set; } = 128.0f;

    public EnemyData Data { get; private set; } = EnemyData.Fraco;

    public override void _Ready()
    {
        Data = EnemyData.ForTier(Tier);
        var sprite = GetNode<Sprite2D>("Sprite2D");
        sprite.Texture = PlaceholderAssets.CreateSolidColorTexture(32, 48, GetTierColor(Tier));
        sprite.Position = new Vector2(0, -24);

        var shape = GetNode<CollisionShape2D>("AggroArea/CollisionShape2D");
        shape.Shape = new CircleShape2D { Radius = AggroRadius };
    }
    // ...
}
```

### Iniciativa Multi-Enemy

```csharp
// [VERIFIED: extensão de Initialize() em CombatManager.cs]
public void Initialize(TileMapLayer tileMap, CharacterBody2D player, List<EnemyController> enemies)
{
    _tileMap  = tileMap;
    _player   = player;
    _enemies  = enemies;
    _dice     = new DiceRoller();
    _logic    = new CombatLogic(_dice);

    var c      = GameState.Instance.Character!;
    int agiMod = RulesEngine.GetAttributeModifier(c, AttributeType.Agilidade);

    // Inicializar HP por inimigo
    _enemyHp = new Dictionary<EnemyController, int>();
    foreach (var e in _enemies)
        _enemyHp[e] = e.Data.MaxHp;

    // Montar lista de iniciativa com rollagem individual
    var combatants = new List<(int roll, bool isPlayer, EnemyController? enemy)>();
    combatants.Add((_logic.RollInitiative(agiMod), true, null));
    foreach (var e in _enemies)
        combatants.Add((_logic.RollInitiative(0), false, e));

    // Ordenar: decrescente por roll; empate: jogador vence (D-07); inimigos empatados por index
    combatants.Sort((a, b) =>
    {
        if (b.roll != a.roll) return b.roll - a.roll;
        if (a.isPlayer) return -1; // jogador sobe (D-07)
        if (b.isPlayer) return 1;
        return _enemies.IndexOf(a.enemy!) - _enemies.IndexOf(b.enemy!);
    });

    _turnOrder = combatants.Select(c => new CombatantData(c.isPlayer, c.roll, c.enemy)).ToList();
    _turnIndex = -1; // AdvanceTurn() incrementa antes de usar
}
```

### Loop de Turno Multi-Enemy

```csharp
// [VERIFIED: padrão async void + ToSignal já estabelecido]
private async void StartEnemyTurns()
{
    // Iterar sobre inimigos na _turnOrder até voltar ao jogador
    while (true)
    {
        _turnIndex = (_turnIndex + 1) % _turnOrder.Count;
        var current = _turnOrder[_turnIndex];

        if (current.IsPlayer)
        {
            BeginPlayerTurn();
            return;
        }

        // Executar turno deste inimigo
        await ExecuteSingleEnemyTurn(current.Enemy!);

        // Guard: combate pode ter terminado durante o turno
        if (_state.Phase is TurnPhase.Victory or TurnPhase.Defeat) return;
    }
}
```

---

## Arquitetura de Testes (Nyquist Validation)

### Framework de Testes

| Propriedade | Valor |
|-------------|-------|
| Framework | xUnit (RuptureBroken.Tests.csproj) |
| Arquivo de config | `Tests/RuptureBroken.Tests.csproj` |
| Comando rápido | `dotnet test Tests/ --filter "FullyQualifiedName~EnemyDataTests"` |
| Suite completa | `dotnet test Tests/` |

### Mapeamento de Requisitos → Testes

| Req ID | Comportamento | Tipo | Comando Automatizado | Arquivo Existe? |
|--------|--------------|------|---------------------|-----------------|
| ENEMY-01 | EnemyData.Medio stats corretos (Def 12, HP 10, d6) | unit | `dotnet test Tests/ --filter "FullyQualifiedName~EnemyDataTests"` | Parcial (Fraco existe) |
| ENEMY-01 | EnemyData.Forte stats corretos (Def 14, HP 16, d8) | unit | `dotnet test Tests/ --filter "FullyQualifiedName~EnemyDataTests"` | Parcial |
| ENEMY-01 | EnemyData.Chefe stats corretos (Def 16, HP 22, d8) | unit | `dotnet test Tests/ --filter "FullyQualifiedName~EnemyDataTests"` | Parcial |
| ENEMY-01 | EnemyData.ForTier retorna instância correta por tier | unit | `dotnet test Tests/ --filter "FullyQualifiedName~EnemyDataTests"` | Novo |
| ENEMY-02 | Iniciativa individual: 3 inimigos + jogador ordenados corretamente | unit | `dotnet test Tests/ --filter "FullyQualifiedName~MultiEnemyTests"` | Novo |
| ENEMY-02 | Empate de iniciativa: jogador vence inimigo; inimigos empatados por index | unit | `dotnet test Tests/ --filter "FullyQualifiedName~MultiEnemyTests"` | Novo |
| ENEMY-02 | Morte de inimigo remove da lista; índice de turnos não desalinha | unit | `dotnet test Tests/ --filter "FullyQualifiedName~MultiEnemyTests"` | Novo |
| ENEMY-02 | `AllEnemiesDead()` retorna true apenas quando todos HP ≤ 0 | unit | `dotnet test Tests/ --filter "FullyQualifiedName~MultiEnemyTests"` | Novo |
| ENEMY-02 | Fuga: `LastCombatWasFlee=true`, triggerer NÃO entra em DefeatedEnemyIds | manual | Teste no Godot | N/A |
| ENEMY-02 | Combate com 3 inimigos não trava nem crasha | manual/integração | Rodada completa no Godot | N/A |

### Taxa de Amostragem

- **Por commit de tarefa:** `dotnet test Tests/ --filter "FullyQualifiedName~EnemyDataTests or FullyQualifiedName~MultiEnemyTests"`
- **Por wave merge:** `dotnet test Tests/`
- **Phase gate:** Suite completa verde antes de `/gsd-verify-work`

### Gaps Wave 0

- [ ] `Tests/Systems/EnemyDataTests.cs` — expandir com Médio/Forte/Chefe/ForTier (arquivo existe; adicionar casos)
- [ ] `Tests/Combat/MultiEnemyTests.cs` — novo arquivo cobrindo iniciativa multi-enemy, remoção de mortos, vitória coletiva
- [ ] `Tests/Combat/CombatantDataTests.cs` — opcional: testar ordenação da lista de iniciativa como POCO puro

---

## Inventário de Estado em Runtime

Esta fase NÃO é rename/refactor — nenhuma string de estado em runtime é renomeada. Omitir seção completa conforme instrução.

---

## Disponibilidade de Ambiente

| Dependência | Requerida por | Disponível | Versão | Fallback |
|------------|--------------|-----------|--------|---------|
| Godot 4.7 | CombatScene, EnemyController, CombatManager | Assumido (usado em fases anteriores) | 4.7 | — |
| .NET / dotnet test | Suite xUnit | Assumido (94 testes passando em Phase 6) | net9.0 | — |
| PlaceholderAssets | Cores de sprites por tier | Confirmado (EnemyController.cs linha 22) | — | — |

**Sem bloqueadores identificados.** Todas as dependências já foram usadas em fases anteriores.

---

## Domínio de Segurança

Esta fase não envolve autenticação, sessões, input de rede, criptografia ou dados de usuário externos. Nenhum vetor ASVS aplicável.

---

## Assumptions Log

| # | Afirmação | Seção | Risco se errado |
|---|-----------|-------|-----------------|
| A1 | EnemyController é sempre instanciado programaticamente (não via .tscn na WorldScene) | Architecture Patterns — Pitfall 6 | Se WorldScene usa .tscn do EnemyController, a forma de instanciar na CombatScene muda |
| A2 | Tiles de spawn hardcoded `(10,3)`, `(10,5)`, `(10,7)` são tiles de piso válidos na arena 13×11 | Architecture Patterns — Spawn | Se forem tiles de parede, inimigos ficam presos/overlap; tiles devem ser verificados ao planejar CombatScene |
| A3 | `CombatScene._Ready()` já instancia o player e _tileMap antes de chamar `Initialize()` | Architecture Patterns | Se a ordem de _Ready dos filhos mudar, Initialize() recebe referências null |

---

## Fontes

### Primárias (confiança ALTA)
- `Scripts/Systems/EnemyData.cs` — stats confirmados, padrão de fábricas estáticas
- `Scripts/Combat/EnemyAI.cs` — API completa verificada (NextStep, FindPath, ReachableCells, IsAdjacentTo)
- `Scripts/Combat/EnemyController.cs` — padrão de _Ready, PlaceholderAssets, signal sem payload
- `Scripts/Combat/CombatManager.cs` — loop async atual, IsWalkable, GetAttackableCells, Initialize()
- `Scripts/Systems/GameState.cs` — PendingEnemyId pattern, DefeatedEnemyIds
- `Scripts/UI/CombatHUD.cs` — ConnectSignals(), OnHpChanged signature, OnInitiativeRolled
- `Scripts/Combat/TurnState.cs` — campos de estado, BeginPlayerTurn()
- `E:\Obsidian\claude brain\rupture_broken\data\sistema-guri.md` — stats Guri por tier verificados

### Secundárias (confiança ALTA)
- `.planning/phases/07-inimigos-e-ai/07-CONTEXT.md` — decisions D-01 a D-17 (source of truth desta fase)
- `.planning/phases/05-sistema-de-combate/05-CONTEXT.md` — D-11 (AI), D-16 (vitória/QueueFree), padrões estabelecidos

---

## Metadados

**Breakdown de confiança:**
- Stack padrão: ALTA — codebase lido diretamente; todos os arquivos relevantes verificados
- Arquitetura: ALTA — extensões diretas de padrões existentes (async void + ToSignal, POCO + Node, signal sem payload)
- Pitfalls: ALTA — derivados de comportamento observável no código existente; não de suposições

**Data da pesquisa:** 2026-06-28
**Válido até:** 2026-07-28 (codebase estável)
