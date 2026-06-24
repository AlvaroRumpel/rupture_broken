# Phase 5: Sistema de Combate - Research

**Pesquisado:** 2026-06-24
**Domínio:** Turn-based combat em Godot 4 C# — CombatManager, grid-based movement, isometric coordinate conversion, Label2D floating UI
**Confiança:** HIGH

---

<user_constraints>
## User Constraints (from CONTEXT.md)

### Decisões Fechadas
- **D-01:** Três ações por turno: Atacar, Descanso Curto (1d6 HP) e Fugir.
- **D-02:** Input via botões HUD em CanvasLayer — aparecem no turno do jogador, somem no turno do inimigo. Sem teclas de atalho.
- **D-03:** HUD exibe: HP jogador + HP inimigo + indicador de turno + lista de iniciativa. Lista gerada uma vez por combate.
- **D-04:** Movimento grid-based real — tile a tile, cada tile consome 1 do budget.
- **D-05:** Budget de movimento = Agilidade + 2 tiles.
- **D-06:** Seleção de tile destino via click no tile (raycasting ou conversão matemática screen → tile).
- **D-07:** Jogador pode mover E atacar no mesmo turno.
- **D-08:** Fase de movimento termina quando budget esgotado OU jogador clica "Confirmar Ação".
- **D-09:** Ataque corpo a corpo exige adjacência (tile imediatamente ao lado, incluindo diagonal isométrica).
- **D-10:** Iniciativa única no início do combate: `1d20 + Agilidade` (jogador) vs `1d20` (inimigo).
- **D-11:** IA do inimigo Fraco: pathfind simples → adjacente → ataca com `1d20 vs Defesa`, dano `1d4`. Delay visual ~0.5s.
- **D-12:** Dano flutuante: Label2D no mundo, anima +Y por ~0.5s, fade out. Cores: vermelho = dano no jogador, amarelo = dano no inimigo, dourado = crítico.
- **D-13:** MISS = texto "MISS" cinza flutuante. CRÍTICO = texto dourado maior + shake do sprite do alvo.
- **D-14:** Vantagem/Desvantagem: ícone flutuante acima do sprite do combatente afetado.
- **D-15:** Natural 1 no ataque = dano em si mesmo (1d4). Cor a critério do Claude.
- **D-16:** Inimigo HP ≤ 0 → pop-up "Vitória!" → EnemyController.QueueFree() → volta para ExplorationMode.
- **D-17:** Jogador HP ≤ 0 → tela "Derrota!" → `GetTree().ReloadCurrentScene()` → GameState.Combat.CurrentHp resetado.
- **D-18:** Descanso curto = ação no turno de combate (1d6 HP). Botão HUD.
- **D-19:** Descanso longo = fora de combate (ExplorationMode). Recupera HP total. NÃO disponível durante combate.
- **D-20:** `CombatManager.cs` em `Scripts/Combat/`. Instanciado/ativado pelo WorldScene no `OnCombatTriggered`. Gerencia estado, turno, vitória/derrota.
- **D-21:** WorldScene mantém referência ao `_enemy`. CombatManager acessa `_enemy.Data` via referência passada ao iniciar.

### Critério Inválido (IGNORAR)
- **Success Criteria 4** ("Log exibe cada rolagem") foi superado por D-20–D-23 da Phase 1. Rolagem é OCULTA. Planner ignora esse critério.

### Claude's Discretion
- Estrutura interna do CombatState durante combate (enum de fase: Moving/Acting/EnemyTurn/etc.)
- Pathfind do inimigo (A* ou Bresenham simples — arena 10×10 com obstáculos)
- Conversão de coordenadas screen → tile para click-to-move isométrico
- Offset e timing exatos da Label2D flutuante (posição, velocidade, duração)
- Cor do auto-dano por falha crítica
- Quantidade e granularidade dos testes xUnit

### Deferred (FORA DE ESCOPO)
- Múltiplos inimigos simultâneos — Phase 7
- Habilidades raciais/de classe em combate — Phase 6
- AI de inimigo complexa — Phase 7
- Inventário durante combate — Out of Scope v1
- Animações de sprite reais — Phase 8
- Efeitos de partícula/flash — Phase 8
- Fuga com consequências — Phase 7

</user_constraints>

---

<phase_requirements>
## Phase Requirements

| ID | Descrição | Suporte da Pesquisa |
|----|-----------|---------------------|
| COMBAT-01 | Iniciativa: 1d20+Agilidade; turnos em ordem decrescente; cada turno = 1 movimento + 1 ação | CombatManager POCO resolve iniciativa pura; DiceRoller já existe; enum TurnPhase controla movimento/ação |
| COMBAT-02 | Ataque: 1d20+atributo >= Defesa; acerto aplica dano; 20 natural = crítico (dano dobrado); 1 natural = falha crítica | RulesEngine.CalculateDefense() já implementado; CombatLogic POCO testa acerto/crítico/falha sem engine |
| DICE-01 | Rolagem de d4, d6, d8, d10, d20 com resultado numérico correto | DiceRoller.cs já implementado e testado (70 testes passando) |
| DICE-02 | Vantagem (2d20 usa maior) e Desvantagem (2d20 usa menor); Vantagem + Desvantagem = cancela | DiceRoller.RollWithAdvantage() / RollWithDisadvantage() já implementados |
| REST-01 | Descanso curto recupera 1d6 HP; descanso longo recupera HP total e reseta usos de habilidade | CombatManager expõe RestShort(); WorldScene/ExplorationMode expõe RestLong() |

