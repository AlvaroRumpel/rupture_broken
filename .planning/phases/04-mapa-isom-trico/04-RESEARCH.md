# Phase 4: Mapa Isométrico - Research

**Researched:** 2026-06-24
**Domain:** Godot 4 TileMapLayer isométrico, CharacterBody2D, Area2D aggro, Camera2D zoom, C# interop
**Confidence:** HIGH (codebase verificado diretamente; padrões já estabelecidos em phases anteriores)

---

<user_constraints>
## User Constraints (from CONTEXT.md)

### Locked Decisions

**Mapa — Estrutura e Tamanho**
- D-01: Arena única 10×10 tiles (isométrico 64×32px). Expansível em phases futuras.
- D-02: Layout gerado proceduralmente via script em `_Ready()` do WorldScene: borda perimetral toda como tiles de parede + ~20% dos tiles internos como obstáculos aleatórios (não bloqueiam o centro onde o inimigo fica).
- D-03: TileSet precisa de dois tipos de tile: piso (passável, sem física) e parede/obstáculo (com CollisionPolygon2D isométrico). Claude define a geometria de colisão.

**Câmera e Zoom**
- D-04: Zoom ajustável por scroll do mouse. Min/max a critério do Claude (valor razoável para arena 10×10 na resolução 1920×1080). Camera2D já existe no WorldScene com smooth follow ativo.

**Inimigo Placeholder**
- D-05: Um único inimigo no centro da arena. Retângulo vermelho via `PlaceholderAssets.CreateSolidColorTexture()`.
- D-06: Inimigo é um `CharacterBody2D` com `Area2D` circular de aggro. Raio exportável via `[Export]`.
- D-07: `EnemyController.cs` carrega um `EnemyData` POCO com stats de Fraco: `Def = 10`, `MaxHp = 5`, `DamageDie = 4` (1d4).
- D-08: `EnemyData` em `Scripts/Systems/` ou `Scripts/Character/` — Claude decide localização.

**Resposta ao Trigger (Stub para Phase 5)**
- D-09: Quando jogador entra no aggro range: `GD.Print("Combate iniciado com [EnemyData.Name]!")` + freeze do input do jogador (`SetPhysicsProcess(false)` no PlayerController).
- D-10: `EnemyController` emite Signal Godot `CombatTriggered(EnemyData enemy)`. WorldScene assina o signal. Phase 5 substitui o handler.

**Visual do Personagem no Mapa**
- D-11: `PlayerController._Ready()` lê `GameState.Instance.Character?.Race` e usa cor correspondente à raça via `PlaceholderAssets`. Fallback para azul se Character for null.
- D-12: Flip horizontal do sprite quando componente X da direção isométrica é negativo. `Sprite2D.FlipH = isoDirection.X < 0`.

**Y-Sorting e Profundidade**
- D-13: Y-sort já ativo em TileMapLayer e Player. EnemyController também recebe `y_sort_enabled = true`. Pivot de Y-sorting nos "pés" do sprite.

### Claude's Discretion
- Valor exato de zoom mínimo/máximo e velocidade do scroll
- Raio exato do aggro (CollisionShape2D do Area2D), desde que seja `[Export]`
- Localização de `EnemyData.cs` no namespace (Systems vs Character vs novo Combat namespace)
- Geometria de colisão isométrica dos tiles de parede no TileSet
- Distribuição aleatória dos obstáculos internos (seed, densidade, garantia de caminho ao inimigo)
- Nome e cor específica por raça no PlayerController (desde que use PlaceholderAssets)
- Quantidade e granularidade de testes xUnit (se houver lógica testável sem engine nesta phase)

### Deferred Ideas (OUT OF SCOPE)
- Múltiplos mapas / progressão entre áreas — Phase 8
- AI de patrulha do inimigo — Phase 7
- Arte real de tiles e sprites — fases posteriores
- 2-3 inimigos simultâneos — Phase 7
- Seleção de equipamento no inventário — Out of Scope v1
- Efeitos visuais de combate no mapa (flash, particles) — Phase 5+
</user_constraints>

<phase_requirements>
## Phase Requirements

| ID | Description | Research Support |
|----|-------------|------------------|
| MAP-01 | Personagem se move em mapa 2D isométrico pixel art por input; câmera segue com zoom | PlayerController já tem WASD + iso conversion. Phase 4 adiciona cor por raça, flip, zoom por scroll. |
| MAP-02 | Colisão com obstáculos funcionando; zona de trigger inicia combate ao entrar | TileMapLayer precisa de tiles com CollisionPolygon2D. Area2D no EnemyController dispara signal. |
</phase_requirements>

