namespace Markwardt.ZombieSurvival;

/// <summary>Paints the round eight facade styles (code name ninth): seven fronts that belong to one district (siding walk ups with walkways, Old Town timber frames, corrugated sheds, glass and tile clinics, glass curtain wall offices, concrete bunkers, shingled harbour houses) and seven general ones (a corner block with an angled entrance, a reading hall, a strip mall, a railcar diner, a grand hotel, a cineplex, a bay front house). They keep inside the building line and the contract of the other painters: a door, windows recorded by storey and a sign.</summary>
internal static partial class NinthFronts
{
    /// <summary>Returns the height of a style, never above the building line.</summary>
    public static int Height(FacadeStyle style, int seed)
        => style switch
        {
            FacadeStyle.GardenWalkup => 126 + (FacadeLayout.Roll(seed, 1, 3) * 3),
            FacadeStyle.TimberFrame => 160 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            FacadeStyle.CorrugatedHall => 122 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            FacadeStyle.GlassClinic => 136 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            FacadeStyle.CurtainWall => 168 + (FacadeLayout.Roll(seed, 1, 3) * 10),
            FacadeStyle.ConcreteBunker => 118 + (FacadeLayout.Roll(seed, 1, 3) * 3),
            FacadeStyle.ShingleHouse => 148 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            FacadeStyle.CornerBlock => 168 + (FacadeLayout.Roll(seed, 1, 3) * 10),
            FacadeStyle.ReadingHall => 134 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            FacadeStyle.StripMall => 120 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            FacadeStyle.RailcarDiner => 108 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            FacadeStyle.GrandHotel => 184 + (FacadeLayout.Roll(seed, 1, 3) * 8),
            FacadeStyle.Cineplex => 146 + (FacadeLayout.Roll(seed, 1, 3) * 4),
            _ => 150 + (FacadeLayout.Roll(seed, 1, 3) * 6),
        };

    /// <summary>Paints a style.</summary>
    public static void Paint(FacadeContext f)
    {
        switch (f.Style)
        {
            case FacadeStyle.GardenWalkup:
                GardenWalkup(f);
                break;
            case FacadeStyle.TimberFrame:
                TimberFrame(f);
                break;
            case FacadeStyle.CorrugatedHall:
                CorrugatedHall(f);
                break;
            case FacadeStyle.GlassClinic:
                GlassClinic(f);
                break;
            case FacadeStyle.CurtainWall:
                CurtainWall(f);
                break;
            case FacadeStyle.ConcreteBunker:
                ConcreteBunker(f);
                break;
            case FacadeStyle.ShingleHouse:
                ShingleHouse(f);
                break;
            default:
                PaintGeneral(f);
                break;
        }
    }

    /// <summary>Returns the x of the left and right wall edge: one pixel inside the empty margin the kind leaves, so the outline fills the margin and neighbours touch.</summary>
    private static (int X0, int X1, int W) Span(FacadeContext f)
    {
        int inset = FacadePainter.WallInset(f.Kind);
        int x0 = inset + 1;
        int x1 = f.W - inset - 2;
        return (x0, x1, x1 - x0 + 1);
    }

    private static void Glass(FacadeContext f, int x, int y, int w, int h, Color frame, Color tint, bool shop = false)
    {
        FacadeCanvas c = f.C;
        bool broken = f.Ruined(0.12f);
        f.Record(x, y, w, h, shop, false, broken: broken);
        c.Rect(x - 1, y - 1, w + 2, h + 2, f.Ink);
        c.Rect(x, y, w, h, frame);
        c.Rect(x + 1, y + 1, w - 2, h - 2, broken ? FacadeColors.GlassDeep : tint);
        if (!broken)
        {
            for (int i = 0; i < Math.Min(w, h) - 3; i += 4)
            {
                c.Set(x + 2 + i, y + 2 + i, tint.Lightened(0.35f));
                c.Set(x + 3 + i, y + 2 + i, tint.Lightened(0.2f));
            }

            c.Rect(x + 1, y + h - 3, w - 2, 1, tint.Darkened(0.25f));
        }
        else
        {
            c.Line(x + 2, y + 2, x + w - 3, y + h - 3, frame);
            c.Line(x + w - 3, y + 2, x + (w / 2), y + (h / 2), frame);
        }
    }

    private static void Boards(FacadeContext f, int x, int y, int w, int h, Color face, Color edge)
    {
        FacadeCanvas c = f.C;
        c.Rect(x - 1, y - 1, w + 2, h + 2, f.Ink);
        c.Rect(x, y, w, h, face);
        c.Rect(x, y, w, 1, face.Lightened(0.2f));
        c.Rect(x, y + h - 1, w, 1, edge);
    }

