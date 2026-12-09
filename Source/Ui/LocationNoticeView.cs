namespace Markwardt.ZombieSurvival;

/// <summary>The small framed note that names a location the player has just learned: its kind icon, a muted caption and the name. It takes no input.</summary>
public sealed partial class LocationNoticeView : PanelContainer
{
    private readonly TextureRect icon = new() { CustomMinimumSize = new Vector2(LocationNoticeLayout.IconWidth, 16), StretchMode = TextureRect.StretchModeEnum.KeepCentered, SizeFlagsVertical = SizeFlags.ShrinkCenter, TextureFilter = TextureFilterEnum.Nearest, MouseFilter = MouseFilterEnum.Ignore };

    private readonly Label caption = UiKit.Label(string.Empty, 9, UiKit.Muted);

    private readonly Label title = UiKit.Label(string.Empty, 12, UiKit.Text);

    public LocationNoticeView()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;
        int margin = (int)LocationNoticeLayout.Margin;
        AddThemeStyleboxOverride("panel", UiKit.Box(new Color(0.04f, 0.035f, 0.05f, 0.82f), new Color(0.38f, 0.27f, 0.18f, 0.85f), 1, margin, 3));
        HBoxContainer line = new() { MouseFilter = MouseFilterEnum.Ignore };
        line.AddThemeConstantOverride("separation", (int)LocationNoticeLayout.Gap);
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

    /// <summary>Gets the name shown, for automated runs.</summary>
    public string Title => title.Text;

    /// <summary>Shows a note for an interface of the given width, at full opacity unless the caller fades it.</summary>
    public void Present(LocationNotice notice, float interfaceWidth)
    {
        icon.Texture = MenuIcons.Named(notice.Kind?.ToString().ToLowerInvariant() ?? "locations");
        caption.Text = notice.Caption;
        title.Text = notice.Name;
        float width = LocationNoticeLayout.Width(interfaceWidth);
        title.CustomMinimumSize = new Vector2(LocationNoticeLayout.NameWidth(width), 0);
        CustomMinimumSize = new Vector2(width, 0);
        Size = new Vector2(width, 0);
        Position = new Vector2(LocationNoticeLayout.Left, LocationNoticeLayout.Top);
        Visible = true;
    }

    /// <summary>Sets how opaque the note is, and hides it at zero.</summary>
    public void SetAlpha(float alpha)
    {
        Modulate = new Color(1f, 1f, 1f, alpha);
        Visible = alpha > 0f;
    }
}
