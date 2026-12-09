namespace Markwardt.ZombieSurvival;

/// <summary>A block of a page that has no button of its own but can still be reached with the keys, so the page scrolls to it: it wraps its content and draws a brass frame while it holds the keyboard focus.</summary>
public sealed partial class FocusPane : PanelContainer
{
    private static readonly StyleBoxFlat frame = new() { DrawCenter = false, BorderColor = MenuTheme.Brass, BorderWidthLeft = 1, BorderWidthTop = 1, BorderWidthRight = 1, BorderWidthBottom = 1 };

    private static readonly StyleBoxEmpty room = new() { ContentMarginLeft = 2f, ContentMarginRight = 2f, ContentMarginTop = 2f, ContentMarginBottom = 2f };

    /// <summary>Creates a pane around a block of a page.</summary>
    public FocusPane(Control content)
    {
        AddThemeStyleboxOverride("panel", room);
        FocusMode = UiKit.PageFocus();
        MouseFilter = MouseFilterEnum.Pass;
        SizeFlagsHorizontal = SizeFlags.ExpandFill;
        AddChild(content);
        FocusEntered += QueueRedraw;
        FocusExited += QueueRedraw;
    }

    public override void _Draw()
    {
        if (HasFocus())
        {
            DrawStyleBox(frame, new Rect2(Vector2.Zero, Size));
        }
    }
}