    private static void Railing(FacadeContext f, int x, int y, int w, int h, Color rail)
    {
        FacadeCanvas c = f.C;
        c.Rect(x, y, w, 1, rail);
        c.Rect(x, y + h - 1, w, 1, rail.Darkened(0.2f));
        for (int px = x; px < x + w; px += 4)
        {
            c.Rect(px, y, 1, h, rail.Darkened(0.1f));
        }
    }

    private static void GardenWalkup(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        (int x0, int x1, int wallW) = Span(f);
        int top = f.H - 104;
        Color tone = f.Pick(new Color(0.78f, 0.84f, 0.74f), new Color(0.86f, 0.8f, 0.62f), new Color(0.7f, 0.78f, 0.86f), new Color(0.88f, 0.74f, 0.7f));
        Ramp wall = Ramp.Of(tone);
        Ramp trim = Ramp.Of(new Color(0.94f, 0.94f, 0.9f));
        Ramp dark = Ramp.Of(new Color(0.34f, 0.36f, 0.4f));
        FacadeWalls.Fill(f, x0, top, wallW, f.H - top, WallMaterial.Siding, wall);
        FacadeRoofs.Parapet(f, x0, x1, top, ParapetStyle.Plain, Ramp.Of(new Color(0.4f, 0.32f, 0.3f)), 7);
        // A stair tower at the left end, darker, with the flights drawn as steps.
        int tower = Math.Min(24, wallW / 7);
        FacadeWalls.Fill(f, x0, top + 4, tower, f.H - top - 4, WallMaterial.Concrete, Ramp.Of(new Color(0.58f, 0.58f, 0.6f)));
        for (int i = 0; i < 2; i++)
        {
            int baseY = f.H - 2 - (i * 52);
            c.Line(x0 + 2, baseY, x0 + tower - 3, baseY - 40, dark.Dark);
            c.Line(x0 + 2, baseY - 1, x0 + tower - 3, baseY - 41, dark.Base);
        }

        Glass(f, x0 + (tower / 2) - 3, top + 12, 6, 8, new Color(0.8f, 0.8f, 0.78f), FacadeColors.GlassDark);
        int count = Math.Max(3, (wallW - tower - 16) / 36);
        int[] cx = FacadeLayout.SlotCenters(x0 + tower + 14, x1 - 14, count);
        int walkY = f.H - 54;
        foreach (int x in cx)
        {
            FacadeOpenings.Window(f, x - 8, top + 14, 16, 20, trim, shutters: f.Chance(0.3f), shutterRamp: dark);
            FacadeOpenings.Window(f, x - 8, f.H - 44, 16, 20, trim, flowers: f.Chance(0.2f));
        }

        // The walkway: a slab with a railing in front of the upper doors.
        FacadeWalls.Band(c, x0 + tower, walkY, wallW - tower, 3, trim);
        Railing(f, x0 + tower, walkY - 8, wallW - tower, 8, new Color(0.3f, 0.34f, 0.4f));
        int doorSlot = count / 2;
        int doorX = cx[doorSlot];
        int doorW = 28;
        FacadeWalls.Fill(f, doorX - 17, f.H - 52, 34, 51, WallMaterial.Siding, wall.Mixed(new Color(0.3f, 0.3f, 0.3f), 0.15f));
        int bottom = FacadeOpenings.Stoop(f, doorX, doorW, 1, Ramp.Of(new Color(0.6f, 0.6f, 0.62f)));
        FacadeOpenings.Door(f, doorX, bottom, doorW, 44, Ramp.Of(f.Pick(new Color(0.22f, 0.42f, 0.5f), new Color(0.5f, 0.24f, 0.2f), new Color(0.24f, 0.4f, 0.28f))), trim, DoorStyle.Panel);
        f.DoorX = doorX;
        f.DoorW = doorW;
        FacadeParts.HouseNumber(f, doorX + 19, bottom - 36);
        int boardW = Math.Min(wallW - tower - 24, PixelFont.Measure(f.Name) + 14);
        FacadeDecor.SignBoard(f, x0 + tower + 8, top + 3, boardW, 9, Ramp.Of(new Color(0.22f, 0.3f, 0.26f)), new Color(0.9f, 0.88f, 0.7f), f.Name, false, 1);
        // A row of mailboxes by the stair tower.
        for (int i = 0; i < 4; i++)
        {
            c.Rect(x0 + 2 + (i * 5), f.H - 18, 4, 6, f.Ink);
            c.Rect(x0 + 3 + (i * 5), f.H - 17, 2, 4, i % 2 == 0 ? new Color(0.7f, 0.7f, 0.74f) : new Color(0.56f, 0.6f, 0.66f));
        }

        FacadeWeather.Apply(f, new Rect2I(x0, top + 12, wallW, f.H - top - 20), wall);
    }

