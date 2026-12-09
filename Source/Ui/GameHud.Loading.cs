namespace Markwardt.ZombieSurvival;

public sealed partial class GameHud
{
    private LoadingBackdrop? backdrop;

    /// <summary>Gets the painted picture behind the loading screen while it shows.</summary>
    public LoadingBackdrop? Backdrop => backdrop;

    /// <summary>Shows the loading screen with a chosen picture, for scenarios.</summary>
    public void DebugShowLoading(SceneKind kind, float progress)
    {
        DropBackdrop();
        backdrop = new LoadingBackdrop(System.Environment.TickCount, kind);
        connecting.AddChild(backdrop);
        connecting.MoveChild(backdrop, 1);
        ShowLoading("Loading the city...", progress);
    }

    private void ShowBackdrop()
    {
        if (backdrop != null)
        {
            return;
        }

        backdrop = new LoadingBackdrop(System.Environment.TickCount);
        connecting.AddChild(backdrop);
        connecting.MoveChild(backdrop, 1);
    }

    private void DropBackdrop()
    {
        backdrop?.QueueFree();
        backdrop = null;
    }

    // A thin dark edge keeps words readable over a bright sky, a lit wall or a painted picture.
    private static void Outline(Label label)
    {
        label.AddThemeColorOverride("font_outline_color", new Color(0f, 0f, 0f, 0.9f));
        label.AddThemeConstantOverride("outline_size", 3);
    }
}
