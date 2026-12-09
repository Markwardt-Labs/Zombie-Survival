namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    /// <summary>Paints the bench parts of fitted mods onto a weapon icon: a scope, a can on the muzzle or a long magazine on a gun, a whetted edge, a lead weight, riveted bands or studs on a melee weapon. The icon is changed and returned.</summary>
    public static PixelCanvas WithMods(PixelCanvas icon, int mask, bool ranged)
    {
        Color outline = StreetPalette.Hex(0x14141a);
        Color steel = StreetPalette.Hex(0xc4cad4);
        Color brass = StreetPalette.Hex(0xd8aa3a);
        Color dark = StreetPalette.Hex(0x30323a);
        foreach (string id in ModLook.Ids(mask).Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            switch (id)
            {
                case "scope" when ranged:
                    icon.Rect(8, 3, 9, 3, outline);
                    icon.Rect(9, 4, 7, 1, dark.Lightened(0.25f));
                    icon.Set(8, 4, StreetPalette.Hex(0x8ed0e6));
                    icon.Set(10, 5, brass);
                    icon.Set(14, 5, brass);
                    icon.Set(10, 6, brass);
                    icon.Set(14, 6, brass);
                    break;
                case "suppressor" when ranged:
                    icon.Rect(19, 6, 5, 5, outline);
                    icon.Rect(20, 7, 3, 3, dark);
                    icon.Rect(20, 7, 3, 1, steel);
                    icon.Set(20, 9, brass);
                    break;
                case "extended" when ranged:
                    icon.Rect(9, 14, 5, 8, outline);
                    icon.Rect(10, 14, 3, 7, dark);
                    icon.Rect(10, 15, 1, 5, dark.Lightened(0.3f));
                    icon.Rect(10, 19, 3, 1, brass);
                    break;
                case "reinforced":
                    foreach ((int x, int y) in ranged ? new[] { (5, 12), (17, 7) } : new[] { (7, 15), (14, 8) })
                    {
                        icon.Line(x - 1, y - 1, x + 2, y + 2, outline, 3);
                        icon.Line(x - 1, y - 1, x + 2, y + 2, steel);
                        icon.Set(x + 1, y, StreetPalette.Hex(0x40424a));
                    }

                    break;
                case "sharpened" when !ranged:
                    icon.Line(14, 10, 20, 4, StreetPalette.Hex(0xf4f8ff));
                    icon.Line(15, 11, 20, 6, StreetPalette.Hex(0x6a707c));
                    break;
                case "weighted" when !ranged:
                    icon.Ellipse(14, 3, 6, 6, outline);
                    icon.Ellipse(15, 4, 4, 4, StreetPalette.Hex(0x4a4c56));
                    icon.Set(16, 5, steel);
                    break;
                case "spiked" when !ranged:
                    foreach ((int x, int y) in new[] { (3, 16), (6, 19), (5, 14), (8, 17) })
                    {
                        icon.Rect(x, y, 2, 2, outline);
                        icon.Set(x, y, steel);
                    }

                    break;
                default:
                    break;
            }
        }

        return icon;
    }
}
