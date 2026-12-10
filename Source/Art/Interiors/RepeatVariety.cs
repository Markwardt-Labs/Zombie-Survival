namespace Markwardt.ZombieSurvival;

/// <summary>Further designs of the room props that used to be one picture however often a room held them: bins, boards, stools, freezers and the like. Look 0 stays the prop's own painter; each further look is a different thing of the same size and use. Marks are shapes, never words.</summary>
internal static partial class RepeatVariety
{
    private static readonly Dictionary<string, (int Looks, Action<PixelCanvas, RandomNumberGenerator, int> Paint)> painters = new()
    {
        ["biohazard_bin"] = (4, BiohazardBin),
        ["paper_shredder"] = (4, Shredder),
        ["floor_lamp"] = (4, FloorLamp),
        ["tarp_pile"] = (4, TarpPile),
        ["water_jugs"] = (4, WaterJugs),
        ["deep_freezer"] = (4, DeepFreezer),
        ["stool"] = (4, Stool),
        ["trash_can"] = (4, TrashCan),
        ["office_chair"] = (4, OfficeChair),
        ["toppled_chair"] = (4, ToppledChair),
        ["wheelchair"] = (3, Wheelchair),
        ["gurney"] = (3, Gurney),
        ["nightstand"] = (4, Nightstand),
        ["water_cooler"] = (4, WaterCooler),
        ["server_rack"] = (4, ServerRack),
        ["radio_rack"] = (3, RadioRack),
        ["breaker_cabinet"] = (3, BreakerCabinet),
        ["gear_locker"] = (3, GearLocker),
        ["big_crate"] = (4, BigCrate),
        ["pew"] = (6, Pew),
        ["shopping_cart"] = (4, ShoppingCart),
        ["floor_stain"] = (4, FloorStain),
        ["wall_mirror"] = (4, WallMirror),
        ["stone_pillar"] = (3, StonePillar),
        ["school_desk"] = (5, SchoolDesk),
        ["sandwich_board"] = (5, SandwichBoard),
        ["chalk_board_wall"] = (5, ChalkBoard),
        ["menu_board"] = (4, MenuBoard),
        ["shop_sign_wall"] = (4, ShopSign),
        ["fire_extinguisher"] = (4, Extinguisher),
        ["first_aid_box"] = (3, FirstAid),
        ["wall_vent"] = (3, WallVent),
        ["wall_damage"] = (4, WallDamage),
        ["sheeted_body"] = (4, SheetedBody),
        ["bloody_footprints"] = (5, Footprints),
        ["drag_marks"] = (3, DragMarks),
        ["stone_bust"] = (3, StoneBust),
        ["standing_mirror"] = (3, StandingMirror),
        ["washer"] = (3, Washer),
        ["tire_stack"] = (3, TireStack),
        ["ammo_crates"] = (3, AmmoCrates),
        ["puddle_indoor"] = (3, IndoorPuddle),
        ["medical_scale"] = (3, MedicalScale),
    };

    /// <summary>Gets the prop ids that have these further designs.</summary>
    public static IReadOnlyCollection<string> Ids => painters.Keys;

    /// <summary>Returns whether a prop id has further designs.</summary>
    public static bool Has(string propId)
        => painters.ContainsKey(propId);

    /// <summary>Returns how many looks one of these props has, the original included.</summary>
    public static int Looks(string propId)
        => painters[propId].Looks;

    /// <summary>Paints one of the further designs, 1 to <see cref="Looks"/> minus one.</summary>
    public static void Paint(string propId, PixelCanvas c, RandomNumberGenerator r, int look)
        => painters[propId].Paint(c, r, look);

    private static Color Hex(int rgb)
        => InteriorPalette.Hex(rgb);

    private static InteriorMat Mat(int rgb)
        => InteriorMat.Hex(rgb);

    private static InteriorMat PickMat(RandomNumberGenerator r, params int[] colors)
        => InteriorMat.Hex(InteriorPalette.Pick(r, colors));

