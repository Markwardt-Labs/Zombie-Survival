namespace Markwardt.ZombieSurvival;

/// <summary>The look of the in game menu and of every modal panel: a worn survival journal in dark leather and metal with rust, olive and brass accents. Colors and the styleboxes painted from them live here; the widgets are in <c>MenuTheme.Widgets.cs</c>.</summary>
public static partial class MenuTheme
{
    /// <summary>The dark ground behind the journal pages.</summary>
    public static readonly Color Ink = new(0.075f, 0.068f, 0.062f);

    /// <summary>The page color inside the frame.</summary>
    public static readonly Color Paper = new(0.135f, 0.122f, 0.105f);

    /// <summary>The leather and metal of the frame.</summary>
    public static readonly Color Leather = new(0.145f, 0.125f, 0.105f);

    /// <summary>The lit edge of the frame.</summary>
    public static readonly Color Edge = new(0.36f, 0.29f, 0.2f);

    /// <summary>The thread of the stitches and the brass of the rivets.</summary>
    public static readonly Color Thread = new(0.62f, 0.5f, 0.32f);

    /// <summary>The warm yellow of titles and the selection.</summary>
    public static readonly Color Brass = new(0.95f, 0.76f, 0.43f);

    /// <summary>The rust of lines, tabs and hovered things.</summary>
    public static readonly Color Rust = new(0.62f, 0.33f, 0.17f);

    /// <summary>The olive of good things and held items.</summary>
    public static readonly Color Olive = new(0.52f, 0.62f, 0.3f);

    /// <summary>The red of danger.</summary>
    public static readonly Color Blood = new(0.82f, 0.2f, 0.18f);

    /// <summary>The main text color.</summary>
    public static readonly Color Text = new(0.92f, 0.89f, 0.82f);

    /// <summary>The color of secondary text.</summary>
    public static readonly Color Muted = new(0.64f, 0.6f, 0.55f);

    /// <summary>The color of text that cannot be used.</summary>
    public static readonly Color Faint = new(0.45f, 0.42f, 0.4f);

    /// <summary>The green of finished and available things.</summary>
    public static readonly Color Good = new(0.6f, 0.9f, 0.55f);

    /// <summary>The amber of warnings.</summary>
    public static readonly Color Warn = new(1f, 0.8f, 0.4f);

    private static readonly Dictionary<string, StyleBoxTexture> cache = [];

    private static Texture2D? frameTexture;

    private static Texture2D? paperTexture;

    /// <summary>Returns the color that hints at what kind of item a slot holds.</summary>
    public static Color CategoryColor(ItemKind kind)
        => kind switch
        {
            ItemKind.Weapon => new Color(0.78f, 0.34f, 0.22f),
            ItemKind.Medicine => new Color(0.38f, 0.76f, 0.58f),
            ItemKind.Food => new Color(0.84f, 0.64f, 0.26f),
            ItemKind.Material => new Color(0.52f, 0.58f, 0.68f),
            ItemKind.Tool => new Color(0.88f, 0.82f, 0.36f),
            _ => new Color(0.66f, 0.5f, 0.8f),
        };

    /// <summary>Returns the color of a status severity.</summary>
    public static Color SeverityColor(StatusSeverity severity)
        => severity switch
        {
            StatusSeverity.Good => Good,
            StatusSeverity.Warning => Warn,
            _ => Blood,
        };

    /// <summary>Returns the style of the frame around a window: stitched leather with metal corners. Margins are the border width.</summary>
    public static StyleBoxTexture FrameBox(int content = 12)
    {
        frameTexture ??= PaintFrame().ToTexture();
        StyleBoxTexture box = new() { Texture = frameTexture };
        box.SetTextureMargin(Side.Left, 14);
        box.SetTextureMargin(Side.Right, 14);
        box.SetTextureMargin(Side.Top, 14);
        box.SetTextureMargin(Side.Bottom, 14);
        box.SetContentMargin(Side.Left, content);
        box.SetContentMargin(Side.Right, content);
        box.SetContentMargin(Side.Top, content);
        box.SetContentMargin(Side.Bottom, content);
        box.AxisStretchHorizontal = StyleBoxTexture.AxisStretchMode.Tile;
        box.AxisStretchVertical = StyleBoxTexture.AxisStretchMode.Tile;
        return box;
    }

