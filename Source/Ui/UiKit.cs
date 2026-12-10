namespace Markwardt.ZombieSurvival;

/// <summary>Builds the interface widgets in code with one shared look.</summary>
public static class UiKit
{
    public static readonly Color Background = MenuTheme.Paper;

    public static readonly Color Border = MenuTheme.Rust;

    public static readonly Color Accent = MenuTheme.Brass;

    public static readonly Color Danger = MenuTheme.Blood;

    public static readonly Color Text = MenuTheme.Text;

    public static readonly Color Muted = MenuTheme.Muted;

    private static Theme? theme;

    private static FontFile? titleFont;

    private static Font? bodyFont;

    private static readonly List<WeakReference<Control>> sized = [];

    private static int pruneAt = 256;

    private static float tooltipScale = 1f;

    public static FontFile TitleFont => titleFont ??= GD.Load<FontFile>("res://Assets/Interface/Fonts/Cinzel.ttf");

    /// <summary>Gets the body font with its spaces widened by a pixel: at the small sizes of the interface its narrow spaces vanish after round letters ("kind ofzombie", "Connecta source").</summary>
    public static Font BodyFont => bodyFont ??= new FontVariation { BaseFont = GD.Load<FontFile>("res://Assets/Interface/Fonts/AlegreyaSans-Bold.ttf"), SpacingSpace = 1 };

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
        size = UiText.Font(size);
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

