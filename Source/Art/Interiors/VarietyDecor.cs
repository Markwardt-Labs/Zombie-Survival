namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the home, office, shop and bar furniture added by the variety pass: mirrors, toy shelves, television sets, big plants, curtains, cubicles, whiteboards, reception desks, pool tables, mannequins and market crates.</summary>
internal static class VarietyDecor
{
    /// <summary>The painter of every prop in this class by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["standing_mirror"] = StandingMirror,
        ["toy_shelf"] = ToyShelf,
        ["crt_television"] = CrtTelevision,
        ["stereo_rack"] = StereoRack,
        ["houseplant_big"] = HouseplantBig,
        ["hanging_plant"] = HangingPlant,
        ["curtains"] = Curtains,
        ["kids_drawings"] = KidsDrawings,
        ["high_chair"] = HighChair,
        ["recliner"] = Recliner,
        ["bean_bag"] = BeanBag,
        ["cubicle_wall"] = CubicleWall,
        ["wall_board"] = Whiteboard,
        ["brew_station"] = CoffeeStation,
        ["seat_row"] = WaitingChairs,
        ["front_desk"] = ReceptionDesk,
        ["pin_board"] = PinBoard,
        ["map_wall"] = MapWall,
        ["beer_taps"] = BeerTaps,
        ["dart_cabinet"] = Dartboard,
        ["billiard_table"] = PoolTable,
        ["bottle_wall"] = BottleWall,
        ["shop_mannequin"] = ShopMannequin,
        ["hat_stand"] = HatStand,
        ["produce_crates"] = ProduceCrates,
        ["bakery_display"] = BakeryDisplay,
    };

    private static readonly Color terracotta = InteriorPalette.Hex(0xa8603e);

    public static void StandingMirror(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(1, 53, 8, 5, wood);
        c.Part(13, 53, 8, 5, wood);
        c.Part(1, 1, 20, 54, wood);
        c.Rect(4, 4, 14, 48, InteriorPalette.Hex(0x9ab4c0));
        c.Rect(4, 4, 14, 8, InteriorPalette.Hex(0xb4cad4));
        c.Line(6, 20, 14, 6, InteriorPalette.Hex(0xdceaf0), 1);
        c.Line(8, 40, 16, 26, InteriorPalette.Hex(0xc4d8e0), 1);
        if (r.Randf() < 0.5f)
        {
            c.Line(11, 6, 8, 20, InteriorPalette.Hex(0x4a5860), 1);
            c.Line(8, 20, 13, 30, InteriorPalette.Hex(0x4a5860), 1);
            c.Line(8, 20, 5, 25, InteriorPalette.Hex(0x4a5860), 1);
        }

        c.Dust(0, 0, 22, 58, r, 0.25f);
    }

    public static void ToyShelf(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xb89a5a), InteriorPalette.Hex(0xc8c0a8), InteriorPalette.Hex(0x7a9ab0)]));
        c.Part(0, 0, 44, 46, wood);
        for (int row = 0; row < 3; row++)
        {
            int y = 3 + (row * 14);
            c.Rect(3, y, 38, 11, InteriorPalette.Hex(0x2a2226));
            c.Rect(3, y + 11, 38, 2, wood.Dark);
            int x = 4;
            while (x < 38)
            {
                Color toy = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
                int w = r.RandiRange(4, 8);
                int h = r.RandiRange(4, 9);
                if (r.Randf() < 0.3f)
                {
                    c.Ellipse(x, y + 11 - h, w, h, toy);
                }
                else
                {
                    c.Rect(x, y + 11 - h, w, h, toy);
                    c.Rect(x, y + 11 - h, w, 1, toy.Highlighted(0.3f));
                }

                x += w + 1;
            }
        }

        c.Grime(0, 0, 44, 46, r, 0.1f, 0.07f);
    }

    public static void CrtTelevision(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 26, 32, 14, wood);
        c.Rect(5, 29, 12, 8, wood.Dark);
        c.Rect(19, 29, 12, 8, wood.Dark);
        c.Knob(10, 32, InteriorPalette.Brass.Mid);
        c.Knob(24, 32, InteriorPalette.Brass.Mid);
        c.Part(4, 2, 28, 25, InteriorPalette.Plastic);
        c.Rect(7, 5, 17, 17, InteriorPalette.Hex(0x1a2428));
        c.Rect(8, 6, 15, 15, InteriorPalette.Hex(0x222c30));
        c.Line(9, 8, 14, 7, InteriorPalette.Hex(0x4a5c60), 1);
        c.Line(9, 11, 11, 9, InteriorPalette.Hex(0x3a4a50), 1);
        c.Knob(26, 7, InteriorPalette.Steel.Light);
        c.Knob(26, 13, InteriorPalette.Steel.Light);
        c.Rect(26, 19, 4, 1, InteriorPalette.Plastic.Light);
        c.Rect(14, 0, 1, 3, InteriorPalette.Steel.Mid);
        c.Rect(21, 0, 1, 3, InteriorPalette.Steel.Mid);
        c.Dust(0, 0, 36, 40, r, 0.3f);
    }

    public static void StereoRack(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 38, 50, InteriorPalette.Plastic);
        for (int i = 0; i < 4; i++)
        {
            int y = 4 + (i * 11);
            c.Part(3, y, 32, 9, InteriorPalette.Steel);
            c.Rect(5, y + 3, 10, 3, InteriorPalette.Hex(0x1a2024));
            c.Knob(20, y + 3, InteriorPalette.Steel.Hi);
            c.Knob(26, y + 3, InteriorPalette.Steel.Hi);
            c.Set(31, y + 3, i % 2 == 0 ? InteriorPalette.Hex(0x58a058) : InteriorPalette.Hex(0xa05048));
        }

        c.Dust(0, 0, 38, 50, r, 0.25f);
    }

    public static void HouseplantBig(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat pot = InteriorMat.From(terracotta);
        c.Part(8, 46, 14, 16, pot);
        c.Rect(7, 46, 16, 3, pot.Light);
        c.Rect(10, 44, 10, 3, InteriorPalette.Hex(0x3a2a22));
        c.Rect(14, 24, 2, 22, InteriorPalette.Leaf.Dark);
        bool dead = r.Randf() < 0.3f;
        for (int i = 0; i < 9; i++)
        {
            int x = Math.Min(4 + r.RandiRange(0, 18), c.Width - 9);
            int y = 3 + r.RandiRange(0, 32);
            InteriorMat leaf = dead ? InteriorMat.Hex(0x7a6a3a) : InteriorPalette.Leaf;
            c.Line(14, Math.Clamp(y + 10, 25, 40), x + 4, y + 3, leaf.Dark, 1);
            c.Ellipse(x, y, 9, 6, leaf.Dark);
            c.Ellipse(x, y, 8, 5, leaf.Mid);
            c.Rect(x + 2, y + 1, 4, 1, leaf.Light);
        }

        c.Dust(0, 0, 30, 62, r, 0.2f);
    }

    public static void HangingPlant(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Line(11, 0, 4, 10, InteriorPalette.Hex(0xb8a070), 1);
        c.Line(11, 0, 18, 10, InteriorPalette.Hex(0xb8a070), 1);
        c.Line(11, 0, 11, 10, InteriorPalette.Hex(0xb8a070), 1);
        c.Part(4, 10, 14, 8, InteriorMat.From(terracotta));
        for (int i = 0; i < 6; i++)
        {
            int x = 3 + (i * 3);
            int len = r.RandiRange(5, 11);
            c.Rect(x, 17, 2, len, InteriorPalette.Leaf.Mid);
            c.Rect(x, 17, 1, len, InteriorPalette.Leaf.Light);
            c.Set(x + 1, 17 + len, InteriorPalette.Leaf.Dark);
        }

        c.Ellipse(5, 6, 12, 6, InteriorPalette.Leaf.Mid);
    }

    public static void Curtains(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat cloth = InteriorPalette.FabricMat(r);
        c.Rect(0, 0, 40, 3, InteriorPalette.Brass.Mid);
        c.Rect(0, 0, 40, 1, InteriorPalette.Brass.Hi);
        c.Rect(7, 3, 26, 52, InteriorPalette.Hex(0x3a4650));
        c.Rect(7, 3, 26, 10, InteriorPalette.Hex(0x586670));
        foreach ((int x0, int x1) in new[] { (1, 12), (28, 39) })
        {
            for (int x = x0; x <= x1; x++)
            {
                int fold = (x - x0) % 4;
                c.Rect(x, 3, 1, 53, fold == 0 ? cloth.Light : fold == 2 ? cloth.Dark : cloth.Mid);
            }

            c.Rect(x0, 3, x1 - x0 + 1, 1, cloth.Deep);
            c.Rect(x0, 54, x1 - x0 + 1, 2, cloth.Dark);
        }

        c.Rect(2, 30, 10, 2, InteriorPalette.Hex(0xc8b070));
        c.Rect(28, 30, 10, 2, InteriorPalette.Hex(0xc8b070));
        c.Dust(0, 0, 40, 56, r, 0.25f);
    }

    public static void KidsDrawings(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 3; i++)
        {
            int x = i * 10;
            int y = r.RandiRange(0, 2);
            c.Rect(x, y, 9, 12, InteriorPalette.Hex(0xe0d8c4));
            c.Rect(x, y, 9, 1, InteriorPalette.Hex(0xf0e8d4));
            Color a = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
            Color b = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
            c.Ellipse(x + 2, y + 3, 4, 4, a);
            c.Line(x + 1, y + 9, x + 7, y + 8, b, 1);
            c.Line(x + 3, y + 7, x + 4, y + 10, b, 1);
            c.Set(x + 4, y, StreetPalette.RedLight);
        }
    }

    public static void HighChair(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 14, 14, 6, wood);
        c.Part(3, 2, 3, 14, wood);
        c.Part(3, 6, 12, 8, InteriorMat.From(InteriorPalette.Hex(0xa8c0c8)));
        c.Part(1, 12, 16, 3, InteriorPalette.Enamel);
        c.Part(2, 20, 3, 14, wood);
        c.Part(13, 20, 3, 14, wood);
        c.Rect(4, 29, 10, 1, wood.Dark);
    }

    public static void Recliner(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat cloth = InteriorPalette.FabricMat(r);
        c.Round(4, 2, 32, 22, cloth);
        c.Round(0, 14, 10, 22, cloth);
        c.Round(30, 14, 10, 22, cloth);
        c.Round(8, 20, 24, 12, cloth);
        c.Part(5, 34, 4, 6, InteriorPalette.WoodMat(r));
        c.Part(31, 34, 4, 6, InteriorPalette.WoodMat(r));
        c.Rect(10, 6, 20, 1, cloth.Hi);
        c.Rect(12, 24, 16, 1, cloth.Deep);
        c.Grime(0, 0, 40, 40, r, 0.1f, 0.08f);
        c.Dust(0, 0, 40, 40, r, 0.25f);
    }

    public static void BeanBag(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat cloth = InteriorPalette.FabricMat(r);

        // A slumped sack: a pinched tuft with its loop on top, the back standing up behind a deep hollow, and a soft belly that spreads on the floor.
        c.Rect(8, 0, 5, 2, cloth.Dark);
        c.Rect(9, 0, 3, 1, cloth.Light);
        c.Ellipse(4, 1, 14, 12, cloth.Mid);
        c.Ellipse(6, 2, 8, 7, cloth.Light);
        c.Ellipse(0, 7, 28, 13, cloth.Mid);
        c.Ellipse(0, 11, 12, 9, cloth.Mid);
        c.Ellipse(16, 10, 12, 10, cloth.Dark);
        c.Rect(3, 18, 22, 2, cloth.Dark);
        c.Ellipse(7, 7, 17, 7, cloth.Deep);
        c.Ellipse(8, 9, 16, 5, cloth.Dark);
        c.Ellipse(10, 10, 12, 4, cloth.Mid);
        c.Line(10, 2, 7, 8, cloth.Dark);
        c.Line(10, 2, 15, 8, cloth.Dark);
        c.Line(3, 12, 9, 15, cloth.Light);
        c.Line(9, 15, 19, 15, cloth.Light);
        c.Line(5, 16, 7, 19, cloth.Dark);
        c.Line(19, 16, 22, 19, cloth.Deep);
        c.Set(8, 4, cloth.Hi);
        c.Set(2, 13, cloth.Hi);
        c.Dust(0, 0, 28, 20, r, 0.2f);
    }

    public static void CubicleWall(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat panel = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x7a8a98), InteriorPalette.Hex(0x8a8a74), InteriorPalette.Hex(0x7a7a84)]));
        c.Part(0, 0, 52, 40, panel);
        c.Part(0, 38, 6, 6, InteriorPalette.DarkSteel);
        c.Part(46, 38, 6, 6, InteriorPalette.DarkSteel);
        c.Rect(2, 2, 48, 3, panel.Dark);
        for (int i = 0; i < 5; i++)
        {
            int x = 5 + (i * 9) + r.RandiRange(0, 2);
            int y = 8 + r.RandiRange(0, 16);
            Color paper = InteriorPalette.Pick(r, [InteriorPalette.Hex(0xe0dcc8), InteriorPalette.Hex(0xe0d070), InteriorPalette.Hex(0xd89a8a)]);
            c.Rect(x, y, 7, 9, paper);
            c.Rect(x + 1, y + 3, 5, 1, paper.Shadowed(0.3f));
            c.Rect(x + 1, y + 5, 4, 1, paper.Shadowed(0.3f));
            c.Set(x + 3, y, InteriorPalette.Hex(0xb04038));
        }

        c.Dust(0, 0, 52, 44, r, 0.25f);
    }

    public static void Whiteboard(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 54, 34, InteriorPalette.Steel);
        c.Rect(3, 3, 48, 25, InteriorPalette.Hex(0xe4e6e2));
        c.Rect(3, 3, 48, 1, InteriorPalette.Hex(0xf4f6f2));
        for (int i = 0; i < 5; i++)
        {
            Color ink = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x3a5aa8), InteriorPalette.Hex(0xa83a34), InteriorPalette.Hex(0x2a2a30)]);
            c.Line(6, 7 + (i * 4), 6 + r.RandiRange(14, 36), 7 + (i * 4) + r.RandiRange(-1, 1), ink, 1);
        }

        c.Rect(4, 29, 46, 3, InteriorPalette.Steel.Dark);
        c.Rect(10, 29, 5, 2, InteriorPalette.Hex(0xa83a34));
        c.Rect(18, 29, 5, 2, InteriorPalette.Hex(0x3a5aa8));
        c.Dust(0, 0, 54, 34, r, 0.25f);
    }

    public static void CoffeeStation(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 16, 44, 24, wood);
        c.Rect(3, 19, 18, 18, wood.Dark);
        c.Rect(23, 19, 18, 18, wood.Dark);
        c.Knob(18, 26, InteriorPalette.Brass.Mid);
        c.Knob(24, 26, InteriorPalette.Brass.Mid);
        c.Part(0, 13, 44, 5, InteriorPalette.Enamel);
        c.Part(4, 1, 14, 13, InteriorPalette.Plastic);
        c.Rect(7, 8, 8, 4, InteriorPalette.Hex(0x4a3028));
        c.Set(14, 3, InteriorPalette.Hex(0xa83a34));
        for (int i = 0; i < 3; i++)
        {
            c.Part(24 + (i * 6), 7, 5, 6, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.LabelColors)));
        }

        c.Grime(0, 0, 44, 40, r, 0.1f, 0.07f);
    }

    public static void WaitingChairs(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat seat = InteriorPalette.FabricMat(r);
        c.Part(0, 21, 56, 4, InteriorPalette.DarkSteel);
        for (int i = 0; i < 3; i++)
        {
            int x = 2 + (i * 18);
            c.Round(x, 2, 16, 12, seat);
            c.Round(x, 12, 16, 8, seat);
            c.Rect(x + 3, 19, 2, 7, InteriorPalette.DarkSteel.Mid);
            c.Rect(x + 11, 19, 2, 7, InteriorPalette.DarkSteel.Mid);
        }

        c.Dust(0, 0, 56, 26, r, 0.25f);
    }

    public static void ReceptionDesk(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 14, 80, 28, wood);
        for (int x = 6; x < 76; x += 14)
        {
            c.Rect(x, 19, 11, 20, wood.Dark);
            c.Rect(x, 19, 11, 1, wood.Deep);
        }

        c.Part(0, 10, 80, 6, InteriorMat.From(InteriorPalette.Hex(0x8a8a8c)));
        c.Part(8, 2, 10, 9, InteriorPalette.Plastic);
        c.Rect(10, 4, 6, 4, InteriorPalette.Hex(0x1a2428));
        c.Part(30, 6, 8, 5, InteriorPalette.Brass);
        c.Set(33, 5, InteriorPalette.Brass.Hi);
        c.Part(50, 4, 14, 7, InteriorPalette.Plastic);
        c.Rect(64, 8, 12, 2, InteriorPalette.Hex(0xd8d0b8));
        c.Dust(0, 0, 80, 42, r, 0.3f);
    }

    public static void PinBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 44, 32, InteriorMat.From(InteriorPalette.Hex(0x5a4030)));
        c.Rect(3, 3, 38, 26, InteriorPalette.Hex(0xa8825a));
        for (int i = 0; i < 6; i++)
        {
            int x = 4 + ((i % 3) * 12) + r.RandiRange(0, 2);
            int y = 4 + ((i / 3) * 13) + r.RandiRange(0, 2);
            Color paper = InteriorPalette.Pick(r, [InteriorPalette.Hex(0xe0dcc8), InteriorPalette.Hex(0xe0d070), InteriorPalette.Hex(0xd89a8a), InteriorPalette.Hex(0x9ac0d8)]);
            c.Rect(x, y, 9, 10, paper);
            c.Rect(x + 1, y + 3, 7, 1, paper.Shadowed(0.35f));
            c.Rect(x + 1, y + 5, 5, 1, paper.Shadowed(0.35f));
            c.Set(x + 4, y, InteriorPalette.Hex(0xb04038));
        }
    }

    public static void MapWall(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 44, 30, InteriorMat.From(InteriorPalette.Hex(0x3a3a40)));
        c.Rect(2, 2, 40, 26, InteriorPalette.Hex(0xc8c0a0));
        c.Rect(4, 4, 14, 10, InteriorPalette.Hex(0x7a9a8a));
        c.Rect(20, 8, 18, 14, InteriorPalette.Hex(0x9ab0b8));
        c.Rect(6, 16, 10, 8, InteriorPalette.Hex(0xb89a6a));
        c.Line(4, 14, 40, 6, InteriorPalette.Hex(0x8a3a34), 1);
        c.Line(10, 26, 36, 20, InteriorPalette.Hex(0x4a5a88), 1);
        for (int i = 0; i < 5; i++)
        {
            c.Knob(5 + r.RandiRange(0, 34), 4 + r.RandiRange(0, 20), InteriorPalette.Hex(0xb83a34));
        }
    }

    public static void BeerTaps(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0x4a3226);
        c.Part(0, 20, 36, 24, wood);
        c.Rect(3, 24, 30, 16, wood.Dark);
        c.Part(0, 16, 36, 6, InteriorMat.Hex(0x6a4a34));
        c.Part(4, 8, 28, 6, InteriorPalette.Steel);
        for (int i = 0; i < 4; i++)
        {
            int x = 7 + (i * 7);
            c.Rect(x, 0, 3, 8, InteriorPalette.Pick(r, [InteriorPalette.Hex(0xb8483a), InteriorPalette.Hex(0xd8c040), InteriorPalette.Hex(0x3a6a98), InteriorPalette.Hex(0xe0d8c0)]));
            c.Rect(x, 0, 1, 8, InteriorPalette.Steel.Hi);
            c.Rect(x, 14, 3, 2, InteriorPalette.Steel.Mid);
        }

        c.Part(6, 18, 6, 4, InteriorPalette.Glass);
        c.Grime(0, 0, 36, 44, r, 0.15f, 0.08f);
    }

    public static void Dartboard(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Ellipse(0, 0, 16, 16, InteriorPalette.Hex(0x1a1a1e));
        c.Ellipse(1, 1, 14, 14, InteriorPalette.Hex(0xd8d0b0));
        c.Ellipse(3, 3, 10, 10, InteriorPalette.Hex(0x2a5a3a));
        c.Ellipse(5, 5, 6, 6, InteriorPalette.Hex(0xb83a34));
        c.Ellipse(7, 7, 2, 2, InteriorPalette.Hex(0x2a5a3a));
        for (int i = 0; i < 3; i++)
        {
            c.Set(r.RandiRange(4, 11), r.RandiRange(4, 11), InteriorPalette.Hex(0x303038));
        }
    }

    public static void PoolTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0x5a3a2a);
        c.Part(3, 24, 6, 10, wood);
        c.Part(67, 24, 6, 10, wood);
        c.Part(0, 10, 76, 18, wood);
        c.Rect(4, 13, 68, 11, InteriorPalette.Hex(0x2f6a48));
        c.Rect(4, 13, 68, 1, InteriorPalette.Hex(0x3f8058));
        for (int i = 0; i < 6; i++)
        {
            c.Rect(i < 3 ? 3 + (i * 31) : 3 + ((i - 3) * 31), i < 3 ? 12 : 24, 4, 3, InteriorPalette.Hex(0x101014));
        }

        for (int i = 0; i < 6; i++)
        {
            c.Set(46 + (i % 3 * 3), 16 + (i / 3 * 3), InteriorPalette.Pick(r, InteriorPalette.LabelColors));
        }

        c.Set(18, 18, InteriorPalette.Hex(0xe8e4d8));
        c.Line(8, 20, 30, 15, InteriorPalette.Hex(0xb8986a), 1);
        c.Dust(0, 0, 76, 34, r, 0.25f);
    }

    public static void BottleWall(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0x4a3226);
        c.Part(0, 0, 56, 26, wood);
        c.Rect(2, 2, 52, 22, InteriorPalette.Hex(0x2a1e1a));
        for (int row = 0; row < 2; row++)
        {
            int y = 3 + (row * 11);
            for (int x = 4; x < 52; x += 5)
            {
                Color glass = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4a7a3a), InteriorPalette.Hex(0xa87a2a), InteriorPalette.Hex(0x8a3a34), InteriorPalette.Hex(0x7a9ab0), InteriorPalette.Hex(0x6a5a3a)]);
                c.Bottle(x, y, 8, glass, true);
            }

            c.Rect(2, y + 8, 52, 2, wood.Mid);
        }
    }

    public static void ShopMannequin(PixelCanvas c, RandomNumberGenerator r)
    {
        Color cloth = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
        c.Part(3, 52, 12, 4, InteriorPalette.DarkSteel);
        c.Rect(8, 36, 2, 17, InteriorPalette.Steel.Mid);
        c.Part(4, 14, 10, 24, InteriorMat.From(cloth));
        c.Rect(2, 14, 14, 5, cloth.Shadowed(0.2f));
        c.Part(3, 15, 2, 10, InteriorMat.From(InteriorPalette.Hex(0xd8c8b0)));
        c.Part(13, 15, 2, 10, InteriorMat.From(InteriorPalette.Hex(0xd8c8b0)));
        c.Rect(8, 8, 2, 7, InteriorPalette.Hex(0xd8c8b0));
        c.Ellipse(5, 0, 8, 10, InteriorPalette.Hex(0xe0d4c0));
        c.Rect(6, 1, 3, 1, InteriorPalette.Hex(0xf0e8da));
        c.Dust(0, 0, 18, 56, r, 0.25f);
    }

    public static void HatStand(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(2, 46, 10, 6, InteriorPalette.WoodMat(r));
        c.Rect(6, 4, 2, 44, InteriorMat.Hex(0x5a3a2a).Mid);
        for (int i = 0; i < 3; i++)
        {
            int y = 6 + (i * 12);
            c.Line(7, y + 4, i % 2 == 0 ? 1 : 12, y, InteriorMat.Hex(0x5a3a2a).Mid, 1);
            Color hat = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x3a3a44), InteriorPalette.Hex(0x7a3a34), InteriorPalette.Hex(0x6a6a4a), InteriorPalette.Hex(0xb89a58)]);
            int hx = i % 2 == 0 ? 1 : 7;
            c.Ellipse(hx, y - 2, 6, 4, hat);
            c.Rect(hx - 1, y + 1, 8, 1, hat.Shadowed(0.3f));
        }

        c.Dust(0, 0, 14, 52, r, 0.2f);
    }

    public static void ProduceCrates(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 2; i++)
        {
            int x = i * 21;
            InteriorMat wood = InteriorPalette.WoodMat(r);
            c.Part(x, 14, 23, 16, wood);
            c.Rect(x + 3, 18, 17, 1, wood.Dark);
            c.Rect(x + 3, 24, 17, 1, wood.Dark);
            Color fruit = InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc8483a), InteriorPalette.Hex(0x68a048), InteriorPalette.Hex(0xd89a3a), InteriorPalette.Hex(0x9a6a3a)]);
            for (int f = 0; f < 5; f++)
            {
                int fx = x + 2 + (f * 4);
                c.Ellipse(fx, 9 + (f % 2 * 2), 5, 5, fruit);
                c.Set(fx + 1, 10 + (f % 2 * 2), fruit.Highlighted(0.4f));
            }
        }

        c.Grime(0, 0, 44, 30, r, 0.1f, 0.07f);
    }

    public static void BakeryDisplay(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0x7a5a3a);
        c.Part(0, 20, 56, 24, wood);
        c.Rect(3, 33, 50, 8, wood.Dark);
        c.Part(0, 4, 56, 18, InteriorPalette.Glass);
        c.Rect(2, 6, 52, 14, InteriorPalette.Hex(0x9ab4bc).WithAlpha(0.5f));
        for (int i = 0; i < 6; i++)
        {
            int x = 4 + (i * 8) + r.RandiRange(0, 1);
            Color bread = InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc89a58), InteriorPalette.Hex(0xb88a48), InteriorPalette.Hex(0xd8b878), InteriorPalette.Hex(0xe0c8a0)]);
            c.Ellipse(x, 10, 7, 8, bread);
            c.Rect(x + 1, 11, 3, 1, bread.Highlighted(0.3f));
            c.Line(x + 1, 14, x + 5, 12, bread.Shadowed(0.25f), 1);
        }

        c.Rect(2, 4, 52, 1, InteriorPalette.Glass.Hi);
        c.Dust(0, 0, 56, 44, r, 0.25f);
    }
}
