namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icons of the ninth wave of goods: eight melee weapons, six pieces of armor, six pieces of bag gear, four raw ingredients, eleven dishes and five remedies; returns false for ids it does not know.
    private static bool NinthItem(PixelCanvas c, string itemId)
    {
        Action<PixelCanvas>? paint = itemId switch
        {
            "bayonet" => BayonetIcon,
            "cudgel" => CudgelIcon,
            "meathook" => MeatHookIcon,
            "skillet" => SkilletIcon,
            "tentpole" => TentPoleIcon,
            "gaffhook" => GaffHookIcon,
            "bushknife" => BushKnifeIcon,
            "lugwrench" => LugWrenchIcon,
            "motohelmet" => MotoHelmetIcon,
            "bandana" => BandanaIcon,
            "balaclava" => BalaclavaIcon,
            "bomberjacket" => BomberJacketIcon,
            "lifevest" => LifeVestIcon,
            "paddedvest" => PaddedVestIcon,
            "feltsocks" => FeltSocksIcon,
            "gripwrap" => GripWrapIcon,
            "recipecards" => RecipeCardsIcon,
            "handwarmers" => HandWarmersIcon,
            "umbrella" => UmbrellaIcon,
            "campstove" => CampStoveIcon,
            "eggs" => EggsIcon,
            "potatoes" => PotatoesIcon,
            "flour" => FlourIcon,
            "rawbacon" => RawBaconIcon,
            "friedeggs" => FriedEggsIcon,
            "bakedpotato" => BakedPotatoIcon,
            "pancakes" => PancakesIcon,
            "friedbacon" => FriedBaconIcon,
            "friedmushrooms" => FriedMushroomsIcon,
            "berrycompote" => BerryCompoteIcon,
            "fishcakes" => FishCakesIcon,
            "rabbitpie" => RabbitPieIcon,
            "bakedbeans" => BakedBeansIcon,
            "potatosoup" => PotatoSoupIcon,
            "hashbrowns" => HashBrownsIcon,
            "ointment" => OintmentIcon,
            "feverbrew" => FeverBrewIcon,
            "poppytea" => PoppyTeaIcon,
            "honeylozenge" => HoneyLozengeIcon,
            "nettletea" => NettleTeaIcon,
            _ => null,
        };

        paint?.Invoke(c);
        return paint != null;
    }

    private static void BayonetIcon(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0xc8d0dc);
        StreetRamp grip = StreetRamp.Hex(0x2a2a30);
        c.Polygon([new(9, 15), new(20, 2), new(22, 1), new(21, 6), new(12, 17)], steel.Mid);
        c.Line(10, 15, 21, 2, steel.Light, 1);
        c.Line(13, 17, 21, 6, steel.Dark, 1);
        c.Line(9, 17, 14, 12, grip.Mid, 2);
        c.Line(8, 16, 4, 20, grip.Mid, 3);
        c.Ellipse(1, 19, 5, 5, steel.Dark);
        c.Ellipse(2, 20, 3, 3, StreetPalette.Hex(0x14161a));
        c.Set(21, 2, steel.Glint);
    }

    private static void CudgelIcon(PixelCanvas c)
    {
        StreetRamp oak = StreetRamp.Hex(0x6a4624);
        c.Line(3, 21, 18, 6, oak.Mid, 4);
        c.Line(4, 20, 17, 6, oak.Light, 1);
        c.Line(5, 22, 19, 8, oak.Deep, 1);
        c.Ellipse(15, 2, 8, 8, oak.Mid);
        c.Ellipse(17, 3, 3, 3, oak.Light);
        c.Ellipse(9, 12, 3, 3, oak.Dark);
        c.Set(4, 19, oak.Deep);
        c.Set(19, 4, oak.Glint);
    }

    private static void MeatHookIcon(PixelCanvas c)
    {
        StreetRamp iron = StreetRamp.Hex(0x7c8490);
        StreetRamp wood = StreetRamp.Hex(0xb09870);
        c.Rect(3, 17, 8, 4, wood.Mid);
        c.Line(3, 18, 10, 18, wood.Light, 1);
        c.Line(11, 19, 17, 19, iron.Mid, 2);
        c.Line(17, 19, 20, 12, iron.Mid, 2);
        c.Line(20, 12, 15, 6, iron.Mid, 2);
        c.Line(15, 6, 14, 10, iron.Dark, 1);
        c.Line(18, 17, 20, 12, iron.Light, 1);
        c.Set(15, 6, iron.Glint);
        c.Set(12, 19, iron.Glint);
        c.Set(8, 22, StreetPalette.Hex(0x9a2a2a));
    }

    private static void SkilletIcon(PixelCanvas c)
    {
        StreetRamp iron = StreetRamp.Hex(0x2a2c32);
        c.Ellipse(1, 1, 16, 16, iron.Mid);
        c.Ellipse(3, 3, 12, 12, iron.Dark);
        c.Ellipse(4, 4, 6, 4, iron.Light);
        c.Line(15, 15, 22, 22, iron.Mid, 3);
        c.Line(14, 14, 21, 21, iron.Light, 1);
        c.Ellipse(20, 19, 3, 3, iron.Deep);
        c.Set(6, 5, iron.Glint);
        c.Set(12, 12, iron.Deep);
    }

    private static void TentPoleIcon(PixelCanvas c)
    {
        StreetRamp alu = StreetRamp.Hex(0x9ac0d8);
        StreetRamp joint = StreetRamp.Hex(0xd04a2a);
        c.Line(2, 22, 22, 2, alu.Mid, 2);
        c.Line(3, 21, 21, 3, alu.Light, 1);
        c.Rect(7, 16, 3, 3, joint.Mid);
        c.Rect(13, 10, 3, 3, joint.Mid);
        c.Line(7, 16, 9, 16, joint.Light, 1);
        c.Line(13, 10, 15, 10, joint.Light, 1);
        c.Set(21, 3, alu.Glint);
        c.Set(3, 22, alu.Dark);
    }

    private static void GaffHookIcon(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x9a7a4a);
        StreetRamp steel = StreetRamp.Hex(0xa8b0bc);
        c.Line(2, 22, 16, 8, wood.Mid, 2);
        c.Line(3, 21, 15, 9, wood.Light, 1);
        c.Line(16, 8, 20, 4, steel.Mid, 2);
        c.Line(20, 4, 22, 8, steel.Mid, 1);
        c.Line(22, 8, 19, 11, steel.Mid, 1);
        c.Line(19, 11, 19, 8, steel.Dark, 1);
        c.Rect(12, 11, 3, 3, steel.Dark);
        c.Set(20, 3, steel.Glint);
        c.Set(7, 18, StreetPalette.Hex(0x2a6a9a));
    }

    private static void BushKnifeIcon(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0xaab2bc);
        StreetRamp grip = StreetRamp.Hex(0x4a3420);
        c.Polygon([new(8, 17), new(10, 8), new(20, 2), new(22, 4), new(21, 9), new(13, 18)], steel.Mid);
        c.Line(10, 9, 20, 2, steel.Light, 1);
        c.Line(13, 18, 21, 9, steel.Dark, 1);
        c.Line(9, 15, 12, 17, steel.Deep, 1);
        c.Line(8, 17, 3, 22, grip.Mid, 3);
        c.Line(9, 19, 6, 22, grip.Dark, 1);
        c.Rect(7, 16, 3, 3, StreetPalette.Hex(0xb08a30));
        c.Set(19, 3, steel.Glint);
    }

    private static void LugWrenchIcon(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x8e96a2);
        c.Line(3, 3, 21, 21, steel.Mid, 2);
        c.Line(21, 3, 3, 21, steel.Mid, 2);
        c.Ellipse(1, 1, 5, 5, steel.Dark);
        c.Ellipse(2, 2, 3, 3, StreetPalette.Hex(0x14161a));
        c.Ellipse(18, 1, 5, 5, steel.Dark);
        c.Ellipse(19, 2, 3, 3, StreetPalette.Hex(0x14161a));
        c.Ellipse(1, 18, 5, 5, steel.Dark);
        c.Ellipse(2, 19, 3, 3, StreetPalette.Hex(0x14161a));
        c.Ellipse(19, 19, 4, 4, steel.Light);
        c.Set(12, 12, steel.Glint);
    }

    private static void MotoHelmetIcon(PixelCanvas c)
    {
        StreetRamp shell = StreetRamp.Hex(0x1e2a4a);
        c.Ellipse(2, 2, 20, 19, shell.Mid);
        c.Rect(5, 11, 15, 6, StreetPalette.Hex(0x14161a));
        c.Rect(6, 12, 13, 2, StreetPalette.Hex(0x4a7ac0));
        c.Rect(2, 17, 20, 4, shell.Dark);
        c.Line(4, 6, 12, 3, shell.Light, 2);
        c.Rect(10, 1, 4, 2, StreetPalette.Hex(0xd8d8e0));
        c.Set(6, 5, shell.Glint);
        c.Line(8, 19, 16, 19, shell.Deep, 1);
    }

    private static void BandanaIcon(PixelCanvas c)
    {
        StreetRamp cloth = StreetRamp.Hex(0xc0302a);
        c.Polygon([new(2, 5), new(22, 5), new(12, 21)], cloth.Mid);
        c.Line(2, 5, 22, 5, cloth.Dark, 2);
        c.Line(3, 6, 12, 20, cloth.Deep, 1);
        for (int i = 0; i < 4; i++)
        {
            c.Set(8 + (i * 3), 8 + (i % 2), StreetPalette.Hex(0xf0e8e0));
            c.Set(10 + (i * 2), 12 + (i % 2), StreetPalette.Hex(0xf0e8e0));
        }

        c.Ellipse(0, 3, 4, 4, cloth.Light);
        c.Ellipse(20, 3, 4, 4, cloth.Light);
        c.Set(5, 7, cloth.Glint);
    }

    private static void BalaclavaIcon(PixelCanvas c)
    {
        StreetRamp knit = StreetRamp.Hex(0x3a3e3a);
        c.Polygon([new(5, 3), new(19, 3), new(21, 14), new(18, 22), new(6, 22), new(3, 14)], knit.Mid);
        c.Rect(7, 9, 10, 4, StreetPalette.Hex(0xd8b890));
        c.Rect(8, 10, 3, 2, StreetPalette.Hex(0x14161a));
        c.Rect(13, 10, 3, 2, StreetPalette.Hex(0x14161a));
        for (int y = 4; y < 22; y += 2)
        {
            c.Dither(4, y, 16, 1, knit.Dark, knit.Light);
        }

        c.Line(6, 22, 18, 22, knit.Deep, 1);
        c.Set(6, 5, knit.Glint);
    }

    private static void BomberJacketIcon(PixelCanvas c)
    {
        StreetRamp nylon = StreetRamp.Hex(0x4a5a2e);
        c.Polygon([new(8, 2), new(16, 2), new(23, 8), new(21, 16), new(19, 14), new(19, 20), new(5, 20), new(5, 14), new(3, 16), new(1, 8)], nylon.Mid);
        c.Rect(5, 18, 14, 3, nylon.Dark);
        c.Rect(1, 14, 3, 3, nylon.Dark);
        c.Rect(20, 14, 3, 3, nylon.Dark);
        c.Line(12, 3, 12, 20, StreetPalette.Hex(0xc0c4cc), 1);
        c.Polygon([new(8, 2), new(12, 8), new(16, 2)], StreetPalette.Hex(0xd8782a));
        c.Rect(15, 9, 3, 2, StreetPalette.Hex(0xd8782a));
        c.Line(4, 7, 4, 13, nylon.Light, 1);
    }

    private static void LifeVestIcon(PixelCanvas c)
    {
        StreetRamp vest = StreetRamp.Hex(0xe86a1c);
        c.Polygon([new(5, 2), new(10, 2), new(12, 6), new(14, 2), new(19, 2), new(22, 8), new(20, 22), new(4, 22), new(2, 8)], vest.Mid);
        c.Rect(3, 12, 18, 3, StreetPalette.Hex(0xe8e8e0));
        c.Line(12, 6, 12, 22, vest.Deep, 1);
        c.Line(6, 3, 3, 9, vest.Light, 1);
        c.Rect(10, 14, 4, 2, StreetPalette.Hex(0x2a2a30));
        c.Line(4, 21, 20, 21, vest.Dark, 1);
        c.Set(6, 4, vest.Glint);
    }

    private static void PaddedVestIcon(PixelCanvas c)
    {
        StreetRamp canvas = StreetRamp.Hex(0x8a8458);
        c.Polygon([new(6, 2), new(10, 4), new(14, 4), new(18, 2), new(21, 6), new(19, 22), new(5, 22), new(3, 6)], canvas.Mid);
        for (int y = 6; y <= 18; y += 4)
        {
            c.Line(4, y, 20, y, canvas.Deep, 1);
        }

        for (int x = 8; x <= 16; x += 4)
        {
            c.Line(x, 5, x, 21, canvas.Dark, 1);
        }

        c.Rect(10, 8, 4, 3, StreetPalette.Hex(0x2c3038));
        c.Set(7, 7, canvas.Glint);
        c.Set(15, 15, canvas.Light);
    }

    private static void FeltSocksIcon(PixelCanvas c)
    {
        StreetRamp felt = StreetRamp.Hex(0x9a9aa4);
        c.Polygon([new(5, 1), new(12, 1), new(12, 14), new(21, 17), new(21, 22), new(5, 22)], felt.Mid);
        c.Rect(5, 1, 7, 3, StreetPalette.Hex(0x3a6a5a));
        c.Rect(5, 22, 16, 1, felt.Deep);
        c.Rect(6, 18, 6, 4, felt.Dark);
        c.Line(6, 5, 6, 20, felt.Light, 1);
        c.Dither(7, 6, 5, 7, felt.Mid, felt.Dark);
        c.Set(18, 18, felt.Glint);
    }

    private static void GripWrapIcon(PixelCanvas c)
    {
        StreetRamp tape = StreetRamp.Hex(0x4a4a56);
        StreetRamp leather = StreetRamp.Hex(0x9a6a38);
        Beam(c, 0, 18, -3, 3, -3, 3, leather);

        // Turns of tape wound slantwise round the handle, and the roll they came off.
        for (int a = 2; a <= 14; a += 4)
        {
            Beam(c, a, a + 1.5f, -3, 3, -3, 3, tape);
        }

        c.Ellipse(12, 12, 11, 11, tape.Mid);
        c.Ellipse(14, 14, 7, 7, tape.Light);
        c.Ellipse(15, 15, 5, 5, tape.Deep);
        c.Set(14, 13, tape.Glint);
    }

    private static void RecipeCardsIcon(PixelCanvas c)
    {
        StreetRamp card = StreetRamp.Hex(0xf0e8d0);
        c.Rect(3, 8, 16, 12, card.Dark);
        c.Rect(5, 5, 16, 12, card.Mid);
        c.Rect(5, 5, 16, 3, StreetPalette.Hex(0xc03a3a));
        for (int y = 10; y <= 14; y += 2)
        {
            c.Line(7, y, 18, y, card.Deep, 1);
        }

        c.Line(7, 15, 12, 15, StreetPalette.Hex(0x3a6ac0), 1);
        c.Set(6, 6, card.Glint);
        c.Frame(5, 5, 16, 12, card.Dark);
    }

    private static void HandWarmersIcon(PixelCanvas c)
    {
        StreetRamp pouch = StreetRamp.Hex(0xe0e0d8);
        c.Rect(2, 5, 9, 14, pouch.Mid);
        c.Rect(13, 8, 9, 14, pouch.Dark);
        c.Rect(3, 6, 7, 2, StreetPalette.Hex(0xe0502a));
        c.Rect(14, 9, 7, 2, StreetPalette.Hex(0xe0502a));
        c.Line(2, 5, 10, 5, pouch.Light, 1);
        c.Ellipse(4, 11, 4, 4, StreetPalette.Hex(0xf08a30));
        c.Ellipse(15, 14, 4, 4, StreetPalette.Hex(0xf08a30));
        c.Set(5, 12, StreetPalette.Hex(0xfff0a0));
        c.Set(16, 15, StreetPalette.Hex(0xfff0a0));
    }

    private static void UmbrellaIcon(PixelCanvas c)
    {
        StreetRamp cloth = StreetRamp.Hex(0x24262e);
        c.Polygon([new(1, 11), new(4, 5), new(12, 2), new(20, 5), new(23, 11), new(19, 9), new(16, 11), new(12, 9), new(8, 11), new(5, 9)], cloth.Mid);
        c.Line(12, 2, 8, 11, cloth.Light, 1);
        c.Line(12, 2, 16, 11, cloth.Dark, 1);
        c.Line(12, 9, 12, 19, StreetPalette.Hex(0x8a8a94), 1);
        c.Line(12, 19, 13, 22, StreetPalette.Hex(0x6a3a1c), 2);
        c.Line(13, 22, 17, 22, StreetPalette.Hex(0x6a3a1c), 2);
        c.Set(12, 1, StreetPalette.Hex(0xb0b4bc));
        c.Set(5, 6, cloth.Glint);
    }

    private static void CampStoveIcon(PixelCanvas c)
    {
        StreetRamp metal = StreetRamp.Hex(0x6a7a58);
        c.Rect(3, 12, 18, 8, metal.Mid);
        c.Rect(3, 12, 18, 2, metal.Light);
        c.Rect(3, 18, 18, 2, metal.Dark);
        c.Line(5, 10, 19, 10, StreetPalette.Hex(0x2a2a30), 2);
        c.Line(6, 8, 6, 10, StreetPalette.Hex(0x2a2a30), 1);
        c.Line(18, 8, 18, 10, StreetPalette.Hex(0x2a2a30), 1);
        c.Polygon([new(10, 11), new(12, 5), new(14, 11)], StreetPalette.Hex(0x4a8ae0));
        c.Polygon([new(11, 11), new(12, 8), new(13, 11)], StreetPalette.Hex(0xc0e0ff));
        c.Rect(18, 14, 2, 2, StreetPalette.Hex(0xd04a2a));
        c.Rect(4, 20, 3, 2, metal.Deep);
        c.Rect(17, 20, 3, 2, metal.Deep);
    }

    private static void EggsIcon(PixelCanvas c)
    {
        StreetRamp tray = StreetRamp.Hex(0xb0a898);
        c.Rect(2, 12, 20, 9, tray.Mid);
        c.Rect(2, 19, 20, 2, tray.Dark);
        for (int x = 3; x <= 15; x += 6)
        {
            c.Ellipse(x, 6, 6, 9, StreetPalette.Hex(0xf0e0c0));
            c.Ellipse(x + 1, 7, 2, 3, StreetPalette.Hex(0xfff6e0));
            c.Rect(x, 15, 6, 1, tray.Deep);
        }

        c.Set(5, 8, StreetPalette.Hex(0xffffff));
    }

    private static void PotatoesIcon(PixelCanvas c)
    {
        StreetRamp skin = StreetRamp.Hex(0xb08a54);
        c.Ellipse(2, 8, 12, 10, skin.Mid);
        c.Ellipse(10, 11, 12, 10, skin.Dark);
        c.Ellipse(4, 9, 5, 3, skin.Light);
        c.Set(5, 13, skin.Deep);
        c.Set(8, 15, skin.Deep);
        c.Set(14, 14, skin.Deep);
        c.Set(17, 17, skin.Deep);
        c.Line(7, 8, 8, 4, StreetPalette.Hex(0xa8c070), 1);
        c.Line(8, 4, 10, 3, StreetPalette.Hex(0xa8c070), 1);
        c.Set(6, 10, skin.Glint);
    }

    private static void FlourIcon(PixelCanvas c)
    {
        StreetRamp paper = StreetRamp.Hex(0xe8e0d0);
        c.Polygon([new(5, 4), new(19, 4), new(21, 21), new(3, 21)], paper.Mid);
        c.Rect(4, 2, 16, 3, paper.Dark);
        c.Dither(4, 2, 16, 1, paper.Deep, paper.Mid);
        c.Rect(7, 9, 10, 7, StreetPalette.Hex(0x3a62a8));
        c.Rect(9, 11, 6, 3, StreetPalette.Hex(0xf6f0e0));
        c.Line(4, 5, 4, 20, paper.Light, 1);
        c.Ellipse(15, 19, 5, 3, StreetPalette.Hex(0xfaf6ee));
        c.Set(7, 6, paper.Glint);
    }

    private static void RawBaconIcon(PixelCanvas c)
    {
        StreetRamp meat = StreetRamp.Hex(0xd86a6a);
        c.Polygon([new(2, 6), new(12, 3), new(22, 6), new(21, 19), new(11, 22), new(3, 19)], meat.Mid);
        for (int i = 0; i < 4; i++)
        {
            c.Line(3, 8 + (i * 3), 21, 7 + (i * 3), i % 2 == 0 ? StreetPalette.Hex(0xf6e0d8) : meat.Dark, 1);
        }

        c.Line(2, 6, 12, 3, meat.Light, 1);
        c.Line(3, 19, 11, 22, meat.Deep, 1);
        c.Set(8, 5, meat.Glint);
    }

    private static void FriedEggsIcon(PixelCanvas c)
    {
        StreetRamp pan = StreetRamp.Hex(0x34363c);
        c.Ellipse(1, 3, 22, 19, pan.Mid);
        c.Ellipse(2, 4, 20, 17, pan.Dark);
        c.Ellipse(3, 6, 10, 9, StreetPalette.Hex(0xf6f2e8));
        c.Ellipse(10, 10, 11, 9, StreetPalette.Hex(0xf0ece0));
        c.Ellipse(6, 8, 4, 4, StreetPalette.Hex(0xf0b820));
        c.Ellipse(14, 12, 4, 4, StreetPalette.Hex(0xe8a818));
        c.Set(7, 9, StreetPalette.Hex(0xfff0a0));
        c.Set(15, 13, StreetPalette.Hex(0xfff0a0));
        c.Set(10, 7, StreetPalette.Hex(0xc09040));
    }

    private static void BakedPotatoIcon(PixelCanvas c)
    {
        StreetRamp skin = StreetRamp.Hex(0x9a6a38);
        c.Ellipse(2, 8, 20, 13, skin.Mid);
        c.Polygon([new(5, 11), new(12, 8), new(19, 11), new(17, 14), new(7, 14)], StreetPalette.Hex(0xf6ecc0));
        c.Rect(10, 9, 4, 3, StreetPalette.Hex(0xf0d048));
        c.Line(4, 17, 20, 17, skin.Dark, 1);
        c.Line(9, 3, 8, 6, StreetPalette.Hex(0xd8d8d8), 1);
        c.Line(13, 2, 14, 6, StreetPalette.Hex(0xd8d8d8), 1);
        c.Set(5, 13, skin.Light);
    }

    private static void PancakesIcon(PixelCanvas c)
    {
        StreetRamp cake = StreetRamp.Hex(0xd8a458);
        StreetRamp plate = StreetRamp.Hex(0xe8ecf0);
        c.Ellipse(1, 14, 22, 8, plate.Mid);
        for (int i = 0; i < 3; i++)
        {
            c.Ellipse(4, 12 - (i * 3), 16, 6, i % 2 == 0 ? cake.Mid : cake.Dark);
            c.Line(5, 14 - (i * 3), 19, 14 - (i * 3), cake.Light, 1);
        }

        c.Rect(10, 2, 4, 3, StreetPalette.Hex(0xf6e060));
        c.Line(8, 6, 16, 6, StreetPalette.Hex(0x8a3a10), 1);
        c.Set(6, 11, cake.Glint);
    }

    private static void FriedBaconIcon(PixelCanvas c)
    {
        StreetRamp bacon = StreetRamp.Hex(0xa83a22);
        for (int i = 0; i < 3; i++)
        {
            c.Line(2, 7 + (i * 5), 6, 4 + (i * 5), bacon.Mid, 3);
            c.Line(6, 4 + (i * 5), 10, 8 + (i * 5), bacon.Mid, 3);
            c.Line(10, 8 + (i * 5), 14, 5 + (i * 5), bacon.Dark, 3);
            c.Line(14, 5 + (i * 5), 20, 8 + (i * 5), bacon.Mid, 3);
            c.Line(3, 6 + (i * 5), 9, 7 + (i * 5), StreetPalette.Hex(0xe8b070), 1);
        }

        c.Set(16, 5, bacon.Glint);
        c.Set(4, 11, bacon.Glint);
    }

    private static void FriedMushroomsIcon(PixelCanvas c)
    {
        StreetRamp cap = StreetRamp.Hex(0x9a6a3a);
        c.Ellipse(1, 8, 11, 7, cap.Mid);
        c.Rect(5, 13, 4, 7, StreetPalette.Hex(0xe8d8b0));
        c.Ellipse(12, 6, 11, 7, cap.Dark);
        c.Rect(16, 11, 4, 8, StreetPalette.Hex(0xd8c898));
        c.Line(2, 10, 9, 9, cap.Light, 1);
        c.Line(13, 8, 20, 8, cap.Mid, 1);
        c.Ellipse(8, 19, 7, 3, StreetPalette.Hex(0x4a8a3a));
        c.Set(4, 9, cap.Glint);
    }

    private static void BerryCompoteIcon(PixelCanvas c)
    {
        StreetRamp jam = StreetRamp.Hex(0x6a1a4a);
        c.Rect(4, 7, 16, 15, StreetPalette.Hex(0xc8d8e0));
        c.Rect(5, 9, 14, 12, jam.Mid);
        c.Rect(3, 3, 18, 4, StreetPalette.Hex(0xd8c068));
        c.Rect(3, 3, 18, 1, StreetPalette.Hex(0xf0e098));
        c.Ellipse(7, 11, 3, 3, jam.Light);
        c.Ellipse(12, 14, 3, 3, jam.Light);
        c.Ellipse(9, 17, 3, 3, jam.Dark);
        c.Line(6, 8, 6, 21, StreetPalette.Hex(0xf0f6f8), 1);
        c.Set(8, 12, jam.Glint);
    }

    private static void FishCakesIcon(PixelCanvas c)
    {
        StreetRamp crust = StreetRamp.Hex(0xc8883a);
        c.Ellipse(1, 12, 12, 9, crust.Mid);
        c.Ellipse(11, 8, 12, 9, crust.Dark);
        c.Ellipse(3, 14, 8, 5, crust.Light);
        c.Ellipse(13, 10, 8, 5, crust.Mid);
        c.Polygon([new(2, 3), new(8, 2), new(10, 5), new(8, 8), new(2, 7)], StreetPalette.Hex(0x7a9ab8));
        c.Set(3, 4, StreetPalette.Hex(0x14161a));
        c.Set(5, 14, crust.Glint);
        c.Set(15, 10, crust.Glint);
    }

    private static void RabbitPieIcon(PixelCanvas c)
    {
        StreetRamp crust = StreetRamp.Hex(0xd09848);
        c.Ellipse(1, 5, 22, 16, StreetPalette.Hex(0xe0e4e8));
        c.Ellipse(3, 6, 18, 13, crust.Mid);
        c.Ellipse(5, 7, 10, 5, crust.Light);
        c.Line(6, 12, 18, 12, crust.Dark, 1);
        c.Line(12, 8, 12, 17, crust.Dark, 1);
        c.Polygon([new(9, 9), new(10, 3), new(12, 9)], crust.Dark);
        c.Polygon([new(12, 9), new(14, 3), new(15, 9)], crust.Dark);
        c.Set(8, 8, crust.Glint);
        c.Set(17, 15, crust.Deep);
    }

    private static void BakedBeansIcon(PixelCanvas c)
    {
        StreetRamp pot = StreetRamp.Hex(0x7a3a1c);
        c.Polygon([new(2, 8), new(22, 8), new(20, 21), new(4, 21)], pot.Mid);
        c.Ellipse(2, 5, 20, 7, pot.Dark);
        c.Ellipse(4, 6, 16, 5, StreetPalette.Hex(0xb04a1c));
        for (int i = 0; i < 5; i++)
        {
            c.Ellipse(5 + (i * 3), 7 + (i % 2), 3, 2, StreetPalette.Hex(0xe8d4a8));
        }

        c.Rect(0, 10, 3, 2, pot.Deep);
        c.Rect(21, 10, 3, 2, pot.Deep);
        c.Line(5, 12, 5, 20, pot.Light, 1);
        c.Set(8, 5, StreetPalette.Hex(0xd8d8d8));
    }

    private static void PotatoSoupIcon(PixelCanvas c)
    {
        StreetRamp bowl = StreetRamp.Hex(0xb8683a);
        c.Polygon([new(2, 10), new(22, 10), new(19, 21), new(5, 21)], bowl.Mid);
        c.Ellipse(2, 8, 20, 6, StreetPalette.Hex(0xf0e0b0));
        c.Ellipse(5, 9, 5, 3, StreetPalette.Hex(0xd8b870));
        c.Ellipse(13, 10, 5, 3, StreetPalette.Hex(0xd8b870));
        c.Rect(7, 17, 10, 1, bowl.Dark);
        c.Line(8, 6, 7, 2, StreetPalette.Hex(0xe0e0e0), 1);
        c.Line(12, 6, 13, 1, StreetPalette.Hex(0xe0e0e0), 1);
        c.Line(16, 6, 15, 3, StreetPalette.Hex(0xe0e0e0), 1);
        c.Set(4, 12, bowl.Glint);
    }

    private static void HashBrownsIcon(PixelCanvas c)
    {
        StreetRamp hash = StreetRamp.Hex(0xd8a030);
        c.Polygon([new(3, 6), new(19, 3), new(22, 17), new(7, 21)], hash.Mid);
        c.Dither(4, 6, 16, 12, hash.Dark, hash.Light);
        for (int i = 0; i < 5; i++)
        {
            c.Line(5 + (i * 3), 6 + i, 8 + (i * 3), 18, hash.Deep, 1);
        }

        c.Line(8, 9, 12, 12, StreetPalette.Hex(0xa83a22), 2);
        c.Line(14, 13, 18, 10, StreetPalette.Hex(0xa83a22), 2);
        c.Set(6, 7, hash.Glint);
        c.Set(17, 5, hash.Glint);
    }

    private static void OintmentIcon(PixelCanvas c)
    {
        StreetRamp wax = StreetRamp.Hex(0xc8a848);
        c.Rect(4, 10, 16, 11, wax.Mid);
        c.Ellipse(4, 7, 16, 6, wax.Light);
        c.Ellipse(6, 8, 12, 3, StreetPalette.Hex(0x7a9a3a));
        c.Rect(4, 16, 16, 5, wax.Dark);
        c.Rect(8, 13, 8, 5, StreetPalette.Hex(0xf0e8d0));
        c.Rect(11, 14, 2, 3, StreetPalette.Hex(0x3a8a3a));
        c.Line(5, 11, 5, 20, wax.Glint, 1);
        c.Line(9, 3, 13, 5, StreetPalette.Hex(0x4a8a3a), 2);
    }

    private static void FeverBrewIcon(PixelCanvas c)
    {
        StreetRamp cup = StreetRamp.Hex(0xc03a3a);
        c.Rect(3, 9, 14, 12, cup.Mid);
        c.Rect(3, 9, 14, 2, StreetPalette.Hex(0x8a5a1a));
        c.Ellipse(15, 11, 7, 7, cup.Dark);
        c.Ellipse(17, 13, 3, 3, StreetPalette.Hex(0x14161a));
        c.Line(4, 11, 4, 20, cup.Light, 1);
        c.Line(7, 6, 6, 1, StreetPalette.Hex(0xe0e0e0), 1);
        c.Line(11, 6, 12, 1, StreetPalette.Hex(0xe0e0e0), 1);
        c.Rect(8, 14, 4, 3, StreetPalette.Hex(0xf0e8d0));
        c.Set(9, 15, cup.Deep);
    }

    private static void PoppyTeaIcon(PixelCanvas c)
    {
        StreetRamp cup = StreetRamp.Hex(0xe8e4dc);
        c.Rect(3, 10, 13, 11, cup.Mid);
        c.Rect(3, 10, 13, 2, StreetPalette.Hex(0x9a6a2a));
        c.Ellipse(14, 12, 7, 6, cup.Dark);
        c.Ellipse(16, 14, 3, 2, StreetPalette.Hex(0x14161a));
        c.Ellipse(5, 1, 5, 5, StreetPalette.Hex(0xd82a3a));
        c.Ellipse(7, 3, 2, 2, StreetPalette.Hex(0x14161a));
        c.Line(8, 6, 10, 10, StreetPalette.Hex(0x4a8a3a), 1);
        c.Line(4, 12, 4, 20, cup.Light, 1);
        c.Set(12, 4, StreetPalette.Hex(0xe0e0e0));
    }

    private static void HoneyLozengeIcon(PixelCanvas c)
    {
        StreetRamp honey = StreetRamp.Hex(0xe8a820);
        c.Polygon([new(4, 9), new(12, 5), new(20, 9), new(20, 17), new(12, 21), new(4, 17)], honey.Mid);
        c.Polygon([new(7, 10), new(12, 7), new(17, 10)], honey.Light);
        c.Line(4, 17, 12, 21, honey.Deep, 1);
        c.Line(12, 21, 20, 17, honey.Dark, 1);
        c.Line(12, 7, 12, 19, honey.Dark, 1);
        c.Ellipse(14, 13, 3, 3, StreetPalette.Hex(0x7a9a3a));
        c.Set(8, 9, honey.Glint);
        c.Set(9, 10, honey.Glint);
    }

    private static void NettleTeaIcon(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0x4a9a4a);
        c.Polygon([new(4, 8), new(16, 8), new(15, 21), new(5, 21)], StreetPalette.Hex(0xd8ecf0));
        c.Polygon([new(5, 10), new(15, 10), new(14, 20), new(6, 20)], glass.Mid);
        c.Ellipse(14, 10, 8, 7, StreetPalette.Hex(0xc8dce0));
        c.Ellipse(16, 12, 4, 3, StreetPalette.Hex(0x0c1a10));
        c.Polygon([new(7, 1), new(11, 3), new(9, 8), new(6, 5)], glass.Light);
        c.Line(8, 3, 8, 8, glass.Dark, 1);
        c.Line(5, 9, 5, 19, StreetPalette.Hex(0xf6fcff), 1);
        c.Set(8, 12, glass.Glint);
    }
}
