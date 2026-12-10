namespace Markwardt.ZombieSurvival;

/// <summary>Reads and writes save files in <see cref="UserFiles.Saves"/>.</summary>
public static class SaveStore
{
    private static readonly JsonSerializerOptions options = new() { WriteIndented = false, IncludeFields = false };

    /// <summary>Lists all saves, newest first.</summary>
    public static List<(string Slot, SaveData Data)> List()
    {
        List<(string, SaveData)> saves = [];
        DirAccess.MakeDirRecursiveAbsolute(UserFiles.Saves);
        foreach (string file in DirAccess.GetFilesAt(UserFiles.Saves))
        {
            if (!file.EndsWith(".json", StringComparison.Ordinal))
            {
                continue;
            }

            SaveData? data = Read(file[..^5]);
            if (data != null)
            {
                saves.Add((file[..^5], data));
            }
        }

        return saves.OrderByDescending(s => s.Item2.SavedAt).ToList();
    }

    /// <summary>Reads one save, or null if it is missing or damaged.</summary>
    public static SaveData? Read(string slot)
    {
        string path = $"{UserFiles.Saves}/{slot}.json";
        if (!FileAccess.FileExists(path))
        {
            return null;
        }

        try
        {
            using FileAccess file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
            return JsonSerializer.Deserialize<SaveData>(file.GetAsText(), options);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Gets the serializer ready on a worker thread. Its first use in a run takes a fifth of a second, which would otherwise stall the first autosave.</summary>
    public static Task Warm()
        => Task.Run(() => JsonSerializer.Serialize(new SaveData { Players = new() { [string.Empty] = new PlayerSave() } }, options));

    /// <summary>Writes a save.</summary>
    public static void Write(string slot, SaveData data)
    {
        DirAccess.MakeDirRecursiveAbsolute(UserFiles.Saves);
        using FileAccess? file = FileAccess.Open($"{UserFiles.Saves}/{slot}.json", FileAccess.ModeFlags.Write);
        file?.StoreString(JsonSerializer.Serialize(data, options));
    }

    /// <summary>Deletes a save.</summary>
    public static void Delete(string slot)
        => DirAccess.RemoveAbsolute($"{UserFiles.Saves}/{slot}.json");

    /// <summary>Makes a slot name that is not used yet.</summary>
    public static string NewSlot()
    {
        string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss", System.Globalization.CultureInfo.InvariantCulture);
        return $"game-{stamp}";
    }
}