---

## Summary

A Phase 4 constrói em cima de uma fundação sólida: `PlayerController.cs` já tem WASD com conversão isométrica e `MoveAndSlide()`, `Camera2D` já tem smooth follow, `TileMapLayer` já existe no `WorldScene.tscn` com `IsoTileSet.tres` referenciado (tile_shape=1, tile_layout=1, 64×32). O trabalho principal desta fase é: (1) configurar o TileSet com dois tile sources distintos (piso passável e parede com colisão), (2) gerar o mapa 10×10 proceduralmente em C# no `_Ready()` da WorldScene, (3) adicionar zoom por scroll ao Camera2D no PlayerController, (4) criar `EnemyData` POCO + `EnemyController` CharacterBody2D com Area2D de aggro, e (5) implementar o signal `CombatTriggered` com stub de handler na WorldScene.

A separação testável vs. engine é clara: `EnemyData` como POCO puro e qualquer lógica de geração de mapa extraída em classe auxiliar são testáveis em xUnit. Tudo que envolve nós Godot (TileMapLayer.SetCell, Camera2D.Zoom, Area2D signals) requer validação manual no editor. A fase tem risco técnico médio — a configuração de colisão isométrica no TileSet via C# é o ponto mais delicado (requer `TileSetAtlasSource` ou `TileSetScenesCollectionSource` com forma de física correta).

**Recomendação principal:** Estruturar em três tasks sequenciais: (1) TileSet + geração procedural + colisão, (2) EnemyData POCO + EnemyController + signal, (3) PlayerController expandido (cor por raça + flip + zoom). Cada task tem verificação independente.

---

## Standard Stack

### Core (verificado no codebase existente)

| Componente | Versão/Tipo | Propósito | Status no Projeto |
|------------|-------------|-----------|-------------------|
| `TileMapLayer` | Godot 4.7 | Renderização isométrica de tiles | Já existe em WorldScene.tscn |
| `IsoTileSet.tres` | tile_shape=1, 64×32 | TileSet isométrico base | Já existe — sem tile sources ainda |
| `CharacterBody2D` | Godot 4.7 | Física de personagem e inimigo | Player já usa; Enemy usará |
| `Area2D` | Godot 4.7 | Detecção de aggro (trigger zone) | Novo em EnemyController |
| `CollisionShape2D` | Godot 4.7 | Shape de hitbox (jogador) e aggro (circular) | Player tem 32×16; Enemy terá Circle |
| `Camera2D` | Godot 4.7 | Follow suave + zoom por scroll | Já existe em Player; adicionar zoom |
| `PlaceholderAssets.cs` | POCO estático | Texturas procedurais coloridas | Já implementado e testado |
| `GameState.cs` | Singleton Godot | Expõe `Character.Race` para cor do sprite | Já implementado |

### Dependências de Fase

| O que esta phase produz | Quem consome | Por quê |
|------------------------|--------------|---------|
| `EnemyData` POCO | Phase 5 (CombatManager) | Stats de Fraco sem reescrever EnemyController |
| Signal `CombatTriggered(EnemyData)` | Phase 5 (WorldScene handler) | Contrato explícito de trigger de combate |
| `SetPhysicsProcess(false)` no PlayerController | Phase 5 | Freeze de input durante combate |

---

## Architecture Patterns

### Estrutura de Arquivos desta Phase

```
Scripts/
  Character/
    PlayerController.cs       ← EXPANDIR: cor por raça, flip H, zoom
  Systems/
    EnemyData.cs              ← NOVO: POCO puro (sem Godot), testável
    PlaceholderAssets.cs      ← já existe
    GameState.cs              ← já existe
  Combat/                     ← namespace existente (vazio)
    EnemyController.cs        ← NOVO: CharacterBody2D + Area2D + Signal

Scenes/
  WorldScene.tscn             ← EXPANDIR: geração procedural + EnemyController node

Resources/
  IsoTileSet.tres             ← EXPANDIR: adicionar tile sources (piso + parede)
```

### Pattern 1: EnemyData como POCO puro

`EnemyData` deve ser um POCO sem nenhuma dependência Godot — mesmo padrão de `CharacterData`, `RaceData`, `ClassData`. Isso permite testar a construção de dados de inimigo em xUnit sem engine.

```csharp
// Scripts/Systems/EnemyData.cs — sem "using Godot"
namespace RuptureBroken.Systems;

public class EnemyData
{
    public string Name { get; init; } = "";
    public int Def    { get; init; }
    public int MaxHp  { get; init; }
    public int DamageDie { get; init; } // lados do dado (4 = 1d4)

    // Fábrica para Fraco conforme sistema Guri
    public static EnemyData Fraco => new()
    {
        Name     = "Inimigo Fraco",
        Def      = 10,
        MaxHp    = 5,
        DamageDie = 4
    };
}
```

