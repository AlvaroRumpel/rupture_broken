using Godot;

namespace RuptureBroken.UI;

/// <summary>
/// Label flutuante animado via Tween para feedback visual de combate.
/// Sobe ~50px e faz fade-out em ~0.5s, depois se auto-remove via QueueFree.
/// Cores fiel a D-12, D-13, D-15 do CONTEXT.md.
/// </summary>
public partial class FloatingLabel : Label
{
    // ----- Paleta de cores (D-12, D-13, D-15) -----

    /// <summary>Dano causado ao inimigo — amarelo (D-12).</summary>
    public static readonly Color DamageToEnemy = new Color(1f, 0.85f, 0.2f);

    /// <summary>Dano recebido pelo jogador — vermelho (D-12).</summary>
    public static readonly Color DamageToPlayer = new Color(0.9f, 0.2f, 0.2f);

    /// <summary>Crítico — dourado (D-12, D-13).</summary>
    public static readonly Color Crit = new Color(1f, 0.78f, 0f);

    /// <summary>MISS — cinza (D-13).</summary>
    public static readonly Color Miss = new Color(0.7f, 0.7f, 0.7f);

    /// <summary>Auto-dano por falha crítica (Natural 1) — laranja (D-15).</summary>
    public static readonly Color SelfDamage = new Color(1f, 0.5f, 0.1f);

    /// <summary>Cura — verde.</summary>
    public static readonly Color Heal = new Color(0.3f, 0.9f, 0.3f);

    // ----- Fábrica -----

    /// <summary>
    /// Cria um FloatingLabel no mundo, animando posição e modulate via Tween.
    /// O label é adicionado como filho de <paramref name="parent"/> e se auto-remove após a animação.
    /// </summary>
    /// <param name="parent">Node2D do mundo que receberá o label como filho.</param>
    /// <param name="text">Texto exibido (ex: "-8", "MISS", "CRÍTICO").</param>
    /// <param name="color">Cor do texto (use as constantes estáticas desta classe).</param>
    /// <param name="worldPos">Posição global de referência (geralmente centro do alvo).</param>
    /// <param name="large">Se true, usa fonte maior (críticos — D-13).</param>
    /// <returns>A instância do FloatingLabel criada.</returns>
    public static FloatingLabel Spawn(Node parent, string text, Color color, Vector2 worldPos, bool large = false)
    {
        var label = new FloatingLabel
        {
            Text = text,
            Modulate = color,
        };

        // Pitfall 6: ProcessModeEnum.Always para não pausar se o jogo estiver pausado
        label.ProcessMode = ProcessModeEnum.Always;

        // Tamanho da fonte: crítico maior (D-13), padrão menor
        if (large)
            label.AddThemeFontSizeOverride("font_size", 28);
        else
            label.AddThemeFontSizeOverride("font_size", 16);

        // Posicionar acima e levemente à esquerda do alvo
        label.GlobalPosition = worldPos + new Vector2(-20, -40);

        parent.AddChild(label);

        // Animação: sobe 50px e faz fade-out em 0.5s (D-12)
        var end = label.GlobalPosition + new Vector2(0, -50);
        var t = label.CreateTween();
        t.TweenProperty(label, "global_position", end, 0.5f);
        // A4: animar modulate completo (não sub-property) para evitar falha de path
        t.Parallel().TweenProperty(label, "modulate", new Color(color.R, color.G, color.B, 0f), 0.5f);
        t.TweenCallback(Callable.From(label.QueueFree));

        return label;
    }

    // ----- Conveniência -----

    /// <summary>
    /// Escolhe texto e cor a partir do resultado de um ataque e dispara o FloatingLabel correspondente.
    /// Rolagem do d20 NUNCA é exibida — apenas o outcome (D-20/D-23: rolagem oculta).
    /// Para cura, o chamador deve usar <see cref="Spawn"/> diretamente com a cor <see cref="Heal"/>.
    /// </summary>
    /// <param name="worldParent">Node2D pai no mundo (coordenadas de mundo).</param>
    /// <param name="worldPos">Posição global do alvo.</param>
    /// <param name="amount">Quantidade de dano (valor absoluto positivo).</param>
    /// <param name="isCrit">True se foi crítico (20 natural — dano dobrado).</param>
    /// <param name="isMiss">True se o ataque errou.</param>
    /// <param name="isSelfDamage">True se foi auto-dano por falha crítica (1 natural — D-15).</param>
    /// <param name="targetIsPlayer">True se o alvo é o jogador; false se é o inimigo.</param>
    public static void ShowAttack(Node worldParent, Vector2 worldPos, int amount,
        bool isCrit, bool isMiss, bool isSelfDamage, bool targetIsPlayer)
    {
        if (isMiss)
        {
            Spawn(worldParent, "MISS", Miss, worldPos);
            return;
        }

        if (isSelfDamage)
        {
            Spawn(worldParent, "-" + amount, SelfDamage, worldPos);
            return;
        }

        // Escolher cor base: crítico dourado, senão vermelho (jogador) ou amarelo (inimigo)
        var color = isCrit ? Crit : (targetIsPlayer ? DamageToPlayer : DamageToEnemy);
        Spawn(worldParent, "-" + amount, color, worldPos, large: isCrit);
    }
}
