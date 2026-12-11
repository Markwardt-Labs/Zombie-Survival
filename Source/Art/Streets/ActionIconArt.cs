namespace Markwardt.ZombieSurvival;

/// <summary>Paints the 12 by 12 icons of the action marker: a 10 by 10 picture with a dark outline. Every icon is a verb, never the object it is done to: tan doors and planks, green for taking, blue for talk and trade, red for danger.</summary>
public static class ActionIconArt
{
    /// <summary>The width and height of every icon in pixels.</summary>
    public static readonly int Size = 12;

    private static readonly Dictionary<char, Color> palette = new()
    {
        ['w'] = StreetPalette.Hex(0xf0e8d0),
        ['y'] = StreetPalette.Hex(0xe8b84a),
        ['r'] = StreetPalette.Hex(0xd04a3a),
        ['g'] = StreetPalette.Hex(0xb4bcc4),
        ['s'] = StreetPalette.Hex(0x747c88),
        ['b'] = StreetPalette.Hex(0xa8703c),
        ['d'] = StreetPalette.Hex(0x6a4224),
        ['n'] = StreetPalette.Hex(0x62b04e),
        ['u'] = StreetPalette.Hex(0x5a96e0),
        ['o'] = StreetPalette.Hex(0xf08a2a),
        ['k'] = StreetPalette.Hex(0x2a2230),
        ['c'] = StreetPalette.Hex(0xe0b890),
    };