**Nota sobre namespace:** `EnemyData` vai em `RuptureBroken.Systems` (não `Character` nem `Combat`) porque em Phase 4 não há CombatManager ainda e o dado é mais "configuração do sistema" que "entidade de personagem". Phase 5 pode mover para `Combat` se necessário — POCO puro não tem impacto de runtime.

### Pattern 2: EnemyController com Signal Godot

```csharp
// Scripts/Combat/EnemyController.cs
using Godot;
using RuptureBroken.Systems;

namespace RuptureBroken.Combat;

public partial class EnemyController : CharacterBody2D
{
    [Export] public float AggroRadius { get; set; } = 128.0f; // ~2 tiles

    // Signal tipado — WorldScene assina; Phase 5 substitui o handler
    [Signal] public delegate void CombatTriggeredEventHandler(EnemyData enemy);

    public EnemyData Data { get; private set; } = EnemyData.Fraco;

    private bool _combatStarted = false;

    public override void _Ready()
    {
        // Sprite vermelho placeholder
        var sprite = GetNode<Sprite2D>("Sprite2D");
        sprite.Texture = PlaceholderAssets.CreateSolidColorTexture(32, 48, new Color(1, 0.2f, 0.2f));
        // Ajuste de offset para y-sorting pelos "pés" (base isométrica)
        sprite.Position = new Vector2(0, -24); // metade da altura

        // Configura Area2D com raio de aggro
        var shape = GetNode<CollisionShape2D>("AggroArea/CollisionShape2D");
        shape.Shape = new CircleShape2D { Radius = AggroRadius };
    }

    // Chamado pelo body_entered da AggroArea
    private void OnAggroAreaBodyEntered(Node2D body)
    {
        if (_combatStarted) return;
        if (body is not CharacterBody2D) return; // só player

        _combatStarted = true;
        EmitSignal(SignalName.CombatTriggered, Data);
    }
}
```

**Nota Godot 4:** `[Signal]` com delegate tipado funciona em C# no Godot 4.7. O tipo `EnemyData` no signal requer que `EnemyData` seja `GodotObject` ou que o signal passe por Variant. **Pitfall crítico:** Godot signals C# com tipos customizados não-GodotObject falham em runtime. Solução: passar `EnemyData` como `GodotObject` wrapper OU serializar como JSON/Dictionary no signal e recriar no handler. Alternativa mais simples: WorldScene acessa `enemy.Data` diretamente via referência ao node, e o signal não carrega payload — apenas notifica. Veja Pitfall 1 para detalhe.

### Pattern 3: WorldScene com geração procedural em C#

```csharp
// Scripts/World/WorldScene.cs (novo script attachado ao WorldScene.tscn)
using Godot;
using RuptureBroken.Combat;

namespace RuptureBroken.World;

public partial class WorldScene : Node2D
{
    private TileMapLayer _tileMap = null!;
    private EnemyController _enemy = null!;

    // IDs dos tiles no TileSet (definidos ao criar os tile sources)
    private const int FloorSourceId  = 0;
    private const int WallSourceId   = 1;
    private const Vector2I FloorAtlas = new(0, 0);
    private const Vector2I WallAtlas  = new(0, 0);

    public override void _Ready()
    {
        _tileMap = GetNode<TileMapLayer>("TileMapLayer");
        _enemy   = GetNode<EnemyController>("EnemyController");

        GenerateArena();

        // Assinar signal de combate
        _enemy.CombatTriggered += OnCombatTriggered;
    }

    private void GenerateArena()
    {
        // Borda perimetral: todos os tiles das extremidades são parede
        for (int x = 0; x < 10; x++)
        {
            for (int y = 0; y < 10; y++)
            {
                bool isBorder = x == 0 || x == 9 || y == 0 || y == 9;
                if (isBorder)
                {
                    _tileMap.SetCell(new Vector2I(x, y), WallSourceId, WallAtlas);
                }
                else
                {
                    _tileMap.SetCell(new Vector2I(x, y), FloorSourceId, FloorAtlas);
                }
            }
        }
        PlaceRandomObstacles();
    }

    private void PlaceRandomObstacles()
    {
        var rng = new Random(42); // seed fixa: reproducibilidade durante dev
        int center = 5; // posição aproximada do inimigo

        for (int x = 1; x <= 8; x++)
        {
            for (int y = 1; y <= 8; y++)
            {
                // Não colocar obstáculo nas 2 células ao redor do centro
                if (Math.Abs(x - center) <= 1 && Math.Abs(y - center) <= 1) continue;
                if (rng.NextDouble() < 0.20) // ~20% de densidade
                    _tileMap.SetCell(new Vector2I(x, y), WallSourceId, WallAtlas);
            }
        }
    }

    private void OnCombatTriggered(/* EnemyData ou sem payload */)
    {
        GD.Print($"Combate iniciado com {_enemy.Data.Name}!");
        // Freeze do player via PlayerController
        var player = GetNode<CharacterBody2D>("Player");
        player.SetPhysicsProcess(false);
        // Phase 5 substitui este handler para iniciar CombatManager
    }
}
```

