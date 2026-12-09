namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the round eleven ground marks: the chalk of a quarantine line (a circled cross, tallies and an arrow, drawn by hand and never readable), the tracks of heavy vehicles and the debris of a collapse. Every mark is a soft overlay with alpha, so the road shows through.</summary>
internal static class GroundDetailEleventh
{
    /// <summary>Paints one of the round eleven marks.</summary>
    public static PixelCanvas Mark(GroundMark mark)
    {
        RandomNumberGenerator r = StreetPalette.Random(3300 + (int)mark);
        switch (mark)
        {
            case GroundMark.ChalkTally:
                {
                    PixelCanvas c = new(64, 20);
                    Color chalk = StreetPalette.Hex(0xe8e4d8).WithAlpha(0.78f);
                    c.Ellipse(2, 2, 16, 16, chalk);
                    for (int y = 4; y < 16; y++)
                    {
                        for (int x = 4; x < 16; x++)
                        {
                            float dx = x - 9.5f;
                            float dy = y - 9.5f;
                            if ((dx * dx) + (dy * dy) < 30f)
                            {
                                c.Put(x, y, new Color(0, 0, 0, 0));
                            }
                        }
                    }

                    c.Line(5, 5, 14, 14, chalk, 1);
                    c.Line(14, 5, 5, 14, chalk, 1);
                    for (int group = 0; group < 2; group++)
                    {
                        int x = 24 + (group * 14);
                        for (int tick = 0; tick < 4; tick++)
                        {
                            c.Line(x + (tick * 2), 4 + (r.RandiRange(0, 1)), x + (tick * 2), 14, chalk, 1);
                        }

                        c.Line(x - 1, 14, x + 7, 4, chalk, 1);
                    }

                    c.Line(48, 10, 61, 10, chalk, 1);
                    c.Line(61, 10, 57, 6, chalk, 1);
                    c.Line(61, 10, 57, 14, chalk, 1);
                    for (int i = 0; i < 24; i++)
                    {
                        c.Set(r.RandiRange(1, 62), r.RandiRange(1, 18), StreetPalette.Hex(0x1e1c22).WithAlpha(0.3f));
                    }

                    return c;
                }

            case GroundMark.TireTracks:
                {
                    PixelCanvas c = new(112, 14);
                    Color rubber = StreetPalette.Hex(0x14121a);
                    for (int lane = 0; lane < 2; lane++)
                    {
                        int y = 2 + (lane * 7);
                        float wobble = r.Randf() * 6f;
                        for (int x = 0; x < 112; x++)
                        {
                            int dy = (int)MathF.Round(MathF.Sin((x * 0.07f) + wobble) * 1.5f);
                            float fade = x < 12 ? x / 12f : x > 96 ? (112 - x) / 16f : 1f;
                            c.Rect(x, y + dy, 1, 4, rubber.WithAlpha(0.5f * fade));
                            if (x % 3 == 0)
                            {
                                c.Rect(x, y + dy, 1, 4, rubber.WithAlpha(0.28f * fade));
                            }
                        }
                    }

                    return c;
                }

            default:
                {
                    PixelCanvas c = new(56, 22);
                    Color[] pieces = [StreetPalette.Hex(0x8a4c3e), StreetPalette.Hex(0x9a8a7a), StreetPalette.Hex(0xc8c4b8), StreetPalette.Hex(0x6a5a52)];
                    for (int i = 0; i < 26; i++)
                    {
                        float spread = MathF.Pow(r.Randf(), 1.6f);
                        int x = 2 + (int)((0.5f + ((r.Randf() - 0.5f) * spread)) * 50f);
                        int y = 2 + (int)((0.5f + ((r.Randf() - 0.5f) * spread)) * 16f);
                        Color piece = pieces[r.RandiRange(0, pieces.Length - 1)];
                        int w = r.RandiRange(1, 3);
                        c.Rect(x, y, w + 1, w, piece.WithAlpha(0.95f));
                        c.Set(x, y + w, StreetPalette.Soot.WithAlpha(0.4f));
                    }

                    for (int i = 0; i < 7; i++)
                    {
                        c.Set(r.RandiRange(4, 52), r.RandiRange(3, 18), StreetPalette.Hex(0xc8e4ec).WithAlpha(0.85f));
                    }

                    return c;
                }
        }
    }
}
