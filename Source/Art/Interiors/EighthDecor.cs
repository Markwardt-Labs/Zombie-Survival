namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the furniture of the seventh round (code name eighth): barber, hardware, thrift, florist, butcher, tavern, internet cafe, funeral home, gym, church hall, auto repair and tailor fittings, bathroom and closet pieces, a stairwell notice and cellar pieces.</summary>
internal static class EighthDecor
{
    /// <summary>The painter of every prop in this class by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["barber_chair"] = BarberChair,
        ["barber_mirror_wall"] = BarberMirror,
        ["key_cutting_bench"] = KeyBench,
        ["nail_bins"] = NailBins,
        ["round_clothes_rack"] = RoundClothesRack,
        ["hat_display"] = HatDisplay,
        ["flower_buckets"] = FlowerBuckets,
        ["flower_cooler"] = FlowerCooler,
        ["meat_slicer"] = MeatSlicer,
        ["carcass_rail"] = CarcassRail,
        ["cask_rack"] = CaskRack,
        ["chalk_board_wall"] = ChalkBoard,
        ["pc_row"] = PcRow,
        ["router_shelf"] = RouterShelf,
        ["casket_stand"] = CasketStand,
        ["wreath_stand"] = WreathStand,
        ["embalming_table"] = EmbalmingTable,
        ["guest_book_stand"] = GuestBookStand,
        ["treadmill"] = Treadmill,
        ["weight_rack"] = WeightRack,
        ["punching_bag"] = PunchingBag,
        ["locker_bench"] = LockerBench,
        ["stacking_chairs"] = StackingChairs,
        ["potluck_table"] = PotluckTable,
        ["candle_stand_hall"] = CandleStand,
        ["coffee_urn"] = CoffeeUrn,
        ["tire_changer"] = TireChanger,
        ["car_jack_lift"] = CarJackLift,
        ["parts_wall"] = PartsWall,
        ["tailor_table"] = TailorTable,
        ["fabric_bolts"] = FabricBolts,
        ["thread_wall"] = ThreadWall,
        ["clawfoot_tub"] = ClawfootTub,
        ["bath_scale"] = BathScale,
        ["bathroom_mirror_wall"] = BathroomMirror,
        ["coat_closet"] = CoatCloset,
        ["broom_closet"] = BroomCloset,
        ["stair_notice"] = StairNotice,
        ["wine_barrels"] = WineBarrels,
        ["sump_pump"] = SumpPump,
    };

    private static Color Hex(int rgb)
        => InteriorPalette.Hex(rgb);

    public static void BarberChair(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat vinyl = InteriorMat.Hex(r.Randf() < 0.5f ? 0x8a2a30 : 0x2a3a5a);
        c.Part(6, 24, 20, 8, vinyl);
        c.Part(8, 6, 16, 22, vinyl);
        c.Part(2, 26, 6, 4, vinyl.Dark);
        c.Rect(10, 8, 12, 3, vinyl.Light);
        c.Rect(14, 32, 4, 6, InteriorPalette.Steel.Mid);
        c.Part(6, 38, 20, 4, InteriorPalette.DarkSteel);
        c.Rect(22, 32, 6, 4, InteriorPalette.Steel.Light);
        c.Rect(26, 30, 3, 8, InteriorPalette.Steel.Mid);
        c.Dust(0, 0, 30, 44, r, 0.2f);
    }

    public static void BarberMirror(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 56, 40, wood);
        c.Part(3, 3, 50, 28, InteriorPalette.Glass);
        c.Rect(5, 5, 14, 1, Hex(0xe8f4fa));
        c.Rect(6, 6, 1, 8, Hex(0xe8f4fa));
        c.Rect(0, 32, 56, 8, wood.Dark);
        for (int i = 0; i < 6; i++)
        {
            c.Rect(5 + (i * 8), 33, 3, 5, Hex(i % 2 == 0 ? 0x3a78c8 : 0xe8e8e8));
        }

        c.Line(8, 6, 24, 24, Hex(0x2a3a42), 1);
    }

    public static void KeyBench(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 24, 46, 20, wood);
        c.Rect(2, 26, 42, 2, wood.Light);
        c.Part(4, 14, 14, 12, InteriorPalette.DarkSteel);
        c.Rect(8, 16, 6, 4, InteriorPalette.Steel.Light);
        for (int i = 0; i < 6; i++)
        {
            c.Rect(22 + (i * 4), 4, 2, 12, InteriorPalette.Brass.Mid);
            c.Rect(21 + (i * 4), 14, 4, 3, InteriorPalette.Steel.Mid);
        }

        c.Rect(20, 2, 26, 2, wood.Dark);
        c.Rect(28, 26, 12, 8, wood.Dark);
        c.Dust(0, 0, 46, 44, r, 0.3f);
    }

    public static void NailBins(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.DarkSteel;
        c.Part(0, 2, 48, 48, steel);
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                int x = 3 + (col * 11);
                int y = 5 + (row * 11);
                c.Rect(x, y, 9, 9, InteriorPalette.Steel.Dark);
                c.Rect(x + 1, y + 1, 7, 3, Hex((row + col) % 2 == 0 ? 0xb8b8c0 : 0xb48d45));
                c.Rect(x + 2, y + 6, 5, 2, Hex(0xe8e0c0));
            }
        }

        c.Dust(0, 0, 48, 50, r, 0.3f);
    }

    public static void RoundClothesRack(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Rect(16, 4, 2, 40, InteriorPalette.Steel.Mid);
        c.Ellipse(2, 8, 30, 8, InteriorPalette.Steel.Dark);
        Color[] cloth = [Hex(0xc0463a), Hex(0x3a6aa0), Hex(0xd0a020), Hex(0x4a8a52), Hex(0x8a4a8a), Hex(0xd8d4c4)];
        for (int i = 0; i < 9; i++)
        {
            int x = 4 + (i * 3);
            c.Rect(x, 12, 3, 16 + (i % 3 * 2), cloth[(i + r.RandiRange(0, 5)) % cloth.Length]);
        }

        c.Rect(8, 44, 18, 2, InteriorPalette.DarkSteel.Dark);
        c.Line(8, 46, 4, 47, InteriorPalette.Steel.Mid, 1);
        c.Line(26, 46, 30, 47, InteriorPalette.Steel.Mid, 1);
        c.Dust(0, 0, 34, 48, r, 0.2f);
    }

    public static void HatDisplay(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 36, 60, wood);
        for (int row = 0; row < 4; row++)
        {
            int y = 6 + (row * 14);
            c.Rect(2, y + 9, 32, 2, wood.Dark);
            for (int i = 0; i < 3; i++)
            {
                Color hat = Hex(new[] { 0x3a3a44, 0x8a5a3a, 0xc8b88a, 0x2a4a6a, 0x8a2a30 }[(row + i + r.RandiRange(0, 4)) % 5]);
                c.Ellipse(4 + (i * 10), y + 2, 9, 4, hat.Shadowed(0.2f));
                c.Rect(6 + (i * 10), y - 1, 5, 4, hat);
            }
        }

        c.Dust(0, 0, 36, 60, r, 0.3f);
    }

    public static void FlowerBuckets(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 3; i++)
        {
            int x = 2 + (i * 14);
            c.Part(x, 18, 12, 18, InteriorPalette.DarkSteel);
            c.Rect(x + 1, 18, 10, 2, InteriorPalette.Steel.Light);
            Color bloom = Hex(new[] { 0xe85a8a, 0xf0d848, 0xe8e8f0, 0xc03a3a, 0xa05ad0 }[(i + r.RandiRange(0, 4)) % 5]);
            for (int k = 0; k < 6; k++)
            {
                int fx = x + 1 + (k * 2);
                c.Rect(fx, 8 + (k % 3 * 2), 1, 11, Hex(0x3a6a34));
                c.Rect(fx - 1, 5 + (k % 3 * 2), 3, 3, bloom);
            }
        }

        c.Dust(0, 0, 44, 36, r, 0.15f);
    }

    public static void FlowerCooler(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 40, 62, InteriorPalette.Enamel);
        c.Part(3, 4, 34, 48, InteriorPalette.Glass);
        for (int row = 0; row < 3; row++)
        {
            int y = 8 + (row * 14);
            c.Rect(4, y + 10, 32, 1, InteriorPalette.Steel.Mid);
            for (int i = 0; i < 5; i++)
            {
                Color bloom = Hex(new[] { 0xe85a8a, 0xf0d848, 0xe8e8f0, 0xc03a3a, 0xa05ad0 }[(i + row + r.RandiRange(0, 4)) % 5]);
                c.Rect(6 + (i * 6), y + 3, 1, 8, Hex(0x3a6a34));
                c.Rect(5 + (i * 6), y, 3, 4, bloom);
            }
        }

        c.Rect(32, 54, 4, 3, InteriorPalette.DarkSteel.Dark);
        c.Rect(4, 5, 12, 1, Hex(0xe8f4fa));
        c.Dust(0, 0, 40, 62, r, 0.25f);
    }

    public static void MeatSlicer(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 22, 40, 18, InteriorPalette.Enamel);
        c.Ellipse(6, 8, 18, 18, InteriorPalette.Steel.Dark);
        c.Ellipse(8, 10, 14, 14, InteriorPalette.Steel.Light);
        c.Rect(15, 16, 1, 1, InteriorPalette.DarkSteel.Dark);
        c.Part(26, 14, 10, 10, InteriorPalette.DarkSteel);
        c.Rect(2, 28, 36, 2, InteriorPalette.Enamel.Dark);
        c.Rect(8, 34, 18, 4, Hex(0xb04a50));
        c.Rect(8, 34, 18, 1, Hex(0xd88088));
        c.Dust(0, 0, 40, 42, r, 0.2f);
        c.Rect(26, 4, 3, 10, InteriorPalette.Blood);
    }

    public static void CarcassRail(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Rect(0, 2, 56, 3, InteriorPalette.Steel.Mid);
        c.Rect(2, 5, 2, 50, InteriorPalette.DarkSteel.Mid);
        c.Rect(52, 5, 2, 50, InteriorPalette.DarkSteel.Mid);
        for (int i = 0; i < 3; i++)
        {
            int x = 10 + (i * 16);
            c.Rect(x + 4, 5, 1, 6, InteriorPalette.Steel.Light);
            c.Ellipse(x, 11, 10, 34, Hex(0xb04a50));
            c.Ellipse(x + 2, 13, 4, 26, Hex(0xd88088));
            c.Rect(x + 4, 18, 1, 22, Hex(0xe8d8d0));
            c.Rect(x + 3, 44, 4, 6, InteriorPalette.Blood);
        }

        c.Rect(0, 54, 56, 2, InteriorPalette.Blood.Shadowed(0.2f));
        c.Dust(0, 0, 56, 56, r, 0.2f);
    }

    public static void CaskRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 28, 52, 12, InteriorPalette.DarkSteel);
        for (int i = 0; i < 3; i++)
        {
            int x = 2 + (i * 16);
            c.Ellipse(x, 8, 16, 24, wood.Mid);
            c.Rect(x + 1, 14, 14, 2, InteriorPalette.DarkSteel.Mid);
            c.Rect(x + 1, 26, 14, 2, InteriorPalette.DarkSteel.Mid);
            c.Rect(x + 3, 10, 3, 18, wood.Light);
            c.Rect(x + 6, 18, 4, 4, InteriorPalette.Brass.Mid);
        }

        c.Dust(0, 0, 52, 40, r, 0.3f);
    }

    public static void ChalkBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 40, 30, wood);
        c.Rect(2, 2, 36, 26, Hex(0x20262a));
        for (int i = 0; i < 5; i++)
        {
            c.Rect(5, 6 + (i * 4), 16 + (i * 3 % 9), 1, Hex(0xe8e4d4));
            c.Rect(30, 6 + (i * 4), 5, 1, Hex(0xe8e4d4));
        }

        c.Rect(5, 4, 12, 1, Hex(0xe8c040));
        c.Dust(2, 2, 36, 26, r, 0.3f);
    }

    public static void PcRow(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 26, 68, 18, InteriorPalette.DarkSteel);
        c.Rect(2, 28, 64, 2, InteriorPalette.Steel.Light);
        for (int i = 0; i < 3; i++)
        {
            int x = 3 + (i * 22);
            c.Part(x, 6, 18, 14, InteriorPalette.Plastic);
            c.Rect(x + 2, 8, 14, 10, Hex(new[] { 0x3a7ac8, 0x2a9a6a, 0x8a4ac8 }[(i + r.RandiRange(0, 2)) % 3]));
            c.Rect(x + 2, 8, 14, 1, Hex(0xe8f4fa));
            c.Rect(x + 8, 20, 3, 6, InteriorPalette.Steel.Mid);
            c.Rect(x + 3, 32, 12, 3, InteriorPalette.Plastic.Light);
            c.Rect(x + 15, 33, 3, 2, InteriorPalette.Plastic.Mid);
        }

        c.Dust(0, 0, 68, 44, r, 0.25f);
    }

    public static void RouterShelf(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 36, 50, InteriorPalette.DarkSteel);
        for (int row = 0; row < 4; row++)
        {
            int y = 4 + (row * 11);
            c.Rect(2, y + 9, 32, 1, InteriorPalette.Steel.Mid);
            c.Part(4, y, 20, 8, InteriorPalette.Plastic);
            for (int k = 0; k < 4; k++)
            {
                c.Set(6 + (k * 3), y + 3, k % 2 == 0 ? Hex(0x4ac870) : Hex(0xe8a030));
            }

            c.Line(26, y + 3, 33, y - 2 + (row * 2), Hex(0x2a2a30), 1);
        }

        c.Dust(0, 0, 36, 50, r, 0.3f);
    }

    public static void CasketStand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(r.Randf() < 0.5f ? 0x4a2a1c : 0x2a2a30);
        c.Part(4, 14, 48, 14, wood);
        c.Rect(6, 14, 44, 2, wood.Light);
        c.Rect(8, 18, 40, 1, wood.Deep);
        c.Part(0, 26, 56, 4, InteriorPalette.DarkSteel);
        c.Rect(6, 28, 3, 2, InteriorPalette.DarkSteel.Dark);
        c.Rect(46, 28, 3, 2, InteriorPalette.DarkSteel.Dark);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(10 + (i * 11), 20, 4, 2, InteriorPalette.Brass.Mid);
        }

        c.Rect(18, 6, 20, 8, Hex(0xe8e4d0));
        c.Rect(20, 4, 4, 4, Hex(0xc03a4a));
        c.Dust(0, 0, 56, 30, r, 0.25f);
    }

    public static void WreathStand(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Rect(13, 20, 2, 28, InteriorPalette.WoodMat(r).Dark);
        c.Rect(6, 46, 16, 3, InteriorPalette.DarkSteel.Dark);
        c.Ellipse(2, 2, 24, 24, Hex(0x3a6a34));
        c.Ellipse(7, 7, 14, 14, Hex(0x2a3a2a));
        Color bloom = Hex(new[] { 0xf0e8e8, 0xe85a8a, 0xf0d848 }[r.RandiRange(0, 2)]);
        for (int i = 0; i < 8; i++)
        {
            double a = i * Math.PI / 4;
            c.Rect(12 + (int)(10 * Math.Cos(a)), 12 + (int)(10 * Math.Sin(a)), 3, 3, bloom);
        }

        c.Rect(8, 20, 12, 3, Hex(0x8a2a30));
        c.Dust(0, 0, 28, 50, r, 0.2f);
    }

    public static void EmbalmingTable(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(2, 10, 52, 10, InteriorPalette.Enamel);
        c.Rect(4, 10, 48, 1, Hex(0xf0f2f0));
        c.Rect(4, 17, 48, 1, InteriorPalette.Steel.Dark);
        c.Rect(6, 20, 3, 10, InteriorPalette.Steel.Mid);
        c.Rect(47, 20, 3, 10, InteriorPalette.Steel.Mid);
        c.Part(0, 28, 56, 3, InteriorPalette.DarkSteel);
        c.Rect(44, 4, 8, 7, Hex(0xd8d4c8));
        c.Rect(16, 11, 22, 4, Hex(0xe8e8e0));
        c.Rect(26, 12, 3, 3, InteriorPalette.Blood);
        c.Dust(0, 0, 56, 32, r, 0.2f);
    }

    public static void GuestBookStand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0x3a2a22);
        c.Rect(8, 14, 4, 24, wood.Mid);
        c.Part(2, 34, 16, 4, wood);
        c.Part(0, 8, 20, 8, wood);
        c.Rect(2, 4, 16, 6, Hex(0xf0ecd8));
        c.Rect(10, 4, 1, 6, Hex(0xb8b098));
        c.Rect(3, 6, 5, 1, Hex(0x6a6a70));
        c.Rect(12, 6, 5, 1, Hex(0x6a6a70));
        c.Rect(15, 0, 2, 6, Hex(0xe8e0c0));
        c.Dust(0, 0, 20, 40, r, 0.2f);
    }

    public static void Treadmill(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(2, 32, 30, 8, InteriorPalette.Plastic);
        c.Rect(4, 33, 26, 2, InteriorPalette.Rubber.Light);
        c.Part(0, 38, 34, 4, InteriorPalette.DarkSteel);
        c.Rect(4, 8, 3, 28, InteriorPalette.Steel.Mid);
        c.Part(0, 4, 18, 8, InteriorPalette.Plastic);
        c.Rect(3, 6, 10, 4, Hex(0x2a9a6a));
        c.Rect(6, 18, 26, 3, InteriorPalette.Steel.Mid);
        c.Dust(0, 0, 34, 44, r, 0.2f);
    }

    public static void WeightRack(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 8, 56, 38, InteriorPalette.DarkSteel);
        for (int row = 0; row < 2; row++)
        {
            int y = 12 + (row * 14);
            c.Rect(2, y + 11, 52, 2, InteriorPalette.Steel.Dark);
            for (int i = 0; i < 6; i++)
            {
                int size = 6 + (i % 3 * 2);
                c.Ellipse(4 + (i * 8), y + 9 - size, size, size, row == 0 ? InteriorPalette.Rubber.Mid : InteriorPalette.Steel.Mid);
                c.Set(5 + (i * 8), y + 10 - size, Hex(0xe8e8f0));
            }
        }

        c.Rect(4, 2, 48, 3, InteriorPalette.Steel.Light);
        c.Rect(8, 0, 3, 8, InteriorPalette.Steel.Mid);
        c.Rect(45, 0, 3, 8, InteriorPalette.Steel.Mid);
        c.Dust(0, 0, 56, 46, r, 0.2f);
    }

    public static void PunchingBag(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Rect(10, 0, 2, 10, InteriorPalette.Steel.Mid);
        c.Part(5, 10, 12, 34, InteriorMat.Hex(r.Randf() < 0.5f ? 0x9a2a2a : 0x2a2a3a));
        c.Rect(5, 22, 12, 2, InteriorPalette.Rubber.Dark);
        c.Rect(5, 34, 12, 2, InteriorPalette.Rubber.Dark);
        c.Rect(7, 12, 2, 28, Hex(0xe8e8f0).Shadowed(0.6f));
        c.Part(2, 44, 18, 4, InteriorPalette.Rubber);
        c.Dust(0, 0, 22, 50, r, 0.15f);
    }

    public static void LockerBench(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 10, 44, 6, wood);
        c.Rect(2, 12, 40, 1, wood.Light);
        c.Rect(3, 16, 3, 10, InteriorPalette.DarkSteel.Mid);
        c.Rect(38, 16, 3, 10, InteriorPalette.DarkSteel.Mid);
        c.Rect(14, 4, 14, 6, Hex(0x3a6aa0));
        c.Rect(30, 6, 8, 4, Hex(0xe8e8e0));
        c.Rect(6, 22, 6, 4, InteriorPalette.Rubber.Mid);
        c.Dust(0, 0, 44, 28, r, 0.2f);
    }

    public static void StackingChairs(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = InteriorPalette.DarkSteel;
        for (int i = 0; i < 4; i++)
        {
            int y = 26 - (i * 5);
            c.Part(4, y, 24, 4, i % 2 == 0 ? InteriorPalette.Plastic : InteriorMat.Hex(0x4a5a7a));
            c.Rect(26, y - 11, 3, 13, frame.Mid);
        }

        c.Rect(5, 30, 2, 4, frame.Mid);
        c.Rect(25, 30, 2, 4, frame.Mid);
        c.Rect(8, 12, 18, 3, InteriorPalette.Plastic.Light);
        c.Dust(0, 0, 36, 34, r, 0.2f);
    }

    public static void PotluckTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 16, 60, 8, wood);
        c.Rect(0, 16, 60, 1, wood.Light);
        c.Rect(4, 24, 3, 10, wood.Dark);
        c.Rect(53, 24, 3, 10, wood.Dark);
        c.Rect(0, 15, 60, 4, Hex(0xe8e4d4));
        c.Rect(0, 18, 60, 1, Hex(0xb8b098));
        for (int i = 0; i < 4; i++)
        {
            int x = 4 + (i * 14);
            c.Ellipse(x, 8, 11, 8, Hex(new[] { 0xc8a050, 0xa04a3a, 0x6a8a48, 0xd8c890 }[(i + r.RandiRange(0, 3)) % 4]));
            c.Rect(x + 1, 8, 6, 1, Hex(0xf0e8d0));
        }

        c.Dust(0, 0, 60, 34, r, 0.2f);
    }

    public static void CandleStand(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Rect(10, 14, 2, 28, InteriorPalette.Brass.Dark);
        c.Part(4, 40, 14, 4, InteriorPalette.Brass);
        c.Part(2, 12, 18, 4, InteriorPalette.Brass);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(4 + (i * 4), 4, 2, 9, Hex(0xe8e0c8));
            c.Set(4 + (i * 4), 3, Hex(0x3a3a3a));
        }

        c.Rect(8, 24, 6, 4, Hex(0x8a2a30));
        c.Dust(0, 0, 22, 46, r, 0.2f);
    }

    public static void CoffeeUrn(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 28, 28, 12, InteriorPalette.WoodMat(r));
        c.Part(6, 6, 16, 24, InteriorPalette.Steel);
        c.Rect(8, 10, 12, 1, InteriorPalette.Steel.Light);
        c.Rect(20, 20, 6, 3, InteriorPalette.DarkSteel.Dark);
        c.Rect(12, 2, 4, 5, InteriorPalette.Plastic.Mid);
        c.Rect(9, 14, 3, 6, Hex(0x6a3a22));
        c.Rect(4, 30, 8, 6, Hex(0xe8e4d4));
        c.Dust(0, 0, 28, 40, r, 0.2f);
    }

    public static void TireChanger(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(2, 24, 36, 18, InteriorPalette.DarkSteel);
        c.Ellipse(8, 14, 24, 14, InteriorPalette.Rubber.Mid);
        c.Ellipse(14, 17, 12, 8, InteriorPalette.Steel.Mid);
        c.Rect(18, 20, 4, 2, InteriorPalette.Steel.Light);
        c.Rect(30, 4, 3, 26, InteriorPalette.Steel.Mid);
        c.Rect(24, 4, 10, 3, InteriorPalette.Steel.Dark);
        c.Rect(4, 36, 32, 3, Hex(0xd0a020));
        c.Dust(0, 0, 40, 44, r, 0.3f);
    }

    public static void CarJackLift(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(2, 40, 48, 8, InteriorPalette.DarkSteel);
        c.Rect(6, 4, 4, 38, InteriorPalette.Steel.Dark);
        c.Rect(42, 4, 4, 38, InteriorPalette.Steel.Dark);
        c.Rect(4, 2, 44, 4, Hex(0xd0a020));
        c.Rect(4, 2, 44, 1, Hex(0xf0d860));
        c.Rect(10, 26, 32, 2, InteriorPalette.DarkSteel.Mid);
        c.Part(12, 18, 28, 8, InteriorMat.Hex(r.Randf() < 0.5f ? 0x8a3434 : 0x3a5882));
        c.Rect(18, 14, 16, 5, Hex(0x2a3a4a));
        c.Ellipse(14, 24, 8, 8, InteriorPalette.Rubber.Dark);
        c.Ellipse(32, 24, 8, 8, InteriorPalette.Rubber.Dark);
        c.Dust(0, 0, 52, 50, r, 0.3f);
    }

    public static void PartsWall(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 64, 56, InteriorPalette.DarkSteel);
        for (int row = 0; row < 3; row++)
        {
            int y = 4 + (row * 17);
            c.Rect(2, y + 14, 60, 2, InteriorPalette.Steel.Dark);
            for (int i = 0; i < 5; i++)
            {
                int x = 4 + (i * 12);
                switch ((i + row) % 3)
                {
                    case 0:
                        c.Ellipse(x, y + 2, 10, 10, InteriorPalette.Rubber.Mid);
                        c.Ellipse(x + 3, y + 5, 4, 4, InteriorPalette.Steel.Mid);
                        break;
                    case 1:
                        c.Part(x, y + 3, 10, 10, InteriorMat.Hex(0xb8b8c0));
                        c.Rect(x + 3, y + 5, 4, 2, InteriorPalette.DarkSteel.Dark);
                        break;
                    default:
                        c.Rect(x + 2, y + 1, 3, 12, Hex(0xc8a050));
                        c.Rect(x + 6, y + 4, 3, 9, Hex(0x8a8e98));
                        break;
                }
            }
        }

        c.Dust(0, 0, 64, 56, r, 0.35f);
    }

    public static void TailorTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 14, 64, 20, wood);
        c.Rect(2, 16, 60, 2, wood.Light);
        c.Rect(6, 26, 18, 6, wood.Dark);
        c.Rect(36, 26, 22, 6, wood.Dark);
        Color cloth = Hex(new[] { 0x2a3a5a, 0x4a2a3a, 0x3a4a3a, 0x6a6a72 }[r.RandiRange(0, 3)]);
        c.Rect(4, 8, 36, 8, cloth);
        c.Rect(4, 8, 36, 1, cloth.Lightened(0.2f));
        c.Rect(44, 6, 12, 2, Hex(0xd8d8e0));
        c.Rect(46, 4, 2, 4, Hex(0xc03a4a));
        c.Rect(54, 6, 8, 8, InteriorPalette.Plastic.Mid);
        c.Dust(0, 0, 64, 34, r, 0.25f);
    }

    public static void FabricBolts(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 40, 60, InteriorPalette.WoodMat(r));
        for (int row = 0; row < 4; row++)
        {
            int y = 3 + (row * 14);
            c.Rect(2, y + 12, 36, 2, InteriorPalette.WoodMat(r).Dark);
            for (int i = 0; i < 3; i++)
            {
                Color cloth = Hex(new[] { 0xa83a3a, 0x3a5a8a, 0x4a7a4a, 0xd0a840, 0x7a4a8a, 0xd8d4c4, 0x3a3a44 }[(row * 3 + i + r.RandiRange(0, 6)) % 7]);
                c.Rect(3 + (i * 12), y, 10, 12, cloth);
                c.Rect(3 + (i * 12), y, 10, 1, cloth.Lightened(0.25f));
                c.Rect(3 + (i * 12), y + 11, 10, 1, cloth.Shadowed(0.3f));
            }
        }

        c.Dust(0, 0, 40, 60, r, 0.3f);
    }

    public static void ThreadWall(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 46, 40, InteriorPalette.WoodMat(r));
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                Color spool = Hex(new[] { 0xc0463a, 0x3a6aa0, 0xd0a020, 0x4a8a52, 0xd8d4c4, 0x8a4a8a, 0x2a2a34 }[(row + col * 3 + r.RandiRange(0, 6)) % 7]);
                c.Rect(3 + (col * 5), 4 + (row * 9), 4, 7, spool);
                c.Rect(3 + (col * 5), 4 + (row * 9), 4, 1, Hex(0xd8c8a0));
                c.Rect(3 + (col * 5), 10 + (row * 9), 4, 1, Hex(0xb8a880));
            }
        }
    }

    public static void ClawfootTub(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat enamel = InteriorPalette.Enamel;
        c.Part(2, 8, 52, 20, enamel);
        c.Rect(4, 10, 48, 4, Hex(0x7da0b0).Shadowed(0.2f));
        c.Rect(4, 8, 48, 2, enamel.Light);
        c.Rect(6, 28, 4, 6, InteriorPalette.Brass.Mid);
        c.Rect(44, 28, 4, 6, InteriorPalette.Brass.Mid);
        c.Rect(8, 28, 2, 2, InteriorPalette.Brass.Dark);
        c.Rect(46, 28, 2, 2, InteriorPalette.Brass.Dark);
        c.Rect(46, 2, 3, 8, InteriorPalette.Brass.Mid);
        c.Rect(42, 2, 8, 2, InteriorPalette.Brass.Light);
        if (r.Randf() < 0.5f)
        {
            c.Rect(14, 11, 22, 3, Hex(0x5a3a3a));
        }

        c.Dust(0, 0, 56, 34, r, 0.3f);
    }

    public static void BathScale(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(1, 3, 16, 9, InteriorMat.Hex(r.Randf() < 0.5f ? 0xc8c8c0 : 0x3a3e48));
        c.Rect(6, 5, 6, 3, Hex(0x8ab070));
        c.Rect(2, 10, 14, 1, InteriorPalette.Steel.Dark);
        c.Dust(0, 0, 18, 14, r, 0.2f);
    }

    public static void BathroomMirror(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 30, 34, frame);
        c.Part(3, 3, 24, 28, InteriorPalette.Glass);
        c.Rect(5, 5, 8, 1, Hex(0xe8f4fa));
        c.Rect(5, 6, 1, 6, Hex(0xe8f4fa));
        if (r.Randf() < 0.5f)
        {
            c.Line(14, 8, 24, 26, Hex(0x2a3a42), 1);
        }
    }

    public static void CoatCloset(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 40, 66, wood);
        c.Part(3, 3, 17, 60, wood);
        c.Rect(20, 3, 1, 60, wood.Deep);
        c.Rect(36, 3, 1, 60, wood.Deep);
        c.Rect(16, 32, 2, 5, InteriorPalette.Brass.Mid);
        c.Rect(23, 32, 2, 5, InteriorPalette.Brass.Mid);
        c.Rect(3, 8, 34, 1, wood.Light);
        c.Dust(0, 0, 40, 66, r, 0.3f);
    }

    public static void BroomCloset(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 26, 62, wood);
        c.Rect(3, 3, 20, 56, wood.Dark);
        c.Rect(19, 30, 2, 5, InteriorPalette.Brass.Mid);
        c.Rect(5, 8, 16, 2, wood.Light);
        c.Rect(7, 42, 3, 16, Hex(0xc8a050));
        c.Rect(14, 46, 4, 12, InteriorPalette.Steel.Mid);
        c.Dust(0, 0, 26, 62, r, 0.3f);
    }

    public static void StairNotice(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Rect(0, 0, 24, 20, Hex(0x2a5a8a));
        c.Frame(1, 1, 22, 18, Hex(0xe8e4d4));
        c.Rect(10, 4, 4, 10, Hex(0xe8e4d4));
        c.Line(6, 14, 12, 4, Hex(0xe8e4d4), 1);
        c.Line(18, 14, 12, 4, Hex(0xe8e4d4), 1);
        c.Rect(4, 16, 16, 1, Hex(0xe8e4d4));
        if (r.Randf() < 0.4f)
        {
            c.Rect(2, 2, 6, 3, Hex(0xb8b098));
        }
    }

    public static void WineBarrels(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        for (int i = 0; i < 3; i++)
        {
            int x = 1 + (i * 18);
            c.Ellipse(x, 10, 18, 24, wood.Mid);
            c.Rect(x + 1, 16, 16, 2, InteriorPalette.DarkSteel.Mid);
            c.Rect(x + 1, 27, 16, 2, InteriorPalette.DarkSteel.Mid);
            c.Rect(x + 4, 12, 3, 20, wood.Light);
            c.Rect(x + 7, 20, 4, 3, InteriorPalette.Brass.Mid);
            c.Rect(x + 8, 24, 2, 4, Hex(0x6a1f34));
        }

        c.Rect(0, 34, 56, 2, wood.Dark);
        c.Dust(0, 0, 56, 36, r, 0.35f);
    }

    public static void SumpPump(PixelCanvas c, RandomNumberGenerator r)
    {
        // A round pit in the floor with a concrete lip, black water at the bottom, the pump standing in it and its pipe running off.
        c.Ellipse(0, 5, 24, 15, InteriorPalette.Concrete.Dark);
        c.Ellipse(1, 5, 22, 14, InteriorPalette.Concrete.Light);
        c.Ellipse(3, 7, 18, 10, InteriorPalette.Concrete.Deep);
        c.Ellipse(4, 9, 16, 8, Hex(0x14222a));
        c.Rect(6, 13, 7, 1, Hex(0x4a7a8a));
        c.Rect(14, 15, 3, 1, Hex(0x3a6a7a));
        c.Part(8, 6, 8, 8, InteriorMat.From(Hex(0x3a6a58)));
        c.Part(9, 2, 6, 5, InteriorPalette.DarkSteel);
        c.Rect(10, 3, 4, 1, InteriorPalette.Steel.Hi);
        c.Part(14, 3, 8, 3, InteriorPalette.Steel);
        c.Part(20, 3, 3, 9, InteriorPalette.Steel);
        c.Line(10, 2, 3, 3, InteriorPalette.Rubber.Mid);
        c.Line(3, 3, 1, 8, InteriorPalette.Rubber.Mid);
        c.Dust(0, 0, 24, 20, r, 0.25f);
    }
}
