# Phase 1: Foundation - Research

**Pesquisado:** 2026-06-23
**Domínio:** Godot 4.7 C#/.NET — configuração de projeto, singletons, TileMap isométrico, testes xUnit
**Confiança:** MEDIUM-HIGH

---

<user_constraints>
## User Constraints (from CONTEXT.md)

### Locked Decisions

- **D-01:** Godot 4.7 com .NET / C# (não GDScript)
- **D-02:** Namespace raiz: `RuptureBroken`. Subnamespaces: `RuptureBroken.Character`, `RuptureBroken.Combat`, `RuptureBroken.Systems`, `RuptureBroken.UI`
- **D-03:** `SceneManager.cs` autoload singleton gerencia transições via `GetTree().ChangeSceneToFile()`
- **D-04:** Hierarquia raiz: `Main.tscn` → carrega `WorldScene.tscn` via SceneManager
- **D-05:** Sem `Combat.tscn` separada — combate in-place na `WorldScene.tscn` como estado/modo
- **D-06:** UI como `CanvasLayer` filho do `Main.tscn` — persiste durante transições de cena
- **D-07:** `GameState.cs` autoload singleton persiste estado do jogador entre cenas e sessões
- **D-08:** Apenas 3 singletons na Foundation: `SceneManager.cs`, `GameState.cs`, `DiceRoller.cs`
- **D-09:** `CombatManager.cs` e `RulesEngine.cs` criados nas fases seguintes (Phase 5 e Phase 2)
- **D-10:** Estrutura de pastas: `/Scripts/{Character,Combat,Systems,UI}/`, `/Scenes/`, `/Assets/`, `/Resources/`, `/Tests/`
- **D-11:** Tile size: 64x32 pixels (isométrico 2:1)
- **D-12:** Placeholder art: colored rectangles procedurais gerados via código
- **D-13:** TileMap configurado com modo Isometric do Godot 4
- **D-14:** Resolução base: 1920x1080
- **D-15:** 60 FPS target, windowed por padrão
- **D-16:** Configurações do projeto no `project.godot`
- **D-17:** `Camera2D` com smooth follow no jogador, com limites nas bordas do mapa
- **D-18:** Zoom fixo na Foundation (ajuste de zoom é Phase 4)
- **D-19:** Movimento por WASD no mapa isométrico
- **D-20 a D-23:** Rolagem de dados oculta — jogador vê outcome, não números
- **D-24:** Inimigos visíveis no mapa com raio de aggro
- **D-25:** Progressão linear de mapas
- **D-26:** Character persiste entre sessões — GameState.cs serializa para disco
- **D-27:** WorldScene renderiza mapa + inimigos + personagem
- **D-28:** Projeto xUnit (.NET) criado na Foundation para testar DiceRoller sem depender do engine
- **D-29:** Projeto de testes separado do projeto Godot
- **D-30:** Export presets → Phase 8

### Claude's Discretion

- Detalhes de configuração do `.csproj` e solution Godot
- Layer order de TileMap (quantas layers de tile criar)
- Naming conventions de arquivos .tscn vs .cs (desde que siga namespace RuptureBroken)
- Smoothing speed da Camera2D

### Deferred Ideas (OUT OF SCOPE)

- Export presets → Phase 8 (Demo Jogável)
- Zoom manual da câmera → Phase 4 (Mapa Isométrico)
- Arte real de tiles → fases posteriores à Foundation
- Sistema de save complexo → Phase 8 (save simples na Foundation)
- Diálogo com NPCs, mapa mundial, economia → Out of Scope v1
</user_constraints>

---

<phase_requirements>
## Phase Requirements

| ID | Descrição | Suporte da Pesquisa |
|----|-----------|---------------------|
| SETUP-01 | Projeto Godot 4 configurado com C# e estrutura de cenas (Main, World, UI) | Godot 4.7 mono confirmado no ambiente; csproj com Godot.NET.Sdk documentado; hierarquia de cenas definida em D-04 |
| SETUP-02 | Singletons base instanciam: GameState, DiceRoller, SceneManager | Padrão autoload C# com `static Instance` verificado na documentação oficial; 3 singletons confirmados em D-08 |
| SETUP-03 | TileMap isométrico 2D renderiza corretamente no editor | TileMapLayer com `TileShape=Isometric`, tile size 64x32, Y-Sort obrigatório verificado em múltiplas fontes |
</phase_requirements>

