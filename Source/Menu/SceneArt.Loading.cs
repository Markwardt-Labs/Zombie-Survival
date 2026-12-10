namespace Markwardt.ZombieSurvival;

public static partial class SceneArt
{
    // A highway bridge that broke in the middle: cars left on both stubs, a pillar with painted signs, a van burnt out below and the city behind in the last light.
    private static SceneLife Overpass(PixelCanvas c, SeededRandom random)
    {
        Sky(c, Rgb(58, 52, 92), Rgb(232, 140, 96), 240);
        Glow(c, 320, 214, 130, Rgb(255, 190, 120), 0.7f);
        Disc(c, 320, 218, 20, Rgb(255, 214, 150));
        Clouds(c, random, 24, 130, Rgb(255, 170, 130).WithAlpha(0.3f), 6);
        Skyline(c, random, 246, 24, 96, Rgb(96, 70, 100), Rgb(255, 200, 130), 0.03f, 24, 52);
        Skyline(c, random, 262, 18, 60, Rgb(56, 42, 68), Rgb(255, 180, 100), 0.06f, 22, 48);
        Color ground = Rgb(34, 28, 40);
        Fill(c, 0, 262, 640, 98, ground);
        Speckle(c, random, 266, 94, ground.Lightened(0.1f), 600);
        Color concrete = Rgb(70, 62, 74);
        Color edge = Rgb(112, 98, 104);
        // The two stubs of the deck, with their broken ends and the rebar that hangs from them.
        c.Polygon([new Vector2I(0, 164), new Vector2I(236, 170), new Vector2I(250, 182), new Vector2I(228, 188), new Vector2I(240, 200), new Vector2I(0, 196)], concrete);
        c.Polygon([new Vector2I(640, 158), new Vector2I(420, 168), new Vector2I(404, 178), new Vector2I(424, 186), new Vector2I(410, 194), new Vector2I(640, 190)], concrete);
        c.Line(0, 164, 236, 170, edge, 2);
        c.Line(420, 168, 640, 158, edge, 2);
        for (int i = 0; i < 7; i++)
        {
            int x = 232 + random.Int(-6, 14);
            c.Line(x, 176 + (i * 3), x + random.Int(6, 22), 192 + random.Int(0, 22), Rgb(44, 30, 30));
            int y = 172 + (i * 3);
            c.Line(414 - random.Int(0, 12), y, 400 - random.Int(0, 18), y + random.Int(14, 34), Rgb(44, 30, 30));
        }

        foreach (int x in new[] { 70, 176, 470, 584 })
        {
            Fill(c, x, 192, 20, 80, concrete.Darkened(0.2f));
            Fill(c, x, 192, 4, 80, concrete.Darkened(0.05f));
            Fill(c, x - 6, 190, 32, 6, concrete);
        }

        // Rails and the cars left on the deck.
        Color iron = Rgb(40, 34, 46);
        for (int x = 4; x < 230; x += 18)
        {
            Fill(c, x, 154, 2, 12, iron);
        }

        for (int x = 436; x < 640; x += 18)
        {
            Fill(c, x, 150, 2, 14, iron);
        }

        Fill(c, 4, 154, 226, 2, iron);
        Fill(c, 436, 150, 204, 2, iron);
        Wreck(c, 40, 165, Rgb(120, 66, 52));
        Wreck(c, 126, 168, Rgb(64, 78, 96));
        Wreck(c, 452, 167, Rgb(96, 94, 60));
        Wreck(c, 540, 163, Rgb(80, 56, 80));
        // A car that went over the edge, nose down.
        c.Polygon([new Vector2I(276, 236), new Vector2I(300, 226), new Vector2I(326, 272), new Vector2I(304, 282)], Rgb(58, 66, 84));
        c.Polygon([new Vector2I(288, 238), new Vector2I(300, 233), new Vector2I(308, 248), new Vector2I(296, 254)], Rgb(110, 128, 150));
        Disc(c, 282, 252, 7, Rgb(14, 12, 18));
        Disc(c, 322, 252, 7, Rgb(14, 12, 18));
        // A fallen road sign and weeds along the bottom.
        c.Polygon([new Vector2I(360, 292), new Vector2I(446, 280), new Vector2I(450, 318), new Vector2I(366, 330)], Rgb(52, 96, 76));
        c.Line(372, 300, 432, 292, Rgb(196, 204, 190), 2);
        c.Line(374, 312, 416, 306, Rgb(196, 204, 190), 2);
        for (int i = 0; i < 70; i++)
        {
            int x = random.Int(0, 640);
            int y = random.Int(300, 358);
            c.Line(x, y, x + random.Int(-3, 4), y - random.Int(4, 12), Rgb(58, 70, 50));
        }

        return new SceneLife([new Vector2(300, 224)], [], 5, false);
    }

    private static void Wreck(PixelCanvas c, int x, int deck, Color paint)
    {
        Fill(c, x, deck - 14, 62, 10, paint);
        c.Polygon([new Vector2I(x + 14, deck - 14), new Vector2I(x + 20, deck - 24), new Vector2I(x + 42, deck - 24), new Vector2I(x + 50, deck - 14)], paint.Darkened(0.15f));
        Fill(c, x + 22, deck - 22, 9, 7, Rgb(110, 128, 150));
        Fill(c, x + 33, deck - 22, 9, 7, Rgb(90, 106, 128));
        Fill(c, x, deck - 14, 62, 1, paint.Lightened(0.25f));
        Disc(c, x + 13, deck - 4, 6, Rgb(14, 12, 18));
        Disc(c, x + 49, deck - 4, 6, Rgb(14, 12, 18));
    }