### Pattern 4: Zoom por scroll do mouse no Camera2D

```csharp
// Em PlayerController._UnhandledInput() ou _Input()
public override void _UnhandledInput(InputEvent @event)
{
    if (@event is InputEventMouseButton mb && mb.Pressed)
    {
        float zoomDelta = 0.1f;
        if (mb.ButtonIndex == MouseButton.WheelUp)
            Camera.Zoom = Camera.Zoom.Clamp(Vector2.One * 0.5f, Vector2.One * 3.0f)
                              + Vector2.One * zoomDelta;
        else if (mb.ButtonIndex == MouseButton.WheelDown)
            Camera.Zoom = (Camera.Zoom - Vector2.One * zoomDelta)
                              .Clamp(Vector2.One * 0.5f, Vector2.One * 3.0f);
    }
}
```

Zoom inicial recomendado: `1.5f` (arena 10×10 cabe inteira em 1920×1080 com espaço). Min: `0.5f`, Max: `3.0f`. [ASSUMED — valores razoáveis, ajuste visual no editor]

### Pattern 5: Flip horizontal do sprite

```csharp
// Em PlayerController._PhysicsProcess(), após calcular isoDirection
var sprite = GetNode<Sprite2D>("Sprite2D");
if (isoDirection.Length() > 0.0f)
    sprite.FlipH = isoDirection.X < 0;
```

Atenção: só atualizar FlipH quando há movimento ativo (evitar flip ao parar).

### Pattern 6: Cor por raça (expansão de _Ready)

```csharp
// Expansão de PlayerController._Ready()
public override void _Ready()
{
    var sprite = GetNode<Sprite2D>("Sprite2D");
    var character = RuptureBroken.Systems.GameState.Instance?.Character;

    Color playerColor = character?.Race?.Name switch
    {
        "Humano" => new Color(0.9f, 0.85f, 0.7f),   // bege
        "Elfo"   => new Color(0.4f, 0.9f, 0.4f),    // verde
        "Anão"   => new Color(0.6f, 0.4f, 0.2f),    // marrom
        "Orc"    => new Color(0.3f, 0.7f, 0.3f),    // verde escuro
        _        => new Color(0.2f, 0.6f, 1.0f)     // azul (fallback atual)
    };

    sprite.Texture = RuptureBroken.Systems.PlaceholderAssets.CreateSolidColorTexture(32, 32, playerColor);

    if (Camera != null)
    {
        Camera.PositionSmoothingEnabled = true;
        Camera.PositionSmoothingSpeed = 8.0f;
    }
}
```

### Geometria de Colisão Isométrica dos Tiles de Parede

Para tiles isométricos 64×32, a colisão correta é um **diamante** (losango) que corresponde ao visual. No Godot 4 isso é feito via `TileSetAtlasSource` com physics layer e polygon customizado.

**Vértices do diamante isométrico 64×32** (origem no centro do tile):
```
Top:    (0,  -16)
Right:  (32,   0)
Bottom: (0,   16)
Left:   (-32,  0)
```

Essa geometria garante que `MoveAndSlide()` do CharacterBody2D não "atravessa quinas" dos tiles e que a colisão visual corresponde ao visual isométrico. [ASSUMED — geometria matemática, verificar visualmente no editor]

### Anti-Patterns a Evitar

- **Não usar TileMap legado (Godot 3):** O projeto usa `TileMapLayer` do Godot 4 — API diferente, sem `set_cell()` com inteiros simples. Usar `SetCell(Vector2I coords, int sourceId, Vector2I atlasCoords)`.
- **Não configurar TileSet por código sem source:** `IsoTileSet.tres` existe mas sem tile sources. Tile sources devem ser configurados no editor Godot antes da geração procedural funcionar — geração por código só preenche coordenadas, não cria os tile sources.
- **Não emitir signal com EnemyData como Variant diretamente:** Godot C# signal com tipo customizado não-GodotObject falha. Usar workaround (ver Pitfall 1).
- **Não atualizar FlipH a cada frame sem verificar movimento:** Causa "flicker" ao parar na direção esquerda.
- **Não posicionar o pivot do sprite no centro:** Y-sort ordena por posição Y do node. Sprite deve ter offset negativo (`.Position.Y`) para que o pivot fique na base isométrica (pés), não no centro do retângulo.

