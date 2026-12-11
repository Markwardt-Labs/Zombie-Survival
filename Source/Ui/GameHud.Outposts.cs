namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    /// <summary>Opens the choice of what to put up at an outpost.</summary>
    public void OpenOutpostWorks(int outpost)
    {
        if (openPanel == null && pauseMenu == null && dialogue == null)
        {
            Open(new ModalPanel("Outpost work", panel => BuildOutpostWorks(outpost), ClosePanel));
        }
    }

    private Control BuildOutpostWorks(int outpost)
    {
        float width = MenuMetrics.Fit(440);
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(width, 0) };
        box.AddThemeConstantOverride("separation", 6);
        box.AddChild(UiKit.Label("One to an outpost, built from what is in your bag.", 11, UiKit.Muted));
        foreach (OutpostWorkKind kind in OutpostWorkRules.Kinds)
        {
            string? blocker = world.OutpostWorkBlocker(kind);
            HBoxContainer row = new();
            row.AddThemeConstantOverride("separation", 8);
            row.AddChild(new TextureRect { Texture = OutpostWorkArt.Get(kind, kind == OutpostWorkKind.WatchFire ? 3 : OutpostWorkRules.Holds(kind) / 2), CustomMinimumSize = new Vector2(OutpostWorkArt.Width, OutpostWorkArt.Height), StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, TextureFilter = CanvasItem.TextureFilterEnum.Nearest });
            VBoxContainer words = new() { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
            words.AddThemeConstantOverride("separation", 1);
            string name = OutpostWorkRules.Name(kind);
            words.AddChild(UiKit.Label($"{char.ToUpperInvariant(name[0])}{name[1..]}", 12, Colors.White));
            Label about = UiKit.Label(OutpostWorkRules.About(kind), 10, UiKit.Muted);
            about.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            words.AddChild(about);
            string cost = string.Join(", ", OutpostWorkRules.Cost(kind).Select(c => $"{c.Count} {ItemCatalog.Get(c.Id).Name.ToLowerInvariant()}"));
            Label price = UiKit.Label(blocker ?? $"Takes {cost}", 10, blocker == null ? UiKit.Accent : MenuTheme.Blood);
            price.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            words.AddChild(price);
            row.AddChild(words);
            OutpostWorkKind chosen = kind;
            Button build = UiKit.Button("Build", () =>
            {
                ClosePanel();
                world.BuildOutpostWork(outpost, chosen);
            }, 56, 22);
            build.Disabled = blocker != null;
            build.FocusMode = Control.FocusModeEnum.All;
            build.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
            row.AddChild(build);
            box.AddChild(row);
        }

        return box;
    }
}
