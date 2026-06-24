using Godot;
using RuptureBroken.Character;
using RuptureBroken.Systems;

namespace RuptureBroken.UI;

/// <summary>
/// Script do MainMenu.tscn — ponto de entrada do jogo (D-01 a D-04).
/// Exibe título, botão Novo Jogo e botão Continuar (visível apenas se save existir).
/// Continuar mostra resumo do personagem salvo antes de entrar no mundo (D-03).
/// </summary>
public partial class MainMenuUI : Control
{
    [Export] private Label? _titleLabel;
    [Export] private Button? _btnNovoJogo;
    [Export] private Button? _btnContinuar;
    [Export] private PanelContainer? _resumoPanel;
    [Export] private Label? _resumoLabel;
    [Export] private Button? _btnEntrarMundo;

    public override void _Ready()
    {
        // Resolve nós via GetNode se não foram atribuídos via [Export] no editor
        _titleLabel     ??= GetNode<Label>("VBoxContainer/TitleLabel");
        _btnNovoJogo    ??= GetNode<Button>("VBoxContainer/BtnNovoJogo");
        _btnContinuar   ??= GetNode<Button>("VBoxContainer/BtnContinuar");
        _resumoPanel    ??= GetNode<PanelContainer>("VBoxContainer/ResumoPanel");
        _resumoLabel    ??= GetNode<Label>("VBoxContainer/ResumoPanel/VBoxResumo/ResumoLabel");
        _btnEntrarMundo ??= GetNode<Button>("VBoxContainer/ResumoPanel/VBoxResumo/BtnEntrarMundo");

        // D-19: HUD oculto durante o MainMenu
        UILayer.Instance.SetHudVisible(false);

        // D-01: Continuar visível apenas se save existir
        bool hasSave = ResourceLoader.Exists("user://character.tres");
        _btnContinuar.Visible = hasSave;

        // Resumo oculto por padrão
        _resumoPanel.Visible = false;

        // Conectar sinais com delegates tipados (Godot 4 C# best practice)
        _btnNovoJogo.Pressed    += OnNovoJogo;
        _btnContinuar.Pressed   += OnContinuar;
        _btnEntrarMundo.Pressed += OnEntrarMundo;
    }

    /// <summary>
    /// D-02: Novo Jogo navega para CharacterCreation.tscn via SceneManager.
    /// CharacterCreation.tscn é criada no Plan 03 — string de caminho passada a GoTo,
    /// sem dependência de compilação.
    /// </summary>
    private void OnNovoJogo()
    {
        SceneManager.Instance.GoTo("res://Scenes/CharacterCreation.tscn");
    }

    /// <summary>
    /// D-03: Continuar carrega o personagem salvo e exibe resumo antes de entrar no mundo.
    /// T-03-04: guard contra save corrompido/null — resumo só abre se Character não for null.
    /// </summary>
    private void OnContinuar()
    {
        GameState.Instance.LoadCharacter();

        if (GameState.Instance.Character is CharacterData c)
        {
            string resumo = BuildResumo(c);
            if (_resumoLabel != null)
                _resumoLabel.Text = resumo;
            if (_resumoPanel != null)
                _resumoPanel.Visible = true;
        }
        // Se Character for null (save corrompido), resumo não abre — falha silenciosa (T-03-04)
    }

    /// <summary>
    /// D-03: Entrar no Mundo após ver o resumo do personagem salvo.
    /// </summary>
    private void OnEntrarMundo()
    {
        UILayer.Instance.SetHudVisible(true);
        SceneManager.Instance.GoTo("res://Scenes/WorldScene.tscn");
    }

    /// <summary>
    /// Monta texto de resumo do personagem salvo para exibição no painel.
    /// </summary>
    private static string BuildResumo(CharacterData c)
    {
        string raca = c.Race?.Name ?? "—";
        string classe = c.Class?.Name ?? "—";
        string habilidade = c.Class?.Ability?.Description ?? "—";
        string poder = c.Race?.Power?.Description ?? "—";

        return $"Nome: {c.Name}\n" +
               $"Raça: {raca}  |  Classe: {classe}\n" +
               $"\nAtributos:\n" +
               $"  Força: {c.Forca:+0;-0;0}   Agilidade: {c.Agilidade:+0;-0;0}\n" +
               $"  Intelecto: {c.Intelecto:+0;-0;0}   Presença: {c.Presenca:+0;-0;0}   Vigor: {c.Vigor:+0;-0;0}\n" +
               $"\nPoder Racial: {poder}\n" +
               $"Habilidade de Classe: {habilidade}";
    }
}
