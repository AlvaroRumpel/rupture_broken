using Godot;
using RuptureBroken.Systems;

namespace RuptureBroken.Combat;

public partial class EnemyController : CharacterBody2D
{
    // Signal SEM payload — Godot C# não suporta tipos customizados não-GodotObject (Pitfall 1)
    // WorldScene acessa _enemy.Data diretamente via referência ao nó
    [Signal] public delegate void CombatTriggeredEventHandler();

    /// <summary>Tier de dificuldade do inimigo — configurável via [Export] no editor (D-12 a D-15).</summary>
    private EnemyTier _tier = EnemyTier.Fraco;
    [Export] public EnemyTier Tier
    {
        get => _tier;
        set { _tier = value; Data = EnemyData.ForTier(value); } // CR-01: auto-sincroniza Data ao mudar Tier
    }

    [Export] public float AggroRadius { get; set; } = 128.0f; // ~2 tiles (D-06, exportável)

    public EnemyData Data { get; private set; } = EnemyData.Fraco; // D-07, stats por tier

    private bool _combatStarted = false;

    public override void _Ready()
    {
        // Stats corretos para o tier (D-12 a D-15)
        Data = EnemyData.ForTier(Tier);

        var sprite = GetNode<Sprite2D>("Sprite2D");
        // Sprite real CC0 (D-02); diferenciação por tier via Modulate (D-03)
        sprite.Texture = GD.Load<Texture2D>("res://Assets/Sprites/enemy.png");
        sprite.Modulate = GetTierColor(Tier);
        // Pivot y-sort nos "pés" do sprite 32x48 (Pitfall 3, D-13)
        sprite.Position = new Vector2(0, -24);

        // Configura a CircleShape2D da AggroArea com o raio exportável
        var shape = GetNode<CollisionShape2D>("AggroArea/CollisionShape2D");
        shape.Shape = new CircleShape2D { Radius = AggroRadius };
    }

    private static Color GetTierColor(EnemyTier tier) => tier switch
    {
        EnemyTier.Fraco => new Color(1f, 0.4f, 0.4f),   // vermelho claro
        EnemyTier.Medio => new Color(1f, 0.6f, 0.2f),   // laranja
        EnemyTier.Forte => new Color(0.6f, 0.1f, 0.1f), // vermelho escuro
        EnemyTier.Chefe => new Color(0.5f, 0.1f, 0.8f), // roxo
        _               => new Color(1f, 0.4f, 0.4f)
    };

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
