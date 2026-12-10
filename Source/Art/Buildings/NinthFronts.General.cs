namespace Markwardt.ZombieSurvival;

internal static partial class NinthFronts
{
    private static void PaintGeneral(FacadeContext f)
    {
        switch (f.Style)
        {
            case FacadeStyle.CornerBlock:
                CornerBlock(f);
                break;
            case FacadeStyle.ReadingHall:
                ReadingHall(f);
                break;
            case FacadeStyle.StripMall:
                StripMall(f);
                break;
            case FacadeStyle.RailcarDiner:
                RailcarDiner(f);
                break;
            case FacadeStyle.GrandHotel:
                GrandHotel(f);
                break;
            case FacadeStyle.Cineplex:
                Cineplex(f);
                break;
            default:
                BayFront(f);
                break;
        }
    }

    private static void CornerBlock(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        (int x0, int x1, int wallW) = Span(f);
        int floors = f.H - 172 >= 18 ? 5 : 4;
        int pitch = 26;
        int g0 = f.H - 58;
        int top = g0 - (pitch * (floors - 1)) - 10;
        Ramp wall = Ramp.Of(FacadeColors.Brick(f));
        Ramp facet = Ramp.Of(FacadeColors.Brick(f).Lightened(0.1f));
        Ramp trim = Ramp.Of(FacadeColors.Trim(f));
        Ramp stone = Ramp.Of(new Color(0.5f, 0.5f, 0.54f));
        FacadeWalls.Fill(f, x0, top, wallW, f.H - top, WallMaterial.Brick, wall);
        FacadeRoofs.Parapet(f, x0, x1, top, ParapetStyle.Stepped, trim, 8);
        FacadeWalls.Cornice(f, x0 + 1, top + 8, wallW - 2, trim, true);
        // The chamfered corner: a narrower, lighter face in the middle where two streets meet, with squeezed windows and quoins down both edges.
        int mid = (x0 + x1) / 2;
        int fw = Math.Min(54, wallW / 3);
        FacadeWalls.Fill(f, mid - (fw / 2), top + 4, fw, f.H - top - 4, WallMaterial.Brick, facet);
        c.Rect(mid - (fw / 2) - 1, top + 4, 1, f.H - top - 4, f.Ink);
        c.Rect(mid + (fw / 2), top + 4, 1, f.H - top - 4, f.Ink);
        FacadeWalls.Quoins(f, mid - (fw / 2), top + 10, 3, g0 - top - 10, trim);
        FacadeWalls.Quoins(f, mid + (fw / 2) - 3, top + 10, 3, g0 - top - 10, trim);
        // A turret roof over the corner with a clock.
        c.Polygon([new(mid - (fw / 2), top + 4), new(mid, top - 14), new(mid + (fw / 2), top + 4)], f.Ink);
        c.Polygon([new(mid - (fw / 2) + 2, top + 3), new(mid, top - 12), new(mid + (fw / 2) - 2, top + 3)], Ramp.Of(new Color(0.34f, 0.36f, 0.42f)).Base);
        f.Use(mid - (fw / 2), top - 14, fw, 18);
        int sideCols = Math.Max(1, ((wallW - fw) / 2 - 12) / 26);
        for (int i = 1; i < floors; i++)
        {
            int wy = g0 - (pitch * i) + 4;
            FacadeWalls.Band(c, x0, g0 - (pitch * i) + pitch - 1, wallW, 2, trim);
            FacadeOpenings.Window(f, mid - 5, wy, 10, 18, trim);
            foreach (int side in new[] { -1, 1 })
            {
                int from = side < 0 ? x0 + 8 : mid + (fw / 2) + 8;
                int to = side < 0 ? mid - (fw / 2) - 8 : x1 - 8;
                foreach (int x in FacadeLayout.SlotCenters(from + 7, to - 7, sideCols))
                {
                    FacadeOpenings.Window(f, x - 7, wy, 14, 18, trim, arch: i == floors - 1);
                }
            }
        }

        FacadeWalls.Band(c, x0, g0 - 1, wallW, 3, trim);
        // The angled entrance: a canted portico with columns and a sign above the door.
        FacadeWalls.Plinth(f, x0, wallW, 7, stone);
        int doorW = 28;
        int bottom = FacadeOpenings.Stoop(f, mid, doorW, 2, stone);
        FacadeOpenings.Door(f, mid, bottom, doorW, 46, Ramp.Of(FacadeColors.Door(f)), trim, DoorStyle.Double);
        f.DoorX = mid;
        f.DoorW = doorW;
        c.Polygon([new(mid - 22, bottom - 52), new(mid + 22, bottom - 52), new(mid + 26, bottom - 47), new(mid - 26, bottom - 47)], f.Ink);
        c.Polygon([new(mid - 21, bottom - 51), new(mid + 21, bottom - 51), new(mid + 24, bottom - 48), new(mid - 24, bottom - 48)], trim.Light);
        f.Use(mid - 26, bottom - 52, 52, 6);
        foreach (int side in new[] { -1, 1 })
        {
            foreach (int x in FacadeLayout.SlotCenters(side < 0 ? x0 + 12 : mid + 30, side < 0 ? mid - 30 : x1 - 12, sideCols))
            {
                FacadeOpenings.Window(f, x - 9, f.H - 38, 18, 24, trim, bars: f.Chance(0.5f));
            }
        }

        FacadeDecor.SignBoard(f, mid - 20, bottom - 66, 40, 9, Ramp.Of(new Color(0.18f, 0.2f, 0.24f)), new Color(0.88f, 0.84f, 0.66f), f.Name, false, 1);
        FacadeWeather.Apply(f, new Rect2I(x0, top + 30, wallW, f.H - top - 30), wall);
    }