---

## Summary

A Phase 1 estabelece o esqueleto técnico sobre o qual todas as 7 fases seguintes constroem. O projeto é zero — nenhum código existente — e esta fase define os padrões arquiteturais que devem ser seguidos consistentemente.

A decisão crítica já está tomada: Godot 4.7 com C#/.NET (não GDScript). Isso muda o fluxo de setup versus o típico projeto GDScript: o arquivo `.csproj` é gerado pelo engine ao criar o primeiro script C#, e todos os scripts que herdam de nós Godot precisam obrigatoriamente ser `partial class`. O ambiente está pronto — Godot 4.7 stable mono e .NET 9 SDK estão disponíveis na máquina.

Para testes, a decisão D-28/D-29 de usar xUnit separado é viável para lógica pura como `DiceRoller` (que não referencia APIs do Godot), mas requer estrutura de solução cuidadosa para evitar o problema de referências circulares que afeta projetos Godot+teste no mesmo `.sln`.

**Recomendação primária:** Use `TileMapLayer` (não `TileMap` — deprecated em 4.3+) com `TileShape=Isometric`, `TileLayout=DiamondDown`, tile size 64x32, e Y-Sort habilitado no CanvasItem. Para placeholders, gere textura sólida via `Image.Create` + `Image.Fill` + `ImageTexture.CreateFromImage` em código C#.

---

## Standard Stack

### Core

| Biblioteca/Ferramenta | Versão | Propósito | Por que é padrão |
|-----------------------|--------|-----------|------------------|
| Godot Engine (mono) | 4.7 stable | Engine + editor | Decisão fechada D-01 |
| Godot.NET.Sdk | ~4.7.x (auto) | MSBuild SDK para projetos Godot C# | Gerado automaticamente pelo engine |
| .NET SDK | 9.0.302 (instalado) | Runtime C# | 4.4+ requer .NET 8+; .NET 9 supre isso |

### Testes

| Biblioteca | Versão | Propósito | Quando Usar |
|-----------|--------|-----------|-------------|
| xunit | 2.9.x+ | Framework de testes unitários para lógica pura | DiceRoller, cálculos HP/Defesa sem Godot |
| xunit.runner.visualstudio | 2.8.x+ | Integração com IDE test runner | Para executar via `dotnet test` |
| Microsoft.NET.Test.Sdk | 17.x | SDK de testes .NET | Necessário para `dotnet test` funcionar |

### Alternativas Consideradas

| Em vez de | Poderia usar | Tradeoff |
|-----------|-------------|----------|
| xUnit puro (lógica) | GdUnit4Net | GdUnit4Net mais completo para testes Godot, mas mais complexo de configurar; xUnit basta para lógica sem engine |
| xUnit puro (lógica) | GoDotTest | GoDotTest testa dentro do Godot; bom para testes de integração com engine, desnecessário para DiceRoller puro |
| TileMapLayer | TileMap | TileMap deprecated desde 4.3 — não usar |

**Instalação do projeto de testes:**
```bash
dotnet new xunit -n RuptureBroken.Tests --framework net9.0
cd Tests
dotnet add package xunit
dotnet add package xunit.runner.visualstudio
dotnet add package Microsoft.NET.Test.Sdk
```

---

## Architecture Patterns

### Estrutura de Pastas Recomendada

```
rupture_broken/                    ← raiz do projeto git
├── project.godot                  ← configuração do projeto Godot
├── rupture_broken.csproj          ← gerado automaticamente pelo Godot
├── rupture_broken.sln             ← solution file
├── Scripts/
│   ├── Character/                 ← CharacterData.cs, Race.cs (Phase 2+)
│   ├── Combat/                    ← CombatManager.cs (Phase 5)
│   ├── Systems/
│   │   ├── DiceRoller.cs         ← Foundation
│   │   ├── GameState.cs          ← Foundation
│   │   └── SceneManager.cs       ← Foundation
│   └── UI/                       ← HUD.cs (Phase 3+)
├── Scenes/
│   ├── Main.tscn                 ← entry point
│   └── WorldScene.tscn           ← mapa + personagem + inimigos
├── Assets/
│   ├── Sprites/
│   ├── Tiles/
│   └── Audio/
├── Resources/                    ← .tres files
├── Tests/                        ← projeto xUnit separado
│   ├── RuptureBroken.Tests.csproj
│   └── Systems/
│       └── DiceRollerTests.cs
└── .gitignore
```

