namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the found notes and the lost keepsake; returns false for ids it does not know.
    private static bool PaperItem(PixelCanvas c, string itemId)
    {
        if (NoteCatalog.IsNote(itemId))
        {
            Note(c, NoteCatalog.Get(NoteCatalog.IndexOf(itemId)).Kind);
            return true;
        }

        if (itemId == ItemCatalogNotes.Keepsake)
        {
            Keepsake(c);
            return true;
        }

        return false;
    }

    private static void Note(PixelCanvas c, NoteKind kind)
    {
        StreetRamp paper = StreetRamp.Hex(kind == NoteKind.Map ? 0xd8c898 : 0xe4dcc4);
        Color ink = StreetPalette.Hex(0x3a3a4a);
        c.Polygon([new(5, 3), new(16, 2), new(19, 6), new(19, 21), new(6, 22), new(4, 20)], paper.Mid);
        c.Rect(5, 20, 14, 1, paper.Dark);
        c.Rect(18, 7, 1, 14, paper.Dark);
        c.Rect(6, 4, 1, 15, paper.Light);
        c.Polygon([new(16, 2), new(19, 6), new(16, 6)], paper.Dark);
        c.Set(16, 3, paper.Glint);
        if (kind == NoteKind.Map)
        {
            c.Line(7, 17, 11, 14, StreetPalette.Hex(0x4a7aa8));
            c.Line(11, 14, 14, 15, StreetPalette.Hex(0x4a7aa8));
            c.Line(14, 15, 17, 11, StreetPalette.Hex(0x4a7aa8));
            c.Line(8, 8, 12, 12, StreetPalette.RedLight);
            c.Line(12, 8, 8, 12, StreetPalette.RedLight);
            c.Rect(7, 6, 7, 1, ink);
            return;
        }

        for (int row = 0; row < 5; row++)
        {
            c.Rect(7, 8 + (row * 2), row == 4 ? 5 : 10 - (row % 2), 1, ink);
        }

        c.Rect(7, 5, 6, 1, ink);
    }

    private static void Keepsake(PixelCanvas c)
    {
        StreetRamp gold = StreetRamp.Hex(0xc9a24a);
        c.Line(8, 2, 11, 9, gold.Dark);
        c.Line(15, 2, 12, 9, gold.Dark);
        c.Ellipse(6, 9, 12, 13, gold.Dark);
        c.Ellipse(7, 10, 10, 11, gold.Mid);
        c.Ellipse(9, 12, 6, 7, StreetPalette.Hex(0x5a2a30));
        c.Ellipse(10, 13, 4, 5, StreetPalette.Hex(0x8a4a50));
        c.Set(9, 11, gold.Glint);
        c.Set(10, 11, gold.Glint);
        c.Set(12, 15, StreetPalette.Hex(0xe8c8c0));
    }
}