        Theme.SetFontSize("font_size", "TooltipLabel", TooltipFont(large));
        Theme.DefaultFontSize = Accessibility.FontSize(14, large);
        Theme.SetFontSize("font_size", "Button", Accessibility.FontSize(15, large));
        MenuButtons.SetFontSize("font_size", "Button", Accessibility.FontSize(UiText.Page(13), large));
    }

    /// <summary>Sizes tooltips for an interface layer scale. Tooltips are popup windows that the window stretches like the world, not the interface layer, so their font and margins are multiplied by the layer scale (interface pixels over stretch) to match the rest of the interface.</summary>
    public static void SetTooltipScale(float scale)
    {
        if (Mathf.IsEqualApprox(scale, tooltipScale))
        {
            return;
        }

        tooltipScale = scale;
        Theme.SetStylebox("panel", "TooltipPanel", TooltipBox(scale));
        Theme.SetFontSize("font_size", "TooltipLabel", TooltipFont(GameSettings.Current.LargeText));
    }

    private static int TooltipFont(bool large)
        => Math.Max(1, (int)MathF.Round(Accessibility.FontSize(12, large) * tooltipScale));

    private static StyleBoxFlat TooltipBox(float scale)
    {
        StyleBoxFlat box = MenuTheme.TooltipBox();
        box.ContentMarginLeft *= scale;
        box.ContentMarginRight *= scale;
        box.ContentMarginTop *= scale;
        box.ContentMarginBottom *= scale;
        return box;
    }

    /// <summary>Gets the theme that gives buttons inside the game menu a smaller font. Everything else is inherited.</summary>
    public static Theme MenuButtons { get; } = BuildMenuButtons();

    private static Theme BuildMenuButtons()
    {
        Theme built = new();
        built.SetFontSize("font_size", "Button", Accessibility.FontSize(UiText.Page(13), GameSettings.Current.LargeText));
        built.SetConstant("separation", "HSeparator", 4);
        foreach (ButtonLook look in new[] { ButtonLook.Normal, ButtonLook.Hover, ButtonLook.Pressed, ButtonLook.Disabled })
        {
            built.SetStylebox(look.ToString().ToLowerInvariant(), "Button", MenuTheme.ButtonBox(look, true));
        }

        // This theme is nearer to the check boxes of a page than the shared one, so it carries their plain look too.
        StyleCheckBoxes(built);
        return built;
    }

    /// <summary>Creates a check box with the shared small text.</summary>
    public static CheckBox Check(string text, bool value, Action<bool> changed)
    {
        CheckBox check = new() { Text = text, ButtonPressed = value, FocusMode = PageFocus() };
        SetSize(check, 13);
        check.Toggled += pressed => changed(pressed);
        return check;
    }

    /// <summary>Fades a freshly opened panel in over a tenth of a second. Call it from the panel's ready step.</summary>
    public static void FadeIn(Control panel, float seconds = 0.1f)
    {
        panel.Modulate = panel.Modulate with { A = 0f };
        Fade(panel, 1f, seconds, null);
    }

    /// <summary>Fades a panel out over a short time and frees it. It stops taking the mouse at once and the caller can forget it, so the next panel can open on top while it dims.</summary>
    public static void FadeOut(Control panel, float seconds = 0.08f)
    {
        IgnoreMouse(panel);
        panel.SetProcess(false);
        Fade(panel, 0f, seconds, () =>
        {
            if (GodotObject.IsInstanceValid(panel))
            {
                panel.GetParent()?.RemoveChild(panel);
                panel.QueueFree();
            }
        });
    }

    private static void Fade(Control panel, float alpha, float seconds, Action? done)
    {
        if (panel.HasMeta("fade") && panel.GetMeta("fade").AsGodotObject() is Tween old && GodotObject.IsInstanceValid(old))
        {
            old.Kill();
        }

        Tween tween = panel.CreateTween();
        tween.TweenProperty(panel, "modulate:a", alpha, seconds);
        if (done != null)
        {
            tween.TweenCallback(Callable.From(done));
        }

        panel.SetMeta("fade", tween);
    }

    private static void IgnoreMouse(Node node)
    {
        if (node is Control control)
        {
            control.MouseFilter = Control.MouseFilterEnum.Ignore;
        }

        foreach (Node child in node.GetChildren())
        {
            IgnoreMouse(child);
        }
    }

    /// <summary>Returns the focus mode of a control made now: the controls of a menu page or a modal panel (built while <see cref="MenuMetrics.PageWidth"/> is set) can be reached with the keys and a gamepad; the controls of the world interface never take focus, so the attack key cannot press one.</summary>
    public static Control.FocusModeEnum PageFocus()
        => MenuMetrics.PageWidth > 0f ? Control.FocusModeEnum.All : Control.FocusModeEnum.None;

    /// <summary>Creates a button that calls an action when pressed.</summary>
    public static Button Button(string text, Action action, int width = 0, int height = 26)
    {
        Button button = new() { Text = text, CustomMinimumSize = new Vector2(UiText.ButtonWidth(width), UiText.ButtonHeight(height)), FocusMode = PageFocus() };
        button.Pressed += action;
        return button;
    }

    /// <summary>Presses the focused button with the interact key, as Enter and Space do, so the key that picks in a talk picks in the menus too. Returns whether the key was taken.</summary>
    public static bool InteractPresses(Viewport viewport, InputEvent @event)
    {
        if (@event is not InputEventKey { Echo: false } || !@event.IsActionPressed(GameInput.Interact) || @event.IsActionPressed("ui_accept") || viewport.GuiGetFocusOwner() is not BaseButton { Disabled: false })
        {
            return false;
        }

        viewport.SetInputAsHandled();
        Input.ParseInputEvent(new InputEventAction { Action = "ui_accept", Pressed = true });
        Input.ParseInputEvent(new InputEventAction { Action = "ui_accept", Pressed = false });
        return true;
    }

    /// <summary>Creates a button that needs two presses: the first changes its text to <paramref name="ask"/> and lights it red, the second calls the action, and it goes back to its text after three seconds, so a click that cannot be undone is never one slip.</summary>
    public static Button ConfirmButton(string text, string ask, Action action, int width = 0, int height = 26)
    {
        Button button = Button(text, () => { }, width, height);
        bool armed = false;
        button.Pressed += () =>
        {
            if (armed)
            {
                action();
                return;
            }

            armed = true;
            button.Text = ask;
            button.AddThemeColorOverride("font_color", Danger.Lightened(0.35f));
            button.GetTree().CreateTimer(3.0).Timeout += () =>
            {
                if (GodotObject.IsInstanceValid(button))
                {
                    armed = false;
                    button.Text = text;
                    button.RemoveThemeColorOverride("font_color");
                }
            };
        };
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

    /// <summary>Creates a panel container with the standard frame: the stitched leather of the game menu.</summary>
    public static PanelContainer Frame(int margin = 10)
    {
        PanelContainer panel = new();
        panel.AddThemeStyleboxOverride("panel", MenuTheme.FrameBox(margin));
        return panel;
    }

    /// <summary>The outline a control with keyboard focus gets (a brass frame, no fill), so a button reached with the keys shows where it is.</summary>
    private static StyleBoxFlat FocusRing()
        => new() { DrawCenter = false, BorderColor = MenuTheme.Brass, BorderWidthLeft = 1, BorderWidthTop = 1, BorderWidthRight = 1, BorderWidthBottom = 1 };

    // A check box is a small painted box and its label on a plain row; without its own styles it would take the plates of buttons and light up whole when checked.
    private static void StyleCheckBoxes(Theme built)
    {
        StyleBoxFlat row = new() { BgColor = new Color(0f, 0f, 0f, 0f), ContentMarginLeft = 3f, ContentMarginRight = 3f, ContentMarginTop = 2f, ContentMarginBottom = 2f };
        StyleBoxFlat lit = new() { BgColor = MenuTheme.Rust.WithAlpha(0.18f), ContentMarginLeft = 3f, ContentMarginRight = 3f, ContentMarginTop = 2f, ContentMarginBottom = 2f };
        foreach (string type in new[] { "CheckBox", "CheckButton" })
        {
            foreach (string name in new[] { "normal", "pressed", "disabled" })
            {
                built.SetStylebox(name, type, row);
            }

            built.SetStylebox("hover", type, lit);
            built.SetStylebox("hover_pressed", type, lit);
            built.SetStylebox("focus", type, FocusRing());
            built.SetColor("font_hover_color", type, Text);
            built.SetColor("font_pressed_color", type, Text);
            built.SetColor("font_hover_pressed_color", type, Text);
            built.SetColor("font_focus_color", type, Text);
            built.SetConstant("h_separation", type, 6);
        }

        Texture2D off = CheckIcon(false, false);
        Texture2D on = CheckIcon(true, false);
        built.SetIcon("unchecked", "CheckBox", off);
        built.SetIcon("checked", "CheckBox", on);
        built.SetIcon("unchecked_disabled", "CheckBox", CheckIcon(false, true));
        built.SetIcon("checked_disabled", "CheckBox", CheckIcon(true, true));
    }

    // A slider is a recessed groove, the part below the value filled in rust and a brass knob, like the other painted controls.
    private static void StyleSliders(Theme built)
    {
        StyleBoxFlat groove = new() { BgColor = new Color(0.04f, 0.035f, 0.03f), BorderColor = new Color(0.38f, 0.27f, 0.18f), BorderWidthLeft = 1, BorderWidthTop = 1, BorderWidthRight = 1, BorderWidthBottom = 1, ContentMarginTop = 3f, ContentMarginBottom = 3f };
        StyleBoxFlat filled = new() { BgColor = new Color(0.72f, 0.4f, 0.18f), ContentMarginTop = 3f, ContentMarginBottom = 3f };
        StyleBoxFlat lit = new() { BgColor = new Color(0.86f, 0.55f, 0.24f), ContentMarginTop = 3f, ContentMarginBottom = 3f };
        built.SetStylebox("slider", "HSlider", groove);
        built.SetStylebox("grabber_area", "HSlider", filled);
        built.SetStylebox("grabber_area_highlight", "HSlider", lit);
        built.SetIcon("grabber", "HSlider", KnobIcon(MenuTheme.Brass));
        built.SetIcon("grabber_highlight", "HSlider", KnobIcon(new Color(1f, 0.9f, 0.6f)));
        built.SetIcon("grabber_disabled", "HSlider", KnobIcon(MenuTheme.Faint));
    }

    /// <summary>Paints the knob of a slider: a small bolted plate with a dark edge and a pale top.</summary>
    private static Texture2D KnobIcon(Color color)
    {
        PixelCanvas canvas = new(9, 13);
        canvas.Rect(0, 0, 9, 13, new Color(0.05f, 0.04f, 0.03f));
        canvas.Rect(1, 1, 7, 11, color);
        canvas.Rect(1, 1, 7, 2, color.Lightened(0.25f));
        canvas.Rect(1, 10, 7, 2, color.Darkened(0.3f));
        canvas.Rect(4, 4, 1, 5, color.Darkened(0.45f));
        return canvas.ToTexture();
    }

    /// <summary>Paints the box of a check box: a recessed square with a brass rim and, when checked, a brass tick.</summary>
    private static Texture2D CheckIcon(bool on, bool disabled)
    {
        PixelCanvas canvas = new(12, 12);
        Color rim = disabled ? MenuTheme.Faint : MenuTheme.Thread;
        canvas.Rect(0, 0, 12, 12, rim.Darkened(0.6f));
        canvas.Rect(1, 1, 10, 10, rim);
        canvas.Rect(2, 2, 8, 8, MenuTheme.Ink);
        canvas.Rect(2, 2, 8, 1, new Color(0.03f, 0.028f, 0.026f));
        if (on)
        {
            Color tick = disabled ? MenuTheme.Faint : MenuTheme.Brass;
            foreach ((int x, int y) in new[] { (3, 6), (4, 7), (5, 8), (6, 7), (7, 6), (8, 5), (9, 4) })
            {
                canvas.Put(x, y, tick);
                canvas.Put(x, y - 1, tick);
            }
        }

        return canvas.ToTexture();
    }

    private static Theme BuildTheme()
    {
        bool large = GameSettings.Current.LargeText;
        Theme built = new() { DefaultFont = BodyFont, DefaultFontSize = Accessibility.FontSize(14, large) };
        built.SetColor("font_color", "Label", Text);
        built.SetColor("font_color", "Button", Text);
        built.SetColor("font_hover_color", "Button", Accent);
        built.SetColor("font_pressed_color", "Button", Accent);
        built.SetColor("font_disabled_color", "Button", MenuTheme.Faint);
        built.SetFontSize("font_size", "Button", Accessibility.FontSize(15, large));
        built.SetStylebox("normal", "Button", MenuTheme.ButtonBox(ButtonLook.Normal));
        built.SetStylebox("hover", "Button", MenuTheme.ButtonBox(ButtonLook.Hover));
        built.SetStylebox("pressed", "Button", MenuTheme.ButtonBox(ButtonLook.Pressed));
        built.SetStylebox("disabled", "Button", MenuTheme.ButtonBox(ButtonLook.Disabled));
        built.SetStylebox("focus", "Button", FocusRing());
        built.SetStylebox("focus", "HSlider", FocusRing());
        built.SetStylebox("normal", "LineEdit", Box(MenuTheme.Ink, new Color(0.38f, 0.27f, 0.18f), 2, 5));
        built.SetStylebox("focus", "LineEdit", Box(MenuTheme.Ink, Accent, 2, 5));
        built.SetColor("font_color", "TooltipLabel", Text);
        built.SetStylebox("panel", "TooltipPanel", TooltipBox(tooltipScale));
        built.SetFontSize("font_size", "TooltipLabel", TooltipFont(large));
        built.SetStylebox("separator", "HSeparator", new StyleBoxLine { Color = MenuTheme.Rust.WithAlpha(0.55f), Thickness = 1 });
        built.SetConstant("separation", "HSeparator", 6);
        foreach (string bar in new[] { "VScrollBar", "HScrollBar" })
        {
            // A flat box has no size of its own, so without a content margin the bar is zero wide and the list shows no sign that it scrolls.
            bool vertical = bar == "VScrollBar";
            StyleBoxFlat track = new() { BgColor = new Color(0.05f, 0.045f, 0.04f, 0.8f) };
            StyleBoxFlat grabber = new() { BgColor = new Color(0.45f, 0.3f, 0.18f), CornerRadiusTopLeft = 2, CornerRadiusTopRight = 2, CornerRadiusBottomLeft = 2, CornerRadiusBottomRight = 2 };
            StyleBoxFlat grabberLit = new() { BgColor = MenuTheme.Brass.Darkened(0.2f), CornerRadiusTopLeft = 2, CornerRadiusTopRight = 2, CornerRadiusBottomLeft = 2, CornerRadiusBottomRight = 2 };
            // A margin along the length of the track would push the grabber that far from the start, so the list would look scrolled when it is not.
            track.ContentMarginLeft = vertical ? MenuMetrics.ScrollBarWidth : 0f;
            track.ContentMarginTop = vertical ? 0f : MenuMetrics.ScrollBarWidth;
            foreach (StyleBoxFlat box in new[] { grabber, grabberLit })
            {
                // The grabber never shrinks below a grip, however long the list is.
                box.ContentMarginLeft = vertical ? MenuMetrics.ScrollBarWidth : 16f;
                box.ContentMarginTop = vertical ? 16f : MenuMetrics.ScrollBarWidth;
            }

            built.SetStylebox("scroll", bar, track);
            built.SetStylebox("scroll_focus", bar, track);
            built.SetStylebox("grabber", bar, grabber);
            built.SetStylebox("grabber_highlight", bar, grabberLit);
            built.SetStylebox("grabber_pressed", bar, grabberLit);
        }
        built.SetColor("font_color", "LineEdit", Text);
        built.SetColor("caret_color", "LineEdit", Accent);
        built.SetColor("font_color", "CheckBox", Text);
        built.SetColor("font_color", "CheckButton", Text);
        StyleCheckBoxes(built);
        StyleSliders(built);
        built.SetStylebox("panel", "PanelContainer", Box(Background, new Color(0.38f, 0.27f, 0.18f), 2, 10));
        return built;
    }
}
