namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icons of the sixth wave of goods: a scythe, a pick handle, bolt cutters, three armor pieces, a medic's bag, a tool roll and twelve foods and remedies; returns false for ids it does not know.
    private static bool SeventhItem(PixelCanvas c, string itemId)
    {
        Action<PixelCanvas>? paint = itemId switch
        {
            "scythe" => Scythe,
            "pickhandle" => PickHandle,
            "boltcutters" => BoltCutters,
            "leatherapron" => LeatherApron,
            "pothelm" => PotHelm,
            "ringvest" => RingVest,
            "medbag" => MedBag,
            "toolroll" => ToolRoll,
            "bonebroth" => BoneBroth,
            "yarrowpoultice" => YarrowPoultice,
            "elderberrycordial" => ElderberryCordial,
            "honeycake" => HoneyCake,
            "oatcake" => OatCake,
            "campcoffee" => CampCoffee,
            "smokedsausage" => SmokedSausage,
            "charcoaltabs" => CharcoalTabs,
            "rehydration" => RehydrationSalts,
            "resinbalm" => ResinBalm,
            "peppermint" => PeppermintDrops,
            "fishchowder" => FishChowder,
            _ => null,
        };

        paint?.Invoke(c);
        return paint != null;
    }

    private static void Scythe(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x9a7448);
        StreetRamp steel = StreetRamp.Hex(0xb4bcc8);
        c.Line(2, 22, 14, 8, wood.Mid, 2);
        c.Line(8, 17, 10, 19, wood.Deep, 1);
        c.Polygon([new(13, 9), new(15, 4), new(19, 2), new(23, 3), new(23, 5), new(19, 5), new(16, 8)], steel.Mid);
        c.Line(15, 4, 23, 3, steel.Light, 1);
        c.Line(16, 8, 22, 5, steel.Dark, 1);
        c.Set(20, 3, steel.Glint);
        c.Set(4, 20, wood.Deep);
    }

    private static void PickHandle(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0xb98a50);
        StreetRamp tape = StreetRamp.Hex(0x3a3a44);
        c.Line(3, 21, 19, 5, wood.Mid, 3);
        c.Line(2, 22, 6, 18, tape.Mid, 3);
        c.Line(7, 17, 9, 15, tape.Mid, 3);
        c.Line(5, 17, 18, 4, wood.Light, 1);
        c.Line(8, 21, 21, 8, wood.Dark, 1);
        c.Ellipse(18, 2, 4, 4, wood.Light);
        c.Set(13, 11, wood.Deep);
        c.Set(14, 9, wood.Deep);
    }

    private static void BoltCutters(PixelCanvas c)
    {
        StreetRamp grip = StreetRamp.Hex(0xc8382c);
        StreetRamp steel = StreetRamp.Hex(0x6a7280);
        c.Line(2, 22, 13, 11, grip.Mid, 3);
        c.Line(2, 16, 13, 11, grip.Dark, 3);
        c.Line(13, 11, 18, 6, steel.Mid, 3);
        c.Polygon([new(16, 8), new(19, 3), new(22, 3), new(21, 8), new(19, 10)], steel.Light);
        c.Polygon([new(17, 10), new(22, 9), new(23, 12), new(19, 14), new(15, 13)], steel.Dark);
        c.Set(20, 3, steel.Glint);
        c.Set(14, 11, steel.Glint);
        c.Set(21, 10, steel.Deep);
    }

    private static void LeatherApron(PixelCanvas c)
    {
        StreetRamp hide = StreetRamp.Hex(0x7a4a28);
        c.Line(8, 2, 9, 7, hide.Dark, 1);
        c.Line(16, 2, 15, 7, hide.Dark, 1);
        c.Polygon([new(9, 6), new(15, 6), new(17, 10), new(20, 22), new(4, 22), new(7, 10)], hide.Mid);
        c.Rect(8, 13, 8, 5, hide.Dark);
        c.Line(8, 13, 15, 13, hide.Light, 1);
        c.Line(12, 13, 12, 17, hide.Deep, 1);
        c.Line(2, 11, 6, 11, hide.Mid, 1);
        c.Line(18, 11, 22, 11, hide.Mid, 1);
        c.Set(10, 8, hide.Glint);
        c.Set(10, 20, hide.Deep);
        c.Set(14, 20, hide.Deep);
    }

    private static void PotHelm(PixelCanvas c)
    {
        StreetRamp iron = StreetRamp.Hex(0x5e646e);
        Color strap = StreetPalette.Hex(0x7a4a28);
        c.Ellipse(4, 4, 16, 16, iron.Mid);
        c.Rect(3, 12, 18, 4, iron.Dark);
        c.Rect(2, 15, 20, 2, iron.Deep);
        c.Rect(0, 8, 4, 3, iron.Mid);
        c.Rect(20, 8, 4, 3, iron.Mid);
        c.Line(6, 17, 6, 22, strap, 1);
        c.Line(18, 17, 18, 22, strap, 1);
        c.Ellipse(7, 6, 5, 4, iron.Light);
        c.Set(9, 7, iron.Glint);
        c.Set(15, 10, iron.Deep);
        c.Set(13, 5, iron.Deep);
    }

    private static void RingVest(PixelCanvas c)
    {
        StreetRamp mail = StreetRamp.Hex(0x8a909c);
        c.Polygon([new(7, 2), new(10, 4), new(14, 4), new(17, 2), new(22, 6), new(19, 11), new(19, 22), new(5, 22), new(5, 11), new(2, 6)], mail.Mid);
        for (int y = 5; y <= 21; y += 2)
        {
            for (int x = 4 + (y % 4 == 1 ? 0 : 1); x <= 20; x += 2)
            {
                if (c.Get(x, y).A > 0f)
                {
                    c.Set(x, y, (x + y) % 3 == 0 ? mail.Glint : mail.Dark);
                }
            }
        }

        c.Line(12, 5, 12, 22, mail.Deep, 1);
        c.Line(5, 21, 19, 21, StreetPalette.Hex(0x5a3a22), 1);
    }

    private static void MedBag(PixelCanvas c)
    {
        StreetRamp hide = StreetRamp.Hex(0x4a3a30);
        Color red = StreetPalette.Hex(0xd03030);
        c.Line(8, 8, 8, 4, hide.Light, 1);
        c.Line(16, 8, 16, 4, hide.Light, 1);
        c.Line(8, 4, 16, 4, hide.Light, 1);
        c.Polygon([new(2, 9), new(22, 9), new(23, 20), new(1, 20)], hide.Mid);
        c.Rect(1, 9, 22, 3, hide.Dark);
        c.Rect(10, 11, 4, 3, StreetPalette.Hex(0xc8a040));
        c.Rect(10, 13, 4, 1, hide.Deep);
        c.Rect(10, 14, 4, 5, StreetPalette.Hex(0xf0f0f0));
        c.Rect(11, 14, 2, 5, red);
        c.Rect(9, 16, 6, 2, red);
        c.Set(4, 13, hide.Glint);
    }

    private static void ToolRoll(PixelCanvas c)
    {
        StreetRamp canvas = StreetRamp.Hex(0xb09a6a);
        StreetRamp steel = StreetRamp.Hex(0x8a929e);
        c.Rect(5, 2, 2, 7, steel.Mid);
        c.Rect(9, 3, 2, 6, StreetPalette.Hex(0xc03a2a));
        c.Rect(13, 1, 2, 8, steel.Light);
        c.Rect(17, 3, 2, 6, StreetPalette.Hex(0x3a6aa0));
        c.Rect(2, 8, 20, 12, canvas.Mid);
        c.Rect(2, 8, 20, 2, canvas.Light);
        c.Rect(2, 18, 20, 2, canvas.Dark);
        c.Line(6, 10, 6, 18, canvas.Deep, 1);
        c.Line(11, 10, 11, 18, canvas.Deep, 1);
        c.Line(16, 10, 16, 18, canvas.Deep, 1);
        c.Rect(9, 8, 6, 13, StreetPalette.Hex(0x6a4a2a));
        c.Set(12, 14, StreetPalette.Hex(0xe0c060));
    }

    private static void BoneBroth(PixelCanvas c)
    {
        StreetRamp bowl = StreetRamp.Hex(0x8a5a38);
        Color bone = StreetPalette.Hex(0xf0e8d0);
        c.Rect(1, 10, 22, 2, bowl.Light);
        c.Polygon([new(1, 11), new(23, 11), new(20, 21), new(4, 21)], bowl.Mid);
        c.Rect(3, 11, 18, 2, StreetPalette.Hex(0xd8a850));
        c.Line(3, 14, 20, 14, bowl.Dark, 1);
        c.Line(13, 9, 21, 3, bone, 2);
        c.Ellipse(19, 1, 4, 4, bone);
        c.Ellipse(11, 8, 4, 4, bone);
        c.Set(8, 7, StreetPalette.Hex(0xd0d4d8));
        c.Set(6, 5, StreetPalette.Hex(0xd0d4d8));
        c.Set(8, 3, StreetPalette.Hex(0xd0d4d8));
    }

    private static void YarrowPoultice(PixelCanvas c)
    {
        Color cloth = StreetPalette.Hex(0xe6e0cc);
        Color clothShade = StreetPalette.Hex(0xb8b098);
        StreetRamp leaf = StreetRamp.Hex(0x4a8a3a);
        c.Ellipse(4, 10, 16, 12, cloth);
        c.Ellipse(6, 16, 12, 6, clothShade);
        c.Line(9, 10, 15, 10, StreetPalette.Hex(0x8a6a3a), 2);
        c.Line(12, 9, 12, 3, leaf.Mid, 1);
        c.Line(12, 6, 8, 3, leaf.Light, 1);
        c.Line(12, 6, 16, 3, leaf.Light, 1);
        c.Rect(7, 2, 3, 2, StreetPalette.Hex(0xf6f6f0));
        c.Rect(11, 1, 3, 2, StreetPalette.Hex(0xf6f6f0));
        c.Rect(15, 2, 3, 2, StreetPalette.Hex(0xf6f6f0));
        c.Set(8, 14, leaf.Dark);
        c.Set(15, 15, leaf.Dark);
    }

    private static void ElderberryCordial(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0x4a2a6a);
        c.Rect(10, 1, 4, 3, StreetPalette.Hex(0xb08a50));
        c.Rect(10, 4, 4, 5, glass.Dark);
        c.Polygon([new(10, 8), new(14, 8), new(19, 12), new(19, 22), new(5, 22), new(5, 12)], glass.Mid);
        c.Rect(7, 14, 10, 6, StreetPalette.Hex(0xe8dcc0));
        c.Ellipse(9, 15, 3, 3, StreetPalette.Hex(0x3a1a5a));
        c.Ellipse(12, 15, 3, 3, StreetPalette.Hex(0x3a1a5a));
        c.Ellipse(10, 17, 3, 3, StreetPalette.Hex(0x3a1a5a));
        c.Line(7, 11, 7, 20, glass.Glint, 1);
    }

    private static void HoneyCake(PixelCanvas c)
    {
        StreetRamp crumb = StreetRamp.Hex(0xc08a40);
        Color honey = StreetPalette.Hex(0xf0b820);
        c.Polygon([new(3, 12), new(12, 7), new(21, 12), new(21, 19), new(12, 22), new(3, 19)], crumb.Mid);
        c.Polygon([new(3, 12), new(12, 7), new(21, 12), new(12, 16)], honey);
        c.Line(3, 12, 3, 19, crumb.Dark, 1);
        c.Line(12, 16, 12, 22, crumb.Dark, 1);
        c.Line(8, 14, 8, 18, honey, 1);
        c.Line(16, 15, 16, 19, honey, 1);
        c.Set(8, 19, honey);
        c.Set(16, 20, honey);
        c.Set(11, 10, StreetPalette.Hex(0xfff0a0));
        c.Set(14, 11, StreetPalette.Hex(0xfff0a0));
    }

    private static void OatCake(PixelCanvas c)
    {
        StreetRamp oat = StreetRamp.Hex(0xd8c08a);
        c.Ellipse(2, 12, 20, 9, oat.Dark);
        c.Ellipse(2, 9, 20, 9, oat.Mid);
        c.Ellipse(5, 5, 14, 8, oat.Light);
        foreach (Vector2I dot in new Vector2I[] { new(8, 7), new(12, 6), new(15, 8), new(7, 11), new(11, 10), new(16, 12), new(5, 14), new(10, 14), new(14, 16), new(18, 14) })
        {
            c.Set(dot.X, dot.Y, oat.Deep);
        }

        c.Set(9, 8, oat.Glint);
    }

    private static void CampCoffee(PixelCanvas c)
    {
        StreetRamp tin = StreetRamp.Hex(0x7a8290);
        c.Rect(4, 9, 14, 12, tin.Mid);
        c.Rect(4, 9, 14, 3, StreetPalette.Hex(0x2a1a14));
        c.Rect(4, 9, 14, 1, tin.Light);
        c.Rect(4, 19, 14, 2, tin.Dark);
        c.Line(18, 11, 22, 11, tin.Mid, 2);
        c.Line(22, 11, 22, 17, tin.Mid, 2);
        c.Line(22, 17, 18, 17, tin.Mid, 2);
        c.Line(7, 14, 7, 18, tin.Glint, 1);
        c.Line(8, 6, 10, 3, StreetPalette.Hex(0xd8dce0), 1);
        c.Line(13, 7, 11, 3, StreetPalette.Hex(0xd8dce0), 1);
        c.Line(15, 6, 16, 2, StreetPalette.Hex(0xd8dce0), 1);
    }

    private static void SmokedSausage(PixelCanvas c)
    {
        StreetRamp meat = StreetRamp.Hex(0x8a3a24);
        Color twine = StreetPalette.Hex(0xd8c898);
        c.Line(3, 6, 20, 6, meat.Mid, 5);
        c.Line(3, 12, 20, 12, meat.Mid, 5);
        c.Line(3, 18, 20, 18, meat.Mid, 5);
        c.Line(3, 4, 20, 4, meat.Light, 1);
        c.Line(3, 10, 20, 10, meat.Light, 1);
        c.Line(3, 16, 20, 16, meat.Light, 1);
        c.Line(3, 8, 20, 8, meat.Deep, 1);
        c.Line(3, 14, 20, 14, meat.Deep, 1);
        c.Line(3, 20, 20, 20, meat.Deep, 1);
        c.Line(10, 2, 10, 21, twine, 1);
        c.Line(17, 2, 17, 21, twine, 1);
    }

    private static void CharcoalTabs(PixelCanvas c)
    {
        StreetRamp pill = StreetRamp.Hex(0x2c2c34);
        StreetRamp chalk = StreetRamp.Hex(0xd8d8d0);
        c.Rect(2, 15, 20, 6, chalk.Mid);
        c.Rect(2, 15, 20, 1, chalk.Light);
        c.Rect(2, 20, 20, 1, chalk.Dark);
        foreach (Vector2I at in new Vector2I[] { new(5, 8), new(11, 5), new(16, 9), new(9, 11), new(14, 14), new(4, 13) })
        {
            c.Ellipse(at.X, at.Y, 5, 4, pill.Mid);
            c.Set(at.X + 1, at.Y + 1, pill.Glint);
        }

        c.Set(6, 18, chalk.Deep);
        c.Set(13, 18, chalk.Deep);
    }

    private static void RehydrationSalts(PixelCanvas c)
    {
        Color paper = StreetPalette.Hex(0xf0f0ea);
        Color blue = StreetPalette.Hex(0x2a78c8);
        c.Rect(5, 2, 14, 20, paper);
        c.Rect(5, 2, 14, 3, StreetPalette.Hex(0xb8bcc4));
        c.Rect(5, 19, 14, 3, StreetPalette.Hex(0xb8bcc4));
        c.Rect(5, 10, 14, 4, blue);
        c.Polygon([new(12, 5), new(15, 9), new(14, 10), new(10, 10), new(9, 9)], blue);
        c.Rect(6, 15, 12, 1, StreetPalette.Hex(0x8a8e98));
        c.Rect(6, 17, 8, 1, StreetPalette.Hex(0x8a8e98));
        c.Set(11, 7, StreetPalette.Hex(0xc0e0ff));
        for (int x = 5; x <= 18; x += 2)
        {
            c.Set(x, 2, StreetPalette.Hex(0x8a8e98));
            c.Set(x, 21, StreetPalette.Hex(0x8a8e98));
        }
    }

    private static void ResinBalm(PixelCanvas c)
    {
        StreetRamp tin = StreetRamp.Hex(0xa0a4ac);
        Color amber = StreetPalette.Hex(0xd88a20);
        StreetRamp pine = StreetRamp.Hex(0x3a7a44);
        c.Ellipse(3, 12, 18, 9, tin.Dark);
        c.Ellipse(3, 9, 18, 10, tin.Mid);
        c.Ellipse(5, 10, 14, 6, amber);
        c.Ellipse(8, 11, 6, 3, StreetPalette.Hex(0xf0b848));
        c.Set(9, 11, StreetPalette.Hex(0xfff0b0));
        c.Line(12, 8, 18, 2, pine.Mid, 1);
        c.Line(14, 6, 11, 4, pine.Light, 1);
        c.Line(16, 4, 20, 5, pine.Light, 1);
        c.Line(15, 5, 13, 7, pine.Dark, 1);
        c.Set(5, 12, tin.Glint);
    }

    private static void PeppermintDrops(PixelCanvas c)
    {
        Color white = StreetPalette.Hex(0xf4f4f0);
        Color red = StreetPalette.Hex(0xd83a3a);
        c.Rect(2, 14, 20, 8, StreetPalette.Hex(0x3a8a8a));
        c.Rect(2, 14, 20, 2, StreetPalette.Hex(0x58b0b0));
        c.Rect(2, 20, 20, 2, StreetPalette.Hex(0x286a6a));
        foreach (Vector2I at in new Vector2I[] { new(3, 4), new(10, 2), new(16, 5), new(7, 9) })
        {
            c.Ellipse(at.X, at.Y, 6, 6, white);
            c.Line(at.X + 1, at.Y + 4, at.X + 4, at.Y + 1, red, 1);
            c.Line(at.X + 1, at.Y + 2, at.X + 2, at.Y + 1, red, 1);
            c.Line(at.X + 3, at.Y + 5, at.X + 4, at.Y + 4, red, 1);
        }

        c.Rect(7, 17, 10, 2, white);
    }

    private static void FishChowder(PixelCanvas c)
    {
        StreetRamp bowl = StreetRamp.Hex(0x4a6a8a);
        Color soup = StreetPalette.Hex(0xe8dcb8);
        Color fish = StreetPalette.Hex(0xc8cdd4);
        c.Ellipse(2, 9, 20, 6, bowl.Light);
        c.Ellipse(3, 10, 18, 4, soup);
        c.Polygon([new(2, 12), new(22, 12), new(18, 21), new(6, 21)], bowl.Mid);
        c.Rect(4, 16, 16, 1, bowl.Dark);
        c.Ellipse(8, 9, 6, 3, fish);
        c.Polygon([new(14, 10), new(18, 8), new(18, 12)], fish);
        c.Set(9, 10, StreetPalette.Hex(0x303038));
        c.Set(5, 11, StreetPalette.Hex(0x58a048));
        c.Set(17, 13, StreetPalette.Hex(0xe0a050));
        c.Line(9, 6, 11, 2, StreetPalette.Hex(0xd8dce0), 1);
        c.Line(14, 6, 12, 2, StreetPalette.Hex(0xd8dce0), 1);
        c.Line(17, 6, 18, 3, StreetPalette.Hex(0xd8dce0), 1);
    }
}