    private static void TimberFrame(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        (int x0, int x1, int wallW) = Span(f);
        int top = f.H - 110;
        Ramp plaster = Ramp.Of(f.Pick(new Color(0.84f, 0.8f, 0.68f), new Color(0.78f, 0.74f, 0.62f), new Color(0.86f, 0.78f, 0.66f)));
        Ramp beam = Ramp.Of(new Color(0.3f, 0.2f, 0.14f));
        Ramp slate = Ramp.Of(f.Pick(new Color(0.34f, 0.36f, 0.42f), new Color(0.5f, 0.28f, 0.2f)));
        FacadeWalls.Fill(f, x0, top, wallW, f.H - top, WallMaterial.Stucco, plaster);
        // A steep gable over the top storey with a chimney and a hoist beam.
        FacadeRoofs.Gable(f, x0, x1, top, top - 26, slate, (x, y, w, h) => FacadeWalls.Fill(f, x, y, w, h, WallMaterial.Stucco, plaster), 3, 3);
        FacadeRoofs.Chimney(f, x1 - 18, top - 8, 18, Ramp.Of(FacadeColors.Brick(f)));
        int mid = (x0 + x1) / 2;
        c.Rect(mid - 1, top - 30, 3, 4, beam.Base);
        // Three storeys, each one jutting out a pixel more than the one below, with a beam at every floor line.
        int[] lines = [top + 34, top + 68, f.H - 1];
        for (int i = 0; i < 2; i++)
        {
            FacadeWalls.Band(c, x0 - 1 + (i == 0 ? 0 : 1), lines[i], wallW + (i == 0 ? 2 : 0), 4, beam);
            c.Rect(x0 + 1, lines[i] + 4, wallW - 2, 1, beam.Dark);
        }

        int posts = Math.Max(3, wallW / 22);
        int[] px = FacadeLayout.SlotCenters(x0 + 4, x1 - 4, posts);
        for (int s = 0; s < 3; s++)
        {
            int y0 = s == 0 ? top + 2 : lines[s - 1] + 5;
            int y1 = s == 2 ? f.H - 8 : lines[s];
            foreach (int x in px)
            {
                c.Rect(x - 1, y0, 3, y1 - y0, beam.Base);
                c.Rect(x - 1, y0, 1, y1 - y0, beam.Light);
            }

            for (int i = 0; i + 1 < px.Length; i++)
            {
                if ((i + s) % 2 == 0)
                {
                    c.Line(px[i] + 2, y1 - 1, px[i + 1] - 2, y0 + 2, beam.Base);
                    c.Line(px[i] + 3, y1 - 1, px[i + 1] - 1, y0 + 2, beam.Shade);
                }
            }
        }

        // Leaded windows set between the posts of the two upper storeys.
        for (int s = 0; s < 2; s++)
        {
            int wy = s == 0 ? top + 10 : top + 49;
            for (int i = 0; i + 1 < px.Length; i++)
            {
                int wx = (px[i] + px[i + 1]) / 2;
                FacadeOpenings.Window(f, wx - 5, wy, 10, 15, beam, shutters: f.Chance(0.2f), shutterRamp: Ramp.Of(new Color(0.22f, 0.36f, 0.3f)), flowers: s == 1 && f.Chance(0.25f));
                c.Rect(wx, wy + 1, 1, 13, beam.Base);
                c.Rect(wx - 4, wy + 7, 9, 1, beam.Base);
            }
        }

        int doorX = mid;
        int bottom = FacadeOpenings.Stoop(f, doorX, 26, 1, Ramp.Of(new Color(0.5f, 0.48f, 0.46f)));
        FacadeOpenings.Door(f, doorX, bottom, 26, 42, Ramp.Of(new Color(0.34f, 0.2f, 0.12f)), beam, DoorStyle.Arch);
        f.DoorX = doorX;
        f.DoorW = 26;
        foreach (int side in new[] { -1, 1 })
        {
            int wx = doorX + (side * Math.Min(wallW / 3, 34));
            FacadeOpenings.Window(f, wx - 7, f.H - 38, 14, 18, beam, shutters: true, shutterRamp: Ramp.Of(new Color(0.22f, 0.36f, 0.3f)));
        }

        int boardW = Math.Min(wallW - 16, Math.Max(40, PixelFont.Measure(f.Name) + 10));
        FacadeDecor.SignBoard(f, mid - (boardW / 2), top + 38, boardW, 9, Ramp.Of(new Color(0.24f, 0.18f, 0.14f)), new Color(0.92f, 0.82f, 0.5f), f.Name, false, 1);
        FacadeWeather.Apply(f, new Rect2I(x0, top + 6, wallW, f.H - top - 20), plaster);
    }