    private static void BiohazardBin(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat red = Mat(0xc03a2c);
        Color yellow = Hex(0xe8d040);
        if (look == 1)
        {
            // Pedal bin left open with the tied bag standing out of it.
            InteriorMat steel = InteriorPalette.Steel;
            c.Part(10, 0, 5, 11, steel);
            c.Round(2, 5, 10, 9, Mat(0xb03428));
            c.Rect(5, 3, 3, 3, Hex(0x8a2a22));
            c.Set(4, 8, Hex(0xe06a54));
            c.Part(1, 11, 14, 12, steel);
            c.Rect(4, 14, 8, 6, yellow);
            c.Rect(7, 15, 2, 4, Hex(0x1c1c22));
            c.Part(5, 22, 6, 2, InteriorPalette.DarkSteel);
        }
        else if (look == 2)
        {
            // A yellow sharps tub with a slotted red lid on a low stand.
            InteriorMat tub = Mat(0xd8b830);
            c.Part(2, 8, 12, 12, tub);
            c.Part(1, 4, 14, 5, red);
            c.Rect(4, 5, 8, 2, Hex(0x1c1418));
            c.Ellipse(5, 11, 6, 6, Hex(0x2a2224));
            c.Rect(7, 13, 2, 2, tub.Light);
            c.Rect(3, 20, 2, 4, InteriorPalette.Steel.Mid);
            c.Rect(11, 20, 2, 4, InteriorPalette.Steel.Mid);
            c.Rect(3, 21, 10, 1, InteriorPalette.Steel.Dark);
        }
        else
        {
            // A bag clipped into a wire frame.
            c.Round(2, 6, 12, 16, red);
            c.Polygon([new(5, 7), new(8, 1), new(11, 7)], red.Dark);
            c.Set(7, 3, red.Light);
            c.Rect(5, 12, 6, 1, yellow);
            c.Rect(7, 10, 2, 6, yellow);
            c.Rect(1, 5, 14, 1, InteriorPalette.Steel.Hi);
            c.Rect(1, 5, 1, 19, InteriorPalette.Steel.Mid);
            c.Rect(14, 5, 1, 19, InteriorPalette.Steel.Mid);
            c.Rect(1, 22, 14, 1, InteriorPalette.Steel.Dark);
        }

        c.Grime(0, 0, 16, 24, r, 0.12f, 0.07f);
    }

    private static void Shredder(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        Color paper = Hex(0xe8e4d4);
        if (look == 1)
        {
            // A head set on top of a mesh basket full of strips.
            c.Part(1, 4, 18, 6, Mat(0xb8b4a8));
            c.Rect(4, 5, 12, 1, Hex(0x1c1c22));
            c.Rect(3, 10, 14, 15, Hex(0x2a2c34));
            for (int x = 4; x < 16; x += 2)
            {
                c.Rect(x, 12 + r.RandiRange(0, 3), 1, 11, paper.Darkened(r.RandfRange(0f, 0.2f)));
            }

            for (int y = 13; y < 25; y += 4)
            {
                c.Rect(3, y, 14, 1, InteriorPalette.Steel.Dark);
            }

            c.Rect(3, 10, 1, 16, InteriorPalette.Steel.Light);
            c.Rect(16, 10, 1, 16, InteriorPalette.Steel.Mid);
            c.Rect(3, 25, 14, 1, InteriorPalette.Steel.Mid);
        }
        else if (look == 2)
        {
            // Pale cabinet with its door hanging open and the sack pulled half out.
            InteriorMat body = Mat(0x9a9488);
            c.Part(1, 2, 16, 23, body);
            c.Rect(3, 4, 12, 1, Hex(0x1c1c22));
            c.Rect(3, 9, 12, 14, body.Deep);
            c.Round(4, 12, 11, 12, Mat(0x7a8a96));
            c.Rect(6, 11, 2, 3, paper);
            c.Rect(10, 12, 2, 2, paper);
            c.Part(15, 9, 5, 16, body);
            c.Set(16, 16, InteriorPalette.Steel.Hi);
            c.Rect(2, 25, 3, 1, InteriorPalette.Rubber.Mid);
        }
        else
        {
            // Jammed: a wad of sheets stands in the slot and strips lie round the foot.
            c.Part(3, 8, 14, 17, InteriorPalette.DarkSteel);
            c.Part(2, 8, 16, 4, InteriorPalette.Plastic);
            c.Polygon([new(5, 9), new(6, 0), new(12, 2), new(14, 9)], paper);
            c.Line(8, 3, 11, 7, paper.Darkened(0.25f));
            c.Set(15, 10, Hex(0xe84a3a));
            c.Rect(6, 15, 8, 5, Hex(0x15171c));
            for (int i = 0; i < 7; i++)
            {
                c.Rect(r.RandiRange(0, 16), 24 + r.RandiRange(0, 1), r.RandiRange(2, 4), 1, paper);
            }
        }

        c.Dust(0, 0, 20, 26, r, 0.2f);
    }

