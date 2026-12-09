namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the round fifteen ground marks: masks and gloves dropped in a gutter, spent signal flares, a ragged line of lime powder and the small litter of an ordinary curb. Every mark is a soft overlay with alpha, so the road shows through, and none carries lettering.</summary>
internal static class GroundDetailFifteenth
{
    /// <summary>Paints one of the round fifteen marks.</summary>
    public static PixelCanvas Mark(GroundMark mark)
    {
        RandomNumberGenerator r = StreetPalette.Random(3500 + (int)mark);
        switch (mark)
        {
            case GroundMark.DroppedMasks:
                {
                    PixelCanvas c = new(56, 16);
                    for (int i = 0; i < 4; i++)
                    {
                        int x = 2 + (i * 13) + r.RandiRange(-1, 2);
                        int y = 3 + r.RandiRange(0, 4);
                        Color cloth = i % 2 == 0 ? StreetPalette.Hex(0x9cc4d8) : StreetPalette.Hex(0xd8dcdc);
                        c.Rect(x, y, 9, 5, cloth);
                        c.Rect(x, y + 1, 9, 1, cloth.Darkened(0.14f));
                        c.Rect(x, y + 3, 9, 1, cloth.Darkened(0.14f));
                        c.Rect(x, y, 9, 1, cloth.Lightened(0.15f));
                        c.Line(x, y + 1, x - 2, y + 3, StreetPalette.Hex(0xe4e4e0).WithAlpha(0.8f), 1);
                        c.Line(x + 8, y + 1, x + 10, y + 4, StreetPalette.Hex(0xe4e4e0).WithAlpha(0.8f), 1);
                    }

                    Color glove = StreetPalette.Hex(0x4a74a8).WithAlpha(0.9f);
                    c.Ellipse(24, 11, 6, 3, glove);
                    c.Line(30, 12, 33, 10, glove, 1);
                    c.Ellipse(44, 10, 5, 3, glove.Darkened(0.15f));
                    for (int i = 0; i < 12; i++)
                    {
                        c.Set(r.RandiRange(1, 54), r.RandiRange(1, 14), StreetPalette.Hex(0x1e1c22).WithAlpha(0.3f));
                    }

                    return c;
                }

            case GroundMark.SpentFlares:
                {
                    PixelCanvas c = new(48, 14);
                    Color soot = StreetPalette.Hex(0x14121a);
                    c.Ellipse(2, 3, 44, 9, soot.WithAlpha(0.22f));
                    c.Ellipse(8, 5, 30, 6, soot.WithAlpha(0.2f));
                    for (int i = 0; i < 3; i++)
                    {
                        int x = 6 + (i * 14);
                        int y = 4 + (i % 2 * 4);
                        c.Rect(x, y, 9, 2, StreetPalette.Hex(0xb02a22));
                        c.Rect(x, y, 9, 1, StreetPalette.Hex(0xd85a48));
                        c.Rect(x + 9, y, 3, 2, StreetPalette.Hex(0x3a3638));
                        c.Rect(x - 1, y, 1, 2, StreetPalette.Hex(0x1c1c20));
                    }

                    for (int i = 0; i < 26; i++)
                    {
                        c.Set(r.RandiRange(2, 45), r.RandiRange(3, 11), StreetPalette.Hex(0x8a8680).WithAlpha(0.45f));
                    }

                    return c;
                }

            case GroundMark.LimeLine:
                {
                    PixelCanvas c = new(112, 8);
                    Color lime = StreetPalette.Hex(0xe8e8e0);
                    int y = 3;
                    for (int x = 2; x < 110; x++)
                    {
                        y = Math.Clamp(y + (r.Randf() < 0.18f ? r.RandiRange(-1, 1) : 0), 2, 4);
                        float fade = x < 10 ? x / 10f : x > 100 ? (110 - x) / 10f : 1f;
                        int thick = r.Randf() < 0.3f ? 3 : 2;
                        c.Rect(x, y, 1, thick, lime.WithAlpha(0.7f * fade));
                        if (r.Randf() < 0.2f)
                        {
                            c.Set(x, y + thick + r.RandiRange(0, 2), lime.WithAlpha(0.5f * fade));
                        }
                    }

                    return c;
                }

            default:
                {
                    PixelCanvas c = new(64, 14);
                    for (int i = 0; i < 6; i++)
                    {
                        int x = 3 + (i * 10) + r.RandiRange(-1, 2);
                        int y = 3 + r.RandiRange(0, 6);
                        switch (i % 3)
                        {
                            case 0:
                                c.Rect(x, y, 4, 3, i % 2 == 0 ? StreetPalette.Hex(0xb8bcc0) : StreetPalette.Hex(0xb03028));
                                c.Rect(x, y, 4, 1, StreetPalette.Hex(0xe8e8e8).WithAlpha(0.7f));
                                c.Rect(x + 1, y + 3, 2, 1, StreetPalette.Hex(0x2a2a2e).WithAlpha(0.6f));
                                break;
                            case 1:
                                c.Ellipse(x, y, 3, 3, StreetPalette.Hex(0xc8a830));
                                c.Set(x + 1, y + 1, StreetPalette.Hex(0x6a5a1a));
                                break;
                            default:
                                c.Polygon([new(x, y + 2), new(x + 3, y), new(x + 6, y + 2), new(x + 3, y + 4)], StreetPalette.Hex(0xd8d4c0).WithAlpha(0.85f));
                                break;
                        }
                    }

                    for (int i = 0; i < 4; i++)
                    {
                        int x = r.RandiRange(4, 58);
                        int y = r.RandiRange(2, 11);
                        c.Rect(x, y, 3, 1, StreetPalette.Hex(0xe8e4d8));
                        c.Set(x + 3, y, StreetPalette.Hex(0xb06a28));
                    }

                    return c;
                }
        }
    }
}
