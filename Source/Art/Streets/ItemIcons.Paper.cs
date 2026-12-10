namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the found notes and the lost keepsake; returns false for ids it does not know.
    private static bool PaperItem(PixelCanvas c, string itemId)
    {
        if (NoteCatalog.IsNote(itemId))
        {
            NotePaper(c, NoteForms.Of(NoteCatalog.Get(NoteCatalog.IndexOf(itemId))));
            return true;
        }

        if (itemId == ItemCatalogNotes.Keepsake)
        {
            Keepsake(c);
            return true;
        }

        return false;
    }

    /// <summary>Paints the icon of a note written on a form.</summary>
    public static PixelCanvas NoteIcon(NoteForm form)
    {
        PixelCanvas c = new(24, 24);
        NotePaper(c, form);
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static void NotePaper(PixelCanvas c, NoteForm form)
    {
        Color ink = StreetPalette.Hex(0x3a3a4a);
        Color red = StreetPalette.RedLight;
        switch (form)
        {
            case NoteForm.Map:
                MapSheet(c, ink);
                break;
            case NoteForm.Letter:
                {
                    StreetRamp envelope = StreetRamp.Hex(0xd9c9a4);
                    c.Rect(2, 6, 20, 13, envelope.Mid);
                    c.Rect(2, 18, 20, 1, envelope.Dark);
                    c.Line(2, 6, 11, 13, envelope.Dark);
                    c.Line(21, 6, 12, 13, envelope.Dark);
                    c.Line(2, 18, 8, 12, envelope.Light);
                    c.Line(21, 18, 15, 12, envelope.Light);
                    c.Ellipse(9, 11, 6, 5, StreetPalette.Hex(0xa8322c));
                    c.Set(11, 12, StreetPalette.Hex(0xe07a68));
                    break;
                }

            case NoteForm.Book:
                {
                    StreetRamp cover = StreetRamp.Hex(0x6a4630);
                    c.Rect(4, 3, 15, 19, cover.Mid);
                    c.Rect(4, 3, 3, 19, cover.Dark);
                    c.Rect(19, 5, 2, 16, StreetPalette.Hex(0xe4dcc4));
                    c.Rect(8, 6, 9, 5, StreetPalette.Hex(0xd8c898));
                    c.Rect(9, 8, 7, 1, ink);
                    c.Rect(15, 3, 2, 19, StreetPalette.Hex(0x2c2420));
                    c.Rect(11, 21, 2, 2, red);
                    break;
                }

            case NoteForm.Receipt:
                {
                    Color paper = StreetPalette.Hex(0xf0ece0);
                    c.Rect(7, 2, 10, 19, paper);
                    for (int x = 7; x < 17; x += 2)
                    {
                        c.Set(x, 21, paper);
                    }

                    c.Rect(9, 4, 6, 1, ink);
                    for (int y = 7; y < 15; y += 2)
                    {
                        c.Rect(8, y, 5, 1, StreetPalette.Hex(0x8a8a98));
                        c.Rect(14, y, 2, 1, StreetPalette.Hex(0x8a8a98));
                    }

                    c.Rect(8, 16, 8, 1, ink);
                    c.Rect(13, 18, 3, 1, ink);
                    break;
                }

            case NoteForm.Card:
                {
                    Color card = StreetPalette.Hex(0xf2ead2);
                    c.Rect(2, 5, 20, 15, card);
                    c.Rect(2, 8, 20, 1, red);
                    for (int y = 11; y < 19; y += 3)
                    {
                        c.Rect(3, y, 18, 1, StreetPalette.Hex(0x8ab0d0));
                    }

                    c.Rect(4, 6, 9, 1, ink);
                    c.Rect(4, 10, 12, 1, ink);
                    c.Rect(4, 13, 8, 1, ink);
                    break;
                }

            case NoteForm.Tag:
                {
                    StreetRamp tag = StreetRamp.Hex(0xc9a870);
                    c.Polygon([new(8, 8), new(12, 5), new(21, 14), new(15, 21), new(6, 12)], tag.Mid);
                    c.Line(6, 12, 15, 21, tag.Dark);
                    c.Line(12, 5, 21, 14, tag.Light);
                    c.Ellipse(8, 8, 4, 4, tag.Dark);
                    c.Line(9, 9, 5, 5, StreetPalette.Hex(0xe8e0c8));
                    c.Line(5, 5, 2, 7, StreetPalette.Hex(0xe8e0c8));
                    c.Line(11, 13, 15, 17, ink);
                    c.Line(14, 11, 17, 14, ink);
                    break;
                }

            case NoteForm.Poster:
                {
                    Color paper = StreetPalette.Hex(0xe8d27a);
                    c.Rect(4, 2, 16, 20, paper);
                    c.Rect(4, 21, 16, 1, paper.Darkened(0.2f));
                    c.Rect(6, 5, 12, 3, ink);
                    c.Rect(7, 6, 10, 1, paper);
                    c.Rect(9, 10, 6, 5, StreetPalette.Hex(0x7a6a50));
                    c.Rect(7, 17, 10, 1, ink);
                    c.Rect(8, 19, 7, 1, ink);
                    c.Rect(11, 2, 2, 2, red);
                    break;
                }

            case NoteForm.Clipboard:
                {
                    c.Rect(4, 3, 16, 20, StreetPalette.Hex(0x8a5c34));
                    c.Rect(6, 5, 12, 16, StreetPalette.Hex(0xeee8d8));
                    c.Rect(9, 2, 6, 4, StreetPalette.Hex(0x9a9aa8));
                    c.Rect(10, 3, 4, 1, StreetPalette.Hex(0xd0d0da));
                    for (int i = 0; i < 4; i++)
                    {
                        int y = 9 + (i * 3);
                        c.Rect(7, y - 1, 2, 2, ink);
                        c.Rect(11, y, 6 - (i % 2), 1, ink);
                    }

                    c.Set(7, 8, StreetPalette.Hex(0xeee8d8));
                    break;
                }

            case NoteForm.Drawing:
                {
                    c.Rect(2, 4, 20, 17, StreetPalette.Hex(0xf4f0e4));
                    c.Ellipse(16, 5, 5, 5, StreetPalette.Hex(0xf0b428));
                    c.Line(4, 13, 8, 9, red);
                    c.Line(8, 9, 12, 13, red);
                    c.Frame(5, 13, 7, 6, StreetPalette.Hex(0x3a6ac0));
                    c.Rect(15, 13, 1, 4, ink);
                    c.Ellipse(14, 10, 3, 3, ink);
                    c.Line(15, 16, 14, 18, ink);
                    c.Line(15, 16, 17, 18, ink);
                    c.Rect(3, 19, 18, 1, StreetPalette.Hex(0x4a9a48));
                    break;
                }

            case NoteForm.Advice:
                {
                    Color paper = StreetPalette.Hex(0xf2dc6a);
                    c.Polygon([new(4, 4), new(20, 3), new(21, 17), new(16, 21), new(4, 20)], paper);
                    c.Polygon([new(21, 17), new(16, 21), new(16, 17)], paper.Darkened(0.2f));
                    c.Rect(11, 6, 2, 8, StreetPalette.Hex(0xa8322c));
                    c.Rect(11, 16, 2, 2, StreetPalette.Hex(0xa8322c));
                    c.Rect(6, 8, 3, 1, ink);
                    c.Rect(15, 8, 3, 1, ink);
                    c.Rect(6, 11, 3, 1, ink);
                    c.Rect(15, 11, 3, 1, ink);
                    break;
                }

            default:
                TornPage(c, ink);
                break;
        }
    }

    private static void TornPage(PixelCanvas c, Color ink)
    {
        StreetRamp paper = StreetRamp.Hex(0xe4dcc4);
        c.Polygon([new(5, 3), new(16, 2), new(19, 6), new(19, 21), new(15, 19), new(12, 22), new(8, 20), new(4, 21)], paper.Mid);
        c.Rect(18, 7, 1, 13, paper.Dark);
        c.Rect(6, 4, 1, 15, paper.Light);
        c.Polygon([new(16, 2), new(19, 6), new(16, 6)], paper.Dark);
        for (int row = 0; row < 5; row++)
        {
            c.Rect(7, 8 + (row * 2), row == 4 ? 5 : 10 - (row % 2), 1, ink);
        }

        c.Rect(7, 5, 6, 1, ink);
    }

    private static void MapSheet(PixelCanvas c, Color ink)
    {
        StreetRamp paper = StreetRamp.Hex(0xd8c898);
        c.Polygon([new(5, 3), new(16, 2), new(19, 6), new(19, 21), new(6, 22), new(4, 20)], paper.Mid);
        c.Rect(5, 20, 14, 1, paper.Dark);
        c.Rect(18, 7, 1, 14, paper.Dark);
        c.Rect(6, 4, 1, 15, paper.Light);
        c.Polygon([new(16, 2), new(19, 6), new(16, 6)], paper.Dark);
        c.Set(16, 3, paper.Glint);
        c.Line(7, 17, 11, 14, StreetPalette.Hex(0x4a7aa8));
        c.Line(11, 14, 14, 15, StreetPalette.Hex(0x4a7aa8));
        c.Line(14, 15, 17, 11, StreetPalette.Hex(0x4a7aa8));
        c.Line(8, 8, 12, 12, StreetPalette.RedLight);
        c.Line(12, 8, 8, 12, StreetPalette.RedLight);
        c.Rect(7, 6, 7, 1, ink);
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