    private static void FloorLamp(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat brass = InteriorPalette.Brass;
        if (look == 1)
        {
            // Drum shade on a wooden tripod.
            InteriorMat shade = PickMat(r, 0xd8cfae, 0xb86a4a, 0x5a8a8a);
            InteriorMat wood = InteriorPalette.WoodMat(r);
            c.Line(7, 14, 1, 45, wood.Mid, 2);
            c.Line(7, 14, 12, 45, wood.Dark, 2);
            c.Line(7, 14, 7, 43, wood.Light, 1);
            c.Part(0, 1, 14, 14, shade);
            c.Rect(1, 3, 12, 1, shade.Dark);
            c.Rect(1, 12, 12, 1, shade.Dark);
        }
        else if (look == 2)
        {
            // A bare torchiere bowl that throws its light upward.
            c.Polygon([new(1, 2), new(13, 2), new(9, 9), new(5, 9)], brass.Mid);
            c.Rect(1, 2, 12, 1, brass.Hi);
            c.Rect(3, 0, 8, 2, Hex(0xf0e4b0));
            c.Rect(6, 9, 2, 34, InteriorPalette.DarkSteel.Mid);
            c.Rect(6, 9, 1, 34, InteriorPalette.DarkSteel.Light);
            c.Rect(5, 24, 4, 3, brass.Mid);
            c.Ellipse(1, 41, 12, 5, InteriorPalette.DarkSteel.Mid);
            c.Rect(3, 42, 8, 1, InteriorPalette.DarkSteel.Hi);
        }
        else
        {
            // A bent neck with a dome head and a reading shelf half way down.
            InteriorMat enamel = PickMat(r, 0x3a6a5a, 0xb8483a, 0x3a4a6a);
            c.Line(10, 42, 10, 9, brass.Mid, 2);
            c.Line(10, 9, 6, 4, brass.Light, 2);
            c.Round(0, 3, 10, 8, enamel);
            c.Rect(1, 10, 8, 2, Hex(0xf0e4b0));
            c.Part(3, 25, 11, 3, InteriorPalette.WoodMat(r));
            c.Rect(5, 22, 3, 3, Hex(0xd8d0b8));
            c.Part(5, 42, 9, 4, InteriorPalette.DarkSteel);
        }

        c.Dust(0, 0, 14, 46, r, 0.2f);
    }

    private static void TarpPile(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat tarp = PickMat(r, 0x3a6a8a, 0x4f7140, 0x77777e, 0x8a5a3a);
        Color rope = Hex(0xb89a6a);
        if (look == 1)
        {
            // Rolled up and tied, two rolls and the end of a third.
            c.Round(0, 8, 24, 8, tarp);
            c.Round(10, 8, 26, 8, PickMat(r, 0x6a6a72, 0x7a6a4a));
            c.Round(5, 1, 24, 8, tarp);
            foreach (int x in new[] { 10, 22 })
            {
                c.Rect(x, 1, 2, 8, rope);
                c.Rect(x + 4, 8, 2, 8, rope);
            }

            c.Ellipse(27, 2, 4, 6, tarp.Deep);
            c.Set(29, 5, tarp.Light);
        }
        else if (look == 2)
        {
            // Thrown back off the paint tins and timber under it.
            for (int i = 0; i < 3; i++)
            {
                c.Part(18, 7 + (i * 3), 18, 3, InteriorPalette.WoodMat(r));
            }

            c.Part(20, 1, 6, 6, InteriorPalette.Steel);
            c.Rect(21, 3, 4, 2, Hex(0xb8483a));
            c.Part(27, 2, 6, 5, InteriorPalette.Steel);
            c.Rect(28, 4, 4, 2, Hex(0x4a78b0));
            c.Polygon([new(0, 16), new(2, 8), new(8, 3), new(16, 4), new(18, 9), new(22, 16)], tarp.Mid);
            c.Line(2, 8, 8, 3, tarp.Hi);
            c.Line(8, 3, 16, 4, tarp.Light);
            c.Polygon([new(12, 5), new(18, 9), new(21, 15), new(13, 15)], tarp.Dark);
            c.Line(6, 7, 7, 14, tarp.Dark);
        }
        else
        {
            // Folded flat and stacked, with a coil of rope on top.
            for (int i = 0; i < 3; i++)
            {
                InteriorMat fold = i == 1 ? PickMat(r, 0x7a6a4a, 0x6a6a72) : tarp;
                c.Part(i, 12 - (i * 4), 36 - (i * 3), 4, fold);
                c.Rect(2 + i, 13 - (i * 4), 20, 1, fold.Light);
                c.Set(32 - (i * 2), 14 - (i * 4), InteriorPalette.Steel.Hi);
            }

            c.Ellipse(8, 0, 14, 5, rope);
            c.Ellipse(11, 1, 8, 3, Hex(0x6a5236));
        }

        c.Dust(0, 0, 36, 16, r, 0.25f);
    }

