namespace Markwardt.ZombieSurvival;

public static partial class MenuTheme
{
    /// <summary>Creates a section heading: a brass title between two small diamonds with a rust line trailing off.</summary>
    public static Control SectionHeader(string text)
    {
        HBoxContainer row = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 5);
        row.AddChild(Diamond());
        row.AddChild(UiKit.Label(text, 13, Brass, true));
        ColorRect line = new() { Color = Rust.WithAlpha(0.8f), CustomMinimumSize = new Vector2(8, 1), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, SizeFlagsVertical = Control.SizeFlags.ShrinkCenter, MouseFilter = Control.MouseFilterEnum.Ignore };
        row.AddChild(line);
        row.AddChild(Diamond());
        return row;
    }

    /// <summary>Creates a line with a muted label on the left and a value on the right.</summary>
    public static Control StatRow(string label, string value, Color? valueColor = null, Texture2D? icon = null)
    {
        HBoxContainer row = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 4);
        if (icon != null)
        {
            row.AddChild(IconRect(icon, 14));
        }

        Label name = UiKit.Label(label, 12, Muted);
        name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        name.ClipText = true;
        name.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        row.AddChild(name);
        row.AddChild(UiKit.Label(value, 12, valueColor ?? Text, false, HorizontalAlignment.Right));
        return row;
    }

    /// <summary>Creates a stat with an icon, a name, a segmented bar and a value text.</summary>
    public static Control BarRow(Texture2D icon, string label, float fraction, Color color, string valueText, int segments = 10, int barWidth = 110)
    {
        HBoxContainer row = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 5);
        row.AddChild(IconRect(icon, 14));
        Label name = UiKit.Label(label, 12, Muted);
        name.CustomMinimumSize = new Vector2(58, 0);
        row.AddChild(name);
        row.AddChild(new SegmentBar(color, segments, new Vector2(barWidth, 9), fraction) { SizeFlagsVertical = Control.SizeFlags.ShrinkCenter });
        row.AddChild(UiKit.Label(valueText, 12, Text));
        return row;
    }

    /// <summary>Creates a small pill of text with a colored rim.</summary>
    public static Control Badge(string text, Color color)
    {
        PanelContainer pill = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        StyleBoxFlat box = UiKit.Box(color.Darkened(0.65f), color, 1, 3, 2);
        box.ContentMarginLeft = 5f;
        box.ContentMarginRight = 5f;
        pill.AddThemeStyleboxOverride("panel", box);
        pill.AddChild(UiKit.Label(text, 10, color.Lightened(0.35f)));
        return pill;
    }

    /// <summary>Wraps a control in a card with a colored left edge.</summary>
    public static Control Card(Control content, Color rim, bool lit = false)
    {
        PanelContainer card = new();
        card.AddThemeStyleboxOverride("panel", CardBox(rim, lit));
        card.AddChild(content);
        return card;
    }

    /// <summary>Creates a picture of an icon texture at a size.</summary>
    public static TextureRect IconRect(Texture2D texture, int size)
        => new()
        {
            Texture = texture,
            CustomMinimumSize = new Vector2(size, size),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
        };

    /// <summary>Creates the picture of an empty page: a dim painted icon over one quiet line, centered, so a page with nothing on it still looks like part of the journal.</summary>
    public static Control EmptyState(string icon, string text, int width = 320)
    {
        VBoxContainer box = new() { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        box.AddThemeConstantOverride("separation", 6);
        TextureRect picture = IconRect(MenuIcons.Named(icon), 32);
        picture.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter;
        picture.Modulate = new Color(1f, 1f, 1f, 0.45f);
        box.AddChild(picture);
        Label line = Paragraph(text, 12, Muted);
        line.HorizontalAlignment = HorizontalAlignment.Center;
        line.CustomMinimumSize = new Vector2(Math.Min(width, MenuMetrics.Fit(width)), 0);
        box.AddChild(line);
        MarginContainer margin = new() { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        margin.AddThemeConstantOverride("margin_top", 18);
        margin.AddChild(box);
        return margin;
    }

    /// <summary>Creates a wrapping label that is as wide as the space it gets.</summary>
    public static Label Paragraph(string text, int size = 12, Color? color = null)
    {
        Label label = UiKit.Label(text, size, color ?? Text);
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        label.CustomMinimumSize = new Vector2(40, 0);
        return label;
    }

    /// <summary>Creates a tab for the strip: its icon and, unless compact or inactive in compact mode, its name and hotkey.</summary>
    public static Button TabButton(MenuTab tab, bool active, bool compact, string hint, Action pressed, bool fresh = false)
    {
        bool showName = !compact || active;
        string title = MenuTabs.Title(tab);
        Button button = new()
        {
            Icon = MenuIcons.Of(tab),
            Text = showName ? (hint.Length > 0 ? $"{title} [{hint}]" : title) : string.Empty,
            FocusMode = Control.FocusModeEnum.None,
            ToggleMode = false,
            ExpandIcon = false,
            IconAlignment = HorizontalAlignment.Left,
            TooltipText = hint.Length > 0 ? $"{title} ({hint})" : title,
            Alignment = HorizontalAlignment.Center,
            CustomMinimumSize = new Vector2(0, 22),
        };
        UiKit.SetSize(button, active ? 12 : 11);
        button.AddThemeConstantOverride("h_separation", 4);
        button.AddThemeStyleboxOverride("normal", TabBox(active));
        button.AddThemeStyleboxOverride("hover", TabBox(active, true));
        button.AddThemeStyleboxOverride("pressed", TabBox(true));
        button.AddThemeStyleboxOverride("focus", new StyleBoxEmpty());
        Color tint = active ? Brass : Muted;
        button.AddThemeColorOverride("font_color", tint);
        button.AddThemeColorOverride("font_hover_color", Brass.Lightened(0.2f));
        button.AddThemeColorOverride("font_pressed_color", Brass);
        button.AddThemeColorOverride("icon_normal_color", active ? Colors.White : new Color(0.72f, 0.68f, 0.6f));
        button.AddThemeColorOverride("icon_hover_color", Colors.White);
        button.Pressed += pressed;
        if (fresh)
        {
            ColorRect dot = new() { Color = new Color(1f, 0.82f, 0.3f), MouseFilter = Control.MouseFilterEnum.Ignore, AnchorLeft = 1f, AnchorRight = 1f, OffsetLeft = -7f, OffsetRight = -3f, OffsetTop = 2f, OffsetBottom = 6f };
            button.AddChild(dot);
        }

        return button;
    }

    /// <summary>Describes how a bag slot is drawn.</summary>
    public sealed record SlotStyle(int Size = 36, bool Selected = false, bool Held = false, string KeyHint = "", string Tooltip = "");

    /// <summary>Creates a slot with a beveled rim in the color of the item category, the item icon, a count, a condition bar and a quick key number.</summary>
    public static Button SlotButton(ItemStack? stack, SlotStyle style, Action pressed, Action? secondary = null)
    {
        Color rim = stack == null ? new Color(0.33f, 0.26f, 0.2f) : CategoryColor(stack.Def.Kind);
        Button button = new() { CustomMinimumSize = new Vector2(style.Size, style.Size), FocusMode = UiKit.PageFocus(), TooltipText = style.Tooltip };
        button.AddThemeStyleboxOverride("normal", SlotBox(rim, style.Selected, false, style.Held));
        button.AddThemeStyleboxOverride("hover", SlotBox(rim, style.Selected, true, style.Held));
        button.AddThemeStyleboxOverride("pressed", SlotBox(rim, true, true, style.Held));
        // The keys show where they are with a pale frame around the slot, unlike the brass of a chosen one.
        button.AddThemeStyleboxOverride("focus", new StyleBoxFlat { DrawCenter = false, BorderColor = new Color(1f, 0.95f, 0.75f), BorderWidthLeft = 2, BorderWidthTop = 2, BorderWidthRight = 2, BorderWidthBottom = 2, ExpandMarginLeft = 1f, ExpandMarginTop = 1f, ExpandMarginRight = 1f, ExpandMarginBottom = 1f });
        float inner = (style.Size - 24f) / 2f;
        if (stack != null)
        {
            TextureRect icon = new() { ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, Texture = ArtLibrary.ItemIcon(stack), Position = new Vector2(inner, inner), Size = new Vector2(24, 24), MouseFilter = Control.MouseFilterEnum.Ignore, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
            button.AddChild(icon);
            string count = InventoryModel.CountText(stack);
            if (count.Length > 0)
            {
                Label label = UiKit.Label(count, 10, Text, false, HorizontalAlignment.Right);
                label.Position = new Vector2(style.Size - 30, style.Size - 15);
                label.Size = new Vector2(27, 12);
                label.AddThemeConstantOverride("outline_size", 3);
                label.AddThemeColorOverride("font_outline_color", Colors.Black);
                button.AddChild(label);
            }

            if (InventoryModel.Condition(stack) is { } condition)
            {
                StatBar bar = new(condition < 0.25f ? Blood : condition < 0.5f ? Warn : new Color(0.55f, 0.75f, 0.9f), new Vector2(style.Size - 10, 3)) { Position = new Vector2(5, style.Size - 7) };
                bar.SetFraction(condition);
                button.AddChild(bar);
            }
        }

        if (style.KeyHint.Length > 0)
        {
            Label hint = UiKit.Label(style.KeyHint, 9, stack == null ? Faint : Brass);
            hint.Position = new Vector2(4, 1);
            hint.AddThemeConstantOverride("outline_size", 3);
            hint.AddThemeColorOverride("font_outline_color", Colors.Black);
            button.AddChild(hint);
        }

        button.Pressed += pressed;
        if (secondary != null)
        {
            button.GuiInput += input =>
            {
                if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right })
                {
                    secondary();
                }
            };
        }

        return button;
    }

    /// <summary>Marks a button as the selected choice of a row of choices, or clears the mark. A selected choice stays enabled and looks lit, so it never reads as unavailable.</summary>
    public static Button Selected(Button button, bool selected)
    {
        button.Disabled = false;
        if (!selected && !button.HasMeta("lit"))
        {
            return button;
        }

        button.SetMeta("lit", selected);
        foreach (string state in new[] { "normal", "hover", "pressed" })
        {
            if (selected)
            {
                button.AddThemeStyleboxOverride(state, ButtonBox(ButtonLook.Selected, UiText.InPage));
            }
            else
            {
                button.RemoveThemeStyleboxOverride(state);
            }
        }

        foreach (string state in new[] { "font_color", "font_hover_color", "font_pressed_color" })
        {
            if (selected)
            {
                button.AddThemeColorOverride(state, Brass);
            }
            else
            {
                button.RemoveThemeColorOverride(state);
            }
        }

        return button;
    }

    /// <summary>Creates the small brass arrow before the name of the location the compass points at, or an empty space of the same size so names line up.</summary>
    public static Control TrackMark(bool on)
    {
        PixelCanvas canvas = new(5, 7);
        if (on)
        {
            canvas.Polygon([new Vector2I(0, 0), new Vector2I(4, 3), new Vector2I(0, 6)], Brass);
        }

        return new TextureRect { Texture = canvas.ToTexture(), CustomMinimumSize = new Vector2(5, 7), MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsVertical = Control.SizeFlags.ShrinkCenter, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
    }

    /// <summary>Returns the small triangle of a collapsible heading: pointing right when closed and down when open.</summary>
    public static Texture2D Chevron(bool open)
    {
        PixelCanvas canvas = new(7, 7);
        canvas.Polygon(open ? [new Vector2I(0, 1), new Vector2I(6, 1), new Vector2I(3, 5)] : [new Vector2I(1, 0), new Vector2I(5, 3), new Vector2I(1, 6)], Brass);
        return canvas.ToTexture();
    }

    private static Control Diamond()
    {
        PixelCanvas canvas = new(7, 7);
        canvas.Polygon([new Vector2I(3, 0), new Vector2I(6, 3), new Vector2I(3, 6), new Vector2I(0, 3)], Rust.Lightened(0.1f));
        canvas.Rect(3, 2, 1, 3, Brass);
        TextureRect rect = new() { Texture = canvas.ToTexture(), CustomMinimumSize = new Vector2(7, 7), MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsVertical = Control.SizeFlags.ShrinkCenter, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
        return rect;
    }
}
