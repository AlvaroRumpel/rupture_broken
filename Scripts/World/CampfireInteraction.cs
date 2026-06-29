using Godot;
using RuptureBroken.Systems;

namespace RuptureBroken.World;

/// <summary>
/// Fogueira diegética de descanso longo (REST-01, D-11/D-12).
/// Quando o player entra no raio da Area2D, exibe o prompt "E — Descansar".
/// Pressionar E executa RulesEngine.RestLong e salva o slot ativo.
///
/// Guard: descanso ignorado se combate estiver ativo (T-08-07).
///
/// Nós filhos esperados na cena:
///   Area2D (com CollisionShape2D circular raio ~40px)
///   Label  "Prompt" (texto "E — Descansar")
/// </summary>
public partial class CampfireInteraction : Node2D
{
    private Label _prompt = null!;
    private bool _playerNear = false;

    public override void _Ready()
    {
        _prompt = GetNode<Label>("Prompt");
        _prompt.Visible = false;

        var area = GetNode<Area2D>("Area2D");
        area.BodyEntered += body =>
        {
            if (body.Name == "Player")
            {
                _playerNear = true;
                _prompt.Visible = true;
            }
        };
        area.BodyExited += body =>
        {
            if (body.Name == "Player")
            {
                _playerNear = false;
                _prompt.Visible = false;
            }
        };
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_playerNear && @event.IsActionPressed("interact"))
        {
            if (GameState.Instance.Combat.IsInCombat) return;   // guard T-08-07
            if (GameState.Instance.Character is null) return;
            RulesEngine.RestLong(GameState.Instance.Combat, GameState.Instance.Character);
            GameState.Instance.SaveCurrentSlot();               // persiste HP recuperado
            GD.Print("Descanso longo realizado.");
        }
    }
}
