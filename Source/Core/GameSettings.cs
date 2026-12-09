namespace Markwardt.ZombieSurvival;

/// <summary>User preferences, stored in <see cref="UserFiles.Settings"/>.</summary>
public sealed class GameSettings
{
    private static GameSettings? current;

    private static DisplayServer.WindowMode modeBeforeFullscreen = DisplayServer.WindowMode.Windowed;

    private static bool windowSized;

    public static GameSettings Current => current ??= Load();

    public float MasterVolume { get; set; } = 0.8f;

    /// <summary>Gets or sets the volume of the ambience beds, from 0 to 1.</summary>
    public float MusicVolume { get; set; } = 0.6f;

    /// <summary>Gets or sets the volume of the adaptive score on the Music bus, from 0 to 1. A settings file from before the score existed gets the default.</summary>
    public float ScoreVolume { get; set; } = 0.5f;

    /// <summary>Gets or sets the volume of sound effects, from 0 to 1.</summary>
    public float EffectsVolume { get; set; } = 0.8f;

    public bool Fullscreen { get; set; }

    /// <summary>Gets or sets whether the display waits for the screen refresh.</summary>
    public bool Vsync { get; set; } = true;

    /// <summary>The window widths the player can pick, in pixels; the height follows at 16 to 9.</summary>
    public static readonly int[] WindowWidths = [960, 1280, 1600, 1920];

    /// <summary>Gets or sets the window width in pixels, or 0 to leave the window as the project sets it.</summary>
    public int WindowWidth { get; set; }

    public bool ScreenShake { get; set; } = true;

    /// <summary>Gets or sets the interface scale in percent, one of <see cref="UiScale.Steps"/>.</summary>
    public int UiScalePercent { get; set; } = 100;

    /// <summary>Gets or sets whether screen flashes are weakened or dropped.</summary>
    public bool ReduceFlashing { get; set; }

    /// <summary>Gets or sets whether interface text is two sizes larger.</summary>
    public bool LargeText { get; set; }

    /// <summary>Gets or sets whether the action marker over an interaction target gets a bordered, near solid plate.</summary>
    public bool HighContrastPrompts { get; set; }

    /// <summary>Gets or sets whether the action marker also names the actions in small text above its icons.</summary>
    public bool ActionLabels { get; set; }

    /// <summary>Gets or sets whether markers that tell manned and unmanned apart by color also use a shape and a color that red-green color blindness keeps apart.</summary>
    public bool ColorblindMarkers { get; set; }

    /// <summary>Gets or sets whether key names are shown on the action marker and in the pause menu.</summary>
    public bool ShowKeyHints { get; set; } = true;

    /// <summary>Gets or sets the changed key bindings by action name, as key names; actions left at their defaults are not listed.</summary>
    public Dictionary<string, string[]>? Keys { get; set; } = [];

    /// <summary>Gets or sets whether survivors, enemies and traders show short speech bubbles.</summary>
    public bool Barks { get; set; } = true;

    /// <summary>Gets or sets whether the small notes in the top left corner show: a location the player has just learned, the dead growing quieter. The name stays as it was saved.</summary>
    public bool LocationNotices { get; set; } = true;

    /// <summary>Gets or sets how fast the words of a conversation are typed out. A settings file from before talks existed has none and gets normal speed.</summary>
    public DialogueSpeed DialogueSpeed { get; set; } = DialogueSpeed.Normal;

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

    /// <summary>Applies volume and window settings to the engine. The saved window size is only applied the first time, so a window the player resized by hand is left alone afterwards.</summary>
    public void Apply()
    {
        AudioBuses.Ensure();
        AudioBuses.SetVolume("Master", MasterVolume);
        AudioBuses.SetVolume(AudioBuses.Effects, EffectsVolume);
        AudioBuses.SetVolume(AudioBuses.Music, ScoreVolume);
        DisplayServer.WindowSetVsyncMode(Vsync ? DisplayServer.VSyncMode.Enabled : DisplayServer.VSyncMode.Disabled);
        DisplayServer.WindowMode? mode = WindowModeToApply(Fullscreen, DisplayServer.WindowGetMode());
        if (mode != null)
        {
            DisplayServer.WindowSetMode(mode.Value);
        }

        if (!windowSized)
        {
            windowSized = true;
            ApplyWindowSize();
        }
    }

    /// <summary>Resizes the window to the saved width when it is a plain window.</summary>
    public void ApplyWindowSize()
    {
        if (WindowWidth <= 0 || DisplayServer.WindowGetMode() != DisplayServer.WindowMode.Windowed)
        {
            return;
        }

        Vector2I size = WindowSizeFor(WindowWidth);
        if (DisplayServer.WindowGetSize() != size)
        {
            DisplayServer.WindowSetSize(size);
        }
    }

    /// <summary>Returns the window size for a width at 16 to 9.</summary>
    public static Vector2I WindowSizeFor(int width)
        => new(width, width * 9 / 16);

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
        DirAccess.MakeDirRecursiveAbsolute(UserFiles.Folder);
        using FileAccess? file = FileAccess.Open(UserFiles.Settings, FileAccess.ModeFlags.Write);
        file?.StoreString(JsonSerializer.Serialize(this));
    }

    private static GameSettings Load()
    {
        if (FileAccess.FileExists(UserFiles.Settings))
        {
            try
            {
                using FileAccess file = FileAccess.Open(UserFiles.Settings, FileAccess.ModeFlags.Read);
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