    /// <summary>Returns the style of a page: grained paper inside a thin dark border.</summary>
    public static StyleBoxTexture PaperBox(int content = 6)
    {
        paperTexture ??= PaintPaper().ToTexture();
        StyleBoxTexture box = new() { Texture = paperTexture };
        foreach (Side side in new[] { Side.Left, Side.Right, Side.Top, Side.Bottom })
        {
            box.SetTextureMargin(side, 4);
            box.SetContentMargin(side, content);
        }

        box.AxisStretchHorizontal = StyleBoxTexture.AxisStretchMode.Tile;
        box.AxisStretchVertical = StyleBoxTexture.AxisStretchMode.Tile;
        return box;
    }

    /// <summary>Returns a button plate: riveted rust metal that lights up under the mouse and sinks when pressed.</summary>
    public static StyleBoxTexture ButtonBox(ButtonLook look, bool compact = false)
    {
        string key = compact ? $"buttonSmall{look}" : $"button{look}";
        if (cache.TryGetValue(key, out StyleBoxTexture? found))
        {
            return found;
        }

        (Color fill, Color border) = look switch
        {
            ButtonLook.Hover => (new Color(0.27f, 0.19f, 0.14f), Brass),
            ButtonLook.Pressed => (new Color(0.33f, 0.21f, 0.14f), Brass),
            ButtonLook.Disabled => (new Color(0.11f, 0.1f, 0.095f), new Color(0.2f, 0.18f, 0.17f)),
            ButtonLook.Selected => (new Color(0.3f, 0.2f, 0.13f), Brass),
            _ => (new Color(0.18f, 0.145f, 0.12f), new Color(0.42f, 0.3f, 0.2f)),
        };
        PixelCanvas canvas = new(12, 12);
        canvas.Rect(0, 0, 12, 12, border.Darkened(0.55f));
        canvas.Rect(1, 1, 10, 10, border);
        canvas.Rect(2, 2, 8, 8, fill);
        if (look is not ButtonLook.Disabled and not ButtonLook.Pressed)
        {
            canvas.Rect(2, 2, 8, 1, fill.Lightened(0.2f));
            canvas.Rect(2, 9, 8, 1, fill.Darkened(0.3f));
        }
        else if (look == ButtonLook.Pressed)
        {
            canvas.Rect(2, 2, 8, 1, fill.Darkened(0.3f));
        }

        StyleBoxTexture box = Make(canvas, 3);
        box.SetContentMargin(Side.Left, compact ? 5 : 7);
        box.SetContentMargin(Side.Right, compact ? 5 : 7);
        box.SetContentMargin(Side.Top, compact ? (look == ButtonLook.Pressed ? 3 : 2) : (look == ButtonLook.Pressed ? 4 : 3));
        box.SetContentMargin(Side.Bottom, compact ? (look == ButtonLook.Pressed ? 1 : 2) : (look == ButtonLook.Pressed ? 2 : 3));
        cache[key] = box;
        return box;
    }

