namespace Markwardt.ZombieSurvival;

/// <summary>Paints the 12 by 12 icons of the action marker: a 10 by 10 picture with a dark outline.</summary>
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
        [ActionIcon.Open] = ["dddddddddd", "dkkkkkkkbd", "dkkkkkkbbd", "dkkkkkkbbd", "dkkkkkkbyd", "dkkkkkkbbd", "dkkkkkkbbd", "dkkkkkkkbd", "dkkkkkkkkd", "dddddddddd"],
        [ActionIcon.Close] = ["..dddddd..", "..dbbbbd..", "..dbwwbd..", "..dbbbbd..", "..dbbbyd..", "..dbbbbd..", "..dbwwbd..", "..dbbbbd..", "..dbbbbd..", "..dddddd.."],
        [ActionIcon.Enter] = ["......dddd", "......dbbd", "...w..dbbd", "...ww.dbbd", "wwwwwwdbyd", "wwwwwwdbbd", "...ww.dbbd", "...w..dbbd", "......dbbd", "......dddd"],
        [ActionIcon.Leave] = ["dddd......", "dbbd......", "dbbd...w..", "dbbd...ww.", "dbydwwwwww", "dbbdwwwwww", "dbbd...ww.", "dbbd...w..", "dbbd......", "dddd......"],
        [ActionIcon.ClimbUp] = ["..w.....yy", ".www....bb", "wwwww.yybb", "..w...bbbb", "..w.yybbbb", "....bbbbbb", "..yybbbbbb", "..bbbbbbbb", "yybbbbbbbb", "bbbbbbbbbb"],
        [ActionIcon.ClimbDown] = ["yy.....w..", "bb.....w..", "bbyy.wwwww", "bbbb..www.", "bbbbyy.w..", "bbbbbb....", "bbbbbbyy..", "bbbbbbbb..", "bbbbbbbbyy", "bbbbbbbbbb"],
        [ActionIcon.Ladder] = [".gg....gg.", ".gggggggg.", ".gg....gg.", ".gg....gg.", ".gggggggg.", ".gg....gg.", ".gg....gg.", ".gggggggg.", ".gg....gg.", ".gg....gg."],
        [ActionIcon.Search] = ["..gggg....", ".gwwuug...", "gwuuuuug..", "guuuuuug..", "guuuuuug..", ".guuuug...", "..gggg.d..", ".......dd.", "........dd", "........dd"],
        [ActionIcon.PickUp] = ["....ww....", "...wwww...", "..wwwwww..", "....ww....", "....ww....", "dddddddddd", "dbbbbbbbbd", "dbbbbbbbbd", "dbbbyybbbd", "dddddddddd"],
        [ActionIcon.Talk] = [".wwwwwwww.", "wwwwwwwwww", "wwkwwkwwkw", "wwwwwwwwww", "wwwwwwwwww", ".wwwwwwww.", "..wwww....", "..ww......", "..w.......", ".........."],
        [ActionIcon.Recruit] = ["..cccc..n.", "..cccc..n.", "..cccc.nnn", "...cc...n.", ".uuuuuu...", "uuuuuuuu..", "uuuuuuuu..", "uuuuuuuu..", "uuuuuuuu..", "uuuuuuuu.."],
        [ActionIcon.Trade] = ["......y...", "......yy..", "yyyyyyyyy.", "......yy..", "......y...", "...w......", "..ww......", ".wwwwwwwww", "..ww......", "...w......"],
        [ActionIcon.Hide] = ["bbbbbbbbbb", "bkkkkkkkkb", "bkkwkkwkkb", "bkkwkkwkkb", "bkkkkkkkkb", "bkkkkkkkkb", "bkkkkkkkkb", "bkkkkkkkkb", "bkkkkkkkkb", "dddddddddd"],
        [ActionIcon.Craft] = ["....gg....", ".gg.gg.gg.", ".gggggggg.", "..gg..gg..", "gggg..gggg", "gggg..gggg", "..gg..gg..", ".gggggggg.", ".gg.gg.gg.", "....gg...."],
        [ActionIcon.Build] = ["wwwwwwwwww", "rrrrwrrrrr", "rrrrwrrrrr", "wwwwwwwwww", "rrwrrrrwrr", "rrwrrrrwrr", "wwwwwwwwww", "rrrrwrrrrr", "rrrrwrrrrr", "wwwwwwwwww"],
        [ActionIcon.Rest] = ["d.........", "d.........", "d.........", "d.....ww..", "dwwuuuuuuu", "dwwuuuuuuu", "dddddddddd", "d........d", "d........d", ".........."],
        [ActionIcon.Read] = [".........." , "wwwwddwwww", "wkkkddkkkw", "wwwwddwwww", "wkkkddkkkw", "wwwwddwwww", "wkkkddkkkw", "wwwwddwwww", "ssssddssss", ".........."],
        [ActionIcon.Smash] = ["....oo....", "o...oo...o", ".o.oooo.o.", "..oyyyyo..", "ooyyyyyyoo", "ooyyyyyyoo", "..oyyyyo..", ".o.oooo.o.", "o...oo...o", "....oo...."],
        [ActionIcon.Lock] = ["...gggg...", "..gg..gg..", "..g....g..", "..g....g..", ".yyyyyyyy.", ".yyyyyyyy.", ".yyykkyyy.", ".yyykkyyy.", ".yyyyyyyy.", ".yyyyyyyy."],
        [ActionIcon.Unlock] = ["....gggg..", "...gg..gg.", "...g....g.", "...g......", ".yyyyyyyy.", ".yyyyyyyy.", ".yyykkyyy.", ".yyykkyyy.", ".yyyyyyyy.", ".yyyyyyyy."],
        [ActionIcon.Barricade] = ["dddddddddd", "bsbbbbbbsb", "bbbbbbbbbb", "dddddddddd", "bsbbbbbbsb", "bbbbbbbbbb", "dddddddddd", "bsbbbbbbsb", "bbbbbbbbbb", "dddddddddd"],
        [ActionIcon.Unbarricade] = ["bbbb....gg", "bdbb...gg.", "......gg..", ".....gg...", "....gg....", "...gg.....", "..gg......", ".gg.......", "gg..g.....", "g....g...."],
        [ActionIcon.Brace] = ["...bbbbb.d", "...bddbb.d", "...bbbbb.d", ".w.bbbbb.d", "wwwbddbb.d", ".w.bbbbb.d", "...bbbbb.d", "...bddbb.d", "...bbbbb.d", "...bbbbb.d"],
        [ActionIcon.Repair] = [".ssssssss.", "sggggggggs", ".ssssssss.", "....bb....", "....bb....", "....bb....", "....bb....", "....bb....", "....bb....", "....dd...."],
        [ActionIcon.Fire] = [".....o....", "....oo....", "...ooo.o..", "..oooooo..", "..ooyyoo..", ".oooyyooo.", ".ooyyyyoo.", ".ooyyyyoo.", "..oyyyyo..", "...oooo..."],
        [ActionIcon.Pet] = ["...bb.bb..", "...bb.bb..", "bb......bb", "bb......bb", "...bbbb...", "..bbbbbb..", ".bbbbbbbb.", ".bbbbbbbb.", ".bbb..bbb.", "..bb..bb.."],
        [ActionIcon.Ride] = ["....dw....", "....dww...", "....dwww..", "....dwwww.", "....dwwwww", "....dwwww.", "....d.....", "bbbbbbbbbb", ".bbbbbbbb.", "..dddddd.."],
        [ActionIcon.Switch] = ["......rr..", "......rr..", "......g...", ".....g....", ".....g....", "....g.....", "....g.....", "..ssssss..", "sggggggggs", "ssssssssss"],
        [ActionIcon.Trap] = ["ssssssssss", "gggggggggg", "wgwgwgwgw.", ".w.w.w.w..", "..........", ".w.w.w.w..", "wgwgwgwgw.", "gggggggggg", "ssssssssss", ".........."],
        [ActionIcon.Forage] = [".nn....nn.", "nnnn..nnnn", ".nnnnnnnn.", "..nnnnnn..", "....dd....", "....dd....", "....dd....", "...dddd...", "..dddddd..", ".........."],
        [ActionIcon.Collect] = ["..gggggg..", ".g......g.", "ssssssssss", "guuuuuuuug", ".gggggggg.", ".gggggggg.", "..gggggg..", "..gggggg..", "..ssssss..", ".........."],
        [ActionIcon.Give] = ["...yy.yy..", "..y.yy.y..", "rrrryyrrrr", "rrrryyrrrr", ".rrryyrrr.", ".rrryyrrr.", ".rrryyrrr.", ".rrryyrrr.", ".rrryyrrr.", ".........."],
        [ActionIcon.Inspect] = ["..........", "..........", "..wwwwww..", ".wwwuuwww.", "wwwuukuwww", "wwwuukuwww", ".wwwuuwww.", "..wwwwww..", "..........", ".........."],
        [ActionIcon.Contract] = ["...gggg...", ".wwwwwwww.", ".wkkkkkkw.", ".wwwwwwww.", ".wkkkkkkw.", ".wwwwwwww.", ".wkkkkkkw.", ".wwwwwwww.", ".wkkkrrrw.", ".wwwwwwww."],
        [ActionIcon.Map] = ["..........", "yyyydyyyyy", "yuuydyyyyy", "yuuydyyryy", "yyyydyyyyy", "yyyydyyyyy", "yyyydyyyyy", "yyyydyyyyy", "..........", ".........."],
        [ActionIcon.Radio] = ["........g.", ".......g..", "......g...", "ssssssssss", "skkkksyyys", "skkkksyyys", "skkkkssrrs", "skkkkssrrs", "ssssssssss", "dd......dd"],
        [ActionIcon.Eat] = ["..........", "ssssssssss", "rrrrrrrrrr", "rwwwwwwwwr", "rwrrwrrwwr", "rwwwwwwwwr", "rrrrrrrrrr", "ssssssssss", "..........", ".........."],
        [ActionIcon.Fish] = ["..........", "..uuuu...u", ".uuuuuuuuu", "uwkuuuuuu.", ".uuuuuuuuu", "..uuuu...u", "..........", "..........", "..........", ".........."],
        [ActionIcon.Heal] = ["...rrrr...", "...rrrr...", "...rrrr...", "rrrrrrrrrr", "rrrrrrrrrr", "...rrrr...", "...rrrr...", "...rrrr...", "..........", ".........."],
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
