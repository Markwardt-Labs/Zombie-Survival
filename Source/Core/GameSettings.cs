namespace Markwardt.ZombieSurvival;

/// <summary>User preferences, stored in user://settings.json.</summary>
public sealed class GameSettings
{
    private static GameSettings? current;

    private static DisplayServer.WindowMode modeBeforeFullscreen = DisplayServer.WindowMode.Windowed;

    public static GameSettings Current => current ??= Load();

    public float MasterVolume { get; set; } = 0.8f;

    public float MusicVolume { get; set; } = 0.6f;

    public bool Fullscreen { get; set; }

    public bool ScreenShake { get; set; } = true;

    /// <summary>Gets or sets whether survivors, enemies and traders show short speech bubbles.</summary>
    public bool Barks { get; set; } = true;

    public string PlayerName { get; set; } = "Survivor";

    public string LastAddress { get; set; } = "127.0.0.1";

    public int Port { get; set; } = 7777;

    /// <summary>Gets or sets the character look, in the form <see cref="SurvivorLook.Encode"/> writes.</summary>
    public string Look { get; set; } = new SurvivorLook().Encode();

    /// <summary>Gets or sets whether the player has been through character creation.</summary>
    public bool CharacterCreated { get; set; }

    /// <summary>Gets the saved character look.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public SurvivorLook Appearance
    {
        get => SurvivorLook.Decode(Look);
        set => Look = value.Encode();
    }

    /// <summary>Applies volume and window settings to the engine.</summary>
    public void Apply()
    {
        int bus = AudioServer.GetBusIndex("Master");
        AudioServer.SetBusVolumeDb(bus, Mathf.LinearToDb(Math.Max(0.0001f, MasterVolume)));
        DisplayServer.WindowMode? mode = WindowModeToApply(Fullscreen, DisplayServer.WindowGetMode());
        if (mode != null)
        {
            DisplayServer.WindowSetMode(mode.Value);
        }
    }

    /// <summary>Works out whether the window mode has to change for the fullscreen setting; null means leave it alone, so a window the player maximized stays maximized.</summary>
    public static DisplayServer.WindowMode? WindowModeToApply(bool fullscreen, DisplayServer.WindowMode current)
    {
        bool isFullscreen = current is DisplayServer.WindowMode.Fullscreen or DisplayServer.WindowMode.ExclusiveFullscreen;
        if (fullscreen && !isFullscreen)
        {
            modeBeforeFullscreen = current;
            return DisplayServer.WindowMode.Fullscreen;
        }

        return !fullscreen && isFullscreen ? modeBeforeFullscreen : null;
    }

    /// <summary>Writes the settings to disk.</summary>
    public void Save()
    {
        using FileAccess? file = FileAccess.Open("user://settings.json", FileAccess.ModeFlags.Write);
        file?.StoreString(JsonSerializer.Serialize(this));
    }

    private static GameSettings Load()
    {
        if (FileAccess.FileExists("user://settings.json"))
        {
            try
            {
                using FileAccess file = FileAccess.Open("user://settings.json", FileAccess.ModeFlags.Read);
                return JsonSerializer.Deserialize<GameSettings>(file.GetAsText()) ?? new GameSettings();
            }
            catch (JsonException)
            {
                return new GameSettings();
            }
        }

        return new GameSettings();
    }
}