---

## Don't Hand-Roll

| Problema | Não construir | Usar em vez disso | Por quê |
|----------|---------------|-------------------|---------|
| Colisão de tiles | Custom collision grid | `TileMapLayer` + physics layer + `CollisionPolygon2D` | Godot integra colisão de tile com CharacterBody2D automaticamente via MoveAndSlide |
| Detecção de overlap circular | Cálculo manual de distância | `Area2D` com `CircleShape2D` | Godot já otimiza broadphase; `body_entered` é o padrão exato para aggro |
| Suavização de câmera | Lerp manual em _PhysicsProcess | `Camera2D.PositionSmoothingEnabled = true` | Já ativo no projeto — não reimplementar |
| Geração aleatória | Sistema de seed próprio | `System.Random(seed)` com seed fixa | Simples, reproducível, sem dependência |
| Conversão isométrica | Matriz customizada | Fórmula já em PlayerController (`X - Y`, `(X + Y) * 0.5`) | Já implementada e funcional |

---

## Common Pitfalls

### Pitfall 1: Signal Godot C# com tipo customizado não-GodotObject

**O que dá errado:** `[Signal] public delegate void CombatTriggeredEventHandler(EnemyData enemy)` — Godot 4 C# não suporta tipos arbitrários em signals. Em runtime dispara `InvalidCastException` ou o signal não é registrado.

**Por que acontece:** O sistema de signals do Godot converte parâmetros via `Variant`. Apenas tipos compatíveis com Variant (primitivos, `GodotObject`, `string`, `Vector2`, etc.) funcionam.

**Como evitar — 3 opções:**

1. **Signal sem payload + acesso direto:** Signal `CombatTriggered()` sem parâmetros. WorldScene acessa `_enemy.Data` diretamente após receber o signal. Mais simples para Phase 4 — Phase 5 tem referência ao EnemyController de qualquer forma.

2. **EnemyData como Resource (GodotObject):** `public class EnemyData : Resource` com `[Export]` em cada campo. Perde testabilidade sem engine, mas signal funciona nativamente.

3. **Serializar para Dictionary:** Passar `Godot.Collections.Dictionary` no signal. Handler deserializa. Verboso mas funciona.

**Recomendação:** Opção 1 (signal sem payload) para Phase 4. É a mais simples e o contrato que Phase 5 precisa é o signal em si — EnemyData é acessível via `EnemyController.Data`. [ASSUMED — verificar na prática no editor]

### Pitfall 2: Configuração de TileSet via código vs. via editor

**O que dá errado:** `IsoTileSet.tres` existe mas está vazio (sem tile sources). Tentar `_tileMap.SetCell()` em C# sem tile sources configurados no editor resulta em tiles invisíveis ou erros de sourceId inválido.

**Por que acontece:** `TileMapLayer.SetCell()` precisa que o source ID exista no TileSet. Sources são criados no editor Godot (painel TileSet), não via código C# em runtime.

**Como evitar:** Wave 0 da fase deve incluir task de configuração manual no editor Godot: (1) abrir `IsoTileSet.tres` no painel TileSet, (2) criar dois `TileSetAtlasSource` com texturas placeholder 64×32 (piso verde-escuro, parede cinza), (3) configurar physics layer no source de parede com o diamante isométrico, (4) anotar os source IDs resultantes como constantes no WorldScene.cs.

### Pitfall 3: Y-Sort incorreto — pivot no centro em vez dos pés

**O que dá errado:** Personagem "passa atrás" de tiles que deveria estar na frente, ou inimigo renderiza na ordem errada.

**Por que acontece:** Y-sort ordena nodes por sua posição Y no espaço de cena. Se o `Sprite2D` está centrado no node pai, o pivot de ordenação é o meio do sprite — não a base. Para isométrico, o pivot deve ser na base do sprite (pés).

**Como evitar:** `Sprite2D.Position = new Vector2(0, -halfHeight)` — move o sprite para cima de metade da sua altura, fazendo com que o node pai (cujo Y é o ponto de ordenação) fique na base visual do sprite. Para sprite 32×48: `Sprite2D.Position = new Vector2(0, -24)`. Para sprite 32×32 do jogador: `new Vector2(0, -16)`.

### Pitfall 4: Geração procedural bloqueando caminho ao inimigo

