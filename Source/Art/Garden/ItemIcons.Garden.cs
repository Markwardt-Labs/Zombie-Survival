namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icon of the planter box or a seed packet; returns false for ids it does not know.
    private static bool GardenItem(PixelCanvas c, string itemId)
    {
        if (itemId == ItemCatalogGarden.Box)
        {
            PlanterIcon(c);
            return true;
        }

        GardenCrop crop = GardenRules.CropOf(itemId);
        if (crop == GardenCrop.None)
        {
            return false;
        }

        SeedPacketIcon(c, crop);
        return true;
    }

    private static void PlanterIcon(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x8a5c34);
        StreetRamp leaf = StreetPalette.Leaf;
        c.Rect(3, 10, 18, 4, StreetPalette.Hex(0x4a3020));
        c.Rect(3, 14, 18, 7, wood.Mid);
        c.Rect(3, 14, 18, 1, wood.Light);
        c.Rect(3, 17, 18, 1, wood.Deep);
        c.Rect(2, 9, 2, 13, wood.Dark);
        c.Rect(20, 9, 2, 13, wood.Dark);
        foreach (int x in new[] { 7, 12, 17 })
        {
            c.Rect(x, 6, 1, 5, leaf.Dark);
            c.Rect(x - 2, 5, 2, 2, leaf.Light);
            c.Rect(x + 1, 4, 2, 2, leaf.Mid);
        }
    }

    // A paper packet, folded over at the head, with its fruit painted large on the front and a few seeds spilled beside it.
    private static void SeedPacketIcon(PixelCanvas c, GardenCrop crop)
    {
        StreetRamp paper = StreetRamp.Hex(crop switch
        {
            GardenCrop.Tomato => 0xe8dcb8,
            GardenCrop.Sweetcorn => 0xc8d8a0,
            GardenCrop.Pumpkin => 0x9cb8c8,
            GardenCrop.Onion => 0xc8a878,
            _ => 0xe0c8c0,
        });
        c.Polygon([new(4, 3), new(17, 2), new(19, 21), new(5, 22)], paper.Mid);
        c.Polygon([new(4, 3), new(17, 2), new(18, 6), new(4, 7)], paper.Dark);
        c.Line(4, 7, 18, 6, paper.Light);
        c.Line(5, 21, 18, 20, paper.Dark);
        switch (crop)
        {
            case GardenCrop.Tomato:
                c.Ellipse(7, 10, 9, 8, StreetPalette.Hex(0xc22e26));
                c.Set(9, 12, StreetPalette.Hex(0xff9878));
                c.Rect(10, 8, 3, 2, StreetPalette.Hex(0x3c6c2c));
                break;
            case GardenCrop.Sweetcorn:
                c.Ellipse(9, 8, 6, 12, StreetPalette.Hex(0xe6b82c));
                c.Line(11, 9, 11, 17, StreetPalette.Hex(0xfce47a));
                c.Line(8, 20, 10, 13, StreetPalette.Hex(0x3c6c2c), 2);
                c.Line(16, 20, 13, 14, StreetPalette.Hex(0x4e8a38), 2);
                break;
            case GardenCrop.Pumpkin:
                c.Ellipse(6, 10, 12, 9, StreetPalette.Hex(0xd8701c));
                c.Line(12, 11, 12, 17, StreetPalette.Hex(0xa04c10));
                c.Line(9, 12, 9, 16, StreetPalette.Hex(0xf09c40));
                c.Rect(11, 8, 2, 3, StreetPalette.Hex(0x4a5a20));
                break;
            case GardenCrop.Onion:
                c.Ellipse(8, 11, 8, 8, StreetPalette.Hex(0x9a5c80));
                c.Ellipse(9, 11, 5, 5, StreetPalette.Hex(0xc28aa4));
                c.Line(12, 11, 11, 8, StreetPalette.Hex(0x4e8a38), 1);
                c.Line(12, 11, 15, 8, StreetPalette.Hex(0x4e8a38), 1);
                break;
            default:
                c.Line(11, 20, 11, 10, StreetPalette.Hex(0x3c6c2c), 1);
                foreach ((int x, int y) in new[] { (7, 11), (13, 10), (8, 15), (13, 15), (10, 8) })
                {
                    c.Ellipse(x, y, 4, 3, StreetPalette.Hex(0x4e8a38));
                    c.Set(x + 1, y, StreetPalette.Hex(0x8cc870));
                }

                break;
        }

        Color seed = StreetPalette.Hex(crop switch
        {
            GardenCrop.Tomato => 0xe8d49c,
            GardenCrop.Sweetcorn => 0xf0c83c,
            GardenCrop.Pumpkin => 0xf4ecd4,
            GardenCrop.Onion => 0xd8a060,
            _ => 0x8a6a40,
        });
        c.Rect(19, 18, 2, 3, seed);
        c.Rect(21, 21, 2, 2, seed);
        c.Rect(18, 22, 2, 1, seed);
    }
}
