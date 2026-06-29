using Godot;

namespace RuptureBroken.Systems;

/// <summary>
/// I/O de arquivo Godot (FileAccess) por slot + flag de primeira execução.
/// Delega toda a serialização/desserialização a SaveSerializer (POCO testável).
/// Cobre T-08-01: ValidateSlot antes de string.Format bloqueia path traversal por índice.
/// </summary>
public static class SaveManager
{
    private const string SlotPath = "user://save_slot_{0}.json";
    private const string FirstLaunchPath = "user://first_launch.json";

    /// <summary>Retorna true se o arquivo de save para o slot existe no disco.</summary>
    public static bool SlotExists(int slot)
    {
        SaveSerializer.ValidateSlot(slot);
        return FileAccess.FileExists(string.Format(SlotPath, slot));
    }

    /// <summary>Serializa SaveData e grava no arquivo do slot indicado.</summary>
    public static void Save(int slot, SaveData data)
    {
        SaveSerializer.ValidateSlot(slot);
        using var f = FileAccess.Open(string.Format(SlotPath, slot), FileAccess.ModeFlags.Write);
        f.StoreString(SaveSerializer.Serialize(data));
    }

    /// <summary>
    /// Lê e desserializa o save do slot indicado.
    /// Retorna null se o arquivo não existir ou se o JSON estiver corrompido (T-08-02).
    /// </summary>
    public static SaveData? Load(int slot)
    {
        SaveSerializer.ValidateSlot(slot);
        var path = string.Format(SlotPath, slot);
        if (!FileAccess.FileExists(path))
            return null;
        using var f = FileAccess.Open(path, FileAccess.ModeFlags.Read);
        return SaveSerializer.Deserialize(f.GetAsText());
    }

    /// <summary>
    /// Retorna false se o arquivo first_launch.json não existir ainda.
    /// Retorna true se existir e contiver "true".
    /// </summary>
    public static bool FirstLaunchSeen()
    {
        if (!FileAccess.FileExists(FirstLaunchPath))
            return false;
        using var f = FileAccess.Open(FirstLaunchPath, FileAccess.ModeFlags.Read);
        return f.GetAsText().Contains("true");
    }

    /// <summary>Grava a flag de primeira execução para marcar que o jogador já viu a tela inicial.</summary>
    public static void MarkFirstLaunchSeen()
    {
        using var f = FileAccess.Open(FirstLaunchPath, FileAccess.ModeFlags.Write);
        f.StoreString("{\"seen\":true}");
    }
}