    private static void ReadingHall(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        (int x0, int x1, int wallW) = Span(f);
        int top = f.H - 92;
        Ramp stone = Ramp.Of(f.Pick(new Color(0.72f, 0.7f, 0.64f), new Color(0.62f, 0.64f, 0.66f), new Color(0.76f, 0.66f, 0.56f)));
        Ramp white = Ramp.Of(new Color(0.94f, 0.92f, 0.86f));
        FacadeWalls.Fill(f, x0, top, wallW, f.H - top, WallMaterial.Stone, stone);
        int mid = (x0 + x1) / 2;
        // A temple front: a pediment over six columns, with books carved on the frieze.
        int pw = Math.Min(wallW - 24, 96);
        c.Polygon([new(mid - (pw / 2) - 2, top), new(mid, top - 22), new(mid + (pw / 2) + 2, top)], f.Ink);
        c.Polygon([new(mid - (pw / 2), top - 1), new(mid, top - 20), new(mid + (pw / 2), top - 1)], white.Base);
        c.Polygon([new(mid - (pw / 2) + 8, top - 2), new(mid, top - 14), new(mid + (pw / 2) - 8, top - 2)], stone.Shade);
        FacadeWalls.Band(c, mid - (pw / 2) - 2, top, pw + 4, 7, white);
        for (int i = 0; i < pw / 6; i++)
        {
            c.Rect(mid - (pw / 2) + 3 + (i * 6), top + 2, 4, 4, i % 3 == 0 ? new Color(0.5f, 0.2f, 0.2f) : i % 3 == 1 ? new Color(0.2f, 0.3f, 0.5f) : new Color(0.3f, 0.4f, 0.24f));
        }

        f.Use(mid - (pw / 2) - 2, top - 22, pw + 4, 29);
        FacadeWalls.Cornice(f, x0 + 1, top + 7, wallW - 2, white, false);
        int cols = Math.Max(4, pw / 18);
        foreach (int x in FacadeLayout.SlotCenters(mid - (pw / 2) + 4, mid + (pw / 2) - 4, cols))
        {
            FacadeDecor.Column(f, x - 3, top + 12, 6, f.H - top - 22, white);
        }

        foreach (int side in new[] { -1, 1 })
        {
            foreach (int x in FacadeLayout.SlotCenters(side < 0 ? x0 + 8 : mid + (pw / 2) + 8, side < 0 ? mid - (pw / 2) - 8 : x1 - 8, Math.Max(1, (wallW - pw) / 70)))
            {
                FacadeOpenings.Window(f, x - 6, f.H - 74, 12, 36, white, arch: true);
            }
        }

        int doorW = 30;
        int bottom = FacadeOpenings.Stoop(f, mid, pw - 10, 3, Ramp.Of(new Color(0.66f, 0.66f, 0.68f)));
        FacadeOpenings.Door(f, mid, bottom, doorW, 46, Ramp.Of(new Color(0.3f, 0.2f, 0.14f)), white, DoorStyle.Double);
        f.DoorX = mid;
        f.DoorW = doorW;
        FacadeDecor.SignBoard(f, mid - 29, top + 16, 58, 10, Ramp.Of(new Color(0.16f, 0.2f, 0.28f)), new Color(0.92f, 0.88f, 0.7f), f.Name, false, 1);
        // A bronze plaque and a book drop by the steps.
        c.Rect(x0 + 6, f.H - 34, 12, 8, f.Ink);
        c.Rect(x0 + 7, f.H - 33, 10, 6, new Color(0.62f, 0.5f, 0.2f));
        c.Rect(x0 + 9, f.H - 31, 6, 1, new Color(0.34f, 0.26f, 0.1f));
        c.Rect(x0 + 9, f.H - 29, 5, 1, new Color(0.34f, 0.26f, 0.1f));
        f.Use(x0 + 6, f.H - 34, 12, 8);
        c.Rect(x1 - 18, f.H - 20, 12, 18, f.Ink);
        c.Rect(x1 - 17, f.H - 19, 10, 16, new Color(0.26f, 0.34f, 0.5f));
        c.Rect(x1 - 15, f.H - 14, 6, 2, f.Ink);
        FacadeWeather.Apply(f, new Rect2I(x0, top + 14, wallW, f.H - top - 20), stone);
    }