    private static void WaterJugs(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        if (look == 1)
        {
            // White jerry cans, one stacked on the other two.
            InteriorMat white = Mat(0xcfd0c8);
            foreach ((int x, int y) in new[] { (0, 15), (15, 15), (7, 2) })
            {
                c.Part(x, y, 13, 13, white);
                c.Rect(x + 2, y + 2, 5, 3, white.Deep);
                c.Rect(x + 9, y - 2, 3, 2, Hex(0x2a5a98));
                c.Rect(x + 3, y + 7, 7, 3, Hex(0x4a78b0));
            }
        }
        else if (look == 2)
        {
            // One big cooler bottle upright and an empty one rolled on its side.
            InteriorMat water = Mat(0x7aaac8);
            c.Round(1, 6, 13, 22, water);
            c.Rect(5, 2, 5, 5, water.Mid);
            c.Rect(5, 0, 5, 3, Hex(0x3a6a98));
            c.Rect(3, 10, 2, 14, water.Hi);
            c.Rect(2, 14, 11, 1, water.Dark);
            c.Round(13, 18, 13, 10, Mat(0xa8c4d4));
            c.Rect(25, 21, 3, 4, Hex(0x3a6a98));
            c.Rect(17, 19, 1, 8, water.Dark);
        }
        else
        {
            // Shrink wrapped packs of small bottles, the top one torn open.
            for (int row = 0; row < 2; row++)
            {
                int y = 20 - (row * 9);
                int count = row == 0 ? 6 : 4;
                for (int i = 0; i < count; i++)
                {
                    int x = (row == 0 ? 2 : 4) + (i * 4);
                    c.Rect(x, y, 3, 8, Hex(0x8ab4cc));
                    c.Rect(x, y + 3, 3, 2, Hex(0x3a6a98));
                    c.Rect(x + 1, y - 2, 1, 2, Hex(0xe0e0d8));
                }

                c.Rect(1, y + 6, 26, 2, Hex(0x9ac0d4) with { A = 0.8f });
            }

            c.Line(19, 11, 24, 17, Hex(0xe8f4fa));
            c.Rect(21, 24, 6, 4, Hex(0x8ab4cc));
        }

        c.Dust(0, 0, 28, 28, r, 0.2f);
    }

    private static void DeepFreezer(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat body = PickMat(r, 0xd2d4d0, 0xbcc8c8, 0xcdc7b0);
        c.Part(1, 28, 6, 4, InteriorPalette.Rubber);
        c.Part(51, 28, 6, 4, InteriorPalette.Rubber);
        c.Part(0, 11, 58, 18, body);
        if (look == 1)
        {
            // Lid up on frost and a few last packets.
            c.Part(1, 0, 56, 6, body);
            c.Rect(4, 2, 50, 2, body.Dark);
            c.Rect(2, 7, 54, 6, Hex(0x2a3440));
            for (int x = 5; x < 52; x += 9)
            {
                c.Rect(x, 8 + r.RandiRange(0, 1), 7, 4, InteriorPalette.Pick(r, InteriorPalette.LabelColors).Lerp(Hex(0xdce8f0), 0.35f));
            }

            for (int x = 3; x < 55; x += 4)
            {
                c.Rect(x, 11, 3, 2, Hex(0xe8f4fa));
            }

            c.Rect(2, 6, 54, 1, body.Hi);
            c.Rect(6, 20, 20, 1, body.Dark);
        }
        else if (look == 2)
        {
            // Taped shut over a spreading stain.
            c.Part(0, 3, 58, 9, InteriorMat.From(body.Light));
            c.Rect(4, 5, 50, 4, body.Dark);
            InteriorMat tape = Mat(0x8a8a92);
            c.Line(8, 3, 16, 27, tape.Mid, 4);
            c.Line(44, 3, 38, 27, tape.Mid, 4);
            c.Line(2, 15, 56, 18, tape.Light, 3);
            c.Polygon([new(24, 29), new(30, 20), new(34, 29)], Hex(0x6a4a2a) with { A = 0.7f });
            c.Rect(22, 29, 16, 2, Hex(0x4a3420));
        }
        else
        {
            // A shop's ice chest with a sliding glass top and a painted front.
            c.Part(0, 4, 58, 8, InteriorPalette.Steel);
            c.Rect(3, 5, 25, 5, Hex(0x9ac4d8));
            c.Rect(30, 6, 25, 5, Hex(0x7aa8c0));
            c.Line(6, 9, 12, 5, Hex(0xe8f4fa));
            c.Line(34, 10, 40, 6, Hex(0xe8f4fa));
            c.Rect(2, 14, 54, 12, Hex(0x3a78b0));
            for (int i = 0; i < 3; i++)
            {
                int x = 8 + (i * 17);
                c.Polygon([new(x, 20), new(x + 7, 20), new(x + 3, 26)], Hex(0xc8985a));
                c.Ellipse(x, 15, 8, 7, InteriorPalette.Pick(r, [Hex(0xe8a0b0), Hex(0xe8e0c0), Hex(0x8a5a40)]));
            }
        }

        c.Grime(0, 0, 58, 32, r, 0.12f, 0.07f);
        c.Dust(0, 0, 58, 32, r, 0.25f);
    }

