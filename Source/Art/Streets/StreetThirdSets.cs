namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the parts of the street set pieces (<see cref="StreetSetPieces"/>): sheeted bodies, wrecks, graves, gates, stands, playground gear, bunting and checkpoint gear. Every base spans its foot width and rests on the second row from the bottom.</summary>
internal static class StreetThirdSets
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["sheet_bodies"] = SheetBodies,
        ["burned_food_truck"] = BurnedFoodTruck,
        ["garbage_truck_over"] = GarbageTruckOver,
        ["heli_wreck"] = HeliWreck,
        ["collapsed_slab"] = CollapsedSlab,
        ["barge_moored"] = BargeMoored,
        ["gravestones"] = Gravestones,
        ["grave_cross"] = GraveCross,
        ["crypt_small"] = CryptSmall,
        ["iron_fence_gate"] = IronFenceGate,
        ["factory_gate"] = FactoryGate,
        ["gurney_row"] = GurneyRow,
        ["garage_sale_table"] = GarageSaleTable,
        ["lemonade_stand"] = LemonadeStand,
        ["swing_set"] = SwingSet,
        ["slide_set"] = SlideSet,
        ["party_table"] = PartyTable,
        ["bunting_posts"] = BuntingPosts,
        ["roadside_cross"] = RoadsideCross,
        ["checkpoint_booth"] = CheckpointBooth,
        ["army_tent_big"] = ArmyTentBig,
        ["checkpoint_arm"] = CheckpointArm,
    };

    private static readonly Color[] flags = [StreetPalette.Hex(0xc03a34), StreetPalette.Hex(0xd0a83c), StreetPalette.Hex(0x3a6aa0), StreetPalette.Hex(0x4a8a5a), StreetPalette.Hex(0xe8e4d8)];

    private static int Ground(PixelCanvas c)
        => c.Height - 1;

    private static void Wheel(PixelCanvas c, int cx, int gy, int d)
    {
        c.Ellipse(cx - (d / 2), gy - d + 1, d, d, StreetPalette.Soot);
        c.Ellipse(cx - (d / 2) + 2, gy - d + 3, d - 4, d - 4, StreetPalette.Steel.Dark);
        c.Set(cx - 1, gy - (d / 2), StreetPalette.Steel.Light);
    }

    private static void Sheeted(PixelCanvas c, int x, int gy, int length, int height, bool stain, RandomNumberGenerator r)
    {
        StreetRamp sheet = StreetRamp.Hex(0xd6d2c4);
        c.Ellipse(x, gy - height + 1, length, height, sheet.Dark);
        c.Ellipse(x, gy - height + 1, length - 1, height - 1, sheet.Mid);
        c.Ellipse(x + 2, gy - height + 2, Math.Max(3, length / 2), Math.Max(2, height / 2), sheet.Light);
        c.Line(x + (length / 3), gy - height + 2, x + (length / 3) + 1, gy - 1, sheet.Dark, 1);
        if (stain)
        {
            StreetPaint.Blotch(c, x + (length / 2), gy - (height / 2), 3, 2, StreetPalette.Blood, r, 0.8f);
        }

        c.Rect(x + length - 2, gy - 1, 3, 2, StreetPalette.Soot);
        c.Rect(x + length, gy - 1, 1, 1, StreetPalette.Hex(0x6a5a4c));
    }

    public static void SheetBodies(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        Sheeted(c, 0, gy, 22, 9, true, r);
        Sheeted(c, 20, gy - 2, 14, 7, seed % 2 == 0, r);
        Sheeted(c, 30, gy, 17, 8, true, r);
        c.Outline(StreetPalette.Outline);
    }

    public static void BurnedFoodTruck(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp body = StreetRamp.Hex(0x3a3638);
        StreetRamp rust = StreetPalette.RustDeep;
        c.Polygon([new(4, gy - 10), new(4, 12), new(8, 8), new(78, 8), new(88, 18), new(104, 24), new(108, gy - 10), new(108, gy - 5), new(4, gy - 5)], body.Mid);
        c.Rect(6, 10, 70, 1, body.Light);
        c.Rect(5, gy - 8, 102, 3, body.Deep);
        c.Rect(16, 16, 40, 16, StreetPalette.Soot);
        c.Rect(16, 16, 40, 1, rust.Light);
        c.Polygon([new(14, 14), new(58, 14), new(62, 20), new(10, 20)], rust.Mid);
        for (int x = 12; x < 60; x += 6)
        {
            c.Rect(x, 15, 3, 5, rust.Dark);
        }

        c.Polygon([new(82, 20), new(92, 20), new(100, 28), new(82, 28)], StreetPalette.Glass.Deep);
        c.Rect(60, 10, 14, 10, StreetPalette.Hex(0x2a2428));
        c.Rect(18, 34, 36, 3, StreetPalette.WoodDark.Mid);
        c.Rect(20, 37, 2, 8, StreetPalette.WoodDark.Dark);
        c.Rect(50, 37, 2, 8, StreetPalette.WoodDark.Dark);
        for (int i = 0; i < 14; i++)
        {
            StreetPaint.Blotch(c, r.RandiRange(8, 100), r.RandiRange(12, gy - 8), r.RandiRange(2, 5), r.RandiRange(2, 4), r.Randf() < 0.5f ? rust.Mid : StreetPalette.Soot, r, 1f);
        }

        Wheel(c, 24, gy, 14);
        Wheel(c, 84, gy, 14);
        c.Outline(StreetPalette.Outline);
    }

    public static void GarbageTruckOver(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp green = StreetRamp.Hex(0x4a6a52);
        c.Polygon([new(6, gy - 1), new(6, 14), new(10, 8), new(84, 8), new(90, 14), new(90, gy - 1)], green.Mid);
        c.Rect(6, 8, 84, 1, green.Light);
        c.Rect(6, gy - 6, 84, 3, green.Dark);
        for (int x = 14; x < 86; x += 12)
        {
            c.Rect(x, 10, 1, gy - 14, green.Dark);
        }

        c.Polygon([new(90, 16), new(110, 20), new(116, 30), new(116, gy - 1), new(90, gy - 1)], StreetRamp.Hex(0xb8b4a4).Mid);
        c.Polygon([new(94, 22), new(108, 24), new(110, 30), new(94, 30)], StreetPalette.Glass.Deep);
        c.Rect(8, 18, 14, 14, StreetPalette.IronDark.Mid);
        for (int i = 0; i < 4; i++)
        {
            int wx = 16 + (i * 22);
            c.Ellipse(wx - 5, 2, 10, 10, StreetPalette.Soot);
            c.Ellipse(wx - 2, 5, 4, 4, StreetPalette.Steel.Mid);
        }

        for (int i = 0; i < 9; i++)
        {
            StreetPaint.Blotch(c, r.RandiRange(4, 112), gy - r.RandiRange(1, 5), r.RandiRange(3, 7), 2, new[] { StreetPalette.Hex(0x2a2a30), StreetPalette.Hex(0xa09a8a), StreetPalette.Hex(0x5a6a50) }[r.RandiRange(0, 2)], r, 0.9f);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void HeliWreck(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp olive = StreetRamp.Hex(0x4e5a3c);
        c.Polygon([new(14, gy - 3), new(8, gy - 18), new(18, gy - 34), new(44, gy - 40), new(70, gy - 30), new(74, gy - 20), new(70, gy - 3)], olive.Mid);
        c.Polygon([new(70, gy - 22), new(116, gy - 14), new(118, gy - 9), new(70, gy - 10)], olive.Dark);
        c.Polygon([new(20, gy - 32), new(42, gy - 37), new(48, gy - 24), new(16, gy - 20)], StreetPalette.Glass.Dark);
        c.Line(22, gy - 30, 30, gy - 22, StreetPalette.Glass.Light, 1);
        c.Rect(50, gy - 30, 14, 14, olive.Light);
        c.Rect(54, gy - 24, 6, 6, StreetPalette.Hex(0xd8d0b8));
        c.Line(10, gy - 2, 70, gy - 2, StreetPalette.IronDark.Mid, 2);
        c.Line(24, gy - 40, 60, gy - 52, StreetPalette.Iron.Mid, 2);
        c.Line(60, gy - 52, 108, gy - 44, StreetPalette.Iron.Dark, 2);
        c.Line(60, gy - 52, 30, gy - 56, StreetPalette.Iron.Light, 1);
        c.Rect(58, gy - 52, 4, 19, StreetPalette.Iron.Dark);
        c.Rect(112, gy - 22, 5, 12, olive.Deep);
        for (int i = 0; i < 12; i++)
        {
            StreetPaint.Blotch(c, r.RandiRange(8, 76), r.RandiRange(gy - 34, gy - 4), r.RandiRange(2, 5), r.RandiRange(2, 3), r.Randf() < 0.5f ? StreetPalette.Soot : StreetPalette.RustDeep.Mid, r, 1f);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void CollapsedSlab(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp slab = StreetPalette.Concrete;
        c.Polygon([new(0, gy - 2), new(6, gy - 22), new(18, gy - 30), new(88, gy - 52), new(98, gy - 42), new(94, gy - 2)], slab.Mid);
        c.Polygon([new(18, gy - 30), new(88, gy - 52), new(90, gy - 46), new(20, gy - 24)], slab.Light);
        c.Polygon([new(0, gy - 2), new(6, gy - 22), new(14, gy - 20), new(10, gy - 2)], slab.Dark);
        for (int i = 0; i < 6; i++)
        {
            int x = 24 + (i * 12);
            c.Line(x, gy - 30 - (i * 3), x + 2 + (i % 2), Math.Max(1, gy - 36 - (i * 3) - r.RandiRange(2, 8)), StreetPalette.RustDeep.Mid, 1);
        }

        c.Rect(60, gy - 22, 34, 4, StreetPalette.Hex(0xc8a028));
        c.Rect(60, gy - 22, 34, 1, StreetPalette.Hex(0xe0c050));
        for (int i = 0; i < 18; i++)
        {
            c.Rect(r.RandiRange(2, 90), gy - r.RandiRange(1, 8), r.RandiRange(2, 5), r.RandiRange(1, 3), r.Randf() < 0.5f ? slab.Dark : slab.Light);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void BargeMoored(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp hull = StreetRamp.Hex(new[] { 0x3a4a5e, 0x6a3a34, 0x2e4a40 }[seed % 3]);
        c.Polygon([new(2, gy - 20), new(10, gy - 1), new(140, gy - 1), new(148, gy - 20)], hull.Mid);
        c.Rect(2, gy - 22, 146, 3, hull.Light);
        c.Rect(8, gy - 8, 134, 2, hull.Dark);
        c.Rect(6, gy - 12, 136, 1, StreetPalette.RustDeep.Mid);
        StreetRamp box = StreetRamp.Of(flags[(seed + 1) % 3]);
        StreetPaint.Slab(c, 14, gy - 16, 38, 16, box);
        StreetPaint.Slab(c, 56, gy - 16, 38, 16, StreetRamp.Of(flags[(seed + 3) % 4]));
        for (int x = 18; x < 48; x += 4)
        {
            c.Rect(x, gy - 14, 1, 12, box.Dark);
        }

        StreetPaint.Slab(c, 106, gy - 18, 26, 18, StreetPalette.Iron);
        c.Rect(110, gy - 14, 8, 5, StreetPalette.Glass.Dark);
        c.Rect(120, gy - 14, 8, 5, StreetPalette.Glass.Dark);
        c.Rect(118, gy - 38, 2, 20, StreetPalette.IronDark.Mid);
        c.Rect(115, gy - 34, 8, 1, StreetPalette.IronDark.Mid);
        c.Set(118, gy - 39, StreetPalette.Hex(0xc03a34));
        c.Line(0, gy - 20, 5, gy - 6, StreetPalette.Hex(0xb8a070), 1);
        for (int i = 0; i < 10; i++)
        {
            c.Set(r.RandiRange(10, 138), r.RandiRange(gy - 20, gy - 5), StreetPalette.RustDeep.Light);
        }

        c.Outline(StreetPalette.Outline);
    }

    private static void Tombstone(PixelCanvas c, int x, int gy, int w, int h, int style, RandomNumberGenerator r)
    {
        StreetRamp stone = StreetRamp.Hex(0x8a8a86);
        if (style == 0)
        {
            c.Rect(x, gy - h + 4, w, h - 4, stone.Mid);
            c.Ellipse(x, gy - h, w, 9, stone.Mid);
            c.Rect(x, gy - h + 4, 1, h - 4, stone.Light);
            c.Rect(x + w - 1, gy - h + 4, 1, h - 4, stone.Dark);
        }
        else if (style == 1)
        {
            c.Rect(x + (w / 2) - 1, gy - h, 3, h, stone.Mid);
            c.Rect(x + (w / 2) - 4, gy - h + 4, 9, 3, stone.Mid);
            c.Rect(x + (w / 2) - 1, gy - h, 1, h, stone.Light);
        }
        else
        {
            c.Rect(x, gy - h + 2, w, h - 2, stone.Mid);
            c.Rect(x, gy - h + 2, w, 1, stone.Light);
            c.Rect(x + w - 1, gy - h + 2, 1, h - 2, stone.Dark);
        }

        c.Rect(x + (w / 2) - 1, gy - h + 5, 1, 3, stone.Deep);
        c.Rect(x + (w / 2) - 2, gy - h + 6, 3, 1, stone.Deep);
        c.Rect(x - 2, gy - 1, w + 4, 2, StreetPalette.Hex(0x4c5a3c));
        if (r.Randf() < 0.5f)
        {
            c.Rect(x - 1, gy - 3, 2, 2, flags[r.RandiRange(0, 3)]);
        }
    }

    public static void Gravestones(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        Tombstone(c, 3, gy, 11, 18, seed % 3, r);
        Tombstone(c, 21, gy, 12, 22, (seed + 1) % 3, r);
        Tombstone(c, 39, gy, 10, 16, (seed + 2) % 3, r);
        c.Outline(StreetPalette.Outline);
    }

    public static void GraveCross(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp stone = StreetRamp.Hex(0x9a9a94);
        c.Rect(7, gy - 28, 4, 28, stone.Mid);
        c.Rect(2, gy - 22, 14, 4, stone.Mid);
        c.Rect(7, gy - 28, 1, 28, stone.Light);
        c.Rect(2, gy - 22, 14, 1, stone.Light);
        c.Rect(4, gy - 3, 10, 3, stone.Dark);
        c.Rect(1, gy - 1, 16, 2, StreetPalette.Hex(0x4c5a3c));
        c.Rect(6, gy - 4, 2, 2, flags[seed % 4]);
        c.Outline(StreetPalette.Outline);
    }

    public static void CryptSmall(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp stone = StreetRamp.Hex(0x84847e);
        c.Rect(2, gy - 32, 40, 32, stone.Mid);
        c.Polygon([new(0, gy - 30), new(22, gy - 46), new(44, gy - 30)], stone.Light);
        c.Polygon([new(4, gy - 31), new(22, gy - 43), new(40, gy - 31)], stone.Mid);
        c.Rect(2, gy - 32, 1, 32, stone.Light);
        c.Rect(41, gy - 32, 1, 32, stone.Dark);
        c.Rect(15, gy - 22, 14, 22, StreetPalette.Soot);
        c.Rect(15, gy - 22, 14, 2, stone.Dark);
        c.Rect(21, gy - 20, 1, 20, StreetPalette.Hex(0x2a2a30));
        c.Rect(21, gy - 50, 2, 6, stone.Light);
        c.Rect(19, gy - 48, 6, 2, stone.Light);
        for (int i = 0; i < 12; i++)
        {
            c.Set(r.RandiRange(3, 40), r.RandiRange(gy - 30, gy - 2), stone.Deep);
        }

        c.Rect(0, gy - 3, 44, 3, stone.Dark);
        c.Outline(StreetPalette.Outline);
    }

    public static void IronFenceGate(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp iron = StreetRamp.Hex(0x2e3038);
        c.Rect(0, gy - 3, c.Width, 3, StreetPalette.Concrete.Dark);
        c.Rect(0, gy - 22, c.Width, 2, iron.Mid);
        for (int x = 1; x < c.Width - 2; x += 5)
        {
            c.Rect(x, gy - 26, 2, 24, iron.Mid);
            c.Rect(x, gy - 26, 1, 24, iron.Light);
            c.Set(x, gy - 28, iron.Light);
        }

        c.Rect(c.Width / 2 - 4, gy - 32, 8, 2, iron.Light);
        c.Rect(0, gy - 30, 4, 28, StreetPalette.Concrete.Mid);
        c.Rect(c.Width - 4, gy - 30, 4, 28, StreetPalette.Concrete.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void FactoryGate(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        string[] names = ["STEEL WORKS", "FOUNDRY 4", "HALE MILL", "BOLT & CO", "NORTH IRON", "RIVET CO"];
        StreetRamp brick = StreetPalette.Brick;
        StreetPaint.Slab(c, 0, gy - 44, 12, 44, brick);
        StreetPaint.Slab(c, c.Width - 12, gy - 44, 12, 44, brick);
        c.Rect(0, gy - 46, 12, 2, StreetPalette.Concrete.Light);
        c.Rect(c.Width - 12, gy - 46, 12, 2, StreetPalette.Concrete.Light);
        StreetRamp steel = StreetPalette.Iron;
        c.Rect(12, gy - 50, c.Width - 24, 14, steel.Mid);
        c.Rect(12, gy - 50, c.Width - 24, 1, steel.Light);
        c.Rect(12, gy - 37, c.Width - 24, 1, steel.Dark);
        string name = names[seed % names.Length];
        PixelText.DrawCentered(c, name, c.Width / 2, gy - 46, StreetPalette.Hex(0xe0c050));
        for (int x = 14; x < c.Width - 14; x += 6)
        {
            c.Rect(x, gy - 30, 2, 28, steel.Dark);
            c.Rect(x, gy - 30, 1, 28, steel.Mid);
        }

        c.Rect(14, gy - 20, c.Width - 28, 2, steel.Light);
        c.Rect(c.Width / 2 - 1, gy - 30, 2, 28, StreetPalette.RustDeep.Mid);
        c.Rect(0, gy - 3, c.Width, 3, StreetPalette.Concrete.Dark);
        c.Outline(StreetPalette.Outline);
    }

    private static void Gurney(PixelCanvas c, int x, int gy, bool sheeted, RandomNumberGenerator r)
    {
        StreetRamp steel = StreetPalette.Steel;
        c.Rect(x + 1, gy - 14, 2, 12, steel.Dark);
        c.Rect(x + 27, gy - 14, 2, 12, steel.Dark);
        c.Rect(x, gy - 3, 5, 3, StreetPalette.Soot);
        c.Rect(x + 26, gy - 3, 5, 3, StreetPalette.Soot);
        StreetPaint.Slab(c, x, gy - 17, 31, 4, steel);
        if (sheeted)
        {
            Sheeted(c, x + 2, gy - 14, 27, 7, true, r);
        }
        else
        {
            c.Rect(x + 2, gy - 20, 27, 3, StreetPalette.Hex(0x6a8a98));
            c.Rect(x + 2, gy - 20, 27, 1, StreetPalette.Hex(0x8aaab8));
        }
    }

    public static void GurneyRow(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        Gurney(c, 0, gy, seed % 2 == 0, r);
        Gurney(c, 33, gy - 1, seed % 3 != 0, r);
        c.Outline(StreetPalette.Outline);
    }

    public static void GarageSaleTable(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp wood = StreetPalette.WoodGrey;
        c.Rect(2, gy - 16, 2, 14, wood.Dark);
        c.Rect(c.Width - 5, gy - 16, 2, 14, wood.Dark);
        c.Rect(18, gy - 12, 2, 10, wood.Dark);
        StreetPaint.Slab(c, 0, gy - 18, c.Width, 4, wood);
        c.Rect(2, gy - 14, c.Width - 4, 2, StreetPalette.Hex(0xb8b0a0));
        for (int i = 0; i < 7; i++)
        {
            int x = 3 + (i * 7);
            Color col = flags[(i + seed) % flags.Length];
            int h = r.RandiRange(4, 11);
            c.Rect(x, gy - 18 - h, 5, h, col);
            c.Rect(x, gy - 18 - h, 5, 1, col.Highlighted(0.3f));
        }

        c.Rect(4, 2, 46, 11, StreetPalette.Hex(0xe8e4d8));
        PixelText.DrawCentered(c, "SALE", 27, 5, StreetPalette.Hex(0xc03a34), 2);
        c.Rect(26, 13, 2, 10, StreetPalette.WoodDark.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void LemonadeStand(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp wood = StreetRamp.Hex(0xb89a58);
        StreetPaint.Slab(c, 3, gy - 22, 34, 22, wood);
        c.Rect(5, gy - 24, 30, 2, StreetPalette.Hex(0xe8d040));
        for (int x = 3; x < 37; x += 6)
        {
            c.Rect(x, 5, 3, 7, StreetPalette.Hex(0xe8d040));
            c.Rect(x + 3, 5, 3, 7, StreetPalette.Hex(0xe8e4d8));
        }

        c.Rect(3, 3, 34, 2, StreetPalette.Hex(0xe8e4d8));
        c.Rect(4, 12, 2, gy - 36, wood.Dark);
        c.Rect(34, 12, 2, gy - 36, wood.Dark);
        PixelText.DrawCentered(c, "25C", 20, gy - 18, StreetPalette.Hex(0x7a4a2a));
        c.Rect(24, gy - 30, 5, 6, StreetPalette.Hex(0xe8d870));
        c.Rect(24, gy - 30, 5, 1, StreetPalette.Hex(0xf8f0b0));
        c.Rect(10, gy - 27, 4, 3, StreetPalette.Hex(0xc87a3a));
        c.Outline(StreetPalette.Outline);
    }

    public static void SwingSet(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp bar = StreetRamp.Of(flags[seed % 4]);
        c.Line(4, gy - 1, 12, 4, bar.Dark, 2);
        c.Line(20, gy - 1, 12, 4, bar.Mid, 2);
        c.Line(44, gy - 1, 52, 4, bar.Dark, 2);
        c.Line(60, gy - 1, 52, 4, bar.Mid, 2);
        c.Rect(10, 3, 44, 3, bar.Mid);
        c.Rect(10, 3, 44, 1, bar.Light);
        for (int i = 0; i < 2; i++)
        {
            int x = 22 + (i * 16) + (i == 1 ? 3 : 0);
            c.Line(x, 6, x, gy - 14 + (i * 2), StreetPalette.Steel.Dark, 1);
            c.Line(x + 6, 6, x + 6, gy - 14 + (i * 2), StreetPalette.Steel.Dark, 1);
            c.Rect(x - 1, gy - 14 + (i * 2), 8, 2, StreetPalette.WoodDark.Mid);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void SlideSet(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp col = StreetRamp.Of(flags[(seed + 2) % 4]);
        c.Rect(4, 8, 4, gy - 9, StreetPalette.Steel.Mid);
        c.Rect(18, 8, 4, 16, StreetPalette.Steel.Mid);
        StreetPaint.Slab(c, 2, 6, 22, 4, col);
        c.Polygon([new(22, 12), new(26, 12), new(c.Width - 3, gy - 2), new(c.Width - 10, gy - 2)], StreetPalette.Steel.Light);
        c.Line(24, 12, c.Width - 6, gy - 2, StreetPalette.Steel.Mid, 1);
        c.Rect(6, 14, 14, 2, StreetPalette.Steel.Dark);
        c.Line(8, 16, 4, gy - 2, StreetPalette.Steel.Mid, 1);
        c.Outline(StreetPalette.Outline);
    }

    public static void PartyTable(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        Color cloth = flags[seed % 4];
        c.Rect(3, gy - 14, 2, 12, StreetPalette.WoodGrey.Dark);
        c.Rect(c.Width - 6, gy - 14, 2, 12, StreetPalette.WoodGrey.Dark);
        StreetPaint.Slab(c, 0, gy - 16, c.Width, 6, StreetRamp.Of(cloth));
        c.Rect(0, gy - 10, c.Width, 5, cloth.Shadowed(0.2f));
        for (int x = 4; x < c.Width - 6; x += 9)
        {
            c.Ellipse(x, gy - 20, 6, 4, StreetPalette.Hex(0xe8e4d8));
        }

        c.Rect(c.Width - 18, gy - 26, 7, 8, StreetPalette.Hex(0xe8c8d0));
        c.Rect(c.Width - 18, gy - 26, 7, 1, StreetPalette.Hex(0xc03a34));
        Color balloon = flags[(seed + 1) % 5];
        c.Line(12, gy - 18, 8, 6, StreetPalette.Steel.Light, 1);
        c.Ellipse(4, 2, 9, 11, balloon);
        c.Set(6, 4, balloon.Highlighted(0.5f));
        c.Outline(StreetPalette.Outline);
    }

    public static void BuntingPosts(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        c.Rect(3, 4, 3, gy - 4, StreetPalette.WoodGrey.Mid);
        c.Rect(3, 4, 1, gy - 4, StreetPalette.WoodGrey.Light);
        c.Rect(c.Width - 6, 4, 3, gy - 4, StreetPalette.WoodGrey.Mid);
        c.Rect(c.Width - 6, 4, 1, gy - 4, StreetPalette.WoodGrey.Light);
        c.Rect(1, gy - 3, 8, 3, StreetPalette.Concrete.Dark);
        c.Rect(c.Width - 9, gy - 3, 8, 3, StreetPalette.Concrete.Dark);
        int span = c.Width - 10;
        for (int x = 0; x < span; x++)
        {
            int sag = (int)(MathF.Sin(x / (float)span * MathF.PI) * 6f);
            c.Set(5 + x, 6 + sag, StreetPalette.Soot);
            if (x % 7 == 3 && x > 3 && x < span - 3)
            {
                Color col = flags[(x / 7 + seed) % flags.Length];
                c.Polygon([new(5 + x - 2, 7 + sag), new(5 + x + 2, 7 + sag), new(5 + x, 13 + sag)], col);
            }
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void RoadsideCross(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp wood = StreetRamp.Hex(0xe0dcd0);
        c.Rect(7, gy - 26, 3, 26, wood.Mid);
        c.Rect(7, gy - 26, 1, 26, wood.Light);
        c.Rect(2, gy - 20, 13, 3, wood.Mid);
        c.Rect(2, gy - 20, 13, 1, wood.Light);
        c.Rect(2, gy - 3, 13, 3, StreetPalette.Hex(0x6a5a4c));
        c.Ellipse(1, gy - 5, 5, 4, flags[seed % 3]);
        c.Ellipse(10, gy - 5, 5, 4, flags[(seed + 1) % 4]);
        c.Set(8, gy - 12, StreetPalette.Hex(0xc03a34));
        c.Outline(StreetPalette.Outline);
    }

    public static void CheckpointBooth(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp wall = StreetRamp.Hex(0x7a7a64);
        StreetPaint.Slab(c, 2, 12, 34, gy - 12, wall);
        StreetPaint.Slab(c, 0, 8, 38, 6, StreetPalette.IronDark);
        c.Rect(7, 20, 24, 12, StreetPalette.Glass.Dark);
        c.Rect(7, 20, 24, 1, StreetPalette.Glass.Light);
        c.Rect(18, 20, 1, 12, wall.Dark);
        c.Rect(5, 34, 28, 2, wall.Dark);
        c.Rect(15, gy - 14, 8, 14, wall.Dark);
        c.Rect(30, 2, 2, 8, StreetPalette.Iron.Mid);
        c.Rect(26, 2, 6, 4, StreetPalette.Hex(0xa83a34));
        c.Rect(4, gy - 10, 4, 10, StreetPalette.Hex(0x8a8a78));
        c.Outline(StreetPalette.Outline);
    }

    public static void ArmyTentBig(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetRamp canvas = StreetRamp.Hex(0x5a6444);
        c.Polygon([new(0, gy - 2), new(14, 14), new(50, 3), new(88, 14), new(c.Width - 1, gy - 2)], canvas.Mid);
        c.Polygon([new(14, 14), new(50, 3), new(50, gy - 2), new(0, gy - 2)], canvas.Light);
        c.Polygon([new(50, 3), new(88, 14), new(c.Width - 1, gy - 2), new(50, gy - 2)], canvas.Dark);
        c.Polygon([new(38, gy - 2), new(50, 22), new(62, gy - 2)], StreetPalette.Soot);
        c.Line(50, 3, 50, gy - 2, canvas.Deep, 1);
        c.Rect(4, gy - 8, 10, 2, canvas.Deep);
        c.Rect(c.Width - 16, gy - 12, 10, 2, canvas.Deep);
        c.Rect(46, 8, 8, 6, StreetPalette.Hex(0xe8e4d8));
        c.Rect(49, 9, 2, 4, StreetPalette.Hex(0xc03a34));
        c.Rect(47, 10, 6, 2, StreetPalette.Hex(0xc03a34));
        c.Rect(0, gy - 1, c.Width, 1, canvas.Deep);
        c.Outline(StreetPalette.Outline);
    }

    public static void CheckpointArm(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 2, gy - 22, 10, 22, StreetPalette.IronDark);
        c.Rect(4, gy - 20, 6, 4, StreetPalette.Hex(0xc03a34));
        c.Rect(4, gy - 10, 6, 3, StreetPalette.Hex(0xc8a028));
        StreetPaint.Slab(c, c.Width - 12, gy - 12, 10, 12, StreetPalette.Concrete);

        // A forked post on the block holds the end of the lowered arm.
        StreetPaint.Slab(c, c.Width - 9, gy - 24, 4, 12, StreetPalette.IronDark);
        for (int x = 12; x < c.Width - 12; x += 8)
        {
            c.Rect(x, gy - 28, 4, 4, StreetPalette.Hex(0xe8e4d8));
            c.Rect(x + 4, gy - 28, 4, 4, StreetPalette.Hex(0xc03a34));
        }

        c.Rect(12, gy - 29, c.Width - 24, 1, StreetPalette.Soot);
        c.Rect(12, gy - 24, c.Width - 24, 1, StreetPalette.Soot);
        c.Rect(c.Width - 11, gy - 30, 3, 3, StreetPalette.Hex(0xc8a028));
        c.Outline(StreetPalette.Outline);
    }
}
