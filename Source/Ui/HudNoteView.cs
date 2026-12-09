namespace Markwardt.ZombieSurvival;

/// <summary>The small framed note of the corner: an icon, an optional muted caption and a line of text, as for a location the player has just learned a change in how loud the dead are or a horde. It takes no input.</summary>
public sealed partial class HudNoteView : PanelContainer
{
    private readonly TextureRect icon = new() { CustomMinimumSize = new Vector2(HudNoteLayout.IconWidth, 16), StretchMode = TextureRect.StretchModeEnum.KeepCentered, SizeFlagsVertical = SizeFlags.ShrinkCenter, TextureFilter = TextureFilterEnum.Nearest, MouseFilter = MouseFilterEnum.Ignore };

    private readonly Label caption = UiKit.Label(string.Empty, 9, UiKit.Muted);

    private readonly Label title = UiKit.Label(string.Empty, 12, UiKit.Text);

    public HudNoteView()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;
        int margin = (int)HudNoteLayout.Margin;
        AddThemeStyleboxOverride("panel", UiKit.Box(new Color(0.04f, 0.035f, 0.05f, 0.82f), new Color(0.38f, 0.27f, 0.18f, 0.85f), 1, margin, 3));
        HBoxContainer line = new() { MouseFilter = MouseFilterEnum.Ignore };
        line.AddThemeConstantOverride("separation", (int)HudNoteLayout.Gap);
        line.AddChild(icon);
        VBoxContainer text = new() { MouseFilter = MouseFilterEnum.Ignore, SizeFlagsHorizontal = SizeFlags.ExpandFill };
        text.AddThemeConstantOverride("separation", -2);
        title.ClipText = true;
        text.AddChild(caption);
        text.AddChild(title);
        line.AddChild(text);
        AddChild(line);
    }

    /// <summary>Gets the caption shown, for automated runs.</summary>
    public string Caption => caption.Text;

    /// <summary>Gets the text shown, for automated runs.</summary>
    public string Title => title.Text;

    /// <summary>Shows a note for an interface of the given width, at full opacity unless the caller fades it. A note with a caption clips a long text, one without wraps it.</summary>
    public void Present(HudNote note, float interfaceWidth)
    {
        icon.Visible = note.Icon != null;
        icon.Texture = note.Icon == null ? null : MenuIcons.Named(note.Icon);
        caption.Visible = note.Caption != null;
        caption.Text = note.Caption ?? string.Empty;
        title.Text = note.Text;
        title.ClipText = note.Caption != null;
        // Trimming holds a wrapping label to one line, so only a clipped name has it.
        title.TextOverrunBehavior = note.Caption != null ? TextServer.OverrunBehavior.TrimEllipsis : TextServer.OverrunBehavior.NoTrimming;
        title.AutowrapMode = note.Caption != null ? TextServer.AutowrapMode.Off : TextServer.AutowrapMode.WordSmart;
        float width = HudNoteLayout.Width(interfaceWidth);
        float nameWidth = HudNoteLayout.NameWidth(width);
        // A wrapping label reports a height of one pixel until it has been laid out, so its line is never drawn; give it the height its wrapped text needs.
        float height = 0f;
        if (note.Caption == null)
        {
            height = MathF.Ceiling(title.GetThemeFont("font").GetMultilineStringSize(note.Text, HorizontalAlignment.Left, nameWidth, title.GetThemeFontSize("font_size")).Y);
        }

        title.CustomMinimumSize = new Vector2(nameWidth, height);
        CustomMinimumSize = new Vector2(width, 0);
        Size = new Vector2(width, 0);
        Position = new Vector2(HudNoteLayout.Left, HudNoteLayout.Top);
        Visible = true;
    }

    /// <summary>Sets how opaque the note is, and hides it at zero.</summary>
    public void SetAlpha(float alpha)
    {
        // A wrapping label first lays out at a sliver of width and the frame keeps the tall size it made, so shrink it to what the text needs.
        if (Size.Y > GetCombinedMinimumSize().Y + 0.5f)
        {
            Size = new Vector2(Size.X, 0);
        }

        Modulate = new Color(1f, 1f, 1f, alpha);
        Visible = alpha > 0f;
    }
}
