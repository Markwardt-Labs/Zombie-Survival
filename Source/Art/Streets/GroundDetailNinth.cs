namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the round eight ground marks: chalk arrows, a tar seam, drifted leaves, a scorch, a rust streak, footprints, mud tracks, loose paper, kelp wrack and stall lines. Every mark is a soft overlay with alpha, so the road shows through.</summary>
internal static class GroundDetailNinth
{
    /// <summary>Paints one of the round eight marks.</summary>
    public static PixelCanvas Mark(GroundMark mark)
    {
        if (mark >= GroundMark.DroppedMasks)
        {
            return GroundDetailFifteenth.Mark(mark);
        }

        if (mark >= GroundMark.ChalkTally)
        {
            return GroundDetailEleventh.Mark(mark);
        }

        RandomNumberGenerator r = StreetPalette.Random(3100 + (int)mark);
        switch (mark)
        {
            case GroundMark.ChalkArrows:
                {
                    PixelCanvas c = new(64, 16);
                    Color chalk = StreetPalette.Hex(0xe8e4d8).WithAlpha(0.8f);
                    for (int i = 0; i < 3; i++)
                    {
                        int x = 4 + (i * 20);
                        c.Line(x, 8, x + 14, 8, chalk, 1);
                        c.Line(x + 14, 8, x + 9, 4, chalk, 1);
                        c.Line(x + 14, 8, x + 9, 12, chalk, 1);
                    }

                    return c;
                }

            case GroundMark.TarSeam:
                {
                    PixelCanvas c = new(96, 10);
                    Color tar = StreetPalette.Hex(0x14121a).WithAlpha(0.8f);
                    int y = 5;
                    for (int x = 0; x < 96; x++)
                    {
                        y = Math.Clamp(y + (r.Randf() < 0.2f ? r.RandiRange(-1, 1) : 0), 2, 7);
                        c.Rect(x, y, 1, 2, tar);
                    }

                    c.Rect(0, 1, 96, 1, StreetPalette.Hex(0x3a3640).WithAlpha(0.25f));
                    return c;
                }

            case GroundMark.LeafDrift:
                {
                    PixelCanvas c = new(48, 24);
                    Color[] leaves = [StreetPalette.Hex(0xb06a28), StreetPalette.Hex(0xc89030), StreetPalette.Hex(0x8a4a24), StreetPalette.Hex(0x7a7a30)];
                    for (int i = 0; i < 46; i++)
                    {
                        float spread = r.Randf();
                        int x = 2 + (int)((r.Randf() * 0.5f + (spread * 0.5f)) * 42f);
                        int y = 2 + (int)(MathF.Pow(r.Randf(), 1.3f) * 18f);
                        Color leaf = leaves[r.RandiRange(0, leaves.Length - 1)];
                        c.Rect(x, y, 2, 1, leaf.WithAlpha(0.9f));
                        c.Set(x + (i % 2), y + 1, leaf.Shadowed(0.2f).WithAlpha(0.8f));
                    }

                    return c;
                }

            case GroundMark.ScorchMark:
                {
                    PixelCanvas c = new(44, 26);
                    c.Ellipse(4, 3, 36, 20, StreetPalette.Hex(0x14110f).WithAlpha(0.14f));
                    c.Ellipse(9, 6, 26, 14, StreetPalette.Hex(0x0e0c0c).WithAlpha(0.26f));
                    for (int i = 0; i < 24; i++)
                    {
                        float a = r.Randf() * MathF.Tau;
                        c.Set(22 + (int)(MathF.Cos(a) * (14f + (r.Randf() * 6f))), 13 + (int)(MathF.Sin(a) * (8f + (r.Randf() * 4f))), StreetPalette.Hex(0x1a1614).WithAlpha(0.7f));
                    }

                    return c;
                }

            case GroundMark.RustStreak:
                {
                    PixelCanvas c = new(30, 54);
                    for (int s = 0; s < 4; s++)
                    {
                        int x = 6 + (s * 6) + r.RandiRange(-1, 1);
                        int len = r.RandiRange(26, 50);
                        for (int y = 0; y < len; y++)
                        {
                            float fade = 1f - (y / (float)len);
                            c.Set(x + (y / 14), y + 2, StreetPalette.Hex(s % 2 == 0 ? 0x8a4a2c : 0x6a3a24).WithAlpha(0.15f + (fade * 0.5f)));
                        }
                    }

                    return c;
                }

            case GroundMark.FootprintTrail:
                {
                    PixelCanvas c = new(80, 20);
                    Color mud = StreetPalette.Hex(0x3a2e26).WithAlpha(0.75f);
                    for (int i = 0; i < 8; i++)
                    {
                        int x = 3 + (i * 9);
                        int y = i % 2 == 0 ? 5 : 11;
                        c.Rect(x, y, 3, 4, mud);
                        c.Rect(x, y + 5, 3, 2, mud);
                    }

                    return c;
                }

            case GroundMark.MudTracks:
                {
                    PixelCanvas c = new(104, 24);
                    Color mud = StreetPalette.Hex(0x3a2e22).WithAlpha(0.6f);
                    foreach (int row in new[] { 5, 16 })
                    {
                        for (int x = 0; x < 104; x++)
                        {
                            int y = row + (int)MathF.Round(MathF.Sin(x / 17f) * 1.5f);
                            c.Rect(x, y, 1, 3, mud);
                            if (x % 4 == 0)
                            {
                                c.Rect(x, y - 1, 2, 1, mud.Lightened(0.1f));
                            }
                        }
                    }

                    return c;
                }

            case GroundMark.PaperLitter:
                {
                    PixelCanvas c = new(52, 24);
                    Color[] paper = [StreetPalette.Hex(0xe8e4d8), StreetPalette.Hex(0xd8d0b0), StreetPalette.Hex(0xc8d0d8), StreetPalette.Hex(0xe0b8a0)];
                    for (int i = 0; i < 14; i++)
                    {
                        int x = r.RandiRange(1, 46);
                        int y = r.RandiRange(1, 19);
                        Color p = paper[r.RandiRange(0, paper.Length - 1)];
                        c.Rect(x, y, 4, 3, p.WithAlpha(0.92f));
                        c.Rect(x, y + 3, 4, 1, p.Shadowed(0.35f).WithAlpha(0.6f));
                        c.Set(x + 1, y + 1, StreetPalette.Hex(0x4a4a58).WithAlpha(0.7f));
                    }

                    return c;
                }

            case GroundMark.KelpWrack:
                {
                    PixelCanvas c = new(60, 20);
                    for (int i = 0; i < 9; i++)
                    {
                        int x = r.RandiRange(2, 50);
                        int y = r.RandiRange(3, 14);
                        Color weed = StreetPalette.Hex(i % 2 == 0 ? 0x3a5a30 : 0x5a5a28).WithAlpha(0.85f);
                        c.Line(x, y, x + r.RandiRange(4, 10), y + r.RandiRange(-2, 2), weed, 2);
                    }

                    for (int i = 0; i < 6; i++)
                    {
                        c.Rect(r.RandiRange(2, 56), r.RandiRange(2, 17), 2, 2, StreetPalette.Hex(0xe0d8c0).WithAlpha(0.9f));
                    }

                    return c;
                }

            default:
                {
                    // Open toward the road and short enough to end north of the centre dashes: taller stalls read as a white grid across the street.
                    PixelCanvas c = new(88, 18);
                    Color paint = StreetPalette.Hex(0xe8e4d4).WithAlpha(0.6f);
                    for (int i = 0; i < 4; i++)
                    {
                        c.Rect(2 + (i * 22), 1, 2, 16, paint);
                    }

                    c.Rect(2, 1, 68, 1, paint);
                    for (int i = 0; i < 16; i++)
                    {
                        c.Set(r.RandiRange(2, 69), r.RandiRange(1, 16), StreetPalette.Hex(0x1e1c22).WithAlpha(0.35f));
                    }

                    return c;
                }
        }
    }
}
