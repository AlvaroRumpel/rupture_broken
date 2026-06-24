# Phase 3: Criação de Personagem UI - Research

**Researched:** 2026-06-24
**Domain:** Godot 4.7 C# UI — wizard de criação de personagem multi-passo
**Confidence:** HIGH

---

<user_constraints>
## User Constraints (from CONTEXT.md)

### Locked Decisions

**Menu Principal**
- D-01: `MainMenu.tscn` é a cena inicial carregada por `Main.tscn`. Contém: título, botão "Novo Jogo" e botão "Continuar" (visível apenas se `user://character.tres` existir).
- D-02: "Novo Jogo" → `SceneManager.GoTo("res://Scenes/CharacterCreation.tscn")`.
- D-03: "Continuar" → `GameState.LoadCharacter()` → resumo do personagem salvo com botão "Entrar no Mundo" → `SceneManager.GoTo("res://Scenes/WorldScene.tscn")`. Não vai direto para WorldScene.
- D-04: Menu placeholder mínimo: apenas título + botões. Sem arte, animações, música.

**Fluxo do Wizard**
- D-05: Wizard linear, 6 passos sequenciais com "Próximo" e "Voltar": Raça → Classe → Atributos → Perícias → Nome → Resumo + Confirmar.
- D-06: `CharacterCreation.tscn` é cena separada, não overlay.
- D-07: Header do wizard exibe "Passo N de 6: [nome da etapa]".
- D-08: Passo 6 = resumo completo (raça, classe, atributos, perícias, HP, Defesa, equipamento). Botão "Entrar no Mundo" → `GameState.SaveCharacter()` → `SceneManager.GoTo(WorldScene)`.

**Passos Específicos**
- D-09: Passo Raça — lista 4 opções com descrição do poder. Placeholder visual = retângulo de cor sólida por raça via `PlaceholderAssets.CreateSolidColorTexture()`.
- D-10: Passo Classe — lista 4 classes com habilidade. Equipamento preset atribuído silenciosamente ao selecionar a classe.
- D-11: Passo Atributos — botões +/- por atributo. Contador de pontos restantes (começa 5). Min -1, máx +3. Botões +/- desabilitados nos limites. HP e Defesa calculados por RulesEngine em tempo real no rodapé. Descrição curta sempre visível por atributo.
- D-12: Passo Perícias — 2 perícias pré-selecionadas da classe. Auto-atribuídas. UI confirma com checkmarks. `CharacterData.SelectedSkills` populado automaticamente.
- D-13: Passo Nome — LineEdit Godot. Botão "Próximo" desabilitado enquanto campo vazio.

**Validação**
- D-14: Botão "Próximo" desabilitado enquanto passo inválido (sem raça, sem classe, pontos ≠ 0, nome vazio).
- D-15: Sem mensagens de erro verbais — estado do botão comunica invalidade.

**Equipamento**
- D-16: Equipamento atribuído silenciosamente na seleção de classe (passo 2).
- D-17: Stats a critério do Claude (orientação: Guerreiro=Espada 1d8+Couro+2Def, Ladino=Adaga 1d4+Couro+2Def, Mago=Cajado 1d6+sem armadura, Clérigo=Maça 1d6+Couro+2Def+Escudo+1Def).
- D-18: Resumo final exibe equipamento atribuído.

**HUD e Persistência**
- D-19: CanvasLayer filho de Main.tscn fica OCULTO durante MainMenu e CharacterCreation. Torna-se visível ao entrar no WorldScene.
- D-20: Confirmar criação → `GameState.SaveCharacter()` antes de `SceneManager.GoTo(WorldScene)`.

**Estilo Visual**
- D-21: Funcional limpo — tema Godot padrão com paleta customizada escuras/medievais. Sem pixel art, sem fonte bitmap, sem bordas ornamentadas.
- D-22: Input: mouse + teclado. Campo de nome aceita teclado.
- D-23: Placeholder personagem = retângulo cor sólida que muda com a raça (reutiliza PlaceholderAssets).

### Claude's Discretion
- Stats exatos de equipamento por classe (dentro das orientações de D-17)
- Tamanho máximo do campo de nome (sugestão: 20 caracteres)
- Cores específicas por raça no placeholder visual
- Layout interno de cada passo (posicionamento relativo de labels, botões, preview)
- Quantidade e granularidade de scripts C# no projeto Godot (ex: um script por passo vs. um script mestre do wizard)
- Tratamento de caracteres especiais no nome (sugestão: aceitar tudo que não seja string vazia)

### Deferred Ideas (OUT OF SCOPE)
- Arte real de sprites de personagem por raça
- Seleção de equipamento pelo jogador
- Animações de transição entre passos do wizard
- Música / SFX no menu e criação
- Progressão de nível / level-up
- Expansão de AvailableSkills para escolha real
</user_constraints>

---

<phase_requirements>
## Phase Requirements

