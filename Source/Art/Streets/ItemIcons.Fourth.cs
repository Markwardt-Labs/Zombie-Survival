namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icons of the fourth round: thrown weapons, bows, traps, melee weapons, repair kits, remedies and drinks; returns false for ids it does not know.
    private static bool FourthItem(PixelCanvas c, string itemId)
    {
        Action<PixelCanvas>? paint = itemId switch
        {
            "throwingknife" => ThrowingKnife,
            "throwingaxe" => ThrowingAxe,
            "javelin" => Javelin,
            "bolas" => Bolas,
            "bow" => HuntingBow,
            "compoundbow" => CompoundBow,
            "arrow" => Arrows,
            "glasstrap" => GlassTrap,
            "firetrap" => FireTrap,
            "boningknife" => BoningKnife,
            "bicyclechain" => BicycleChain,
            "quarterstaff" => Quarterstaff,
            "ironmace" => IronMace,
            "quickpatch" => TapePatch,
            "masterkit" => ArmorersKit,
            "tailorkit" => TailorsKit,
            "pressuredressing" => PressureDressing,
            "tourniquet" => Tourniquet,
            "clottingpowder" => ClottingPowder,
            "willowtea" => WillowTea,
            "salttabs" => SaltTablets,
            "hotcocoa" => HotCocoa,
            "gingertea" => GingerTea,
            "iodine" => IodineSwab,
            "chickensoup" => ChickenSoup,
            "moonshine" => Moonshine,
            "dentedcan" => DentedCan,
            "glucose" => GlucoseGel,
            "hardtack" => Hardtack,
            _ => null,
        };

        paint?.Invoke(c);
        return paint != null;
    }

    private static void ThrowingKnife(PixelCanvas c)
    {
        StreetRamp blade = StreetRamp.Hex(0xb4bccc);
        StreetRamp wrap = StreetRamp.Hex(0x3a3a52);
        Beam(c, 2, 7, -1, 1, -1, 1, wrap);
        Beam(c, 7, 11, -2, 2, -2, 2, blade);
        Beam(c, 11, 19, -2, 2, 0, 0, blade);
        c.Set(10, 13, wrap.Deep);
        c.Set(4, 17, StreetPalette.Hex(0xd04a3a));
        c.Set(13, 8, Colors.White);
        c.Set(15, 6, Colors.White);
        c.Set(17, 9, blade.Dark);
        c.Set(19, 11, blade.Dark);
    }

    private static void ThrowingAxe(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x9a6a3a);
        StreetRamp steel = StreetRamp.Hex(0x7a8292);
        Beam(c, 0, 16, -1, 1, -1, 1, wood);
        c.Polygon([new(13, 3), new(20, 3), new(21, 9), new(17, 8), new(15, 10)], steel.Mid);
        c.Line(13, 3, 20, 3, steel.Light);
        c.Line(20, 3, 21, 9, steel.Glint);
        c.Line(15, 10, 17, 8, steel.Dark);
        c.Set(15, 6, steel.Deep);
        c.Set(3, 20, wood.Deep);
        c.Set(5, 18, wood.Deep);
        c.Set(8, 15, wood.Glint);
    }

    private static void Javelin(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0xc09a62);
        StreetRamp steel = StreetRamp.Hex(0x9aa2b2);
        Beam(c, 0, 17, 0, 0, 0, 0, wood);
        Beam(c, 15, 19.5f, -2, 2, 0, 0, steel);
        c.Set(21, 2, steel.Glint);
        c.Rect(7, 14, 3, 1, StreetPalette.Hex(0xb8442e));
        c.Rect(9, 12, 3, 1, StreetPalette.Hex(0xb8442e));
        c.Set(2, 21, StreetPalette.Hex(0xe8e0d0));
        c.Set(3, 20, StreetPalette.Hex(0xe8e0d0));
        c.Set(1, 20, StreetPalette.Hex(0xe8e0d0));
        c.Set(3, 22, StreetPalette.Hex(0xe8e0d0));
        c.Set(5, 18, wood.Light);
    }

    private static void Bolas(PixelCanvas c)
    {
        StreetRamp cord = StreetRamp.Hex(0xb89a62);
        StreetRamp stone = StreetRamp.Hex(0x6a6e7a);
        c.Line(12, 11, 5, 6, cord.Mid);
        c.Line(12, 11, 19, 6, cord.Mid);
        c.Line(12, 11, 12, 17, cord.Mid);
        c.Rect(11, 10, 3, 3, cord.Dark);
        c.Ellipse(2, 2, 6, 6, stone.Mid);
        c.Ellipse(16, 2, 6, 6, stone.Mid);
        c.Ellipse(9, 16, 6, 6, stone.Mid);
        c.Set(3, 3, stone.Glint);
        c.Set(17, 3, stone.Glint);
        c.Set(10, 17, stone.Glint);
        c.Set(6, 6, stone.Deep);
        c.Set(20, 6, stone.Deep);
        c.Set(13, 20, stone.Deep);
    }

    private static void HuntingBow(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x8a5a2e);
        Color str = StreetPalette.Hex(0xe0d8c0);
        c.Line(8, 1, 14, 6, wood.Mid, 2);
        c.Line(14, 6, 17, 12, wood.Mid, 2);
        c.Line(17, 12, 14, 18, wood.Mid, 2);
        c.Line(14, 18, 8, 22, wood.Mid, 2);
        c.Line(8, 1, 8, 22, str);
        c.Rect(16, 10, 2, 5, StreetPalette.Hex(0x3a2a22));
        c.Set(14, 5, wood.Light);
        c.Set(15, 7, wood.Light);
        c.Set(16, 10, wood.Glint);
        c.Set(14, 19, wood.Dark);
    }

    private static void CompoundBow(PixelCanvas c)
    {
        StreetRamp limb = StreetRamp.Hex(0x3a4250);
        StreetRamp steel = StreetRamp.Hex(0x9aa2b2);
        Color str = StreetPalette.Hex(0xd8d4c8);
        c.Line(18, 2, 13, 7, limb.Mid, 2);
        c.Line(13, 7, 15, 12, limb.Light, 3);
        c.Line(15, 12, 13, 17, limb.Light, 3);
        c.Line(13, 17, 18, 22, limb.Mid, 2);
        c.Ellipse(16, 1, 5, 5, steel.Mid);
        c.Ellipse(16, 18, 5, 5, steel.Mid);
        c.Set(18, 3, limb.Deep);
        c.Set(18, 20, limb.Deep);
        c.Line(18, 3, 5, 12, str);
        c.Line(5, 12, 18, 20, str);
        c.Line(18, 3, 18, 20, steel.Dark);
        c.Rect(12, 10, 2, 4, StreetPalette.Hex(0xc8442e));
        c.Set(5, 11, StreetPalette.Hex(0xc8442e));
    }

    private static void Arrows(PixelCanvas c)
    {
        StreetRamp shaft = StreetRamp.Hex(0xc8a468);
        StreetRamp steel = StreetRamp.Hex(0xa8b0c0);
        Color feather = StreetPalette.Hex(0xd8443a);
        for (int i = 0; i < 2; i++)
        {
            int dx = i * 5;
            int dy = i * -2;
            c.Line(2 + dx, 20 + dy, 17 + dx, 5 + dy, shaft.Mid);
            c.Polygon([new(17 + dx, 3 + dy), new(21 + dx, 3 + dy), new(21 + dx, 7 + dy), new(19 + dx, 6 + dy)], steel.Mid);
            c.Set(20 + dx, 4 + dy, steel.Glint);
            c.Line(2 + dx, 17 + dy, 5 + dx, 20 + dy, feather);
            c.Line(3 + dx, 16 + dy, 7 + dx, 20 + dy, feather);
        }
    }

    private static void GlassTrap(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0x58b49a);
        StreetRamp wire = StreetRamp.Hex(0x7a808e);
        StreetPaint.Slab(c, 2, 17, 20, 4, StreetRamp.Hex(0x5a4a3c));
        c.Line(2, 17, 8, 9, wire.Mid);
        c.Line(8, 9, 14, 17, wire.Mid);
        c.Line(14, 9, 22, 17, wire.Dark);
        c.Polygon([new(3, 17), new(5, 8), new(8, 17)], glass.Mid);
        c.Polygon([new(9, 17), new(12, 5), new(15, 17)], glass.Light);
        c.Polygon([new(16, 17), new(19, 9), new(21, 17)], glass.Dark);
        c.Line(12, 6, 11, 12, glass.Glint);
        c.Line(5, 9, 5, 14, glass.Glint);
        c.Set(19, 11, glass.Glint);
        c.Rect(9, 2, 5, 3, wire.Dark);
        c.Set(10, 2, wire.Glint);
    }

    private static void FireTrap(PixelCanvas c)
    {
        StreetRamp jar = StreetRamp.Hex(0x9ac0c8);
        StreetRamp fuel = StreetRamp.Hex(0xe8902a);
        c.Rect(7, 9, 10, 11, jar.Dark);
        c.Rect(8, 10, 8, 9, jar.Mid);
        c.Rect(8, 13, 8, 6, fuel.Mid);
        c.Rect(8, 13, 8, 1, fuel.Glint);
        c.Rect(8, 3, 8, 3, StreetPalette.Hex(0x6a6e7a));
        c.Rect(9, 6, 6, 3, jar.Dark);
        c.Set(9, 11, jar.Glint);
        c.Set(9, 12, jar.Glint);
        c.Polygon([new(12, 0), new(14, 3), new(12, 4), new(10, 3)], StreetPalette.Hex(0xf0c040));
        c.Set(12, 2, Colors.White);
        c.Line(1, 21, 8, 19, StreetPalette.Hex(0xc8c0a8));
        c.Line(16, 19, 22, 21, StreetPalette.Hex(0xc8c0a8));
        c.Set(1, 20, StreetPalette.Hex(0x7a808e));
        c.Set(22, 20, StreetPalette.Hex(0x7a808e));
    }

    private static void BoningKnife(PixelCanvas c)
    {
        StreetRamp blade = StreetRamp.Hex(0xc8d0dc);
        StreetRamp grip = StreetRamp.Hex(0x6a3a28);
        Beam(c, 0, 6, -1, 1, -1, 1, grip);
        Beam(c, 6, 7.5f, -2, 2, -2, 2, StreetRamp.Hex(0x8a8e9a));
        c.Polygon([new(10, 12), new(14, 9), new(18, 5), new(21, 2), new(20, 7), new(17, 11), new(13, 14)], blade.Mid);
        c.Line(10, 12, 21, 2, blade.Glint);
        c.Line(13, 14, 20, 7, blade.Dark);
        c.Set(4, 18, grip.Light);
        c.Set(6, 16, grip.Light);
        c.Set(2, 21, grip.Deep);
    }

    private static void BicycleChain(PixelCanvas c)
    {
        StreetRamp link = StreetRamp.Hex(0x7a808e);
        StreetRamp rag = StreetRamp.Hex(0xb0483a);
        c.Rect(2, 17, 5, 5, rag.Mid);
        c.Rect(2, 17, 5, 1, rag.Light);
        c.Rect(3, 19, 4, 1, rag.Deep);
        int x = 7;
        int y = 16;
        for (int i = 0; i < 6; i++)
        {
            bool flat = i % 2 == 0;
            c.Frame(x, flat ? y : y - 1, flat ? 4 : 3, flat ? 3 : 4, flat ? link.Light : link.Dark);
            x += 2;
            y -= 2;
        }

        c.Set(19, 3, link.Glint);
        c.Set(9, 16, link.Glint);
    }

    private static void Quarterstaff(PixelCanvas c)
    {
        StreetRamp ash = StreetRamp.Hex(0xb48a56);
        StreetRamp band = StreetRamp.Hex(0x6a6e7a);
        Beam(c, 0, 19.5f, -1, 1, -1, 1, ash);
        Beam(c, 0, 1.5f, -1, 1, -1, 1, band);
        Beam(c, 18, 19.5f, -1, 1, -1, 1, band);
        Beam(c, 5, 6, -1, 1, -1, 1, StreetRamp.Hex(0x5a3a2a));
        Beam(c, 13, 14, -1, 1, -1, 1, StreetRamp.Hex(0x5a3a2a));
        c.Set(9, 12, ash.Deep);
        c.Set(15, 6, ash.Glint);
    }

    private static void IronMace(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x7a5030);
        StreetRamp iron = StreetRamp.Hex(0x5a606e);
        Beam(c, 0, 13, -1, 1, -1, 1, wood);
        c.Ellipse(11, 2, 9, 9, iron.Mid);
        c.Rect(13, 4, 5, 1, iron.Light);
        c.Line(13, 9, 18, 9, iron.Dark);
        c.Set(13, 3, iron.Glint);
        c.Set(15, 6, iron.Deep);
        c.Set(10, 6, iron.Light);
        c.Set(21, 6, iron.Light);
        c.Set(15, 1, iron.Light);
        c.Set(15, 12, iron.Dark);
        c.Set(11, 2, iron.Mid);
        c.Set(20, 11, iron.Dark);
        c.Set(3, 20, wood.Deep);
    }

    private static void TapePatch(PixelCanvas c)
    {
        StreetRamp tape = StreetRamp.Hex(0xa8acb8);
        c.Polygon([new(3, 5), new(20, 4), new(21, 18), new(4, 19)], tape.Mid);
        c.Rect(4, 5, 16, 1, tape.Light);
        c.Rect(4, 18, 16, 1, tape.Dark);
        c.Line(6, 9, 18, 9, tape.Dark);
        c.Line(6, 13, 18, 13, tape.Dark);
        c.Line(8, 6, 8, 17, tape.Light);
        c.Line(16, 6, 16, 17, tape.Light);
        c.Polygon([new(15, 19), new(21, 18), new(21, 22), new(18, 21)], tape.Dark);
        c.Set(5, 6, tape.Glint);
        c.Set(10, 5, tape.Glint);
    }

    private static void ArmorersKit(PixelCanvas c)
    {
        StreetRamp box = StreetRamp.Hex(0xb4402c);
        StreetRamp steel = StreetRamp.Hex(0xaab0bc);
        c.Rect(2, 8, 20, 13, box.Mid);
        c.Rect(2, 8, 20, 2, box.Light);
        c.Rect(2, 19, 20, 2, box.Dark);
        c.Rect(2, 13, 20, 1, box.Deep);
        c.Rect(10, 12, 4, 3, steel.Dark);
        c.Set(11, 13, steel.Glint);
        c.Line(8, 8, 8, 5, steel.Dark);
        c.Line(16, 8, 16, 5, steel.Dark);
        c.Line(8, 5, 16, 5, steel.Mid, 2);
        c.Line(4, 3, 9, 3, steel.Light, 2);
        c.Line(18, 1, 21, 4, steel.Light, 2);
        c.Set(3, 9, steel.Glint);
        c.Set(20, 9, steel.Glint);
    }

    private static void TailorsKit(PixelCanvas c)
    {
        StreetRamp tin = StreetRamp.Hex(0x3a7a68);
        StreetRamp thread = StreetRamp.Hex(0xd8c04a);
        c.Rect(2, 12, 20, 9, tin.Mid);
        c.Rect(2, 12, 20, 2, tin.Light);
        c.Rect(2, 19, 20, 2, tin.Dark);
        c.Rect(6, 4, 7, 8, thread.Mid);
        c.Rect(5, 3, 9, 2, tin.Glint);
        c.Rect(5, 11, 9, 2, tin.Glint);
        c.Line(7, 6, 12, 6, thread.Dark);
        c.Line(7, 8, 12, 8, thread.Dark);
        c.Line(7, 10, 12, 10, thread.Light);
        c.Line(19, 1, 16, 10, StreetPalette.Hex(0xd8dce4));
        c.Set(19, 1, Colors.White);
        c.Set(18, 3, StreetPalette.Hex(0xc8443a));
        c.Set(17, 2, StreetPalette.Hex(0xc8443a));
        c.Rect(15, 16, 4, 2, tin.Deep);
    }

    private static void PressureDressing(PixelCanvas c)
    {
        StreetRamp pad = StreetRamp.Hex(0xe8e4d8);
        StreetRamp strap = StreetRamp.Hex(0x4a6a9a);
        c.Rect(2, 8, 20, 9, strap.Mid);
        c.Rect(2, 8, 20, 1, strap.Light);
        c.Rect(2, 16, 20, 1, strap.Dark);
        c.Rect(6, 5, 12, 15, pad.Mid);
        c.Rect(6, 5, 12, 1, pad.Light);
        c.Rect(6, 19, 12, 1, pad.Dark);
        c.Rect(6, 5, 1, 15, pad.Light);
        c.Rect(17, 5, 1, 15, pad.Dark);
        c.Rect(11, 8, 2, 8, StreetPalette.Hex(0xc8383a));
        c.Rect(9, 11, 6, 2, StreetPalette.Hex(0xc8383a));
        c.Rect(19, 10, 2, 2, strap.Deep);
    }

    private static void Tourniquet(PixelCanvas c)
    {
        StreetRamp band = StreetRamp.Hex(0x3a4a34);
        StreetRamp rod = StreetRamp.Hex(0x1e1e24);
        c.Rect(2, 7, 20, 3, band.Mid);
        c.Rect(2, 7, 20, 1, band.Light);
        c.Rect(2, 15, 20, 3, band.Mid);
        c.Rect(2, 17, 20, 1, band.Dark);
        c.Rect(2, 7, 3, 11, band.Dark);
        c.Rect(19, 7, 3, 11, band.Dark);
        c.Rect(10, 6, 5, 13, StreetPalette.Hex(0x6a6e7a));
        c.Rect(10, 6, 1, 13, StreetPalette.Hex(0xaab0bc));
        c.Line(8, 4, 17, 21, rod.Light, 2);
        c.Set(8, 4, rod.Glint);
        c.Line(6, 12, 8, 12, StreetPalette.Hex(0xe0d020));
        c.Line(16, 12, 18, 12, StreetPalette.Hex(0xe0d020));
    }

    private static void ClottingPowder(PixelCanvas c)
    {
        StreetRamp foil = StreetRamp.Hex(0xe8e0d0);
        c.Polygon([new(5, 3), new(18, 3), new(19, 17), new(4, 17)], foil.Mid);
        c.Rect(5, 3, 14, 1, foil.Light);
        c.Rect(4, 4, 15, 1, foil.Dark);
        c.Rect(5, 8, 13, 5, StreetPalette.Hex(0xb8303a));
        c.Rect(7, 9, 2, 3, foil.Light);
        c.Rect(10, 9, 2, 1, foil.Light);
        c.Rect(10, 11, 5, 1, foil.Light);
        c.Rect(15, 9, 2, 3, foil.Light);
        c.Set(6, 4, foil.Glint);
        for (int i = 0; i < 6; i++)
        {
            c.Set(4 + (i * 3), 17 + (i % 2), StreetPalette.Hex(0xf4f0e8));
        }

        c.Rect(7, 19, 9, 2, StreetPalette.Hex(0xf4f0e8));
        c.Set(8, 18, StreetPalette.Hex(0xf4f0e8));
        c.Set(14, 18, StreetPalette.Hex(0xf4f0e8));
        c.Set(10, 20, StreetPalette.Hex(0xc8c0b0));
    }

    private static void Mug(PixelCanvas c, StreetRamp ceramic, Color drink)
    {
        c.Rect(4, 9, 12, 12, ceramic.Mid);
        c.Rect(4, 9, 2, 12, ceramic.Light);
        c.Rect(14, 9, 2, 12, ceramic.Dark);
        c.Rect(4, 19, 12, 2, ceramic.Dark);
        c.Rect(5, 9, 10, 2, drink);
        c.Frame(16, 11, 5, 7, ceramic.Dark);
        c.Frame(17, 12, 3, 5, ceramic.Mid);
        c.Set(5, 10, drink.Highlighted(0.3f));
    }

    private static void WillowTea(PixelCanvas c)
    {
        Mug(c, StreetRamp.Hex(0xe8e0c8), StreetPalette.Hex(0x9a6a2a));
        c.Line(9, 9, 8, 3, StreetPalette.Hex(0xd8d0c0));
        c.Rect(6, 1, 4, 3, StreetPalette.Hex(0x8a6a3a));
        c.Polygon([new(13, 3), new(16, 1), new(17, 4), new(14, 6)], StreetPalette.Hex(0x6a9a4a));
        c.Line(13, 5, 16, 2, StreetPalette.Hex(0xa8d078));
    }

    private static void HotCocoa(PixelCanvas c)
    {
        Mug(c, StreetRamp.Hex(0xc8403a), StreetPalette.Hex(0x4a2a1a));
        c.Ellipse(6, 7, 4, 3, StreetPalette.Hex(0xf8f4ec));
        c.Ellipse(10, 6, 4, 3, StreetPalette.Hex(0xf8f4ec));
        c.Set(7, 8, Colors.White);
        c.Line(6, 5, 7, 2, StreetPalette.Hex(0xe0e4e8));
        c.Line(12, 4, 11, 1, StreetPalette.Hex(0xe0e4e8));
        c.Rect(6, 13, 8, 1, StreetPalette.Hex(0xf0d8a0));
    }

    private static void GingerTea(PixelCanvas c)
    {
        StreetRamp cup = StreetRamp.Hex(0xe8ecf0);
        c.Polygon([new(3, 8), new(19, 8), new(17, 18), new(5, 18)], cup.Mid);
        c.Rect(4, 8, 14, 3, StreetPalette.Hex(0xd89a2a));
        c.Rect(4, 8, 14, 1, StreetPalette.Hex(0xf0c85a));
        c.Line(5, 12, 7, 17, cup.Light);
        c.Line(17, 12, 16, 17, cup.Dark);
        c.Frame(18, 10, 4, 5, cup.Dark);
        c.Rect(3, 19, 17, 2, cup.Dark);
        c.Rect(5, 18, 12, 1, cup.Mid);
        c.Ellipse(8, 5, 5, 4, StreetPalette.Hex(0xd8b060));
        c.Set(9, 6, StreetPalette.Hex(0xf4e4a8));
        c.Set(11, 7, StreetPalette.Hex(0xa8803a));
        c.Set(12, 4, StreetPalette.Hex(0xe0e4e8));
    }

    private static void SaltTablets(PixelCanvas c)
    {
        StreetRamp tin = StreetRamp.Hex(0x4a7ab8);
        c.Rect(3, 12, 14, 9, tin.Mid);
        c.Rect(3, 12, 14, 2, tin.Light);
        c.Rect(3, 19, 14, 2, tin.Dark);
        c.Rect(4, 10, 12, 2, tin.Glint);
        c.Rect(7, 15, 6, 3, StreetPalette.Hex(0xf0f0f4));
        c.Set(8, 16, StreetPalette.Hex(0x4a7ab8));
        c.Set(10, 16, StreetPalette.Hex(0x4a7ab8));
        c.Set(12, 16, StreetPalette.Hex(0x4a7ab8));
        for (int i = 0; i < 4; i++)
        {
            c.Ellipse(14 + (i % 2 * 3), 3 + (i * 4), 4, 3, StreetPalette.Hex(0xf4f4f8));
            c.Set(15 + (i % 2 * 3), 3 + (i * 4), Colors.White);
            c.Set(16 + (i % 2 * 3), 4 + (i * 4), StreetPalette.Hex(0xb8bcc8));
        }
    }

    private static void IodineSwab(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0x8a4a1a);
        c.Rect(3, 9, 9, 12, glass.Mid);
        c.Rect(3, 9, 2, 12, glass.Light);
        c.Rect(10, 9, 2, 12, glass.Dark);
        c.Rect(3, 19, 9, 2, glass.Deep);
        c.Rect(4, 13, 7, 4, StreetPalette.Hex(0xe8dcc8));
        c.Rect(5, 14, 5, 1, glass.Dark);
        c.Rect(5, 16, 3, 1, glass.Dark);
        c.Rect(5, 5, 5, 4, StreetPalette.Hex(0xe8902a));
        c.Rect(5, 5, 5, 1, StreetPalette.Hex(0xf8c050));
        c.Set(4, 10, glass.Glint);
        c.Line(20, 3, 15, 20, StreetPalette.Hex(0xd8c8a0));
        c.Line(21, 3, 16, 20, StreetPalette.Hex(0xb8a478));
        c.Ellipse(18, 1, 5, 5, StreetPalette.Hex(0xc87a1a));
        c.Set(19, 2, StreetPalette.Hex(0xf8c050));
    }

    private static void ChickenSoup(PixelCanvas c)
    {
        StreetRamp pot = StreetRamp.Hex(0x6a6e7a);
        StreetRamp broth = StreetRamp.Hex(0xe8b83a);
        c.Polygon([new(2, 10), new(22, 10), new(20, 20), new(4, 20)], pot.Mid);
        c.Rect(3, 10, 18, 1, pot.Light);
        c.Rect(4, 18, 16, 2, pot.Dark);
        c.Rect(0, 11, 3, 2, pot.Dark);
        c.Rect(21, 11, 3, 2, pot.Dark);
        c.Rect(3, 7, 18, 4, broth.Mid);
        c.Rect(3, 7, 18, 1, broth.Glint);
        c.Ellipse(6, 8, 4, 2, StreetPalette.Hex(0xf0e0b0));
        c.Rect(12, 8, 2, 2, StreetPalette.Hex(0xe87a2a));
        c.Rect(16, 8, 2, 2, StreetPalette.Hex(0x6aa04a));
        c.Set(5, 14, pot.Glint);
        c.Line(8, 6, 9, 3, StreetPalette.Hex(0xe0e4e8));
        c.Line(15, 5, 14, 2, StreetPalette.Hex(0xe0e4e8));
    }

    private static void Moonshine(PixelCanvas c)
    {
        StreetRamp jug = StreetRamp.Hex(0x7a8a6a);
        c.Polygon([new(6, 11), new(16, 11), new(18, 21), new(4, 21)], jug.Mid);
        c.Rect(5, 12, 2, 9, jug.Light);
        c.Rect(15, 12, 2, 9, jug.Dark);
        c.Rect(4, 20, 14, 1, jug.Deep);
        c.Rect(8, 6, 6, 5, jug.Mid);
        c.Rect(9, 3, 4, 3, StreetPalette.Hex(0xb8884a));
        c.Rect(9, 3, 4, 1, StreetPalette.Hex(0xe0b878));
        c.Frame(15, 7, 5, 6, jug.Dark);
        c.Rect(7, 14, 8, 5, StreetPalette.Hex(0xe8dcc0));
        c.Line(8, 15, 10, 18, StreetPalette.Hex(0x1c1620));
        c.Line(10, 15, 8, 18, StreetPalette.Hex(0x1c1620));
        c.Line(12, 15, 14, 18, StreetPalette.Hex(0x1c1620));
        c.Line(14, 15, 12, 18, StreetPalette.Hex(0x1c1620));
        c.Set(7, 13, jug.Glint);
    }

    private static void DentedCan(PixelCanvas c)
    {
        StreetRamp tin = StreetRamp.Hex(0x9aa0ac);
        c.Rect(5, 4, 14, 17, tin.Mid);
        c.Rect(5, 4, 3, 17, tin.Light);
        c.Rect(16, 4, 3, 17, tin.Dark);
        c.Rect(4, 3, 16, 2, tin.Glint);
        c.Rect(4, 20, 16, 2, tin.Dark);
        c.Rect(4, 8, 16, 1, tin.Deep);
        c.Rect(4, 15, 16, 1, tin.Deep);
        c.Polygon([new(10, 9), new(15, 11), new(13, 14), new(9, 13)], tin.Dark);
        c.Set(10, 10, tin.Deep);
        c.Set(14, 12, tin.Glint);
        c.Rect(3, 10, 2, 4, tin.Mid);
        c.Rect(19, 11, 2, 4, tin.Dark);
        c.Set(8, 6, StreetPalette.Hex(0xa8602a));
        c.Set(9, 7, StreetPalette.Hex(0xa8602a));
    }

    private static void GlucoseGel(PixelCanvas c)
    {
        StreetRamp pack = StreetRamp.Hex(0xe8742a);
        c.Polygon([new(7, 5), new(17, 5), new(18, 21), new(6, 21)], pack.Mid);
        c.Rect(7, 5, 10, 1, pack.Light);
        c.Rect(6, 3, 12, 2, pack.Dark);
        for (int i = 0; i < 5; i++)
        {
            c.Set(7 + (i * 2), 3, pack.Deep);
        }

        c.Rect(8, 10, 8, 7, StreetPalette.Hex(0xf8f0e0));
        c.Rect(10, 11, 4, 2, pack.Mid);
        c.Rect(9, 14, 6, 1, pack.Dark);
        c.Set(8, 7, pack.Glint);
        c.Set(8, 8, pack.Glint);
        c.Ellipse(11, 0, 3, 3, StreetPalette.Hex(0xf8c030));
        c.Line(12, 4, 12, 5, StreetPalette.Hex(0xf8c030));
    }

    private static void Hardtack(PixelCanvas c)
    {
        StreetRamp bread = StreetRamp.Hex(0xc8a468);
        c.Polygon([new(3, 6), new(18, 3), new(21, 17), new(6, 20)], bread.Mid);
        c.Line(3, 6, 18, 3, bread.Light, 2);
        c.Line(6, 20, 21, 17, bread.Dark, 2);
        c.Line(3, 7, 6, 20, bread.Light);
        c.Line(18, 3, 21, 17, bread.Dark);
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                c.Set(7 + (col * 4) + row, 7 + (row * 4) - col, bread.Deep);
            }
        }

        c.Set(5, 8, bread.Glint);
        c.Set(10, 5, bread.Glint);
        c.Set(15, 14, bread.Deep);
        c.Set(19, 10, bread.Light);
    }
}
