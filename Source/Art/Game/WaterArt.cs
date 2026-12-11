namespace Markwardt.ZombieSurvival;

/// <summary>Paints what shows the water of a source over its own picture: the drip of a tap, the level in a cooler jug, a rag knotted on a spout that is drawn empty, a hydrant with its cap off and green scum with flies on standing water. Every picture is the size of the piece it lies on.</summary>
public static class WaterArt
{
    /// <summary>The frames of the drip and of the flies.</summary>
    public static readonly int Frames = 4;

    private static readonly Color clearWater = StreetPalette.Hex(0x9ad4f0);

    private static readonly Color clearDeep = StreetPalette.Hex(0x4a8ab8);

    private static readonly Color rust = StreetPalette.Hex(0xa8642c);

    private static readonly Color rustDeep = StreetPalette.Hex(0x6a3c1c);

    private static readonly Color scum = StreetPalette.Hex(0x7a9a2c);

    private static readonly Color scumLight = StreetPalette.Hex(0xa8bc3c);

    private static readonly Color scumDeep = StreetPalette.Hex(0x46601c);

    private static readonly Color fly = StreetPalette.Hex(0x18141c);

    private static readonly Color wing = StreetPalette.Hex(0x6a6a74);

    /// <summary>Paints the overlay of one source.</summary>
    /// <param name="propId">The piece.</param>
    /// <param name="width">The width of the piece's picture.</param>
    /// <param name="height">The height of the piece's picture.</param>
    /// <param name="look">The look of the piece.</param>
    /// <param name="capacity">The drinks it holds, or -1 when it never runs out.</param>
    /// <param name="left">The drinks left, or -1 when it never runs out.</param>
    /// <param name="foul">Whether the water is foul.</param>
    /// <param name="used">Whether somebody has drawn from it.</param>
    /// <param name="frame">The frame of the animation.</param>
    public static PixelCanvas Paint(string propId, int width, int height, int look, int capacity, int left, bool foul, bool used, int frame)
    {
        PixelCanvas c = new(width, height);
        // Drawn empty by someone, as against a pipe that was dry all along, which just shows nothing.
        bool spent = capacity > 0 && left == 0;
        bool running = left != 0;
        switch (propId)
        {
            case "bath_sink":
                if (running)
                {
                    Drip(c, 11, 7, 10, foul, frame);
                    Stain(c, 10, 11, 4, foul);
                }
                else if (spent)
                {
                    Rag(c, 9, 2, StreetPalette.Hex(0xc0443a));
                }

                break;
            case "sink_counter":
                if (running)
                {
                    Drip(c, 31, 4, 7, foul, frame);
                    Stain(c, 29, 8, 5, foul);
                }
                else if (spent)
                {
                    Rag(c, 23, 2, StreetPalette.Hex(0xc0443a));
                }

                break;
            case "water_cooler":
                Jug(c, look, capacity, left);
                break;
            case "hydrant":
                Hydrant(c, running, spent, used, foul, frame);
                break;
            case "water_fountain":
                if (running)
                {
                    c.Rect(2, 7, 11, 3, foul ? rustDeep : clearDeep);
                    c.Rect(3, 7, 4, 1, foul ? rust : clearWater);
                    // The little arc from the nozzle into the bowl.
                    c.Rect(8, 3, 1, 1, foul ? rust : clearWater);
                    c.Rect(7, 4, 1, 1, foul ? rust : clearWater);
                    Drip(c, 6, 4, 7, foul, frame);
                }
                else
                {
                    c.Rect(2, 7, 11, 3, StreetPalette.Concrete.Dark);
                    c.Rect(4, 8, 3, 2, StreetPalette.Hex(0x8a6a2c));
                    c.Rect(9, 7, 2, 1, StreetPalette.Hex(0x6a4a20));
                    c.Rect(8, 3, 1, 1, StreetPalette.Steel.Dark);
                    if (spent)
                    {
                        Rag(c, 9, 2, StreetPalette.Hex(0xc8c0a8));
                    }
                }

                break;
            case "stone_fountain":
                if (foul)
                {
                    Scum(c, new Rect2I(10, height - 13, 36, 6), 11);
                    Scum(c, new Rect2I(17, 13, 22, 4), 23);
                    Flies(c, 36, height - 22, frame);
                    Flies(c, 16, 9, frame + 2);
                }

                break;
            case "plaza_fountain":
                if (foul)
                {
                    Scum(c, new Rect2I(6, 42, 84, 5), 7);
                    Scum(c, new Rect2I(33, 17, 30, 3), 5);
                    Flies(c, 72, 32, frame);
                    Flies(c, 20, 34, frame + 2);
                }

                break;
            case "manor_fountain":
                if (foul)
                {
                    Scum(c, new Rect2I(6, 36, 60, 4), 13);
                    Scum(c, new Rect2I(21, 15, 30, 4), 17);
                    Flies(c, 54, 26, frame);
                    Flies(c, 12, 28, frame + 2);
                }
                else
                {
                    Jets(c, frame);
                }

                break;
            case "water_trough":
                if (foul)
                {
                    Scum(c, new Rect2I(6, height - 21, 38, 6), 3);
                    Flies(c, 34, 3, frame);
                }

                break;
        }

        return c;
    }

