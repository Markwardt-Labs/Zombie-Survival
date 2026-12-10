namespace Markwardt.ZombieSurvival;

/// <summary>Paints the states of containers over their own sprites: the opened door, drawer or lid of one that was searched, the padlock of a locked one, the full and empty safehouse cache. Overlays are made from the opaque pixels of the prop's own picture, so they fit every furniture and street prop, and are cached by a bounded key.</summary>
public static class ContainerStateArt
{
    private static readonly int cacheLimit = 192;

    private static readonly Dictionary<string, Texture2D> cache = [];

    private static readonly Color dark = new(0.06f, 0.05f, 0.07f);

    private static readonly Dictionary<string, Vector2> padlockSpots = [];

    // The row where the cabinet itself begins on furniture with something standing on it (a television, a mirror, bottles, a counter top), so a door or drawer opens in the cabinet and not across what stands there.
    private static readonly Dictionary<string, int> cabinetTops = new()
    {
        ["tv_stand"] = 22,
        ["vanity"] = 30,
        ["bar_counter"] = 21,
        ["altar"] = 13,
        ["sink_counter"] = 11,
        ["kitchen_island"] = 11,
        ["lab_bench"] = 24,
    };

    /// <summary>Returns the overlay of an opened container, the size of its prop plus the lift above it and the pad on both sides; the prop's top left sits at (pad, lift) in it.</summary>
    public static Texture2D Opened(string key, ContainerKind kind, Texture2D prop)
        => Cached($"o{key}:{kind}", () => PaintOpened(key, kind, prop));

    /// <summary>Returns the picture of a padlock, shut or hanging open on its hasp.</summary>
    public static Texture2D Padlock(bool open)
        => Cached($"lock{open}", () => PaintPadlock(open));

    /// <summary>Returns where on its prop a padlock hangs, from the prop's top left: the spot nearest the usual one (the cab of a truck) where the whole body of the lock lies on the thing itself, so it never hangs in the air beside a narrow or oddly shaped prop.</summary>
    public static Vector2 PadlockAt(string key, Texture2D prop, bool flip)
    {
        string spot = $"{key}:{flip}";
        if (!padlockSpots.TryGetValue(spot, out Vector2 at))
        {
            if (padlockSpots.Count >= cacheLimit)
            {
                padlockSpots.Clear();
            }

            at = FindPadlockSpot(ContainerLooks.PropOf(key), prop.GetImage(), flip);
            padlockSpots[spot] = at;
        }

        return at;
    }

    /// <summary>Returns the dark gap left on the floor and the wall where a piece of furniture that hid a stash was slid aside.</summary>
    public static Texture2D SecretGap(int width, int height)
        => Cached($"gap{width}x{height}", () => PaintGap(width, height));

    /// <summary>Returns the picture of the safehouse supply cache after it was emptied: the lid propped over a dark, bare inside.</summary>
    public static Texture2D EmptyCache()
        => Cached("cacheEmpty", PaintEmptyCache);

    /// <summary>Returns an event supply crate after it was opened, at the size of the shut crate: the box stands open and bare, its lid leans against it and the packing cloth and straw lie on the ground.</summary>
    public static Texture2D OpenedSupplyCrate(Vector2I size)
        => Cached($"supplyOpen{size}", () => PaintOpenedSupplyCrate(size));

    private static Texture2D Cached(string key, Func<PixelCanvas> paint)
    {
        if (!cache.TryGetValue(key, out Texture2D? texture))
        {
            if (cache.Count >= cacheLimit)
            {
                cache.Clear();
            }

            texture = paint().ToTexture();
            cache[key] = texture;
        }

        return texture;
    }

    // The trucks whose container is their cab, which stands at the right of the sprite.
    private static bool HasCab(string propId)
        => propId is "truck" or "army_truck" or "tow_truck";

