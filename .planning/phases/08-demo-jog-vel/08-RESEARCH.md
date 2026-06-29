# Phase 8: Demo Jogável — Research

**Researched:** 2026-06-29
**Domain:** Integration, UX polish, asset pipeline, save system multi-slot, audio, Godot export
**Confidence:** HIGH

---

<user_constraints>
## User Constraints (from CONTEXT.md)

### Locked Decisions

**Arte e Visual**
- D-01: Assets free/open source para todo o visual (Kenney, OpenGameArt, itch.io RPG isométrico).
- D-02: Sprites reais obrigatórios para 4 elementos: player (diferenciado por raça), inimigos (diferenciados por tier), tiles WorldScene (piso + obstáculos), tiles CombatScene arena.
- D-03: Sprites por raça não precisam ser únicos — 1 sprite genérico de herói aceitável; diferenciação por cor de tint é válida.

**UX — Tela "Como Jogar"**
- D-04: Tela aparece automaticamente na 1ª execução (antes do MainMenu). Flag `GameState.FirstLaunch` (bool, arquivo separado).
- D-05: Conteúdo: controles (WASD, click combate, E interagir, botões HUD) + regras básicas Guri (d20 vs Defesa, crítico 20, falha 1).
- D-06: Botão "Fechar" retorna ao MainMenu. Botão "Jogar" no MainMenu relança manualmente.

**Conteúdo do Mapa**
- D-07: Progressão: 2-3 Fracos (área inicial) → 1-2 Médios (central) → 1 Forte (antes do chefe) → 1 Chefe (final). Total ~7 EnemyControllers.
- D-08: Inimigos derrotados entram em `GameState.DefeatedEnemyIds` e não respawnam.
- D-09: Tela "DEMO COMPLETA" ao derrotar o Chefe: mensagem + menção ao RPG dos Guri + botão "Voltar ao Menu".
- D-10: Game Over (HP ≤ 0): popup "GAME OVER" + botão "Menu Principal". GameState NÃO resetado automaticamente — jogador escolhe "Continuar" (carrega save) ou "Nova Partida" (aviso de sobrescrita).

**Descanso Longo no Mapa**
- D-11: Objeto "acampamento" (fogueira) no WorldScene. Tecla E quando adjacente ativa `RulesEngine.RestLong()`. Já implementado em `CombatState.RestoreLongRest()`.
- D-12: Interação E via `Area2D` (mesmo padrão aggro). Prompt visual "E — Descansar" na zona.

**Sistema de Save — 3 Slots**
- D-13: 3 slots, arquivo separado por slot (`save_slot_1.json`, `save_slot_2.json`, `save_slot_3.json`).
- D-14: Slot exibe: "Nome — Raça Classe". Vazio exibe "--- Vazio ---".
- D-15: Save por slot: CharacterData completo, HP atual, DefeatedEnemyIds, posição do player.
- D-16: "Nova Partida" → selecionar slot → se vazio vai para CharacterCreation; se tem save, popup "Sobrescrever? Sim/Não".
- D-17: "Continuar" → selecionar slot → se tem save carrega e vai para WorldScene; se vazio, desabilitado ou aviso.

**MainMenu**
- D-18: Botões: "Nova Partida", "Continuar" (ativo se ≥1 save), "Como Jogar", "Sair".
- D-19: `GameState.CurrentSlot` (int 1-3) rastreia slot ativo da sessão.

**Áudio**
- D-20: SFX via assets free (Kenney SFX, freesound.org CC0): ataque, hit, miss, cura, morte inimigo. Sem música.
- D-21: `AudioManager` autoload para centralizar SFX. Claude decide pool.

**Export Build Windows**
- D-22: Build Windows standalone self-contained com .NET embutido. Player não instala .NET 8 Runtime.
- D-23: Requer: export templates instalados, `.export_presets.cfg` configurado.

### Claude's Discretion

- Arquitetura interna do `SaveManager` (static class, autoload, ou Service em `GameState`)
- Formato JSON dos arquivos de save por slot
- Estrutura da tela de seleção de slot (cards, lista, ou botões simples)
- Pool de AudioStreamPlayer (quantos players simultâneos, retrigger policy)
- Posicionamento exato dos inimigos no WorldScene (desde que siga progressão D-07)
- Timing e animação da tela "DEMO COMPLETA"

### Deferred Ideas (OUT OF SCOPE)

- Trilha sonora (música de exploração e combate)
- Sprites únicos por raça com arte original
- Progressão de nível (level-up)
- Export para Linux/Mac/Web
- Habilidades especiais do Chefe
- Sistema de descanso curto no mapa
</user_constraints>

---

<phase_requirements>
## Phase Requirements