    /// <summary>Returns whether the overlay of a piece moves.</summary>
    public static bool Animates(string propId, int left, bool foul)
        => propId switch
        {
            "water_cooler" or "stone_well" or "wellhead" => false,
            "stone_fountain" or "plaza_fountain" or "water_trough" => foul,
            _ => left != 0,
        };

    // The arcs the fountain sprays, drops that travel down them and rings where they fall into the basin.
    private static void Jets(PixelCanvas c, int frame)
    {
        Color drop = StreetPalette.Hex(0xeaf6ff);
        float phase = (frame % Frames) / (float)Frames;
        Color spray = ManorPalette.Hex(0x9cc4dc);
        Color water = ManorPalette.Hex(0x4b7a98);
        c.Set(36, 2, ManorPalette.Hex(0xe0f0ff));
        c.Set(30, 8, spray);
        c.Set(43, 9, spray);
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 14; i++)
            {
                float t = i / 14f;
                int px = 36 + (side * (int)(2 + (t * 18f)));
                int py = 5 + (int)((t * t * 11f) + (t * -3f));
                c.Set(px, py, spray);
                c.Set(px, py + 1, water);
            }

            for (int i = 0; i < 10; i++)
            {
                float t = i / 10f;
                int px = 36 + (side * (int)(15 + (t * 14f)));
                int py = 20 + (int)(t * t * 16f);
                c.Set(px, py, spray);
                c.Set(px, py + 1, water.Shadowed(0.1f));
            }

            for (int i = 0; i < 3; i++)
            {
                float t = (i + phase) / 3f;
                c.Rect(36 + (side * (int)(2 + (t * 18f))), 5 + (int)((t * t * 11f) + (t * -3f)), 1, 2, drop);
                c.Rect(36 + (side * (int)(15 + (t * 14f))), 20 + (int)(t * t * 16f), 1, 2, drop);
            }