    /// <summary>Returns a recessed slot with a colored rim, for items and swatches.</summary>
    public static StyleBoxTexture SlotBox(Color rim, bool selected = false, bool hover = false, bool held = false)
    {
        string key = $"slot{rim.ToHtml()}{selected}{hover}{held}";
        if (cache.TryGetValue(key, out StyleBoxTexture? found))
        {
            return found;
        }

        Color edge = selected ? Brass : held ? Olive : hover ? Brass.Darkened(0.15f) : rim.Darkened(0.35f);
        PixelCanvas canvas = new(10, 10);
        canvas.Rect(0, 0, 10, 10, edge.Darkened(0.4f));
        canvas.Rect(1, 1, 8, 8, edge);
        canvas.Rect(2, 2, 6, 6, hover ? new Color(0.16f, 0.13f, 0.11f) : new Color(0.075f, 0.068f, 0.062f));
        canvas.Rect(2, 2, 6, 1, new Color(0.03f, 0.028f, 0.026f));
        canvas.Rect(2, 2, 1, 6, new Color(0.04f, 0.036f, 0.034f));
        canvas.Rect(2, 7, 6, 1, rim.Darkened(0.55f).WithAlpha(0.7f));
        if (selected || held)
        {
            canvas.Rect(2, 7, 6, 1, edge.WithAlpha(0.55f));
        }

        StyleBoxTexture box = Make(canvas, 3);
        cache[key] = box;
        return box;
    }

    /// <summary>Returns a folder tab. The active one is taller, in page color and edged in rust; the others sit lower and darker.</summary>
    public static StyleBoxTexture TabBox(bool active, bool hover = false)
    {
        string key = $"tab{active}{hover}";
        if (cache.TryGetValue(key, out StyleBoxTexture? found))
        {
            return found;
        }

        PixelCanvas canvas = new(14, 16);
        int top = active ? 0 : 3;
        Color body = active ? Paper.Lightened(0.06f) : hover ? new Color(0.2f, 0.15f, 0.12f) : new Color(0.1f, 0.088f, 0.078f);
        Color rim = active ? Rust.Lightened(0.15f) : hover ? Rust : new Color(0.28f, 0.2f, 0.14f);
        canvas.Rect(0, top, 14, 16 - top, rim.Darkened(0.5f));
        canvas.Rect(1, top + 1, 12, 15 - top, rim);
        canvas.Rect(2, top + 2, 10, 14 - top, body);
        canvas.Put(0, top, new Color(0, 0, 0, 0));
        canvas.Put(13, top, new Color(0, 0, 0, 0));
        if (active)
        {
            canvas.Rect(2, top + 2, 10, 1, body.Lightened(0.14f));
            canvas.Rect(1, 15, 12, 1, body);
        }

        StyleBoxTexture box = Make(canvas, 5);
        box.SetTextureMargin(Side.Top, 5);
        box.SetTextureMargin(Side.Bottom, 2);
        box.SetContentMargin(Side.Left, 7);
        box.SetContentMargin(Side.Right, 7);
        box.SetContentMargin(Side.Top, active ? 3 : 6);
        box.SetContentMargin(Side.Bottom, 3);
        cache[key] = box;
        return box;
    }

    /// <summary>Returns the style of the tooltip.</summary>
    public static StyleBoxFlat TooltipBox()
    {
        StyleBoxFlat box = UiKit.Box(new Color(0.06f, 0.055f, 0.05f, 0.97f), Rust, 1, 5, 1);
        return box;
    }

    /// <summary>Returns a flat strip for the header: dark with a rust line under it.</summary>
    public static StyleBoxFlat HeaderBox()
    {
        StyleBoxFlat box = new() { BgColor = Ink, BorderColor = Rust };
        box.SetBorderWidthAll(0);
        box.BorderWidthBottom = 2;
        box.ContentMarginLeft = 8f;
        box.ContentMarginRight = 8f;
        box.ContentMarginTop = 3f;
        box.ContentMarginBottom = 3f;
        return box;
    }

    /// <summary>Returns a small framed box for a request, a goal or a recipe.</summary>
    public static StyleBoxFlat CardBox(Color rim, bool lit = false)
    {
        StyleBoxFlat box = UiKit.Box(lit ? new Color(0.17f, 0.15f, 0.115f) : new Color(0.105f, 0.093f, 0.082f), rim, 1, 6, 1);
        box.BorderWidthLeft = 3;
        return box;
    }