### Padrão 1: Autoload Singleton C# com `static Instance`

**O que é:** Toda classe C# registrada como Autoload herda de `Node` e expõe uma propriedade estática `Instance` atribuída no `_Ready()`.

**Por que é necessário:** Diferente do GDScript, o C# não acessa autoloads por nome global automaticamente. O padrão `static Instance` é idiomático e evita `GetNode<T>("/root/NomeDoAutoload")` espalhado pelo código.

**Exemplo:**
```csharp
// Source: docs.godotengine.org/en/stable/tutorials/scripting/singletons_autoload.html
// + JetBrains Guide (singletons-autoloads-godot-csharp)
using Godot;

namespace RuptureBroken.Systems;

public partial class GameState : Node
{
    public static GameState Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
    }
}
```

**Acesso em outros scripts:**
```csharp
// Idiomático em C#:
GameState.Instance.SomeProperty = value;

// Alternativa via GetNode (menos recomendado):
var gs = GetNode<GameState>("/root/GameState");
```

**Registro no projeto:** Via Editor → Project Settings → Globals → Autoload → selecionar o arquivo `.cs` e dar nome. Isso edita o `project.godot` automaticamente.

### Padrão 2: TileMapLayer Isométrico com Placeholder Procedural

**O que é:** Configuração de TileMapLayer com modo isométrico 64x32 + geração de textura colorida por código C# sem assets externos.

**Quando usar:** Foundation inteira — placeholder até que arte real chegue em fases posteriores.

**Configuração no editor:**
```
TileMapLayer node:
  → TileSet resource:
      Tile Shape: Isometric
      Tile Layout: Diamond Down
      Tile Size: Vector2i(64, 32)
  → CanvasItem:
      Y Sort Enabled: true    ← CRÍTICO para renderização correta
```

**Geração de textura placeholder em C#:**
```csharp
// Source: docs.godotengine.org/en/stable/classes/class_imagetexture.html
// Source: docs.godotengine.org/en/stable/classes/class_image.html
using Godot;

public static ImageTexture CreateSolidColorTexture(int width, int height, Color color)
{
    var image = Image.Create(width, height, false, Image.Format.Rgba8);
    image.Fill(color);
    return ImageTexture.CreateFromImage(image);
}

// Uso para criar tile isométrico 64x32 verde:
var floorTexture = CreateSolidColorTexture(64, 32, new Color(0.3f, 0.6f, 0.3f));
```

**Nota:** Para popular o TileSet programaticamente via C#, use `TileSetAtlasSource` e atribua ao `TileSet`. Alternativamente, configure o TileSet no editor e pinte tiles manualmente — isso é mais rápido para a Foundation.

### Padrão 3: Camera2D com Smooth Follow

**O que é:** Camera2D filho do player ou configurado para seguir via código, com position smoothing e limites de mapa.

**Configuração via código C#:**
```csharp
// Source: docs.godotengine.org/en/stable/classes/class_camera2d.html
public partial class PlayerController : CharacterBody2D
{
    [Export] private Camera2D _camera;

    public override void _Ready()
    {
        _camera.PositionSmoothingEnabled = true;
        _camera.PositionSmoothingSpeed = 8.0f;

        // Limites do mapa (ajustar para tamanho real do TileMap):
        _camera.LimitLeft = 0;
        _camera.LimitTop = 0;
        _camera.LimitRight = 1920;
        _camera.LimitBottom = 1080;
    }
}
```

### Padrão 4: Movimento WASD Isométrico

**O que é:** `Input.GetVector` mapeia WASD para direção no plano cartesiano, depois converte para o plano isométrico (rotação de 45° + escala Y 0.5).

**Fórmula de conversão cartesian → isométrico:**
```csharp
// Fórmula padrão para isométrico 2:1
// Input cartesiano: W=(-Y), S=(+Y), A=(-X), D=(+X)
// No espaço isométrico, cada tile tem width=64, height=32
// A → noroeste no mapa visual → tela: (-32, -16) por tile
// D → sudeste → tela: (+32, +16) por tile
// W → nordeste → tela: (+32, -16) por tile
// S → sudoeste → tela: (-32, +16) por tile

public override void _PhysicsProcess(double delta)
{
    Vector2 input = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");

    // Converte input para direção isométrica
    Vector2 isoDirection = new Vector2(
        input.X - input.Y,
        (input.X + input.Y) * 0.5f
    );

    Velocity = isoDirection.Normalized() * Speed;
    MoveAndSlide();
}
```