    private static void CorrugatedHall(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        (int x0, int x1, int wallW) = Span(f);
        int top = f.H - 92;
        Ramp metal = Ramp.Of(f.Pick(new Color(0.52f, 0.56f, 0.6f), new Color(0.46f, 0.5f, 0.42f), new Color(0.6f, 0.46f, 0.38f)));
        Ramp trim = Ramp.Of(new Color(0.3f, 0.32f, 0.36f));
        FacadeWalls.Fill(f, x0, top, wallW, f.H - top, WallMaterial.Corrugated, metal);
        FacadeWalls.Band(c, x0, top, wallW, 5, trim);
        FacadeWalls.Plinth(f, x0, wallW, 8, Ramp.Of(new Color(0.5f, 0.5f, 0.52f)));
        // Turbine vents on the ridge.
        foreach (int x in FacadeLayout.SlotCenters(x0 + 22, x1 - 22, wallW > 280 ? 4 : 3))
        {
            c.Rect(x - 3, top - 6, 6, 6, f.Ink);
            c.Rect(x - 2, top - 5, 4, 5, new Color(0.7f, 0.72f, 0.76f));
            c.Ellipse(x - 5, top - 14, 10, 9, f.Ink);
            c.Ellipse(x - 4, top - 13, 8, 7, new Color(0.62f, 0.64f, 0.7f));
            c.Line(x - 3, top - 12, x + 3, top - 8, trim.Dark);
            c.Line(x + 3, top - 12, x - 3, top - 8, trim.Dark);
            f.Use(x - 5, top - 14, 10, 14);
        }

        // A row of high clerestory windows.
        foreach (int x in FacadeLayout.SlotCenters(x0 + 14, x1 - 14, Math.Max(4, wallW / 38)))
        {
            Glass(f, x - 8, top + 10, 16, 10, trim.Base, FacadeColors.GlassDark);
        }

        // The big sliding door hangs from a rail, with a loading dock bay beside it.
        bool doorLeft = f.Chance(0.5f);
        int bigW = Math.Min(70, wallW / 3);
        int bigX = doorLeft ? x0 + 12 : x1 - 12 - bigW;
        c.Rect(bigX - 4, f.H - 62, bigW + 8, 3, f.Ink);
        c.Rect(bigX - 3, f.H - 61, bigW + 6, 1, trim.Light);
        c.Rect(bigX - 2, f.H - 59, bigW + 4, 56, f.Ink);
        c.Rect(bigX, f.H - 58, bigW, 54, metal.Shade);
        for (int y = f.H - 58; y < f.H - 4; y += 3)
        {
            c.Rect(bigX, y, bigW, 1, metal.Dark);
        }

        c.Rect(bigX + (bigW / 2), f.H - 58, 1, 54, f.Ink);
        c.Rect(bigX + 4, f.H - 6, bigW - 8, 2, trim.Dark);
        f.Use(bigX - 4, f.H - 62, bigW + 8, 59);
        int dockX = doorLeft ? x1 - 56 : x0 + 12;
        c.Rect(dockX - 1, f.H - 36, 46, 33, f.Ink);
        c.Rect(dockX, f.H - 35, 44, 32, new Color(0.08f, 0.08f, 0.1f));
        FacadeDecor.RollUpDoor(f, dockX + 4, f.H - 6, 36, 28, Ramp.Of(new Color(0.58f, 0.6f, 0.64f)));
        c.Rect(dockX - 3, f.H - 6, 52, 6, new Color(0.46f, 0.46f, 0.48f));
        c.Rect(dockX - 3, f.H - 6, 52, 1, new Color(0.7f, 0.7f, 0.72f));
        c.Rect(dockX - 2, f.H - 22, 3, 6, f.Ink);
        c.Rect(dockX + 43, f.H - 22, 3, 6, f.Ink);
        // The man door, with the stencilled bay number on the big door so the name board never covers it.
        int doorX = doorLeft ? bigX + bigW + 22 : bigX - 22;
        int bottom = FacadeOpenings.Stoop(f, doorX, 24, 1, Ramp.Of(new Color(0.5f, 0.5f, 0.54f)));
        FacadeOpenings.Door(f, doorX, bottom, 24, 42, Ramp.Of(new Color(0.34f, 0.36f, 0.42f)), trim, DoorStyle.Steel);
        f.DoorX = doorX;
        f.DoorW = 24;
        int boardW = Math.Min(wallW - 20, Math.Max(40, PixelFont.Measure(f.Name) + 14));
        FacadeDecor.SignBoard(f, ((x0 + x1) / 2) - (boardW / 2), top + 24, boardW, 11, Ramp.Of(new Color(0.9f, 0.76f, 0.2f)), new Color(0.16f, 0.14f, 0.12f), f.Name);
        PixelFont.Draw(c, "BAY " + (1 + (f.Seed % 9)), bigX + 4, f.H - 54, new Color(0.9f, 0.9f, 0.4f));
        FacadeWeather.Apply(f, new Rect2I(x0, top + 6, wallW, f.H - top - 14), metal);
    }

