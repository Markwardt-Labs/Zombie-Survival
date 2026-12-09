namespace Markwardt.ZombieSurvival;

/// <summary>The round thirteen alley fixtures: what hangs on the walls beside the opening (fire escapes, a back door with a dead lamp, a drainpipe with a vent, an air conditioner with cables, a duct, boarded windows) and what lives on the floor (a puddle, a cat, rats, a cardboard bed). They are picked from the style key without changing it, so no earlier alley loses its look.</summary>
internal static partial class BackdropAlleys
{
    private static readonly Color ironFixture = BackdropPalette.Hex(0x4a4c5c);

    private static readonly Color ironLight = BackdropPalette.Hex(0x8a8c9c);

    /// <summary>Returns which wall fixture, from 0 (none) to 3, an alley style has on its left side.</summary>
    internal static int LeftFixture(int styleKey)
        => FacadeCanvas.Hash(styleKey, 77, 5) % 4;

    /// <summary>Returns which wall fixture, from 0 (none) to 3, an alley style has on its right side.</summary>
    internal static int RightFixture(int styleKey)
        => (FacadeCanvas.Hash(styleKey, 77, 5) / 4) % 4;

    /// <summary>Returns which floor fixture, from 0 (none) to 4, an alley style has.</summary>
    internal static int FloorFixture(int styleKey)
        => (FacadeCanvas.Hash(styleKey, 77, 5) / 16) % 5;

    // The wall of the neighbouring building that a fixture hangs on, so nothing hangs in the air over the street beyond.
    private static void WallStrip(PixelCanvas c, bool left)
    {
        int x0 = left ? 0 : width - 16;
        for (int y = 0; y < floorTop; y++)
        {
            for (int x = x0; x < x0 + 16; x++)
            {
                Color tone = style.Tone(BackdropPalette.Noise(x / 3, y / 4, 61)).Shadowed(0.12f);
                bool mortar = (y % 4) == 0 || ((x + ((y / 4) % 2 * 3)) % 6) == 0;
                c.Put(x, y, mortar ? style.Joint.Shadowed(0.1f) : tone);
            }
        }

        c.Rect(left ? 15 : x0, 0, 1, floorTop, BackdropPalette.Ink);
    }

    private static void Fixtures(PixelCanvas c, RandomNumberGenerator r, int styleKey)
    {
        if (LeftFixture(styleKey) != 0)
        {
            WallStrip(c, true);
        }

        if (RightFixture(styleKey) != 0)
        {
            WallStrip(c, false);
        }

        switch (LeftFixture(styleKey))
        {
            case 1:
                FireEscape(c, 0, false);
                break;
            case 2:
                BackDoor(c, 1);
                break;
            case 3:
                DrainPipe(c, 3);
                break;
        }

        switch (RightFixture(styleKey))
        {
            case 1:
                FireEscape(c, width - 16, true);
                break;
            case 2:
                AirConditioner(c, r);
                break;
            case 3:
                BoardedWindows(c, r);
                break;
        }

        switch (FloorFixture(styleKey))
        {
            case 1:
                Puddle(c);
                break;
            case 2:
                Cat(c, r);
                break;
            case 3:
                Rats(c);
                break;
            case 4:
                CardboardBed(c, r);
                break;
        }
    }

    private static void FireEscape(PixelCanvas c, int x, bool mirror)
    {
        int[] landings = [48, 82, 116];
        for (int i = 0; i < landings.Length; i++)
        {
            int y = landings[i];
            c.Rect(x, y, 16, 2, ironLight);
            c.Rect(x, y + 2, 16, 1, ironFixture);
            c.Rect(x, y - 7, 1, 7, ironFixture);
            c.Rect(mirror ? x : x + 15, y - 7, 1, 7, ironFixture);
            c.Rect(x, y - 7, 16, 1, ironFixture);
            for (int bar = 2; bar < 15; bar += 3)
            {
                c.Rect(x + bar, y - 6, 1, 6, ironFixture.WithAlpha(0.7f));
            }

            if (i + 1 < landings.Length)
            {
                int next = landings[i + 1];
                int from = mirror ? x + 13 : x + 2;
                int to = mirror ? x + 3 : x + 12;
                c.Line(from, y + 3, to, next, ironFixture, 2);
                c.Line(from, y + 1, to, next - 2, ironLight);
                for (int step = 0; step < 5; step++)
                {
                    int sx = from + ((to - from) * step / 4);
                    int sy = y + 3 + ((next - y - 3) * step / 4);
                    c.Rect(sx - 1, sy, 3, 1, ironLight);
                }
            }
        }

        // The ladder to the street hangs short of the ground.
        c.Line(x + (mirror ? 13 : 2), landings[^1] + 3, x + (mirror ? 13 : 2), landings[^1] + 22, ironLight);
        c.Line(x + (mirror ? 10 : 5), landings[^1] + 3, x + (mirror ? 10 : 5), landings[^1] + 22, ironLight);
        for (int rung = landings[^1] + 6; rung < landings[^1] + 22; rung += 4)
        {
            c.Rect(x + (mirror ? 10 : 2), rung, 4, 1, ironFixture);
        }
    }

