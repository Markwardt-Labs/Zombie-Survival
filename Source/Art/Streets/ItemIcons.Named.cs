namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    /// <summary>Returns the icon an item is shown with in the interface and in the world: a named weapon is its plain pattern with the marks that make it that one weapon, anything else its own icon.</summary>
    public static PixelCanvas Shown(string id)
    {
        PixelCanvas icon = Icon(LegendaryRules.IconOf(id));
        if (ItemCatalogLegendary.Has(id))
        {
            Mark(icon, id);
        }

        return icon;
    }

    // The marks of each named weapon, painted over its plain pattern, after the details its description tells of.
    private static void Mark(PixelCanvas c, string id)
    {
        Color outline = StreetPalette.Hex(0x14141a);
        Color steel = StreetPalette.Hex(0xdce2ec);
        Color brass = StreetPalette.Hex(0xe8b83c);
        Color brassLight = StreetPalette.Hex(0xfbe08a);
        Color red = StreetPalette.Hex(0xd23a30);
        Color leather = StreetPalette.Hex(0x4a2c18);
        switch (id)
        {
            case "marshalrevolver":
                // A brass cylinder, a brass bead along the barrel and a brass butt cap.
                c.Rect(7, 8, 4, 5, outline);
                c.Rect(8, 9, 2, 3, brass);
                c.Set(8, 9, brassLight);
                c.Rect(13, 6, 8, 1, brass);
                c.Rect(21, 4, 2, 2, brass);
                c.Rect(2, 19, 6, 2, brass);
                c.Rect(3, 19, 3, 1, brassLight);
                break;
            case "stationaxe":
                // The station number plate on the haft and the paint worn to bright steel at the edge.
                c.Rect(5, 14, 7, 6, outline);
                c.Rect(6, 15, 5, 4, brass);
                c.Rect(7, 16, 1, 2, outline);
                c.Rect(9, 16, 1, 2, outline);
                c.Line(12, 5, 17, 0, steel, 2);
                break;
            case "nailbat":
                // Nails standing out all round the barrel and a ribbon on the grip.
                foreach ((int x, int y) in new[] { (9, 8), (12, 5), (15, 2), (14, 13), (17, 10), (20, 7) })
                {
                    c.Set(x, y, steel);
                    c.Set(x + (x < 14 && y < 10 ? 1 : -1), y + (x < 14 && y < 10 ? 1 : -1), outline);
                    c.Rect(x - 1, y - 1, 2, 2, steel);
                }

                c.Line(2, 15, 7, 19, red, 2);
                c.Rect(1, 14, 2, 2, red);
                break;
            case "callowayrifle":
                // Brass rings holding the scope and a brass plate on the walnut stock.
                c.Rect(9, 4, 7, 3, outline);
                c.Rect(10, 5, 5, 1, StreetPalette.Hex(0x8ed0e6));
                c.Rect(9, 4, 2, 5, brass);
                c.Rect(14, 4, 2, 5, brass);
                c.Rect(1, 12, 2, 5, brass);
                c.Rect(5, 13, 3, 2, brassLight);
                break;
            case "odessacleaver":
                // A red cord loop through the handle and an edge bright from the stone.
                foreach ((int x, int y) in new[] { (3, 20), (2, 20), (1, 20), (0, 21), (0, 22), (1, 23), (2, 23), (3, 22) })
                {
                    c.Set(x, y, red);
                }

                c.Line(11, 16, 22, 5, StreetPalette.Hex(0xf6faff));
                c.Rect(18, 3, 3, 3, outline);
                c.Set(19, 4, StreetPalette.Hex(0x34363e));
                break;
            case "ferrymanhook":
                // A brass tipped hook that curls right back, and tarred twine on the shaft.
                c.Line(15, 7, 20, 2, brass, 2);
                c.Line(19, 2, 23, 6, brass, 2);
                c.Line(23, 6, 20, 10, brass);
                c.Set(21, 2, brassLight);
                c.Line(6, 15, 9, 18, leather, 2);
                c.Line(10, 11, 13, 14, leather, 2);
                break;
            case "governorsabre":
                // A gilt guard with a red tassel swinging from it.
                c.Line(6, 12, 12, 18, brass, 2);
                c.Set(7, 12, brassLight);
                c.Line(11, 18, 15, 20, red);
                c.Rect(14, 20, 4, 4, red);
                c.Rect(15, 21, 1, 3, outline);
                c.Rect(13, 19, 3, 2, brass);
                break;
            case "bullsledge":
                // Strips of a belt round the haft, buckle and all.
                c.Line(5, 16, 8, 19, leather, 3);
                c.Line(9, 12, 12, 15, leather, 3);
                c.Rect(7, 14, 4, 4, brass);
                c.Rect(8, 15, 2, 2, leather);
                break;
            case "sergeantknife":
                // A knuckle guard looped over the grip.
                c.Line(5, 14, 3, 19, outline, 3);
                c.Line(3, 19, 7, 22, outline, 3);
                c.Line(7, 22, 12, 19, outline, 3);
                c.Line(5, 14, 3, 19, brass);
                c.Line(3, 19, 7, 22, brass);
                c.Line(7, 22, 12, 19, brass);
                c.Set(5, 21, brassLight);
                break;
            case "wardenhalberd":
                // A broad crescent blade under a long spearhead.
                c.Polygon([new Vector2I(10, 3), new Vector2I(17, 6), new Vector2I(14, 10), new Vector2I(8, 11)], outline);
                c.Polygon([new Vector2I(11, 5), new Vector2I(15, 7), new Vector2I(13, 9), new Vector2I(10, 9)], steel);
                c.Line(18, 6, 23, 1, outline, 3);
                c.Line(18, 6, 23, 1, steel);
                c.Line(4, 20, 6, 18, red, 2);
                break;
            case "revenantblade":
                // A long pale grey blade with dark nicks and a cold cord on the grip.
                c.Line(10, 13, 21, 2, StreetPalette.Hex(0x9aa6a0), 2);
                c.Line(10, 12, 20, 2, StreetPalette.Hex(0xc8d4cc));
                foreach ((int x, int y) in new[] { (13, 11), (16, 8), (19, 5) })
                {
                    c.Rect(x, y, 2, 2, outline);
                }

                c.Line(3, 18, 7, 22, StreetPalette.Hex(0x58606a), 2);
                break;
            default:
                break;
        }
    }
}
