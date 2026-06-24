# Phase 3: Criação de Personagem UI - Context

**Gathered:** 2026-06-23
**Status:** Ready for planning

<domain>
## Phase Boundary

Implementar a tela de criação de personagem e menu principal como ponto de entrada do jogo. O jogador passa pelo wizard (Raça → Classe → Atributos → Perícias → Nome → Resumo), confirma e entra no WorldScene com CharacterData populado no GameState.

Esta fase NÃO inclui: arte real de sprites, sistema de combate, HUD de jogo, progressão de nível, qualquer lógica de gameplay além da criação de personagem.

</domain>

<decisions>
## Implementation Decisions

### Menu Principal

- **D-01:** `MainMenu.tscn` é a cena inicial carregada por `Main.tscn`. Contém: título do jogo, botão "Novo Jogo" e botão "Continuar" (visível apenas se `user://character.tres` existir).
- **D-02:** "Novo Jogo" → `SceneManager.GoTo("res://Scenes/CharacterCreation.tscn")`.
- **D-03:** "Continuar" → `GameState.LoadCharacter()` → mostra um resumo do personagem salvo com botão "Entrar no Mundo" → `SceneManager.GoTo("res://Scenes/WorldScene.tscn")`. Não vai direto para WorldScene sem confirmação.
- **D-04:** Menu placeholder mínimo: apenas título + botões. Sem arte, sem animações, sem música. Expansível na Phase 8.

### Fluxo do Wizard (CharacterCreation.tscn)

- **D-05:** Wizard linear com 6 passos sequenciais, botões "Próximo" e "Voltar":
  1. Raça
  2. Classe
  3. Atributos
  4. Perícias
  5. Nome
  6. Resumo + Confirmar

- **D-06:** `CharacterCreation.tscn` é uma cena separada carregada via `SceneManager.GoTo()`. Não é overlay na Main.
- **D-07:** Header do wizard exibe "Passo N de 6: [nome da etapa]" para indicar progresso.
- **D-08:** Passo de confirmação (passo 6) é um resumo completo: raça, classe, todos os atributos, perícias, HP calculado, Defesa calculada, equipamento atribuído. Botão "Entrar no Mundo" finaliza e chama `GameState.SaveCharacter()` → `SceneManager.GoTo("res://Scenes/WorldScene.tscn")`.

### Passos do Wizard — Comportamento Específico

- **D-09:** **Passo Raça:** Lista as 4 opções (Humano, Elfo, Anão, Orc). Ao selecionar, exibe a descrição do poder racial (ex: "Determinação Humana: +2 em qualquer teste, 1x/descanso longo"). Placeholder visual = retângulo de cor sólida diferente por raça (via `PlaceholderAssets.CreateSolidColorTexture()`).

- **D-10:** **Passo Classe:** Lista as 4 classes. Ao selecionar, exibe a descrição da habilidade de classe (ex: "Golpe Poderoso: +3 dano corpo a corpo, 1x/combate"). Ao selecionar a classe, o equipamento preset é atribuído silenciosamente ao `CharacterData` no background.

- **D-11:** **Passo Atributos:** Botões +/- por atributo. Contador de pontos restantes (começa em 5) atualiza em tempo real. Restrições: mín -1, máx +3 por atributo; botões + e - desabilitados nos limites. HP e Defesa calculados por `RulesEngine` atualizam em tempo real no rodapé do passo. Cada atributo mostra uma linha de descrição curta sempre visível (ex: "Vigor — define HP máximo").

- **D-12:** **Passo Perícias:** Exibe as 2 perícias pré-selecionadas pela classe (lidas de `ClassData.AvailableSkills`). Sem escolha real — as 2 são auto-atribuídas ao selecionar a classe. A UI confirma as perícias recebidas com checkmarks. `CharacterData.SelectedSkills` é populado automaticamente.

- **D-13:** **Passo Nome:** Campo de texto (LineEdit Godot) para o nome do personagem. Botão "Próximo" desabilitado enquanto campo vazio.

### Validação e Erros

- **D-14:** Botão "Próximo" fica desabilitado enquanto o passo atual está inválido:
  - Passo Raça: sem raça selecionada
  - Passo Classe: sem classe selecionada
  - Passo Atributos: pontos restantes ≠ 0 (todos os 5 pontos devem ser distribuídos)
  - Passo Nome: campo de nome vazio
- **D-15:** Sem mensagens de erro verbais — o estado do botão comunica a invalidade.

### Equipamento Inicial (Preset por Classe)

- **D-16:** Equipamento atribuído silenciosamente quando a classe é selecionada no passo 2. Sem tela de seleção de equipamento.
- **D-17:** Stats a critério do Claude, baseados no sistema Guri. Exemplo orientativo:
  - Guerreiro: Espada (1d8) + Armadura de Couro (+2 Def)
  - Ladino: Adaga (1d4) + Couro (+2 Def)
  - Mago: Cajado (1d6) + sem armadura
  - Clérigo: Maça (1d6) + Couro (+2 Def) + Escudo (+1 Def)
- **D-18:** Resumo final (passo 6) exibe o equipamento atribuído.

### HUD e Persistência

- **D-19:** UI persistente (CanvasLayer filho de `Main.tscn`) fica **oculta** durante `MainMenu` e `CharacterCreation`. Torna-se visível ao entrar no `WorldScene`.
- **D-20:** Ao confirmar criação: `GameState.SaveCharacter()` é chamado antes de `SceneManager.GoTo(WorldScene)`. Personagem persiste imediatamente.

### Estilo Visual