| ID | Description | Research Support |
|----|-------------|-----------------|
| SETUP-01 | Projeto Godot 4 configurado com estrutura de cenas | Já implementado — verificar que todas as cenas integradas funcionam |
| SETUP-02 | Singletons base instanciam: GameState, DiceRoller, RulesEngine | Já funcionam — adicionar AudioManager e expandir GameState |
| SETUP-03 | TileMap isométrico renderiza corretamente em build | Sprites reais substituem placeholders — pipeline de import documentado |
| CHAR-01 | Jogador escolhe raça com poder racial | Já implementado — verificar integração no fluxo completo |
| CHAR-02 | Jogador escolhe classe com habilidade | Já implementado |
| CHAR-03 | Distribuição de 5 pontos entre 5 atributos | Já implementado |
| CHAR-04 | HP = 10 + Vigor; Defesa base = 10; 2 perícias | Já implementado |
| DICE-01 | Rolagem d4–d20 com resultado correto | 147 testes passando — sem mudança |
| DICE-02 | Vantagem/Desvantagem implementadas | 147 testes passando — sem mudança |
| MAP-01 | Movimento isométrico WASD com câmera | Já implementado — sprites reais nos tiles |
| MAP-02 | Colisão + zona de trigger para combate | Já implementado — acampamento usa mesmo padrão Area2D |
| COMBAT-01 | Iniciativa + turnos + movimento grid | Já implementado — multi-inimigo desde Phase 7 |
| COMBAT-02 | Ataque 1d20 + crítico/falha | Já implementado |
| CLASS-01 | Guerreiro — Golpe Poderoso | Já implementado |
| CLASS-02 | Ladino — Ataque Oportunista | Já implementado |
| CLASS-03 | Mago — Magia Arcana | Já implementado |
| CLASS-04 | Clérigo — Cura Sagrada | Já implementado |
| RACE-01 | Humano — Determinação Humana | Já implementado |
| RACE-02 | Elfo — Reflexo Élfico | Já implementado |
| RACE-03 | Anão — Corpo de Pedra | Já implementado |
| RACE-04 | Orc — Fúria Orc | Já implementado |
| ENEMY-01 | 4 tiers com stats Guri | Já implementado |
| ENEMY-02 | AI básica: mover + atacar + morrer | Já implementado |
| REST-01 | Descanso longo recupera HP + reseta habilidades | `RulesEngine.RestLong()` implementado — acampamento no mapa é a entrega desta fase |
</phase_requirements>

---

## Summary

A Phase 8 é fundamentalmente uma fase de **integração e polish**, não de nova lógica central. A maior parte dos requisitos listados (CHAR-01 a RACE-04, DICE-01/02, COMBAT-01/02, ENEMY-01/02) já estão implementados e passando em 147 testes xUnit. O que esta fase constrói de novo são: o sistema de 3 slots de save com JSON, o MainMenu expandido com seleção de slots, a tela "Como Jogar", o objeto acampamento com interação E, a progressão de 7 inimigos no WorldScene, a tela "DEMO COMPLETA", o AudioManager com SFX, sprites reais substituindo placeholders, e o export Windows standalone.

O maior risco técnico é o **sistema de save multi-slot**: o `GameState` atual salva apenas `user://character.tres` (CharacterResource do Godot) sem HP atual nem DefeatedEnemyIds. A migração para JSON com 3 slots requer expandir o contrato de dados e migrar o sistema de carregamento do MainMenu. O segundo maior risco é o **export Windows C# self-contained**: os export templates do Godot 4.7 não estão instalados (diretório vazio verificado), e o pipeline de export requer instalação explícita do Godot editor completo para download dos templates.

**Recomendação primária:** Estruturar os planos na ordem — (1) infraestrutura de save multi-slot + GameState expandido, (2) MainMenu + telas de fluxo, (3) WorldScene com 7 inimigos + acampamento, (4) sprites reais, (5) AudioManager + SFX, (6) export pipeline. Isso garante que a integração de dados está estável antes de construir a UI sobre ela.

---

## Standard Stack

### Core (já presente no projeto)

| Biblioteca | Versão | Propósito | Status |
|-----------|--------|-----------|--------|
| Godot 4 C# | 4.7 | Engine principal | Configurado |
| .NET | 9.0.302 | Runtime C# | Instalado e verificado |
| xUnit | 2.x | Testes unitários POCO | 147 testes passando |

### Novos componentes desta fase

