namespace Markwardt.ZombieSurvival;

/// <summary>Paints the fire pit of a campfire: a ring of stones, crossed logs, ashes and a log seat on each side.</summary>
internal static class CampfireArt
{
    /// <summary>The width of the pit image.</summary>
    public static readonly int Width = 72;

    /// <summary>The height of the pit image.</summary>
    public static readonly int Height = 26;

    private static Texture2D? pit;

    /// <summary>Returns the pit texture. Its foot is the middle of the bottom row.</summary>
    public static Texture2D Pit()
        => pit ??= Paint().ToTexture();

    /// <summary>Paints the pit.</summary>
    public static PixelCanvas Paint()
    {
        PixelCanvas c = new(Width, Height);
        StreetRamp stone = StreetRamp.Hex(0x7a7680);
        StreetRamp wood = StreetRamp.Hex(0x7a5030);
        StreetRamp ash = StreetRamp.Hex(0x3a3236);
        c.Ellipse(20, 12, 32, 13, ash.Dark);
        c.Ellipse(22, 14, 28, 9, ash.Mid);
        for (int i = 0; i < 12; i++)
        {
            float angle = i * MathF.Tau / 12f;
            int x = 36 + (int)MathF.Round(MathF.Cos(angle) * 15f);
            int y = 18 + (int)MathF.Round(MathF.Sin(angle) * 5.5f);
            StreetRamp rock = i % 3 == 0 ? StreetRamp.Of(stone.Light) : stone;
            c.Rect(x - 2, y - 2, 4, 3, rock.Mid);
            c.Rect(x - 2, y - 2, 4, 1, rock.Light);
            c.Rect(x - 2, y, 4, 1, rock.Dark);
        }

        Log(c, 24, 13, 24, 5, wood, -1);
        Log(c, 26, 15, 24, 5, wood, 1);
        c.Rect(30, 17, 12, 2, StreetPalette.Hex(0xe8741c));
        c.Rect(33, 17, 6, 1, StreetPalette.Hex(0xf8d060));
        Seat(c, 1, 17, wood);
        Seat(c, 53, 17, wood);
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static void Log(PixelCanvas c, int x, int y, int length, int thick, StreetRamp wood, int slope)
    {
        for (int i = 0; i < length; i++)
        {
            int ly = y + (slope * i / 8);
            c.Rect(x + i, ly, 1, thick - 1, wood.Mid);
            c.Set(x + i, ly, wood.Light);
            c.Set(x + i, ly + thick - 1, wood.Deep);
        }

        c.Rect(x + length - 1, y + (slope * length / 8), 1, thick - 1, StreetPalette.Hex(0xc8a070));
    }

    private static void Seat(PixelCanvas c, int x, int y, StreetRamp wood)
    {
        c.Rect(x, y, 18, 6, wood.Mid);
        c.Rect(x, y, 18, 2, wood.Light);
        c.Rect(x, y + 5, 18, 1, wood.Deep);
        c.Rect(x + 17, y + 1, 1, 4, StreetPalette.Hex(0xc8a070));
        c.Rect(x + 4, y + 3, 5, 1, wood.Dark);
    }
}
