namespace Markwardt.ZombieSurvival;

/// <summary>The settings controls shared by the main menu and the pause menu: sound, display, accessibility and the key bindings in a scrolling list. Changes apply and save immediately.</summary>
public sealed partial class SettingsForm : VBoxContainer
{
    private static readonly float chromeHeight = 84f;

    private readonly ScrollContainer scroll = new() { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, FollowFocus = true };

    private readonly VBoxContainer body = new();

    private readonly List<Button> scaleButtons = [];

    private Label? controlsHeading;

    private Button? sizeButton;

    private readonly bool embedded;

    private SettingsForm(bool embedded)
    {
        this.embedded = embedded;
        GameSettings settings = GameSettings.Current;
        body.CustomMinimumSize = new Vector2(embedded ? 0 : 322, 0);
        body.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        if (embedded)
        {
            SizeFlagsVertical = SizeFlags.ExpandFill;
            scroll.SizeFlagsVertical = SizeFlags.ExpandFill;
            scroll.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            scroll.CustomMinimumSize = new Vector2(0, 60);
        }

        body.AddThemeConstantOverride("separation", 3);
        scroll.AddChild(body);
        AddChild(scroll);
        Heading("Sound");
        body.AddChild(Slider("Master volume", settings.MasterVolume, value =>
        {
            settings.MasterVolume = value;
            settings.Apply();
            settings.Save();
        }));
        body.AddChild(Slider("Music volume", settings.ScoreVolume, value =>
        {
            settings.ScoreVolume = value;
            settings.Apply();
            settings.Save();
        }));
        body.AddChild(Slider("Ambience volume", settings.MusicVolume, value =>
        {
            settings.MusicVolume = value;
            settings.Save();
        }));
        body.AddChild(Slider("Effects volume", settings.EffectsVolume, value =>
        {
            settings.EffectsVolume = value;
            settings.Apply();
            settings.Save();
        }));
        Heading("Display");
        HFlowContainer screen = Toggles();
        screen.AddChild(UiKit.Check("Fullscreen", settings.Fullscreen, value =>
        {
            settings.Fullscreen = value;
            settings.Apply();
            settings.Save();
        }));
        screen.AddChild(UiKit.Check("Vsync", settings.Vsync, value =>
        {
            settings.Vsync = value;
            settings.Apply();
            settings.Save();
        }));
        body.AddChild(WindowSizeRow(settings));
        body.AddChild(ScaleRow(settings));
        Heading("Accessibility");
        HFlowContainer access = Toggles();
        access.AddChild(UiKit.Check("Screen shake", settings.ScreenShake, value => Change(settings, () => settings.ScreenShake = value)));
        access.AddChild(UiKit.Check("Reduce screen flashing", settings.ReduceFlashing, value => Change(settings, () => settings.ReduceFlashing = value)));
        access.AddChild(UiKit.Check("Larger text", settings.LargeText, value =>
        {
            Change(settings, () => settings.LargeText = value);
            UiKit.ApplyTextSize();
        }));
        access.AddChild(UiKit.Check("Solid plate behind action icons", settings.HighContrastPrompts, value => Change(settings, () => settings.HighContrastPrompts = value)));
        access.AddChild(UiKit.Check("Action labels", settings.ActionLabels, value => Change(settings, () => settings.ActionLabels = value)));
        access.AddChild(UiKit.Check("Colorblind friendly markers", settings.ColorblindMarkers, value => Change(settings, () => settings.ColorblindMarkers = value)));
        Heading("Gameplay");
        HFlowContainer play = Toggles();
        play.AddChild(UiKit.Check("Show key hints", settings.ShowKeyHints, value => Change(settings, () => settings.ShowKeyHints = value)));
        play.AddChild(UiKit.Check("Speech bubbles", settings.Barks, value => Change(settings, () => settings.Barks = value)));
        play.AddChild(UiKit.Check("Notices", settings.LocationNotices, value => Change(settings, () => settings.LocationNotices = value)));
        body.AddChild(DialogueSpeedRow(settings));
        controlsHeading = Heading("Controls");
        body.AddChild(new KeyBindingsForm());
    }

    /// <summary>Builds the form; changes apply and save immediately. An embedded form fills the space it is given instead of sizing itself to the screen.</summary>
    public static Control Build(bool embedded = false)
        => new SettingsForm(embedded);

    /// <summary>Scrolls the list so the controls section is at the top.</summary>
    public void ScrollToControls()
        => scroll.ScrollVertical = (int)(controlsHeading?.Position.Y ?? 0f) - 2;

    /// <summary>Scrolls the list so a control inside it is near the top.</summary>
    public void ScrollTo(Control target)
        => scroll.ScrollVertical = (int)((target.GlobalPosition.Y - body.GlobalPosition.Y) / Math.Max(0.01f, body.GetGlobalTransform().Scale.Y)) - 24;