    private static void StripMall(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        (int x0, int x1, int wallW) = Span(f);
        int top = f.H - 76;
        Ramp wall = Ramp.Of(f.Pick(new Color(0.8f, 0.74f, 0.62f), new Color(0.7f, 0.74f, 0.78f), new Color(0.78f, 0.66f, 0.6f)));
        Ramp band = Ramp.Of(f.Pick(new Color(0.76f, 0.2f, 0.18f), new Color(0.2f, 0.4f, 0.7f), new Color(0.2f, 0.56f, 0.4f)));
        FacadeWalls.Fill(f, x0, top, wallW, f.H - top, WallMaterial.Stucco, wall);
        FacadeRoofs.Parapet(f, x0, x1, top, ParapetStyle.Plain, band, 7);
        // Three units: a pylon sign standing over the left one and a name board over each.
        int unit = wallW / 3;
        string[] names = [f.Name, "VIDEO", "NAILS"];
        for (int i = 0; i < 3; i++)
        {
            int ux = x0 + (i * unit);
            c.Rect(ux, top + 10, 1, f.H - top - 10, wall.Dark);
            Boards(f, ux + 4, top + 12, unit - 8, 10, band.Base, band.Dark);
            PixelFont.DrawFit(c, i == 0 ? f.Name : names[i], ux + 6, top + 14, unit - 12, 6, new Color(0.96f, 0.96f, 0.9f), 1, i == 0 ? SignDamage.Skip(f.Name, f.Ruin, f.Seed) : null);
            if (i != 0)
            {
                Glass(f, ux + 6, f.H - 40, unit - 12, 28, wall.Light, FacadeColors.GlassDark, true);
                FacadeDecor.Awning(f, ux + 4, top + 24, unit - 8, 8, band.Base, new Color(0.94f, 0.94f, 0.9f));
            }
        }

        f.SignY = top + 12;
        f.SignArea = new Rect2I(x0 + 3, top + 11, unit - 6, 12);
        f.Use(x0 + 3, top + 11, unit - 6, 12);
        // The anchor unit has the door.
        int doorX = x0 + (unit / 2);
        int doorW = 28;
        FacadeDecor.Awning(f, x0 + 4, top + 24, unit - 8, 8, band.Base, new Color(0.94f, 0.94f, 0.9f));
        FacadeParts.ShopWindow(f, x0 + 4, f.H - 44, 8, 30, Ramp.Of(wall.Light.Lightened(0.1f)), ShopDisplay.Goods);
        int bottom = FacadeOpenings.Stoop(f, doorX + 4, doorW, 1, Ramp.Of(new Color(0.56f, 0.56f, 0.58f)));
        FacadeOpenings.Door(f, doorX + 4, bottom, doorW, 44, Ramp.Of(new Color(0.3f, 0.34f, 0.4f)), Ramp.Of(new Color(0.84f, 0.86f, 0.88f)), DoorStyle.Glass);
        f.DoorX = doorX + 4;
        f.DoorW = doorW;
        // A tall pylon sign on the right of the roof and cart bays by the wall.
        int px = x1 - 28;
        c.Rect(px, top - 26, 3, 26, f.Ink);
        c.Rect(px + 1, top - 25, 1, 25, new Color(0.5f, 0.5f, 0.54f));
        Boards(f, px - 18, top - 40, 38, 14, band.Base, band.Dark);
        PixelFont.DrawFit(c, f.Name, px - 16, top - 38, 34, 10, new Color(0.98f, 0.96f, 0.86f), 1, SignDamage.Skip(f.Name, f.Ruin, f.Seed));
        f.Use(px - 19, top - 41, 40, 42);
        for (int x = x0 + unit + 4; x < x1 - 30; x += 12)
        {
            c.Rect(x, f.H - 4, 6, 3, new Color(0.9f, 0.9f, 0.7f));
        }

        FacadeWeather.Apply(f, new Rect2I(x0, top + 24, wallW, f.H - top - 30), wall);
    }