    // A room at night: rain on a tall window over the dark city, a lamp on a table with a mug, a chair with a coat over it and a child's drawing pinned to the wall.
    private static SceneLife LitWindow(PixelCanvas c, SeededRandom random)
    {
        Color wall = Rgb(46, 34, 40);
        Fill(c, 0, 0, 640, 360, wall);
        for (int x = 0; x < 640; x += 18)
        {
            Fill(c, x, 0, 8, 280, wall.Lightened(0.035f));
        }

        // The window: sky, the far city and the frame.
        Fill(c, 180, 40, 300, 220, Rgb(12, 18, 38));
        PixelCanvas outside = new(300, 220);
        Sky(outside, Rgb(14, 20, 42), Rgb(46, 54, 90), 220);
        Skyline(outside, random, 190, 30, 110, Rgb(18, 20, 36), Rgb(255, 214, 130), 0.05f, 22, 50);
        Skyline(outside, random, 220, 24, 70, Rgb(10, 11, 22), Rgb(255, 196, 110), 0.08f, 26, 60);
        c.Blit(outside, 180, 40);
        // Rain on the glass: short slanted streaks and a few beads.
        for (int i = 0; i < 110; i++)
        {
            int x = random.Int(184, 476);
            int y = random.Int(44, 246);
            c.Line(x, y, x - 2, y + random.Int(5, 12), Rgb(150, 170, 210).WithAlpha(0.35f));
            c.Set(random.Int(182, 478), random.Int(42, 258), Rgb(200, 214, 240).WithAlpha(0.5f));
        }

        Color frame = Rgb(104, 78, 60);
        Fill(c, 172, 32, 316, 8, frame);
        Fill(c, 172, 260, 316, 10, frame.Lightened(0.1f));
        Fill(c, 172, 32, 8, 232, frame);
        Fill(c, 480, 32, 8, 232, frame);
        Fill(c, 327, 40, 6, 220, frame.Darkened(0.15f));
        Fill(c, 180, 140, 300, 5, frame.Darkened(0.15f));
        // Curtains drawn back to each side.
        Color cloth = Rgb(110, 46, 46);
        c.Polygon([new Vector2I(140, 24), new Vector2I(206, 24), new Vector2I(190, 150), new Vector2I(204, 278), new Vector2I(140, 278)], cloth);
        c.Polygon([new Vector2I(520, 24), new Vector2I(454, 24), new Vector2I(470, 150), new Vector2I(456, 278), new Vector2I(520, 278)], cloth);
        for (int i = 0; i < 4; i++)
        {
            c.Line(150 + (i * 12), 26, 148 + (i * 12), 276, cloth.Darkened(0.25f), 2);
            c.Line(510 - (i * 12), 26, 512 - (i * 12), 276, cloth.Darkened(0.25f), 2);
        }

        Fill(c, 136, 20, 388, 5, Rgb(60, 44, 36));
        // The floor, the table with its lamp and mug.
        Fill(c, 0, 292, 640, 68, Rgb(58, 40, 32));
        for (int x = 0; x < 640; x += 46)
        {
            Fill(c, x, 292, 1, 68, Rgb(36, 24, 20));
        }

        // The table stands right of the middle, clear of the column of menu buttons on the left.
        int table = 310;
        Glow(c, table + 118, 222, 110, Rgb(255, 190, 100), 0.55f);
        Color wood = Rgb(96, 62, 40);
        Fill(c, table + 60, 270, 120, 8, wood);
        Fill(c, table + 68, 278, 7, 60, wood.Darkened(0.2f));
        Fill(c, table + 164, 278, 7, 60, wood.Darkened(0.2f));
        Fill(c, table + 112, 244, 4, 26, Rgb(40, 30, 30));
        Fill(c, table + 102, 268, 24, 3, Rgb(40, 30, 30));
        c.Polygon([new Vector2I(table + 96, 244), new Vector2I(table + 103, 218), new Vector2I(table + 125, 218), new Vector2I(table + 132, 244)], Rgb(240, 190, 110));
        Fill(c, table + 100, 240, 28, 3, Rgb(255, 232, 170));
        Fill(c, table + 144, 258, 12, 12, Rgb(160, 168, 176));
        Fill(c, table + 156, 261, 4, 5, Rgb(160, 168, 176));
        // A chair with a coat over its back.
        Fill(c, 540, 230, 8, 108, wood.Darkened(0.15f));
        Fill(c, 592, 290, 8, 48, wood.Darkened(0.15f));
        Fill(c, 540, 286, 62, 8, wood);
        c.Polygon([new Vector2I(534, 232), new Vector2I(566, 226), new Vector2I(576, 296), new Vector2I(536, 300)], Rgb(58, 70, 56));
        c.Line(550, 232, 556, 294, Rgb(40, 50, 40), 2);
        // The drawing on the wall: a house, a sun and two small people.
        Fill(c, 546, 92, 62, 48, Rgb(212, 204, 180));
        Fill(c, 575, 90, 5, 5, Rgb(180, 60, 50));
        Disc(c, 596, 104, 6, Rgb(230, 170, 60));
        Fill(c, 556, 116, 18, 16, Rgb(150, 90, 70));
        c.Polygon([new Vector2I(554, 116), new Vector2I(565, 106), new Vector2I(576, 116)], Rgb(110, 50, 50));
        Person(c, 586, 134, 14, Rgb(60, 80, 130));
        Person(c, 598, 134, 10, Rgb(130, 70, 100));
        Fill(c, 550, 134, 54, 1, Rgb(80, 130, 80));
        return new SceneLife([], [(new Vector2(table + 114, 232), 44f, Rgb(255, 190, 100))], 0, false);
    }
}