    private static void GlassClinic(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        (int x0, int x1, int wallW) = Span(f);
        int top = f.H - 104;
        Ramp tile = Ramp.Of(new Color(0.86f, 0.9f, 0.9f));
        Ramp green = Ramp.Of(new Color(0.2f, 0.58f, 0.44f));
        FacadeWalls.Fill(f, x0, top, wallW, f.H - top, WallMaterial.Tile, tile);
        FacadeRoofs.Parapet(f, x0, x1, top, ParapetStyle.Plain, green, 6);
        c.Rect(x0, top + 6, wallW, 3, green.Base);
        // An upper floor of ribbon glass in white frames.
        int bays = Math.Max(3, wallW / 40);
        foreach (int x in FacadeLayout.SlotCenters(x0 + 22, x1 - 22, bays))
        {
            Glass(f, x - 14, top + 14, 28, 22, new Color(0.92f, 0.94f, 0.94f), new Color(0.3f, 0.5f, 0.6f));
            c.Rect(x, top + 15, 1, 20, new Color(0.92f, 0.94f, 0.94f));
        }

        FacadeWalls.Band(c, x0, top + 42, wallW, 3, Ramp.Of(new Color(0.78f, 0.82f, 0.82f)));
        // A glass entrance with a flat canopy on thin posts.
        int mid = (x0 + x1) / 2;
        int doorW = 30;
        c.Rect(mid - 26, f.H - 62, 52, 5, f.Ink);
        c.Rect(mid - 25, f.H - 61, 50, 3, green.Light);
        c.Rect(mid - 25, f.H - 59, 50, 1, green.Shade);
        c.Rect(mid - 24, f.H - 56, 2, 53, new Color(0.7f, 0.72f, 0.74f));
        c.Rect(mid + 22, f.H - 56, 2, 53, new Color(0.7f, 0.72f, 0.74f));
        f.Use(mid - 26, f.H - 62, 52, 5);
        int bottom = FacadeOpenings.Stoop(f, mid, doorW, 1, Ramp.Of(new Color(0.76f, 0.78f, 0.8f)));
        FacadeOpenings.Door(f, mid, bottom, doorW, 44, Ramp.Of(new Color(0.5f, 0.6f, 0.66f)), Ramp.Of(new Color(0.9f, 0.92f, 0.92f)), DoorStyle.Glass);
        f.DoorX = mid;
        f.DoorW = doorW;
        foreach (int side in new[] { -1, 1 })
        {
            int wx = mid + (side * Math.Min(wallW / 3, 56));
            Glass(f, wx - 14, f.H - 44, 28, 26, new Color(0.9f, 0.92f, 0.92f), new Color(0.3f, 0.5f, 0.58f), true);
        }

        FacadeDecor.MedicalCross(f, x0 + 14, top + 28, 9, green.Base);
        int boardW = Math.Min(wallW - 60, PixelFont.Measure(f.Name) + 14);
        FacadeDecor.SignBoard(f, mid - (boardW / 2), top + 47, boardW, 10, Ramp.Of(new Color(0.16f, 0.34f, 0.3f)), new Color(0.94f, 0.96f, 0.94f), f.Name, false, 1);
        // Hazard stripes mark the ambulance kerb.
        for (int x = x0 + 2; x < x1 - 8; x += 8)
        {
            if (Math.Abs(x - mid) > 36)
            {
                c.Rect(x, f.H - 5, 4, 3, new Color(0.9f, 0.76f, 0.2f));
            }
        }

        FacadeWeather.Apply(f, new Rect2I(x0, top + 8, wallW, f.H - top - 14), tile);
    }