| ID | Description | Research Support |
|----|-------------|------------------|
| CHAR-01 | Jogador escolhe raça (Humano, Elfo, Anão, Orc) com poder racial associado | Passo 1 do wizard: UI lista RaceData.Humano/.Elfo/.Anao/.Orc; poder exibido via Race.Power.Description |
| CHAR-02 | Jogador escolhe classe (Guerreiro, Ladino, Mago, Clérigo) com habilidade nível 1 | Passo 2 do wizard: UI lista ClassData.Guerreiro/.Ladino/.Mago/.Clerigo; habilidade exibida via Class.Ability.Description |
| CHAR-03 | Jogador distribui 5 pontos entre 5 atributos; min -1, max +3 | Passo 3: botões +/- por atributo, counter de pontos, CharacterData.ValidatePointTotal() para habilitar "Próximo" |
| CHAR-04 | HP = 10 + Vigor; Defesa base = 10; 2 perícias da classe | Passo 3: preview HP/Defesa via RulesEngine em tempo real. Passo 4: perícias auto-atribuídas de ClassData.AvailableSkills |
</phase_requirements>

---

## Summary

A Phase 3 é puramente uma fase de UI Godot em cima de uma camada de dados já completa. Phases 1 e 2 entregaram todos os POCOs necessários (`CharacterData`, `RaceData`, `ClassData`, `EquipmentItem`, `SkillDefinition`, `RulesEngine`, `GameState`, `SceneManager`, `PlaceholderAssets`). Os testes xUnit existentes (37 passando) cobrem a lógica de regras — nenhuma nova lógica de regras é adicionada nesta fase.

O trabalho desta fase é: (1) criar duas novas cenas Godot (`MainMenu.tscn` e `CharacterCreation.tscn`) com scripts C# parciais herdando de `Control`/`Node`, (2) modificar `Main.tscn` para carregar `MainMenu.tscn` em vez de `WorldScene.tscn` diretamente, e (3) controlar a visibilidade do `CanvasLayer` da UI persistente.

O padrão de wizard linear de 6 passos com `Control` container raiz e `VBoxContainer`/`HBoxContainer` para layout é a abordagem idiomática em Godot 4 para este tipo de fluxo. O estado intermediário do wizard (seleções parciais antes do passo 6) vive em variáveis do script do wizard — não em `GameState` — e só é commitado a `GameState.Character` ao confirmar no passo 6.

**Recomendação primária:** Um script mestre `CharacterCreationUI.cs` controla qual passo está visível (via show/hide de containers filhos), mantém o estado intermediário do wizard em campos privados, e chama `GameState`/`RulesEngine` apenas nos pontos de integração definidos.

---

## Standard Stack

### Core (verificado no codebase existente)

| Biblioteca/API | Versão | Propósito | Por que usar |
|---------------|--------|-----------|--------------|
| Godot 4.7 C# | 4.7-stable-mono | Engine UI, nós de controle | Decisão fechada D-01 (01-CONTEXT.md) |
| xUnit | 2.* | Testes da lógica POCO | Projeto Tests/ existente, 37 testes passando |
| .NET 9.0 | 9.0.302 | Runtime C# | Confirmado por `dotnet --version` |

### Nós Godot UI relevantes para esta fase

| Nó | Propósito | Quando usar |
|----|-----------|-------------|
| `Control` | Raiz de cenas UI | `MainMenuUI.cs`, `CharacterCreationUI.cs` |
| `VBoxContainer` | Layout vertical de elementos | Listas de raça/classe, passos do wizard |
| `HBoxContainer` | Layout horizontal | Linha de atributo (label + botão- + valor + botão+) |
| `Button` | Botão clicável | "Novo Jogo", "Próximo", "Voltar", +/- de atributos |
| `Label` | Texto não-editável | Títulos, descrições, preview HP/Defesa |
| `LineEdit` | Campo de texto editável | Campo de nome (passo 5) |
| `PanelContainer` | Painel com background | Cards de raça/classe, container de cada passo |
| `MarginContainer` | Margem interna | Espaçamento consistente em todo o wizard |
| `TextureRect` | Exibir textura/imagem | Placeholder de raça (via PlaceholderAssets) |