</phase_requirements>

---

## Resumo

Esta fase implementa o sistema de combate turn-based completo fiel ao sistema Guri. A fundação técnica está sólida: `DiceRoller`, `RulesEngine`, `EnemyData`, `CombatState` e `GameState` já existem e estão testados. O ponto de integração principal é substituir o stub `OnCombatTriggered` em `WorldScene.cs` com a inicialização de um novo `CombatManager.cs`.

O maior risco técnico é a conversão de coordenadas isométricas screen → tile para click-to-move (D-06). Godot 4 fornece `TileMapLayer.LocalToMap()` para converter posição local do tile map em coordenadas de célula — isso é uma API nativa que elimina completamente a necessidade de matemática manual. O segundo risco é a animação da `Label2D` flutuante: deve usar `Tween` do Godot 4 para animar posição e modulate alpha de forma não-bloqueante.

O pathfind simples do inimigo em arena 10×10 com poucos obstáculos não precisa de A* — uma abordagem de "mover em direção ao jogador tile a tile, evitando tiles de parede" (Bresenham simplificado ou busca de vizinho mais próximo) é suficiente para esta fase e muito mais simples de implementar e testar.

**Recomendação primária:** Separar CombatManager em duas camadas — `CombatLogic` (POCO puro, testável xUnit, sem referências Godot) e `CombatManager` (Node Godot que orquestra lógica + visualização). Esse padrão já está estabelecido no projeto.

---

## Stack Padrão

### Core (já disponível no projeto)

| Componente | Versão/Local | Propósito | Status |
|------------|-------------|-----------|--------|
| `DiceRoller.cs` | `Scripts/Systems/` | Roll(sides), RollWithAdvantage(), RollWithDisadvantage() | Pronto, 7 testes |
| `RulesEngine.cs` | `Scripts/Systems/` | CalculateMaxHp, CalculateDefense, GetAttributeModifier | Pronto, 6 testes |
| `EnemyData.cs` | `Scripts/Systems/` | Fraco: Def=10, HP=5, DamageDie=4 | Pronto, 5 testes |
| `CombatState.cs` | `Scripts/Systems/` | CurrentHp, AbilityUsesRemaining | Pronto (incompleto — sem EnemyHp) |
| `GameState.cs` | `Scripts/Systems/` | Singleton com Character e Combat | Pronto |
| `EnemyController.cs` | `Scripts/Combat/` | Signal CombatTriggered, Data (EnemyData) | Pronto |
| `WorldScene.cs` | `Scripts/World/` | Stub OnCombatTriggered, referência _enemy | Pronto (Phase 5 substitui o stub) |
| `UILayer.cs` | `Scripts/UI/` | CanvasLayer persistente, SetHudVisible() | Pronto |

### APIs Godot 4 a Usar (verificadas)

| API | Namespace | Propósito | Confiança |
|-----|-----------|-----------|-----------|
| `TileMapLayer.LocalToMap(Vector2 localPos)` | Godot | Converte posição local → Vector2I (coordenada de tile) | HIGH [VERIFIED: codebase — TileMapLayer já em uso] |
| `TileMapLayer.MapToLocal(Vector2I cell)` | Godot | Converte coordenada de tile → posição local (centro do tile) | HIGH [CITED: docs.godotengine.org] |
| `GetGlobalMousePosition()` | Godot Node2D | Posição do mouse no espaço global | HIGH [ASSUMED — API padrão Godot] |
| `ToLocal(Vector2 global)` | Godot Node2D | Converte global → local (para passar ao LocalToMap) | HIGH [ASSUMED — API padrão Godot] |
| `Tween` via `CreateTween()` | Godot | Animar Label2D flutuante (posição + alpha) | HIGH [ASSUMED — Godot 4 API padrão] |
| `CanvasLayer` + filhos dinâmicos | Godot | HUD de combate como filhos do UILayer | HIGH [VERIFIED: codebase — UILayer em uso] |
| `GetTree().ReloadCurrentScene()` | Godot | Reiniciar cena no Game Over (D-17) | HIGH [ASSUMED — Godot 4 API padrão] |
| `Node.QueueFree()` | Godot | Remover EnemyController após vitória | HIGH [ASSUMED — Godot 4 API padrão] |

---

## Padrões de Arquitetura

### Estrutura de Pastas Recomendada