    private static void BackDoor(PixelCanvas c, int x)
    {
        int top = 108;
        c.Rect(x - 1, top - 1, 15, 40, BackdropPalette.Ink);
        c.Rect(x, top, 13, 39, BackdropPalette.Hex(0x4a3a30));
        c.Rect(x, top, 13, 1, BackdropPalette.Hex(0x6a5444));
        c.Rect(x + 2, top + 3, 9, 14, BackdropPalette.Hex(0x3a2c24));
        c.Rect(x + 2, top + 21, 9, 14, BackdropPalette.Hex(0x3a2c24));
        c.Rect(x + 9, top + 19, 2, 3, BackdropPalette.Hex(0xb09a54));
        // A cage lamp over the door, dead like every light in the city, and a concrete step.
        c.Rect(x + 5, top - 8, 2, 7, ironFixture);
        c.Rect(x + 3, top - 11, 7, 4, ironLight);
        c.Rect(x + 4, top - 10, 5, 2, BackdropPalette.Hex(0x7a7a58));
        c.Rect(x - 2, top + 39, 17, 3, BackdropPalette.Hex(0x7a7a80));
        c.Rect(x - 2, top + 39, 17, 1, BackdropPalette.Hex(0xa0a0a6));
    }

    private static void DrainPipe(PixelCanvas c, int x)
    {
        BackdropRamp pipe = BackdropPalette.Steel;
        BackdropPaint.Cyl(c, x, 30, 3, 114, pipe);
        for (int y = 40; y < 140; y += 26)
        {
            c.Rect(x - 1, y, 5, 2, ironFixture);
        }

        c.Rect(x, 144, 8, 2, ironFixture);
        c.Rect(x + 3, 146, 4, 1, BackdropPalette.Hex(0x3a5a6a));
        // A square vent with a few slats beside it.
        c.Rect(x + 4, 62, 10, 8, ironFixture);
        for (int slat = 0; slat < 3; slat++)
        {
            c.Rect(x + 5, 63 + (slat * 2), 8, 1, ironLight);
        }
    }

    private static void AirConditioner(PixelCanvas c, RandomNumberGenerator r)
    {
        int x = width - 18;
        int y = 66;
        c.Rect(x - 1, y - 1, 15, 11, BackdropPalette.Ink);
        c.Rect(x, y, 13, 9, BackdropPalette.Hex(0x8a8e94));
        c.Rect(x, y, 13, 1, BackdropPalette.Hex(0xb0b4ba));
        c.Ellipse(x + 2, y + 2, 7, 6, ironFixture);
        c.Rect(x + 10, y + 3, 2, 2, BackdropPalette.Hex(0xc03a34).Shadowed(0.3f));
        c.Rect(x + 2, y + 10, 2, 3, ironFixture);
        c.Rect(x + 9, y + 10, 2, 3, ironFixture);
        // Cables sag from it along the wall and a drip stains the bricks below.
        c.Line(x + 6, y + 10, x + 1, y + 26, ironFixture);
        c.Line(x + 4, y + 10, x - 1, y + 20, BackdropPalette.Hex(0x3a3a46));
        c.Rect(x + 11, y + 10, 1, 24, BackdropPalette.Hex(0x1a1a20).WithAlpha(0.5f));
        c.Rect(x + 11 + r.RandiRange(0, 1), y + 35, 1, 3, BackdropPalette.Hex(0x4a7a96));
    }

