namespace Markwardt.ZombieSurvival;

/// <summary>The settings controls shared by the main menu and the pause menu.</summary>
public static class SettingsForm
{
    /// <summary>Builds the form; changes apply and save immediately.</summary>
    public static Control Build()
    {
        GameSettings settings = GameSettings.Current;
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(300, 0) };
        box.AddThemeConstantOverride("separation", 8);
        box.AddChild(Slider("Master volume", settings.MasterVolume, value =>
        {
            settings.MasterVolume = value;
            settings.Apply();
            settings.Save();
        }));
        box.AddChild(Slider("Music volume", settings.MusicVolume, value =>
        {
            settings.MusicVolume = value;
            settings.Save();
        }));
        box.AddChild(Check("Fullscreen", settings.Fullscreen, value =>
        {
            settings.Fullscreen = value;
            settings.Apply();
            settings.Save();
        }));
        box.AddChild(Check("Screen shake", settings.ScreenShake, value =>
        {
            settings.ScreenShake = value;
            settings.Save();
        }));
        box.AddChild(Check("Speech bubbles", settings.Barks, value =>
        {
            settings.Barks = value;
            settings.Save();
        }));
        return box;
    }

    private static Control Slider(string text, float value, Action<float> changed)
    {
        HBoxContainer row = new();
        Label label = UiKit.Label(text, 13);
        label.CustomMinimumSize = new Vector2(110, 0);
        row.AddChild(label);
        HSlider slider = new() { MinValue = 0, MaxValue = 1, Step = 0.05, Value = value, CustomMinimumSize = new Vector2(170, 18), SizeFlagsVertical = Control.SizeFlags.ShrinkCenter };
        slider.ValueChanged += v => changed((float)v);
        row.AddChild(slider);
        return row;
    }

    private static Control Check(string text, bool value, Action<bool> changed)
    {
        CheckBox check = new() { Text = text, ButtonPressed = value, FocusMode = Control.FocusModeEnum.None };
        check.AddThemeFontSizeOverride("font_size", 13);
        check.Toggled += pressed => changed(pressed);
        return check;
    }
}