```
Scripts/
  Combat/
    EnemyController.cs          ← existente (Phase 4), não alterar
    CombatManager.cs            ← NOVO (Node Godot, orquestra combate)
    CombatLogic.cs              ← NOVO (POCO puro, testável xUnit)
    TurnState.cs                ← NOVO (POCO — enum + estado do turno atual)
    EnemyAI.cs                  ← NOVO (POCO — pathfind simples, testável)
  Systems/
    CombatState.cs              ← EXPANDIR (adicionar EnemyHp, IsInCombat)
    EnemyData.cs                ← existente, sem alteração
    DiceRoller.cs               ← existente, sem alteração
    RulesEngine.cs              ← EXPANDIR (ResolveAttack, RestoreShort)
  World/
    WorldScene.cs               ← ALTERAR — substituir OnCombatTriggered stub
  UI/
    CombatHUD.cs                ← NOVO (Node Godot filha do UILayer)
    FloatingLabel.cs            ← NOVO (Label2D flutuante com Tween)

Tests/
  Combat/
    CombatLogicTests.cs         ← NOVO
    EnemyAITests.cs             ← NOVO
    TurnStateTests.cs           ← NOVO
```

### Padrão 1: Separação POCO / Node Godot (padrão estabelecido no projeto)

**O que é:** Lógica de regras pura em POCO (testável xUnit sem engine), visualização em Node Godot.

**Quando usar:** Sempre que houver cálculo de regras — resolução de ataque, iniciativa, dano, falha crítica.

**Exemplo:**
```csharp
// CombatLogic.cs — POCO puro, sem using Godot
// Source: padrão estabelecido em RulesEngine.cs, DiceRoller.cs

namespace RuptureBroken.Combat;

public class CombatLogic
{
    private readonly DiceRoller _dice;

    public CombatLogic(DiceRoller dice) => _dice = dice;

    public AttackResult ResolveAttack(int attackMod, int defense, int damageDie)
    {
        int roll = _dice.Roll(20);
        bool isCrit = roll == 20;
        bool isFumble = roll == 1;
        bool isHit = isCrit || (!isFumble && (roll + attackMod) >= defense);

        int damage = 0;
        if (isFumble)
            damage = _dice.Roll(4); // auto-dano
        else if (isHit)
            damage = _dice.Roll(damageDie) * (isCrit ? 2 : 1);

        return new AttackResult(roll, isHit, isCrit, isFumble, damage);
    }

    public int RollInitiative(int agilityMod) => _dice.Roll(20) + agilityMod;

    public int RestShort() => _dice.Roll(6);
}

public record AttackResult(int Roll, bool IsHit, bool IsCrit, bool IsFumble, int Damage);
```

### Padrão 2: TurnState (POCO + enum de fase)

**O que é:** POCO que rastreia o estado atual do combate — quem age, em que fase (movendo, agindo, turno inimigo, fim).

```csharp
// TurnState.cs — POCO puro
namespace RuptureBroken.Combat;

public enum TurnPhase { Moving, Acting, EnemyTurn, Victory, Defeat }

public class TurnState
{
    public TurnPhase Phase { get; set; } = TurnPhase.Moving;
    public bool PlayerGoesFirst { get; set; }
    public int MovementBudget { get; set; }       // Agilidade + 2
    public int MovementUsed  { get; set; }
    public int EnemyCurrentHp { get; set; }

    public bool CanMove => Phase == TurnPhase.Moving && MovementUsed < MovementBudget;
    public bool CanAct  => Phase is TurnPhase.Moving or TurnPhase.Acting;
}
```

### Padrão 3: Conversão de Coordenadas Isométricas Screen → Tile

**Problema central:** Click-to-move exige saber qual tile foi clicado.

**Solução com API Godot nativa (sem matemática manual):**
```csharp
// Em CombatManager.cs (Node) — ao processar InputEventMouseButton
// Source: TileMapLayer.LocalToMap() — API Godot 4 nativa
[ASSUMED — API padrão Godot 4 que deve ser verificada em execução]

public override void _UnhandledInput(InputEvent @event)
{
    if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } mb)
        return;
    if (_turnState.Phase != TurnPhase.Moving) return;

    Vector2 globalMousePos = GetGlobalMousePosition();
    Vector2 localPos = _tileMap.ToLocal(globalMousePos);
    Vector2I clickedCell = _tileMap.LocalToMap(localPos);

    TryMovePlayerToCell(clickedCell);
}
```

**Notas importantes sobre isométrico no Godot 4:**
- `TileMapLayer.LocalToMap()` lida com o offset isométrico automaticamente quando o TileSet está configurado como isométrico [ASSUMED]
- O tile map foi configurado na Phase 4 com `TileMapLayer` + `IsoTileSet.tres` — a configuração isométrica do TileSet já está presente [VERIFIED: codebase — WorldScene.tscn usa ExtResource IsoTileSet.tres]

