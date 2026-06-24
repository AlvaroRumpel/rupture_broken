# Phase 3: Criação de Personagem UI - Discussion Log

> **Audit trail only.** Do not use as input to planning, research, or execution agents.
> Decisions are captured in CONTEXT.md — this log preserves the alternatives considered.

**Date:** 2026-06-23
**Phase:** 03-criação-de-personagem-ui
**Areas discussed:** Fluxo de Navegação, Distribuição de Atributos, Equipamento Inicial, Estilo Visual, Validação e Erros, Comportamento do Continuar, HUD durante Criação, Nome do Personagem

---

## Fluxo de Navegação

| Option | Description | Selected |
|--------|-------------|----------|
| Wizard linear | Passos sequenciais com Próximo/Voltar. Preview de HP/Defesa no rodapé. | ✓ |
| Tela única scrollable | Todas as seções na mesma tela. | |

**User's choice:** Wizard linear

---

| Option | Description | Selected |
|--------|-------------|----------|
| Resumo completo | Passo final exibe tudo: raça, classe, atributos, perícias, HP/Defesa, equipamento. | ✓ |
| Confirmação simples | Só botão Confirmar, sem resumo. | |

**User's choice:** Resumo completo com botão "Entrar no Mundo"

---

| Option | Description | Selected |
|--------|-------------|----------|
| Cena separada via SceneManager | CharacterCreation.tscn via SceneManager.GoTo(). | ✓ |
| Overlay/Panel na Main | CanvasLayer ou Control dentro de Main.tscn. | |

**User's choice:** Cena separada

---

| Option | Description | Selected |
|--------|-------------|----------|
| Direto na Criação | Main.tscn detecta sem save → vai direto para CharacterCreation. | |
| Menu Principal primeiro | Tela de menu com Novo Jogo e Continuar. | ✓ |

**User's choice:** Menu principal placeholder mínimo como ponto de entrada

---

| Option | Description | Selected |
|--------|-------------|----------|
| Placeholder mínimo | Título + botões. Sem arte/animações. | ✓ |
| Já polido em Phase 3 | Menu com arte, animação, logo. | |

**User's choice:** Placeholder mínimo

---

## Distribuição de Atributos

| Option | Description | Selected |
|--------|-------------|----------|
| Botões +/- por atributo | Contador de pontos restantes em tempo real. Botões desabilitados nos limites. | ✓ |
| SpinBox/Input numérico | Campo numérico editável por atributo. | |

**User's choice:** Botões +/- com contador visual

---

| Option | Description | Selected |
|--------|-------------|----------|
| Tooltip ao passar o mouse | Descrição só aparece no hover. | |
| Descrição sempre visível | Uma linha de descrição ao lado de cada atributo. | ✓ |
| Sem descrição | Só o nome do atributo. | |

**User's choice:** Descrição sempre visível (uma linha curta por atributo)

---

| Option | Description | Selected |
|--------|-------------|----------|
| Sim, descrição do poder ao selecionar | Ao clicar raça/classe, aparece texto do poder. | ✓ |
| Só o nome, sem descrição | Lista simples de nomes. | |

**User's choice:** Mostrar descrição do poder racial/habilidade ao selecionar

---

| Option | Description | Selected |
|--------|-------------|----------|
| Mostrar as 2 pré-selecionadas | Perícias auto-atribuídas pela classe, UI confirma. | ✓ |
| Expandir para escolha real | Aumentar AvailableSkills para 3-4, jogador escolhe 2. | |

**User's choice:** Mostrar as 2 pré-selecionadas (sem escolha real)
**Notes:** Cada classe já tem exatamente 2 perícias no código Phase 2, então não há escolha real a fazer.

---

## Equipamento Inicial

| Option | Description | Selected |
|--------|-------------|----------|
| Preset silencioso por classe | Equipamento atribuído ao selecionar classe, sem tela extra. | ✓ |
| Escolha pelo jogador | Passo extra de seleção de arma/armadura. | |

**User's choice:** Preset silencioso por classe

---

| Option | Description | Selected |
|--------|-------------|----------|
| Critério do Claude | Claude define stats razoáveis baseados no sistema Guri. | ✓ |
| Quero definir agora | Usuário especifica dado de dano e bônus de Defesa por classe. | |

**User's choice:** Critério do Claude

---

| Option | Description | Selected |
|--------|-------------|----------|
| Sim, no resumo | Resumo final inclui linha de equipamento atribuído. | ✓ |
| Não, silencioso | Equipamento não aparece na UI. | |

**User's choice:** Sim, mostrar no resumo

---

## Estilo Visual

| Option | Description | Selected |
|--------|-------------|----------|
| Funcional limpo | UI padrão Godot com paleta de cores escuras/medievais. Sem arte custom. | ✓ |
| Pixel art estilizado | Tema custom com bordas pixel art e fonte bitmap. | |

**User's choice:** Funcional limpo

---

| Option | Description | Selected |
|--------|-------------|----------|
| Retângulo colorido por raça | PlaceholderAssets.CreateSolidColorTexture() por raça. | ✓ |
| Sem placeholder visual | Só texto e botões. | |

**User's choice:** Retângulo de cor sólida por raça

---

| Option | Description | Selected |
|--------|-------------|----------|
| Sim, indicador de passo | Header: "Passo N de 6: [nome da etapa]" | ✓ |
| Só o título da etapa | Apenas nome da etapa, sem numeração. | |

**User's choice:** Indicador de passo visível

---

| Option | Description | Selected |
|--------|-------------|----------|
| Mouse + teclado | Clique nos botões, campo de nome aceita teclado. | ✓ |
| Teclado/gamepad prioritário | Tab/setas para navegar, Enter para selecionar. | |

**User's choice:** Mouse + teclado

---

## Validação e Erros

| Option | Description | Selected |
|--------|-------------|----------|
| Botão Próximo desabilitado | Cinza/inativo enquanto passo inválido. Sem mensagem verbal. | ✓ |
| Mensagem de erro ao tentar | Botão sempre ativo; mensagem inline ao clicar. | |

**User's choice:** Botão desabilitado enquanto inválido

---

## Comportamento do Continuar

| Option | Description | Selected |
|--------|-------------|----------|
| Vai direto para WorldScene | LoadCharacter() → GoTo(WorldScene). | |
| Mostra personagem antes de confirmar | Resumo do save com botão "Entrar no Mundo". | ✓ |

**User's choice:** Mostrar resumo do personagem salvo antes de entrar no WorldScene

---

## HUD durante Criação

| Option | Description | Selected |
|--------|-------------|----------|
| Não, só no WorldScene | CanvasLayer oculto durante CharacterCreation e MainMenu. | ✓ |
| Sim, sempre visível | CanvasLayer sempre renderizado. | |

**User's choice:** HUD oculto durante criação e menu; visível só no WorldScene

---

## Nome do Personagem

| Option | Description | Selected |
|--------|-------------|----------|
| Primeiro passo | Passo 1 = só campo de nome. | |
| Último passo antes do resumo | Nome aparece no passo 5 (antes do passo 6 de resumo). | ✓ |

**User's choice:** Nome no passo 5 (após raça, classe, atributos, perícias)

---

## Claude's Discretion

- Stats exatos de equipamento por classe
- Tamanho máximo do campo de nome
- Cores específicas por raça no placeholder
- Layout interno de cada passo
- Granularidade de scripts C# no wizard

## Deferred Ideas

- Arte real de sprites por raça
- Seleção de equipamento pelo jogador
- Animações de transição
- Música/SFX
- Expansão de AvailableSkills para escolha real