    private static void RailcarDiner(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        (int x0, int x1, int wallW) = Span(f);
        int top = f.H - 70;
        Ramp steel = Ramp.Of(new Color(0.72f, 0.74f, 0.78f));
        Ramp red = Ramp.Of(new Color(0.78f, 0.18f, 0.16f));
        // A barrel roof, a stainless body with a red stripe and a long window band over a tiled skirt.
        for (int i = 0; i < 12; i++)
        {
            int inset = (12 - i) * (12 - i) / 28;
            c.Rect(x0 + inset, top - 12 + i, wallW - (2 * inset), 1, i < 3 ? steel.High : i < 8 ? steel.Light : steel.Base);
        }

        c.Rect(x0, top, wallW, f.H - top, steel.Base);
        for (int x = x0; x <= x1; x += 4)
        {
            c.Rect(x, top, 1, f.H - top, steel.Light);
        }

        c.Rect(x0, top + 5, wallW, 4, red.Base);
        c.Rect(x0, top + 5, wallW, 1, red.Light);
        c.Rect(x0, f.H - 14, wallW, 14, new Color(0.18f, 0.2f, 0.24f));
        FacadeWalls.Fill(f, x0, f.H - 14, wallW, 14, WallMaterial.Tile, Ramp.Of(new Color(0.2f, 0.22f, 0.26f)));
        int mid = (x0 + x1) / 2;
        foreach (int x in FacadeLayout.SlotCenters(x0 + 16, x1 - 16, Math.Max(3, wallW / 36)))
        {
            if (Math.Abs(x - mid) < 24)
            {
                continue;
            }

            Glass(f, x - 14, top + 14, 28, 22, steel.Dark, new Color(0.3f, 0.44f, 0.52f), true);
            c.Rect(x - 10, top + 28, 3, 6, red.Dark);
            c.Rect(x + 2, top + 28, 3, 6, red.Dark);
        }

        int doorW = 28;
        int bottom = FacadeOpenings.Stoop(f, mid, doorW, 1, Ramp.Of(new Color(0.5f, 0.5f, 0.54f)));
        FacadeOpenings.Door(f, mid, bottom, doorW, 40, Ramp.Of(new Color(0.5f, 0.62f, 0.66f)), steel, DoorStyle.Glass);
        f.DoorX = mid;
        f.DoorW = doorW;
        // A neon sign standing on the roof and a menu board by the door.
        int boardW = Math.Min(wallW - 20, Math.Max(50, PixelFont.Measure(f.Name) + 16));
        FacadeDecor.NeonSign(f, mid - (boardW / 2), top - 28, boardW, 13, f.Name, new Color(1f, 0.4f, 0.4f));
        c.Rect(mid - (boardW / 2) + 4, top - 15, 2, 5, f.Ink);
        c.Rect(mid + (boardW / 2) - 6, top - 15, 2, 5, f.Ink);
        int mx = x1 - 20;
        Boards(f, mx, f.H - 44, 14, 18, new Color(0.12f, 0.14f, 0.12f), new Color(0.3f, 0.3f, 0.3f));
        for (int i = 0; i < 4; i++)
        {
            c.Rect(mx + 2, f.H - 41 + (i * 4), 8 - (i % 2 * 2), 1, new Color(0.9f, 0.9f, 0.8f));
        }

        f.Use(mx, f.H - 44, 14, 18);
        FacadeWeather.Apply(f, new Rect2I(x0, top + 6, wallW, f.H - top - 10), steel);
    }

