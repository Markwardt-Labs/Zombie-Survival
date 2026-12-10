namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the room scenes (<see cref="RoomScenes"/>): several things left as somebody had them, painted as one piece standing on the bottom row of its sprite.</summary>
internal static class SceneDecor
{
    /// <summary>The painter of every scene by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["scene_dinner"] = Dinner,
        ["scene_birthday"] = Birthday,
        ["scene_cards"] = Cards,
        ["scene_sickbed"] = Sickbed,
        ["scene_laststand"] = LastStand,
        ["scene_fort"] = Fort,
        ["scene_packing"] = Packing,
        ["scene_radio"] = Radio,
        ["scene_water"] = Water,
        ["scene_surgery"] = Surgery,
        ["scene_bench"] = Bench,
        ["scene_haircut"] = Haircut,
        ["scene_rations"] = Rations,
        ["scene_cradle"] = Cradle,
        ["scene_desks"] = Desks,
        ["scene_toast"] = Toast,
        ["scene_washline"] = Washline,
        ["scene_refuge"] = Refuge,
        ["scene_booknest"] = BookNest,
    };

    private static Color Hex(int rgb)
        => InteriorPalette.Hex(rgb);

    private static Color Pick(RandomNumberGenerator r, params int[] colors)
        => Hex(colors[(int)(r.Randi() % (uint)colors.Length)]);

    private static InteriorMat Cloth(RandomNumberGenerator r)
        => InteriorPalette.FabricMat(r);

    // A table seen from the front: a top slab with two legs down to a floor row.
    private static void Table(PixelCanvas c, int x, int y, int w, int floor, InteriorMat wood)
    {
        c.Part(x, y, w, 4, wood);
        c.Part(x + 2, y + 3, 3, floor - y - 2, wood);
        c.Part(x + w - 5, y + 3, 3, floor - y - 2, wood);
    }

    // A chair seen from the side; the back stands on the left unless mirrored.
    private static void Chair(PixelCanvas c, int x, int floor, InteriorMat wood, bool mirrored = false)
    {
        int back = mirrored ? x + 7 : x;
        c.Part(back, floor - 18, 3, 19, wood);
        c.Part(x, floor - 9, 10, 3, wood);
        c.Part(mirrored ? x : x + 7, floor - 7, 3, 8, wood);
    }

    private static void Stool(PixelCanvas c, int x, int floor, InteriorMat wood)
    {
        c.Part(x, floor - 10, 10, 3, wood);
        c.Rect(x + 2, floor - 7, 2, 8, wood.Dark);
        c.Rect(x + 6, floor - 7, 2, 8, wood.Dark);
    }

    private static void Tin(PixelCanvas c, int x, int y, Color label)
    {
        c.Part(x, y, 5, 6, InteriorPalette.Steel);
        c.Rect(x + 1, y + 2, 3, 2, label);
    }

    private static void Plate(PixelCanvas c, int x, int y, Color food)
    {
        c.Rect(x, y, 9, 2, InteriorPalette.Enamel.Light);
        c.Rect(x + 1, y + 2, 7, 1, InteriorPalette.Enamel.Dark);
        c.Rect(x + 2, y - 1, 4, 1, food);
    }

    // A candle burnt down to a stub with its wax run over; it is out, so it throws no light.
    private static void Stub(PixelCanvas c, int x, int y)
    {
        c.Rect(x, y - 4, 3, 4, Hex(0xe0d4b0));
        c.Rect(x - 1, y - 1, 5, 1, Hex(0xc8b890));
        c.Set(x + 1, y - 5, Hex(0x201810));
    }

    public static void Dinner(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat cloth = InteriorMat.From(Pick(r, 0xa84840, 0x4a6a8a, 0x8a9a5a, 0xc0b498));
        Table(c, 10, 16, 40, 33, wood);
        c.Rect(11, 16, 38, 2, cloth.Light);
        c.Polygon([new(40, 18), new(49, 18), new(49, 27), new(45, 24)], cloth.Mid);
        Plate(c, 13, 13, Hex(0x8a5a2a));
        Plate(c, 27, 13, Hex(0x6a7a3a));
        c.Part(23, 10, 5, 6, InteriorPalette.DarkSteel);
        c.Rect(22, 9, 7, 1, InteriorPalette.DarkSteel.Light);
        c.Rect(38, 11, 4, 5, InteriorPalette.Glass.Mid);
        c.Rect(39, 12, 2, 4, Hex(0x8a3a30));
        Stub(c, 45, 16);
        Chair(c, 0, 33, wood);

        // The other chair went over when somebody got up in a hurry, and took a fork with it.
        c.Part(52, 30, 13, 3, wood);
        c.Part(62, 18, 3, 13, wood);
        c.Part(54, 23, 3, 8, wood);
        c.Rect(30, 33, 6, 1, InteriorPalette.Steel.Light);
        c.Rect(35, 32, 2, 1, InteriorPalette.Steel.Light);
    }

    public static void Birthday(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Table(c, 14, 32, 34, 47, wood);
        c.Rect(15, 32, 32, 3, Hex(0xd8d0c0));

        // The cake with one slice gone and the candles never blown out.
        c.Part(23, 25, 16, 7, InteriorMat.From(Pick(r, 0xd88a9a, 0xe0c890, 0x9a6a4a)));
        c.Rect(23, 25, 16, 2, Hex(0xf0e8e0));
        c.Rect(35, 25, 4, 7, Hex(0xd8d0c0));
        for (int i = 0; i < 4; i++)
        {
            c.Rect(25 + (i * 3), 21, 1, 4, Pick(r, 0x4a78b0, 0xb8483a, 0xd0a83c, 0x5a9a5a));
            c.Set(25 + (i * 3), 20, Hex(0x201810));
        }

        c.Polygon([new(40, 31), new(46, 31), new(43, 23)], Pick(r, 0x4a78b0, 0xb8483a, 0x8a5aa8));
        c.Set(43, 22, Hex(0xf0e8e0));

        // Presents on the floor, one still wrapped.
        c.Part(46, 38, 10, 10, InteriorMat.From(Pick(r, 0x4a78b0, 0x5a9a5a, 0xc07a38)));
        c.Rect(50, 38, 2, 10, Hex(0xe0d8c0));
        c.Rect(47, 36, 4, 2, Hex(0xe0d8c0));

        Chair(c, 2, 47, wood);
        Color[] balloons = [Hex(0xc04040), Hex(0xd8b040), Hex(0x4a80c0)];
        c.Line(3, 29, 6, 13, Hex(0xb0a890));
        c.Line(3, 29, 14, 9, Hex(0xb0a890));
        c.Ellipse(2, 3, 8, 11, balloons[(int)(r.Randi() % 3)]);
        c.Ellipse(11, 0, 8, 10, balloons[(int)(r.Randi() % 3)]);
        c.Set(4, 5, Hex(0xf0e8e0));
        c.Set(13, 2, Hex(0xf0e8e0));

        // One has gone soft and hangs by the chair.
        c.Line(3, 29, 10, 35, Hex(0xb0a890));
        c.Ellipse(8, 34, 5, 6, balloons[(int)(r.Randi() % 3)].Shadowed(0.2f));
    }

    public static void Cards(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat felt = InteriorMat.From(Pick(r, 0x3a6a4a, 0x6a3a3a, 0x3a4a6a));
        c.Part(12, 18, 32, 5, wood);
        c.Rect(14, 18, 28, 2, felt.Mid);
        c.Part(26, 22, 4, 10, wood);
        c.Part(19, 31, 18, 3, wood);
        for (int i = 0; i < 4; i++)
        {
            int x = 15 + (i * 7);
            c.Rect(x, 16, 4, 3, Hex(0xe8e0d0));
            c.Set(x + 1, 17, r.Randf() < 0.5f ? Hex(0xb03030) : Hex(0x202028));
        }

        foreach (int x in new[] { 20, 33 })
        {
            int height = r.RandiRange(2, 4);
            for (int i = 0; i < height; i++)
            {
                c.Rect(x, 15 - i, 4, 1, i % 2 == 0 ? Hex(0xb8483a) : Hex(0xe0d8c0));
            }
        }

        c.Bottle(40, 7, 11, Pick(r, 0x5a7a3a, 0x8a5a2a, 0x7da0b0), true);
        c.Rect(26, 14, 3, 4, InteriorPalette.Glass.Light);
        Stool(c, 0, 33, wood);
        Stool(c, 46, 33, wood);
    }

    public static void Sickbed(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat tick = InteriorMat.From(Hex(0xb0a890));
        c.Part(0, 22, 44, 8, tick);
        for (int x = 4; x < 42; x += 6)
        {
            c.Rect(x, 23, 1, 6, tick.Dark);
        }

        c.Round(1, 16, 12, 7, InteriorPalette.Enamel);
        c.Rect(5, 18, 3, 2, InteriorPalette.Blood);
        InteriorMat blanket = Cloth(r);
        c.Polygon([new(11, 23), new(15, 16), new(24, 18), new(32, 15), new(40, 19), new(43, 23), new(43, 28), new(11, 28)], blanket.Mid);
        c.Line(15, 16, 24, 18, blanket.Light);
        c.Line(24, 18, 32, 15, blanket.Light);
        c.Line(32, 15, 40, 19, blanket.Light);
        c.Rect(12, 26, 31, 1, blanket.Dark);

        // A crate for a bedside table: the medicine, a wet cloth and a burnt down candle.
        c.Part(46, 20, 12, 10, InteriorPalette.WoodMat(r));
        c.Bottle(47, 12, 8, Hex(0x8a5a2a), true);
        c.Bottle(51, 14, 6, Hex(0x7da0b0));
        Stub(c, 55, 20);
        c.Rect(46, 19, 4, 1, Hex(0xc8c0b0));
        c.Part(56, 23, 6, 7, InteriorPalette.Steel);
        c.Rect(57, 23, 4, 1, Hex(0x5a4a3a));
    }

    public static void LastStand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);

        // A table thrown on its side with the legs toward the room behind it.
        c.Planks(12, 10, 32, 23, wood, r, 6, true);
        c.Frame(12, 10, 32, 23, wood.Deep);
        c.Rect(12, 9, 32, 2, wood.Light);
        c.Part(44, 13, 11, 3, wood);
        c.Part(44, 27, 11, 3, wood);
        for (int i = 0; i < 5; i++)
        {
            int x = r.RandiRange(16, 38);
            int y = r.RandiRange(14, 28);
            c.Rect(x, y, 2, 2, wood.Deep);
            c.Set(x - 1, y - 1, wood.Hi);
        }

        // The rifle left leaning against it, and what it fired.
        c.Line(6, 32, 15, 7, InteriorPalette.DarkSteel.Mid, 2);
        c.Line(14, 9, 17, 2, InteriorPalette.DarkSteel.Light);
        c.Line(6, 32, 9, 24, Hex(0x5a3a24), 3);
        for (int i = 0; i < 7; i++)
        {
            int x = r.RandiRange(46, 62);
            c.Rect(x, r.RandiRange(31, 33), 2, 1, InteriorPalette.Brass.Light);
        }

        c.Part(54, 24, 11, 9, InteriorMat.From(Hex(0x4f5a3a)));
        c.Rect(56, 27, 7, 2, Hex(0xd0a83c));
        c.Rect(0, 32, 9, 2, InteriorPalette.Blood);
        c.Rect(2, 31, 3, 1, InteriorPalette.Blood);
    }

    public static void Fort(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat blanket = Cloth(r);
        Chair(c, 0, 41, wood);
        Chair(c, 50, 41, wood, true);

        // The dark inside, then the blanket slung from chair back to chair back.
        c.Polygon([new(8, 22), new(52, 22), new(52, 40), new(8, 40)], Hex(0x231b27));
        c.Polygon([new(0, 21), new(14, 24), new(30, 29), new(46, 24), new(59, 21), new(56, 30), new(46, 33), new(30, 36), new(14, 33), new(3, 30)], blanket.Mid);
        c.Line(0, 21, 30, 29, blanket.Light);
        c.Line(30, 29, 59, 21, blanket.Light);
        c.Line(14, 25, 16, 32, blanket.Dark);
        c.Line(42, 25, 44, 32, blanket.Dark);
        c.Rect(1, 20, 3, 3, Hex(0xd0a83c));
        c.Rect(56, 20, 3, 3, Hex(0xd0a83c));

        // A pillow, a bear keeping watch and a torch that gave out.
        c.Round(12, 36, 15, 6, InteriorPalette.Enamel);
        InteriorMat bear = InteriorMat.From(Hex(0x9a6a40));
        c.Round(32, 32, 9, 10, bear);
        c.Round(33, 27, 8, 7, bear);
        c.Set(34, 27, bear.Light);
        c.Set(39, 27, bear.Light);
        c.Set(35, 30, Hex(0x201810));
        c.Set(38, 30, Hex(0x201810));
        c.Part(42, 38, 8, 3, InteriorPalette.DarkSteel);
        c.Rect(48, 38, 2, 3, InteriorPalette.Glass.Light);

        // A drawing pinned to the blanket.
        c.Rect(19, 27, 7, 6, Hex(0xe8e0d0));
        c.Line(20, 31, 22, 29, Hex(0xb03030));
        c.Line(22, 29, 24, 31, Hex(0xb03030));
        c.Set(24, 28, Hex(0xd0a83c));
    }

    public static void Packing(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat first = InteriorMat.From(Pick(r, 0x7a4a2a, 0x3a4a5a, 0x6a2a2a));
        InteriorMat second = InteriorMat.From(Pick(r, 0x5a6a4a, 0x8a7a5a, 0x4a3a5a));

        // Two cases open on the floor with their lids stood up behind them.
        c.Part(2, 6, 24, 14, first);
        c.Rect(4, 8, 20, 10, first.Deep);
        c.Part(0, 18, 28, 10, first);
        c.Rect(2, 19, 24, 3, first.Deep);
        c.Part(32, 11, 18, 10, second);
        c.Part(31, 20, 20, 8, second);

        InteriorMat shirt = Cloth(r);
        c.Round(5, 16, 11, 6, shirt);
        c.Round(14, 17, 9, 5, Cloth(r));
        c.Polygon([new(21, 18), new(30, 20), new(32, 27), new(27, 27), new(24, 22)], shirt.Dark);
        c.Round(34, 18, 13, 5, Cloth(r));

        // The photograph that goes on top, and shoes that did not fit.
        c.Part(39, 13, 8, 7, InteriorPalette.Brass);
        c.Rect(41, 15, 4, 3, Hex(0xc8b898));
        c.Rect(42, 15, 2, 2, Hex(0x5a3a24));
        InteriorMat leather = InteriorMat.From(Pick(r, 0x3a2a20, 0x5a3a24, 0x2a2a30));
        c.Part(51, 23, 6, 5, leather);
        c.Part(52, 20, 3, 4, leather);
    }

    public static void Radio(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Table(c, 8, 24, 40, 41, wood);

        // The set: a case with its dial, knobs and speaker slats, and a wire up to the aerial.
        InteriorMat steel = InteriorMat.From(Pick(r, 0x4f5a4a, 0x4c525e, 0x6a5a44));
        c.Part(14, 12, 24, 12, steel);
        c.Rect(16, 14, 11, 4, Hex(0xc8a860));
        c.Rect(21, 14, 1, 4, Hex(0x8a3028));
        c.Knob(17, 20, InteriorPalette.Brass.Light);
        c.Knob(22, 20, InteriorPalette.Brass.Light);
        for (int y = 14; y < 22; y += 2)
        {
            c.Rect(29, y, 7, 1, steel.Deep);
        }

        c.Line(36, 12, 44, 1, InteriorPalette.Steel.Mid);
        c.Rect(40, 3, 8, 1, InteriorPalette.Steel.Dark);

        // Headphones left off, the log with its entries stopping half way, and a thermos.
        c.Rect(40, 20, 7, 1, InteriorPalette.Rubber.Light);
        c.Rect(39, 21, 3, 3, InteriorPalette.Rubber.Mid);
        c.Rect(45, 21, 3, 3, InteriorPalette.Rubber.Mid);
        c.Rect(9, 22, 6, 2, Hex(0xe8e0d0));
        c.Rect(10, 22, 4, 1, Hex(0x6a6a72));
        c.Part(9, 13, 4, 9, InteriorMat.From(Hex(0xa83838)));
        c.Rect(9, 12, 4, 2, InteriorPalette.Steel.Light);
        Chair(c, 46, 41, wood, true);
        c.Rect(18, 40, 5, 2, Hex(0xe8e0d0));
        c.Rect(27, 41, 4, 1, Hex(0xc8c0b0));
    }

    public static void Water(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        c.Part(0, 20, 24, 16, steel);
        c.Rect(0, 19, 24, 2, steel.Light);
        c.Rect(2, 21, 20, 3, Hex(0x4a7a9a));
        c.Rect(4, 21, 6, 1, Hex(0x8ab8d0));
        c.Rect(1, 28, 22, 1, steel.Dark);
        c.Line(18, 22, 23, 12, InteriorPalette.WoodMat(r).Mid, 2);

        InteriorMat can = InteriorMat.From(Pick(r, 0x4f5a3a, 0x7a3a2a, 0x3a4a6a));
        foreach (int x in new[] { 26, 37 })
        {
            c.Part(x, 18, 10, 18, can);
            c.Part(x + 2, 15, 4, 4, can);
            c.Line(x + 2, 22, x + 7, 31, can.Dark);
            c.Line(x + 7, 22, x + 2, 31, can.Dark);
        }

        // Every bottle in the house, filled.
        for (int i = 0; i < 3; i++)
        {
            int x = 48 + (i * 3);
            int h = r.RandiRange(10, 14);
            c.Bottle(x, 36 - h, h, Hex(0x7da0b0));
        }

        c.Bottle(30, 5, 10, Hex(0x7da0b0));
    }

    public static void Surgery(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);

        // A door lifted off its hinges and laid on two trestles, under a sheet.
        foreach (int x in new[] { 8, 34 })
        {
            c.Line(x + 3, 26, x, 39, wood.Dark, 2);
            c.Line(x + 7, 26, x + 10, 39, wood.Dark, 2);
        }

        c.Part(2, 22, 48, 5, wood);
        c.Knob(5, 24, InteriorPalette.Brass.Light);
        InteriorMat sheet = InteriorPalette.Enamel;
        c.Polygon([new(6, 22), new(44, 22), new(46, 30), new(38, 27), new(34, 33), new(28, 26), new(12, 26), new(8, 31)], sheet.Mid);
        c.Rect(6, 21, 38, 2, sheet.Light);
        c.Ellipse(18, 21, 11, 4, InteriorPalette.Blood);
        c.Rect(23, 24, 3, 6, InteriorPalette.Blood);
        c.Rect(30, 22, 3, 2, InteriorPalette.Blood);

        // A clamp lamp over it, and the tray with what was used.
        c.Line(48, 22, 48, 5, InteriorPalette.DarkSteel.Mid, 2);
        c.Line(48, 5, 39, 3, InteriorPalette.DarkSteel.Mid, 2);
        c.Polygon([new(35, 8), new(38, 2), new(42, 2), new(44, 8)], InteriorPalette.DarkSteel.Light);
        c.Rect(36, 8, 8, 1, InteriorPalette.DarkSteel.Dark);
        c.Part(52, 20, 12, 3, InteriorPalette.Steel);
        c.Rect(54, 18, 7, 1, InteriorPalette.Steel.Hi);
        c.Rect(55, 19, 8, 1, InteriorPalette.Steel.Light);
        c.Bottle(58, 9, 10, Hex(0x8a5a2a), true);
        c.Rect(57, 23, 2, 17, InteriorPalette.DarkSteel.Mid);
        c.Part(51, 37, 13, 3, InteriorPalette.DarkSteel);
        c.Part(18, 32, 10, 8, InteriorPalette.Steel);
        c.Rect(19, 31, 7, 2, InteriorPalette.Blood);
        c.Rect(27, 32, 3, 4, Hex(0xc8c0b0));
    }

    public static void Bench(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 22, 54, 5, wood);
        c.Part(5, 26, 4, 14, wood);
        c.Part(49, 26, 4, 14, wood);
        c.Part(8, 33, 42, 3, wood);

        // A bat half studded with nails, held in the vise.
        c.Part(8, 16, 8, 6, InteriorPalette.DarkSteel);
        c.Rect(15, 18, 5, 1, InteriorPalette.Steel.Light);
        c.Line(11, 16, 29, 7, Hex(0xa2804f), 3);
        for (int i = 0; i < 4; i++)
        {
            int x = 21 + (i * 2);
            int y = 11 - i;
            c.Line(x, y, x - 1, y - 4, InteriorPalette.Steel.Light);
            c.Line(x + 1, y + 2, x + 3, y + 5, InteriorPalette.Steel.Mid);
        }

        // The hammer, the tape, a sawn pipe and a tin of nails.
        c.Rect(30, 20, 12, 2, Hex(0x8a6240));
        c.Part(40, 17, 4, 5, InteriorPalette.DarkSteel);
        c.Ellipse(45, 17, 8, 5, InteriorPalette.Steel.Mid);
        c.Ellipse(47, 18, 4, 3, InteriorPalette.Rubber.Mid);
        c.Part(12, 30, 20, 3, InteriorPalette.Steel);
        Tin(c, 36, 27, Pick(r, 0xb8483a, 0xd0a83c, 0x4a78b0));
        for (int i = 0; i < 8; i++)
        {
            c.Rect(r.RandiRange(10, 46), 39, r.RandiRange(1, 3), 1, r.Randf() < 0.5f ? InteriorPalette.Steel.Mid : wood.Light);
        }
    }

    public static void Haircut(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Chair(c, 8, 39, InteriorPalette.DarkSteel);

        // The sheet that was the cape, slid half off the seat.
        InteriorMat sheet = Cloth(r);
        c.Polygon([new(11, 29), new(18, 30), new(21, 36), new(22, 38), new(14, 35), new(9, 37), new(10, 33)], sheet.Mid);
        c.Line(11, 29, 18, 30, sheet.Light);
        c.Line(14, 32, 21, 37, sheet.Dark);

        Color hair = Pick(r, 0x3a2418, 0x8a5a2a, 0x1a1a20, 0xc0a860, 0x8a8a90);
        for (int i = 0; i < 22; i++)
        {
            int x = r.RandiRange(0, 25);
            c.Rect(x, r.RandiRange(37, 39), r.RandiRange(1, 3), 1, hair);
        }

        Stool(c, 30, 39, wood);
        c.Ellipse(31, 20, 9, 9, InteriorPalette.Brass.Mid);
        c.Ellipse(33, 22, 5, 5, InteriorPalette.Glass.Light);
        c.Rect(35, 28, 2, 2, InteriorPalette.Brass.Dark);
        c.Line(30, 26, 38, 29, InteriorPalette.Steel.Light);
        c.Line(30, 29, 38, 26, InteriorPalette.Steel.Light);
        c.Rect(29, 25, 2, 2, InteriorPalette.DarkSteel.Mid);
        c.Rect(29, 29, 2, 2, InteriorPalette.DarkSteel.Mid);
        c.Bottle(40, 21, 9, Hex(0x5a9a8a));
    }

    public static void Rations(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Table(c, 2, 22, 42, 37, wood);

        // Tins counted into a stack, the scales and the tally.
        Color[] labels = [Hex(0xb8483a), Hex(0x5a9a5a), Hex(0xd0a83c), Hex(0x4a78b0)];
        for (int row = 0; row < 3; row++)
        {
            for (int i = 0; i < 3 - row; i++)
            {
                Tin(c, 5 + (row * 3) + (i * 6), 16 - (row * 6), labels[(int)(r.Randi() % 4)]);
            }
        }

        c.Part(26, 17, 11, 5, InteriorPalette.DarkSteel);
        c.Rect(28, 14, 7, 2, InteriorPalette.Steel.Light);
        c.Ellipse(29, 18, 4, 3, InteriorPalette.Enamel.Light);
        c.Rect(37, 20, 7, 2, Hex(0xe8e0d0));
        for (int i = 0; i < 3; i++)
        {
            c.Set(38 + (i * 2), 20, Hex(0x303038));
        }

        // The sack not yet counted, slumped against the leg.
        InteriorMat sack = InteriorMat.From(Hex(0xa89468));
        c.Polygon([new(44, 37), new(46, 24), new(50, 20), new(54, 24), new(57, 37)], sack.Mid);
        c.Line(46, 24, 50, 20, sack.Light);
        c.Rect(48, 20, 5, 2, sack.Dark);
        c.Rect(44, 36, 14, 2, sack.Dark);
        c.Rect(47, 29, 6, 2, sack.Deep);
    }

    public static void Cradle(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);

        // A drawer pulled from the dresser and set across two crates, lined with a folded blanket.
        c.Part(5, 26, 9, 10, wood);
        c.Part(30, 26, 9, 10, wood);
        c.Part(2, 17, 40, 10, wood);
        c.Rect(4, 17, 36, 3, wood.Deep);
        c.Knob(20, 23, InteriorPalette.Brass.Light);
        c.Knob(24, 23, InteriorPalette.Brass.Light);
        InteriorMat blanket = InteriorMat.From(Pick(r, 0x9ab0c8, 0xd0a0a8, 0xc8c090, 0xa8c0a0));
        c.Round(7, 13, 30, 7, blanket);
        c.Round(8, 12, 9, 6, InteriorPalette.Enamel);

        // A mobile of paper shapes on a stick.
        c.Line(41, 17, 41, 3, wood.Mid);
        c.Rect(22, 2, 20, 1, wood.Mid);
        foreach (int x in new[] { 23, 29, 35 })
        {
            int drop = r.RandiRange(3, 6);
            c.Rect(x, 3, 1, drop, Hex(0xb0a890));
            c.Rect(x - 1, 3 + drop, 3, 3, Pick(r, 0xd0a83c, 0x4a78b0, 0xb8483a, 0x5a9a5a));
        }

        c.Bottle(43, 27, 9, Hex(0xe8e8e0), true);
        c.Round(15, 31, 7, 5, InteriorMat.From(Hex(0x9a6a40)));
    }

    public static void Desks(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat steel = InteriorPalette.DarkSteel;

        // Two desks below and one thrown on top upside down, legs in the air.
        foreach (int x in new[] { 2, 32 })
        {
            c.Part(x, 24, 28, 6, wood);
            c.Rect(x + 2, 30, 2, 12, steel.Mid);
            c.Rect(x + 24, 30, 2, 12, steel.Mid);
            c.Part(x + 4, 30, 20, 6, wood);
        }

        c.Part(16, 17, 30, 7, wood);
        c.Rect(19, 6, 2, 11, steel.Light);
        c.Rect(40, 6, 2, 11, steel.Light);
        c.Rect(18, 5, 4, 2, steel.Mid);
        c.Rect(39, 5, 4, 2, steel.Mid);
        c.Line(47, 24, 56, 6, wood.Mid, 3);
        c.Line(50, 24, 59, 9, wood.Dark, 2);

        for (int i = 0; i < 4; i++)
        {
            int x = r.RandiRange(4, 52);
            c.Rect(x, 40 - (i % 2), r.RandiRange(5, 8), 2, InteriorPalette.Pick(r, InteriorPalette.BookColors));
            c.Rect(x, 39 - (i % 2), 4, 1, Hex(0xe8e0d0));
        }

        // A lunch tin nobody opened.
        c.Part(7, 18, 7, 6, InteriorPalette.Steel);
        c.Rect(9, 17, 3, 1, InteriorPalette.Steel.Dark);
        c.Rect(8, 20, 5, 2, Hex(0xb8483a));
    }

    public static void Toast(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 19, 30, 4, wood);
        c.Part(15, 22, 4, 13, wood);
        c.Part(8, 34, 18, 4, wood);

        // Glasses turned over for the ones who drank to somebody, and one left full for them.
        foreach (int x in new[] { 4, 10, 25 })
        {
            c.Rect(x, 15, 4, 4, InteriorPalette.Glass.Mid);
            c.Rect(x, 15, 4, 1, InteriorPalette.Glass.Hi);
        }

        c.Rect(28, 13, 4, 6, InteriorPalette.Glass.Light);
        c.Rect(29, 15, 2, 4, Hex(0xa8683a));
        c.Part(15, 9, 9, 10, InteriorPalette.Brass);
        c.Rect(17, 11, 5, 6, Hex(0xc8b898));
        c.Rect(18, 11, 3, 3, Pick(r, 0x5a3a24, 0x2a2a30, 0x8a6a3a));
        c.Rect(17, 15, 5, 2, Pick(r, 0x4a5a7a, 0x7a3a3a, 0x4a6a4a));
        c.Bottle(33, 25, 13, Pick(r, 0x5a7a3a, 0x8a5a2a), true);
        Chair(c, 40, 37, wood, true);
    }

    public static void Washline(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 4, 3, 44, wood);
        c.Part(63, 4, 3, 44, wood);
        c.Part(0, 45, 8, 3, wood);
        c.Part(58, 45, 8, 3, wood);
        Color rope = Hex(0xb0a890);
        c.Line(2, 6, 22, 10, rope);
        c.Line(22, 10, 44, 10, rope);
        c.Line(44, 10, 63, 6, rope);

        InteriorMat shirt = Cloth(r);
        c.Part(7, 9, 13, 18, shirt);
        c.Part(3, 10, 5, 8, shirt);
        c.Part(19, 10, 5, 8, shirt);
        InteriorMat trousers = InteriorMat.From(Pick(r, 0x3a4a6a, 0x5a4a38, 0x3a3a40));
        c.Part(27, 11, 12, 8, trousers);
        c.Part(27, 18, 5, 17, trousers);
        c.Part(34, 18, 5, 17, trousers);
        c.Part(43, 10, 9, 22, InteriorPalette.Enamel);
        foreach (int x in new[] { 55, 59 })
        {
            c.Rect(x, 9, 3, 9, Pick(r, 0xb8483a, 0xe0d8c0, 0x5a9a5a));
            c.Rect(x, 16, 4, 2, Hex(0x8a8a90));
        }

        foreach (int x in new[] { 9, 17, 29, 37, 45, 50, 56, 60 })
        {
            c.Rect(x, 8, 1, 3, Hex(0xd0a83c));
        }

        // The basket under it with the last of the load.
        c.Part(18, 39, 22, 9, InteriorMat.From(Hex(0x9a7a4a)));
        for (int x = 21; x < 38; x += 4)
        {
            c.Rect(x, 41, 1, 6, Hex(0x6a5030));
        }

        c.Round(20, 35, 10, 5, Cloth(r));
        c.Round(28, 36, 10, 4, InteriorPalette.Enamel);
    }

    public static void Refuge(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 3; i++)
        {
            int x = i * 22;
            InteriorMat blanket = Cloth(r);
            c.Part(x, 16, 20, 8, InteriorMat.From(Hex(0x8a8070)));
            c.Round(x + 1, 11, 7, 6, InteriorPalette.Enamel);
            c.Polygon([new(x + 7, 17), new(x + 11, 12 + r.RandiRange(0, 3)), new(x + 19, 16), new(x + 19, 21), new(x + 7, 21)], blanket.Mid);
            c.Rect(x + 8, 20, 12, 1, blanket.Dark);
            c.Line(x + 8, 16, x + 11, 13, blanket.Light);
        }

        c.Part(66, 17, 4, 7, InteriorPalette.DarkSteel);
        c.Rect(66, 15, 4, 2, InteriorPalette.DarkSteel.Light);
        InteriorMat leather = InteriorMat.From(Hex(0x4a3424));
        c.Part(40, 20, 3, 4, leather);
        c.Part(42, 22, 3, 2, leather);
        c.Rect(19, 18, 3, 6, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
    }

    public static void BookNest(PixelCanvas c, RandomNumberGenerator r)
    {
        // Books stacked into walls around a place to sit, an unlit lantern and a mug.
        void Stack(int x, int count, int width)
        {
            for (int i = 0; i < count; i++)
            {
                int shift = r.RandiRange(0, 2);
                InteriorMat cover = InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.BookColors));
                c.Part(x + shift, 30 - (i * 4), width - shift, 4, cover);
                c.Rect(x + shift + 2, 31 - (i * 4), width - shift - 3, 1, Hex(0xe0d8c0));
            }
        }

        Stack(0, 7, 12);
        Stack(12, 3, 11);
        Stack(44, 5, 12);
        InteriorMat blanket = Cloth(r);
        c.Round(18, 28, 28, 6, blanket);
        c.Round(22, 24, 10, 6, InteriorPalette.Enamel);
        c.Part(36, 21, 7, 8, InteriorPalette.DarkSteel);
        c.Rect(38, 23, 3, 4, InteriorPalette.Glass.Mid);
        c.Rect(38, 19, 3, 2, InteriorPalette.DarkSteel.Light);
        c.Part(13, 17, 5, 6, InteriorPalette.Enamel);
        c.Rect(18, 19, 2, 2, InteriorPalette.Enamel.Mid);
        c.Part(47, 9, 6, 6, InteriorPalette.Enamel);
    }
}
