namespace Markwardt.ZombieSurvival;

/// <summary>Builds the interface widgets in code with one shared look.</summary>
public static class UiKit
{
    public static readonly Color Background = new(0.075f, 0.065f, 0.085f, 0.96f);

    public static readonly Color Border = new(0.5f, 0.34f, 0.2f);

    public static readonly Color Accent = new(0.95f, 0.76f, 0.43f);

    public static readonly Color Danger = new(0.82f, 0.2f, 0.18f);

    public static readonly Color Text = new(0.92f, 0.89f, 0.82f);

    public static readonly Color Muted = new(0.62f, 0.58f, 0.55f);

    private static Theme? theme;

    private static FontFile? titleFont;

    private static FontFile? bodyFont;

    private static readonly List<WeakReference<Control>> sized = [];

    private static int pruneAt = 256;

    public static FontFile TitleFont => titleFont ??= GD.Load<FontFile>("res://Assets/Interface/Fonts/Cinzel.ttf");

    public static FontFile BodyFont => bodyFont ??= GD.Load<FontFile>("res://Assets/Interface/Fonts/AlegreyaSans-Bold.ttf");

    /// <summary>Gets the shared theme.</summary>
    public static Theme Theme => theme ??= BuildTheme();

    /// <summary>Creates a label.</summary>
    public static Label Label(string text, int size = 14, Color? color = null, bool title = false, HorizontalAlignment align = HorizontalAlignment.Left)
    {
        Label label = new() { Text = text, HorizontalAlignment = align, MouseFilter = Control.MouseFilterEnum.Ignore };
        SetSize(label, size);
        label.AddThemeColorOverride("font_color", color ?? Text);
        if (title)
        {
            label.AddThemeFontOverride("font", TitleFont);
        }

        return label;
    }

    /// <summary>Sets the base font size of a control. The larger text setting adds to it, now and whenever <see cref="ApplyTextSize"/> runs.</summary>
    public static void SetSize(Control control, int size)
    {
        control.SetMeta("base_size", size);
        control.AddThemeFontSizeOverride("font_size", Accessibility.FontSize(size, GameSettings.Current.LargeText));
        sized.Add(new WeakReference<Control>(control));
        if (sized.Count >= pruneAt)
        {
            sized.RemoveAll(reference => !reference.TryGetTarget(out Control? target) || !GodotObject.IsInstanceValid(target));
            pruneAt = Math.Max(256, sized.Count * 2);
        }
    }

    /// <summary>Applies the larger text setting to every control made with <see cref="SetSize"/> and to the shared theme.</summary>
    public static void ApplyTextSize()
    {
        bool large = GameSettings.Current.LargeText;
        foreach (WeakReference<Control> reference in sized)
        {
            if (reference.TryGetTarget(out Control? control) && GodotObject.IsInstanceValid(control) && control.HasMeta("base_size"))
            {
                control.AddThemeFontSizeOverride("font_size", Accessibility.FontSize((int)control.GetMeta("base_size"), large));
            }
        }

        Theme.DefaultFontSize = Accessibility.FontSize(14, large);
        Theme.SetFontSize("font_size", "Button", Accessibility.FontSize(15, large));
    }

    /// <summary>Creates a check box with the shared small text.</summary>
    public static CheckBox Check(string text, bool value, Action<bool> changed)
    {
        CheckBox check = new() { Text = text, ButtonPressed = value, FocusMode = Control.FocusModeEnum.None };
        SetSize(check, 13);
        check.Toggled += pressed => changed(pressed);
        return check;
    }

    /// <summary>Creates a button that calls an action when pressed.</summary>
    public static Button Button(string text, Action action, int width = 0, int height = 26)
    {
        Button button = new() { Text = text, CustomMinimumSize = new Vector2(width, height), FocusMode = Control.FocusModeEnum.None };
        button.Pressed += action;
        return button;
    }

    /// <summary>Creates a box style with a border.</summary>
    public static StyleBoxFlat Box(Color fill, Color border, int borderWidth = 2, int margin = 8, int radius = 3)
    {
        StyleBoxFlat style = new()
        {
            BgColor = fill,
            BorderColor = border,
            ContentMarginLeft = margin,
            ContentMarginRight = margin,
            ContentMarginTop = margin,
            ContentMarginBottom = margin,
            CornerRadiusBottomLeft = radius,
            CornerRadiusBottomRight = radius,
            CornerRadiusTopLeft = radius,
            CornerRadiusTopRight = radius,
        };
        style.SetBorderWidthAll(borderWidth);
        return style;
    }

    /// <summary>Creates a panel container with the standard frame.</summary>
    public static PanelContainer Frame(int margin = 10)
    {
        PanelContainer panel = new();
        panel.AddThemeStyleboxOverride("panel", Box(Background, Border, 2, margin));
        return panel;
    }

    private static Theme BuildTheme()
    {
        bool large = GameSettings.Current.LargeText;
        Theme built = new() { DefaultFont = BodyFont, DefaultFontSize = Accessibility.FontSize(14, large) };
        built.SetColor("font_color", "Label", Text);
        built.SetColor("font_color", "Button", Text);
        built.SetColor("font_hover_color", "Button", Accent);
        built.SetColor("font_pressed_color", "Button", Accent);
        built.SetColor("font_disabled_color", "Button", new Color(0.4f, 0.38f, 0.38f));
        built.SetFontSize("font_size", "Button", Accessibility.FontSize(15, large));
        built.SetStylebox("normal", "Button", Box(new Color(0.16f, 0.13f, 0.14f), new Color(0.38f, 0.27f, 0.18f), 2, 6));
        built.SetStylebox("hover", "Button", Box(new Color(0.24f, 0.17f, 0.14f), Accent, 2, 6));
        built.SetStylebox("pressed", "Button", Box(new Color(0.3f, 0.2f, 0.14f), Accent, 2, 6));
        built.SetStylebox("disabled", "Button", Box(new Color(0.11f, 0.1f, 0.11f), new Color(0.2f, 0.18f, 0.18f), 2, 6));
        built.SetStylebox("normal", "LineEdit", Box(new Color(0.05f, 0.045f, 0.06f), new Color(0.38f, 0.27f, 0.18f), 2, 5));
        built.SetStylebox("focus", "LineEdit", Box(new Color(0.05f, 0.045f, 0.06f), Accent, 2, 5));
        built.SetColor("font_color", "LineEdit", Text);
        built.SetColor("caret_color", "LineEdit", Accent);
        built.SetColor("font_color", "CheckBox", Text);
        built.SetColor("font_color", "CheckButton", Text);
        built.SetStylebox("panel", "PanelContainer", Box(Background, Border, 2, 10));
        return built;
    }
}