**O que dá errado:** Obstáculos aleatórios formam corredor que bloqueia completamente o acesso ao inimigo no centro.

**Por que acontece:** 20% de density pode por azar criar clusters que bloqueiam em grids pequenos (10×10 com 8×8 interior = 64 tiles internos, ~12-13 obstáculos).

**Como evitar:** Garantia simples: área 3×3 ao redor do centro (tile 5,5) é sempre piso. Adicionalmente, seed fixa (42) durante desenvolvimento garante comportamento reproducível — trocar para `GD.Randi()` apenas na Phase 8 se desejado.

### Pitfall 5: Camera2D e zoom por scroll consumindo evento de UI

**O que dá errado:** Scroll do mouse aplica zoom durante interação com UI (ex: future menus sobrepostos na WorldScene).

**Por que acontece:** `_Input()` recebe todos os eventos antes de `_UnhandledInput()`. Usar `_Input()` captura o evento mesmo quando UI está ativa.

**Como evitar:** Implementar zoom em `_UnhandledInput()` (não `_Input()`). Godot marca eventos como "handled" pela UI antes de enviá-los para `_UnhandledInput()`.

### Pitfall 6: `SetPhysicsProcess(false)` no player não acessível a partir do EnemyController

**O que dá errado:** EnemyController emite signal; worldscene handler tenta chamar `player.SetPhysicsProcess(false)` mas não tem referência ao player.

**Por que acontece:** EnemyController e PlayerController são nodes irmãos na cena — sem referência direta entre eles.

**Como evitar:** WorldScene é o ponto de coordenação. No handler de `CombatTriggered`, WorldScene acessa o Player via `GetNode<CharacterBody2D>("Player")` e chama `SetPhysicsProcess(false)`. WorldScene já conhece a hierarquia da cena.

---

## Validation Architecture

### Separação Engine vs. Puro

Esta phase tem **menos lógica POCO testável** que as anteriores porque a maioria do trabalho é configuração de cena Godot. A separação é explícita:

| Componente | Testável em xUnit | Requer engine Godot |
|------------|-------------------|---------------------|
| `EnemyData` POCO (stats, fábrica `Fraco`) | Sim | Não |
| Lógica de geração de mapa (algoritmo de obstáculos) | Sim (se extraída em classe auxiliar) | Não |
| Cor por raça (switch/match sobre string) | Sim (se extraída em método estático) | Não |
| Flip de sprite (`isoDirection.X < 0`) | Sim (cálculo puro) | Não |
| `PlayerController`, `EnemyController` (nodes Godot) | Não | Sim |
| `Area2D` aggro signal | Não | Sim |
| TileMapLayer.SetCell geração procedural | Não | Sim |
| Camera2D zoom por scroll | Não | Sim |
| Y-sort visual | Não | Sim — inspeção visual |

### Test Framework

| Propriedade | Valor |
|-------------|-------|
| Framework | xUnit 2.x (.NET 9) |
| Projeto de testes | `Tests/RuptureBroken.Tests.csproj` |
| Comando rápido | `dotnet test Tests/ --filter "FullyQualifiedName~EnemyData"` |
| Suite completa | `dotnet test Tests/` |
| Estado atual | 59 testes passando (verificado 2026-06-24) |

### Mapeamento Requirements → Testes

| Req ID | Comportamento | Tipo de Teste | Comando Automatizado | Arquivo |
|--------|---------------|---------------|----------------------|---------|
| MAP-01 (parcial) | `EnemyData.Fraco` tem stats corretos (Def=10, HP=5, Die=4) | unit xUnit | `dotnet test Tests/ --filter "FullyQualifiedName~EnemyDataTests"` | ❌ Wave 0 |
| MAP-01 (parcial) | Cor retornada por raça (Humano→bege, Elfo→verde, etc.) | unit xUnit | `dotnet test Tests/ --filter "FullyQualifiedName~PlayerColorTests"` | ❌ Wave 0 (opcional) |
| MAP-01 (parcial) | Flip correto: isoDirection.X < 0 → FlipH=true | unit xUnit | `dotnet test Tests/ --filter "FullyQualifiedName~IsometricDirectionTests"` | ❌ Wave 0 (opcional) |
| MAP-01 (engine) | Personagem se move sem atravessar obstáculos | manual Godot | — | — |
| MAP-01 (engine) | Câmera segue com smooth e zoom funciona por scroll | manual Godot | — | — |
| MAP-02 (engine) | Colisão com tiles de parede bloqueia movimento | manual Godot | — | — |
| MAP-02 (engine) | Area2D detecta entrada do jogador e emite signal | manual Godot | — | — |
| MAP-02 (engine) | `GD.Print` aparece no output + player para de mover | manual Godot | — | — |

