namespace Markwardt.ZombieSurvival;

public static partial class SocialArt
{
    private static readonly Dictionary<string, (string Shape, int Accent)> homeEmblems = new()
    {
        ["kitchen"] = ("pot", 0),
        ["cookhouse"] = ("pot", 1),
        ["teahouse"] = ("pot", 2),
        ["seeds"] = ("leaf", 0),
        ["greengrocer"] = ("leaf", 1),
        ["bitterleaf"] = ("leaf", 2),
        ["round"] = ("bottle", 0),
        ["cidery"] = ("bottle", 1),
        ["apothecary"] = ("bottle", 2),
        ["arms"] = ("hammer", 0),
        ["armorer"] = ("hammer", 1),
        ["tinsmith"] = ("hammer", 2),
        ["locksmith"] = ("key", 0),
        ["backroom"] = ("key", 1),
        ["post"] = ("key", 2),
        ["reading"] = ("book", 0),
        ["charts"] = ("book", 1),
        ["hollow"] = ("book", 2),
        ["farrier"] = ("shoe", 0),
        ["rider"] = ("shoe", 1),
        ["fletcher"] = ("shoe", 2),
        ["chandlery"] = ("fish", 0),
        ["netloft"] = ("fish", 1),
        ["ferry"] = ("fish", 2),
        ["sanctuary"] = ("bell", 0),
        ["lamps"] = ("bell", 1),
        ["hall"] = ("bell", 2),
        ["seams"] = ("spool", 0),
        ["weaver"] = ("spool", 1),
        ["salvage"] = ("gear", 0),
        ["mill"] = ("gear", 1),
        ["sparks"] = ("gear", 2),
        ["paws"] = ("paw", 0),
        ["healer"] = ("paw", 1),
        ["clinic"] = ("paw", 2),
        ["butcher"] = ("cleaver", 0),
        ["smokehouse"] = ("cleaver", 1),
        ["cutlery"] = ("cleaver", 2),
        ["cobbler"] = ("boot", 0),
        ["surplus"] = ("boot", 1),
        ["outfitter"] = ("boot", 2),
        ["apiary"] = ("hive", 0),
    };

    private static readonly Dictionary<string, string[]> emblemShapes = new()
    {
        ["pot"] = ["..........", ".#......#.", "..######..", ".########.", "##########", "##########", ".########.", "..######..", "..........", ".........."],
        ["leaf"] = ["........##", "......####", "....######", "..########", ".#########", ".########.", "#.######..", "#..####...", "#..##.....", ".........."],
        ["bottle"] = ["....##....", "....##....", "....##....", "...####...", "..######..", "..######..", "..######..", "..######..", "..######..", "...####..."],
        ["hammer"] = ["..######..", "..######..", "..######..", "....##....", "....##....", "....##....", "....##....", "....##....", "....##....", "....##...."],
        ["key"] = ["..####....", ".##..##...", ".##..##...", "..####....", "...##.....", "...##.....", "...###....", "...##.....", "...###....", ".........."],
        ["book"] = ["..........", ".########.", ".#.####.#.", ".#.####.#.", ".#......#.", ".#.####.#.", ".#.####.#.", ".########.", "..........", ".........."],
        ["shoe"] = ["..######..", ".##....##.", ".#......#.", ".#......#.", ".#......#.", ".##....##.", ".###..###.", ".###..###.", "..........", ".........."],
        ["fish"] = ["..........", "...####...", ".########.", "##########", "##.#######", ".########.", "...####...", "..#....#..", "..........", ".........."],
        ["bell"] = ["....##....", "...####...", "..######..", "..######..", ".########.", ".########.", "##########", "##########", "....##....", ".........."],
        ["spool"] = ["..######..", "..######..", "...####...", "...####...", "...####...", "...####...", "...####...", "..######..", "..######..", ".........."],
        ["gear"] = ["...#..#...", ".########.", "..######..", "###.##.###", "###.##.###", "..######..", ".########.", "...#..#...", "..........", ".........."],
        ["paw"] = ["..#....#..", ".##....##.", "..........", "#..####..#", "#.######.#", "..######..", ".########.", ".###..###.", "..........", ".........."],
        ["cleaver"] = ["..........", ".########.", ".########.", ".########.", ".########.", ".#######..", "......##..", "......##..", "......##..", "......##.."],
        ["boot"] = ["..###.....", "..###.....", "..###.....", "..###.....", "..#####...", "..#######.", ".#########", ".#########", "..........", ".........."],
        ["hive"] = ["...####...", "..######..", ".########.", "##########", ".########.", "##########", ".########.", "##########", "..........", ".........."],
    };

    private static readonly StreetRamp[] emblemAccents = [StreetRamp.Hex(0xb02a28), StreetRamp.Hex(0x2f7f86), StreetRamp.Hex(0xd8a83a)];

    /// <summary>Returns the key of the emblem a lived-in place hangs beside its door: a small board with the shape of its trade (a pot, a key, a fish, a bell) in one of three paint colors. Every place has its own pairing of shape and color. No letters.</summary>
    public static string HomeEmblem(string placeKey)
        => $"hemblem:{(homeEmblems.TryGetValue(placeKey, out (string Shape, int Accent) emblem) ? $"{emblem.Shape}:{emblem.Accent}" : "pot:0")}";

    /// <summary>Returns the shape and paint color of the emblem of a place, or null when the place has none.</summary>
    public static (string Shape, int Accent)? HomeEmblemOf(string placeKey)
        => homeEmblems.TryGetValue(placeKey, out (string Shape, int Accent) emblem) ? emblem : null;

    private static PixelCanvas PaintHomeEmblem(string shape, int accent)
    {
        PixelCanvas c = new(14, 18);
        StreetRamp wood = StreetPalette.Wood;
        c.Rect(3, 0, 1, 4, StreetPalette.Iron.Mid);
        c.Rect(10, 0, 1, 4, StreetPalette.Iron.Mid);
        c.Rect(0, 4, 14, 14, wood.Dark);
        c.Rect(1, 5, 12, 12, wood.Mid);
        c.Rect(1, 5, 12, 1, wood.Light);
        string[] rows = emblemShapes.GetValueOrDefault(shape) ?? emblemShapes["pot"];
        StreetRamp paint = emblemAccents[Math.Clamp(accent, 0, emblemAccents.Length - 1)];
        for (int y = 0; y < 10; y++)
        {
            for (int x = 0; x < 10; x++)
            {
                if (x < rows[y].Length && rows[y][x] == '#')
                {
                    c.Set(2 + x, 6 + y, y < 3 ? paint.Light : paint.Mid);
                }
            }
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }
}