            int ring = 1 + (frame % Frames);
            c.Set(36 + (side * 28) - ring, 38, drop);
            c.Set(36 + (side * 28) + ring, 38, drop);
        }
    }

    // A drop that swells under the spout, falls and splashes.
    private static void Drip(PixelCanvas c, int x, int from, int to, bool foul, int frame)
    {
        Color light = foul ? rust : clearWater;
        Color deep = foul ? rustDeep : clearDeep;
        switch (frame % Frames)
        {
            case 0:
                c.Rect(x, from, 1, 2, light);
                break;
            case 1:
                c.Rect(x, ((from + to) / 2) - 1, 1, 2, light);
                c.Rect(x, from, 1, 1, deep);
                break;
            case 2:
                c.Rect(x, to - 1, 1, 2, light);
                break;
            default:
                c.Rect(x - 1, to, 3, 1, deep);
                c.Set(x - 2, to - 1, light);
                c.Set(x + 2, to - 1, light);
                break;
        }
    }

    private static void Stain(PixelCanvas c, int x, int y, int width, bool foul)
        => c.Rect(x, y, width, 1, foul ? rust : clearDeep);

    // A strip of cloth knotted on, the survivor's mark for dry.
    private static void Rag(PixelCanvas c, int x, int y, Color cloth)
    {
        c.Rect(x, y, 6, 3, cloth);
        c.Rect(x + 1, y, 4, 1, cloth.Lightened(0.25f));
        c.Rect(x + 4, y + 3, 2, 4, cloth);
        c.Rect(x + 3, y + 3, 1, 2, cloth.Darkened(0.25f));
        c.Rect(x, y + 3, 2, 2, cloth.Darkened(0.15f));
    }

    // The jug is painted over from the top down as it empties.
    private static void Jug(PixelCanvas c, int look, int capacity, int left)
    {
        // The look without a jug has nothing to show.
        if (look == 1 || capacity <= 0 || left >= capacity)
        {
            return;
        }

        float share = (float)Math.Max(0, left) / capacity;
        int bottom = 16;
        int surface = bottom - (int)MathF.Round((look == 2 ? 4f : 13f) * share);
        bool green = look == 3;
        c.Rect(3, 3, 10, surface - 3, StreetPalette.Hex(green ? 0xb0ccbc : 0xc4d4d8));
        c.Rect(3, 3, 1, surface - 3, StreetPalette.Hex(green ? 0xd8eee0 : 0xeaf6f8));
        c.Rect(12, 3, 1, surface - 3, StreetPalette.Hex(green ? 0x7a9c8a : 0x8aa0ac));
        if (left > 0)
        {
            c.Rect(3, surface, 10, 1, clearWater);
        }
        else
        {
            c.Rect(3, bottom - 1, 10, 1, StreetPalette.Hex(0x8aa0ac));
            c.Rect(6, 7, 1, 4, StreetPalette.Hex(0x8aa0ac));
        }
    }

    private static void Hydrant(PixelCanvas c, bool running, bool spent, bool used, bool foul, int frame)
    {
        int gy = c.Height - 2;
        Color deep = foul ? rustDeep : clearDeep;
        if (used)
        {
            // What was let out lies at its foot.
            c.Rect(1, gy, 12, 2, deep);
            c.Rect(3, gy, 4, 1, foul ? rust : clearWater);
        }

        if (running)
        {
            Drip(c, 7, 16, gy, foul, frame);
            c.Rect(6, 15, 3, 1, foul ? rust : clearWater);
            return;
        }

        if (!spent)
        {
            return;
        }

        // The front cap is off, hanging by its chain over the open mouth.
        c.Rect(6, 13, 3, 3, StreetPalette.Soot);
        c.Set(9, 15, StreetPalette.Steel.Light);
        c.Set(10, 16, StreetPalette.Steel.Mid);
        c.Set(10, 17, StreetPalette.Steel.Light);
        c.Rect(9, 18, 3, 3, StreetPalette.Iron.Light);
        c.Set(10, 19, StreetPalette.Iron.Dark);
    }

    // Ragged mats of weed, flat as they float, with a darker underside and a few loose flecks between them.
    private static void Scum(PixelCanvas c, Rect2I water, int seed)
    {
        int x = water.Position.X + (seed % 3);
        for (int mat = 0; x < water.End.X - 2; mat++)
        {
            int width = Math.Min(4 + (((mat * 5) + seed) % 6), water.End.X - x);
            int y = water.Position.Y + (((mat * 3) + seed) % Math.Max(1, water.Size.Y - 2));
            c.Rect(x + 1, y, width - 2, 1, mat % 2 == 0 ? scumLight : scum);
            c.Rect(x, y + 1, width, 1, scum);
            c.Rect(x + 2, y + 2, width - 3, 1, scumDeep);
            c.Set(x + width + 1, water.Position.Y + (((mat * 7) + seed) % water.Size.Y), scumDeep);
            x += width + 2 + (mat % 3);
        }
    }

    private static void Flies(PixelCanvas c, int x, int y, int frame)
    {
        (int X, int Y)[] path = [(0, 0), (3, -2), (5, 1), (2, 3)];
        foreach (int lag in new[] { 0, 2 })
        {
            (int dx, int dy) = path[(frame + lag) % path.Length];
            int px = x + dx + (lag * 2);
            int py = y + dy;
            c.Rect(px, py, 2, 2, fly);
            c.Set(px + (frame % 2), py - 1, wing);
        }
    }
}