    private static void CurtainWall(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        (int x0, int x1, int wallW) = Span(f);
        int ground = 54;
        int top = f.H - ground - (22 * Math.Max(3, Math.Min(5, (f.H - ground - 26) / 22)));
        Ramp frame = Ramp.Of(f.Pick(new Color(0.34f, 0.36f, 0.4f), new Color(0.5f, 0.52f, 0.54f), new Color(0.2f, 0.26f, 0.32f)));
        Color tint = f.Pick(new Color(0.28f, 0.46f, 0.58f), new Color(0.3f, 0.52f, 0.5f), new Color(0.3f, 0.36f, 0.5f));
        c.Rect(x0, top, wallW, f.H - top, frame.Base);
        // A roof crown with a plant room and a mast.
        c.Rect(x0 + (wallW / 3), top - 8, wallW / 3, 8, f.Ink);
        c.Rect(x0 + (wallW / 3) + 1, top - 7, (wallW / 3) - 2, 7, frame.Shade);
        FacadeRoofs.Antenna(f, x1 - 16, top, 18);
        FacadeRoofs.AcUnit(f, x0 + 10, top, 14);
        int cell = 14;
        int cols = Math.Max(5, (wallW - 6) / (cell + 2));
        int gap = (wallW - (cols * cell)) / (cols + 1);
        int floors = (f.H - ground - top) / 22;
        for (int row = 0; row < floors; row++)
        {
            int y = top + 3 + (row * 22);
            for (int col = 0; col < cols; col++)
            {
                int x = x0 + gap + (col * (cell + gap));
                Color shade = tint.Lightened(0.04f * ((col + row) % 3));
                bool broken = f.Ruined(0.06f);
                f.Record(x, y, cell, 18, false, false, broken: broken);
                c.Rect(x, y, cell, 18, broken ? FacadeColors.GlassDeep : shade);
                if (!broken)
                {
                    c.Line(x + 2, y + 15, x + 9, y + 2, shade.Lightened(0.3f));
                    c.Line(x + 4, y + 15, x + 11, y + 2, shade.Lightened(0.18f));
                    c.Rect(x, y, cell, 1, shade.Lightened(0.2f));
                }
                else
                {
                    c.Line(x + 1, y + 1, x + cell - 2, y + 16, frame.Light);
                }
            }

            FacadeWalls.Band(c, x0, y + 18, wallW, 4, frame);
        }

        // The lobby: a tall glass front with a revolving door under a slab canopy.
        int mid = (x0 + x1) / 2;
        int lobbyTop = f.H - ground;
        c.Rect(x0, lobbyTop, wallW, ground, new Color(0.1f, 0.12f, 0.16f));
        FacadeWalls.Plinth(f, x0, wallW, 6, Ramp.Of(new Color(0.46f, 0.46f, 0.5f)));
        // Only panes that fit wholly inside the wall are painted, so the last one never hangs past the edge.
        for (int x = x0 + 4; x + 16 <= x1 - 4; x += 18)
        {
            if (Math.Abs(x + 8 - mid) > 26)
            {
                c.Rect(x, lobbyTop + 10, 16, ground - 18, tint.Darkened(0.2f));
                c.Line(x + 2, lobbyTop + 14, x + 10, lobbyTop + 10, tint.Lightened(0.3f));
                f.Record(x, lobbyTop + 10, 16, ground - 18, true, false);
            }
        }

        c.Rect(mid - 28, lobbyTop + 2, 56, 5, f.Ink);
        c.Rect(mid - 27, lobbyTop + 3, 54, 3, frame.Light);
        f.Use(mid - 28, lobbyTop + 2, 56, 5);
        int bottom = FacadeOpenings.Stoop(f, mid, 30, 1, Ramp.Of(new Color(0.56f, 0.56f, 0.6f)));
        FacadeOpenings.Door(f, mid, bottom, 30, 42, Ramp.Of(new Color(0.4f, 0.52f, 0.6f)), frame, DoorStyle.Glass);
        f.DoorX = mid;
        f.DoorW = 30;
        int boardW = Math.Min(wallW - 20, Math.Max(44, PixelFont.Measure(f.Name) + 12));
        FacadeDecor.SignBoard(f, mid - (boardW / 2), lobbyTop + 9 - 8, boardW, 9, Ramp.Of(new Color(0.12f, 0.14f, 0.18f)), new Color(0.84f, 0.88f, 0.92f), f.Name, false, 1);
        FacadeWeather.Apply(f, new Rect2I(x0, top + 4, wallW, f.H - top - 20), frame);
    }

