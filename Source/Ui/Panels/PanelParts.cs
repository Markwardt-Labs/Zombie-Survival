namespace Markwardt.ZombieSurvival;

/// <summary>Small widgets shared by the conversation and the panels: item chips, number badges, section headers and quotes.</summary>
public static class PanelParts
{
    /// <summary>The color of an amount the player cannot cover.</summary>
    public static readonly Color Short = new(0.86f, 0.5f, 0.44f);

    /// <summary>The color of an amount the player can cover when the count of what is held is shown.</summary>
    public static readonly Color Enough = new(0.66f, 0.86f, 0.6f);

    /// <summary>The color of a rare or special deal.</summary>
    public static readonly Color Rare = new(1f, 0.82f, 0.4f);

    /// <summary>Returns the icon of an item as a control of a size.</summary>
    public static TextureRect Icon(string item, float size)
        => new()
        {
            Texture = ArtLibrary.ItemIcon(item),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            CustomMinimumSize = new Vector2(size, size),
            MouseFilter = Control.MouseFilterEnum.Ignore,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
        };

    /// <summary>Returns the icon of a menu glyph (heart, bolt, star and the tab names) as a control of a size.</summary>
    public static TextureRect Glyph(string name, float size)
        => new()
        {
            Texture = MenuIcons.Named(name),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            CustomMinimumSize = new Vector2(size, size),
            MouseFilter = Control.MouseFilterEnum.Ignore,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
        };

    /// <summary>Returns the glyph name that stands for a service whose effect is not about items.</summary>
    public static string GlyphOf(DialogueEffectKind? effect)
        => effect switch
        {
            DialogueEffectKind.Heal or DialogueEffectKind.Cure or DialogueEffectKind.Care or DialogueEffectKind.Rest => "heart",
            DialogueEffectKind.Buff => "bolt",
            DialogueEffectKind.Repair or DialogueEffectKind.Mend or DialogueEffectKind.Mod => "crafting",
            DialogueEffectKind.Xp => "skills",
            DialogueEffectKind.Reveal or DialogueEffectKind.Hint => "journal",
            DialogueEffectKind.Reputation => "shield",
            _ => "star",
        };

    /// <summary>Returns a chip of an item and a count: the icon and the number, red when the player holds less than the count. With <paramref name="showHave"/> the number reads held over needed.</summary>
    public static Control Chip(string item, int need, int have, bool showHave, Color? plain = null)
    {
        bool enough = have >= need;
        HBoxContainer chip = new() { MouseFilter = Control.MouseFilterEnum.Pass, TooltipText = PanelText.ChipTip(item, have), SizeFlagsVertical = Control.SizeFlags.ShrinkCenter };
        chip.AddThemeConstantOverride("separation", 1);
        chip.AddChild(Icon(item, 16f));
        Color color = plain != null && enough ? plain.Value : enough ? (showHave ? Enough : UiKit.Text) : Short;
        chip.AddChild(UiKit.Label(PanelText.Count(have, need, showHave), 10, color));
        return chip;
    }

    /// <summary>Returns the number badge of a row: a small plate with the key that takes it, or a dot past the ninth row, which has no key.</summary>
    public static Control Badge(int number, bool lit, bool enabled)
    {
        PanelContainer plate = new() { CustomMinimumSize = new Vector2(14f, 14f), MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsVertical = Control.SizeFlags.ShrinkCenter };
        Color fill = lit && enabled ? MenuTheme.Brass : MenuTheme.Ink;
        StyleBoxFlat box = UiKit.Box(fill, enabled ? MenuTheme.Rust : MenuTheme.Faint.Darkened(0.4f), 1, 0, 2);
        plate.AddThemeStyleboxOverride("panel", box);
        Label label = UiKit.Label(number <= 9 ? number.ToString(System.Globalization.CultureInfo.InvariantCulture) : "·", 10, lit && enabled ? MenuTheme.Ink : enabled ? MenuTheme.Brass : MenuTheme.Faint, false, HorizontalAlignment.Center);
        label.VerticalAlignment = VerticalAlignment.Center;
        plate.AddChild(label);
        return plate;
    }

    /// <summary>Returns a section header: a title in small brass type over a thin rust line.</summary>
    public static Control Header(string text)
    {
        VBoxContainer box = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        box.AddThemeConstantOverride("separation", 1);
        Label label = UiKit.Label(text, 11, MenuTheme.Brass, true);
        label.ClipText = true;
        label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        box.AddChild(label);
        box.AddChild(new ColorRect { Color = MenuTheme.Rust.WithAlpha(0.6f), CustomMinimumSize = new Vector2(0f, 1f), MouseFilter = Control.MouseFilterEnum.Ignore });
        return box;
    }

    /// <summary>Returns a wrapped, subdued line such as the speaker's words about a section.</summary>
    public static Label Quote(string text, int size = 10)
    {
        Label label = UiKit.Label(text, size, MenuTheme.Muted);
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.CustomMinimumSize = new Vector2(40f, 0f);
        label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        return label;
    }

    /// <summary>Returns a label that shows as much as fits and cuts the rest with dots, so it never widens its row.</summary>
    public static Label Fit(string text, int size, Color color, bool title = false)
    {
        Label label = UiKit.Label(text, size, color, title);
        label.ClipText = true;
        label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        label.CustomMinimumSize = new Vector2(24f, 0f);
        label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        return label;
    }
}