    private static Vector2 FindPadlockSpot(string propId, Image image, bool flip)
    {
        int w = image.GetWidth();
        int h = image.GetHeight();
        float across = HasCab(propId) ? 0.74f : 0.22f;
        Vector2 usual = new(MathF.Round((w * across) - 4f), MathF.Round(h * 0.42f));
        if (flip && HasCab(propId))
        {
            usual.X = w - usual.X - 7f;
        }

        bool Holds(int left, int top)
        {
            // The body of the lock is the lower five rows of its picture, seven pixels wide.
            for (int y = top + 5; y < top + 10; y++)
            {
                for (int x = left; x < left + 7; x++)
                {
                    if (x < 0 || y < 0 || x >= w || y >= h || image.GetPixel(flip ? w - 1 - x : x, y).A <= 0.5f)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        Vector2 best = usual;
        float nearest = float.MaxValue;
        for (int top = -5; top <= h - 10; top++)
        {
            for (int left = 0; left <= w - 7; left++)
            {
                float distance = usual.DistanceSquaredTo(new Vector2(left, top));
                if (distance < nearest && Holds(left, top))
                {
                    best = new Vector2(left, top);
                    nearest = distance;
                }
            }
        }

        return best;
    }

    private static PixelCanvas PaintOpened(string key, ContainerKind kind, Texture2D prop)
    {
        string propId = ContainerLooks.PropOf(key);
        ContainerOpening opening = ContainerLooks.OpeningOf(propId, kind);
        int lift = ContainerLooks.Lift(opening);
        int pad = ContainerLooks.Pad(opening);
        Image image = prop.GetImage();
        int w = image.GetWidth();
        int h = image.GetHeight();
        PixelCanvas c = new(w + (pad * 2), h + lift);
        bool Solid(int x, int y)
            => x >= 0 && y >= 0 && x < w && y < h && image.GetPixel(x, y).A > 0.5f;

        Color body = BodyColor(image, w, h);
        int top = 0;
        while (top < h && !Enumerable.Range(0, w).Any(x => Solid(x, top)))
        {
            top++;
        }

        if (opening is ContainerOpening.Door or ContainerOpening.Drawer && cabinetTops.TryGetValue(propId, out int cabinet))
        {
            top = cabinet;
        }

        int bodyHeight = Math.Max(4, h - top);
        void Dark(int x, int y, int width, int height, Color color)
        {
            for (int py = y; py < y + height; py++)
            {
                for (int px = x; px < x + width; px++)
                {
                    if (Solid(px, py))
                    {
                        c.Put(px + pad, py + lift, color);
                    }
                }
            }
        }

        switch (opening)
        {
            case ContainerOpening.Door when HasCab(propId):
                DoorOpen(c, w, top, bodyHeight, pad, lift, body, false, Dark, 0.76f);
                break;
            // The cart's umbrella stands over it: the drawer is in the cart below.
            // The right hand door of the stand, beside the recorder.
            case ContainerOpening.Door when propId == "tv_stand":
                DoorOpen(c, w, top, bodyHeight, pad, lift, body, false, Dark, 0.54f);
                break;
            // The top drawer of the left hand stack, beside the knee hole.
            case ContainerOpening.Drawer when propId == "vanity":
                DrawerOpen(c, w, top, bodyHeight, pad, lift, body, Dark, 0.05f, 0.26f, 0.07f);
                break;
            case ContainerOpening.Drawer when propId == "food_cart":
                DrawerOpen(c, w, top, bodyHeight, pad, lift, body, Dark, 0.68f, 0.4f);
                break;
            case ContainerOpening.Door or ContainerOpening.Safe:
                DoorOpen(c, w, top, bodyHeight, pad, lift, body, opening == ContainerOpening.Safe, Dark);
                break;
            case ContainerOpening.Drawer:
                DrawerOpen(c, w, top, bodyHeight, pad, lift, body, Dark);
                break;
            case ContainerOpening.Gap:
                GapOpen(w, top, bodyHeight, Dark);
                break;
            // A lid across the whole top of a car or a bed would float over it: a car has a door ajar, a bed a drawer pulled from under it.
            case ContainerOpening.Lid when w > 56 && key.StartsWith("car:", StringComparison.Ordinal):
                DoorOpen(c, w, top, bodyHeight, pad, lift, body, false, Dark);
                break;
            case ContainerOpening.Lid when w > 56:
                DrawerOpen(c, w, top, bodyHeight, pad, lift, body, Dark, 0.68f, 0.36f);
                break;
            case ContainerOpening.Lid:
                LidOpen(c, TopSurface(w, h, top, Solid), pad, lift, body, Dark);
                break;
            default:
                SmashOpen(c, w, top, bodyHeight, pad, lift, Dark);
                break;
        }

        return c;
    }

    private static Color BodyColor(Image image, int w, int h)
    {
        float r = 0f;
        float g = 0f;
        float b = 0f;
        int count = 0;
        for (int y = h / 3; y < h; y++)
        {
            for (int x = w / 4; x < w - (w / 4); x++)
            {
                Color pixel = image.GetPixel(x, y);
                if (pixel.A > 0.5f)
                {
                    r += pixel.R;
                    g += pixel.G;
                    b += pixel.B;
                    count++;
                }
            }
        }

        return count == 0 ? new Color(0.5f, 0.45f, 0.4f) : new Color(r / count, g / count, b / count);
    }

    private static void DoorOpen(PixelCanvas c, int w, int top, int bodyHeight, int pad, int lift, Color body, bool safe, Action<int, int, int, int, Color> darken, float? at = null)
    {
        // A wide sprite is a vehicle or a truck: only one door of it cracks open.
        bool wide = w > 56;
        int openX = (int)(w * (at ?? (wide ? 0.4f : safe ? 0.28f : 0.34f)));
        int openW = wide ? Math.Max(5, (int)(w * 0.1f)) : Math.Max(4, (int)(w * (safe ? 0.5f : 0.4f)));
        int openY = top + (int)(bodyHeight * (wide ? 0.34f : 0.2f));
        int openH = wide ? Math.Max(6, (int)(bodyHeight * 0.4f)) : Math.Max(4, (int)(bodyHeight * (safe ? 0.6f : 0.62f)));
        darken(openX, openY, openW, openH, dark);
        darken(openX, openY + (openH / 2), openW, 1, new Color(0.2f, 0.18f, 0.2f));
        darken(openX + 1, openY + 1, 1, openH - 2, new Color(0.14f, 0.12f, 0.14f));

        // The door swings out to the left of the opening, seen nearly edge on.
        int doorW = safe ? 5 : 3;
        int doorX = pad + openX - doorW;
        Color slab = safe ? body.Darkened(0.2f) : body.Lightened(0.08f);
        c.Rect(doorX, lift + openY - 1, doorW, openH + 2, slab);
        c.Rect(doorX, lift + openY - 1, doorW, 1, slab.Lightened(0.3f));
        c.Rect(doorX, lift + openY - 1, 1, openH + 2, slab.Lightened(0.2f));
        c.Rect(doorX + doorW - 1, lift + openY, 1, openH, slab.Darkened(0.35f));
        if (safe)
        {
            c.Rect(doorX + 1, lift + openY + (openH / 2) - 1, 3, 3, new Color(0.66f, 0.58f, 0.3f));
            c.Set(doorX + 2, lift + openY + (openH / 2), new Color(0.3f, 0.26f, 0.12f));
        }
    }

    private static void DrawerOpen(PixelCanvas c, int w, int top, int bodyHeight, int pad, int lift, Color body, Action<int, int, int, int, Color> darken, float at = 0.38f, float span = 0.6f, float? left = null)
    {
        int y = top + (int)(bodyHeight * at);
        int x = Math.Max(1, (int)(w * (left ?? ((1f - span) / 2f))));
        int width = Math.Max(6, (int)(w * span));
        darken(x, y - 1, width, 2, dark);
        // The drawer front slides out toward the viewer and drops a little, showing the lighter inside as a strip over it.
        Color front = body.Lightened(0.1f);
        c.Rect(pad + x - 1, lift + y + 1, width + 2, 4, front);
        c.Rect(pad + x - 1, lift + y + 1, width + 2, 1, front.Lightened(0.35f));
        c.Rect(pad + x - 1, lift + y + 4, width + 2, 1, front.Darkened(0.4f));
        c.Rect(pad + x + (width / 2) - 1, lift + y + 2, 3, 1, new Color(0.62f, 0.56f, 0.4f));
        c.Rect(pad + x + 1, lift + y + 5, width - 2, 1, new Color(0f, 0f, 0f, 0.35f));
    }

    private static void GapOpen(int w, int top, int bodyHeight, Action<int, int, int, int, Color> darken)
    {
        // Three slots where a box or a book was taken out, one on each third of the unit.
        for (int i = 0; i < 3; i++)
        {
            int x = (int)(w * (0.14f + (i * 0.28f)));
            int y = top + (int)(bodyHeight * (0.12f + ((i * 2 % 3) * 0.22f)));
            darken(x, y, Math.Max(3, w / 9), Math.Max(4, bodyHeight / 7), dark);
        }
    }

    // The first row wide enough to be a top surface, so a lid is not hung from a handle or a bottle standing above it.
    private static (int X, int Y, int Width) TopSurface(int w, int h, int top, Func<int, int, bool> solid)
    {
        int needed = Math.Max(8, w / 4);
        for (int y = top; y < h; y++)
        {
            int start = 0;
            for (int x = 0; x <= w; x++)
            {
                if (x < w && solid(x, y))
                {
                    continue;
                }

                if (x - start >= needed)
                {
                    return (start, y, x - start);
                }

                start = x + 1;
            }
        }

        return (0, top, w);
    }

    private static void LidOpen(PixelCanvas c, (int X, int Y, int Width) surface, int pad, int lift, Color body, Action<int, int, int, int, Color> darken)
    {
        int x = surface.X + (surface.Width / 12);
        int width = Math.Max(6, surface.Width - ((surface.Width / 12) * 2));
        darken(x, surface.Y, width, 2, dark);
        darken(x + 1, surface.Y + 2, width - 2, 1, new Color(0.18f, 0.16f, 0.18f));
        // The lid is propped at the back, a thin slab above the top edge slanting up to the right.
        Color lid = body.Lightened(0.12f);
        int topY = lift + surface.Y;
        for (int i = 0; i < width; i++)
        {
            int rise = 1 + (i * 3 / width);
            c.Rect(pad + x + i, topY - rise - 1, 1, 2, lid);
            c.Put(pad + x + i, topY - rise - 2, lid.Lightened(0.35f));
        }

        c.Rect(pad + x, topY - 2, 1, 2, lid.Darkened(0.4f));
    }

    private static void SmashOpen(PixelCanvas c, int w, int top, int bodyHeight, int pad, int lift, Action<int, int, int, int, Color> darken)
    {
        int x = (int)(w * 0.18f);
        int width = Math.Max(5, (int)(w * 0.55f));
        int y = top + (int)(bodyHeight * 0.2f);
        int height = Math.Max(5, (int)(bodyHeight * 0.45f));
        darken(x, y, width, height, new Color(0.04f, 0.05f, 0.07f));
        Color glass = new(0.82f, 0.9f, 0.94f);
        // Cracks radiate from the hole and a few shards lie on the ground in front.
        int cx = pad + x + (width / 2);
        int cy = lift + y + (height / 2);
        c.Line(cx, cy, cx - (width / 2) - 1, cy - (height / 2) - 1, glass);
        c.Line(cx, cy, cx + (width / 2), cy - (height / 2) - 1, glass);
        c.Line(cx, cy, cx + (width / 2), cy + (height / 2), glass.Darkened(0.2f));
        c.Set(cx - 2, lift + top + bodyHeight - 1, glass);
        c.Set(cx + 3, lift + top + bodyHeight - 2, glass.Darkened(0.2f));
    }

    private static PixelCanvas PaintPadlock(bool open)
    {
        PixelCanvas c = new(8, 11);
        Color steel = new(0.72f, 0.74f, 0.78f);
        Color brass = new(0.82f, 0.66f, 0.24f);
        if (open)
        {
            // The shackle swings up and to the side, hanging from one post.
            c.Rect(1, 0, 2, 5, steel);
            c.Rect(1, 0, 4, 1, steel);
            c.Rect(4, 0, 1, 2, steel);
        }
        else
        {
            c.Rect(1, 1, 1, 4, steel);
            c.Rect(5, 1, 1, 4, steel);
            c.Rect(2, 0, 3, 1, steel);
        }

        c.Rect(0, 5, 7, 5, brass);
        c.Rect(0, 5, 7, 1, brass.Lightened(0.35f));
        c.Rect(0, 9, 7, 1, brass.Darkened(0.4f));
        c.Rect(3, 6, 1, 2, new Color(0.14f, 0.1f, 0.04f));
        c.Outline(new Color(0.08f, 0.07f, 0.06f));
        return c;
    }

    private static PixelCanvas PaintGap(int width, int height)
    {
        PixelCanvas c = new(Math.Max(1, width), Math.Max(1, height));
        for (int y = 0; y < c.Height; y++)
        {
            float shade = 0.03f + (0.05f * y / Math.Max(1, c.Height));
            c.Rect(0, y, c.Width, 1, new Color(shade, shade * 0.9f, shade * 1.1f));
        }

        c.Rect(0, 0, 1, c.Height, new Color(0.2f, 0.17f, 0.15f));
        return c;
    }

    private static PixelCanvas PaintOpenedSupplyCrate(Vector2I size)
    {
        PixelCanvas c = new(size.X, size.Y);
        int gy = size.Y - 2;
        StreetRamp box = StreetRamp.Hex(0x5a6c4a);
        StreetRamp cloth = StreetRamp.Hex(0xe8e4dc);
        Color straw = new(0.82f, 0.68f, 0.36f);

        // The open box: a dark mouth above the front boards, which lose their lid.
        StreetPaint.Slab(c, 2, 12, 28, gy - 12, box);
        c.Rect(3, 9, 26, 5, dark);
        c.Rect(3, 8, 26, 1, box.Dark);
        c.Rect(2, 14, 28, 1, box.Light);
        c.Rect(2, gy - 8, 28, 1, box.Dark);
        c.Rect(5, 15, 2, gy - 15, box.Dark);
        c.Rect(25, 15, 2, gy - 15, box.Dark);
        for (int i = 0; i < 5; i++)
        {
            c.Line(7 + (i * 4), 12, 5 + (i * 4) + ((i % 2) * 3), 7 + (i % 3), straw);
        }

        // The lid leans against the right side.
        c.Polygon([new(29, gy - 1), new(34, 5), new(37, 6), new(33, gy)], box.Mid);
        c.Line(34, 5, 29, gy - 1, box.Light);
        c.Line(37, 6, 33, gy, box.Dark);

        // The packing cloth pulled out over the front corner, with straw on the ground.
        c.Polygon([new(0, gy), new(1, gy - 5), new(7, gy - 7), new(12, gy - 3), new(15, gy)], cloth.Mid);
        c.Line(1, gy - 5, 7, gy - 7, cloth.Light);
        c.Line(4, gy - 2, 10, gy - 3, cloth.Dark);
        for (int i = 0; i < 6; i++)
        {
            c.Line(14 + (i * 4), gy, 16 + (i * 4), gy - 1 - (i % 2), straw);
        }

        c.Outline(StreetPalette.Outline);
        return c;
    }

    private static PixelCanvas PaintEmptyCache()
    {
        PixelCanvas c = new(34, 30);
        Color olive = new(0.34f, 0.42f, 0.28f);
        Color band = new(0.22f, 0.27f, 0.18f);
        c.Rect(1, 6, 32, 22, olive);
        c.Rect(1, 6, 32, 3, band);
        c.Rect(1, 25, 32, 3, band);
        c.Rect(0, 8, 2, 18, band);
        c.Rect(32, 8, 2, 18, band);
        c.Rect(1, 12, 32, 1, band);
        c.Rect(1, 21, 32, 1, band);
        c.Rect(14, 14, 6, 6, new Color(0.7f, 0.7f, 0.66f));
        c.Rect(16, 13, 2, 8, new Color(0.7f, 0.7f, 0.66f));
        c.Rect(15, 16, 4, 2, new Color(0.5f, 0.14f, 0.12f));
        c.Rect(16, 15, 2, 4, new Color(0.5f, 0.14f, 0.12f));
        // The lid stands open at the back over a bare, dark inside.
        c.Rect(3, 3, 28, 4, new Color(0.04f, 0.04f, 0.05f));
        c.Rect(4, 6, 26, 1, new Color(0.14f, 0.15f, 0.12f));
        c.Rect(2, 0, 30, 3, olive.Lightened(0.12f));
        c.Rect(2, 0, 30, 1, olive.Lightened(0.35f));
        c.Rect(2, 2, 30, 1, band);
        c.Outline(new Color(0.1f, 0.1f, 0.08f));
        return c;
    }
}