    private static void ConcreteBunker(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        (int x0, int x1, int wallW) = Span(f);
        int top = f.H - 84;
        Ramp slab = Ramp.Of(f.Pick(new Color(0.5f, 0.5f, 0.48f), new Color(0.46f, 0.48f, 0.44f), new Color(0.56f, 0.54f, 0.5f)));
        FacadeWalls.Fill(f, x0, top, wallW, f.H - top, WallMaterial.Concrete, slab);
        FacadeWalls.Band(c, x0 - 1, top - 3, wallW + 2, 7, Ramp.Of(slab.Base.Darkened(0.12f)));
        c.Rect(x0, top + 4, wallW, 1, slab.Dark);
        // Camouflage netting draped over the roof edge in ragged green and brown patches.
        for (int x = x0 + 4; x < x1 - 8; x += 7 + (FacadeCanvas.Hash(x, 3, f.Seed) % 5))
        {
            int w = 8 + (FacadeCanvas.Hash(x, 5, f.Seed) % 8);
            int h = 6 + (FacadeCanvas.Hash(x, 7, f.Seed) % 7);
            Color tone = FacadeCanvas.Hash(x, 9, f.Seed) % 3 == 0 ? new Color(0.36f, 0.3f, 0.2f) : new Color(0.28f, 0.38f, 0.22f);
            c.Rect(x, top - 8, Math.Min(w, x1 - x), h, tone);
            c.Rect(x + 1, top - 8, Math.Min(w, x1 - x) - 2, 1, tone.Lightened(0.15f));
        }

        FacadeRoofs.Antenna(f, x0 + 14, top - 8, 22);
        FacadeDecor.Flag(f, x1 - 20, top - 3, 24, new Color(0.3f, 0.4f, 0.28f), new Color(0.82f, 0.82f, 0.76f));
        // Slit windows.
        foreach (int x in FacadeLayout.SlotCenters(x0 + 20, x1 - 20, Math.Max(3, wallW / 44)))
        {
            c.Rect(x - 12, top + 11, 24, 6, f.Ink);
            c.Rect(x - 11, top + 12, 22, 4, FacadeColors.GlassDeep);
            c.Rect(x - 11, top + 12, 22, 1, slab.Shade);
            f.Record(x - 11, top + 12, 22, 4, false, true);
            f.Use(x - 12, top + 11, 24, 6);
        }

        // A heavy steel blast door in a deep frame, with hazard chevrons and sandbags piled against the wall.
        int mid = (x0 + x1) / 2;
        int doorX = f.Chance(0.5f) ? mid : mid + (wallW / 5 * (f.Chance(0.5f) ? 1 : -1));
        c.Rect(doorX - 20, f.H - 56, 40, 53, f.Ink);
        c.Rect(doorX - 18, f.H - 54, 36, 51, slab.Dark);
        int bottom = FacadeOpenings.Stoop(f, doorX, 26, 1, Ramp.Of(new Color(0.42f, 0.42f, 0.44f)));
        FacadeOpenings.Door(f, doorX, bottom, 26, 42, Ramp.Of(new Color(0.34f, 0.38f, 0.34f)), Ramp.Of(new Color(0.3f, 0.32f, 0.3f)), DoorStyle.Steel);
        f.DoorX = doorX;
        f.DoorW = 26;
        for (int i = 0; i < 6; i++)
        {
            c.Rect(doorX - 18 + (i * 6), f.H - 54, 3, 2, new Color(0.9f, 0.76f, 0.16f));
        }

        int sandX = doorX > mid ? x0 + 6 : x1 - 56;
        for (int row = 0; row < 3; row++)
        {
            for (int i = 0; i < 5 - row; i++)
            {
                int sx = sandX + (row * 5) + (i * 10);
                c.Rect(sx - 1, f.H - 8 - (row * 6), 12, 7, f.Ink);
                c.Rect(sx, f.H - 7 - (row * 6), 10, 5, new Color(0.7f, 0.62f, 0.44f));
                c.Rect(sx, f.H - 7 - (row * 6), 10, 1, new Color(0.84f, 0.76f, 0.56f));
            }
        }

        int boardW = Math.Min(wallW - 20, Math.Max(40, PixelFont.Measure(f.Name) + 12));
        FacadeDecor.SignBoard(f, x0 + 8, top + 22, boardW, 10, Ramp.Of(new Color(0.24f, 0.3f, 0.22f)), new Color(0.88f, 0.88f, 0.78f), f.Name, false, 1);
        FacadeWeather.Apply(f, new Rect2I(x0, top + 6, wallW, f.H - top - 10), slab);
    }