    private static void SandwichBoard(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Color chalk = Hex(0xe8e4d4);
        if (look == 4)
        {
            // A swinging sign hung in a black iron frame.
            c.Rect(2, 2, 2, 31, InteriorPalette.DarkSteel.Mid);
            c.Rect(18, 2, 2, 31, InteriorPalette.DarkSteel.Mid);
            c.Rect(2, 2, 18, 2, InteriorPalette.DarkSteel.Light);
            c.Rect(0, 32, 7, 2, InteriorPalette.DarkSteel.Dark);
            c.Rect(15, 32, 7, 2, InteriorPalette.DarkSteel.Dark);
            InteriorMat panel = PickMat(r, 0xd8c8a0, 0xc8d0c0);
            c.Rect(7, 4, 1, 4, InteriorPalette.Steel.Dark);
            c.Rect(14, 4, 1, 4, InteriorPalette.Steel.Dark);
            c.Part(4, 8, 14, 18, panel);
            c.Ellipse(6, 10, 10, 10, Hex(0xa8403c));
            c.Rect(8, 14, 6, 2, panel.Mid);
            c.Rect(7, 22, 8, 1, Hex(0x3a3340));
            c.Dust(0, 0, 22, 34, r, 0.2f);
            return;
        }

        c.Line(3, 6, 1, 33, wood.Dark, 2);
        c.Line(18, 6, 20, 33, wood.Dark, 2);
        if (look == 1)
        {
            // Coffee: a steaming cup drawn large.
            c.Part(3, 2, 16, 26, Mat(0x22242c));
            c.Rect(6, 15, 9, 8, chalk);
            c.Rect(15, 17, 2, 4, chalk);
            c.Rect(5, 23, 12, 1, chalk);
            c.Rect(7, 16, 7, 2, Hex(0x8a5a30));
            c.Line(8, 13, 10, 9, chalk.Darkened(0.2f));
            c.Line(10, 9, 8, 5, chalk.Darkened(0.2f));
            c.Line(12, 13, 14, 9, chalk.Darkened(0.2f));
        }
        else if (look == 2)
        {
            // A painted sale placard with a burst and a price.
            InteriorMat red = PickMat(r, 0xa83a30, 0x2a6a8a);
            c.Part(3, 2, 16, 26, red);
            c.Polygon([new(11, 4), new(13, 9), new(17, 8), new(15, 12), new(18, 16), new(13, 15), new(11, 20), new(9, 15), new(4, 16), new(7, 12), new(5, 8), new(9, 9)], Hex(0xe8c040));
            c.Line(8, 15, 14, 9, red.Dark, 2);
            c.Rect(7, 9, 3, 3, red.Dark);
            c.Rect(12, 13, 3, 3, red.Dark);
            c.Rect(6, 22, 10, 3, chalk);
        }
        else
        {
            // A big chalked arrow and a heart: this way, someone was here.
            c.Part(3, 2, 16, 26, Mat(0x2e3a30));
            c.Rect(5, 17, 9, 3, chalk);
            c.Polygon([new(13, 13), new(18, 18), new(13, 24)], chalk);
            c.Ellipse(6, 5, 5, 5, Hex(0xe0808a));
            c.Ellipse(10, 5, 5, 5, Hex(0xe0808a));
            c.Polygon([new(6, 8), new(15, 8), new(10, 14)], Hex(0xe0808a));
        }

        c.Part(2, 0, 18, 3, wood);
        c.Dust(0, 0, 22, 34, r, 0.25f);
    }
}