### Wave 0 Gaps

- [ ] `Tests/Systems/EnemyDataTests.cs` — cobre stats de `EnemyData.Fraco` (MAP-02 via dados)
- [ ] Opcionalmente: `Tests/Character/PlayerColorMappingTests.cs` — cobre D-11
- [ ] Adicionar ao `Tests/RuptureBroken.Tests.csproj`: `<Compile Include="../Scripts/Systems/EnemyData.cs" />`

**Nota:** Não há Wave 0 de configuração de editor Godot — essa é uma task manual obrigatória (TileSet sources) antes da geração procedural funcionar.

### Checklist de Validação Manual (in-engine)

Executar com `"C:\Users\alvar\Downloads\Godot_v4.7-stable_mono_win64\...\Godot_v4.7-stable_mono_win64.exe" --path "F:\_geral\Projetos\rupture_broken"`:

1. Arena 10×10 renderiza com tiles de piso e parede visíveis
2. Personagem aparece com cor correspondente à raça selecionada na criação (ou azul se entrar direto na WorldScene)
3. WASD move o personagem sem atravessar paredes (borda + obstáculos internos)
4. Câmera segue o personagem com smooth
5. Scroll do mouse aplica zoom in/out dentro dos limites
6. Sprite flip ao mover para esquerda
7. Y-sort correto (player fica atrás de obstáculos quando acima deles)
8. Inimigo vermelho no centro da arena
9. Ao entrar no raio de aggro: output mostra "Combate iniciado com Inimigo Fraco!" + personagem para

---

## Environment Availability

| Dependência | Requerida por | Disponível | Versão | Observação |
|-------------|--------------|------------|--------|------------|
| dotnet CLI | Testes xUnit | Sim | 9.0.302 | Verificado |
| Godot 4.7 mono | Configuração TileSet, execução | Sim | 4.7-stable-mono | Em `C:\Users\alvar\Downloads\Godot_v4.7-stable_mono_win64\...` — caminho diferente do CLAUDE.md |
| Node.js | gsd-tools | Sim | v24.14.0 | Verificado |

**Atenção:** O caminho do executável Godot no `CLAUDE.md` (`C:\Program Files\Godot_v4.7\Godot.exe`) está incorreto. O executável real está em:
```
C:\Users\alvar\Downloads\Godot_v4.7-stable_mono_win64\Godot_v4.7-stable_mono_win64\Godot_v4.7-stable_mono_win64.exe
```
O planner deve usar o caminho correto nas instruções de validação manual.

---

## Project Constraints (from CLAUDE.md)

| Diretiva | Impacto nesta Phase |
|----------|---------------------|
| Engine: Godot 4.7, C#/.NET (não GDScript) | Toda lógica em C# — nenhum .gd |
| Namespace raiz: `RuptureBroken` | EnemyController em `RuptureBroken.Combat`; EnemyData em `RuptureBroken.Systems` |
| Visual: Pixel art 2D isométrico 64×32px (2:1), 1920×1080 | TileSize já configurado — manter |
| WASD movement (não click-to-move) | PlayerController já implementa — não alterar o padrão |
| PlaceholderAssets para visuais temporários | Inimigo vermelho e cores de raça via `PlaceholderAssets.CreateSolidColorTexture()` |
| Combate in-place na WorldScene | Sem criar Combat.tscn — signal + handler stub na WorldScene |
| Nunca inventar regras | EnemyData.Fraco: Def=10, HP=5, DamageDie=4 (1d4) — stats do vault |
| Projeto xUnit separado em Tests/ | EnemyData como POCO puro incluído no .csproj de testes |
| Testes sem acoplamento com Godot engine | EnemyData sem `using Godot`; lógica de geração extraída em POCO auxiliar se possível |

---

## State of the Art

| O que já existe | O que esta phase adiciona | Observação |
|-----------------|--------------------------|------------|
| `PlayerController.cs` com WASD + isoConversion + MoveAndSlide | Cor por raça, flip H, zoom por scroll | Expansão — não reescrever |
| `Camera2D` com smooth follow (speed=8) | Zoom min/max via scroll | Adicionar `_UnhandledInput` |
| `TileMapLayer` + `IsoTileSet.tres` (vazio) | Tile sources (piso + parede) + colisão + geração procedural 10×10 | TileSet configurado no editor primeiro |
| `WorldScene.tscn` (estático) | Script WorldScene.cs com `_Ready()` gerador | Novo script no node raiz |
| `PlaceholderAssets` (textura sólida) | Cores por raça + retângulo vermelho do inimigo | Já suporta — só usar |
| Nenhum inimigo | `EnemyData` POCO + `EnemyController` CharacterBody2D + Area2D aggro | Novo |
| Nenhum signal de combate | `CombatTriggered` signal + stub handler em WorldScene | Contrato para Phase 5 |

