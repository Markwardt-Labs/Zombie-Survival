namespace Markwardt.ZombieSurvival;

/// <summary>Outlined 16x16 interface icons.</summary>
public static class UiIcons
{
    /// <summary>Paints a named icon: heart, stamina, skull, arrow, key, plank, door, scream, manor, crosshair or hand; unknown names give a dot.</summary>
    public static PixelCanvas Icon(string name)
    {
        PixelCanvas c = new(16, 16);
        switch (name)
        {
            case "heart":
                Draw(c, ["..###..###..", ".####.#####.", "############", "############", "############", ".##########.", "..########..", "...######...", "....####....", ".....##....."], new() { ['#'] = StreetPalette.Hex(0xc83a3a) }, true);
                break;
            case "stamina":
                Draw(c, ["......###..", ".....####..", "....####...", "...####....", "..#########", "..########.", "......###..", ".....###...", "....###....", "....##.....", "...#......."], new() { ['#'] = StreetPalette.Hex(0xe0c43a) }, true);
                break;
            case "skull":
                Draw(c, ["..########..", ".##########.", "############", "##eee##eee##", "##eee##eee##", "##eee##eee##", ".####nn####.", "..########..", "...#.##.#...", "...#.##.#..."], new() { ['#'] = StreetPalette.Hex(0xd8d0b8), ['e'] = StreetPalette.Hex(0x1c1620), ['n'] = StreetPalette.Hex(0x3a3238) }, true);
                break;
            case "arrow":
                Draw(c, [".......#.....", ".......##....", ".......###...", "###########..", "##############", "###########..", ".......###...", ".......##....", ".......#....."], new() { ['#'] = StreetPalette.Hex(0xe8e0c8) }, true);
                break;
            case "key":
                Draw(c, ["..###.........", ".#####........", "##...#########", "##...#########", ".#####...#.#..", "..###....#.#.."], new() { ['#'] = StreetPalette.Hex(0xe0b848) }, true);
                break;
            case "plank":
                Plank(c);
                break;
            case "door":
                Door(c);
                break;
            case "scream":
                Draw(c, ["..#######...", ".#########..", "##########.#", "##ee####ee..", "##ee####ee.#", "###########.", "###mmmmmm##.", "###mmmmmm#.#", ".##mmmmmm#..", "..########..", "...######..."], new() { ['#'] = StreetPalette.Hex(0xd8c090), ['e'] = StreetPalette.Hex(0x1c1620), ['m'] = StreetPalette.Hex(0x3a1418) }, true);
                break;
            case "manor":
                Draw(c, ["......##...#..", ".....####..#..", "....######.##.", "...########.#.", "..###########.", ".#############", ".##w##w##w###.", ".#############", ".##w#dd#w#w##.", ".####dd#######"], new() { ['#'] = StreetPalette.Hex(0x6a5e7a), ['w'] = StreetPalette.Hex(0xffd978), ['d'] = StreetPalette.Hex(0x3a2a22) }, true);
                break;
            case "crosshair":
                Crosshair(c);
                break;
            case "hand":
                Draw(c, ["...#.#.#....", "..###.###.#.", "..###.###.##", "..###.######", "..##########", "#.##########", "##.#########", ".############", "..###########", "...##########", "....########."], new() { ['#'] = StreetPalette.Hex(0xd8b890) }, true);
                break;
            default:
                c.Rect(6, 6, 4, 4, StreetPalette.Hex(0xe0d8c0));
                c.Outline(StreetPalette.Outline);
                break;
        }

        return c;
    }

    private static void Draw(PixelCanvas c, string[] rows, Dictionary<char, Color> palette, bool shade)
    {
        int width = rows.Max(r => r.Length);
        int ox = (16 - width) / 2;
        int oy = (16 - rows.Length) / 2;
        PixelCanvas body = new(16, 16);
        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].Length; x++)
            {
                if (palette.TryGetValue(rows[y][x], out Color color))
                {
                    body.Put(ox + x, oy + y, color);
                }
            }
        }

        if (shade)
        {
            StreetPaint.EdgeShade(body, 0.28f, 0.3f);
        }

        c.Blit(body, 0, 0);
        foreach (KeyValuePair<char, Color> pair in palette)
        {
            if (pair.Key != '#')
            {
                for (int y = 0; y < rows.Length; y++)
                {
                    for (int x = 0; x < rows[y].Length; x++)
                    {
                        if (rows[y][x] == pair.Key)
                        {
                            c.Put(ox + x, oy + y, pair.Value);
                        }
                    }
                }
            }
        }

        c.Outline(StreetPalette.Outline);
    }

    private static void Plank(PixelCanvas c)
    {
        StreetPaint.Stroke(c, 2, 12, 13, 4, 4, StreetPalette.Wood);
        c.Set(4, 10, StreetPalette.Wood.Dark);
        c.Set(8, 7, StreetPalette.Wood.Dark);
        c.Set(10, 8, StreetPalette.Wood.Deep);
        c.Set(4, 12, StreetPalette.Steel.Glint);
        c.Set(12, 5, StreetPalette.Steel.Glint);
        c.Outline(StreetPalette.Outline);
    }

    private static void Door(PixelCanvas c)
    {
        StreetPaint.Slab(c, 3, 1, 10, 14, StreetPalette.Wood);
        c.Rect(5, 3, 6, 4, StreetPalette.Wood.Dark);
        c.Rect(5, 9, 6, 4, StreetPalette.Wood.Dark);
        c.Rect(5, 3, 6, 1, StreetPalette.Wood.Deep);
        c.Rect(5, 9, 6, 1, StreetPalette.Wood.Deep);
        c.Rect(10, 8, 2, 2, Color.FromHtml("e0b858"));
        c.Outline(StreetPalette.Outline);
    }

    private static void Crosshair(PixelCanvas c)
    {
        Color ring = StreetPalette.Hex(0xe8e0c8);
        c.Ellipse(3, 3, 10, 10, ring);
        c.Ellipse(5, 5, 6, 6, new Color(0, 0, 0, 0));
        c.Rect(7, 0, 2, 4, ring);
        c.Rect(7, 12, 2, 4, ring);
        c.Rect(0, 7, 4, 2, ring);
        c.Rect(12, 7, 4, 2, ring);
        for (int y = 5; y < 11; y++)
        {
            for (int x = 5; x < 11; x++)
            {
                float dx = x - 7.5f;
                float dy = y - 7.5f;
                if ((dx * dx) + (dy * dy) < 9f)
                {
                    c.Put(x, y, new Color(0, 0, 0, 0));
                }
            }
        }

        c.Rect(7, 7, 2, 2, StreetPalette.RedLight);
        c.Outline(StreetPalette.Outline);
    }
}