### Padrão 4: Label2D Flutuante com Tween

**O que é:** Texto de dano flutuante que sobe e desaparece usando `Tween` do Godot 4.

```csharp
// FloatingLabel.cs — Node derivado de Label (sem POCO, puramente visual)
// Source: padrão Tween do Godot 4 [ASSUMED — API padrão]

public partial class FloatingLabel : Label
{
    public static FloatingLabel Spawn(Node parent, string text, Color color, Vector2 worldPos)
    {
        var label = new FloatingLabel();
        label.Text = text;
        label.Modulate = color;
        label.Position = worldPos + new Vector2(-20, -30); // offset acima do sprite
        parent.AddChild(label);

        var tween = label.CreateTween();
        tween.TweenProperty(label, "position", worldPos + new Vector2(-20, -80), 0.5f);
        tween.Parallel().TweenProperty(label, "modulate:a", 0f, 0.5f);
        tween.TweenCallback(Callable.From(label.QueueFree));

        return label;
    }
}
```

### Padrão 5: CombatManager como Node Godot

**O que é:** Node que orquestra a lógica (via CombatLogic POCO) e comanda a visualização.

```csharp
// CombatManager.cs — Node Godot, instanciado dinamicamente pelo WorldScene
namespace RuptureBroken.Combat;

public partial class CombatManager : Node
{
    private CombatLogic _logic = null!;
    private TurnState   _state = null!;
    private TileMapLayer _tileMap = null!;
    private EnemyController _enemy = null!;
    private CharacterBody2D _player = null!;

    // Chamado pelo WorldScene.OnCombatTriggered()
    public void Initialize(TileMapLayer tileMap, CharacterBody2D player, EnemyController enemy)
    {
        _logic  = new CombatLogic(new DiceRoller());
        _tileMap = tileMap;
        _player  = player;
        _enemy   = enemy;

        int enemyHp = enemy.Data.MaxHp;
        int playerHp = GameState.Instance.Combat.CurrentHp;
        int agiMod = RulesEngine.GetAttributeModifier(GameState.Instance.Character!, AttributeType.Agilidade);

        int playerInit = _logic.RollInitiative(agiMod);
        int enemyInit  = _logic.RollInitiative(0);

        _state = new TurnState
        {
            PlayerGoesFirst = playerInit >= enemyInit,
            EnemyCurrentHp  = enemyHp,
            MovementBudget  = agiMod + 2
        };

        StartTurn();
    }
}
```

### Padrão 6: IA do Inimigo (Bresenham Simplificado)

**Problema:** Mover o inimigo em direção ao jogador tile a tile, respeitando obstáculos, em arena 10×10.

**Solução recomendada:** Não usar A* nesta fase. Usar busca de vizinho mais próximo ao destino dentre os tiles adjacentes passáveis. Suficiente para arena pequena.

```csharp
// EnemyAI.cs — POCO puro (testável sem engine)
// Recebe grid 10x10 como bool[,] isWall
namespace RuptureBroken.Combat;

public static class EnemyAI
{
    // Retorna o próximo tile que o inimigo deve ocupar em direção ao jogador
    public static Vector2I NextStep(Vector2I enemyCell, Vector2I playerCell, Func<Vector2I, bool> isWalkable)
    {
        // Direções: horizontal, vertical, diagonal isométrica (8 direções)
        var candidates = new[]
        {
            new Vector2I(0, -1), new Vector2I(0, 1),
            new Vector2I(-1, 0), new Vector2I(1, 0),
            new Vector2I(-1, -1), new Vector2I(1, -1),
            new Vector2I(-1, 1),  new Vector2I(1, 1),
        };

        Vector2I best = enemyCell;
        float bestDist = float.MaxValue;

        foreach (var dir in candidates)
        {
            var next = enemyCell + dir;
            if (!isWalkable(next)) continue;
            float d = (next - playerCell).LengthSquared();
            if (d < bestDist) { bestDist = d; best = next; }
        }
        return best;
    }

    public static bool IsAdjacentTo(Vector2I a, Vector2I b)
    {
        int dx = Math.Abs(a.X - b.X);
        int dy = Math.Abs(a.Y - b.Y);
        return dx <= 1 && dy <= 1 && (dx + dy) > 0;
    }
}
```

**Por que não A*:** Arena 10×10 com ~20% de obstáculos. A* é complexidade desnecessária para esta fase e aumenta a superfície de teste. Phase 7 (AI avançada) poderá trocar por A* sem alterar a interface.

### Anti-Padrões a Evitar