---

## Assumptions Log

| # | Claim | Seção | Risco se Errado |
|---|-------|-------|-----------------|
| A1 | Zoom inicial 1.5x com range 0.5–3.0 é razoável para arena 10×10 em 1920×1080 | Pattern 4 | Ajuste visual trivial no editor — risco baixo |
| A2 | Vértices do diamante isométrico: (0,-16), (32,0), (0,16), (-32,0) | Geometria de colisão | Se errado, colisão vai parecer incorreta visualmente — verificar no editor |
| A3 | Signal sem payload (opção 1) é suficiente para o contrato que Phase 5 precisa | Pitfall 1 | Phase 5 pode precisar do EnemyData no signal — fallback é Resource wrapper |
| A4 | Seed fixa 42 em `System.Random` garante reproducibilidade entre runs | Pattern 3 | Godot pode reinicializar `System.Random` de forma diferente — usar `GD.Randi()` com seed se inconsistente |
| A5 | `EnemyData` em namespace `RuptureBroken.Systems` é adequado — não move Phase 5 | Namespace EnemyData | Se Phase 5 preferir `RuptureBroken.Combat`, mover é rename trivial de POCO |

---

## Open Questions

1. **Signal com EnemyData — qual abordagem usar?**
   - O que sabemos: Godot C# signals não suportam tipos customizados não-GodotObject via Variant
   - O que está indefinido: se Phase 5 precisará de payload no signal ou se acesso direto ao node é suficiente
   - Recomendação: Signal sem payload para Phase 4 (opção mais simples); deixar nota para Phase 5 rever se necessário

2. **TileSet sources: código vs editor**
   - O que sabemos: `IsoTileSet.tres` está vazio; `SetCell()` precisa de sources existentes
   - O que está indefinido: se é preferível configurar sources completamente via editor (task manual) ou via código C# em `_Ready()` do WorldScene usando `TileSetAtlasSource`
   - Recomendação: Configurar via editor (Wave 0 manual task). Configurar via código é possível mas verboso e mais propenso a erros.

---

## Sources

### Primary (HIGH confidence — verificado diretamente no codebase)
- `F:\_geral\Projetos\rupture_broken\Scripts\Character\PlayerController.cs` — implementação WASD existente
- `F:\_geral\Projetos\rupture_broken\Resources\IsoTileSet.tres` — tile_shape=1, tile_layout=1, 64×32, sem sources
- `F:\_geral\Projetos\rupture_broken\Scenes\WorldScene.tscn` — hierarquia de nodes existente
- `F:\_geral\Projetos\rupture_broken\Scripts\Systems\PlaceholderAssets.cs` — API verificada
- `F:\_geral\Projetos\rupture_broken\Scripts\Systems\GameState.cs` — `Character.Race` acessível
- `F:\_geral\Projetos\rupture_broken\Tests\RuptureBroken.Tests.csproj` — padrão de inclusão de POCOs
- `F:\_geral\Projetos\rupture_broken\.planning\phases\04-mapa-isom-trico\04-CONTEXT.md` — decisões D-01..D-13

### Secondary (MEDIUM confidence — conhecimento de treinamento verificado contra codebase)
- Godot 4 `TileMapLayer.SetCell(Vector2I, int, Vector2I)` API — padrão confirmado pelo tipo `TileMapLayer` na cena
- Godot 4 C# `[Signal]` com tipos não-GodotObject — limitação conhecida, confirmar no editor
- `CharacterBody2D` + `Area2D` para aggro — padrão padrão Godot, `body_entered` signal

### Tertiary (LOW confidence — assumido, não verificado via tool)
- Zoom range 0.5–3.0 como adequado para arena 10×10 (A1)
- Vértices exatos do diamante de colisão isométrica (A2)

---

## Metadata

**Confidence breakdown:**
- Standard Stack: HIGH — verificado diretamente no codebase e arquivos existentes
- Architecture Patterns: HIGH (padrões) / MEDIUM (exemplos de código com [ASSUMED] sinalizados)
- Pitfalls: HIGH para Pitfall 1-3 (conhecimento técnico Godot C#); MEDIUM para Pitfall 4-6
- Environment: HIGH — executáveis verificados via Bash

**Research date:** 2026-06-24
**Valid until:** 2026-07-24 (stack estável — Godot 4.7 estável)
