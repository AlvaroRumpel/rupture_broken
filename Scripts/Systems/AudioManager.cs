using System.Collections.Generic;
using Godot;

namespace RuptureBroken.Systems;

/// <summary>
/// Autoload singleton que centraliza reprodução de SFX via pool de AudioStreamPlayer (D-21).
/// Pool de 8 players evita cortes quando múltiplos sons disparam simultaneamente (ex: 3 inimigos na mesma rodada).
/// Uso: <c>AudioManager.Play("res://Assets/Audio/hit.wav");</c>
/// Sem música de fundo — apenas SFX pontuais (D-20).
/// </summary>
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
            // Quando o player termina de tocar, retorna ao pool automaticamente
            player.Finished += () => _available.Add(player);
            _available.Add(player);
        }

        GD.Print("AudioManager initialized (pool size: 8)");
    }

    /// <summary>
    /// Enfileira um SFX para reprodução. Thread-safe do ponto de vista do jogo:
    /// chamada no thread principal do Godot antes do _Process drenar a queue.
    /// </summary>
    /// <param name="path">Caminho res:// do arquivo de áudio (ex: "res://Assets/Audio/hit.wav").</param>
    public static void Play(string path)
    {
        if (Instance != null)
            Instance._queue.Enqueue(path);
    }

    /// <summary>
    /// Drena a queue de SFX a cada frame: retira um item e atribui a um AudioStreamPlayer livre.
    /// Se o pool estiver esgotado, o SFX aguarda o próximo frame.
    /// </summary>
    public override void _Process(double delta)
    {
        while (_queue.Count > 0 && _available.Count > 0)
        {
            var player = _available[0];
            _available.RemoveAt(0);
            player.Stream = GD.Load<AudioStream>(_queue.Dequeue());
            player.Play();
        }
    }
}
