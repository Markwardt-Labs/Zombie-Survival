namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icon of the signal pistol; returns false for ids it does not know.
    private static bool SignalItem(PixelCanvas c, string itemId)
    {
        if (itemId != SignalRules.Pistol)
        {
            return false;
        }

        StreetRamp orange = StreetRamp.Hex(0xd8661e);
        StreetRamp iron = StreetRamp.Hex(0x4a4c58);
        c.Rect(9, 5, 13, 7, orange.Mid);
        c.Rect(9, 5, 13, 2, orange.Light);
        c.Rect(9, 11, 13, 1, orange.Dark);
        c.Rect(20, 4, 3, 9, iron.Mid);
        c.Rect(20, 4, 3, 1, iron.Light);
        c.Rect(22, 6, 1, 5, iron.Deep);
        c.Polygon([new(8, 8), new(14, 11), new(10, 21), new(4, 19)], orange.Dark);
        c.Line(6, 18, 10, 10, orange.Mid, 2);
        c.Rect(7, 4, 3, 4, iron.Dark);
        c.Line(13, 12, 16, 15, iron.Light);
        c.Line(16, 15, 14, 17, iron.Light);
        c.Set(13, 14, iron.Mid);
        return true;
    }
}