- **D-21:** Funcional limpo — tema Godot padrão com paleta customizada de cores escuras/medievais. Sem pixel art customizado, sem fonte bitmap especial, sem bordas ornamentadas. UI substituível por arte real em fases posteriores.
- **D-22:** Input: mouse + teclado (padrão desktop). Campo de nome aceita teclado. Botões e seleções via clique.
- **D-23:** Placeholder do personagem = retângulo de cor sólida que muda com a raça selecionada (reutiliza `PlaceholderAssets.CreateSolidColorTexture()`).

### Claude's Discretion

- Stats exatos de equipamento por classe (dentro das orientações de D-17)
- Tamanho máximo do campo de nome (sugestão: 20 caracteres)
- Cores específicas por raça no placeholder visual
- Layout interno de cada passo (posicionamento relativo de labels, botões, preview)
- Quantidade e granularidade de scripts C# no projeto Godot (ex: um script por passo vs. um script mestre do wizard)
- Tratamento de caracteres especiais no nome (sugestão: aceitar tudo que não seja string vazia)

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Regras do Sistema Guri
- `E:\Obsidian\claude brain\rupture_broken\data\sistema-guri.md` — Referência digital completa: atributos, HP=10+Vigor, Defesa=10+armadura+escudo, raças, classes, poderes, perícias

### Projeto e Contexto
- `.planning/PROJECT.md` — Vision, constraints, decisões fechadas (Godot 4.7 C#/.NET, engine-first)
- `.planning/REQUIREMENTS.md` — CHAR-01 a CHAR-04 que esta fase cobre
- `.planning/ROADMAP.md` — Phase 3 success criteria e dependências
- `.planning/phases/01-foundation/01-CONTEXT.md` — D-05 (sem Combat.tscn, cenas separadas), D-06 (CanvasLayer UI), D-07 (GameState autoload), padrão SceneManager.GoTo()
- `.planning/phases/02-sistema-de-personagem/02-CONTEXT.md` — D-01 (CharacterData POCO), D-04 (RaceData/ClassData como objetos), D-07 (EquipmentItem), D-08 (slots começam null, Phase 3 equipa), D-10 (ClassData.AvailableSkills), D-12 (apenas metadados de poderes), D-23 (CharacterData.SelectedSkills)

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- `Scripts/Systems/GameState.cs` — `Character` (CharacterData?), `Combat` (CombatState), `SaveCharacter()`, `LoadCharacter()`, `CurrentScene`. Ponto de integração principal.
- `Scripts/Systems/SceneManager.cs` — `GoTo(string scenePath)` para transições.
- `Scripts/Systems/PlaceholderAssets.cs` — `CreateSolidColorTexture(w, h, color)` para placeholders visuais.
- `Scripts/Systems/RulesEngine.cs` — `CalculateMaxHp(CharacterData)` e `CalculateDefense(CharacterData)` para preview em tempo real.
- `Scripts/Character/CharacterData.cs` — POCO com validação de atributos; `ValidatePointTotal()` para checar soma = 5.
- `Scripts/Character/RaceData.cs` — Fábricas estáticas: `RaceData.Humano`, `.Elfo`, `.Anao`, `.Orc`.
- `Scripts/Character/ClassData.cs` — Fábricas estáticas: `ClassData.Guerreiro`, `.Ladino`, `.Mago`, `.Clerigo`. Cada um tem `AvailableSkills` com exatamente 2 perícias.
- `Scripts/Character/EquipmentItem.cs` — `{ string Name; int DefenseBonus; int DamageDie }`.
- `Scripts/Character/SkillCatalog.cs` — `SkillCatalog.All` com as 9 perícias.

### Established Patterns
- **POCO testável:** CharacterData, RulesEngine sem herança de Node. Scripts Godot (partial Node) ficam em Scenes/, C# puro em Scripts/.
- **SceneManager.GoTo:** Padrão estabelecido para todas as transições de cena.
- **GameState.Instance:** Singleton acessado via `GameState.Instance` de qualquer script.
- **Cenas existentes:** `Main.tscn`, `WorldScene.tscn`. Phase 3 adiciona `MainMenu.tscn` e `CharacterCreation.tscn`.

### Integration Points
- `Main.tscn` precisa ser ajustado para carregar `MainMenu.tscn` em vez de `WorldScene.tscn` diretamente.
- `GameState.Character` (null antes da criação) é populado e salvo ao final do wizard.
- `CombatState` em `GameState.Combat` é inicializado com `MaxHp` calculado ao confirmar criação.
- `CanvasLayer` filho de `Main.tscn` deve ter visibilidade controlada por cena.

</code_context>

<specifics>
## Specific Ideas

- Wizard flow: 6 passos com Próximo/Voltar; botão Próximo desabilitado até passo válido
- "Continuar" no menu = mostra resumo do save antes de entrar, não vai direto
- Equipamento preset por classe atribuído silenciosamente ao escolher a classe (sem tela extra)
- Placeholder visual por raça = retângulo de cor (reutiliza PlaceholderAssets existente)
- HP e Defesa calculados em tempo real no passo de atributos via RulesEngine

</specifics>

<deferred>
## Deferred Ideas

- Arte real de sprites de personagem por raça — fases posteriores
- Seleção de equipamento pelo jogador (catálogo de itens) — Out of Scope v1
- Animações de transição entre passos do wizard — Phase 8 (Demo)
- Música / SFX no menu e criação — Phase 8 (Demo)
- Progressão de nível / level-up — Out of Scope v1
- Expansão de AvailableSkills por classe para escolha real — possível revisão no backlog

</deferred>

---

*Phase: 03-cria-o-de-personagem-ui*
*Context gathered: 2026-06-23*