- **Lógica de regras no Node Godot:** Não colocar `ResolveAttack()` ou cálculos de dano diretamente em `CombatManager.cs`. Esses devem estar no `CombatLogic.cs` POCO para serem testáveis.
- **Estado de combate paralelo:** Não criar variáveis de HP fora do `GameState.Instance.Combat` e do `TurnState`. O `GameState.Combat.CurrentHp` é a source of truth do HP do jogador.
- **Conversão manual de coordenadas isométricas:** Não implementar matemática de projeção isométrica custom — usar `TileMapLayer.LocalToMap()` que já lida com o offset do TileSet configurado.
- **Bloquear o loop de jogo:** Não usar `Thread.Sleep()` para o delay do turno inimigo (D-11, ~0.5s). Usar `await ToSignal(GetTree().CreateTimer(0.5f), SceneTreeTimer.SignalName.Timeout)` ou `Tween`.

---

## Não Construir do Zero

| Problema | Não construir | Usar | Por quê |
|----------|--------------|------|---------|
| Rolagem de dados | Custom dice resolver | `DiceRoller.Roll(sides)` existente | Já testado, sem edge cases |
| Cálculo de Defesa | Fórmula inline | `RulesEngine.CalculateDefense(character)` | Já testado, considera armor + shield |
| Modificador de atributo | Acesso direto ao campo | `RulesEngine.GetAttributeModifier(c, attr)` | Padronizado, testado |
| Conversão screen→tile | Matemática isométrica | `TileMapLayer.LocalToMap(localPos)` | API nativa Godot 4, zero matemática |
| Animação de fade | Coroutines / timers manuais | `CreateTween()` do Godot 4 | API fluente, chain de propriedades |
| Delay de turno | Thread.Sleep | `SceneTreeTimer` via `CreateTimer` | Não bloqueia o loop de jogo |
| Placeholder sprites | Assets reais | `PlaceholderAssets.CreateSolidColorTexture()` | Já utilizado em todo o projeto |

---

## Pitfalls Comuns

### Pitfall 1: Confusão entre coordenadas global/local no TileMapLayer

**O que acontece:** `TileMapLayer.LocalToMap()` recebe coordenada **local** ao TileMapLayer, não global. Passar `GetGlobalMousePosition()` diretamente produz tiles errados.

**Por que acontece:** Referência de coordenadas diferente entre mundo 2D e espaço local do nó.

**Como evitar:**
```csharp
Vector2 globalMouse = GetGlobalMousePosition();
Vector2 localMouse = _tileMap.ToLocal(globalMouse);  // CRÍTICO: converter para local
Vector2I cell = _tileMap.LocalToMap(localMouse);
```

**Sinal de alerta:** Click sempre seleciona tile errado, com offset fixo ou proporcional à posição da câmera.

### Pitfall 2: TurnState não resetado entre turnos

**O que acontece:** `MovementUsed` não é zerado ao iniciar novo turno do jogador; jogador não consegue se mover.

**Como evitar:** Criar método `BeginPlayerTurn()` no `TurnState` que reseta `MovementUsed = 0` e `Phase = TurnPhase.Moving`.

### Pitfall 3: `SetPhysicsProcess(false)` no PlayerController não desabilita `_UnhandledInput`

**O que acontece:** Zoom por scroll e click no tile continuam processados mesmo durante o turno do inimigo.

**Por que acontece:** `SetPhysicsProcess(false)` só desabilita `_PhysicsProcess()`, não `_Input` ou `_UnhandledInput`.

**Como evitar:** CombatManager deve chamar `_player.ProcessMode = ProcessModeEnum.Disabled` durante o turno do inimigo, ou usar um flag de estado verificado no início de `_UnhandledInput`.

### Pitfall 4: Adjacência isométrica inclui diagonal (D-09)

**O que acontece:** Desenvolvedores implementam adjacência como apenas 4 direções (N/S/L/O), mas o sistema Guri + D-09 especificam que diagonal conta como adjacente.

**Como evitar:** `IsAdjacentTo()` do `EnemyAI` verifica `dx <= 1 && dy <= 1` — 8 direções incluindo diagonal.

### Pitfall 5: CombatState não persiste EnemyHp

**O que acontece:** HP do inimigo é perdido se a cena for recarregada durante o combate.

**Como evitar:** Nesta fase, `TurnState.EnemyCurrentHp` é suficiente — o combate é resolvido completamente ou encerrado com `QueueFree()` antes de qualquer reload. Não persiste EnemyHp no `GameState` (seria Over-engineering para o scope de 1 inimigo).

### Pitfall 6: Tween em Label2D adicionada como filho de World Node pode ser afetada por pausas

**O que acontece:** Se o jogo for pausado durante a animação do Tween, a Label para no meio do fade.

**Como evitar:** Adicionar `Label2D` flutuante como filho do `UILayer` (CanvasLayer) em vez do World Node. Ou definir `ProcessMode = Always`.

### Pitfall 7: `QueueFree()` do EnemyController chamado imediatamente

**O que acontece:** Se `QueueFree()` for chamado antes do pop-up ser fechado, referências ao `_enemy` em `CombatManager` tornam-se inválidas, causando crash.

**Como evitar:** `QueueFree()` só é chamado no callback do botão "Continuar" do pop-up de vitória, após o pop-up ser fechado.

---

## Exemplos de Código Verificados