    private static void ShingleHouse(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        (int x0, int x1, int wallW) = Span(f);
        int top = f.H - 74;
        Color tone = f.Pick(new Color(0.52f, 0.62f, 0.66f), new Color(0.62f, 0.66f, 0.58f), new Color(0.7f, 0.64f, 0.52f), new Color(0.46f, 0.54f, 0.62f));
        Ramp shingle = Ramp.Of(tone);
        Ramp trim = Ramp.Of(new Color(0.92f, 0.92f, 0.88f));
        Ramp roof = Ramp.Of(new Color(0.34f, 0.34f, 0.38f));
        // Rows of rounded shingles, every other row shifted.
        for (int y = top; y < f.H; y += 4)
        {
            int row = (y - top) / 4;
            for (int x = x0 - 3; x <= x1; x += 6)
            {
                int sx = x + (row % 2 == 0 ? 3 : 0);
                int w = Math.Min(6, x1 - sx + 1);
                if (sx < x0)
                {
                    w -= x0 - sx;
                    sx = x0;
                }

                if (w > 0)
                {
                    c.Rect(sx, y, w, 4, (FacadeCanvas.Hash(sx, y, f.Seed) % 4) switch { 0 => shingle.Light, 1 => shingle.Shade, _ => shingle.Base });
                    c.Rect(sx, y + 3, w, 1, shingle.Dark);
                }
            }
        }

        int mid = (x0 + x1) / 2;
        FacadeRoofs.Gable(f, x0, x1, top, top - 34, roof, (x, y, w, h) => FacadeWalls.Fill(f, x, y, w, h, WallMaterial.Siding, shingle), 4, 3);
        // A widow's walk: a little railed platform on the ridge with a lantern.
        c.Rect(mid - 14, top - 37, 28, 2, f.Ink);
        c.Rect(mid - 13, top - 36, 26, 1, trim.Base);
        Railing(f, mid - 13, top - 44, 26, 7, trim.Shade);
        c.Rect(mid - 2, top - 52, 4, 8, f.Ink);
        c.Rect(mid - 1, top - 51, 2, 6, new Color(0.9f, 0.8f, 0.4f));
        f.Use(mid - 14, top - 52, 28, 18);
        // A round porthole under the gable and two windows with louvred shutters.
        c.Ellipse(mid - 6, top - 24, 12, 12, f.Ink);
        c.Ellipse(mid - 5, top - 23, 10, 10, trim.Base);
        c.Ellipse(mid - 3, top - 21, 6, 6, FacadeColors.GlassDark);
        f.Record(mid - 5, top - 23, 10, 10, false, false);
        foreach (int side in new[] { -1, 1 })
        {
            int wx = mid + (side * Math.Min(wallW / 3, 40));
            FacadeOpenings.Window(f, wx - 7, top + 8, 14, 20, trim, shutters: true, shutterRamp: Ramp.Of(new Color(0.2f, 0.3f, 0.4f)), flowers: f.Chance(0.3f));
        }

        // A deep porch with posts, steps and a bench, a life ring on the wall and net draped over the rail.
        int doorW = 26;
        FacadeParts.Porch(f, mid, f.H - 52, Math.Min(wallW - 20, 80), roof, trim, true);
        int bottom = FacadeOpenings.Stoop(f, mid, doorW, 2, Ramp.Of(new Color(0.58f, 0.52f, 0.46f)));
        FacadeOpenings.Door(f, mid, bottom, doorW, 42, Ramp.Of(new Color(0.2f, 0.34f, 0.48f)), trim, DoorStyle.Panel);
        f.DoorX = mid;
        f.DoorW = doorW;
        int ringX = x0 + 10;
        c.Ellipse(ringX - 1, f.H - 44, 14, 14, f.Ink);
        c.Ellipse(ringX, f.H - 43, 12, 12, new Color(0.9f, 0.4f, 0.2f));
        c.Ellipse(ringX + 3, f.H - 40, 6, 6, shingle.Base);
        c.Rect(ringX + 5, f.H - 43, 2, 12, trim.Base);
        FacadeDecor.SignBoard(f, mid - 24, f.H - 62, 48, 9, Ramp.Of(new Color(0.18f, 0.22f, 0.3f)), new Color(0.92f, 0.9f, 0.76f), f.Name, false, 1);
        FacadeWeather.Apply(f, new Rect2I(x0, top + 4, wallW, f.H - top - 10), shingle);
    }
}