    private static void GrandHotel(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        (int x0, int x1, int wallW) = Span(f);
        int floors = f.H > 190 ? 5 : 4;
        int pitch = floors == 5 ? 26 : 28;
        int g0 = f.H - 64;
        int top = g0 - (pitch * (floors - 1)) - 12;
        Ramp stone = Ramp.Of(f.Pick(new Color(0.78f, 0.72f, 0.6f), new Color(0.66f, 0.6f, 0.52f), new Color(0.72f, 0.64f, 0.62f)));
        Ramp trim = Ramp.Of(new Color(0.94f, 0.9f, 0.8f));
        Ramp gold = Ramp.Of(new Color(0.8f, 0.66f, 0.26f));
        FacadeWalls.Fill(f, x0, top, wallW, f.H - top, WallMaterial.Stone, stone);
        FacadeRoofs.Parapet(f, x0, x1, top, ParapetStyle.Pediment, trim, 9);
        FacadeWalls.Cornice(f, x0 + 1, top + 9, wallW - 2, trim, true);
        int mid = (x0 + x1) / 2;
        int flagH = Math.Min(14, top - 8);
        if (flagH >= 6)
        {
            FacadeDecor.Flag(f, x0 + 12, top, flagH, new Color(0.7f, 0.2f, 0.2f), gold.Base);
            FacadeDecor.Flag(f, x1 - 32, top, flagH, new Color(0.2f, 0.3f, 0.6f), gold.Base);
        }
        int cols = Math.Max(5, (wallW - 20) / 30);
        int[] cx = FacadeLayout.SlotCenters(x0 + 14, x1 - 14, cols);
        for (int i = 1; i < floors; i++)
        {
            int wy = g0 - (pitch * i) + 6;
            FacadeWalls.Band(c, x0, g0 - (pitch * i) + pitch - 1, wallW, 3, trim);
            for (int k = 0; k < cols; k++)
            {
                FacadeOpenings.Window(f, cx[k] - 8, wy, 16, 20, trim, arch: i == floors - 1, shutters: i == 2 && f.Chance(0.2f), shutterRamp: gold);
                if (i == 2)
                {
                    FacadeDecor.Balcony(f, cx[k] - 11, wy + 21, 22, gold);
                }
            }
        }

        FacadeWalls.Band(c, x0, g0 - 1, wallW, 3, trim);
        FacadeWalls.Plinth(f, x0, wallW, 8, Ramp.Of(new Color(0.5f, 0.48f, 0.46f)));
        for (int k = 0; k < cols; k++)
        {
            if (Math.Abs(cx[k] - mid) > 34)
            {
                FacadeOpenings.Window(f, cx[k] - 9, f.H - 40, 18, 26, trim, arch: true);
            }
        }

        // A glass canopy on two columns over the entrance and gold lettering on the cornice.
        int doorW = 32;
        c.Rect(mid - 34, f.H - 66, 68, 6, f.Ink);
        c.Rect(mid - 33, f.H - 65, 66, 4, gold.Light);
        c.Rect(mid - 33, f.H - 62, 66, 1, gold.Dark);
        FacadeDecor.Column(f, mid - 32, f.H - 60, 5, 58, trim);
        FacadeDecor.Column(f, mid + 27, f.H - 60, 5, 58, trim);
        f.Use(mid - 34, f.H - 66, 68, 6);
        int bottom = FacadeOpenings.Stoop(f, mid, doorW, 2, Ramp.Of(new Color(0.6f, 0.58f, 0.56f)));
        FacadeOpenings.Door(f, mid, bottom, doorW, 46, Ramp.Of(new Color(0.34f, 0.2f, 0.14f)), gold, DoorStyle.Double);
        f.DoorX = mid;
        f.DoorW = doorW;
        int boardW = Math.Min(wallW - 20, Math.Max(60, PixelFont.Measure(f.Name) + 16));
        // The board sits on the cornice above the top row of windows, whose blinds and curtains would cover it.
        FacadeDecor.SignBoard(f, mid - (boardW / 2), top + 8, boardW, 9, Ramp.Of(new Color(0.12f, 0.14f, 0.2f)), gold.High, f.Name, false);
        FacadeWeather.Apply(f, new Rect2I(x0, top + 26, wallW, f.H - top - 26), stone);
    }