    private static void BoardedWindows(PixelCanvas c, RandomNumberGenerator r)
    {
        int x = width - 16;
        for (int i = 0; i < 2; i++)
        {
            int y = 56 + (i * 36);
            c.Rect(x - 1, y - 1, 14, 22, BackdropPalette.Ink);
            c.Rect(x, y, 12, 20, BackdropPalette.Hex(0x14121a));
            for (int plank = 0; plank < 3; plank++)
            {
                int py = y + 2 + (plank * 6);
                BackdropRamp wood = plank % 2 == 0 ? BackdropPalette.WoodGrey : BackdropPalette.Wood;
                c.Rect(x - 1, py + r.RandiRange(-1, 1), 14, 4, wood.Mid);
                c.Rect(x - 1, py, 14, 1, wood.Light);
                c.Set(x + 1, py + 1, BackdropPalette.Ink);
                c.Set(x + 10, py + 1, BackdropPalette.Ink);
            }
        }
    }

    private static void Puddle(PixelCanvas c)
    {
        c.Ellipse(16, 157, 30, 7, BackdropPalette.Hex(0x1c2832).WithAlpha(0.8f));
        c.Ellipse(19, 158, 24, 5, BackdropPalette.Hex(0x3a5468).WithAlpha(0.85f));
        c.Rect(24, 159, 8, 1, BackdropPalette.Hex(0x9ab8c8).WithAlpha(0.7f));
        c.Rect(34, 160, 5, 1, BackdropPalette.Hex(0x7a9ab0).WithAlpha(0.6f));
    }

    private static void Cat(PixelCanvas c, RandomNumberGenerator r)
    {
        Color fur = BackdropPalette.Pick(r, [BackdropPalette.Hex(0x1c1c22), BackdropPalette.Hex(0xb8742e), BackdropPalette.Hex(0x8a8a90)]);
        int x = 29;
        int y = 150;
        c.Ellipse(x, y + 6, 9, 6, BackdropPalette.Soot.WithAlpha(0.5f));
        c.Ellipse(x, y, 8, 9, fur);
        c.Ellipse(x + 1, y - 5, 6, 6, fur);
        c.Polygon([new(x + 1, y - 5), new(x + 2, y - 8), new(x + 3, y - 5)], fur);
        c.Polygon([new(x + 5, y - 5), new(x + 6, y - 8), new(x + 7, y - 5)], fur);
        c.Set(x + 3, y - 3, BackdropPalette.Hex(0xd8d060));
        c.Set(x + 5, y - 3, BackdropPalette.Hex(0xd8d060));
        c.Line(x + 8, y + 6, x + 12, y + 3, fur);
        c.Line(x + 12, y + 3, x + 12, y, fur);
    }

    private static void Rats(PixelCanvas c)
    {
        foreach ((int x, int y, bool left) in new[] { (24, 160, false), (33, 163, true), (40, 158, false) })
        {
            Color fur = BackdropPalette.Hex(0x4a4448);
            c.Ellipse(x, y, 6, 3, fur);
            c.Rect(left ? x - 1 : x + 5, y, 2, 2, BackdropPalette.Hex(0x5a5458));
            c.Set(left ? x - 1 : x + 6, y, BackdropPalette.Hex(0xc03a34));
            c.Line(left ? x + 6 : x - 4, y + 1, left ? x + 10 : x, y + 2, BackdropPalette.Hex(0x8a6a68));
        }
    }

    private static void CardboardBed(PixelCanvas c, RandomNumberGenerator r)
    {
        BackdropRamp card = BackdropRamp.Hex(0x9a7a52);
        c.Rect(18, 158, 22, 5, card.Dark);
        c.Rect(18, 157, 22, 1, card.Light);
        c.Rect(22, 155, 14, 3, card.Mid);
        c.Rect(26, 154, 10, 2, BackdropPalette.Hex(0x6a7a52));
        c.Ellipse(20, 154, 6, 4, BackdropPalette.Hex(0xb8a88a));
        c.Rect(17 + r.RandiRange(0, 2), 163, 5, 1, card.Deep);
    }
}