    private static readonly Dictionary<ActionIcon, string[]> pictures = new()
    {
        [ActionIcon.None] = ["..........", "..........", "..........", "..........", "....ww....", "....ww....", "..........", "..........", "..........", ".........."],
        [ActionIcon.Open] = [".dddddddd.", ".dkkkkkkd.", ".dbkkkkkd.", ".dbbkkkkd.", ".dbbbkkkd.", ".dbbbykkd.", ".dbbbkkkd.", ".dbbkkkkd.", ".dbkkkkkd.", ".dddddddd."],
        [ActionIcon.Close] = [".dddddddd.", ".dbbbbbbd.", ".dbddbddd.", ".dbddbddd.", ".dbbbbbbd.", ".dbbbbbyd.", ".dbbbbbbd.", ".dbddbddd.", ".dbddbddd.", ".dddddddd."],
        [ActionIcon.Travel] = [".dddddd...", ".dkkkkd...", ".dkkkkdw..", ".dkkkkdww.", "wwwwwwwwww", "wwwwwwwwww", ".dkkkkdww.", ".dkkkkdw..", ".dkkkkd...", ".dddddd..."],
        [ActionIcon.TravelUp] = [".bbbbbbbb.", ".bkkwwkkb.", ".bkwwwwkb.", ".bwwwwwwb.", ".bkkwwkkb.", ".bkkwwkkb.", ".bkkwwkkb.", ".bkkwwkkb.", ".bkkwwkkb.", ".bbbbbbbb."],
        [ActionIcon.TravelDown] = [".bbbbbbbb.", ".bkkwwkkb.", ".bkkwwkkb.", ".bkkwwkkb.", ".bkkwwkkb.", ".bkkwwkkb.", ".bwwwwwwb.", ".bkwwwwkb.", ".bkkwwkkb.", ".bbbbbbbb."],
        [ActionIcon.Search] = ["..gggg....", ".gwwuug...", "gwuuuuug..", "guuuuuug..", "guuuuuug..", ".guuuug...", "..gggg.d..", ".......dd.", "........dd", "........dd"],
        [ActionIcon.Hide] = ["...kkkk...", "..kkkkkk..", "..cwkkwc..", "..cccccc..", "dddddddddd", "dbbdbbdbbd", "dbbdbbdbbd", "dbbdbbdbbd", "dbbdbbdbbd", "dddddddddd"],
        [ActionIcon.Take] = ["....nn....", "....nn....", "....nn....", "..nnnnnn..", "...nnnn...", "....nn....", "dkkkkkkkkd", "dbbbbbbbbd", "dbbbbbbbbd", "dddddddddd"],
        [ActionIcon.Talk] = [".uuuuuuuu.", "uuuuuuuuuu", "uwuuwuuwuu", "uuuuuuuuuu", "uuuuuuuuuu", ".uuuuuuuu.", "..uuuu....", "..uu......", "..u.......", ".........."],
        [ActionIcon.Recruit] = [".......n..", ".......n..", ".....nnnnn", ".uuuuu.n..", "uuuuuuuu..", "uwuwuwuu..", "uuuuuuuu..", ".uuuuuu...", "..uuu.....", "..u......."],
        [ActionIcon.Trade] = ["......y...", "......yy..", "yyyyyyyyy.", "......yy..", "......y...", "...u......", "..uu......", ".uuuuuuuuu", "..uu......", "...u......"],
        [ActionIcon.Use] = ["..cccccc..", "..cccccc..", "...cccc...", "....cc....", "....cc....", "..rrrrrr..", ".rrrrrrrr.", "gggggggggg", "ssssssssss", ".........."],
        [ActionIcon.Rest] = ["dd........", "dd........", "ddwww.....", "ddwwuuuuuu", "dduuuuuuuu", "dbbbbbbbbb", "dbbbbbbbbd", "dd......dd", "dd......dd", ".........."],
        [ActionIcon.Craft] = ["..gggggg..", ".gggggggs.", ".gggggggs.", "..ssssss..", "....bb....", "....bb....", "....bb....", "....bb....", "....bb....", "....dd...."],
        [ActionIcon.Repair] = [".gggggg...", "gggggggs..", "gggggggs..", ".ssssss...", "..bb......", "..bb...n..", "..bb..nnn.", "..bb...n..", "..bb......", "..dd......"],
        [ActionIcon.Barricade] = ["dddddddddd", "bsbbbbbbsb", "bbbbbbbbbb", "dddddddddd", "bsbbbbbbsb", "bbbbbbbbbb", "dddddddddd", "bsbbbbbbsb", "bbbbbbbbbb", "dddddddddd"],
        [ActionIcon.Unbarricade] = [".......ggs", ".....gggs.", "...ggggs..", ".ggggs....", "gggs......", "..........", "dddddddddd", "bsbbbbbbsb", "bbbbbbbbbb", "dddddddddd"],
        [ActionIcon.Brace] = ["...bbbbbbd", "...bbbbbbd", "...bddbbbd", "w..bbbbbbd", "wwwwbbbbbd", "wwwwbbbbbd", "w..bbbbbbd", "...bddbbbd", "...bbbbbbd", "...bbbbbbd"],
        [ActionIcon.Lock] = ["...gggg...", "..gg..gg..", "..g....g..", "..g....g..", ".rrrrrrrr.", ".rrrrrrrr.", ".rrrkkrrr.", ".rrrkkrrr.", ".rrrrrrrr.", ".rrrrrrrr."],
        [ActionIcon.Unlock] = ["....gggg..", "...gg..gg.", "...g....g.", "...g......", ".nnnnnnnn.", ".nnnnnnnn.", ".nnnkknnn.", ".nnnkknnn.", ".nnnnnnnn.", ".nnnnnnnn."],
        [ActionIcon.Smash] = ["..o....o..", ".o..o....o", "gggggkgggg", "gggggkkggg", "ggggkkgggg", "gggkkggggg", "ggggkkgggg", "gggggkkggg", "ggggggkggg", "ssssssssss"],
        [ActionIcon.Fire] = [".....o....", "....oo....", "...ooo.o..", "..oooooo..", "..ooyyoo..", ".oooyyooo.", ".ooyyyyoo.", ".ooyyyyoo.", "..oyyyyo..", "...oooo..."],
        [ActionIcon.Eat] = ["g.g.g..ww.", "g.g.g..ww.", "g.g.g..ww.", "ggggg..ww.", ".ggg...ww.", "..g....ww.", "..g....gg.", "..g....gg.", "..g....gg.", "..g....gg."],
        [ActionIcon.Heal] = [".wwwwwwww.", "wwwwrrwwww", "wwwwrrwwww", "wwwwrrwwww", "wrrrrrrrrw", "wrrrrrrrrw", "wwwwrrwwww", "wwwwrrwwww", "wwwwrrwwww", ".wwwwwwww."],
        [ActionIcon.Pet] = ["..........", "..........", "ww......ww", "wwwwwwwwww", "wwwwwwwwww", "ww......ww", "..........", "..........", "..........", ".........."],
        [ActionIcon.Read] = [".wwwwwwgg.", ".wkkkkkkw.", ".wwwwwwww.", ".wkkkkkkw.", ".wwwwwwww.", ".wkkkkkkw.", ".wwwwwwww.", ".wkkkkw...", ".wwwwwww..", ".wwwwwww.."],
        [ActionIcon.Drink] = ["....uu....", "....uu....", "...uuuu...", "...uuuu...", "..uuuuuu..", ".uwuuuuuu.", ".uwuuuuuu.", ".uuwuuuuu.", "..uuuuuu..", "...uuuu..."],
        [ActionIcon.Fill] = ["....bb....", "....gg....", "....gg....", "...gkkg...", "..gkkkkg..", "..gkkkkg..", "..guuuug..", "..guwuug..", "..guuuug..", "..gggggg.."],
    };

