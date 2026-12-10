namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the furniture of the sixth round: pawn shop and tattoo parlor fittings, bakery and laundromat equipment, bank and post office counters, fire station gear, a school gym, light fixtures and flour and lint on the floor.</summary>
internal static partial class SeventhDecor
{
    /// <summary>The painter of every prop in this class by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["pawn_cage_counter"] = PawnCageCounter,
        ["pawn_case"] = PawnCase,
        ["tattoo_station"] = TattooStation,
        ["tattoo_chair"] = TattooChair,
        ["flash_art_wall"] = FlashArtWall,
        ["bread_slicer"] = BreadSlicer,
        ["cake_tower"] = CakeTower,
        ["proofing_rack"] = ProofingRack,
        ["dough_mixer"] = DoughMixer,
        ["front_loader_bank"] = FrontLoaderBank,
        ["coin_change_machine"] = CoinChange,
        ["folding_rack"] = FoldingRack,
        ["deposit_wall"] = DepositWall,
        ["night_deposit"] = NightDeposit,
        ["parcel_counter"] = ParcelCounter,
        ["pigeonhole_boxes"] = PigeonholeBoxes,
        ["mail_cart"] = MailCart,
        ["turnout_rack"] = TurnoutRack,
        ["hose_reel"] = HoseReel,
        ["alarm_panel"] = AlarmPanel,
        ["bleachers"] = Bleachers,
        ["vault_horse"] = VaultHorse,
        ["ball_rack"] = BallRack,
        ["mat_stack"] = MatStack,
        ["scoreboard"] = Scoreboard,
        ["pendant_lamps"] = PendantLamps,
        ["fluorescent_strip"] = FluorescentStrip,
        ["rates_board"] = RatesBoard,
        ["floor_flour"] = FloorFlour,
        ["floor_lint"] = FloorLint,
    };

    /// <summary>The decals that fade into the floor and are painted without a dark outline.</summary>
    public static readonly HashSet<string> Soft = ["floor_flour", "floor_lint"];

    private static Color Hex(int rgb)
        => InteriorPalette.Hex(rgb);

    public static void PawnCageCounter(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 24, 64, 20, wood);
        c.Rect(2, 26, 60, 2, wood.Light);
        for (int x = 4; x < 60; x += 5)
        {
            c.Rect(x, 4, 1, 20, InteriorPalette.DarkSteel.Mid);
        }

        c.Rect(2, 2, 60, 3, InteriorPalette.DarkSteel.Dark);
        c.Rect(2, 14, 60, 1, InteriorPalette.DarkSteel.Mid);
        c.Rect(26, 12, 12, 12, Hex(0x1a1418));
        c.Rect(28, 14, 8, 6, wood.Dark);
        c.Part(46, 20, 12, 4, InteriorPalette.Brass);
        c.Rect(6, 28, 16, 12, wood.Dark);
        c.Dust(0, 0, 64, 44, r, 0.3f);
    }

    public static void PawnCase(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 14, 44, 20, wood);
        c.Part(2, 6, 40, 12, InteriorPalette.Glass);
        c.Rect(4, 8, 36, 1, Hex(0xd8ecf4));
        Color[] gems = [Hex(0xe8c040), Hex(0xd8d8e0), Hex(0xc03a4a), Hex(0x3a78c8)];
        for (int i = 0; i < 6; i++)
        {
            c.Rect(5 + (i * 6), 12, 4, 3, gems[(i + r.RandiRange(0, 3)) % gems.Length]);
            c.Set(6 + (i * 6), 12, Hex(0xffffff));
        }

        c.Rect(4, 24, 36, 2, wood.Dark);
        c.Dust(0, 0, 44, 34, r, 0.3f);
    }

    public static void TattooStation(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        c.Part(0, 20, 44, 26, InteriorPalette.DarkSteel);
        c.Rect(2, 22, 40, 2, steel.Light);
        c.Part(4, 8, 14, 12, InteriorPalette.Glass);
        c.Rect(20, 4, 3, 18, steel.Mid);
        c.Line(21, 6, 34, 4, steel.Mid, 1);
        c.Rect(32, 4, 4, 4, Hex(0xe8e0c0));
        for (int i = 0; i < 4; i++)
        {
            Color ink = Hex(i % 2 == 0 ? 0x1a1a22 : 0xb8302a);
            c.Rect(26 + (i * 4), 24, 3, 4, ink);
            c.Rect(26 + (i * 4), 23, 3, 1, Hex(0xe8e8e8));
        }

        c.Rect(4, 32, 36, 1, InteriorPalette.DarkSteel.Dark);
        c.Dust(0, 0, 44, 46, r, 0.25f);
    }

    public static void TattooChair(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat vinyl = InteriorMat.Hex(r.Randf() < 0.5f ? 0x2a2a34 : 0x6a2a30);
        c.Part(8, 26, 20, 8, vinyl);
        c.Part(2, 6, 10, 28, vinyl);
        c.Part(8, 22, 26, 6, vinyl);
        c.Rect(28, 28, 6, 6, vinyl.Dark);
        c.Rect(16, 34, 4, 4, InteriorPalette.DarkSteel.Mid);
        c.Part(8, 38, 18, 2, InteriorPalette.DarkSteel);
        c.Rect(30, 14, 4, 12, InteriorPalette.Steel.Mid);
        c.Rect(26, 12, 10, 3, vinyl.Light);
        c.Dust(0, 0, 36, 40, r, 0.25f);
    }

    public static void FlashArtWall(PixelCanvas c, RandomNumberGenerator r)
    {
        Color[] inks = [Hex(0xb8302a), Hex(0x2a4a8a), Hex(0x1a1a22), Hex(0x3a7a3a), Hex(0xc8902a)];
        for (int i = 0; i < 6; i++)
        {
            int x = 1 + ((i % 3) * 15);
            int y = 1 + ((i / 3) * 17);
            c.Rect(x, y, 13, 15, Hex(0xe8e0c8));
            c.Rect(x, y, 13, 1, Hex(0xf8f0d8));
            c.Rect(x + 12, y, 1, 15, Hex(0xb8b098));
            Color ink = inks[(i + r.RandiRange(0, 4)) % inks.Length];
            c.Ellipse(x + 3, y + 3, 7, 7, ink);
            c.Rect(x + 6, y + 2, 1, 10, ink);
            c.Rect(x + 3, y + 12, 7, 1, ink.Shadowed(0.2f));
            c.Set(x + 6, y, Hex(0x6a6a70));
        }
    }

    public static void BreadSlicer(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 22, 40, 20, InteriorPalette.DarkSteel);
        c.Part(4, 8, 24, 16, InteriorPalette.Steel);
        c.Rect(8, 10, 16, 10, Hex(0x1a1418));
        for (int x = 10; x < 24; x += 3)
        {
            c.Rect(x, 11, 1, 8, InteriorPalette.Steel.Light);
        }

        c.Rect(30, 14, 6, 10, InteriorPalette.Steel.Mid);
        c.Rect(31, 16, 4, 2, Hex(0xb83a34));
        c.Part(4, 36, 20, 4, InteriorPalette.Cardboard);
        c.Dots(2, 24, 30, 16, Hex(0xd8b878), 14, r);
        c.Dust(0, 0, 40, 42, r, 0.3f);
    }

    public static void CakeTower(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        c.Part(14, 34, 12, 4, steel);
        c.Rect(19, 8, 2, 28, steel.Mid);
        for (int i = 0; i < 3; i++)
        {
            int y = 10 + (i * 10);
            int w = 36 - (i * 4);
            c.Ellipse(20 - (w / 2), y + 4, w, 6, InteriorPalette.Glass.Mid);
            c.Rect(20 - (w / 2) + 4, y, w - 8, 6, Hex(i % 2 == 0 ? 0xe8c8d0 : 0xd8b078));
            c.Rect(20 - (w / 2) + 4, y, w - 8, 1, Hex(0xf8f0e8));
            c.Set(20 - 3 + i, y - 1, Hex(0xc03a4a));
        }

        c.Rect(18, 0, 4, 8, InteriorPalette.Glass.Light);
        c.Dust(0, 0, 40, 40, r, 0.2f);
    }

    public static void ProofingRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        c.Rect(1, 2, 2, 60, steel.Mid);
        c.Rect(33, 2, 2, 60, steel.Mid);
        for (int row = 0; row < 5; row++)
        {
            int y = 8 + (row * 11);
            c.Rect(1, y + 8, 34, 2, steel.Dark);
            c.Ellipse(5, y + 1, 10, 8, Hex(0xe0c898));
            c.Ellipse(19, y + 2, 10, 7, Hex(0xd8b878));
            c.Rect(7, y + 2, 5, 1, Hex(0xf0e0b8));
        }

        c.Rect(0, 60, 36, 3, InteriorPalette.DarkSteel.Dark);
        c.Rect(2, 62, 4, 2, InteriorPalette.Rubber.Deep);
        c.Rect(30, 62, 4, 2, InteriorPalette.Rubber.Deep);
        c.Dust(0, 0, 36, 64, r, 0.25f);
    }

    public static void DoughMixer(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.Hex(InteriorPalette.Pick(r, [0x8a8ea0, 0xb8b4a4, 0x6a8a8e]));
        InteriorMat steel = InteriorPalette.Steel;

        // A floor mixer: a foot, a column at the back, the arm that reaches over, the beater and the bowl on its cradle with dough heaped in it.
        c.Part(2, 39, 31, 5, InteriorPalette.DarkSteel);
        c.Part(23, 8, 9, 32, body);
        c.Round(5, 1, 28, 11, body);
        c.Rect(7, 3, 24, 1, body.Hi);
        c.Rect(26, 14, 3, 2, InteriorPalette.Hex(0xb83a34));
        c.Rect(26, 18, 3, 2, InteriorPalette.Hex(0x3a8a4a));
        c.Part(9, 11, 7, 4, InteriorPalette.DarkSteel);
        c.Line(12, 15, 12, 21, steel.Light);
        c.Line(10, 19, 14, 23, steel.Mid);
        c.Part(18, 30, 7, 3, InteriorPalette.DarkSteel);
        c.Polygon([new(1, 23), new(23, 23), new(21, 33), new(17, 37), new(7, 37), new(3, 33)], steel.Mid);
        c.Line(3, 25, 5, 33, steel.Hi);
        c.Line(20, 25, 18, 34, steel.Dark);
        c.Ellipse(0, 20, 24, 6, steel.Deep);
        c.Ellipse(1, 20, 22, 5, steel.Light);
        c.Ellipse(3, 21, 18, 3, InteriorPalette.Hex(0xe8d4a4));
        c.Ellipse(11, 19, 9, 4, InteriorPalette.Hex(0xe8d4a4));
        c.Rect(13, 19, 4, 1, InteriorPalette.Hex(0xf4e8c8));
        c.Rect(7, 37, 10, 2, steel.Dark);
        c.Dust(0, 0, 34, 44, r, 0.3f);
    }

    public static void FrontLoaderBank(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 3; i++)
        {
            int x = i * 27;
            InteriorMat body = InteriorMat.Hex(i == 1 ? 0xc8ccd4 : 0xdcdce0);
            c.Part(x, 6, 26, 50, body);
            c.Rect(x + 2, 9, 22, 6, InteriorPalette.DarkSteel.Mid);
            c.Set(x + 5, 12, Hex(0x58c878));
            c.Set(x + 8, 12, Hex(0xe8c040));
            c.Ellipse(x + 3, 20, 20, 20, InteriorPalette.Steel.Dark);
            c.Ellipse(x + 5, 22, 16, 16, InteriorPalette.Glass.Dark);
            c.Ellipse(x + 7, 24, 12, 12, r.Randf() < 0.5f ? Hex(0x6a8ab0) : Hex(0xb08a6a));
            c.Rect(x + 8, 25, 3, 1, Hex(0xe8f4fc));
        }

        c.Rect(0, 54, 80, 3, InteriorPalette.DarkSteel.Dark);
        c.Dust(0, 0, 80, 56, r, 0.25f);
    }

    public static void CoinChange(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.Hex(0x4a6a9a);
        c.Part(0, 0, 24, 50, body);
        c.Part(3, 4, 18, 10, InteriorPalette.DarkSteel);
        c.Rect(5, 6, 14, 6, Hex(0x58c878));
        c.Rect(5, 8, 10, 1, Hex(0x1a1418));
        for (int i = 0; i < 4; i++)
        {
            c.Rect(5 + (i * 4), 18, 3, 3, InteriorPalette.Steel.Light);
        }

        c.Part(4, 26, 16, 6, InteriorPalette.Brass);
        c.Rect(7, 28, 10, 2, Hex(0x1a1418));
        c.Part(5, 38, 14, 8, InteriorPalette.DarkSteel);
        c.Rect(8, 41, 8, 2, Hex(0x1a1418));
        c.Dust(0, 0, 24, 50, r, 0.3f);
    }

    public static void FoldingRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 24, 44, 8, wood);
        c.Rect(3, 32, 3, 8, wood.Dark);
        c.Rect(38, 32, 3, 8, wood.Dark);
        c.Rect(2, 36, 40, 1, wood.Dark);
        Color[] cloth = [Hex(0xd8d4c8), Hex(0x6a8ab0), Hex(0xc87a6a), Hex(0xe0c870), Hex(0x7aa070)];
        for (int i = 0; i < 4; i++)
        {
            int stack = 16 - (i % 2 * 2);
            c.Rect(3 + (i * 10), stack, 9, 24 - stack, cloth[(i + r.RandiRange(0, 4)) % cloth.Length]);
            c.Rect(3 + (i * 10), stack, 9, 1, Hex(0xf8f4f0));
        }

        c.Rect(2, 2, 2, 22, InteriorPalette.Steel.Mid);
        c.Rect(2, 2, 40, 2, InteriorPalette.Steel.Mid);
        c.Rect(40, 2, 2, 22, InteriorPalette.Steel.Mid);
        c.Dust(0, 0, 44, 40, r, 0.25f);
    }

    public static void DepositWall(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorMat.Hex(0x7a8088);
        c.Part(0, 0, 64, 60, steel);
        c.Ellipse(14, 10, 36, 36, InteriorPalette.DarkSteel.Dark);
        c.Ellipse(16, 12, 32, 32, steel.Light);
        c.Ellipse(20, 16, 24, 24, InteriorPalette.DarkSteel.Mid);
        c.Ellipse(24, 20, 16, 16, steel.Mid);
        c.Rect(31, 14, 2, 28, InteriorPalette.DarkSteel.Dark);
        c.Rect(18, 27, 28, 2, InteriorPalette.DarkSteel.Dark);
        c.Ellipse(29, 25, 6, 6, InteriorPalette.Brass.Mid);
        c.Set(30, 26, InteriorPalette.Brass.Hi);
        for (int i = 0; i < 5; i++)
        {
            c.Rect(4, 8 + (i * 10), 6, 3, InteriorPalette.DarkSteel.Dark);
            c.Rect(54, 8 + (i * 10), 6, 3, InteriorPalette.DarkSteel.Dark);
        }

        c.Rect(0, 56, 64, 4, InteriorPalette.DarkSteel.Dark);
        c.Dust(0, 0, 64, 60, r, 0.25f);
    }

    public static void NightDeposit(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        c.Part(0, 0, 20, 34, steel);
        c.Part(3, 4, 14, 8, InteriorPalette.DarkSteel);
        c.Rect(5, 7, 10, 2, Hex(0x1a1418));
        c.Part(3, 16, 14, 12, InteriorPalette.DarkSteel);
        c.Rect(5, 18, 10, 6, steel.Dark);
        c.Rect(8, 20, 4, 1, InteriorPalette.Brass.Mid);
        c.Set(10, 30, Hex(0xb83a34));
        c.Rect(2, 32, 16, 2, InteriorPalette.DarkSteel.Dark);
        c.Dust(0, 0, 20, 34, r, 0.25f);
    }

    public static void ParcelCounter(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0x7a5a3a);
        c.Part(0, 16, 56, 24, wood);
        c.Rect(2, 18, 52, 2, wood.Light);
        c.Part(6, 8, 18, 10, InteriorPalette.Steel);
        c.Rect(8, 10, 14, 4, Hex(0x58c878));
        c.Part(30, 6, 14, 12, InteriorPalette.Cardboard);
        c.Rect(32, 12, 10, 1, InteriorPalette.Cardboard.Dark);
        c.Rect(46, 12, 6, 6, Hex(0xe8e0c8));
        c.Rect(47, 10, 4, 3, Hex(0xb83a34));
        c.Rect(4, 24, 48, 1, wood.Dark);
        c.Rect(10, 28, 14, 8, wood.Dark);
        c.Rect(32, 28, 14, 8, wood.Dark);
        c.Dust(0, 0, 56, 40, r, 0.3f);
    }

    public static void PigeonholeBoxes(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat brass = InteriorMat.Hex(0x9a8a58);
        c.Part(0, 0, 56, 62, brass);
        for (int row = 0; row < 8; row++)
        {
            for (int col = 0; col < 7; col++)
            {
                int x = 2 + (col * 7);
                int y = 3 + (row * 7);
                c.Rect(x, y, 6, 6, brass.Dark);
                c.Rect(x, y, 6, 1, brass.Light);
                c.Set(x + 4, y + 3, Hex(0x1a1418));
                if (r.Randf() < 0.2f)
                {
                    c.Rect(x + 1, y + 1, 3, 2, Hex(0xe8e0c8));
                }
            }
        }

        c.Rect(0, 58, 56, 4, brass.Deep);
        c.Dust(0, 0, 56, 62, r, 0.3f);
    }

    public static void MailCart(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat canvas = InteriorMat.Hex(0x4a5a7a);
        c.Part(2, 10, 30, 16, canvas);
        c.Rect(4, 8, 26, 3, canvas.Light);
        for (int i = 0; i < 5; i++)
        {
            c.Rect(5 + (i * 5), 4 + (i % 2 * 2), 4, 6, Hex(i % 2 == 0 ? 0xe8e0c8 : 0xc8b890));
        }

        c.Rect(2, 26, 30, 2, InteriorPalette.DarkSteel.Mid);
        c.Rect(30, 4, 2, 24, InteriorPalette.Steel.Mid);
        c.Ellipse(4, 28, 5, 4, InteriorPalette.Rubber.Deep);
        c.Ellipse(24, 28, 5, 4, InteriorPalette.Rubber.Deep);
        c.Dust(0, 0, 34, 32, r, 0.25f);
    }

    public static void TurnoutRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        c.Rect(0, 0, 52, 4, steel.Dark);
        c.Rect(0, 0, 3, 60, steel.Mid);
        c.Rect(49, 0, 3, 60, steel.Mid);
        for (int i = 0; i < 3; i++)
        {
            int x = 6 + (i * 15);
            c.Part(x, 6, 12, 8, InteriorMat.Hex(0xc8a428));
            c.Rect(x + 2, 10, 8, 1, Hex(0xe8e0c0));
            c.Part(x - 1, 14, 14, 28, InteriorMat.Hex(r.Randf() < 0.5f ? 0x3a3a34 : 0x6a5a30));
            c.Rect(x + 1, 22, 10, 2, Hex(0xd8d4a8));
            c.Rect(x + 1, 34, 10, 2, Hex(0xd8d4a8));
            c.Rect(x + 2, 42, 4, 14, InteriorMat.Hex(0x2a2a30).Mid);
            c.Rect(x + 8, 42, 4, 14, InteriorMat.Hex(0x2a2a30).Mid);
            c.Rect(x + 1, 56, 6, 3, InteriorPalette.Rubber.Mid);
            c.Rect(x + 8, 56, 6, 3, InteriorPalette.Rubber.Mid);
        }

        c.Dust(0, 0, 52, 60, r, 0.25f);
    }

    public static void HoseReel(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat red = InteriorMat.Hex(0xb02a24);
        c.Part(0, 4, 36, 36, red);
        c.Ellipse(4, 8, 28, 28, InteriorPalette.DarkSteel.Dark);
        c.Ellipse(6, 10, 24, 24, Hex(0xc8c0a0));
        c.Ellipse(9, 13, 18, 18, Hex(0xb0a888));
        c.Ellipse(13, 17, 10, 10, InteriorPalette.DarkSteel.Mid);
        c.Ellipse(16, 20, 4, 4, InteriorPalette.Steel.Light);
        for (int i = 0; i < 3; i++)
        {
            c.Ellipse(7 + i, 11 + i, 22 - (i * 2), 22 - (i * 2), Hex(i % 2 == 0 ? 0xd8d0b0 : 0xa09878).WithAlpha(0.35f));
        }

        c.Rect(26, 32, 6, 6, InteriorPalette.Brass.Mid);
        c.Rect(2, 38, 32, 2, red.Dark);
        c.Dust(0, 0, 36, 40, r, 0.25f);
    }

    public static void AlarmPanel(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 20, 24, InteriorMat.Hex(0xa82a24));
        c.Part(3, 3, 14, 7, InteriorPalette.DarkSteel);
        c.Rect(5, 5, 10, 3, Hex(0x58c878));
        c.Ellipse(6, 13, 8, 8, Hex(0xe8e0d0));
        c.Ellipse(8, 15, 4, 4, Hex(0xc03a34));
        c.Set(4, 21, Hex(0xe8c040));
    }

    public static void Bleachers(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0x9a7a4a);
        for (int row = 0; row < 4; row++)
        {
            int y = 12 + (row * 10);
            c.Part(row * 4, y, 80 - (row * 8), 8, wood);
            c.Rect((row * 4) + 2, y + 3, 76 - (row * 8), 1, wood.Dark);
            c.Rect((row * 4) + 2, y + 8, 3, 8, InteriorPalette.DarkSteel.Mid);
            c.Rect(75 - (row * 8), y + 8, 3, 8, InteriorPalette.DarkSteel.Mid);
        }

        c.Rect(0, 8, 2, 48, InteriorPalette.Steel.Mid);
        c.Rect(78, 8, 2, 48, InteriorPalette.Steel.Mid);
        c.Rect(0, 8, 80, 2, InteriorPalette.Steel.Mid);
        c.Rect(0, 12, 80, 1, InteriorPalette.Steel.Light);
        c.Dust(0, 0, 80, 56, r, 0.25f);
    }

    public static void VaultHorse(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat leather = InteriorMat.Hex(0x9a4a30);
        c.Part(4, 8, 32, 14, leather);
        c.Rect(6, 10, 28, 2, leather.Light);
        c.Rect(8, 22, 3, 8, InteriorPalette.Steel.Mid);
        c.Rect(29, 22, 3, 8, InteriorPalette.Steel.Mid);
        c.Part(6, 28, 6, 2, InteriorPalette.DarkSteel);
        c.Part(27, 28, 6, 2, InteriorPalette.DarkSteel);
        c.Rect(2, 12, 3, 6, leather.Dark);
        c.Dust(0, 0, 40, 30, r, 0.25f);
    }

    public static void BallRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        c.Rect(2, 18, 26, 2, steel.Mid);
        c.Rect(2, 18, 2, 14, steel.Mid);
        c.Rect(26, 18, 2, 14, steel.Mid);
        c.Rect(2, 30, 26, 3, steel.Dark);
        for (int i = 0; i < 4; i++)
        {
            Color tone = Hex(i % 2 == 0 ? 0xd8602a : 0xc8c8d0);
            c.Ellipse(3 + (i * 6), 11, 7, 7, tone);
            c.Rect(5 + (i * 6), 13 + (i % 2), 3, 1, Hex(0x2a1a14));
        }

        c.Ellipse(6, 20, 8, 8, Hex(0xd8602a));
        c.Rect(9, 24, 3, 1, Hex(0x2a1a14));
        c.Ellipse(15, 22, 8, 8, Hex(0xe8e0d0));
        c.Dust(0, 0, 30, 34, r, 0.2f);
    }

    public static void MatStack(PixelCanvas c, RandomNumberGenerator r)
    {
        Color[] tones = [Hex(0x3a6aa8), Hex(0x2a8a5a), Hex(0xb83a34), Hex(0x3a6aa8)];
        for (int i = 0; i < 4; i++)
        {
            int y = 3 + (i * 5);
            c.Part(i % 2 * 2, y, 42 - (i % 2 * 2), 6, InteriorMat.From(tones[i]));
            c.Rect(3, y + 2, 36, 1, tones[i].Lightened(0.2f));
        }

        c.Rect(36, 14, 4, 8, InteriorPalette.Brass.Mid);
        c.Dust(0, 0, 44, 26, r, 0.25f);
    }

    public static void Scoreboard(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 56, 30, InteriorPalette.DarkSteel);
        c.Rect(3, 3, 50, 24, Hex(0x14161c));
        PixelText.Draw(c, "HOME", 6, 5, Hex(0xe8e8e8));
        PixelText.Draw(c, "AWAY", 33, 5, Hex(0xe8e8e8));
        Color glow = Hex(0xff5a30);
        PixelText.Draw(c, (r.RandiRange(0, 9) + (r.RandiRange(0, 3) * 10)).ToString(System.Globalization.CultureInfo.InvariantCulture), 9, 14, glow, 2);
        PixelText.Draw(c, (r.RandiRange(0, 9) + (r.RandiRange(0, 3) * 10)).ToString(System.Globalization.CultureInfo.InvariantCulture), 36, 14, glow, 2);
        c.Rect(27, 5, 1, 20, Hex(0x3a3a44));
    }

    public static void PendantLamps(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Rect(0, 0, 44, 2, InteriorPalette.DarkSteel.Dark);
        Color[] shades = [Hex(0xc8a038), Hex(0x3a7a58), Hex(0xb83a34), Hex(0xd8d4c0)];
        Color shade = shades[r.RandiRange(0, shades.Length - 1)];
        for (int i = 0; i < 3; i++)
        {
            int x = 4 + (i * 14);
            c.Rect(x + 5, 2, 1, 8, Hex(0x2a2630));
            c.Polygon([new(x, 16), new(x + 3, 9), new(x + 8, 9), new(x + 11, 16)], shade);
            c.Rect(x + 2, 10, 2, 5, shade.Lightened(0.25f));
            c.Rect(x, 16, 12, 1, shade.Shadowed(0.3f));
            c.Rect(x + 3, 17, 6, 2, Hex(0xf0e0a8));
        }
    }

    public static void FluorescentStrip(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Rect(0, 0, 48, 6, InteriorPalette.Steel.Mid);
        c.Rect(0, 0, 48, 1, InteriorPalette.Steel.Light);
        c.Rect(1, 2, 46, 3, Hex(0xdcdcd0));
        c.Rect(2, 2, 44, 1, Hex(0xf4f4ec));
        if (r.Randf() < 0.35f)
        {
            c.Rect(14 + r.RandiRange(0, 12), 2, 8, 3, Hex(0x6a6a64));
        }

        c.Rect(4, 6, 2, 2, InteriorPalette.DarkSteel.Mid);
        c.Rect(42, 6, 2, 2, InteriorPalette.DarkSteel.Mid);
    }

    public static void RatesBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 48, 32, InteriorMat.Hex(0x1e2a22));
        c.Rect(2, 2, 44, 28, Hex(0x14201a));
        PixelText.Draw(c, "RATES", 4, 4, Hex(0xe8e0b0));
        for (int row = 0; row < 3; row++)
        {
            c.Rect(4, 14 + (row * 6), 18, 1, Hex(0x8a9a88));
            PixelText.Draw(c, $"{r.RandiRange(1, 9)}.{r.RandiRange(0, 9)}{r.RandiRange(0, 9)}", 28, 12 + (row * 6), Hex(0x78e098));
        }
    }

    public static void FloorFlour(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 70; i++)
        {
            int x = (int)(c.Width * (0.5f + (r.Randfn(0f, 0.22f))));
            int y = (int)(c.Height * (0.5f + (r.Randfn(0f, 0.25f))));
            if (x >= 0 && y >= 0 && x < c.Width && y < c.Height)
            {
                c.Set(x, y, Hex(0xf0ece0).WithAlpha(r.RandfRange(0.3f, 0.8f)));
            }
        }

        c.Line(8, c.Height - 4, c.Width - 8, c.Height / 2, Hex(0xd8d0bc).WithAlpha(0.5f), 1);
    }

    public static void FloorLint(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 24; i++)
        {
            int x = r.RandiRange(2, c.Width - 3);
            int y = r.RandiRange(2, c.Height - 3);
            Color tone = Hex(r.Randf() < 0.5f ? 0xc8c4b8 : 0x9a96a0).WithAlpha(r.RandfRange(0.5f, 0.9f));
            c.Rect(x, y, r.RandiRange(1, 3), 1, tone);
        }
    }
}
