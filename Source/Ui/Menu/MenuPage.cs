namespace Markwardt.ZombieSurvival;

/// <summary>What a page needs from the menu around it.</summary>
public sealed class MenuContext(GameWorld world, GameHud hud, MenuShell shell)
{
    /// <summary>Gets the game world.</summary>
    public GameWorld World => world;

    /// <summary>Gets the interface that owns the menu.</summary>
    public GameHud Hud => hud;

    /// <summary>Gets the menu shell.</summary>
    public MenuShell Shell => shell;

    /// <summary>Gets whether the menu is small enough that pages stack their columns.</summary>
    public bool Compact => shell.Compact;

    /// <summary>Gets the width a page has for its content.</summary>
    public float Width => shell.PageWidth;
}

/// <summary>One page of the menu. It builds its controls from the current state whenever the menu redraws it, and keeps its own choices (a selected item, a filter) between redraws.</summary>
public abstract class MenuPage(MenuContext context)
{
    private readonly Dictionary<string, int> scrolls = [];

    /// <summary>Gets the tab this page belongs to.</summary>
    public abstract MenuTab Tab { get; }

    /// <summary>Gets whether the page lays out its own scrolling areas; otherwise the menu scrolls its content.</summary>
    public virtual bool OwnScroll => false;

    /// <summary>Gets the menu context.</summary>
    protected MenuContext Context => context;

    /// <summary>Gets the game world.</summary>
    protected GameWorld World => context.World;

    /// <summary>Gets the interface.</summary>
    protected GameHud Hud => context.Hud;

    /// <summary>Gets whether the page is drawn in its compact layout.</summary>
    protected bool Compact => context.Compact;

    /// <summary>Gets the width available to the content.</summary>
    protected float Width => context.Width;

    /// <summary>Builds the controls of the page.</summary>
    public abstract Control Build();

    /// <summary>Redraws the menu.</summary>
    protected void Refresh()
        => context.Shell.Refresh();

    /// <summary>Creates a vertical scroll area that fills the space it is given and remembers how far it was scrolled when the page is redrawn.</summary>
    protected ScrollContainer Scroller(string key, Control content, int minimumHeight = 40)
    {
        ScrollContainer scroll = new() { FollowFocus = true, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, SizeFlagsVertical = Control.SizeFlags.ExpandFill, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, minimumHeight) };
        content.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        MarginContainer inset = new() { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        inset.AddThemeConstantOverride("margin_right", (int)MenuMetrics.PageInset);
        inset.AddChild(content);
        scroll.AddChild(inset);
        scroll.GetVScrollBar().ValueChanged += value => scrolls[key] = (int)value;
        if (scrolls.TryGetValue(key, out int saved) && saved > 0)
        {
            scroll.Ready += async () =>
            {
                await scroll.ToSignal(scroll.GetTree(), SceneTree.SignalName.ProcessFrame);
                await scroll.ToSignal(scroll.GetTree(), SceneTree.SignalName.ProcessFrame);
                if (GodotObject.IsInstanceValid(scroll))
                {
                    scroll.ScrollVertical = saved;
                }
            };
        }

        return scroll;
    }

    /// <summary>Creates a horizontal row when there is room, or a vertical stack in the compact layout.</summary>
    protected BoxContainer Columns(int separation = 10)
    {
        BoxContainer box = Compact ? new VBoxContainer() : new HBoxContainer();
        box.AddThemeConstantOverride("separation", separation);
        return box;
    }

    /// <summary>Creates a vertical stack.</summary>
    protected static VBoxContainer Stack(int separation = 5)
    {
        VBoxContainer box = new();
        box.AddThemeConstantOverride("separation", separation);
        return box;
    }

    /// <summary>Creates a horizontal row.</summary>
    protected static HBoxContainer Row(int separation = 6)
    {
        HBoxContainer box = new();
        box.AddThemeConstantOverride("separation", separation);
        return box;
    }
}
