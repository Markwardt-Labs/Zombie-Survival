namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icon of an item of the content variety group; returns false for ids it does not know.
    private static bool VarietyItem(PixelCanvas c, string itemId)
    {
        switch (itemId)
        {
            case "spear":
                Spear(c);
                return true;
            case "rebarclub":
                RebarClub(c);
                return true;
            case "pickaxe":
                Pickaxe(c);
                return true;
            case "cricketbat":
                CricketBat(c);
                return true;
            case "maul":
                Maul(c);
                return true;
            case "kukri":
                Kukri(c);
                return true;
            case "pistolcrossbow":
                PistolCrossbow(c);
                return true;
            case "sawedoff":
                SawedOff(c);
                return true;
            case "smg":
                MachinePistol(c);
                return true;
            case "hardhat":
                HardHat(c, 0xe0b020, false);
                return true;
            case "armyhelmet":
                HardHat(c, 0x5a6a3e, true);
                return true;
            case "gasmask":
                GasMask(c);
                return true;
            case "hivis":
                HiVis(c);
                return true;
            case "hazmat":
                Hazmat(c);
                return true;
            case "poncho":
                Poncho(c);
                return true;
            case "wintercoat":
                WinterCoat(c);
                return true;
            case "canteen":
                Canteen(c);
                return true;
            case "workgloves":
                Glove(c);
                return true;
            case "boots":
                Boot(c);
                return true;
            case "coffee":
                Jar(c, 0x4a2c1c, 0xc03a2c, 0x8a5a38);
                return true;
            case "chili":
                CannedFood(c, 0xb02a24, 0xe8d8b0, true);
                return true;
            case "tuna":
                CannedFood(c, 0x3a6aa0, 0xd8d8e0, false);
                return true;
            case "crackers":
                CrackerBox(c);
                return true;
            case "bread":
                Loaf(c);
                return true;
            case "stew":
                Bowl(c, 0x8a5a2c, true);
                return true;
            case "smokedfish":
                Fish(c);
                return true;
            case "treatedwater":
                TreatedWater(c);
                return true;
            case "gauze":
                GauzeRoll(c);
                return true;
            case "herbalsalve":
                Jar(c, 0x4a7a3a, 0xd8d0b0, 0x6a9a4a);
                return true;
            case "sutures":
                Sutures(c);
                return true;
            case "vitamins":
                PillBottle(c);
                return true;
            case "leather":
                LeatherScraps(c);
                return true;
            case "glass":
                GlassShards(c);
                return true;
            case "copper":
                CopperTube(c);
                return true;
            case "kerosene":
                Jerrycan(c);
                return true;
            case "gunpowder":
                PowderTin(c);
                return true;
            case "sewingkit":
                SewingKit(c);
                return true;
            case "puritabs":
                TabletStrip(c);
                return true;
            case "molotov":
                Molotov(c);
                return true;
            case "smokebomb":
                SmokeBomb(c);
                return true;
            case "caltrops":
                Caltrops(c);
                return true;
            default:
                return false;
        }
    }

    private static void Spear(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0xa8794a);
        StreetRamp steel = StreetRamp.Hex(0xb4bccc);
        Beam(c, 0, 16.5f, -1, 1, -1, 1, wood);
        Beam(c, 15, 16.5f, -2, 2, -2, 2, StreetRamp.Hex(0x2e2a34));
        Beam(c, 16.5f, 20.5f, -2, 2, 0, 0, steel);
        c.Set(8, 15, wood.Glint);
        c.Set(11, 12, wood.Glint);
    }

    private static void RebarClub(PixelCanvas c)
    {
        StreetRamp rust = StreetRamp.Hex(0x7a5040);
        Beam(c, 0, 4.5f, -2, 2, -2, 2, StreetRamp.Hex(0x2e2a34));
        Beam(c, 4.5f, 19, -1, 1, -1, 1, rust);
        for (int a = 6; a < 19; a += 3)
        {
            Beam(c, a, a + 0.8f, -2, 2, -2, 2, StreetRamp.Of(rust.Dark));
        }

        c.Set(14, 6, StreetPalette.Rust.Glint);
    }

    private static void Pickaxe(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x9a6a3a);
        StreetRamp steel = StreetRamp.Hex(0x8a92a4);
        Beam(c, 0, 16, -1, 1, -1, 1, wood);
        c.Line(8, 3, 21, 16, steel.Mid, 2);
        c.Line(8, 2, 20, 14, steel.Light, 1);
        c.Set(21, 17, steel.Dark);
        c.Set(7, 3, steel.Dark);
        c.Set(6, 4, steel.Deep);
        c.Set(22, 17, steel.Deep);
    }

    private static void CricketBat(PixelCanvas c)
    {
        StreetRamp willow = StreetRamp.Hex(0xd8b878);
        Beam(c, 0, 5.5f, -1, 1, -1, 1, StreetRamp.Hex(0x3a6a8a));
        Beam(c, 5.5f, 9.5f, -1, 1, -1, 1, willow);
        Beam(c, 9.5f, 19.5f, -3, 3, -3, 3, willow);
        Beam(c, 9.5f, 19.5f, 0, 0, 0, 0, StreetRamp.Of(willow.Dark));
        c.Set(15, 7, willow.Glint);
        c.Set(13, 9, willow.Glint);
        c.Set(17, 5, willow.Dark);
    }

    private static void Maul(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0xa8794a);
        StreetRamp iron = StreetRamp.Hex(0x4a5060);
        Beam(c, 0, 18, -1, 1, -1, 1, wood);
        Beam(c, 12.5f, 19.5f, -4, 4, -4, 4, iron);
        Beam(c, 12.5f, 19.5f, 3, 4, 3, 4, StreetRamp.Of(iron.Dark));
        c.Set(14, 8, iron.Glint);
        c.Set(15, 7, iron.Glint);
        c.Set(2, 21, wood.Deep);
    }

    private static void Kukri(PixelCanvas c)
    {
        StreetRamp blade = StreetRamp.Hex(0xaab2c2);
        StreetRamp grip = StreetRamp.Hex(0x6a4a2a);
        Beam(c, 0, 5, -1, 1, -1, 1, grip);
        Beam(c, 5, 6, -3, 3, -3, 3, StreetRamp.Hex(0xb08a3a));

        // The blade leaves the grip one way, swells into a heavy belly and hooks the other.
        Beam(c, 6, 10, -1, 1, -5, -1, blade);
        Beam(c, 10, 13.5f, -5, -1, -4, 5, blade);
        Beam(c, 13.5f, 18.5f, -4, 5, 7, 8, blade);
        c.Set(11, 8, Colors.White);
        c.Set(14, 7, Colors.White);
    }

    private static void PistolCrossbow(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x7a5436);
        StreetRamp steel = StreetRamp.Hex(0x7a8090);
        c.Rect(4, 13, 14, 3, wood.Mid);
        c.Rect(4, 13, 14, 1, wood.Light);
        c.Rect(6, 16, 3, 5, wood.Dark);
        c.Line(5, 6, 12, 14, steel.Mid, 1);
        c.Line(19, 6, 12, 14, steel.Mid, 1);
        c.Line(5, 6, 19, 6, StreetPalette.Hex(0xd8d0b8), 1);
        c.Rect(12, 11, 7, 1, steel.Light);
        c.Set(19, 11, steel.Glint);
    }

    private static void SawedOff(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x8a5a30);
        StreetRamp steel = StreetRamp.Hex(0x4c505e);
        c.Rect(13, 8, 9, 2, steel.Mid);
        c.Rect(13, 10, 9, 2, steel.Dark);
        c.Rect(13, 8, 9, 1, steel.Light);
        c.Rect(6, 9, 8, 4, wood.Mid);
        c.Rect(6, 9, 8, 1, wood.Light);
        c.Rect(2, 12, 6, 6, wood.Dark);
        c.Rect(3, 12, 4, 2, wood.Mid);
        c.Rect(10, 13, 3, 3, steel.Deep);
        c.Set(21, 8, steel.Glint);
    }

    private static void MachinePistol(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x3a3e4c);
        c.Rect(4, 7, 17, 5, steel.Mid);
        c.Rect(4, 7, 17, 1, steel.Light);
        c.Rect(4, 11, 17, 1, steel.Dark);
        c.Rect(20, 8, 3, 2, steel.Deep);
        c.Rect(6, 12, 4, 7, steel.Dark);
        c.Rect(13, 12, 3, 8, StreetPalette.Hex(0x2a2c34));
        c.Rect(13, 12, 1, 8, steel.Light);
        c.Rect(10, 12, 3, 3, steel.Deep);
        c.Set(8, 9, steel.Glint);
        c.Set(15, 8, steel.Glint);
    }

    private static void HardHat(PixelCanvas c, int color, bool army)
    {
        StreetRamp shell = StreetRamp.Hex(color);
        c.Ellipse(4, 6, 16, 14, shell.Mid);
        c.Rect(3, 14, 18, 4, shell.Mid);
        c.Rect(3, 17, 18, 2, shell.Dark);
        c.Rect(6, 7, 6, 2, shell.Light);
        c.Rect(7, 6, 3, 1, shell.Glint);
        if (army)
        {
            c.Rect(4, 11, 16, 1, StreetPalette.Hex(0x3a4428));
            c.Rect(5, 13, 3, 2, StreetPalette.Hex(0x3a4428));
            c.Rect(16, 13, 3, 2, StreetPalette.Hex(0x3a4428));
        }
        else
        {
            c.Rect(11, 5, 2, 12, shell.Light);
            c.Rect(11, 5, 2, 1, shell.Glint);
        }
    }

    private static void GasMask(PixelCanvas c)
    {
        StreetRamp rubber = StreetRamp.Hex(0x3a4038);
        c.Ellipse(5, 3, 14, 17, rubber.Mid);
        c.Rect(7, 7, 4, 4, StreetPalette.Hex(0x8ab0c0));
        c.Rect(13, 7, 4, 4, StreetPalette.Hex(0x8ab0c0));
        c.Rect(7, 7, 1, 1, Colors.White);
        c.Rect(13, 7, 1, 1, Colors.White);
        StreetPaint.Cyl(c, 9, 13, 6, 7, StreetRamp.Hex(0x7a8078));
        c.Rect(10, 15, 4, 1, rubber.Deep);
        c.Rect(10, 17, 4, 1, rubber.Deep);
        c.Set(6, 4, rubber.Glint);
    }

    private static void HiVis(PixelCanvas c)
    {
        StreetRamp vest = StreetRamp.Hex(0xe8741c);
        c.Rect(5, 3, 14, 17, vest.Mid);
        c.Rect(9, 3, 6, 6, StreetPalette.Hex(0x1c1620));
        c.Rect(10, 3, 4, 5, StreetPalette.Hex(0x3a3248));
        c.Rect(5, 3, 4, 17, vest.Light);
        c.Rect(15, 3, 4, 17, vest.Dark);
        c.Rect(5, 12, 14, 2, StreetPalette.Hex(0xe0e0c8));
        c.Rect(5, 16, 14, 2, StreetPalette.Hex(0xe0e0c8));
        c.Rect(11, 9, 2, 11, vest.Deep);
    }

    private static void Hazmat(PixelCanvas c)
    {
        StreetRamp suit = StreetRamp.Hex(0xe0c828);
        c.Ellipse(8, 1, 8, 8, suit.Mid);
        c.Rect(10, 3, 4, 3, StreetPalette.Hex(0x7aa8b8));
        c.Rect(5, 8, 14, 11, suit.Mid);
        c.Rect(3, 9, 3, 9, suit.Dark);
        c.Rect(18, 9, 3, 9, suit.Dark);
        c.Rect(5, 8, 3, 11, suit.Light);
        c.Rect(7, 18, 4, 4, suit.Dark);
        c.Rect(13, 18, 4, 4, suit.Dark);
        c.Rect(11, 8, 2, 12, suit.Deep);
        c.Rect(9, 12, 6, 3, StreetPalette.Hex(0x1c1620));
        c.Rect(11, 12, 2, 3, suit.Glint);
    }

    private static void Poncho(PixelCanvas c)
    {
        StreetRamp green = StreetRamp.Hex(0x5a7a3a);
        c.Polygon([new Vector2I(12, 2), new Vector2I(21, 20), new Vector2I(3, 20)], green.Mid);
        c.Polygon([new Vector2I(12, 2), new Vector2I(12, 20), new Vector2I(3, 20)], green.Dark);
        c.Ellipse(9, 2, 6, 6, green.Light);
        c.Ellipse(10, 4, 4, 4, green.Deep);
        c.Rect(4, 19, 17, 1, green.Deep);
        c.Set(10, 11, green.Glint);
        c.Set(15, 14, green.Glint);
    }

    private static void WinterCoat(PixelCanvas c)
    {
        StreetRamp wool = StreetRamp.Hex(0x4a5a7a);
        c.Rect(6, 4, 12, 17, wool.Mid);
        c.Rect(3, 5, 4, 13, wool.Dark);
        c.Rect(17, 5, 4, 13, wool.Dark);
        c.Rect(6, 4, 3, 17, wool.Light);
        c.Rect(8, 2, 8, 3, StreetPalette.Hex(0xd8d0c0));
        c.Rect(11, 5, 2, 16, wool.Deep);
        c.Rect(9, 9, 1, 1, StreetPalette.Hex(0xd8c078));
        c.Rect(9, 13, 1, 1, StreetPalette.Hex(0xd8c078));
        c.Rect(14, 9, 1, 1, StreetPalette.Hex(0xd8c078));
        c.Rect(14, 13, 1, 1, StreetPalette.Hex(0xd8c078));
    }

    private static void Canteen(PixelCanvas c)
    {
        StreetRamp olive = StreetRamp.Hex(0x6a7248);
        c.Ellipse(5, 6, 14, 16, olive.Mid);
        c.Ellipse(7, 8, 10, 12, olive.Dark);
        c.Ellipse(6, 7, 6, 6, olive.Light);
        c.Rect(9, 3, 6, 4, StreetPalette.Hex(0x2a2c34));
        c.Rect(10, 2, 4, 2, StreetPalette.Hex(0x4a4c5a));
        c.Line(6, 9, 12, 3, StreetPalette.Hex(0x6a5a3a), 1);
        c.Set(8, 10, olive.Glint);
    }

    private static void Glove(PixelCanvas c)
    {
        StreetRamp leather = StreetRamp.Hex(0xb08848);
        c.Rect(7, 11, 10, 8, leather.Mid);
        c.Rect(7, 18, 10, 3, StreetPalette.Hex(0x3a3a44));
        for (int i = 0; i < 4; i++)
        {
            c.Rect(7 + (i * 3), 4 + (i == 1 || i == 2 ? 0 : 2), 2, 8, leather.Mid);
            c.Rect(7 + (i * 3), 4 + (i == 1 || i == 2 ? 0 : 2), 1, 8, leather.Light);
        }

        c.Rect(15, 11, 5, 2, leather.Dark);
        c.Rect(18, 8, 2, 5, leather.Mid);
        c.Rect(7, 14, 10, 1, leather.Dark);
    }

    private static void Boot(PixelCanvas c)
    {
        StreetRamp hide = StreetRamp.Hex(0x6a4a32);
        c.Rect(7, 3, 7, 13, hide.Mid);
        c.Rect(7, 3, 2, 13, hide.Light);
        c.Rect(7, 14, 15, 6, hide.Mid);
        c.Rect(7, 14, 15, 1, hide.Light);
        c.Rect(7, 19, 15, 2, StreetPalette.Hex(0x2a2a32));
        c.Rect(6, 3, 9, 2, hide.Dark);
        c.Rect(9, 8, 4, 1, StreetPalette.Hex(0xd8d0b8));
        c.Rect(9, 11, 4, 1, StreetPalette.Hex(0xd8d0b8));
        c.Set(8, 15, hide.Glint);
    }

    private static void Jar(PixelCanvas c, int content, int label, int lid)
    {
        StreetRamp glass = StreetRamp.Hex(content);
        StreetPaint.Cyl(c, 5, 6, 14, 15, glass);
        StreetPaint.Cyl(c, 6, 2, 12, 5, StreetRamp.Hex(lid));
        c.Rect(5, 11, 14, 5, StreetPalette.Hex(label));
        c.Rect(8, 13, 8, 1, glass.Deep);
        c.Rect(6, 7, 1, 3, glass.Glint);
        c.Rect(6, 17, 1, 2, glass.Glint);
    }

    private static void CannedFood(PixelCanvas c, int paint, int label, bool pepper)
    {
        StreetRamp can = StreetRamp.Hex(paint);
        c.Ellipse(5, 19, 14, 4, StreetPalette.Steel.Dark);
        StreetPaint.Cyl(c, 5, 5, 14, 16, can);
        c.Ellipse(5, 3, 14, 5, StreetPalette.Steel.Light);
        c.Ellipse(7, 4, 10, 3, StreetPalette.Steel.Mid);
        c.Rect(5, 10, 14, 6, StreetPalette.Hex(label));
        if (pepper)
        {
            c.Rect(10, 11, 4, 4, StreetPalette.RedLight);
            c.Rect(11, 10, 2, 1, StreetPalette.Hex(0x4a7a3a));
        }
        else
        {
            c.Rect(8, 12, 8, 2, can.Mid);
            c.Rect(15, 11, 2, 4, can.Dark);
        }

        c.Rect(6, 6, 1, 3, can.Glint);
    }

    private static void CrackerBox(PixelCanvas c)
    {
        StreetRamp box = StreetRamp.Hex(0xd8a838);
        StreetPaint.Slab(c, 5, 3, 14, 18, box);
        c.Rect(7, 6, 10, 7, StreetPalette.Hex(0xe8d8a8));
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                c.Rect(8 + (i * 3), 7 + (j * 3), 2, 2, StreetPalette.Hex(0xb8884a));
            }
        }

        c.Rect(7, 15, 10, 2, StreetPalette.RedLight);
    }

    private static void Loaf(PixelCanvas c)
    {
        StreetRamp crust = StreetRamp.Hex(0xb8803c);
        c.Ellipse(2, 7, 20, 13, crust.Mid);
        c.Ellipse(3, 8, 18, 6, crust.Light);
        c.Rect(3, 17, 18, 2, crust.Dark);
        for (int i = 0; i < 3; i++)
        {
            c.Line(7 + (i * 4), 9, 9 + (i * 4), 13, crust.Deep, 1);
        }

        c.Set(5, 9, crust.Glint);
    }

    private static void Bowl(PixelCanvas c, int stew, bool steam)
    {
        StreetRamp ceramic = StreetRamp.Hex(0xd8d0c0);
        StreetRamp food = StreetRamp.Hex(stew);
        c.Ellipse(3, 10, 18, 11, ceramic.Mid);
        c.Ellipse(3, 8, 18, 6, ceramic.Light);
        c.Ellipse(4, 9, 16, 4, food.Mid);
        c.Set(8, 10, food.Light);
        c.Set(12, 11, StreetPalette.Hex(0x4a7a3a));
        c.Set(15, 10, food.Dark);
        c.Rect(8, 20, 8, 2, ceramic.Dark);
        if (steam)
        {
            c.Line(8, 6, 9, 2, Colors.White.WithAlpha(0.7f), 1);
            c.Line(13, 7, 12, 3, Colors.White.WithAlpha(0.7f), 1);
            c.Line(17, 6, 18, 3, Colors.White.WithAlpha(0.6f), 1);
        }
    }

    private static void Fish(PixelCanvas c)
    {
        StreetRamp skin = StreetRamp.Hex(0xb8884a);
        c.Ellipse(3, 8, 15, 9, skin.Mid);
        c.Ellipse(4, 9, 12, 3, skin.Light);
        c.Polygon([new Vector2I(17, 12), new Vector2I(22, 7), new Vector2I(22, 18)], skin.Dark);
        c.Set(6, 11, Colors.Black);
        c.Line(9, 9, 9, 16, skin.Deep, 1);
        c.Line(12, 9, 12, 16, skin.Deep, 1);
        c.Rect(4, 19, 16, 1, StreetPalette.Hex(0x7a5436));
    }

    private static void TreatedWater(PixelCanvas c)
    {
        StreetRamp plastic = StreetRamp.Hex(0x8ab4d0);
        StreetPaint.Cyl(c, 7, 6, 10, 16, plastic);
        c.Rect(9, 2, 6, 4, StreetPalette.Hex(0x3a6aa0));
        c.Rect(7, 11, 10, 4, StreetPalette.Hex(0xe8e8f0));
        c.Rect(9, 12, 2, 2, StreetPalette.Hex(0x3a6aa0));
        c.Rect(13, 12, 2, 2, StreetPalette.Hex(0xe0e0a0));
        c.Rect(8, 7, 1, 3, plastic.Glint);
    }

    private static void GauzeRoll(PixelCanvas c)
    {
        StreetRamp gauze = StreetRamp.Hex(0xece6d4);
        StreetPaint.HCyl(c, 3, 8, 16, 11, gauze);
        c.Ellipse(15, 8, 6, 11, gauze.Light);
        c.Ellipse(17, 11, 2, 5, gauze.Deep);
        c.Rect(5, 11, 10, 1, gauze.Dark);
        c.Rect(5, 15, 10, 1, gauze.Dark);
        c.Rect(7, 8, 3, 11, StreetPalette.RedLight.Lerp(Colors.White, 0.3f));
        c.Rect(8, 12, 1, 3, Colors.White);
    }

    private static void Sutures(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0xc0c8d8);
        StreetRamp pack = StreetRamp.Hex(0x3a8a6a);
        StreetPaint.Slab(c, 3, 6, 18, 13, pack);
        c.Rect(5, 8, 14, 9, StreetPalette.Hex(0xe8f0e8));
        c.Line(7, 14, 11, 9, steel.Mid, 1);
        c.Line(11, 9, 15, 11, steel.Light, 1);
        c.Line(15, 11, 16, 14, steel.Mid, 1);
        c.Line(15, 14, 19, 16, StreetPalette.Hex(0x1c1620), 1);
        c.Set(7, 14, steel.Glint);
    }

    private static void PillBottle(PixelCanvas c)
    {
        StreetRamp amber = StreetRamp.Hex(0xd8782c);
        StreetPaint.Cyl(c, 6, 6, 12, 16, amber);
        StreetPaint.Cyl(c, 7, 2, 10, 5, StreetRamp.Hex(0xf0f0f0));
        c.Rect(6, 11, 12, 6, StreetPalette.Hex(0xf0e8d8));
        c.Rect(8, 12, 8, 1, amber.Deep);
        c.Rect(8, 14, 6, 1, amber.Dark);
        c.Rect(7, 7, 1, 3, amber.Glint);
    }

    private static void LeatherScraps(PixelCanvas c)
    {
        StreetRamp hide = StreetRamp.Hex(0x7a4a2a);
        c.Polygon([new Vector2I(3, 8), new Vector2I(14, 4), new Vector2I(16, 12), new Vector2I(5, 16)], hide.Mid);
        c.Polygon([new Vector2I(9, 14), new Vector2I(20, 11), new Vector2I(21, 19), new Vector2I(10, 21)], hide.Dark);
        c.Line(5, 9, 13, 6, hide.Light, 1);
        c.Line(11, 15, 19, 13, hide.Mid, 1);
        c.Set(6, 12, StreetPalette.Hex(0xd8d0b8));
        c.Set(8, 11, StreetPalette.Hex(0xd8d0b8));
        c.Set(13, 17, StreetPalette.Hex(0xd8d0b8));
    }

    private static void GlassShards(PixelCanvas c)
    {
        Color pane = StreetPalette.Hex(0x9ac8d8);
        c.Polygon([new Vector2I(3, 18), new Vector2I(8, 5), new Vector2I(11, 17)], pane);
        c.Polygon([new Vector2I(11, 20), new Vector2I(15, 9), new Vector2I(20, 21)], pane.Darkened(0.2f));
        c.Polygon([new Vector2I(14, 8), new Vector2I(19, 3), new Vector2I(19, 10)], pane.Lightened(0.2f));
        c.Line(8, 6, 6, 14, Colors.White, 1);
        c.Line(15, 10, 17, 17, Colors.White, 1);
        c.Set(18, 5, Colors.White);
    }

    private static void CopperTube(PixelCanvas c)
    {
        StreetRamp copper = StreetRamp.Hex(0xc87a40);
        for (int i = 0; i < 4; i++)
        {
            c.Ellipse(3, 5 + (i * 4), 18, 6, copper.Dark);
            c.Ellipse(4, 5 + (i * 4), 16, 4, copper.Mid);
            c.Rect(6, 5 + (i * 4), 8, 1, copper.Light);
        }

        c.Rect(18, 4, 4, 3, copper.Mid);
        c.Rect(18, 4, 1, 3, copper.Glint);
    }

    private static void Jerrycan(PixelCanvas c)
    {
        StreetRamp can = StreetRamp.Hex(0xb04a2c);
        StreetPaint.Slab(c, 5, 6, 14, 15, can);
        c.Rect(5, 6, 14, 2, can.Light);
        c.Rect(13, 3, 4, 4, can.Dark);
        c.Rect(7, 3, 5, 3, can.Mid);
        c.Rect(8, 4, 3, 1, StreetPalette.Hex(0x1c1620));
        c.Line(7, 11, 16, 17, can.Deep, 1);
        c.Line(16, 11, 7, 17, can.Deep, 1);
        c.Rect(9, 9, 6, 2, StreetPalette.Hex(0xe8d8a0));
    }

    private static void PowderTin(PixelCanvas c)
    {
        StreetRamp tin = StreetRamp.Hex(0x3a3a40);
        StreetPaint.Cyl(c, 5, 6, 14, 15, tin);
        c.Ellipse(5, 4, 14, 5, StreetPalette.Steel.Mid);
        c.Ellipse(7, 5, 10, 3, StreetPalette.Hex(0x1c1c20));
        c.Rect(5, 11, 14, 6, StreetPalette.Hex(0xe0d4a8));
        c.Rect(9, 12, 6, 4, StreetPalette.Hex(0x1c1c20));
        c.Rect(11, 11, 2, 1, StreetPalette.RedLight);
        c.Rect(6, 7, 1, 3, tin.Glint);
    }

    private static void SewingKit(PixelCanvas c)
    {
        StreetRamp tin = StreetRamp.Hex(0xc03a50);
        StreetPaint.Cyl(c, 3, 11, 18, 9, tin);
        c.Ellipse(3, 9, 18, 5, tin.Light);
        c.Ellipse(5, 10, 14, 3, tin.Dark);
        c.Line(12, 3, 16, 10, StreetPalette.Hex(0xd0d4e0), 1);
        c.Set(12, 3, StreetPalette.Hex(0x1c1620));
        StreetPaint.Cyl(c, 6, 3, 4, 7, StreetRamp.Hex(0x3a6aa0));
        c.Rect(6, 5, 4, 1, StreetPalette.Hex(0xe8e8f0));
    }

    private static void TabletStrip(PixelCanvas c)
    {
        StreetRamp foil = StreetRamp.Hex(0xc0c8d4);
        StreetPaint.Slab(c, 3, 6, 18, 12, foil);
        for (int i = 0; i < 4; i++)
        {
            c.Ellipse(5 + (i * 4), 8, 3, 3, StreetPalette.Hex(0xf0f0f4));
            c.Ellipse(5 + (i * 4), 13, 3, 3, StreetPalette.Hex(0xf0f0f4));
        }

        c.Rect(3, 6, 18, 2, StreetPalette.Hex(0x3a6aa0));
        c.Set(4, 7, Colors.White);
    }

    private static void Molotov(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0x4a8a5a);
        StreetPaint.Cyl(c, 6, 9, 11, 13, glass);
        StreetPaint.Cyl(c, 9, 5, 5, 5, glass);
        c.Rect(6, 15, 11, 4, StreetPalette.Hex(0xe8d8a8));
        c.Rect(10, 3, 3, 3, StreetPalette.Hex(0xd8d0b8));
        c.Rect(11, 1, 2, 3, StreetPalette.Hex(0xe8741c));
        c.Rect(11, 0, 2, 2, StreetPalette.Hex(0xf8d060));
        c.Rect(7, 10, 1, 4, glass.Glint);
    }

    private static void SmokeBomb(PixelCanvas c)
    {
        StreetRamp shell = StreetRamp.Hex(0x6a6e78);
        StreetPaint.Cyl(c, 6, 9, 12, 12, shell);
        c.Rect(6, 13, 12, 2, StreetPalette.Hex(0xc8c8d0));
        c.Rect(9, 6, 6, 3, shell.Dark);
        c.Rect(11, 3, 2, 3, StreetPalette.Hex(0xe0d4a0));
        c.Ellipse(2, 0, 8, 5, Colors.White.WithAlpha(0.8f));
        c.Ellipse(8, 0, 9, 4, Colors.White.WithAlpha(0.7f));
        c.Ellipse(15, 1, 7, 4, Colors.White.WithAlpha(0.6f));
        c.Rect(7, 10, 1, 3, shell.Glint);
    }

    private static void Caltrops(PixelCanvas c)
    {
        StreetRamp iron = StreetRamp.Hex(0x7a8090);
        (int X, int Y)[] centers = [(7, 15), (16, 13), (11, 6)];
        foreach ((int x, int y) in centers)
        {
            c.Line(x, y, x - 4, y + 4, iron.Mid, 1);
            c.Line(x, y, x + 4, y + 3, iron.Mid, 1);
            c.Line(x, y, x - 2, y - 4, iron.Light, 1);
            c.Line(x, y, x + 3, y - 3, iron.Light, 1);
            c.Set(x, y, iron.Glint);
            c.Set(x - 4, y + 4, iron.Deep);
            c.Set(x + 4, y + 3, iron.Deep);
        }
    }
}