    private static void Cineplex(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        (int x0, int x1, int wallW) = Span(f);
        int top = f.H - 98;
        Ramp wall = Ramp.Of(f.Pick(new Color(0.2f, 0.2f, 0.28f), new Color(0.28f, 0.2f, 0.26f), new Color(0.18f, 0.28f, 0.3f)));
        Color neon = f.Pick(new Color(1f, 0.3f, 0.5f), new Color(0.3f, 0.9f, 1f), new Color(1f, 0.8f, 0.2f));
        FacadeWalls.Fill(f, x0, top, wallW, f.H - top, WallMaterial.Concrete, wall);
        FacadeRoofs.Parapet(f, x0, x1, top, ParapetStyle.Plain, Ramp.Of(new Color(0.5f, 0.5f, 0.54f)), 6);
        c.Rect(x0, top + 6, wallW, 2, neon.Darkened(0.4f));
        // A vertical blade sign taller than the roof spells the word down its length.
        int bx = f.Chance(0.5f) ? x0 + 8 : x1 - 20;
        c.Rect(bx, top - 46, 12, 62, f.Ink);
        c.Rect(bx + 1, top - 45, 10, 60, new Color(0.1f, 0.1f, 0.14f));
        string word = "CINEMA";
        for (int i = 0; i < word.Length; i++)
        {
            PixelFont.Draw(c, word[i].ToString(), bx + 4 - ((PixelFont.GlyphWidth(word[i]) - 3) / 2), top - 42 + (i * 9), neon.Darkened(0.35f), 1, SignDamage.Skip(word, f.Ruin, f.Seed));
        }

        f.Use(bx, top - 46, 12, 62);
        // A marquee with a row of bulbs over the glass lobby and poster cases on the wall.
        int mid = (x0 + x1) / 2;
        int mw = Math.Min(wallW - 50, 84);
        int mx = mid - (mw / 2) + 8;
        c.Rect(mx, top + 16, mw, 14, f.Ink);
        c.Rect(mx + 1, top + 17, mw - 2, 12, new Color(0.9f, 0.88f, 0.8f));
        PixelFont.DrawFit(c, f.Name, mx + 3, top + 19, mw - 6, 8, f.Ink, 1, SignDamage.Skip(f.Name, f.Ruin, f.Seed));
        for (int x = mx + 2; x < mx + mw - 2; x += 4)
        {
            c.Rect(x, top + 15, 2, 1, new Color(0.9f, 0.8f, 0.5f));
            c.Rect(x, top + 30, 2, 1, new Color(0.9f, 0.8f, 0.5f));
        }

        f.SignY = top + 17;
        f.SignArea = new Rect2I(mx, top + 16, mw, 14);
        f.Use(mx, top + 15, mw, 16);
        foreach (int x in new[] { x0 + 6, x1 - 24 })
        {
            if (Math.Abs(x - bx) < 20)
            {
                continue;
            }

            c.Rect(x, top + 36, 18, 26, f.Ink);
            c.Rect(x + 1, top + 37, 16, 24, FacadeColors.GlassDark);
            c.Rect(x + 3, top + 40, 12, 18, f.Pick(new Color(0.8f, 0.3f, 0.2f), new Color(0.2f, 0.5f, 0.7f), new Color(0.7f, 0.6f, 0.2f)));
            c.Rect(x + 5, top + 44, 8, 5, new Color(0.96f, 0.9f, 0.7f));
            f.Use(x, top + 36, 18, 26);
        }

        int doorW = 32;
        int bottom = FacadeOpenings.Stoop(f, mid, doorW, 1, Ramp.Of(new Color(0.42f, 0.4f, 0.46f)));
        FacadeOpenings.Door(f, mid, bottom, doorW, 44, Ramp.Of(new Color(0.3f, 0.34f, 0.4f)), Ramp.Of(new Color(0.7f, 0.7f, 0.74f)), DoorStyle.Glass);
        f.DoorX = mid;
        f.DoorW = doorW;
        Glass(f, mid - 54, f.H - 40, 18, 28, new Color(0.7f, 0.7f, 0.74f), FacadeColors.GlassDark, true);
        Glass(f, mid + 36, f.H - 40, 18, 28, new Color(0.7f, 0.7f, 0.74f), FacadeColors.GlassDark, true);
        FacadeWeather.Apply(f, new Rect2I(x0, top + 8, wallW, f.H - top - 14), wall);
    }

