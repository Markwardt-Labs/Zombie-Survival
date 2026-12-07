namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icon of an item of the traders and the campfire; returns false for ids it does not know.
    private static bool TradeItem(PixelCanvas c, string itemId)
    {
        if (itemId != ItemCatalogTrade.CampfireKit)
        {
            return false;
        }

        CampfireKit(c);
        return true;
    }

    private static void CampfireKit(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x9a6a3a);
        StreetRamp cloth = StreetRamp.Hex(0xd8d0b8);
        StreetRamp flame = StreetRamp.Hex(0xe8741c);
        c.Rect(4, 15, 16, 3, wood.Mid);
        c.Rect(4, 15, 16, 1, wood.Light);
        c.Rect(4, 17, 16, 1, wood.Dark);
        c.Rect(3, 18, 3, 3, wood.Deep);
        c.Rect(18, 18, 3, 3, wood.Deep);
        c.Rect(7, 9, 10, 6, cloth.Mid);
        c.Rect(7, 9, 10, 1, cloth.Light);
        c.Rect(7, 14, 10, 1, cloth.Dark);
        c.Rect(11, 9, 2, 7, StreetPalette.Hex(0x7a4a2a));
        c.Rect(10, 3, 4, 6, flame.Mid);
        c.Rect(11, 2, 2, 3, flame.Light);
        c.Rect(11, 5, 2, 3, StreetPalette.Hex(0xf8d060));
        c.Set(12, 1, flame.Glint);
    }
}
