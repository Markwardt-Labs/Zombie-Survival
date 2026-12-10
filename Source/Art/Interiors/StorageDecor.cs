namespace Markwardt.ZombieSurvival;

/// <summary>Painters for closets, crates, shelving, tools and loose luggage and containers found in stores, garages and back rooms.</summary>
internal static class StorageDecor
{
    /// <summary>The painter of every prop in this class by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["closet"] = Closet,
        ["supply_closet"] = SupplyCloset,
        ["big_crate"] = BigCrate,
        ["steel_shelving"] = SteelShelving,
        ["cabinet_heavy"] = CabinetHeavy,
        ["tool_chest"] = ToolChest,
        ["engine_block"] = EngineBlock,
        ["workbench_empty"] = WorkbenchEmpty,
        ["deep_freezer"] = DeepFreezer,
        ["sale_bin"] = SaleBin,
        ["gas_can"] = GasCan,
        ["paint_cans"] = PaintCans,
        ["bucket"] = Bucket,
        ["trash_bag"] = TrashBag,
        ["ice_chest"] = IceChest,
        ["duffel_bag"] = DuffelBag,
        ["suitcase"] = Suitcase,
        ["backpack_floor"] = BackpackFloor,
        ["bullion_stack"] = BullionStack,
        ["oil_drum"] = OilDrum,
    };

    public static void Closet(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.PaintColors));
        InteriorMat trim = InteriorMat.From(body.Mid.Shadowed(0.2f));
        c.Part(0, 0, 44, 74, body);
        c.Part(0, 0, 44, 6, trim);
        c.Part(0, 68, 44, 6, trim);
        c.Rect(21, 6, 2, 62, body.Deep);
        for (int side = 0; side < 2; side++)
        {
            int x = 3 + (side * 20);
            c.Part(x, 9, 18, 56, body);
            c.Rect(x + 3, 12, 12, 22, body.Dark);
            c.Rect(x + 4, 13, 10, 20, body.Mid);
            c.Rect(x + 4, 13, 10, 1, body.Light);
            c.Rect(x + 3, 38, 12, 22, body.Dark);
            c.Rect(x + 4, 39, 10, 20, body.Mid);
            c.Rect(x + 4, 39, 10, 1, body.Light);
        }

        c.Knob(18, 34, InteriorPalette.Brass.Mid);
        c.Knob(24, 34, InteriorPalette.Brass.Mid);
        if (r.Randf() < 0.45f)
        {
            Color cloth = InteriorPalette.Pick(r, InteriorPalette.FabricColors);
            c.Rect(21, 10, 2, 40, InteriorPalette.Hex(0x120e12));
            c.Rect(21, 12, 2, 18, cloth);
            c.Rect(21, 30, 1, 4, cloth.Shadowed(0.3f));
        }

        c.Grime(0, 0, 44, 74, r, 0.12f, 0.07f);
        c.Dust(0, 0, 44, 74, r, 0.3f);
    }

    public static void SupplyCloset(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x7d8a86), InteriorPalette.Hex(0x8a8f7a), InteriorPalette.Hex(0x6d7888)]));
        c.Part(0, 0, 42, 72, steel);
        c.Part(2, 3, 38, 64, InteriorMat.From(steel.Mid.Shadowed(0.08f)));
        c.Rect(20, 3, 2, 64, steel.Deep);
        for (int side = 0; side < 2; side++)
        {
            int x = 4 + (side * 19);
            for (int row = 0; row < 9; row++)
            {
                int y = 8 + (row * 4);
                c.Rect(x, y, 15, 1, steel.Deep);
                c.Rect(x, y + 1, 15, 1, steel.Light);
            }

            c.Rect(x, 46, 15, 16, steel.Mid);
            c.Frame(x, 46, 15, 16, steel.Dark);
        }

        c.Rect(17, 36, 2, 7, InteriorPalette.Steel.Hi);
        c.Rect(23, 36, 2, 7, InteriorPalette.Steel.Hi);
        c.Rect(16, 44, 4, 3, InteriorPalette.Brass.Dark);
        c.Rect(15, 3, 12, 3, InteriorPalette.Hex(0xd8d0b8));
        c.Rect(17, 4, 8, 1, InteriorPalette.Hex(0x4a4048));
        for (int x = 0; x < 42; x += 6)
        {
            c.Rect(x, 68, 3, 3, InteriorPalette.Hex(0xd0a83c));
            c.Rect(x + 3, 68, 3, 3, InteriorPalette.Hex(0x2a2a30));
        }

        c.Grime(0, 0, 42, 72, r, 0.14f, 0.08f);
        c.Dust(0, 0, 42, 72, r, 0.3f);
    }

    public static void BigCrate(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x9a7a4c), InteriorPalette.Hex(0x84693f), InteriorPalette.Hex(0xa88a5a)]));
        InteriorMat beam = InteriorMat.From(wood.Mid.Shadowed(0.22f));
        c.Part(0, 0, 50, 48, wood);
        c.Planks(2, 2, 46, 44, wood, r, 6);
        c.Part(0, 0, 50, 6, beam);
        c.Part(0, 42, 50, 6, beam);
        c.Part(0, 0, 6, 48, beam);
        c.Part(44, 0, 6, 48, beam);
        c.Line(6, 6, 43, 41, beam.Deep, 3);
        c.Line(6, 6, 43, 41, beam.Mid, 1);
        c.Line(43, 6, 6, 41, beam.Dark, 1);
        for (int i = 0; i < 4; i++)
        {
            int nx = i % 2 == 0 ? 2 : 46;
            int ny = i < 2 ? 2 : 44;
            c.Set(nx, ny, InteriorPalette.Steel.Light);
        }

        Color stencil = InteriorPalette.Hex(0x2a2224);
        c.Rect(15, 12, 20, 3, stencil);
        c.Rect(15, 17, 12, 2, stencil);
        c.Rect(30, 17, 5, 2, InteriorPalette.Hex(0xb8483a));
        c.Rect(12, 31, 26, 1, stencil.WithAlpha(0.6f));
        c.Grime(0, 0, 50, 48, r, 0.18f, 0.1f);
        c.Dust(0, 0, 50, 48, r, 0.35f);
    }

    public static void SteelShelving(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat post = InteriorPalette.DarkSteel;
        InteriorMat plate = InteriorMat.From(InteriorPalette.Hex(0x6b8aa0));
        c.Part(0, 0, 4, 68, post);
        c.Part(62, 0, 4, 68, post);
        for (int shelf = 0; shelf < 4; shelf++)
        {
            int y = 14 + (shelf * 17);
            c.Rect(4, y - 12, 58, 12, InteriorPalette.Hex(0x15121a));
            c.Rect(4, y - 12, 58, 1, InteriorPalette.Hex(0x0e0c12));
            c.Part(3, y, 60, 3, plate);
            int x = 6;
            while (x < 56)
            {
                int kind = r.RandiRange(0, 4);
                if (kind == 0)
                {
                    x += r.RandiRange(6, 14);
                    continue;
                }

                int w = r.RandiRange(6, 12);
                int h = r.RandiRange(5, 10);
                Color tint = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
                w = Math.Min(w, 62 - x);
                if (kind == 1)
                {
                    c.Part(x, y - h, w, h, InteriorMat.From(tint.Shadowed(0.2f)));
                }
                else if (kind == 2)
                {
                    c.Round(x, y - h, w, h, InteriorPalette.Plastic);
                    c.Rect(x + 1, y - h + 2, w - 2, 1, tint);
                }
                else
                {
                    c.Bottle(x, y - 9, 9, tint, true);
                    w = 3;
                }

                x += w + r.RandiRange(1, 5);
            }
        }

        c.Part(0, 64, 66, 4, post);
        c.Line(4, 3, 62, 66, InteriorPalette.DarkSteel.Dark, 1);
        c.Dust(0, 0, 66, 68, r, 0.3f);
    }

    public static void CabinetHeavy(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x59705a), InteriorPalette.Hex(0x6a6e7a), InteriorPalette.Hex(0x7a6a52)]));
        c.Part(0, 0, 44, 56, body);
        c.Rect(21, 3, 2, 50, body.Deep);
        for (int side = 0; side < 2; side++)
        {
            int x = 3 + (side * 20);
            c.Part(x, 3, 18, 50, body);
            for (int slot = 0; slot < 4; slot++)
            {
                c.Rect(x + 3, 7 + (slot * 3), 12, 1, body.Deep);
            }

            c.Rect(x + 3, 24, 12, 24, body.Dark);
            c.Rect(x + 4, 25, 10, 22, body.Mid);
        }

        c.Rect(18, 26, 2, 8, InteriorPalette.Steel.Hi);
        c.Rect(24, 26, 2, 8, InteriorPalette.Steel.Hi);
        c.Rect(17, 36, 10, 3, InteriorPalette.Brass.Dark);
        c.Rect(0, 52, 44, 4, body.Deep);
        c.Grime(0, 0, 44, 56, r, 0.15f, 0.08f);
        c.Dust(0, 0, 44, 56, r, 0.3f);
    }

    public static void ToolChest(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat red = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xa8342c), InteriorPalette.Hex(0x2f4a82), InteriorPalette.Hex(0x3a3d46)]));
        c.Part(0, 4, 40, 46, red);
        c.Part(1, 0, 38, 7, red);
        c.Rect(4, 2, 14, 2, InteriorPalette.Steel.Dark);
        c.Rect(20, 1, 14, 3, InteriorPalette.Hex(0xd8d0b8));
        for (int drawer = 0; drawer < 5; drawer++)
        {
            int y = 10 + (drawer * 7);
            c.Part(3, y, 34, 6, InteriorMat.From(red.Mid.Shadowed(0.06f)));
            c.Rect(14, y + 2, 12, 2, InteriorPalette.Steel.Mid);
            c.Rect(14, y + 2, 12, 1, InteriorPalette.Steel.Hi);
        }

        c.Part(2, 46, 6, 4, InteriorPalette.Rubber);
        c.Part(32, 46, 6, 4, InteriorPalette.Rubber);
        c.Grime(0, 0, 40, 50, r, 0.12f, 0.08f);
    }

    public static void EngineBlock(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat iron = InteriorMat.From(InteriorPalette.Hex(0x5d6068));
        InteriorMat stand = InteriorPalette.DarkSteel;
        c.Part(2, 22, 4, 6, stand);
        c.Part(26, 22, 4, 6, stand);
        c.Part(0, 21, 32, 3, stand);
        c.Part(3, 6, 26, 16, iron);
        for (int i = 0; i < 4; i++)
        {
            c.Part(5 + (i * 6), 2, 5, 6, iron);
            c.Rect(7 + (i * 6), 3, 1, 1, iron.Hi);
        }

        c.Rect(4, 14, 24, 1, iron.Deep);
        c.Part(9, 11, 6, 4, InteriorPalette.Steel);
        c.Part(22, 8, 6, 12, InteriorMat.From(InteriorPalette.Hex(0x7a3a2c)));
        c.Line(3, 10, 1, 16, InteriorPalette.Rubber.Mid, 2);
        c.Rect(1, 8, 2, 2, InteriorPalette.Hex(0x1c1a20));
        c.Rect(8, 18, 16, 2, InteriorPalette.Hex(0x1c1a20));
        c.Grime(0, 0, 32, 28, r, 0.2f, 0.1f);
    }

    public static void WorkbenchEmpty(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 14, 6, 28, InteriorMat.From(wood.Dark));
        c.Part(64, 14, 6, 28, InteriorMat.From(wood.Dark));
        c.Part(8, 20, 56, 4, InteriorMat.From(wood.Dark));
        c.Part(8, 34, 56, 5, wood);
        c.Rect(10, 35, 52, 1, wood.Hi);
        c.Part(0, 6, 72, 9, wood);
        c.Planks(1, 7, 70, 6, wood, r, 3);
        c.Rect(1, 7, 70, 1, wood.Hi);
        c.Part(54, 1, 10, 6, InteriorPalette.DarkSteel);
        c.Rect(56, 0, 6, 2, InteriorPalette.Steel.Mid);
        c.Part(58, 7, 2, 7, InteriorPalette.Steel);
        for (int i = 0; i < 4; i++)
        {
            c.Set(r.RandiRange(4, 66), 9, wood.Deep);
        }

        c.Rect(14, 4, 1, 3, InteriorPalette.Steel.Light);
        c.Rect(15, 5, 3, 1, InteriorPalette.Steel.Mid);
        c.Dots(2, 6, 68, 8, InteriorPalette.Hex(0x3a2a24), 6, r);
        c.Grime(0, 0, 72, 42, r, 0.14f, 0.08f);
        c.Dust(0, 0, 72, 42, r, 0.3f);
    }

    public static void DeepFreezer(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xd2d4d0), InteriorPalette.Hex(0xbcc8c8), InteriorPalette.Hex(0xcdc7b0)]));
        c.Part(1, 28, 6, 4, InteriorPalette.Rubber);
        c.Part(51, 28, 6, 4, InteriorPalette.Rubber);
        c.Part(0, 9, 58, 20, body);
        c.Part(0, 2, 58, 9, InteriorMat.From(body.Light));
        c.Rect(4, 4, 50, 5, body.Dark);
        c.Rect(4, 4, 50, 1, body.Deep);
        c.Part(40, 11, 9, 4, InteriorPalette.Steel);
        c.Rect(4, 20, 50, 1, body.Dark);
        c.Rect(6, 15, 3, 3, InteriorPalette.Hex(0xb8483a));
        c.Set(7, 16, InteriorPalette.Hex(0xe8a898));
        c.Rect(12, 16, 12, 2, body.Deep);
        c.Rect(14, 4, 10, 2, body.Mid.Highlighted(0.3f));
        c.Dots(2, 2, 54, 26, InteriorPalette.Hex(0x8a6a3a), 4, r);
        c.Grime(0, 0, 58, 32, r, 0.12f, 0.07f);
        c.Dust(0, 0, 58, 32, r, 0.3f);
    }

    public static void SaleBin(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wire = InteriorMat.From(InteriorPalette.Hex(0x6a7480));
        for (int i = 0; i < 6; i++)
        {
            Color cloth = InteriorPalette.Pick(r, InteriorPalette.FabricColors);
            int x = Math.Min(2 + (i * 6) + r.RandiRange(-1, 1), c.Width - 10);
            c.Round(x, 1 + r.RandiRange(0, 4), 9, 9, InteriorMat.From(cloth));
        }

        c.Part(0, 8, 40, 14, wire);
        for (int x = 3; x < 38; x += 4)
        {
            c.Rect(x, 10, 1, 10, wire.Deep);
        }

        c.Rect(1, 14, 38, 1, wire.Deep);
        c.Part(0, 21, 40, 3, InteriorPalette.DarkSteel);
        c.Part(4, 20, 4, 4, InteriorPalette.Rubber);
        c.Part(32, 20, 4, 4, InteriorPalette.Rubber);
        c.Rect(14, 2, 12, 5, InteriorPalette.Hex(0xe8d8a0));
        c.Rect(16, 3, 8, 1, InteriorPalette.Hex(0xb8483a));
        c.Dust(0, 0, 40, 24, r, 0.2f);
    }

    public static void GasCan(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat red = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xb8352c), InteriorPalette.Hex(0xc4a030)]));
        c.Part(1, 4, 12, 14, red);
        c.Rect(3, 8, 8, 5, red.Light);
        c.Rect(4, 9, 6, 1, red.Deep);
        c.Rect(4, 11, 6, 1, red.Deep);
        c.Part(2, 1, 5, 4, red);
        c.Rect(8, 0, 4, 2, InteriorPalette.Hex(0x2a2a30));
        c.Line(9, 3, 12, 1, InteriorPalette.Hex(0x2a2a30), 1);
        c.Rect(7, 4, 1, 3, InteriorPalette.Hex(0xe8d8a0));
        c.Grime(0, 0, 14, 18, r, 0.15f, 0.08f);
    }

    public static void PaintCans(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat tin = InteriorPalette.Steel;

        // Two tins side by side and a small one in front: round lids, wire handles and paint run down from the rim.
        foreach ((int x, int y, int w, int h) in new[] { (0, 3, 9, 11), (9, 1, 9, 13), (5, 7, 8, 7) })
        {
            Color paint = InteriorPalette.Pick(r, InteriorPalette.LabelColors).Shadowed(0.08f);
            c.Rect(x, y + 1, w, h - 1, tin.Dark);
            c.Rect(x + 1, y + 1, 2, h - 1, tin.Light);
            c.Rect(x + w - 2, y + 1, 2, h - 1, tin.Deep);
            c.Rect(x, y + (h / 2), w, Math.Max(2, h / 4), paint);
            c.Ellipse(x, y, w, 3, tin.Hi);
            c.Ellipse(x + 2, y, w - 4, 2, paint);
            c.Rect(x + 2, y + 1, 2, r.RandiRange(3, 5), paint);
            c.Set(x + w - 3, y + 2, paint);
            c.Line(x, y + 2, x + 2, y + 4, tin.Deep);
        }

        c.Dust(0, 0, 18, 14, r, 0.2f);
    }

    public static void Bucket(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat metal = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8a929c), InteriorPalette.Hex(0xb8352c), InteriorPalette.Hex(0x3a5f8a)]));
        c.Line(2, 5, 8, 0, InteriorPalette.Steel.Mid, 1);
        c.Line(8, 0, 14, 5, InteriorPalette.Steel.Mid, 1);
        c.Part(1, 5, 14, 13, metal);
        c.Rect(2, 6, 12, 2, InteriorPalette.Hex(0x1a1820));
        c.Rect(1, 5, 14, 1, metal.Hi);
        c.Rect(2, 11, 12, 1, metal.Dark);
        if (r.Randf() < 0.5f)
        {
            c.Rect(3, 7, 9, 1, InteriorPalette.Glass.Mid);
        }

        c.Grime(0, 0, 16, 18, r, 0.15f, 0.09f);
    }

    public static void TrashBag(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat bag = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x2a2a32), InteriorPalette.Hex(0x35402f), InteriorPalette.Hex(0x3a3a46)]));
        c.Ellipse(1, 6, 18, 14, bag.Mid);
        c.Ellipse(2, 7, 11, 8, bag.Light);
        c.Rect(4, 8, 4, 1, bag.Hi);
        c.Rect(8, 3, 4, 5, bag.Mid);
        c.Line(8, 3, 6, 1, bag.Dark, 1);
        c.Line(11, 3, 14, 1, bag.Dark, 1);
        c.Rect(9, 7, 2, 1, bag.Deep);
        c.Line(13, 10, 16, 17, bag.Deep, 1);
        c.Rect(12, 17, 6, 2, bag.Dark);
        c.Dots(2, 6, 16, 12, InteriorPalette.Hex(0xb8b09c), 2, r);
    }

    public static void IceChest(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat shell = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x3a6a9a), InteriorPalette.Hex(0xb8352c), InteriorPalette.Hex(0x4a8a5a)]));
        c.Part(0, 5, 28, 13, shell);
        c.Part(0, 3, 28, 5, InteriorMat.From(InteriorPalette.Hex(0xdcdcd4)));
        c.Rect(10, 1, 8, 2, InteriorPalette.Steel.Mid);
        c.Rect(10, 1, 8, 1, InteriorPalette.Steel.Hi);
        c.Part(23, 8, 4, 3, InteriorPalette.Steel);
        c.Rect(3, 12, 8, 2, InteriorPalette.Hex(0xe8e4d4));
        c.Grime(0, 0, 28, 18, r, 0.14f, 0.07f);
        c.Dust(0, 0, 28, 18, r, 0.3f);
    }

    public static void DuffelBag(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat cloth = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x3a4a62), InteriorPalette.Hex(0x4f5a3a), InteriorPalette.Hex(0x6a3a38), InteriorPalette.Hex(0x333338)]));
        c.Round(0, 3, 28, 11, cloth);
        c.Rect(2, 4, 24, 1, cloth.Hi);
        c.Rect(2, 8, 24, 1, InteriorPalette.Hex(0x1a1820));
        c.Line(6, 3, 9, 0, cloth.Dark, 1);
        c.Line(9, 0, 18, 0, cloth.Dark, 1);
        c.Line(18, 0, 21, 3, cloth.Dark, 1);
        c.Rect(4, 9, 3, 3, InteriorPalette.Brass.Mid);
        c.Rect(21, 9, 3, 3, InteriorPalette.Brass.Mid);
        c.Grime(0, 0, 28, 14, r, 0.16f, 0.08f);
    }

    public static void Suitcase(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat shell = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x7a4a38), InteriorPalette.Hex(0x3a4a5a), InteriorPalette.Hex(0x8a2f3a), InteriorPalette.Hex(0x4f5560)]));
        c.Part(1, 4, 24, 15, shell);
        c.Rect(2, 5, 22, 1, shell.Hi);
        c.Rect(2, 11, 22, 1, shell.Deep);
        c.Rect(10, 1, 6, 4, InteriorPalette.Plastic.Mid);
        c.Rect(11, 2, 4, 2, InteriorPalette.Hex(0x15131a));
        c.Rect(4, 8, 3, 3, InteriorPalette.Brass.Mid);
        c.Rect(19, 8, 3, 3, InteriorPalette.Brass.Mid);
        c.Rect(15, 13, 5, 4, InteriorPalette.Hex(0xd0a83c));
        c.Rect(7, 14, 4, 3, InteriorPalette.Hex(0x5a9a5a));
        c.Part(2, 18, 3, 2, InteriorPalette.Rubber);
        c.Part(21, 18, 3, 2, InteriorPalette.Rubber);
        c.Grime(0, 0, 26, 20, r, 0.16f, 0.09f);
    }

    public static void BackpackFloor(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat cloth = InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.FabricColors));
        c.Round(1, 2, 12, 14, cloth);
        c.Rect(3, 3, 8, 1, cloth.Hi);
        c.Part(3, 9, 8, 6, InteriorMat.From(cloth.Mid.Shadowed(0.15f)));
        c.Rect(5, 11, 4, 1, InteriorPalette.Steel.Hi);
        c.Rect(5, 0, 4, 3, cloth.Dark);
        c.Rect(0, 8, 2, 6, cloth.Deep);
        c.Rect(12, 8, 2, 6, cloth.Deep);
        c.Dots(1, 2, 12, 14, InteriorPalette.Dust, 2, r);
    }

    public static void BullionStack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat gold = InteriorMat.From(InteriorPalette.Hex(0xc9a03a));
        c.Part(0, 18, 30, 2, InteriorPalette.DarkSteel);
        for (int row = 0; row < 3; row++)
        {
            int count = 4 - row;
            int start = 15 - (count * 7 / 2);
            for (int i = 0; i < count; i++)
            {
                c.Part(start + (i * 7), 14 - (row * 5), 7, 5, gold);
                c.Rect(start + (i * 7) + 2, 15 - (row * 5), 3, 1, gold.Hi);
            }
        }

        c.Dust(0, 0, 30, 20, r, 0.15f);
    }

    public static void OilDrum(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat drum = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x3a5f8a), InteriorPalette.Hex(0x5a6a3a), InteriorPalette.Hex(0x8a3a2c)]));
        c.Part(0, 2, 20, 26, drum);
        c.Rect(1, 8, 18, 2, drum.Deep);
        c.Rect(1, 20, 18, 2, drum.Deep);
        c.Rect(1, 9, 18, 1, drum.Light);
        c.Ellipse(1, 0, 18, 5, drum.Dark);
        c.Ellipse(3, 1, 14, 3, drum.Light);
        c.Rect(5, 12, 10, 5, InteriorPalette.Hex(0xd8d0b8));
        c.Rect(7, 14, 6, 1, InteriorPalette.Hex(0x3a3238));
        c.Grime(0, 0, 20, 28, r, 0.18f, 0.1f);
    }
}