    public override void _Process(double delta)
    {
        if (embedded)
        {
            return;
        }

        float height = UiScale.ScrollHeight(InterfaceLayer.LogicalOf(GetWindow()).Y, chromeHeight + (GameSettings.Current.LargeText ? 6f : 0f), 110f);
        if (!Mathf.IsEqualApprox(scroll.CustomMinimumSize.Y, height))
        {
            scroll.CustomMinimumSize = new Vector2(344, height);
        }
    }

    private static void Change(GameSettings settings, Action change)
    {
        change();
        KeyBindings.Touch();
        settings.Save();
    }

    // Switches sit side by side where there is room, so the list stays short, and wrap to one a line where there is not.
    private HFlowContainer Toggles()
    {
        HFlowContainer row = new();
        row.AddThemeConstantOverride("h_separation", 8);
        row.AddThemeConstantOverride("v_separation", 2);
        body.AddChild(row);
        return row;
    }

    private Label Heading(string text)
    {
        Label label = UiKit.Label(text, 12, UiKit.Accent, true);
        body.AddChild(label);
        HSeparator line = new();
        line.AddThemeConstantOverride("separation", 3);
        body.AddChild(line);
        return label;
    }

    private static Control Slider(string text, float value, Action<float> changed)
    {
        HBoxContainer row = new();
        Label label = UiKit.Label(text, 13);
        label.CustomMinimumSize = new Vector2(110, 0);
        row.AddChild(label);
        HSlider slider = new() { MinValue = 0, MaxValue = 1, Step = 0.05, Value = value, CustomMinimumSize = new Vector2(150, 18), SizeFlagsVertical = SizeFlags.ShrinkCenter, SizeFlagsHorizontal = SizeFlags.ExpandFill };
        Label percent = UiKit.Label($"{Math.Round(value * 100)}%", 12, UiKit.Muted, false, HorizontalAlignment.Right);
        percent.CustomMinimumSize = new Vector2(40, 0);
        slider.ValueChanged += v =>
        {
            percent.Text = $"{Math.Round(v * 100)}%";
            changed((float)v);
        };
        row.AddChild(slider);
        row.AddChild(percent);
        return row;
    }

    private Control ScaleRow(GameSettings settings)
    {
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 4);
        Label label = UiKit.Label("Interface size", 13);
        label.CustomMinimumSize = new Vector2(110, 0);
        row.AddChild(label);
        foreach (int step in UiScale.Steps)
        {
            int percent = step;
            Button button = UiKit.Button($"{step}%", () =>
            {
                settings.UiScalePercent = percent;
                settings.Save();
                MarkScale(settings);
            }, 52, 22);
            scaleButtons.Add(button);
            row.AddChild(button);
        }

        MarkScale(settings);
        return row;
    }

    private static Control DialogueSpeedRow(GameSettings settings)
    {
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 4);
        Label label = UiKit.Label("Dialogue text speed", 13);
        label.CustomMinimumSize = new Vector2(130, 0);
        row.AddChild(label);
        List<Button> buttons = [];
        foreach (DialogueSpeed speed in Enum.GetValues<DialogueSpeed>())
        {
            DialogueSpeed chosen = speed;
            Button button = UiKit.Button(speed.ToString(), () =>
            {
                settings.DialogueSpeed = chosen;
                settings.Save();
                for (int i = 0; i < buttons.Count; i++)
                {
                    MenuTheme.Selected(buttons[i], (DialogueSpeed)i == chosen);
                }
            }, 56, 22);
            MenuTheme.Selected(button, speed == settings.DialogueSpeed);
            buttons.Add(button);
            row.AddChild(button);
        }

        return row;
    }

    private void MarkScale(GameSettings settings)
    {
        int current = UiScale.Normalize(settings.UiScalePercent);
        for (int i = 0; i < scaleButtons.Count; i++)
        {
            MenuTheme.Selected(scaleButtons[i], UiScale.Steps[i] == current);
        }
    }

    private Control WindowSizeRow(GameSettings settings)
    {
        HBoxContainer row = new();
        Label label = UiKit.Label("Window size", 13);
        label.CustomMinimumSize = new Vector2(110, 0);
        row.AddChild(label);
        sizeButton = UiKit.Button(WindowSizeText(settings.WindowWidth), () =>
        {
            int next = (Array.IndexOf(GameSettings.WindowWidths, settings.WindowWidth > 0 ? settings.WindowWidth : 1280) + 1) % GameSettings.WindowWidths.Length;
            settings.WindowWidth = GameSettings.WindowWidths[next];
            sizeButton!.Text = WindowSizeText(settings.WindowWidth);
            settings.ApplyWindowSize();
            settings.Save();
        }, 130, 22);
        row.AddChild(sizeButton);
        return row;
    }

    private static string WindowSizeText(int width)
    {
        Vector2I size = GameSettings.WindowSizeFor(width > 0 ? width : 1280);
        return width > 0 ? $"{size.X} x {size.Y}" : $"{size.X} x {size.Y} (default)";
    }
}