### Iniciativa (COMBAT-01)

```csharp
// CombatLogic.cs — POCO puro
// Regra Guri: 1d20 + Agilidade (jogador) vs 1d20 (inimigo sem modificador)
// Source: sistema-guri.md — "Iniciativa: 1d20 + Agilidade (ordem decrescente)"

public int RollInitiative(int agilityMod) => _dice.Roll(20) + agilityMod;

// No CombatManager.Initialize():
int playerInit = _logic.RollInitiative(agiMod);
int enemyInit  = _logic.RollInitiative(0);        // inimigo sem modificador (D-10)
_state.PlayerGoesFirst = playerInit >= enemyInit; // empate: jogador age primeiro
```

### Resolução de Ataque (COMBAT-02)

```csharp
// CombatLogic.cs — POCO puro
// Regra Guri: 1d20 + atributo >= Defesa → acerto; 20 natural = crítico; 1 natural = falha
// Source: sistema-guri.md — "Ataque: 1d20 + atributo >= Defesa do alvo"

public AttackResult ResolveAttack(int attackMod, int defense, int damageDie)
{
    int roll = _dice.Roll(20);
    bool isCrit   = roll == 20;
    bool isFumble = roll == 1;
    bool isHit    = isCrit || (!isFumble && (roll + attackMod) >= defense);

    int damage = 0;
    if (isFumble)
        damage = _dice.Roll(4);                        // auto-dano D-15
    else if (isHit)
        damage = _dice.Roll(damageDie) * (isCrit ? 2 : 1); // dobrado em crítico

    return new AttackResult(roll, isHit, isCrit, isFumble, damage);
}
```

### Descanso Curto (REST-01)

```csharp
// CombatLogic.cs — POCO puro
// Regra Guri: Descanso curto = 1d6 HP de cura
// Source: sistema-guri.md — "Curto: 1d6 de vida"

public int RestShort() => _dice.Roll(6);

// No CombatManager (Node), ao processar ação de Descanso Curto:
int healed = _logic.RestShort();
int maxHp = RulesEngine.CalculateMaxHp(GameState.Instance.Character!);
int newHp = Math.Min(GameState.Instance.Combat.CurrentHp + healed, maxHp);
GameState.Instance.Combat.CurrentHp = newHp;
```

### Descanso Longo (REST-01 — fora de combate)

```csharp
// Em WorldScene.cs, no ExplorationMode (botão de descanso longo)
// Regra Guri: Longo = vida total + reseta usos de habilidade
// Source: sistema-guri.md — "Longo: vida total"

private void OnRestLong()
{
    int maxHp = RulesEngine.CalculateMaxHp(GameState.Instance.Character!);
    GameState.Instance.Combat.CurrentHp = maxHp;
    // Limpa usos — estrutura para Phase 6 (D-19)
    GameState.Instance.Combat.AbilityUsesRemaining.Clear();
    GameState.Instance.Combat.SimpleSpellsRemaining = 3;
    GameState.Instance.Combat.StrongSpellsRemaining = 1;
}
```

### Integração WorldScene.OnCombatTriggered (substituição do stub)

```csharp
// WorldScene.cs — substituir o stub existente
// Phase 5 substitui GD.Print + SetPhysicsProcess por inicialização real do CombatManager

private void OnCombatTriggered()
{
    var combat = new CombatManager();
    AddChild(combat);
    combat.Initialize(_tileMap, GetNode<CharacterBody2D>("Player"), _enemy);
    // CombatManager.Initialize() congela o player via SetPhysicsProcess(false)
    // e inicia a sequência de iniciativa
}
```

---

## Expansibilidade para Phase 7

A estrutura de TurnState e a lista de iniciativa do HUD (D-03) devem ser projetadas para N combatentes mesmo com 1 inimigo agora:

```csharp
// TurnState pode armazenar lista de combatentes em vez de flag binária
public List<CombatantRef> InitiativeOrder { get; set; } = new();
public int CurrentCombatantIndex { get; set; } = 0;
public CombatantRef CurrentCombatant => InitiativeOrder[CurrentCombatantIndex];
```

Isso não aumenta a complexidade desta fase (com 2 combatentes a lista tem 2 itens) e elimina reescritas na Phase 7.

---

## Validação Architecture

### Framework de Testes

| Propriedade | Valor |
|-------------|-------|
| Framework | xUnit 2.x |
| Config | `Tests/RuptureBroken.Tests.csproj` |
| Executar rápido | `dotnet test Tests/ --filter "FullyQualifiedName~Combat"` |
| Suite completa | `dotnet test Tests/` |

### Mapeamento Requisito → Teste

