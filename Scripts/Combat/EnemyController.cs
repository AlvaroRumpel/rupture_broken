using Godot;
using RuptureBroken.Systems;

namespace RuptureBroken.Combat;

public partial class EnemyController : CharacterBody2D
{
    // Signal SEM payload — Godot C# não suporta tipos customizados não-GodotObject (Pitfall 1)
    // WorldScene acessa _enemy.Data diretamente via referência ao nó
    [Signal] public delegate void CombatTriggeredEventHandler();

    [Export] public float AggroRadius { get; set; } = 128.0f; // ~2 tiles (D-06, exportável)

    public EnemyData Data { get; private set; } = EnemyData.Fraco; // D-07, stats Fraco

    private bool _combatStarted = false;

    public override void _Ready()
    {
        var sprite = GetNode<Sprite2D>("Sprite2D");
        // Retângulo vermelho placeholder (D-05)
        sprite.Texture = PlaceholderAssets.CreateSolidColorTexture(32, 48, new Color(1f, 0.2f, 0.2f));
        // Pivot y-sort nos "pés" do sprite 32x48 (Pitfall 3, D-13)
        sprite.Position = new Vector2(0, -24);

        // Configura a CircleShape2D da AggroArea com o raio exportável
        var shape = GetNode<CollisionShape2D>("AggroArea/CollisionShape2D");
        shape.Shape = new CircleShape2D { Radius = AggroRadius };
    }

    // Handler do signal body_entered da AggroArea
    // Conectado por nome no WorldScene.tscn (Plan 03)
    private void OnAggroAreaBodyEntered(Node2D body)
    {
        if (_combatStarted) return;
        // Guard: somente CharacterBody2D (o player) dispara combate — T-04-03
        if (body is not CharacterBody2D) return;

        _combatStarted = true; // impede re-trigger em loop — T-04-04
        EmitSignal(SignalName.CombatTriggered); // SEM payload — Pitfall 1
    }
}