| Componente | Abordagem | Propósito |
|-----------|-----------|-----------|
| SaveManager | Static class (Claude's Discretion) | Gerenciar 3 slots JSON |
| AudioManager | Autoload Godot (Node + scene) | Pool de AudioStreamPlayer |
| HowToPlayScreen | Cena Godot (Control) | Tutorial 1ª execução |
| SaveSlotScreen | Cena Godot (Control) | Seleção de slot compartilhada |
| DemoCompletePopup | Panel/AcceptDialog | Tela final vitória |

### Assets Externos

| Pack | Licença | Conteúdo Relevante | Observação |
|-----|---------|-------------------|-----------|
| Kenney Isometric Dungeon Tiles | CC0 | 70+ tiles isométricos + personagem (8 direções, 3 animações) | Verificar tamanho real dos tiles — Kenney isométrico geralmente 128x64px, pode precisar de scale |
| Kenney Isometric Blocks | CC0 | 130 assets blocos isométricos | Para tiles de chão e parede |
| Kenney SFX / Interface Sounds | CC0 | Sons de ataque, hit, miss, UI | Download separado em kenney.nl |
| freesound.org (CC0) | CC0 | SFX de combate | Busca específica por "sword hit", "miss", "death" |

**Aviso de tamanho de tile:** [VERIFIED: WebSearch kenney.nl] Kenney isométrico usa tiles 128x64px nativamente (flat tile = 128×64). O projeto usa 64x32px. Será necessário importar com scale 0.5 no Godot ou usar os tiles 128x64 e ajustar o TileSet. A decisão D-03 (tint por raça) simplifica o problema de sprites de personagem.

---

## Architecture Patterns

### Sistema de Save Multi-Slot

**Abordagem recomendada: `SaveManager` como static class + `GameState` expandido**

O `GameState` já tem `Character`, `Combat`, `DefeatedEnemyIds` e `HasReturnPosition`. A expansão adiciona:
- `CurrentSlot` (int, 1-3) — qual slot está ativo na sessão
- `FirstLaunch` (bool) — flag de primeira execução

O `SaveManager` é static class (não autoload) porque só precisa de I/O de arquivo, não de ciclo de vida de Node.

```csharp
// Formato JSON por slot (inferido da estrutura CharacterData existente)
// Arquivo: user://save_slot_1.json
{
  "character": {
    "name": "Bjorn",
    "race": "Anão",
    "class": "Guerreiro",
    "forca": 2, "agilidade": 0, "intelecto": -1, "presenca": 1, "vigor": 3,
    "skills": ["Atletismo", "Intimidação"],
    "weapon": { "name": "Espada", "damageDie": 8, "defenseBonus": 0 },
    "armor": { "name": "Cota de Malha", "defenseBonus": 2 },
    "shield": null
  },
  "currentHp": 11,
  "defeatedEnemyIds": ["EnemyFraco1", "EnemyFraco2"],
  "playerPosition": { "x": 320.0, "y": 192.0 }
}

// Arquivo separado de primeira execução
// user://first_launch.json  — { "shown": true }
```

**Por que JSON e não CharacterResource.tres:** `CharacterResource` não serializa HP atual, DefeatedEnemyIds nem posição. JSON por slot é mais flexível e legível, suporta todos os campos necessários, e é o padrão para dados de save em jogos (não recursos do editor). [ASSUMED: Godot's `FileAccess.Open` + `Json.Stringify` é API estável em 4.7]

### Area2D para Interação E (Acampamento)

Padrão já estabelecido em `EnemyController.AggroArea2D`. O acampamento usa o mesmo padrão:
- `Area2D` com `CollisionShape2D` circular (raio 40px)
- Signal `body_entered` mostra prompt "E — Descansar"
- Signal `body_exited` oculta prompt
- `_UnhandledInput` verifica `Input.IsActionJustPressed("interact")` e chama `RulesEngine.RestLong()`

**Input action "interact":** Verificado no `project.godot` — não existe ainda. Será necessário adicionar a action "interact" mapeada para tecla E no project.godot.

### AudioManager — Pool Pattern

[CITED: kidscancode.org/godot_recipes/4.x/audio/audio_manager/]

```csharp
// AudioManager.cs — Autoload (Node)
// Pool de 8 AudioStreamPlayer filhos
// play(string path) faz queue
// _Process() drena queue se há player disponível
// finished signal retorna player ao pool

public partial class AudioManager : Node
{
    private const int PoolSize = 8;
    private readonly List<AudioStreamPlayer> _available = new();
    private readonly Queue<string> _queue = new();

    public static AudioManager Instance { get; private set; } = null!;

    public override void _Ready()
    {
        Instance = this;
        for (int i = 0; i < PoolSize; i++)
        {
            var player = new AudioStreamPlayer();
            AddChild(player);
            player.Finished += () => _available.Add(player);
            _available.Add(player);
        }
    }

    public static void Play(string path)
    {
        Instance._queue.Enqueue(path);
    }

    public override void _Process(double delta)
    {
        if (_queue.Count > 0 && _available.Count > 0)
        {
            var player = _available[0];
            _available.RemoveAt(0);
            player.Stream = GD.Load<AudioStream>(_queue.Dequeue());
            player.Play();
        }
    }
}
```

Pool de 8 é suficiente para SFX de combate (ataque + hit/miss de 3 inimigos simultâneos = máx ~6 sons ao mesmo tempo). [ASSUMED: 8 players é suficiente para este escopo]

### SaveSlotScreen — Cena Compartilhada com Modo

```csharp
// SaveSlotScreen.tscn — chamada com modo
public enum SlotMode { NewGame, Continue }

public partial class SaveSlotScreen : Control
{
    [Export] public SlotMode Mode { get; set; }

    // 3 botões de slot: mostra "Nome — Raça Classe" ou "--- Vazio ---"
    // NewGame: slot vazio → CharacterCreation; slot com save → popup "Sobrescrever?"
    // Continue: slot com save → WorldScene; slot vazio → desabilitado
}
```

### Tela "Como Jogar" — Fluxo na 1ª Execução

```csharp
// Em Main.tscn _Ready() — ou no SceneManager na primeira cena
if (!GameState.Instance.FirstLaunchSeen)
{
    SceneManager.Instance.GoTo("res://Scenes/HowToPlay.tscn");
}
else
{
    SceneManager.Instance.GoTo("res://Scenes/MainMenu.tscn");
}
```

A `main_scene` no `project.godot` deve ser um `Bootstrap.tscn` ou lógica no `Main.tscn` existente que verifica `first_launch.json` antes de navegar.

### Progressão de Inimigos no WorldScene

```
WorldScene (mapa expandido ou mesmo layout com 7 EnemyControllers posicionados no editor):
  EnemyFraco1    (área inicial, tile ~(2,2))
  EnemyFraco2    (área inicial, tile ~(3,4))
  EnemyFraco3    (área inicial opcional, tile ~(4,2))
  EnemyMedio1    (área central, tile ~(7,5))
  EnemyMedio2    (área central, tile ~(8,3))
  EnemyForte1    (antes do chefe, tile ~(12,5))
  EnemyChefe1    (final do mapa, tile ~(16,5))  ← ao morrer: DemoCompletePopup
```

O `_enemy` único em `WorldScene.cs` atual será refatorado para `List<EnemyController> _enemies`. O check `DefeatedEnemyIds` já existe e funciona por `_enemy.Name` — funciona com lista.

### Anti-Patterns a Evitar

- **Não usar `.tres` para save por slot:** `CharacterResource` foi projetado para editor, não para saves de jogador. JSON é mais portável.
- **Não reinventar serialização de Vector2:** `GameState.ReturnPlayerPosition` já usa `Vector2`. Para JSON, serializar como `{ x, y }` com `float`. Godot não tem `JsonSerializer` nativo — usar `System.Text.Json` ou concatenar manualmente.
- **Não criar AudioManager como Resource:** Precisa de ciclo de vida Node (filhos AudioStreamPlayer). Deve ser autoload Node, não static class.
- **Não adicionar `FirstLaunch` no save de slot:** A flag deve ficar em arquivo separado `user://first_launch.json` para que resetar um slot não reaparezca o tutorial.

---

## Don't Hand-Roll

| Problema | Não Construir | Usar Em Vez | Por Quê |
|---------|--------------|------------|---------|
| Serialização JSON | Parser manual de string | `System.Text.Json.JsonSerializer` (.NET 9, já disponível) | Escape de caracteres, Unicode, aninhamento — edge cases enormes |
| Pool de áudio | Array de flags manual | Padrão pool com signal `finished` (ver AudioManager acima) | Signal garante retorno automático ao pool mesmo com sons curtos |
| Popup "Como Jogar" com markdown | Render próprio de texto formatado | `RichTextLabel` do Godot com BBCode | Negrito, cores, listas já suportados nativamente |
| Export de build | Script de build manual | Godot Editor UI ou `godot --export-release` CLI | Handles PCK, resources, DLLs .NET, path remapping |

---

## Common Pitfalls

### Pitfall 1: Tile Size Mismatch com Assets Kenney

**O que dá errado:** Kenney isométrico usa tiles 128x64px. O projeto usa 64x32px. Importar diretamente distorce o mapa.

**Por que acontece:** Assets foram criados para resolução padrão Kenney, não para o TileSet do projeto.

**Como evitar:** Duas opções — (A) importar o asset e no Godot configurar scale 0.5 no TileSet source, ou (B) reconfiguramos o TileSet para 128x64 e ajustar câmera/zoom. Opção A é menos disruptiva.

**Sinais de alerta:** Tiles não alinham com o grid isométrico, personagem aparece fora do tile.

### Pitfall 2: `System.Text.Json` + `Vector2` não serializa por padrão

**O que dá errado:** `JsonSerializer.Serialize(new Vector2(x, y))` falha ou produz resultado inesperado porque `Vector2` é struct Godot com propriedades X/Y, não primitivos .NET.

**Por que acontece:** `System.Text.Json` não tem conversor padrão para tipos Godot.

**Como evitar:** Criar DTO simples `record PlayerPosition(float X, float Y)` para serialização. Converter de/para `Vector2` no `SaveManager`.

```csharp
// DTO para serialização de posição
public record SavePosition(float X, float Y)
{
    public Vector2 ToVector2() => new(X, Y);
    public static SavePosition From(Vector2 v) => new(v.X, v.Y);
}
```

### Pitfall 3: Export Templates Godot 4.7 Não Instalados

**O que dá errado:** `godot --export-release "Windows Desktop" game.exe` falha com erro "no export template found".

**Por que acontece:** O diretório `%appdata%\Godot\export_templates\` está vazio (verificado). Templates precisam ser baixados separadamente do site oficial do Godot.

**Como evitar:** Incluir passo explícito no Wave 0 do plano: baixar `Godot_v4.7_stable_export_templates.tpz` de godotengine.org, instalar via Editor > Manage Export Templates > Install from File.

**Sinais de alerta:** Erro "no usable template found" ou "export failed" no terminal.

### Pitfall 4: GameState.DefeatedEnemyIds não persiste entre sessões no sistema atual

**O que dá errado:** Ao fechar e reabrir o jogo, todos os inimigos respawnam porque `DefeatedEnemyIds` vive só em memória.

**Por que acontece:** `GameState.SaveCharacter()` atual só serializa `CharacterResource` (sem `DefeatedEnemyIds`).

**Como evitar:** O novo `SaveManager` DEVE incluir `DefeatedEnemyIds` no JSON do slot. `WorldScene._Ready()` carrega o slot ativo antes de verificar os inimigos.

### Pitfall 5: MainMenu atual usa `ResourceLoader.Exists("user://character.tres")` — incompatível com 3 slots

**O que dá errado:** `MainMenuUI.cs` verifica arquivo único. Com 3 slots, a lógica de "Continuar disponível" muda.

**Por que acontece:** O sistema de save atual é single-file.

**Como evitar:** Refatorar `MainMenuUI` completamente — o botão "Continuar" ficará ativo se qualquer um dos 3 arquivos `save_slot_N.json` existir.

### Pitfall 6: Inimigo Chefe precisa de identificador único para trigger da "DEMO COMPLETA"

**O que dá errado:** O sistema de `DefeatedEnemyIds` usa `_enemy.Name` (node name). Se o Chefe tem o mesmo nome padrão que outros inimigos, o trigger da tela final dispara errado.

**Por que acontece:** Nomes de nós Godot podem colidir se não configurados no editor.

**Como evitar:** O Chefe deve ter `Name = "EnemyChefe"` (único no WorldScene). `CombatScene.OnCombatEnded()` já adiciona `PendingEnemyId` a `DefeatedEnemyIds` — adicionar verificação: `if (GameState.Instance.PendingEnemyId == "EnemyChefe") ShowDemoComplete()`.

### Pitfall 7: AudioManager como autoload exige declaração no project.godot

**O que dá errado:** `AudioManager.Instance` é null em runtime porque o autoload não foi declarado.

**Por que acontece:** Godot requer declaração explícita em `[autoload]` do `project.godot`.

**Como evitar:** Adicionar ao `project.godot`:
```
AudioManager="*res://Scripts/Systems/AudioManager.cs"
```

---

## Runtime State Inventory

Esta fase não é rename/refactor, mas há **estado de save em disco** que precisa de migração:

| Categoria | Estado Encontrado | Ação Necessária |
|-----------|-----------------|-----------------|
| Stored data (save em disco) | `user://character.tres` — formato CharacterResource, single-file | Migração: novo `SaveManager` ignora .tres, usa JSON por slot. Saves existentes de dev perdem compatibilidade — aceitável para demo |
| Stored data (flags) | `first_launch.json` — não existe ainda | Criar na primeira execução |
| Live service config | Nenhum serviço externo | Nenhuma ação |
| OS-registered state | Nenhum task scheduler ou serviço registrado | Nenhuma ação |
| Secrets/env vars | Nenhum | Nenhuma ação |
| Build artifacts | `export_presets.cfg` não existe — precisa ser criado | Criar via Godot Editor e commitar |

**Estado em GameState (memória):** `DefeatedEnemyIds` é `HashSet<string>` — não persistido atualmente. O `SaveManager` deve salvar/carregar junto com o slot.

---

## Code Examples

### SaveManager (Static Class) — Esqueleto

```csharp
// Scripts/Systems/SaveManager.cs
using System.Collections.Generic;
using System.Text.Json;
using Godot;

namespace RuptureBroken.Systems;

public static class SaveManager
{
    private const string SlotPath = "user://save_slot_{0}.json";
    private const string FirstLaunchPath = "user://first_launch.json";

    public record SaveData(
        string CharacterName, string RaceName, string ClassName,
        int Forca, int Agilidade, int Intelecto, int Presenca, int Vigor,
        string[] Skills,
        int CurrentHp,
        string[] DefeatedEnemyIds,
        float PlayerX, float PlayerY
    );

    public static bool SlotExists(int slot) =>
        FileAccess.FileExists(string.Format(SlotPath, slot));

    public static void Save(int slot, SaveData data)
    {
        string json = JsonSerializer.Serialize(data);
        using var f = FileAccess.Open(string.Format(SlotPath, slot), FileAccess.ModeFlags.Write);
        f.StoreString(json);
    }

    public static SaveData? Load(int slot)
    {
        string path = string.Format(SlotPath, slot);
        if (!FileAccess.FileExists(path)) return null;
        using var f = FileAccess.Open(path, FileAccess.ModeFlags.Read);
        return JsonSerializer.Deserialize<SaveData>(f.GetAsText());
    }

    public static bool FirstLaunchSeen()
    {
        if (!FileAccess.FileExists(FirstLaunchPath)) return false;
        using var f = FileAccess.Open(FirstLaunchPath, FileAccess.ModeFlags.Read);
        return f.GetAsText().Contains("true");
    }

    public static void MarkFirstLaunchSeen()
    {
        using var f = FileAccess.Open(FirstLaunchPath, FileAccess.ModeFlags.Write);
        f.StoreString("{\"seen\":true}");
    }
}
```

### Acampamento — CampfireInteraction.cs

```csharp
// Nó filho da WorldScene com Area2D filho
public partial class CampfireInteraction : Node2D
{
    private Label? _prompt;
    private bool _playerNear = false;

    public override void _Ready()
    {
        _prompt = GetNode<Label>("Prompt");
        _prompt.Visible = false;

        var area = GetNode<Area2D>("Area2D");
        area.BodyEntered += body =>
        {
            if (body.Name == "Player") { _playerNear = true; _prompt!.Visible = true; }
        };
        area.BodyExited += body =>
        {
            if (body.Name == "Player") { _playerNear = false; _prompt!.Visible = false; }
        };
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_playerNear && @event.IsActionPressed("interact"))
        {
            RulesEngine.RestLong(GameState.Instance.Combat, GameState.Instance.Character!);
            GD.Print("Descanso longo realizado.");
        }
    }
}
```

### Export Preset (export_presets.cfg) — Estrutura Mínima para Windows C#

[ASSUMED: baseado em conhecimento de treinamento de Godot 4 — verificar com export templates instalados]

```ini
[preset.0]
name="Windows Desktop"
platform="Windows Desktop"
runnable=true
dedicated_server=false
custom_features=""
export_filter="all_resources"
include_filter=""
exclude_filter=""
export_path="build/rupture_broken.exe"
encryption_include_filters=""
encryption_exclude_filters=""
encrypt_pck=false
encrypt_directory=false

[preset.0.options]
binary_format/embed_pck=true
binary_format/architecture="x86_64"
dotnet/include_scripts_content=false
dotnet/embed_build_outputs=true
```

O campo `dotnet/embed_build_outputs=true` é o que embute o runtime .NET no executável standalone.

---

## Environment Availability

| Dependência | Requerida Por | Disponível | Versão | Fallback |
|------------|--------------|-----------|--------|---------|
| .NET SDK | Tests + Build | Verificado | 9.0.302 | — |
| Godot 4.7 Editor | Export + assets | Requer localização | Instalado (AppData confirma 4.7) | Usar editor manualmente |
| Godot Export Templates 4.7 | Build Windows | NÃO instalados | — | Instalar via Editor antes do Wave de export |
| dotnet test | Validação testes | Verificado | 9.0.302 | — |
| Internet (download assets) | Sprites + SFX Kenney | Disponível | — | Assets já no repositório após download |

**Dependências bloqueantes:**
- Export templates Godot 4.7 ausentes: `%appdata%\Godot\export_templates\` está vazio. O Wave de export DEVE incluir passo de instalação.

**Localização do Godot Editor:** O executável do Godot 4.7 não está em `/c/Program Files/`. Dados de `%appdata%\Godot\editor_settings-4.7.tres` confirmam que o editor 4.7 está instalado, mas o path exato do executável precisa ser determinado pelo executor (verificar em Downloads ou PATH do Windows).

---

## Validation Architecture

### Framework de Testes

| Propriedade | Valor |
|-------------|-------|
| Framework | xUnit 2.x (.NET 9) |
| Config file | `Tests/RuptureBroken.Tests.csproj` |
| Comando rápido | `dotnet test Tests/ --no-build` (72ms, 147 testes) |
| Suite completa | `dotnet test Tests/` |

### Mapeamento Requisitos → Testes (Phase 8)

| Req ID | Comportamento | Tipo de Teste | Comando | Arquivo Existe? |
|--------|--------------|--------------|---------|----------------|
| SETUP-01/02 | Singletons instanciam | Smoke (runtime) | Godot headless | Manual |
| SAVE | SaveManager salva/carrega 3 slots | Unit | `dotnet test Tests/ --filter "SaveManager"` | Wave 0 |
| SAVE | Slot vazio retorna null | Unit | `dotnet test Tests/ --filter "SaveManager"` | Wave 0 |
| SAVE | FirstLaunch flag persiste | Unit | `dotnet test Tests/ --filter "FirstLaunch"` | Wave 0 |
| REST-01 | CampfireInteraction chama RestLong | Unit (POCO) | `dotnet test Tests/ --filter "RestLong"` | Existe parcialmente |
| ENEMY | 7 inimigos com progressão | Manual (editor) | Inspeção visual | N/A |
| EXPORT | Build Windows executa fora do editor | Manual | Executar .exe produzido | N/A |
| AUDIO | AudioManager não crashs | Smoke | Godot headless | N/A |

### Wave 0 Gaps (testes ausentes)

- [ ] `Tests/Systems/SaveManagerTests.cs` — cobre save/load por slot, slot vazio, FirstLaunch
- [ ] `Tests/Systems/GameStateSlotTests.cs` — cobre CurrentSlot, expansão do GameState

*(Testes existentes continuam passando — sem regressão esperada)*

### Sampling Rate

- **Por task commit:** `dotnet test Tests/ --no-build`
- **Por wave merge:** `dotnet test Tests/`
- **Phase gate:** Full suite green + verificação manual do executável Windows antes de `/gsd-verify-work`

---

## Open Questions

1. **Tamanho real dos tiles Kenney isométrico vs 64x32 do projeto**
   - O que sabemos: Kenney usa 128x64px nativo; projeto usa 64x32px.
   - O que não está claro: O `IsoTileSet.tres` atual aceita redimensionamento por source scale, ou o TileSet inteiro precisa ser reconfigurado?
   - Recomendação: Executar import teste no Wave de sprites. Se escalar 0.5 funcionar transparentemente, usar. Se não, reconfigurar TileSet para 128x64 e ajustar câmera.

2. **Path do executável Godot 4.7 para CLI export**
   - O que sabemos: O editor 4.7 está instalado (AppData confirma).
   - O que não está claro: O caminho exato do `.exe` (não encontrado em Program Files padrão).
   - Recomendação: O Wave de export deve incluir instrução para o executor localizar o Godot.exe (via `where godot` no PowerShell ou buscando em `%localappdata%`).

3. **`System.Text.Json` vs serialização manual para save**
   - O que sabemos: .NET 9 inclui `System.Text.Json` — disponível sem NuGet extra.
   - O que não está claro: Godot FileAccess + `JsonSerializer` funciona sem problemas de threading em Godot 4.7 C#?
   - Recomendação: Usar `System.Text.Json` — é o padrão .NET moderno. Se houver problemas, fallback para `Newtonsoft.Json` (NuGet).

---

## State of the Art

| Abordagem Antiga | Abordagem Atual | Quando Mudou | Impacto |
|-----------------|----------------|-------------|---------|
| `CharacterResource.tres` (single save) | JSON multi-slot por arquivo | Esta fase | Migração: saves .tres do dev são descartados |
| PlaceholderAssets (cor sólida) | Sprites reais CC0 | Esta fase | Todas as referências a `PlaceholderAssets` removidas |
| Botão "Descanso Longo" na UI | Objeto acampamento no mapa | Esta fase | REST-01 fica diegético no mundo |
| MainMenu: Novo Jogo / Continuar | MainMenu: 4 botões + 3 slots | Esta fase | Fluxo de save completamente reescrito |

---

## Assumptions Log

| # | Claim | Seção | Risco se Errado |
|---|-------|-------|-----------------|
| A1 | `System.Text.Json` está disponível sem NuGet extra em .NET 9 em projeto Godot 4 C# | Save system | Seria necessário adicionar `<PackageReference>` ao .csproj — solução simples |
| A2 | `dotnet/embed_build_outputs=true` em export_presets.cfg embute runtime .NET | Export pipeline | Export não seria self-contained — usuário precisaria de .NET instalado |
| A3 | Pool de 8 AudioStreamPlayer é suficiente para SFX desta fase | AudioManager | Sons seriam descartados se mais de 8 simultâneos — improvável no escopo |
| A4 | Kenney Isometric Dungeon Tiles funciona com scale 0.5 no TileSet | Sprites | Qualidade visual degradada, ou alinhamento quebrado — requer teste |
| A5 | `FileAccess.Open` em Godot 4.7 C# é thread-safe para leitura/escrita simples | SaveManager | Crash ao salvar — fallback: usar `CallDeferred` se necessário |

---

## Security Domain

`security_enforcement` não está explicitamente definido como `false` em `.planning/config.json`, portanto esta seção é incluída.

### Categorias ASVS Aplicáveis

| Categoria ASVS | Aplica | Controle Padrão |
|---------------|--------|-----------------|
| V2 Autenticação | Não — jogo single player sem login | N/A |
| V3 Sessão | Não | N/A |
| V4 Controle de Acesso | Não | N/A |
| V5 Validação de Input | Sim (save JSON lido do disco) | Validar campos ao desserializar; tratar `JsonException` |
| V6 Criptografia | Não — dados de save de jogo local sem dados sensíveis | N/A |

### Padrão de Ameaça Relevante

| Padrão | STRIDE | Mitigação Padrão |
|--------|--------|-----------------|
| Save file corrompido/manipulado | Tampering | `try/catch JsonException` no Load; fallback para slot vazio em vez de crash |
| Path traversal em slot number | Tampering | Validar slot está em [1,2,3] antes de construir path |

```csharp
// Guard obrigatório no SaveManager
if (slot < 1 || slot > 3)
    throw new ArgumentOutOfRangeException(nameof(slot), "Slot deve ser 1, 2 ou 3");
```

---

## Sources

### Primárias (HIGH confidence)
- Codebase verificada (`GameState.cs`, `WorldScene.cs`, `CombatScene.cs`, `CharacterResource.cs`, `MainMenuUI.cs`, `RulesEngine.cs`, `CombatState.cs`) — estado atual do projeto
- `dotnet test Tests/` — 147 testes passando verificados em sessão
- `dotnet --version` — .NET 9.0.302 confirmado
- AppData `Godot/export_templates/` — diretório vazio confirmado (templates ausentes)
- `project.godot` — autoloads, viewport, input actions verificados
- `.planning/phases/08-demo-jog-vel/08-CONTEXT.md` — decisões D-01 a D-23

### Secundárias (MEDIUM confidence)
- [kidscancode.org — Godot 4 Audio Manager](https://kidscancode.org/godot_recipes/4.x/audio/audio_manager/index.html) — padrão de pool verificado
- [kenney-assets.itch.io/isometric-dungeon-tiles](https://kenney-assets.itch.io/isometric-dungeon-tiles) — CC0, 70+ tiles + personagem confirmados
- [kenney.nl/assets — Isometric Blocks](https://kenney.nl/assets/isometric-blocks) — 130 assets CC0 confirmados
- [docs.godotengine.org — Exporting Projects](https://docs.godotengine.org/en/stable/tutorials/export/exporting_projects.html) — comando `--export-release` confirmado

### Terciárias (LOW confidence)
- Estrutura de `export_presets.cfg` para dotnet — baseada em treinamento, não verificada contra Godot 4.7 específico [A2]
- Tamanho de tile Kenney isométrico (128x64) — reportado por WebSearch, não verificado por download direto [A4]

---

## Metadata

**Confidence breakdown:**
- Sistema de save multi-slot: HIGH — arquitetura clara, padrão JSON + FileAccess é idiomático Godot 4 C#
- Assets Kenney CC0: HIGH — licença e existência confirmadas; tamanho de tile MEDIUM (precisa de teste)
- AudioManager: HIGH — padrão de pool verificado em fonte oficial
- Export pipeline: MEDIUM — export templates ausentes são bloqueante real; estrutura do preset [ASSUMED]
- Integração geral (7 inimigos, acampamento, fluxo completo): HIGH — todos os componentes já existem

**Data da research:** 2026-06-29
**Válido até:** 2026-07-30 (30 dias — stack estável)