| Req ID | Comportamento | Tipo de Teste | Comando | Arquivo Existe? |
|--------|---------------|---------------|---------|----------------|
| COMBAT-01 | Iniciativa calcula corretamente com mod positivo/negativo | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CombatLogicTests"` | Não — Wave 0 |
| COMBAT-01 | Empate de iniciativa: jogador age primeiro | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CombatLogicTests"` | Não — Wave 0 |
| COMBAT-01 | TurnState.MovementBudget = Agilidade + 2 | unit | `dotnet test Tests/ --filter "FullyQualifiedName~TurnStateTests"` | Não — Wave 0 |
| COMBAT-02 | Ataque com roll >= Defesa = acerto, dano aplicado | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CombatLogicTests"` | Não — Wave 0 |
| COMBAT-02 | Roll natural 20 = crítico, dano dobrado | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CombatLogicTests"` | Não — Wave 0 |
| COMBAT-02 | Roll natural 1 = falha crítica, auto-dano 1d4 | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CombatLogicTests"` | Não — Wave 0 |
| DICE-01 | DiceRoller.Roll — já coberto em DiceRollerTests | unit | `dotnet test Tests/ --filter "FullyQualifiedName~DiceRollerTests"` | **Existe** |
| DICE-02 | RollWithAdvantage/Disadvantage — já coberto | unit | `dotnet test Tests/ --filter "FullyQualifiedName~DiceRollerTests"` | **Existe** |
| REST-01 | Descanso curto retorna valor 1-6 | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CombatLogicTests"` | Não — Wave 0 |
| REST-01 | HP após descanso não excede MaxHp | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CombatLogicTests"` | Não — Wave 0 |
| ENEMY-AI | NextStep move em direção ao jogador | unit | `dotnet test Tests/ --filter "FullyQualifiedName~EnemyAITests"` | Não — Wave 0 |
| ENEMY-AI | IsAdjacentTo detecta 8 direções incluindo diagonal | unit | `dotnet test Tests/ --filter "FullyQualifiedName~EnemyAITests"` | Não — Wave 0 |

### Taxa de Amostragem

- **Por commit de tarefa:** `dotnet test Tests/ --filter "FullyQualifiedName~Combat"` (< 5 segundos)
- **Por merge de wave:** `dotnet test Tests/` (suite completa, < 30 segundos)
- **Gate de fase:** `dotnet test Tests/` verde antes de `/gsd-verify-work`

### Wave 0 — Gaps de Testes

- [ ] `Tests/Combat/CombatLogicTests.cs` — cobre COMBAT-01, COMBAT-02, REST-01
- [ ] `Tests/Combat/TurnStateTests.cs` — cobre estrutura de TurnState
- [ ] `Tests/Combat/EnemyAITests.cs` — cobre pathfind e adjacência
- [ ] Adicionar ao `Tests/RuptureBroken.Tests.csproj`:
  ```xml
  <Compile Include="../Scripts/Combat/CombatLogic.cs" />
  <Compile Include="../Scripts/Combat/TurnState.cs" />
  <Compile Include="../Scripts/Combat/EnemyAI.cs" />
  ```

---

## Disponibilidade de Ambiente

| Dependência | Requerida por | Disponível | Versão | Fallback |
|-------------|--------------|------------|--------|---------|
| .NET 9 SDK | dotnet test, compilação C# | Sim | 9.0.302 | — |
| xUnit 2.x | Testes unitários | Sim | configurado em .csproj | — |
| Godot 4.7 | Execução do jogo | Sim (path no CLAUDE.md) | 4.7 | — |
| TileMapLayer.LocalToMap() | Click-to-tile | Assumido (API Godot 4) | nativa | sem fallback — testar em execução |

---

## Estado da Arte / Mudanças Relevantes

| Abordagem Antiga | Abordagem Atual | Mudou quando | Impacto |
|-----------------|-----------------|--------------|---------|
| `TileMap` (Godot 3/4.0) | `TileMapLayer` (Godot 4.1+) | Godot 4.1 | `TileMap.MapToWorld()` → `TileMapLayer.MapToLocal()`; `TileMap.WorldToMap()` → `TileMapLayer.LocalToMap()` |
| Coroutines GDScript para delays | `Tween` + `SceneTreeTimer` | Godot 4 | Preferir `CreateTween()` e `ToSignal(CreateTimer(0.5f), ...)` — não bloqueia o thread |
| `yield return` para animações | `async/await` com `ToSignal` em C# | Godot 4 C# | Funciona mas requer `async` no método — alternativa: usar Tween sem await |

**Deprecated/Obsoleto:**
- `TileMap.MapToWorld()` / `TileMap.WorldToMap()`: substituídos por `TileMapLayer.MapToLocal()` / `TileMapLayer.LocalToMap()` — o projeto já usa `TileMapLayer` [VERIFIED: codebase]
- `yield return new WaitForSeconds()`: não existe em Godot C# — usar `ToSignal(GetTree().CreateTimer(t), ...)` [ASSUMED]

---

## Log de Suposições

