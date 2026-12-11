namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icon of an item added after the first set; returns false for ids it does not know.
    private static bool Extended(PixelCanvas c, string itemId)
    {
        Action<PixelCanvas>? paint = itemId switch
        {
            "baton" => Baton,
            "policebaton" => PoliceBaton,
            "sledge" => Sledge,
            "spikedbat" => SpikedBat,
            "shovel" => Shovel,
            "wrench" => Wrench,
            "tireiron" => TireIron,
            "katana" => Katana,
            "riotshield" => RiotShield,
            "golfclub" => GolfClub,
            "hatchet" => Hatchet,
            "screwdriver" => Screwdriver,
            "hammer" => Hammer,
            "antiseptic" => Antiseptic,
            "splint" => Splint,
            "adrenaline" => Adrenaline,
            "energydrink" => EnergyDrink,
            "soup" => Soup,
            "jerky" => Jerky,
            "fruit" => Fruit,
            "meal" => Meal,
            "cleanwater" => CleanWater,
            "purified" => Purified,
            "tea" => Tea,
            "wire" => Wire,
            "tape" => Tape,
            "rope" => Rope,
            "glue" => Glue,
            "gears" => Gears,
            "springs" => Springs,
            "fittings" => Fittings,
            "electronics" => Electronics,
            "fuel" => Fuel,
            "chemicals" => Chemicals,
            "sheet" => Sheet,
            "bricks" => Bricks,
            "sandbags" => Sandbags,
            "bottle" => EmptyBottle,
            "alcohol" => Alcohol,
            "lockpick" => Lockpick,
            "mapfragment" => MapFragment,
            "radiopart" => RadioPart,
            "whistle" => Whistle,
            "flare" => Flare,
            "firecracker" => Firecracker,
            _ => null,
        };

        paint?.Invoke(c);
        return paint != null;
    }

    private static void Baton(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x8a90a0);
        StreetRamp rubber = StreetRamp.Hex(0x26242c);
        Beam(c, 0, 6, -1, 2, -1, 2, rubber);
        Beam(c, 6, 7, -2, 3, -2, 3, StreetRamp.Hex(0x5a5e6c));
        Beam(c, 7, 12, -1, 1, -1, 1, steel);
        Beam(c, 12, 13, -1, 2, -1, 2, StreetRamp.Hex(0x5a5e6c));
        Beam(c, 13, 17, 0, 1, 0, 1, steel);
        Beam(c, 17, 19.5f, -1, 2, -1, 2, steel);
        c.Set(8, 15, steel.Glint);
        c.Set(14, 9, steel.Glint);
        c.Set(4, 17, rubber.Light);
    }

    private static void PoliceBaton(PixelCanvas c)
    {
        StreetRamp body = StreetRamp.Hex(0x2a2a34);
        Beam(c, 0, 18, -1, 1, -1, 1, body);
        Beam(c, 18, 19.5f, -1, 1, -1, 1, StreetRamp.Of(body.Dark));
        Beam(c, 4, 6, -5, 0, -5, 0, body);
        Beam(c, 4, 4.7f, -5, -4, -5, -4, StreetRamp.Of(body.Light));
        Beam(c, 0, 3, -2, 2, -2, 2, StreetRamp.Hex(0x1a1a22));
        c.Set(10, 11, body.Glint);
        c.Set(13, 8, body.Glint);
        c.Set(16, 5, body.Glint);
        c.Set(8, 13, StreetPalette.RedLight);
    }

    private static void Sledge(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0xa8794a);
        StreetRamp iron = StreetRamp.Hex(0x5a6070);
        Beam(c, 0, 16, -1, 1, -1, 1, wood);
        Beam(c, 13.5f, 19, -7, 5, -7, 5, iron);
        Beam(c, 13.5f, 19, 3, 5, 3, 5, StreetRamp.Of(iron.Dark));
        Beam(c, 13.5f, 14.5f, -7, 5, -7, 5, StreetRamp.Of(iron.Deep));
        Beam(c, 18, 19, -7, 5, -7, 5, StreetRamp.Of(iron.Light));
        c.Set(12, 9, iron.Glint);
        c.Set(13, 8, iron.Glint);
        c.Set(10, 11, wood.Deep);
        c.Set(5, 18, wood.Dark);
    }

    private static void SpikedBat(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x9a6a40);
        StreetRamp tape = StreetRamp.Hex(0x2e2a34);
        StreetRamp spike = StreetRamp.Hex(0xb4bac8);
        Beam(c, 0, 1.5f, -2, 2, -2, 2, tape);
        Beam(c, 1.5f, 7, -1, 1, -1, 1, tape);
        Beam(c, 7, 17, -1, 1, -3, 3, wood);
        Beam(c, 17, 19.5f, -3, 3, -2, 2, wood);
        int[][] spikes = [[14, 5], [16, 3], [17, 8], [12, 7], [19, 6], [13, 10]];
        foreach (int[] s in spikes)
        {
            c.Set(s[0], s[1], spike.Light);
            c.Set(s[0] + (s[0] > 14 ? 1 : 0), s[1] - 1, spike.Glint);
        }

        c.Set(11, 13, spike.Mid);
        c.Set(10, 14, spike.Mid);
        c.Set(15, 6, wood.Deep);
    }

    private static void Shovel(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0xa8794a);
        StreetRamp steel = StreetRamp.Hex(0x8a90a0);
        Beam(c, 0, 1.5f, -3, 3, -3, 3, StreetRamp.Of(wood.Dark));
        Beam(c, 1.5f, 11, -1, 1, -1, 1, wood);
        Beam(c, 9.5f, 12, -2, 2, -2, 2, StreetRamp.Of(steel.Dark));

        // A broad blade with square shoulders and a straight bright edge.
        Beam(c, 11.5f, 13, -2, 2, -6, 6, steel);
        Beam(c, 13, 19, -6, 6, -5, 5, steel);
        Beam(c, 12, 16, 0, 0, 0, 0, StreetRamp.Of(steel.Dark));
        Beam(c, 18.5f, 19, -5, 5, -5, 5, StreetRamp.Of(steel.Light));
        c.Set(19, 7, StreetPalette.Rust.Mid);
        c.Set(18, 8, StreetPalette.Rust.Dark);
        c.Set(17, 4, steel.Glint);
    }

    private static void Wrench(PixelCanvas c)
    {
        StreetRamp red = StreetRamp.Hex(0xa83a30);
        StreetRamp iron = StreetRamp.Hex(0x5a6070);
        Beam(c, 0, 13, -1, 1, -1, 1, red);
        Beam(c, 12, 19.5f, -3, 3, -3, 3, iron);
        Beam(c, 16, 19.5f, 0, 2, 0, 2, StreetRamp.Of(StreetPalette.Soot));
        Beam(c, 12, 14, -3, 3, -3, 3, StreetRamp.Of(iron.Dark));
        c.Set(5, 18, red.Glint);
        c.Set(7, 16, red.Glint);
        c.Set(15, 7, iron.Glint);
        c.Set(17, 6, iron.Glint);
        c.Set(16, 12, StreetPalette.Rust.Mid);
    }

    private static void TireIron(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x6a7080);
        Beam(c, 0, 1.5f, -2, 1, -2, 1, steel);
        Beam(c, 1.5f, 17, -1, 0, -1, 0, steel);
        Beam(c, 17, 19.5f, -3, 2, -3, 2, steel);
        c.Set(20, 3, StreetPalette.Soot);
        c.Set(19, 4, StreetPalette.Soot);
        c.Set(8, 15, steel.Glint);
        c.Set(13, 10, steel.Glint);
        c.Set(5, 18, StreetPalette.Rust.Mid);
        c.Set(15, 8, StreetPalette.Rust.Dark);
    }

    private static void Katana(PixelCanvas c)
    {
        StreetRamp blade = StreetRamp.Hex(0xc4cad8);
        StreetRamp wrap = StreetRamp.Hex(0x22202a);
        StreetRamp gold = StreetRamp.Hex(0xc8a040);
        Beam(c, 0, 5.5f, -1, 1, -1, 1, wrap);
        for (int i = 0; i < 4; i++)
        {
            c.Set(2 + i, 18 - i, StreetPalette.RedLight);
        }

        Beam(c, 5.5f, 6.5f, -3, 3, -3, 3, gold);
        Beam(c, 6.5f, 17.5f, -1, 1, -1, 0, blade);
        Beam(c, 17.5f, 19.5f, -1, 0, 0, 0, blade);
        for (int i = 0; i < 8; i++)
        {
            c.Set(9 + i, 14 - i - 1, Colors.White);
        }

        c.Set(3, 20, gold.Mid);
    }

    private static void RiotShield(PixelCanvas c)
    {
        StreetRamp frame = StreetRamp.Hex(0x2a3040);
        StreetRamp glass = StreetRamp.Hex(0x6a8aa8);
        c.Polygon([new(4, 2), new(20, 2), new(20, 14), new(12, 22), new(4, 14)], frame.Mid);
        c.Polygon([new(5, 3), new(19, 3), new(19, 13), new(12, 20), new(5, 13)], glass.Mid);
        c.Polygon([new(5, 3), new(10, 3), new(5, 8)], glass.Light);
        c.Polygon([new(19, 13), new(19, 8), new(12, 20)], glass.Dark);
        c.Line(8, 12, 15, 4, glass.Glint);
        c.Line(11, 14, 17, 7, glass.Glint);
        c.Rect(4, 2, 17, 1, frame.Light);
        c.Rect(10, 10, 5, 2, frame.Dark);
        c.Rect(11, 9, 3, 1, StreetPalette.Hex(0x4a4c5a));
        c.Set(12, 17, frame.Light);
        c.Rect(7, 8, 1, 3, frame.Dark);
    }

    private static void GolfClub(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0xb0b6c4);
        StreetRamp grip = StreetRamp.Hex(0x22202a);
        Beam(c, 0, 6, -1, 1, -1, 1, grip);
        Beam(c, 6, 17, 0, 0, 0, 0, steel);
        Beam(c, 6, 17, -1, -1, -1, -1, StreetRamp.Of(steel.Light));
        Beam(c, 16.5f, 19.5f, -4, 2, -4, 2, StreetRamp.Hex(0x7a8090));
        c.Set(18, 6, steel.Glint);
        c.Set(17, 5, steel.Glint);
        c.Set(4, 17, StreetPalette.RedLight);
    }

    private static void Hatchet(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0xa8794a);
        StreetRamp steel = StreetRamp.Hex(0x9aa2b2);
        Beam(c, 0, 16, -1, 1, -1, 1, wood);
        Beam(c, 12, 17, -6, 1, -7, 1, steel);
        Beam(c, 12, 17, -6, -5, -7, -6, StreetRamp.Of(steel.Glint));
        Beam(c, 12, 14, 1, 2, 1, 2, StreetPalette.Iron);
        c.Set(14, 11, steel.Deep);
        c.Set(15, 10, steel.Deep);
        c.Set(4, 19, wood.Deep);
    }

    private static void Screwdriver(PixelCanvas c)
    {
        StreetRamp handle = StreetRamp.Hex(0xe0a42a);
        StreetRamp steel = StreetRamp.Hex(0xa4acbc);
        Beam(c, 0, 6.5f, -2, 2, -2, 2, handle);
        Beam(c, 0, 6.5f, 0, 0, 0, 0, StreetRamp.Of(handle.Dark));
        Beam(c, 6.5f, 7.5f, -1, 1, -1, 1, StreetRamp.Hex(0x4a4c5a));
        Beam(c, 7.5f, 18, 0, 0, 0, 0, steel);
        Beam(c, 18, 19.5f, -1, 1, -1, 1, steel);
        c.Set(12, 11, steel.Glint);
        c.Set(15, 8, steel.Glint);
        c.Set(4, 17, handle.Glint);
    }

    private static void Hammer(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0xa8794a);
        StreetRamp iron = StreetRamp.Hex(0x8a90a0);
        Beam(c, 0, 15, -1, 1, -1, 1, wood);
        Beam(c, 0, 5, -1, 1, -1, 1, StreetRamp.Hex(0x3a3a46));

        // The flat face on one side of the head and the forked claw curling back on the other.
        Beam(c, 13.5f, 17, -3, 5, -3, 5, iron);
        Beam(c, 12.5f, 18, 5, 8, 5, 8, StreetRamp.Of(iron.Dark));
        c.Line(15, 3, 12, 2, iron.Mid, 2);
        c.Line(12, 2, 9, 3, iron.Mid, 2);
        c.Line(9, 3, 7, 6, iron.Light, 1);
        c.Line(15, 5, 11, 4, iron.Dark, 1);
        c.Line(11, 4, 10, 6, iron.Dark, 1);
        c.Set(16, 6, iron.Glint);
        c.Set(4, 19, wood.Deep);
    }
}