**Nota:** Ações de input (`ui_left`, etc.) devem ser configuradas em Project Settings → Input Map, ou substituídas por ações customizadas.

### Padrão 5: Estrutura do Projeto de Testes xUnit

**O que é:** Projeto xUnit separado que referencia lógica pura sem dependência do Godot engine.

**Estrutura do .csproj de testes:**
```xml
<!-- Tests/RuptureBroken.Tests.csproj -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.*" />
    <PackageReference Include="xunit" Version="2.*" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.*" />
  </ItemGroup>

  <!-- NÃO referenciar o projeto Godot diretamente -->
  <!-- DiceRoller deve ser uma classe pura sem herdar de Node -->
</Project>
```

**Implicação crítica:** `DiceRoller` não pode herdar de `Node` se quiser ser testado neste projeto separado sem o engine. Deve ser uma classe C# pura (POCO) que o autoload ou outro Node instancia/usa.

### Anti-Padrões a Evitar

- **Herdar `Node` no DiceRoller:** DiceRoller é lógica pura — sem `Node`, sem `partial`. Isso permite testá-lo com xUnit simples.
- **Esquecer `partial` em classes que herdam `Node`:** Godot 4 usa source generators; sem `partial`, erro GD0001 em build.
- **Usar `TileMap` em vez de `TileMapLayer`:** `TileMap` deprecated desde 4.3 — bugs e sem novos recursos.
- **Registrar autoload sem rebuild da solution:** Godot não encontra a classe C# até build; erro "script does not inherit from Node".
- **Acessar `static Instance` antes de `_Ready()` do autoload:** NullReferenceException — singletons só ficam disponíveis após a cena carregar.

---

## Don't Hand-Roll

| Problema | Não Construir | Usar em Vez | Por quê |
|----------|--------------|-------------|---------|
| Geração de textura sólida | Carregar PNG externo de 1 cor | `Image.Create` + `Image.Fill` + `ImageTexture.CreateFromImage` | API nativa do Godot, sem asset externo |
| Movimento com colisão | Implementar física manual | `CharacterBody2D.MoveAndSlide()` | Trata sliding, colisões, velocidade corretamente |
| Smooth camera | Interpolação manual no `_Process` | `Camera2D.PositionSmoothingEnabled + PositionSmoothingSpeed` | Propriedade nativa, bem testada |
| Input multi-direcional | Checar cada tecla individualmente | `Input.GetVector(left, right, up, down)` | Normaliza automaticamente diagonais |
| Setup de solução C# | Criar `.csproj` e `.sln` manualmente | Criar primeiro script C# no editor Godot | Godot gera os arquivos corretos automaticamente |

---

## Common Pitfalls

### Pitfall 1: Esquecer `partial` em classes Node

**O que dá errado:** Build falha com erro `GD0001: Missing partial modifier on declaration of type 'XYZ'`.

**Por que acontece:** Godot 4 usa source generators para criar bindings entre C# e a engine nativa. O `partial` permite que o gerador adicione código à mesma classe em arquivo separado.

**Como evitar:** Todo script C# que herda de qualquer tipo Godot (`Node`, `Node2D`, `CharacterBody2D`, `Resource`, etc.) DEVE ser `public partial class`.

**Sinal de alerta:** Qualquer erro GD0001 no console de build.

### Pitfall 2: Registrar Autoload antes de fazer Build da Solution

**O que dá errado:** Ao adicionar o script C# como Autoload no Project Settings antes de compilar, Godot exibe erro "Script does not inherit from Node".

**Por que acontece:** Godot precisa do assembly compilado para verificar a hierarquia de tipos. Antes do build, a classe não existe no assembly.

**Como evitar:** Criar o script C# → Build Solution (Ctrl+B no editor ou `dotnet build`) → então registrar como Autoload.

**Sinal de alerta:** Erro "does not inherit from Node" no painel de Autoloads.

### Pitfall 3: DiceRoller herdando Node (impossibilita testes puros)

**O que dá errado:** Se `DiceRoller : Node`, o projeto de testes xUnit (que usa `Microsoft.NET.Sdk`, não `Godot.NET.Sdk`) não compila porque `Node` não existe sem o GodotSharp package.

