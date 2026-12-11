namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icons of the seventh wave of goods: ten melee weapons, ten pieces of clothing and armor and fifteen foods and remedies; returns false for ids it does not know.
    private static bool EighthItem(PixelCanvas c, string itemId)
    {
        Action<PixelCanvas>? paint = itemId switch
        {
            "pitchfork" => PitchforkIcon,
            "tonfa" => TonfaIcon,
            "warhammer" => WarHammerIcon,
            "poker" => PokerIcon,
            "rollingpin" => RollingPinIcon,
            "trenchknife" => TrenchKnifeIcon,
            "mallet" => MalletIcon,
            "pikepole" => PikePoleIcon,
            "cane" => CaneIcon,
            "hedgeshears" => HedgeShearsIcon,
            "woolcap" => WoolCapIcon,
            "sunhat" => SunHatIcon,
            "leatherhood" => LeatherHoodIcon,
            "sallet" => SalletIcon,
            "oilskin" => OilskinIcon,
            "woolcoat" => WoolCoatIcon,
            "huntingcloak" => HuntingCloakIcon,
            "concealvest" => ConcealVestIcon,
            "brigandine" => BrigandineIcon,
            "tireplate" => TirePlateIcon,
            "coughsyrup" => CoughSyrupIcon,
            "caffeinepills" => CaffeinePillsIcon,
            "ibuprofen" => IbuprofenIcon,
            "smellingsalts" => SmellingSaltsIcon,
            "chamomile" => ChamomileIcon,
            "ginsengtea" => GinsengTeaIcon,
            "valerianroot" => ValerianRootIcon,
            "aloegel" => AloeGelIcon,
            "pemmican" => PemmicanIcon,
            "cornbread" => CornbreadIcon,
            "venisonstew" => GameStewIcon,
            "farmersoup" => FarmerSoupIcon,
            "mulledcider" => MulledCiderIcon,
            "hardcider" => HardCiderIcon,
            "saltpork" => SaltPorkIcon,
            _ => null,
        };

        paint?.Invoke(c);
        return paint != null;
    }

    private static void PitchforkIcon(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0xb08a58);
        StreetRamp steel = StreetRamp.Hex(0x9aa2ae);
        c.Line(2, 22, 14, 10, wood.Mid, 2);
        c.Line(3, 21, 13, 11, wood.Light, 1);
        c.Line(12, 8, 18, 14, steel.Dark, 2);
        c.Line(12, 8, 13, 1, steel.Mid, 1);
        c.Line(15, 11, 20, 4, steel.Mid, 1);
        c.Line(18, 14, 23, 9, steel.Mid, 1);
        c.Set(13, 2, steel.Glint);
        c.Set(20, 5, steel.Glint);
        c.Set(23, 10, steel.Glint);
    }

    private static void TonfaIcon(PixelCanvas c)
    {
        StreetRamp body = StreetRamp.Hex(0x2c2c34);
        StreetRamp grip = StreetRamp.Hex(0x5a5a68);
        c.Line(3, 21, 20, 4, body.Mid, 3);
        c.Line(3, 20, 19, 4, body.Light, 1);
        c.Line(4, 22, 21, 5, body.Deep, 1);
        c.Line(8, 12, 12, 16, grip.Mid, 3);
        c.Line(9, 11, 13, 15, grip.Light, 1);
        c.Rect(2, 20, 3, 3, grip.Dark);
        c.Set(19, 5, body.Glint);
    }

    private static void WarHammerIcon(PixelCanvas c)
    {
        StreetRamp iron = StreetRamp.Hex(0x707680);
        StreetRamp wood = StreetRamp.Hex(0x8a6038);
        c.Line(2, 22, 14, 10, wood.Mid, 2);
        c.Line(3, 21, 13, 11, wood.Light, 1);
        c.Polygon([new(10, 8), new(16, 2), new(22, 7), new(16, 12)], iron.Mid);
        c.Line(10, 8, 16, 2, iron.Light, 1);
        c.Line(16, 12, 22, 7, iron.Deep, 1);
        c.Line(10, 8, 6, 5, iron.Dark, 2);
        c.Set(5, 4, iron.Glint);
        c.Set(15, 4, iron.Glint);
    }

    private static void PokerIcon(PixelCanvas c)
    {
        StreetRamp iron = StreetRamp.Hex(0x3e4048);
        StreetRamp brass = StreetRamp.Hex(0xc09a40);
        c.Line(5, 20, 18, 7, iron.Mid, 2);
        c.Line(6, 19, 18, 7, iron.Light, 1);
        c.Line(18, 7, 21, 4, iron.Mid, 1);
        c.Line(21, 4, 22, 8, iron.Mid, 1);
        c.Line(22, 8, 20, 10, iron.Dark, 1);
        c.Ellipse(1, 18, 6, 6, brass.Mid);
        c.Ellipse(2, 19, 3, 3, brass.Light);
        c.Set(3, 19, brass.Glint);
        c.Set(21, 4, iron.Glint);
    }

    private static void RollingPinIcon(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0xd2a868);
        c.Line(6, 17, 17, 6, wood.Mid, 7);
        c.Line(6, 16, 17, 5, wood.Light, 2);
        c.Line(7, 19, 18, 8, wood.Dark, 1);
        c.Line(1, 22, 6, 17, wood.Dark, 3);
        c.Line(17, 6, 22, 1, wood.Dark, 3);
        c.Line(1, 21, 4, 18, wood.Mid, 1);
        c.Set(10, 11, wood.Glint);
        c.Set(13, 8, wood.Glint);
    }

    private static void TrenchKnifeIcon(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0xb8c0cc);
        StreetRamp brass = StreetRamp.Hex(0xb08a30);
        c.Polygon([new(11, 13), new(19, 3), new(21, 2), new(20, 7), new(14, 15)], steel.Mid);
        c.Line(12, 13, 20, 3, steel.Light, 1);
        c.Line(15, 15, 20, 7, steel.Dark, 1);
        c.Line(10, 14, 5, 19, StreetPalette.Hex(0x4a3020), 3);
        c.Ellipse(8, 14, 4, 4, brass.Mid);
        c.Ellipse(5, 17, 4, 4, brass.Mid);
        c.Ellipse(2, 20, 4, 4, brass.Mid);
        c.Set(9, 15, brass.Glint);
        c.Set(20, 3, steel.Glint);
    }

    private static void MalletIcon(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0xa87848);
        StreetRamp band = StreetRamp.Hex(0x5a5e68);
        c.Line(3, 22, 14, 11, wood.Dark, 2);
        c.Line(4, 21, 13, 12, wood.Light, 1);
        c.Polygon([new(10, 8), new(16, 2), new(22, 8), new(16, 14)], wood.Mid);
        c.Line(11, 7, 17, 3, wood.Light, 2);
        c.Line(10, 8, 16, 14, band.Mid, 1);
        c.Line(22, 8, 16, 14, band.Mid, 1);
        c.Set(14, 5, wood.Glint);
        c.Set(18, 11, wood.Deep);
    }

    private static void PikePoleIcon(PixelCanvas c)
    {
        StreetRamp pole = StreetRamp.Hex(0xc08a38);
        StreetRamp steel = StreetRamp.Hex(0x8a929c);
        c.Line(1, 23, 19, 5, pole.Mid, 2);
        c.Line(2, 22, 18, 6, pole.Light, 1);
        c.Line(19, 5, 22, 2, steel.Mid, 2);
        c.Line(22, 2, 23, 7, steel.Dark, 1);
        c.Line(19, 5, 23, 4, steel.Light, 1);
        c.Rect(5, 17, 2, 2, StreetPalette.Hex(0x3a3a40));
        c.Set(22, 3, steel.Glint);
    }

    private static void CaneIcon(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x3e2a1c);
        StreetRamp silver = StreetRamp.Hex(0xd8dce4);
        c.Line(4, 22, 15, 8, wood.Mid, 2);
        c.Line(5, 21, 15, 8, wood.Light, 1);
        c.Line(15, 8, 16, 3, wood.Mid, 2);
        c.Line(16, 3, 20, 2, wood.Mid, 2);
        c.Line(20, 2, 22, 6, wood.Mid, 2);
        c.Ellipse(11, 10, 4, 3, silver.Mid);
        c.Set(12, 10, silver.Glint);
        c.Rect(3, 21, 3, 2, silver.Dark);
    }

    private static void HedgeShearsIcon(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0xb0b8c4);
        StreetRamp grip = StreetRamp.Hex(0x3a8a46);
        c.Line(12, 12, 19, 2, steel.Mid, 3);
        c.Line(12, 12, 6, 2, steel.Dark, 3);
        c.Line(13, 11, 19, 3, steel.Light, 1);
        c.Line(12, 12, 6, 22, grip.Mid, 3);
        c.Line(12, 12, 18, 22, grip.Dark, 3);
        c.Ellipse(10, 10, 4, 4, steel.Deep);
        c.Set(12, 11, steel.Glint);
        c.Set(19, 3, steel.Glint);
    }

    private static void WoolCapIcon(PixelCanvas c)
    {
        StreetRamp wool = StreetRamp.Hex(0xb0382c);
        c.Ellipse(4, 6, 16, 14, wool.Mid);
        c.Rect(3, 15, 18, 6, wool.Dark);
        for (int x = 5; x <= 19; x += 2)
        {
            c.Line(x, 15, x, 20, wool.Deep, 1);
        }

        c.Ellipse(9, 1, 6, 6, StreetPalette.Hex(0xe8dcc8));
        c.Ellipse(6, 8, 6, 4, wool.Light);
        c.Set(8, 9, wool.Glint);
    }

    private static void SunHatIcon(PixelCanvas c)
    {
        StreetRamp straw = StreetRamp.Hex(0xe0c070);
        c.Ellipse(1, 12, 22, 9, straw.Mid);
        c.Ellipse(7, 4, 10, 12, straw.Light);
        c.Rect(7, 11, 10, 3, StreetPalette.Hex(0xc03a3a));
        c.Line(2, 17, 21, 17, straw.Dark, 1);
        c.Line(5, 19, 18, 19, straw.Deep, 1);
        c.Line(9, 6, 14, 6, straw.Glint, 1);
    }

    private static void LeatherHoodIcon(PixelCanvas c)
    {
        StreetRamp hide = StreetRamp.Hex(0x8a5a30);
        StreetRamp cord = StreetRamp.Hex(0xd8c498);

        // A round crown, cheek flaps and a lace under the chin.
        c.Ellipse(3, 2, 18, 16, hide.Mid);
        c.Polygon([new(3, 10), new(9, 10), new(11, 20), new(7, 21), new(4, 17)], hide.Mid);
        c.Polygon([new(21, 10), new(15, 10), new(13, 20), new(17, 21), new(20, 17)], hide.Dark);
        c.Ellipse(7, 7, 10, 11, StreetPalette.Hex(0x1c1410));
        c.Erase(10, 15, 4, 5);
        c.Line(7, 4, 12, 2, hide.Light, 1);
        c.Line(12, 2, 12, 6, hide.Deep, 1);
        c.Line(10, 18, 14, 21, cord.Mid, 1);
        c.Line(14, 18, 10, 21, cord.Light, 1);
        c.Set(5, 8, hide.Glint);
        c.Set(5, 11, hide.Glint);
        c.Set(18, 9, cord.Mid);
    }

    private static void SalletIcon(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x9098a4);
        c.Ellipse(3, 3, 16, 14, steel.Mid);
        c.Polygon([new(16, 12), new(23, 19), new(18, 22), new(12, 16)], steel.Dark);
        c.Rect(3, 12, 14, 3, steel.Dark);
        c.Rect(4, 9, 11, 2, StreetPalette.Hex(0x14161a));
        c.Line(5, 6, 12, 4, steel.Light, 2);
        c.Line(11, 3, 11, 12, steel.Deep, 1);
        c.Set(7, 5, steel.Glint);
        c.Set(16, 17, steel.Light);
    }

    private static void OilskinIcon(PixelCanvas c)
    {
        StreetRamp slicker = StreetRamp.Hex(0xe0b830);
        c.Polygon([new(7, 3), new(10, 1), new(14, 1), new(17, 3), new(22, 7), new(20, 12), new(19, 22), new(5, 22), new(4, 12), new(2, 7)], slicker.Mid);
        c.Ellipse(8, 1, 8, 6, slicker.Light);
        c.Line(12, 6, 12, 22, slicker.Deep, 1);
        for (int y = 9; y <= 19; y += 4)
        {
            c.Set(10, y, StreetPalette.Hex(0x4a3a10));
        }

        c.Line(5, 20, 19, 20, slicker.Dark, 1);
        c.Set(4, 8, slicker.Glint);
        c.Set(20, 9, slicker.Dark);
    }

    private static void WoolCoatIcon(PixelCanvas c)
    {
        StreetRamp wool = StreetRamp.Hex(0x6a6e78);
        c.Polygon([new(8, 2), new(16, 2), new(22, 6), new(21, 22), new(3, 22), new(2, 6)], wool.Mid);
        c.Polygon([new(8, 2), new(12, 10), new(16, 2)], wool.Deep);
        c.Line(8, 2, 12, 12, wool.Light, 1);
        c.Line(16, 2, 12, 12, wool.Dark, 1);
        c.Line(12, 12, 12, 22, wool.Deep, 1);
        c.Set(14, 14, StreetPalette.Hex(0xd8d0b8));
        c.Set(14, 17, StreetPalette.Hex(0xd8d0b8));
        c.Set(14, 20, StreetPalette.Hex(0xd8d0b8));
        c.Line(4, 8, 4, 20, wool.Light, 1);
    }

    private static void HuntingCloakIcon(PixelCanvas c)
    {
        StreetRamp moss = StreetRamp.Hex(0x586a3c);
        c.Polygon([new(12, 2), new(19, 5), new(22, 21), new(2, 21), new(5, 5)], moss.Mid);
        c.Dither(4, 8, 16, 12, moss.Dark, moss.Light);
        c.Line(12, 2, 5, 5, moss.Light, 1);
        c.Line(12, 2, 19, 5, moss.Dark, 1);
        c.Ellipse(10, 3, 4, 3, StreetPalette.Hex(0xa08a50));
        c.Line(12, 6, 12, 21, moss.Deep, 1);
        c.Set(6, 12, StreetPalette.Hex(0x3a2a1a));
        c.Set(17, 16, StreetPalette.Hex(0x3a2a1a));
    }

    private static void ConcealVestIcon(PixelCanvas c)
    {
        StreetRamp shirt = StreetRamp.Hex(0xb8c4d0);
        StreetRamp plate = StreetRamp.Hex(0x4a5260);
        c.Polygon([new(6, 2), new(10, 4), new(14, 4), new(18, 2), new(22, 6), new(19, 11), new(19, 22), new(5, 22), new(5, 11), new(2, 6)], shirt.Mid);
        c.Polygon([new(10, 4), new(12, 8), new(14, 4)], shirt.Deep);
        c.Rect(7, 9, 4, 6, plate.Mid);
        c.Rect(13, 9, 4, 6, plate.Mid);
        c.Rect(7, 16, 10, 4, plate.Dark);
        c.Line(7, 9, 10, 9, plate.Light, 1);
        c.Line(13, 9, 16, 9, plate.Light, 1);
        c.Line(12, 12, 12, 15, shirt.Dark, 1);
    }

    private static void BrigandineIcon(PixelCanvas c)
    {
        StreetRamp cloth = StreetRamp.Hex(0x7a2a30);
        StreetRamp rivet = StreetRamp.Hex(0xd0aa48);
        c.Polygon([new(7, 2), new(10, 4), new(14, 4), new(17, 2), new(22, 6), new(19, 11), new(19, 22), new(5, 22), new(5, 11), new(2, 6)], cloth.Mid);
        for (int y = 7; y <= 19; y += 4)
        {
            c.Line(5, y, 19, y, cloth.Deep, 1);
            for (int x = 6; x <= 18; x += 3)
            {
                c.Set(x, y + 1, rivet.Mid);
            }
        }

        c.Set(7, 8, rivet.Glint);
        c.Set(15, 12, rivet.Glint);
        c.Line(12, 4, 12, 22, cloth.Dark, 1);
    }

    private static void TirePlateIcon(PixelCanvas c)
    {
        StreetRamp rubber = StreetRamp.Hex(0x2a2a30);
        StreetRamp rope = StreetRamp.Hex(0xb89a60);
        c.Polygon([new(6, 2), new(18, 2), new(22, 7), new(20, 22), new(4, 22), new(2, 7)], rubber.Mid);
        for (int i = 0; i < 6; i++)
        {
            c.Line(4 + (i * 3), 5, 2 + (i * 3), 20, rubber.Light, 1);
        }

        c.Line(7, 4, 17, 20, rope.Mid, 1);
        c.Line(17, 4, 7, 20, rope.Mid, 1);
        c.Line(3, 12, 21, 12, rope.Dark, 1);
        c.Set(12, 12, rope.Glint);
    }

    private static void CoughSyrupIcon(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0x7a3a1c);
        c.Rect(9, 1, 6, 3, StreetPalette.Hex(0xe8e8e8));
        c.Rect(10, 4, 4, 3, glass.Dark);
        c.Polygon([new(6, 8), new(18, 8), new(19, 22), new(5, 22)], glass.Mid);
        c.Rect(7, 12, 10, 6, StreetPalette.Hex(0xf0e8d0));
        c.Rect(11, 13, 2, 4, StreetPalette.Hex(0xc02828));
        c.Rect(9, 14, 6, 2, StreetPalette.Hex(0xc02828));
        c.Line(7, 9, 7, 21, glass.Light, 1);
        c.Set(8, 10, glass.Glint);
    }

    private static void CaffeinePillsIcon(PixelCanvas c)
    {
        StreetRamp bottle = StreetRamp.Hex(0xf0f0f0);
        c.Rect(5, 2, 9, 4, StreetPalette.Hex(0x3a62c0));
        c.Rect(5, 6, 9, 12, bottle.Mid);
        c.Rect(5, 9, 9, 5, StreetPalette.Hex(0x3a62c0));
        c.Rect(7, 10, 5, 3, bottle.Light);
        c.Line(6, 7, 6, 17, bottle.Dark, 1);
        c.Ellipse(16, 16, 4, 3, StreetPalette.Hex(0xe8e0d0));
        c.Ellipse(18, 19, 4, 3, StreetPalette.Hex(0xd8d0c0));
        c.Ellipse(14, 20, 3, 3, StreetPalette.Hex(0xf6f0e0));
        c.Set(8, 11, StreetPalette.Hex(0x3a62c0));
    }

    private static void IbuprofenIcon(PixelCanvas c)
    {
        StreetRamp pack = StreetRamp.Hex(0xe0702c);
        c.Rect(3, 4, 18, 16, pack.Mid);
        c.Rect(3, 4, 18, 3, pack.Light);
        c.Rect(3, 17, 18, 3, pack.Dark);
        for (int x = 6; x <= 17; x += 4)
        {
            c.Ellipse(x, 9, 3, 6, StreetPalette.Hex(0xf2e6d0));
        }

        c.Line(3, 8, 20, 8, pack.Deep, 1);
        c.Set(5, 5, pack.Glint);
    }

    private static void SmellingSaltsIcon(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0x9a6ad0);
        c.Rect(10, 2, 4, 4, StreetPalette.Hex(0xb08858));
        c.Rect(9, 6, 6, 3, glass.Light);
        c.Polygon([new(7, 9), new(17, 9), new(19, 21), new(5, 21)], glass.Mid);
        c.Rect(7, 17, 10, 4, StreetPalette.Hex(0xf0f0f6));
        c.Line(7, 10, 7, 20, glass.Glint, 1);
        c.Set(5, 3, glass.Light);
        c.Set(17, 2, glass.Light);
        c.Set(19, 4, glass.Light);
    }

    private static void ChamomileIcon(PixelCanvas c)
    {
        StreetRamp cup = StreetRamp.Hex(0xf4f0e6);
        c.Ellipse(2, 17, 20, 5, cup.Dark);
        c.Polygon([new(4, 9), new(18, 9), new(16, 20), new(6, 20)], cup.Mid);
        c.Rect(5, 9, 12, 2, StreetPalette.Hex(0xe0c868));
        c.Ellipse(17, 11, 5, 6, cup.Dark);
        c.Ellipse(1, 1, 8, 8, StreetPalette.Hex(0xf8f8f8));
        c.Ellipse(3, 3, 4, 4, StreetPalette.Hex(0xf0c020));
        c.Line(5, 9, 5, 12, StreetPalette.Hex(0x5a8a3a), 1);
        c.Set(14, 2, cup.Dark);
        c.Set(13, 5, cup.Dark);
    }

    private static void GinsengTeaIcon(PixelCanvas c)
    {
        StreetRamp mug = StreetRamp.Hex(0x4a6a8a);
        StreetRamp root = StreetRamp.Hex(0xd8b878);
        c.Rect(3, 10, 14, 11, mug.Mid);
        c.Rect(3, 10, 14, 2, StreetPalette.Hex(0x8a5a2a));
        c.Ellipse(15, 12, 7, 6, mug.Dark);
        c.Ellipse(17, 14, 3, 2, StreetPalette.Hex(0x14161a));
        c.Polygon([new(7, 2), new(10, 2), new(11, 9), new(9, 10), new(6, 8)], root.Mid);
        c.Line(9, 5, 14, 3, root.Light, 1);
        c.Line(8, 8, 4, 10, root.Dark, 1);
        c.Line(4, 11, 4, 20, mug.Light, 1);
    }

    private static void ValerianRootIcon(PixelCanvas c)
    {
        StreetRamp root = StreetRamp.Hex(0xb8986a);
        c.Line(8, 22, 8, 10, root.Mid, 2);
        c.Line(12, 22, 12, 9, root.Dark, 2);
        c.Line(16, 22, 16, 10, root.Mid, 2);
        c.Line(8, 20, 4, 16, root.Mid, 1);
        c.Line(16, 19, 20, 15, root.Mid, 1);
        c.Line(12, 9, 12, 4, StreetPalette.Hex(0x4a8a3a), 1);
        c.Ellipse(8, 1, 3, 3, StreetPalette.Hex(0xf0b8d0));
        c.Ellipse(11, 0, 3, 3, StreetPalette.Hex(0xf0b8d0));
        c.Ellipse(14, 1, 3, 3, StreetPalette.Hex(0xf0b8d0));
        c.Line(7, 14, 17, 14, StreetPalette.Hex(0x8a6a3a), 1);
    }

    private static void AloeGelIcon(PixelCanvas c)
    {
        StreetRamp leaf = StreetRamp.Hex(0x4aaa6a);
        c.Polygon([new(12, 1), new(15, 12), new(9, 12)], leaf.Mid);
        c.Polygon([new(4, 3), new(11, 12), new(6, 13)], leaf.Light);
        c.Polygon([new(20, 3), new(13, 12), new(18, 13)], leaf.Dark);
        c.Rect(5, 12, 14, 9, StreetPalette.Hex(0xc8f0e0));
        c.Rect(5, 12, 14, 2, StreetPalette.Hex(0x9ad8c0));
        c.Rect(7, 15, 10, 4, StreetPalette.Hex(0x58a878));
        c.Set(7, 13, StreetPalette.Hex(0xf6fffa));
        c.Set(12, 3, leaf.Glint);
    }

    private static void PemmicanIcon(PixelCanvas c)
    {
        StreetRamp meat = StreetRamp.Hex(0x7a4a34);
        c.Polygon([new(3, 8), new(20, 6), new(22, 17), new(5, 20)], meat.Mid);
        c.Line(3, 8, 20, 6, meat.Light, 1);
        c.Line(5, 20, 22, 17, meat.Deep, 1);
        c.Set(8, 11, StreetPalette.Hex(0xb02848));
        c.Set(13, 13, StreetPalette.Hex(0xb02848));
        c.Set(17, 10, StreetPalette.Hex(0xb02848));
        c.Set(10, 16, StreetPalette.Hex(0xe8d8a0));
        c.Set(15, 16, StreetPalette.Hex(0xe8d8a0));
        c.Line(12, 5, 12, 21, StreetPalette.Hex(0xc8b890), 1);
        c.Line(4, 13, 21, 12, StreetPalette.Hex(0xc8b890), 1);
    }

    private static void CornbreadIcon(PixelCanvas c)
    {
        StreetRamp corn = StreetRamp.Hex(0xe8c040);
        c.Rect(2, 9, 20, 12, StreetPalette.Hex(0x4a4a52));
        c.Rect(3, 6, 18, 14, corn.Mid);
        c.Rect(3, 6, 18, 3, corn.Light);
        c.Line(9, 6, 9, 19, corn.Dark, 1);
        c.Line(15, 6, 15, 19, corn.Dark, 1);
        c.Line(3, 13, 20, 13, corn.Dark, 1);
        c.Set(5, 7, corn.Glint);
        c.Set(12, 9, StreetPalette.Hex(0xc07820));
        c.Set(18, 16, StreetPalette.Hex(0xc07820));
    }

    private static void GameStewIcon(PixelCanvas c)
    {
        StreetRamp iron = StreetRamp.Hex(0x3e3e46);
        c.Ellipse(2, 8, 20, 6, iron.Mid);
        c.Polygon([new(3, 11), new(21, 11), new(19, 21), new(5, 21)], iron.Dark);
        c.Ellipse(4, 9, 16, 4, StreetPalette.Hex(0x7a4a22));
        c.Ellipse(7, 9, 3, 2, StreetPalette.Hex(0xc87a50));
        c.Ellipse(12, 10, 3, 2, StreetPalette.Hex(0xe08a30));
        c.Ellipse(15, 9, 3, 2, StreetPalette.Hex(0xc87a50));
        c.Line(1, 10, 1, 13, iron.Light, 1);
        c.Line(22, 10, 22, 13, iron.Light, 1);
        c.Line(8, 6, 9, 2, StreetPalette.Hex(0xd8d8d8), 1);
        c.Line(14, 6, 13, 1, StreetPalette.Hex(0xd8d8d8), 1);
    }

    private static void FarmerSoupIcon(PixelCanvas c)
    {
        StreetRamp bowl = StreetRamp.Hex(0xd8d4c8);
        c.Polygon([new(2, 10), new(22, 10), new(19, 20), new(5, 20)], bowl.Mid);
        c.Ellipse(2, 8, 20, 5, StreetPalette.Hex(0xc09848));
        c.Ellipse(5, 9, 3, 2, StreetPalette.Hex(0xf0e8d8));
        c.Ellipse(10, 10, 3, 2, StreetPalette.Hex(0xf0e8d8));
        c.Ellipse(15, 9, 3, 2, StreetPalette.Hex(0xf0e8d8));
        c.Set(8, 11, StreetPalette.Hex(0x4a8a3a));
        c.Set(13, 9, StreetPalette.Hex(0x4a8a3a));
        c.Line(16, 2, 21, 8, StreetPalette.Hex(0x8a6a3a), 1);
        c.Ellipse(14, 1, 4, 3, StreetPalette.Hex(0xb8b8c0));
        c.Rect(7, 20, 10, 2, bowl.Dark);
    }

    private static void MulledCiderIcon(PixelCanvas c)
    {
        StreetRamp mug = StreetRamp.Hex(0xa0602c);
        c.Rect(3, 9, 14, 12, mug.Mid);
        c.Rect(3, 9, 14, 3, StreetPalette.Hex(0xd88a30));
        c.Ellipse(15, 11, 7, 7, mug.Dark);
        c.Ellipse(17, 13, 3, 3, StreetPalette.Hex(0x14161a));
        c.Line(10, 3, 14, 10, StreetPalette.Hex(0x6a3a1c), 2);
        c.Ellipse(2, 5, 7, 5, StreetPalette.Hex(0xf0a030));
        c.Line(5, 5, 5, 9, StreetPalette.Hex(0xf8d890), 1);
        c.Line(4, 12, 4, 20, mug.Light, 1);
        c.Set(8, 2, StreetPalette.Hex(0xd8d8d8));
        c.Set(9, 0, StreetPalette.Hex(0xd8d8d8));
    }

    private static void HardCiderIcon(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0x4a7a3a);
        c.Rect(10, 1, 4, 3, StreetPalette.Hex(0xc8c8d0));
        c.Rect(10, 4, 4, 6, glass.Dark);
        c.Polygon([new(7, 10), new(17, 10), new(18, 22), new(6, 22)], glass.Mid);
        c.Rect(7, 14, 10, 5, StreetPalette.Hex(0xf0e0b0));
        c.Ellipse(9, 14, 5, 5, StreetPalette.Hex(0xc03030));
        c.Line(12, 13, 13, 11, StreetPalette.Hex(0x3a6a2a), 1);
        c.Line(8, 11, 8, 21, glass.Light, 1);
        c.Set(9, 12, glass.Glint);
    }

    private static void SaltPorkIcon(PixelCanvas c)
    {
        StreetRamp pork = StreetRamp.Hex(0xe0a0a0);
        c.Polygon([new(2, 7), new(21, 5), new(22, 18), new(4, 20)], pork.Mid);
        c.Line(2, 9, 21, 7, StreetPalette.Hex(0xf8f0e8), 2);
        c.Line(3, 14, 22, 12, StreetPalette.Hex(0xf8f0e8), 2);
        c.Line(4, 19, 22, 17, pork.Dark, 1);
        c.Line(12, 2, 12, 22, StreetPalette.Hex(0x9a7a4a), 1);
        c.Line(8, 2, 12, 5, StreetPalette.Hex(0x9a7a4a), 1);
        c.Set(6, 11, StreetPalette.Hex(0xffffff));
        c.Set(16, 16, StreetPalette.Hex(0xffffff));
        c.Set(18, 10, StreetPalette.Hex(0xffffff));
        c.Set(9, 17, StreetPalette.Hex(0xffffff));
    }
}