    private static void BayFront(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        (int x0, int x1, int wallW) = Span(f);
        int floors = 3;
        int pitch = 32;
        int g0 = f.H - 56;
        int top = g0 - (pitch * (floors - 1)) - 14;
        Ramp stone = Ramp.Of(f.Pick(new Color(0.5f, 0.3f, 0.24f), new Color(0.42f, 0.32f, 0.3f), new Color(0.56f, 0.46f, 0.38f)));
        Ramp trim = Ramp.Of(new Color(0.88f, 0.84f, 0.74f));
        Ramp iron = Ramp.Of(new Color(0.16f, 0.16f, 0.2f));
        FacadeWalls.Fill(f, x0, top, wallW, f.H - top, WallMaterial.Stone, stone);
        FacadeRoofs.Parapet(f, x0, x1, top, ParapetStyle.Curved, trim, 8);
        FacadeWalls.Cornice(f, x0 + 1, top + 8, wallW - 2, trim, true);
        int mid = (x0 + x1) / 2;
        int bayX = mid - 17;
        for (int i = 1; i <= floors - 1; i++)
        {
            int wy = g0 - (pitch * i) + 8;
            FacadeWalls.Band(c, x0, g0 - (pitch * i) + pitch - 2, wallW, 3, trim);
            // A three sided bay: a wider box with a window and a slanted flank on each side.
            c.Rect(bayX - 1, wy - 5, 36, 30, f.Ink);
            c.Rect(bayX, wy - 4, 34, 28, trim.Base);
            c.Rect(bayX, wy - 4, 34, 2, trim.High);
            c.Rect(bayX + 2, wy, 8, 20, stone.Dark);
            c.Rect(bayX + 24, wy, 8, 20, stone.Dark);
            FacadeOpenings.Window(f, bayX + 11, wy, 12, 20, trim);
            foreach (int x in new[] { bayX + 3, bayX + 25 })
            {
                c.Rect(x, wy + 1, 6, 18, FacadeColors.GlassDark);
                c.Line(x, wy + 1, x + 5, wy + 18, trim.Light);
            }

            f.Use(bayX - 1, wy - 5, 36, 30);
            if (x0 + 20 < bayX - 8)
            {
                FacadeOpenings.Window(f, x0 + 8, wy, 12, 20, trim, arch: i == floors - 1);
            }

            if (x1 - 20 > bayX + 44)
            {
                FacadeOpenings.Window(f, x1 - 20, wy, 12, 20, trim, arch: i == floors - 1);
            }
        }

        FacadeWalls.Plinth(f, x0, wallW, 8, Ramp.Of(new Color(0.4f, 0.38f, 0.4f)));
        int doorX = bayX + 17;
        int bottom = FacadeOpenings.Stoop(f, doorX, 26, 4, Ramp.Of(new Color(0.5f, 0.5f, 0.54f)));
        FacadeOpenings.Door(f, doorX, bottom, 26, 42, Ramp.Of(FacadeColors.Door(f)), trim, DoorStyle.Panel);
        f.DoorX = doorX;
        f.DoorW = 26;
        // Iron railings climb the stoop and fence the area below the windows.
        for (int s = 0; s < 4; s++)
        {
            Railing(f, doorX - 24, f.H - 20 - (s * 3), 6, 7, iron.Base);
        }

        Railing(f, x0 + 4, f.H - 18, Math.Max(10, bayX - x0 - 20), 7, iron.Base);
        FacadeWalls.Band(c, doorX - 18, bottom - 52, 36, 5, trim);
        f.Use(doorX - 18, bottom - 52, 36, 5);
        FacadeDecor.SignBoard(f, mid - 22, top + 20, 44, 8, Ramp.Of(new Color(0.16f, 0.14f, 0.14f)), new Color(0.88f, 0.8f, 0.56f), f.Name, false, 1);
        FacadeParts.HouseNumber(f, doorX + 19, bottom - 36);
        FacadeWeather.Apply(f, new Rect2I(x0, top + 28, wallW, f.H - top - 28), stone);
    }
}