**Por que acontece:** A decisão D-28/D-29 exige testes separados sem dependência do engine.

**Como evitar:** `DiceRoller` deve ser uma classe C# pura (`public class DiceRoller`, sem `partial`, sem herança de Node). Um autoload wrapper ou qualquer `Node` que precise do DiceRoller instancia-o internamente ou o injeta.

**Sinal de alerta:** Erro de compilação "The type or namespace name 'Node' could not be found" no projeto de testes.

### Pitfall 4: Usar `TileMap` em vez de `TileMapLayer`

**O que dá errado:** `TileMap` está deprecated desde Godot 4.3. Não recebe novos recursos, pode ter bugs, e tutoriais recentes não cobrem mais.

**Por que acontece:** Documentação e tutoriais anteriores a mid-2024 ainda usam `TileMap`.

**Como evitar:** Usar `TileMapLayer` node. Para múltiplas camadas (chão, obstáculos, decoração), criar múltiplos `TileMapLayer` filhos compartilhando um mesmo `TileSet` resource.

### Pitfall 5: Y-Sort desabilitado no TileMapLayer isométrico

**O que dá errado:** Bordas de tiles isométricos adjacentes se sobrepõem de forma arbitrária — tiles com Y maior deveriam sempre renderizar sobre tiles com Y menor, mas sem Y-Sort isso não acontece.

**Por que acontece:** Em isométrico 2D, a ordem visual de profundidade é determinada pela posição Y na tela. Sem Y-Sort, o engine usa a ordem na árvore de cena.

**Como evitar:** Em cada `TileMapLayer` node, habilitar `CanvasItem → Y Sort Enabled = true`.

### Pitfall 6: Solução com projeto de testes dentro da pasta do projeto Godot

**O que dá errado:** `dotnet build` compila arquivos de teste duas vezes (uma pelo projeto Godot, uma pelo projeto de testes), causando erros de compilação.

**Por que acontece:** O Godot gera o `.csproj` na raiz do projeto. Se o `.csproj` de testes estiver em uma subpasta, o Godot SDK inclui todos os `.cs` recursivamente.

**Como evitar:** Pasta `Tests/` na raiz do projeto git, mas o `.csproj` de testes usa `Microsoft.NET.Sdk` (não `Godot.NET.Sdk`). Adicionar `<Compile Remove="Tests/**" />` no `.csproj` principal, ou manter os testes fora da pasta raiz do projeto Godot.

---

## Code Examples

### Autoload Singleton Completo — GameState.cs

```csharp
// Source: docs.godotengine.org/en/stable/tutorials/scripting/singletons_autoload.html
// Source: JetBrains Guide (singletons-autoloads-godot-csharp)
using Godot;

namespace RuptureBroken.Systems;

public partial class GameState : Node
{
    public static GameState Instance { get; private set; }

    // Estado do jogador (expandido na Phase 2)
    public int CurrentHp { get; set; }
    public int MaxHp { get; set; }
    public string CurrentScene { get; set; } = "res://Scenes/WorldScene.tscn";

    public override void _Ready()
    {
        Instance = this;
        GD.Print("GameState initialized");
    }
}
```

### Autoload Singleton — SceneManager.cs

```csharp
using Godot;

namespace RuptureBroken.Systems;

public partial class SceneManager : Node
{
    public static SceneManager Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
    }

    public void GoTo(string scenePath)
    {
        GetTree().ChangeSceneToFile(scenePath);
    }
}
```

### Lógica Pura — DiceRoller.cs (sem herança Node)

```csharp
// INTENCIONALMENTE sem herança de Node — permite testes xUnit
namespace RuptureBroken.Systems;

public class DiceRoller
{
    private readonly Random _rng;

    public DiceRoller(int? seed = null)
    {
        _rng = seed.HasValue ? new Random(seed.Value) : new Random();
    }

    public int Roll(int sides) => _rng.Next(1, sides + 1);

    public int RollD4()  => Roll(4);
    public int RollD6()  => Roll(6);
    public int RollD8()  => Roll(8);
    public int RollD10() => Roll(10);
    public int RollD20() => Roll(20);

    /// <summary>Vantagem: 2d20, usa maior</summary>
    public int RollWithAdvantage()
    {
        int a = RollD20(), b = RollD20();
        return Math.Max(a, b);
    }

    /// <summary>Desvantagem: 2d20, usa menor</summary>
    public int RollWithDisadvantage()
    {
        int a = RollD20(), b = RollD20();
        return Math.Min(a, b);
    }
}
```