    private static StyleBoxTexture Make(PixelCanvas canvas, int margin)
    {
        StyleBoxTexture box = new() { Texture = canvas.ToTexture() };
        foreach (Side side in new[] { Side.Left, Side.Right, Side.Top, Side.Bottom })
        {
            box.SetTextureMargin(side, margin);
        }

        box.AxisStretchHorizontal = StyleBoxTexture.AxisStretchMode.Tile;
        box.AxisStretchVertical = StyleBoxTexture.AxisStretchMode.Tile;
        return box;
    }

    private static PixelCanvas PaintFrame()
    {
        int size = 48;
        PixelCanvas canvas = new(size, size);
        Color dark = Leather.Darkened(0.55f);
        canvas.Rect(0, 0, size, size, dark);
        canvas.Rect(1, 1, size - 2, size - 2, Leather);
        canvas.Rect(2, 2, size - 4, size - 4, Leather.Lightened(0.04f));
        canvas.Speckle(0, 0, size, size, Leather, 11, 0.32f, 0.07f);
        // The lit rim and the groove that holds the page.
        canvas.Frame(1, 1, size - 2, size - 2, Edge);
        canvas.Frame(2, 2, size - 4, size - 4, Edge.Darkened(0.5f));
        canvas.Frame(11, 11, size - 22, size - 22, dark);
        canvas.Frame(12, 12, size - 24, size - 24, Edge.Darkened(0.35f));
        canvas.Frame(13, 13, size - 26, size - 26, Ink);
        // Stitches: a dashed thread whose period divides the tiled stretch.
        for (int i = 14; i < size - 14; i++)
        {
            if (i % 4 < 2)
            {
                canvas.Put(i, 6, Thread);
                canvas.Put(i, size - 7, Thread);
                canvas.Put(6, i, Thread);
                canvas.Put(size - 7, i, Thread);
            }
        }

        // Corner plates with rivets, and a strip of tape across two of them.
        foreach ((int x, int y) in new[] { (2, 2), (size - 12, 2), (2, size - 12), (size - 12, size - 12) })
        {
            canvas.Bevel(x, y, 10, 10, Edge.Darkened(0.2f), 0.25f, 0.4f);
            canvas.Put(x + 3, y + 3, Thread.Lightened(0.35f));
            canvas.Put(x + 4, y + 3, Thread);
            canvas.Put(x + 3, y + 4, Thread.Darkened(0.2f));
            canvas.Put(x + 4, y + 4, Thread.Darkened(0.3f));
            canvas.Put(x + 7, y + 7, Thread.Lightened(0.2f));
        }

        Color tape = new(0.72f, 0.66f, 0.48f, 0.92f);
        canvas.Polygon([new Vector2I(1, 9), new Vector2I(9, 1), new Vector2I(12, 1), new Vector2I(1, 12)], tape);
        canvas.Polygon([new Vector2I(size - 2, size - 10), new Vector2I(size - 10, size - 2), new Vector2I(size - 13, size - 2), new Vector2I(size - 2, size - 13)], tape);
        return canvas;
    }

    private static PixelCanvas PaintPaper()
    {
        int size = 32;
        PixelCanvas canvas = new(size, size);
        canvas.Rect(0, 0, size, size, Ink);
        canvas.Rect(1, 1, size - 2, size - 2, Paper.Darkened(0.35f));
        canvas.Rect(2, 2, size - 4, size - 4, Paper);
        canvas.Speckle(2, 2, size - 4, size - 4, Paper, 5, 0.22f, 0.045f);
        for (int y = 5; y < size - 3; y += 6)
        {
            canvas.Rect(3, y, size - 6, 1, Paper.Lightened(0.025f));
        }

        canvas.Rect(2, 2, size - 4, 1, Paper.Darkened(0.4f));
        canvas.Rect(2, 2, 1, size - 4, Paper.Darkened(0.25f));
        return canvas;
    }
}

/// <summary>The states a button plate is painted in.</summary>
public enum ButtonLook
{
    Normal,
    Hover,
    Pressed,
    Disabled,
    Selected,
}