[VERIFIED: codebase — nós já usados em WorldScene.tscn e PlayerController.cs seguem padrões Godot 4 C#]

### Instalação
Nenhuma dependência nova. Tudo já disponível:
- Godot 4.7 mono: `C:\Users\alvar\Downloads\Godot_v4.7-stable_mono_win64\Godot_v4.7-stable_mono_win64\Godot_v4.7-stable_mono_win64.exe`
- .NET 9.0.302 no PATH
- xUnit 2.* no `Tests/RuptureBroken.Tests.csproj`

---

## Architecture Patterns

### Estrutura de Arquivos Nova (Phase 3)

```
Scenes/
  MainMenu.tscn          ← nova
  CharacterCreation.tscn ← nova
Scripts/
  UI/
    MainMenuUI.cs         ← nova (partial Node, script de MainMenu.tscn)
    CharacterCreationUI.cs ← nova (partial Control, script mestre do wizard)
```

Arquivos modificados:
- `Scenes/Main.tscn` — trocar instância de WorldScene por MainMenu; adicionar controle de visibilidade do CanvasLayer
- `Scripts/Character/PlayerController.cs` — sem alteração necessária

### Padrão 1: Cena Separada por Tela, Script Único por Wizard

**O que é:** `CharacterCreation.tscn` tem um único script mestre `CharacterCreationUI.cs` que controla todos os 6 passos via `show/hide` de `Control` containers filhos (um por passo).

**Quando usar:** Wizard com estado compartilhado entre passos e transições frequentes — evita custo de instanciar/destruir cenas, simplifica fluxo de dados entre passos.

**Alternativa rejeitada:** Um script por passo com `ChangeScene` entre passos — adiciona overhead de carregamento de cena e torna difícil passar estado parcial entre passos.

**Exemplo de estrutura da cena:**
```
CharacterCreation (Control) ← CharacterCreationUI.cs
  Header (Label)            ← "Passo N de 6: [nome]"
  StepRaca (VBoxContainer)  ← visível só no passo 1
  StepClasse (VBoxContainer) ← visível só no passo 2
  StepAtributos (VBoxContainer) ← visível só no passo 3
  StepPericias (VBoxContainer)  ← visível só no passo 4
  StepNome (VBoxContainer)      ← visível só no passo 5
  StepResumo (VBoxContainer)    ← visível só no passo 6
  Footer (HBoxContainer)        ← botões Voltar/Próximo sempre visíveis
    BtnVoltar (Button)
    BtnProximo (Button)
```

### Padrão 2: Estado Intermediário Isolado no Script do Wizard

**O que é:** `CharacterCreationUI.cs` mantém seleções parciais como campos privados C# (`_selectedRace`, `_selectedClass`, `_attributes[]`, `_pendingName`). Só escreve em `GameState.Instance.Character` quando o usuário confirma no passo 6.

**Por que:** `GameState.Character` é null antes da criação — escrever nele parcialmente quebraria qualquer código que assume o personagem está completo. Estado parcial é descartado se o usuário fechar a janela sem confirmar.

```csharp
// Source: padrão estabelecido em GameState.cs (Phase 2)
// CharacterCreationUI.cs — campos privados de estado
private RaceData? _selectedRace;
private ClassData? _selectedClass;
private int[] _attrs = new int[5]; // [Forca, Agilidade, Intelecto, Presenca, Vigor]
private int _pointsRemaining = 5;
private string _pendingName = "";
```

### Padrão 3: Preview HP/Defesa em Tempo Real

**O que é:** No passo de atributos, a cada clique em +/-, recalcular `RulesEngine.CalculateMaxHp()` e `RulesEngine.CalculateDefense()` e atualizar labels de preview imediatamente — sem esperar o usuário avançar ao passo 6.

**Como fazer:**
```csharp
// Source: RulesEngine.cs (Phase 2) — métodos estáticos puros
private void RefreshHpDefensePreview()
{
    var temp = BuildTempCharacter(); // CharacterData com estado atual do wizard
    _lblHpPreview.Text = $"HP: {RulesEngine.CalculateMaxHp(temp)}";
    _lblDefPreview.Text = $"Defesa: {RulesEngine.CalculateDefense(temp)}";
}
```

O equipamento já atribuído silenciosamente na escolha de classe (passo 2) é incluído no `temp` CharacterData para a Defesa ser correta.

### Padrão 4: Controle de Visibilidade do CanvasLayer

**O que é:** O `CanvasLayer` filho de `Main.tscn` deve estar oculto durante MainMenu e CharacterCreation, e visível no WorldScene.

**Como fazer:** `MainMenuUI.cs` e `CharacterCreationUI.cs` buscam o CanvasLayer em `Main` e ocultam via `Visible = false`. `PlayerController.cs` (ou um script na WorldScene) o torna visível.

```csharp
// Source: estrutura de Main.tscn (verificado no arquivo)
// Em MainMenuUI._Ready():
var uiLayer = GetTree().Root.GetNode<CanvasLayer>("Main/UI");
uiLayer.Visible = false;
```

**Alternativa:** GameState pode guardar referência ao CanvasLayer — mas isso acopla GameState à UI Godot, violando o princípio POCO. Preferir busca via GetTree().

### Padrão 5: Modificação de Main.tscn

`Main.tscn` atualmente instancia `WorldScene.tscn` diretamente como filho. Deve ser alterado para carregar `MainMenu.tscn` como cena inicial.

**Opção A (recomendada):** Trocar o `ext_resource` em `Main.tscn` — instanciar `MainMenu.tscn` em vez de `WorldScene.tscn`. `SceneManager.GoTo()` troca o filho de Main pela cena de destino.

**Opção B:** Main.tscn sem filho instanciado — script em `Main` chama `SceneManager.GoTo("res://Scenes/MainMenu.tscn")` no `_Ready()`. Mais limpo para extensibilidade.

Opção B é preferível porque `SceneManager.GoTo()` usa `GetTree().ChangeSceneToFile()` que substitui a cena raiz, não um filho — então `Main.tscn` como nó filho de WorldScene não funciona com `ChangeSceneToFile`. O modelo atual é: `Main.tscn` é a cena configurada em `project.godot` como `run/main_scene`, mas `ChangeSceneToFile` substitui ela inteiramente. Portanto `Main.tscn` precisa ser revisto.

**PITFALL CRÍTICO — ver seção Common Pitfalls.**

### Anti-Padrões a Evitar

- **Anti-padrão: Escrever em GameState.Character durante o wizard.** Escrever Character parcialmente e depois validar = inconsistência difícil de depurar. Use campos privados no script do wizard.
- **Anti-padrão: Um nó Button por raça/classe instanciado em código.** Cria acoplamento rígido. Preferir `ButtonGroup` ou lista de botões criados em `_Ready()` iterando sobre `RaceData`/`ClassData` arrays.
- **Anti-padrão: Chamar `GetNode()` sem verificar null em nós que podem não existir.** Godot 4 C# com nullable annotations — `GetNode<T>()` retorna T (nunca null), mas a cena pode não ter o nó, causando exceção. Sempre estruturar a cena corretamente antes de conectar.

---

## Don't Hand-Roll

| Problema | Não Construir | Usar em Vez | Por que |
|----------|--------------|-------------|---------|
| Validação de atributos | Lógica nova de validação na UI | `CharacterData` setters + `ValidatePointTotal()` | Já implementado com exceções tipadas — UI só lê o estado |
| Cálculo de HP/Defesa | Recalcular na UI | `RulesEngine.CalculateMaxHp()` / `CalculateDefense()` | Estático puro, testado em 37 testes |
| Persistência do personagem | Serialização própria | `GameState.SaveCharacter()` / `LoadCharacter()` | Usa `CharacterResource` + ResourceSaver do Godot |
| Placeholder visual | Geração de textura própria | `PlaceholderAssets.CreateSolidColorTexture()` | Já implementado em `Scripts/Systems/PlaceholderAssets.cs` |
| Transição de cena | `GetTree().ChangeSceneToFile()` direto | `SceneManager.GoTo()` | Padrão estabelecido na Phase 1 |
| Fábricas de raça/classe | Lógica de construção na UI | `RaceData.Humano/.Elfo/.Anao/.Orc` e `ClassData.Guerreiro/.Ladino/.Mago/.Clerigo` | Fábricas estáticas já existem |
| Perícias da classe | Buscar no catálogo na UI | `ClassData.AvailableSkills` | Já populado corretamente com 2 perícias por classe |

**Insight chave:** Toda a lógica de regras (validação, cálculo, persistência) está em POCOs testados. A UI Godot desta fase é exclusivamente apresentação e coleta de input — zero lógica de negócio nova.

---

## Runtime State Inventory

> Esta fase não é de rename/refactor. Inclui apenas estado de runtime relevante para a integração.

| Categoria | Itens encontrados | Ação necessária |
|-----------|------------------|-----------------|
| Dados armazenados | `user://character.tres` — pode existir de testes manuais anteriores | `GameState.LoadCharacter()` já tem guard `ResourceLoader.Exists()` — nenhuma ação adicional |
| Config de serviço ativo | Nenhum serviço externo | Nenhuma |
| Estado registrado no OS | Nenhum | Nenhuma |
| Secrets/env vars | Nenhum | Nenhuma |
| Build artifacts | `Tests/obj/Debug/net9.0/` — artefatos de build existentes | `dotnet test Tests/` compila e roda normalmente |

---

## Common Pitfalls

### Pitfall 1: SceneManager.GoTo() vs Hierarquia de Main.tscn

**O que acontece:** `GetTree().ChangeSceneToFile(path)` substitui a **cena raiz** da árvore, não um filho. O `Main.tscn` configurado em `project.godot` como `run/main_scene` é a cena raiz inicial. Quando `SceneManager.GoTo("res://Scenes/CharacterCreation.tscn")` é chamado, `CharacterCreation.tscn` *substitui* `Main.tscn` como raiz — `Main.tscn` e seu `CanvasLayer` filhos são destruídos.

**Por que acontece:** `GetTree().ChangeSceneToFile()` é "substitui tudo" por design em Godot 4. Isso é diferente de adicionar/remover filhos.

**Impacto em D-06 e D-19:** Se `Main.tscn` é substituído, o `CanvasLayer` (UI persistente) é destruído na troca de cena — contradizendo D-19 que diz "persiste durante transições".

**Como evitar (duas opções válidas):**

**Opção A — Main.tscn como cena raiz permanente, filhos trocados:** `Main.tscn` nunca é substituído. Um script em `Main` gerencia qual cena filho está ativa (MainMenu, CharacterCreation, WorldScene) via `add_child`/`remove_child` ou `$SubSceneContainer.scene`. `SceneManager.GoTo()` precisa ser adaptado para chamar este gerenciador em vez de `ChangeSceneToFile`.

**Opção B — Autoloads persistem, Main.tscn é transitório:** `CanvasLayer` não fica em `Main.tscn` mas sim como autoload separado registrado em `project.godot`. Autoloads sobrevivem a `ChangeSceneToFile`. `MainMenu.tscn`, `CharacterCreation.tscn` e `WorldScene.tscn` são cenas raiz alternadas via `ChangeSceneToFile`.

**Recomendação:** Opção B é mais simples e alinhada com o `SceneManager.GoTo()` existente. Mover o `CanvasLayer` / `UI.tscn` para autoload registrado em `project.godot`. Nó de UI fica visível/invisível via script, não via hierarquia de Main.

**Warning signs:** Se `CanvasLayer` some ao trocar de cena, é este pitfall.

[VERIFIED: project.godot lido — autoloads GameState e SceneManager registrados. CanvasLayer está em Main.tscn como filho, NÃO como autoload]

### Pitfall 2: CharacterResource não serializa SelectedSkills nem EquipmentItem

**O que acontece:** `CharacterResource.FromData()` atual (verificado no código) serializa apenas: Nome, 5 atributos, RaceName, ClassName. Não serializa `SelectedSkills`, `Armor`, `Shield`, `Weapon`.

**Impacto:** `GameState.SaveCharacter()` → `LoadCharacter()` → personagem carregado terá `SelectedSkills` vazio e slots de equipamento null.

**Por que acontece:** `CharacterResource` foi implementado na Phase 2 com serialização mínima — D-08 dizia que Phase 3 equipa. A serialização completa não foi implementada porque o ciclo save/load completo era responsabilidade de Phase 3.

**Como evitar:** Phase 3 deve expandir `CharacterResource.FromData()` e `ToData()` para incluir serialização de equipamento (por nome ou por campos exportados) e SelectedSkills (por nome de perícia).

**Warning signs:** "Continuar" no MainMenu carrega personagem, entra no WorldScene, mas HP está errado (Vigor certo mas Defesa = 10 sem armadura) e Skills aparecem vazios.

[VERIFIED: CharacterResource.cs lido — confirma que SelectedSkills e EquipmentItem não são serializados]

### Pitfall 3: ValidatePointTotal() lança exceção se usada como guard de UI

**O que acontece:** `CharacterData.ValidatePointTotal()` lança `InvalidOperationException` se a soma não for 5. Se o script da UI chamar esta função para verificar se "Próximo" deve estar habilitado, a exceção não tratada trava o jogo.

**Como evitar:** Na UI, use o campo `_pointsRemaining` do wizard para verificar se pontos == 0 (habilitado se `_pointsRemaining == 0`). Só chame `ValidatePointTotal()` na confirmação final onde a exceção pode ser capturada ou é garantidamente impossível.

### Pitfall 4: Atributos iniciam com valor 0, soma = 0 (não 5)

**O que acontece:** Ao iniciar o passo de atributos, todos os atributos estão em 0, soma = 0, pontos restantes = 5. O botão `+` ficaria habilitado para todos — mas clicar `-` em qualquer atributo tentaria setar -1 antes do usuário ter distribuído pontos, o que seria confuso mas tecnicamente válido (-1 é o mínimo).

**Como evitar:** A UI exibe pontosRestantes e habilita/desabilita botões corretamente: `+` desabilitado se `_pointsRemaining == 0` ou `attr >= 3`; `-` desabilitado se `attr <= -1`. "Próximo" desabilitado se `_pointsRemaining != 0`.

### Pitfall 5: SkillDefinition é record — comparação por valor, não referência

**O que acontece:** `CharacterData.SelectedSkills.Contains(skill)` usa comparação por valor (record C#). Ao popular `SelectedSkills` na UI, se a instância de `SkillDefinition` vier de `ClassData.AvailableSkills` (que busca de `SkillCatalog.All` via LINQ), a comparação funciona corretamente.

**Como evitar:** Sempre popular `SelectedSkills` a partir de instâncias vindas de `ClassData.AvailableSkills`, não criar novas instâncias de `SkillDefinition` com `new`.

[VERIFIED: SkillDefinition.cs lido — confirma `public record SkillDefinition(string Name, int Bonus, string Description)`]

### Pitfall 6: Main.tscn instancia WorldScene.tscn diretamente

**O que acontece:** `Main.tscn` atual (verificado) instancia `WorldScene.tscn` como filho e não tem MainMenu. Ao rodar o projeto, entra direto no WorldScene — Phase 3 precisa alterar isso.

**Como evitar:** Modificar `Main.tscn` como primeira task da fase — remover instância de WorldScene, adicionar instância de MainMenu (ou adaptar para Opção B do Pitfall 1).

[VERIFIED: Main.tscn lido — confirma instância de WorldScene.tscn como filho]

---

## Code Examples

### Estrutura básica de CharacterCreationUI.cs

```csharp
// Source: padrão POCO+Godot estabelecido em PlayerController.cs (Phase 1) e GameState.cs (Phase 2)
using Godot;
using RuptureBroken.Character;
using RuptureBroken.Systems;

namespace RuptureBroken.UI;

public partial class CharacterCreationUI : Control
{
    // --- Referências a nós (conectados via [Export] ou GetNode no _Ready) ---
    [Export] private Label? _headerLabel;
    [Export] private Button? _btnProximo;
    [Export] private Button? _btnVoltar;

    // --- Estado intermediário do wizard (não vai para GameState até confirmar) ---
    private RaceData? _selectedRace;
    private ClassData? _selectedClass;
    private int _forca, _agilidade, _intelecto, _presenca, _vigor;
    private int _pointsRemaining = 5;
    private string _pendingName = "";
    private int _currentStep = 1;
    private const int TotalSteps = 6;

    public override void _Ready()
    {
        // Ocultar CanvasLayer da UI do jogo (D-19)
        // ... (ver Pitfall 1 para discussão de arquitetura)
        ShowStep(_currentStep);
    }

    private void ShowStep(int step)
    {
        // Oculta todos os containers de passo, exibe só o atual
        for (int i = 1; i <= TotalSteps; i++)
        {
            GetNode<Control>($"StepContainer/Step{i}").Visible = (i == step);
        }
        if (_headerLabel != null)
        {
            string[] stepNames = { "Raça", "Classe", "Atributos", "Perícias", "Nome", "Resumo" };
            _headerLabel.Text = $"Passo {step} de {TotalSteps}: {stepNames[step - 1]}";
        }
        UpdateNextButton();
    }

    private bool IsCurrentStepValid() => _currentStep switch
    {
        1 => _selectedRace != null,
        2 => _selectedClass != null,
        3 => _pointsRemaining == 0,
        4 => true, // perícias são auto-atribuídas — sempre válido se chegou aqui
        5 => !string.IsNullOrWhiteSpace(_pendingName),
        6 => true,
        _ => false
    };

    private void UpdateNextButton()
    {
        if (_btnProximo != null)
            _btnProximo.Disabled = !IsCurrentStepValid();
    }
}
```

### Preview HP/Defesa em tempo real (passo de atributos)

```csharp
// Source: RulesEngine.cs (Phase 2) — CalculateMaxHp e CalculateDefense
private void RefreshAttributePreview()
{
    // Constrói CharacterData temporário com estado atual do wizard
    var temp = new CharacterData { Name = "preview" };
    temp.Forca     = _forca;
    temp.Agilidade = _agilidade;
    temp.Intelecto = _intelecto;
    temp.Presenca  = _presenca;
    temp.Vigor     = _vigor;
    // Inclui equipamento já escolhido (D-11: HP e Defesa corretos mesmo antes do passo 6)
    if (_selectedClass != null)
        ApplyClassEquipment(temp, _selectedClass);

    int hp  = RulesEngine.CalculateMaxHp(temp);
    int def = RulesEngine.CalculateDefense(temp);
    GetNode<Label>("StepContainer/Step3/PreviewHP").Text   = $"HP: {hp}";
    GetNode<Label>("StepContainer/Step3/PreviewDef").Text  = $"Defesa: {def}";
}
```

### Confirmar criação (passo 6)

```csharp
// Source: GameState.cs (Phase 2) — SaveCharacter(), SceneManager.GoTo()
private void OnConfirmarPressed()
{
    var character = new CharacterData { Name = _pendingName };
    character.Forca     = _forca;
    character.Agilidade = _agilidade;
    character.Intelecto = _intelecto;
    character.Presenca  = _presenca;
    character.Vigor     = _vigor;
    character.Race  = _selectedRace;
    character.Class = _selectedClass;
    if (_selectedClass != null)
    {
        character.SelectedSkills.AddRange(_selectedClass.AvailableSkills);
        ApplyClassEquipment(character, _selectedClass);
    }

    // Inicializar CombatState com HP máximo calculado
    GameState.Instance.Character = character;
    GameState.Instance.Combat = new CombatState
    {
        CurrentHp = RulesEngine.CalculateMaxHp(character)
    };

    GameState.Instance.SaveCharacter(); // D-20
    SceneManager.Instance.GoTo("res://Scenes/WorldScene.tscn");
}
```

### Equipamento preset por classe (a critério do Claude — D-17)

```csharp
// Stats definidos pelo Claude dentro das orientações de D-17
private static void ApplyClassEquipment(CharacterData c, ClassData cls) 
{
    switch (cls.Name)
    {
        case "Guerreiro":
            c.Weapon = new EquipmentItem { Name = "Espada Longa",    DamageDie = 8, DefenseBonus = 0 };
            c.Armor  = new EquipmentItem { Name = "Armadura de Couro", DamageDie = 0, DefenseBonus = 2 };
            break;
        case "Ladino":
            c.Weapon = new EquipmentItem { Name = "Adaga",            DamageDie = 4, DefenseBonus = 0 };
            c.Armor  = new EquipmentItem { Name = "Couro Leve",       DamageDie = 0, DefenseBonus = 2 };
            break;
        case "Mago":
            c.Weapon = new EquipmentItem { Name = "Cajado Arcano",    DamageDie = 6, DefenseBonus = 0 };
            // Sem armadura — Defesa = 10 base
            break;
        case "Clérigo":
            c.Weapon = new EquipmentItem { Name = "Maça Sagrada",     DamageDie = 6, DefenseBonus = 0 };
            c.Armor  = new EquipmentItem { Name = "Couro Abençoado",  DamageDie = 0, DefenseBonus = 2 };
            c.Shield = new EquipmentItem { Name = "Escudo de Fé",     DamageDie = 0, DefenseBonus = 1 };
            break;
    }
}
```

### Verificação de save existente no MainMenu

```csharp
// Source: GameState.cs (Phase 2) — LoadCharacter() usa ResourceLoader.Exists()
public override void _Ready()
{
    bool hasSave = ResourceLoader.Exists("user://character.tres");
    GetNode<Button>("BtnContinuar").Visible = hasSave;
}
```

---

## State of the Art

| Abordagem Antiga | Abordagem Atual (Godot 4) | Quando mudou | Impacto |
|-----------------|--------------------------|--------------|---------|
| GDScript para UI | C# partial class herdando Control/Node | Decisão do projeto (Phase 1 D-01) | Scripts em Scripts/UI/, `partial` obrigatório |
| `GetNode<T>("path")` com string hardcoded | `[Export]` nodes conectados no editor | Godot 4 best practice | Mais seguro; evita erros de path em runtime |
| `connect("signal", ...)` string-based | `Button.Pressed += OnPressionado` | Godot 4 C# | Delegates tipados, verificados em compilação |
| `ChangeScene()` | `ChangeSceneToFile(path)` | Godot 4.0+ | API renomeada; confirmar uso correto |

[VERIFIED: SceneManager.cs usa `GetTree().ChangeSceneToFile()` — API correta para Godot 4.7]

---

## Assumptions Log

| # | Claim | Seção | Risco se errado |
|---|-------|-------|-----------------|
| A1 | `[Export]` nodes conectados no editor Godot 4 C# funcionam com `partial class` herdando `Control` | Architecture Patterns | Baixo — padrão amplamente documentado, PlayerController.cs já usa [Export] |
| A2 | `ResourceLoader.Exists("user://character.tres")` retorna false em máquina limpa (sem save anterior) | Code Examples | Baixo — já verificado no GameState.LoadCharacter() com guard |
| A3 | O padrão `ChangeSceneToFile` substitui a cena raiz inteira (não apenas um filho) | Common Pitfalls | ALTO — determina a arquitetura de Main.tscn; precisa ser validado na primeira task de implementação |

---

## Open Questions

1. **Arquitetura de Main.tscn (Pitfall 1)**
   - O que sabemos: `SceneManager.GoTo()` usa `ChangeSceneToFile()` que substitui a cena raiz. `Main.tscn` é a cena raiz configurada em `project.godot`. O `CanvasLayer` (UI persistente) está em `Main.tscn` como filho.
   - O que está incerto: Se `ChangeSceneToFile` substitui Main.tscn, o CanvasLayer some — contradizendo D-19. Se `ChangeSceneToFile` carrega a cena *como novo filho de Main*, então Main persiste (mas o comportamento padrão é substituir a raiz).
   - Recomendação: A primeira task da fase deve validar o comportamento de `ChangeSceneToFile` no projeto e escolher entre as duas opções arquiteturais (Opção A: Main persiste com script manager, Opção B: mover CanvasLayer para autoload).

2. **Expansão de CharacterResource para serialização completa**
   - O que sabemos: `CharacterResource.FromData()` atual não serializa `SelectedSkills`, `Armor`, `Shield`, `Weapon`.
   - O que está incerto: Qual a melhor forma de serializar `EquipmentItem` no Godot Resource — campos `[Export]` individuais por slot (6 campos: armor_name, armor_def, shield_name, shield_def, weapon_name, weapon_die) vs. recurso aninhado.
   - Recomendação: Campos `[Export]` individuais (mais simples, sem dependência de Resource aninhado). SelectedSkills serializado como `[Export] string[] SkillNames`.

---

## Environment Availability

| Dependência | Requerida por | Disponível | Versão | Fallback |
|-------------|--------------|-----------|--------|---------|
| Godot 4.7 mono | Criar/editar cenas .tscn, rodar o jogo | Sim | 4.7-stable-mono | — |
| .NET 9.0 | Compilar C#, rodar testes xUnit | Sim | 9.0.302 | — |
| dotnet test | Rodar suite de testes | Sim | integrado ao SDK | — |
| `user://` filesystem | Persistência de save | Sim (padrão Godot, %APPDATA% no Windows) | — | — |

Godot encontrado em: `C:\Users\alvar\Downloads\Godot_v4.7-stable_mono_win64\Godot_v4.7-stable_mono_win64\Godot_v4.7-stable_mono_win64.exe`

CLAUDE.md registra o path como `C:\Program Files\Godot_v4.7\Godot.exe` — diverge do path real. Planner deve usar o path real acima nos comandos.

---

## Validation Architecture

### Test Framework

| Propriedade | Valor |
|-------------|-------|
| Framework | xUnit 2.* em .NET 9.0 |
| Arquivo de config | `Tests/RuptureBroken.Tests.csproj` |
| Comando rápido | `dotnet test Tests/` |
| Suite completa | `dotnet test Tests/` (mesma, projeto único) |
| Estado atual | 37 testes passando (verificado) |

### Phase Requirements → Test Map

| Req ID | Comportamento | Tipo de Teste | Comando | Arquivo existe? |
|--------|--------------|---------------|---------|----------------|
| CHAR-01 | Raça selecionada popula `CharacterData.Race` corretamente | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CharacterCreation"` | Não — Wave 0 |
| CHAR-02 | Classe selecionada popula `CharacterData.Class` e equipa itens | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CharacterCreation"` | Não — Wave 0 |
| CHAR-03 | Distribuição de pontos: soma = 5, min -1, máx +3 validados | unit | `dotnet test Tests/ --filter "FullyQualifiedName~CharacterDataTests"` | Existe (cobre validação de atributos) |
| CHAR-04 | HP = 10 + Vigor, Defesa = 10 + armadura + escudo, SelectedSkills populado | unit | `dotnet test Tests/ --filter "FullyQualifiedName~RulesEngineTests"` | Existe (cobre HP e Defesa) |

Nota: CHAR-01 e CHAR-02 dependem do fluxo completo do wizard — testáveis via teste de integração dos POCOs (sem Godot). Um teste `CharacterCreationFlowTests.cs` deve simular o wizard: selecionar raça → classe → distribuir atributos → confirmar → verificar CharacterData resultante.

### Sampling Rate
- **Por commit de task:** `dotnet test Tests/`
- **Por merge de wave:** `dotnet test Tests/`
- **Phase gate:** Suite verde (37+ testes) antes de `/gsd-verify-work`

### Wave 0 Gaps

- [ ] `Tests/UI/CharacterCreationFlowTests.cs` — cobre CHAR-01 (raça popula CharacterData), CHAR-02 (classe popula CharacterData + equipamento), CHAR-04 (SelectedSkills populado)
- [ ] Expandir `CharacterResource` serialização (SelectedSkills + EquipmentItem) — testável sem Godot se `CharacterResource` tiver um namespace de mock, mas requer Godot para `[GlobalClass]`. Testar indiretamente via `CharacterData` round-trip.

*(CHAR-03 e CHAR-04 parcialmente cobertos por testes existentes. Wave 0 deve adicionar o teste de fluxo completo.)*

---

## Security Domain

> `security_enforcement` não está definido em `.planning/config.json` — tratado como habilitado.

### Applicable ASVS Categories

| Categoria ASVS | Aplica | Controle Padrão |
|----------------|--------|-----------------|
| V2 Autenticação | Não — sem login/auth nesta fase | — |
| V3 Gerenciamento de Sessão | Não | — |
| V4 Controle de Acesso | Não | — |
| V5 Validação de Input | Sim — campo de nome, distribuição de atributos | `CharacterData` setters lançam exceção; UI desabilita botões antes de submeter |
| V6 Criptografia | Não — save em `user://` não contém dados sensíveis | — |

### Known Threat Patterns for Godot UI

| Padrão | STRIDE | Mitigação Padrão |
|--------|--------|-----------------|
| Bypass de validação de UI (ex: habilitar botão via console) | Tampering | `CharacterData` setters rejeitam valores inválidos antes de chegar ao save — validação no POCO, não só na UI |
| Nome de personagem com caracteres que quebram serialização | Tampering | `CharacterResource` usa `[Export] string` que Godot serializa como UTF-8 — caracteres especiais suportados nativamente |
| Save file corrompido | Tampering | `GameState.LoadCharacter()` tem guard `ResourceLoader.Exists()` + nullable `CharacterResource?` — falha silenciosa |

---

## Sources

### Primárias (HIGH confidence)
- `Scripts/Systems/GameState.cs` — API de save/load verificada no código
- `Scripts/Systems/SceneManager.cs` — `GoTo()` usa `ChangeSceneToFile()` verificado
- `Scripts/Systems/PlaceholderAssets.cs` — `CreateSolidColorTexture()` verificado
- `Scripts/Systems/RulesEngine.cs` — métodos `CalculateMaxHp` e `CalculateDefense` verificados
- `Scripts/Character/CharacterData.cs` — validação de atributos e `ValidatePointTotal()` verificados
- `Scripts/Character/CharacterResource.cs` — CONFIRMED: não serializa SelectedSkills nem EquipmentItem
- `Scripts/Character/RaceData.cs` — fábricas estáticas verificadas
- `Scripts/Character/ClassData.cs` — `AvailableSkills` com 2 perícias por classe verificado
- `Scripts/Character/SkillDefinition.cs` — `record` verificado
- `project.godot` — autoloads, main_scene, input maps verificados
- `Scenes/Main.tscn` — instancia WorldScene.tscn como filho confirmado
- `Tests/RuptureBroken.Tests.csproj` — 37 testes passando verificados via `dotnet test`

### Secundárias (MEDIUM confidence)
- Godot 4 C# documentation: `[Export]`, `partial class`, `ChangeSceneToFile` — [ASSUMED] baseado em training knowledge + padrões já usados no projeto (PlayerController.cs usa [Export])

### Terciárias (LOW confidence)
- Comportamento exato de `ChangeSceneToFile` em relação à hierarquia de Main.tscn — [ASSUMED] baseado em conhecimento de treinamento; requer validação na primeira task de implementação

---

## Project Constraints (from CLAUDE.md)

| Diretiva | Origem | Status |
|----------|--------|--------|
| Godot 4.7, C#/.NET (não GDScript) | CLAUDE.md | Confirmado — projeto usa C# |
| Namespace raiz `RuptureBroken` | CLAUDE.md | UI em `RuptureBroken.UI` |
| Rodar testes: `dotnet test Tests/` | CLAUDE.md | Verificado — 37 testes passando |
| Nunca inventar regras Guri | CLAUDE.md | Esta fase não cria regras — usa RulesEngine existente |
| Combate in-place na WorldScene | CLAUDE.md | Irrelevante para Phase 3 |
| Feedback visual sem log de rolagens | CLAUDE.md | Irrelevante para Phase 3 |
| Workflow GSD: /gsd-plan-phase → /gsd-execute-phase | CLAUDE.md | Seguido |

---

## Metadata

**Confidence breakdown:**
- Stack padrão: HIGH — verificado no codebase existente (código lido, testes rodados)
- Architecture: HIGH — baseado em código existente de phases 1-2 e padrões C# Godot 4 já usados
- Pitfalls: HIGH para P1 e P2 (verificados via leitura de código); MEDIUM para P3-P6 (baseados em padrões conhecidos)
- Testes: HIGH — suite verificada rodando

**Research date:** 2026-06-24
**Valid until:** 2026-07-24 (tecnologias estáveis: Godot 4.7, .NET 9, xUnit 2)