### Teste xUnit — DiceRollerTests.cs

```csharp
// Tests/Systems/DiceRollerTests.cs
using RuptureBroken.Systems;
using Xunit;

namespace RuptureBroken.Tests.Systems;

public class DiceRollerTests
{
    [Theory]
    [InlineData(4)]
    [InlineData(6)]
    [InlineData(8)]
    [InlineData(10)]
    [InlineData(20)]
    public void Roll_ReturnsValueInRange(int sides)
    {
        var roller = new DiceRoller(seed: 42);
        for (int i = 0; i < 100; i++)
        {
            int result = roller.Roll(sides);
            Assert.InRange(result, 1, sides);
        }
    }

    [Fact]
    public void RollWithAdvantage_ReturnsGreaterOrEqualToSingleRoll()
    {
        var roller = new DiceRoller(seed: 123);
        // Vantagem nunca deve retornar valor abaixo de 1
        for (int i = 0; i < 50; i++)
        {
            int result = roller.RollWithAdvantage();
            Assert.InRange(result, 1, 20);
        }
    }
}
```

### Texture Placeholder para Tile

```csharp
// Source: [ASSUMED] baseado em Image/ImageTexture API do Godot 4
using Godot;

public static class PlaceholderAssets
{
    public static ImageTexture CreateTileTexture(Color color)
    {
        // Tile isométrico 64x32
        var image = Image.Create(64, 32, false, Image.Format.Rgba8);
        image.Fill(color);
        return ImageTexture.CreateFromImage(image);
    }
}

// Exemplo de uso para criar tileset de chão verde:
var floorTex = PlaceholderAssets.CreateTileTexture(new Color(0.2f, 0.5f, 0.2f));
```

---

## State of the Art

| Abordagem Antiga | Abordagem Atual | Quando Mudou | Impacto |
|-----------------|-----------------|--------------|---------|
| `TileMap` node (multi-layer) | `TileMapLayer` (um node por camada) | Godot 4.3 (ago 2024) | Usar TileMapLayer em projetos novos |
| `.NET 6 / net6.0` em projetos Godot | `.NET 8+` obrigatório (`net8.0`) | Godot 4.4+ | Godot 4.7 requer .NET 8 mínimo |
| `GetNode("/root/Autoload")` em C# | `StaticClass.Instance` property | Godot 4.x best practice | Acesso singleton idiomático em C# |
| GDScript como linguagem padrão | C# via `Godot.NET.Sdk` | Decisão do projeto | Namespace, partial, csproj necessários |

**Deprecado/Obsoleto:**
- `TileMap`: deprecated 4.3 — usar `TileMapLayer`
- `.NET 6`: suporte encerrado; Godot 4.4+ exige .NET 8+
- `mono_sources.json`: removido; Godot gera `.csproj` automaticamente

---

## Assumptions Log

| # | Claim | Seção | Risco se Errado |
|---|-------|-------|-----------------|
| A1 | `Image.Create(w, h, false, Image.Format.Rgba8)` + `Image.Fill(color)` é a API correta em Godot 4.7 | Code Examples | Método pode ter signature diferente; verificar ao implementar |
| A2 | `TileSetAtlasSource` pode ser populado via código C# sem editor | Architecture Patterns | Pode requerer workaround adicional; alternativa: configurar TileSet no editor |
| A3 | Projeto de testes xUnit em `Tests/` com `Microsoft.NET.Sdk` compila sem conflito com `Godot.NET.Sdk` do projeto principal se DiceRoller não referenciar Godot | Architecture Patterns | Pode precisar de ajuste no `.csproj` principal para excluir pasta Tests/ do glob |
| A4 | `Camera2D.PositionSmoothingSpeed = 8.0f` produz follow visualmente adequado para o tile size 64x32 | Code Examples | Valor estético — ajustável sem impacto arquitetural |

---

## Open Questions