| # | Afirmação | Seção | Risco se Errada |
|---|-----------|-------|-----------------|
| A1 | `TileMapLayer.LocalToMap()` funciona corretamente com TileSet isométrico configurado via editor (IsoTileSet.tres) | Padrões de Arquitetura #3 | Conversão screen→tile retorna coordenadas erradas; requer ajuste de offset manual |
| A2 | `GetGlobalMousePosition()` está disponível em Node (não apenas Node2D) | Exemplos de Código | Erro de compilação; fallback: `GetViewport().GetMousePosition()` |
| A3 | `GetTree().CreateTimer(0.5f)` retorna `SceneTreeTimer` com signal `timeout` — sintaxe de await via `ToSignal` | Pitfalls #3 | Delay do turno inimigo requer abordagem diferente (Tween com dummy property) |
| A4 | `Tween.TweenProperty(label, "modulate:a", 0f, 0.5f)` funciona para fade alpha via sub-property path | Padrão 4 | Tween não anima sub-propriedade; usar `Tween.TweenProperty(label, "modulate", new Color(1,1,1,0), 0.5f)` |
| A5 | `ProcessMode = ProcessModeEnum.Disabled` desabilita `_UnhandledInput` do PlayerController | Pitfall 3 | Input de click durante turno inimigo não é bloqueado; requer flag manual |

---

## Perguntas em Aberto

1. **TileSet isométrico e LocalToMap()**
   - O que sabemos: `TileMapLayer.LocalToMap()` existe no Godot 4
   - O que não está claro: Se o offset isométrico é tratado automaticamente ou requer calibração manual após a configuração do editor
   - Recomendação: Tarefa Wave 1 deve incluir verificação em execução com print da célula clicada antes de implementar movimento

2. **CombatHUD — como filho do UILayer ou do WorldScene?**
   - O que sabemos: `UILayer` é um `CanvasLayer` persistente. Filhos de CanvasLayer ficam em coordenadas de viewport, não de mundo.
   - O que não está claro: Label2D flutuante de dano deve ficar em coordenadas de mundo (posição do alvo) — se for filho do CanvasLayer, requer conversão viewport → world.
   - Recomendação: Botões HUD (Atacar/Descansar/Fugir) e labels de HP → filhos do UILayer. Label2D de dano flutuante → filho do WorldScene (coordenadas de mundo).

3. **Movimento grid-based do jogador — disabilitar `_PhysicsProcess` vs redefinir comportamento**
   - O que sabemos: Em combate, `SetPhysicsProcess(false)` é chamado. Click-to-move requer lógica diferente de WASD.
   - O que não está claro: CombatManager controla o PlayerController diretamente (teleporta para posição do tile) ou há um modo de combate no PlayerController?
   - Recomendação: CombatManager controla a posição do Player diretamente — `_player.GlobalPosition = _tileMap.MapToLocal(targetCell)`. Mais simples, sem alterar PlayerController.

---

## Segurança

> Fase sem dependências externas, networking, persistência de dados sensíveis ou autenticação. ASVS não aplicável.

---

## Fontes

### Primário (HIGH confidence)
- `Scripts/Systems/CombatState.cs` — estrutura atual de estado de combate verificada
- `Scripts/Systems/RulesEngine.cs` — métodos disponíveis para reutilização verificados
- `Scripts/Systems/DiceRoller.cs` — API completa verificada
- `Scripts/Systems/EnemyData.cs` — stats do Fraco verificados
- `Scripts/Combat/EnemyController.cs` — signal e integração verificados
- `Scripts/World/WorldScene.cs` — stub a substituir verificado
- `Tests/RuptureBroken.Tests.csproj` — estrutura do projeto de testes verificada
- `E:\Obsidian\claude brain\rupture_broken\data\sistema-guri.md` — regras de combate Guri verificadas
- `Scenes/WorldScene.tscn` — TileMapLayer e referências de nós verificados

### Secundário (MEDIUM confidence)
- `.planning/phases/05-sistema-de-combate/05-CONTEXT.md` — decisões D-01 a D-21 verificadas
- `.planning/phases/04-mapa-isom-trico/04-CONTEXT.md` — decisões de integração D-09/D-10 verificadas

### Terciário (LOW confidence — marcado como ASSUMED)
- APIs Godot 4: `TileMapLayer.LocalToMap()`, `CreateTween()`, `CreateTimer()`, `ProcessMode` — baseadas em conhecimento de treinamento, não verificadas em execução nesta sessão

---

## Metadados

**Breakdown de confiança:**
- Stack padrão (APIs existentes no projeto): HIGH — verificado no codebase
- Regras Guri (combate, iniciativa, descanso): HIGH — verificado em sistema-guri.md
- APIs Godot 4 específicas (LocalToMap, Tween, ProcessMode): MEDIUM/ASSUMED — não verificadas em execução
- Padrões de arquitetura: HIGH — consistente com padrões já estabelecidos no projeto

**Data da pesquisa:** 2026-06-24
**Válido até:** 2026-07-24 (stack estável — Godot 4.7 + .NET 9 + xUnit 2.x)