    /// <summary>Paints an icon. A blocked icon is dimmed and has a crossed circle in its corner; <see cref="ActionIcon.Blocked"/> itself is a large crossed circle either way.</summary>
    public static PixelCanvas Paint(ActionIcon icon, bool blocked)
    {
        PixelCanvas canvas = new(Size, Size);
        if (icon == ActionIcon.Blocked)
        {
            DrawBlockedMark(canvas, 1, 1, 10);
            canvas.Outline(StreetPalette.Outline);
            return canvas;
        }

        string[] rows = pictures[icon];
        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].Length; x++)
            {
                if (palette.TryGetValue(rows[y][x], out Color color))
                {
                    canvas.Put(x + 1, y + 1, blocked ? Dimmed(color) : color);
                }
            }
        }

        canvas.Outline(StreetPalette.Outline);
        if (blocked)
        {
            DrawBlockedMark(canvas, 5, 5, 7);
        }

        return canvas;
    }

    /// <summary>Returns the icons that have a picture of their own.</summary>
    public static IEnumerable<ActionIcon> Painted
        => pictures.Keys.Append(ActionIcon.Blocked);

    private static Color Dimmed(Color color)
    {
        float grey = (color.R + color.G + color.B) / 3f;
        return new Color(Mathf.Lerp(color.R, grey, 0.5f) * 0.7f, Mathf.Lerp(color.G, grey, 0.5f) * 0.7f, Mathf.Lerp(color.B, grey, 0.5f) * 0.7f);
    }

    private static void DrawBlockedMark(PixelCanvas canvas, int x, int y, int size)
    {
        Color red = StreetPalette.Hex(0xe04a3a);
        Color back = StreetPalette.Outline;
        float center = (size - 1) / 2f;
        float radius = size / 2f;
        for (int py = 0; py < size; py++)
        {
            for (int px = 0; px < size; px++)
            {
                float dx = px - center;
                float dy = py - center;
                float distance = MathF.Sqrt((dx * dx) + (dy * dy));
                if (distance > radius - 0.2f)
                {
                    continue;
                }

                bool ring = distance >= radius - 1.3f;
                bool slash = Math.Abs(dx - dy) <= 0.8f && distance <= radius - 0.8f;
                canvas.Put(x + px, y + py, ring || slash ? red : back);
            }
        }
    }
}