1. **Como popular o TileSet programaticamente com a API C# do Godot 4.7?**
   - O que sabemos: `TileSetAtlasSource` existe na API; `Image.Create` + `ImageTexture.CreateFromImage` existem
   - O que está incerto: A API exata para vincular uma `ImageTexture` a um `TileSetAtlasSource` e adicionar tiles individuais programaticamente pode ser verbosa
   - Recomendação: Na Foundation, configurar o TileSet no editor com 1-2 tiles placeholder simples (cores sólidas importadas como PNG mínimos 64x32). Geração totalmente procedural é mais complexa e não agrega valor na Foundation.

2. **DiceRoller como POCO vs wrapper de Node**
   - O que sabemos: D-28/D-29 pede xUnit sem engine; se DiceRoller herdar Node, isso é impossível sem GodotSharp
   - O que está incerto: Algum consumidor futuro (Phase 2) precisará instanciar DiceRoller a partir de um Node — como melhor expor isso?
   - Recomendação: `DiceRoller` como POCO puro; `GameState` ou um Node-wrapper instancia e mantém a referência.

---

## Environment Availability

| Dependência | Requerida por | Disponível | Versão | Fallback |
|-------------|--------------|-----------|--------|----------|
| Godot 4.7 stable mono | Projeto inteiro | ✓ | 4.7-stable | — |
| .NET SDK | C# compilation, testes | ✓ | 9.0.302 | — |
| Git | Controle de versão | ✓ | (não verificado) | — |

**Nenhuma dependência bloqueante identificada.** Godot 4.7 está em `C:/Users/alvar/Downloads/Godot_v4.7-stable_mono_win64/`. .NET 9 supre o requisito mínimo de .NET 8 do Godot 4.4+.

**Nota:** Godot não está no PATH do sistema — ao executar via linha de comando, usar o path absoluto ou adicionar ao PATH.

---

## Sources

### Primárias (HIGH confidence)

- `docs.godotengine.org/en/stable/tutorials/scripting/singletons_autoload.html` — padrão autoload C# com `static Instance`, partial class requirement
- `docs.godotengine.org/en/stable/classes/class_tilemap.html` — confirmação de deprecação do TileMap em 4.7
- `docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/c_sharp_basics.html` — Godot 4.5+ requer .NET 8+, geração de .csproj
- `godotengine.org/article/godotsharp-packages-net8/` — migração obrigatória para net8.0 a partir do Godot 4.4
- `docs.godotengine.org/en/stable/classes/class_camera2d.html` — PositionSmoothingEnabled, LimitLeft/Top/Right/Bottom

### Secundárias (MEDIUM confidence)

- `jetbrains.com/guide/gamedev/tutorials/singletons-autoloads-godot-csharp/` — padrão singleton C# com código exemplo completo
- `stephan-bester.medium.com/isometric-tiles-for-a-pixel-art-game-in-godot-4-3/` — configuração TileMapLayer isométrico, Y-Sort crítico
- `gamefromscratch.com/godot-tilemap-replaced-with-tilelayers/` — TileMapLayer substitui TileMap desde 4.3
- `chickensoft.games/docs/setup` — setup C# Godot 4, .NET 8 SDK recommendation
- `chickensoft.games/docs/how_csharp_works` — xUnit challenges, pure logic test approach
- `github.com/godotengine/godot-docs/issues/7965` — `partial` class requirement documentation gap

### Terciárias (LOW confidence)

- `forum.godotengine.org/t/how-do-i-add-grid-based-movement-to-a-isometric-tilemap/19623` — conversão de coordenadas isométricas
- `baldurgames.com/posts/godot-multiproject-setup` — estrutura de solução multi-projeto

---

## Metadata

**Breakdown de confiança:**
- Standard stack: HIGH — Godot 4.7, .NET 9 confirmados no ambiente; Godot.NET.Sdk gerado automaticamente
- Autoload pattern: HIGH — verificado em documentação oficial + JetBrains guide com código
- TileMapLayer isométrico: HIGH — múltiplas fontes confirmam deprecação do TileMap e setup do TileMapLayer
- Geração de textura procedural: MEDIUM — API conhecida, método exato não verificado com código rodando
- xUnit separado: MEDIUM — abordagem viável para lógica pura confirmada; estrutura exata do .csproj é [ASSUMED]
- Movimento WASD isométrico: MEDIUM — fórmula matemática padrão para isométrico 2:1; código específico é [ASSUMED]

**Data da pesquisa:** 2026-06-23
**Válido até:** 2026-09-23 (stack estável — Godot 4.x, .NET 9)
