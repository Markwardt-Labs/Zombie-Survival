namespace Markwardt.ZombieSurvival;

/// <summary>Paints what cooks on a campfire: the stick on its two forked posts, the pot hung from it and every food, pale when it goes on, golden when done and black once burnt.</summary>
internal static class CookArt
{
    /// <summary>The width of the picture of the food.</summary>
    public static readonly int Width = 72;

    /// <summary>The height of the picture of the food; its bottom row is the bottom row of the pit.</summary>
    public static readonly int Height = 44;

    /// <summary>The row of the stick over the flames.</summary>
    public static readonly int BarRow = 15;

    /// <summary>Returns where a place is across the picture.</summary>
    public static int PlaceX(int place)
        => (Width / 2) + ((place - 1) * 12);

    /// <summary>Returns the middle of a food in the picture, where its steam or smoke starts from.</summary>
    public static Vector2I Spot(CookStyle style, int place)
        => style switch
        {
            CookStyle.Pot => new(Width / 2, BarRow + 6),
            CookStyle.Embers => new(PlaceX(place), 37),
            _ => new(PlaceX(place), BarRow + 2),
        };

    /// <summary>Paints the food of a fire. The posts and the stick stand only while something hangs from them.</summary>
    public static PixelCanvas Paint(IReadOnlyList<(string Dish, int Place, CookStage Stage)> food)
    {
        PixelCanvas c = new(Width, Height);
        bool hanging = food.Any(f => CookRules.Find(f.Dish) is { Style: not CookStyle.Embers });
        Color wood = StreetPalette.Hex(0x8a5a34);
        Color pale = StreetPalette.Hex(0xc09060);
        if (hanging)
        {
            foreach (int x in new[] { 16, 55 })
            {
                c.Rect(x, BarRow + 1, 2, 36 - BarRow, wood);
                c.Line(x, BarRow + 1, x - 2, BarRow - 2, wood);
                c.Line(x + 1, BarRow + 1, x + 3, BarRow - 2, wood);
            }

            c.Rect(14, BarRow, 45, 1, pale);
            c.Rect(14, BarRow + 1, 45, 1, wood);
        }

        foreach ((string output, int place, CookStage stage) in food)
        {
            if (CookRules.Find(output) is not { } dish)
            {
                continue;
            }

            Vector2I at = Spot(dish.Style, place);
            switch (dish.Style)
            {
                case CookStyle.Pot:
                    Pot(c, output, stage, at.X, at.Y);
                    break;
                case CookStyle.Embers:
                    Ember(c, output, stage, at.X, at.Y);
                    break;
                default:
                    Skewer(c, output, stage, at.X, at.Y);
                    break;
            }
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    // The color of a food at its stage: from what it is raw to what it is done, darker as it catches and black once burnt.
    private static Color Tint(CookStage stage, int raw, int done)
        => stage switch
        {
            CookStage.Raw => StreetPalette.Hex(raw),
            CookStage.Browning => StreetPalette.Hex(raw).Lerp(StreetPalette.Hex(done), 0.55f),
            CookStage.Done => StreetPalette.Hex(done),
            CookStage.Catching => StreetPalette.Hex(done).Darkened(0.35f),
            _ => StreetPalette.Hex(0x221a18),
        };

    // The marks every food takes as it cooks: a gleam once done, black edges as it catches and a last red crack when burnt.
    private static void Marks(PixelCanvas c, CookStage stage, int x, int y)
    {
        switch (stage)
        {
            case CookStage.Done:
                c.Set(x - 2, y - 1, StreetPalette.Hex(0xfff0b0));
                c.Set(x - 1, y - 2, StreetPalette.Hex(0xfff0b0));
                break;
            case CookStage.Catching:
                c.Set(x - 3, y + 1, StreetPalette.Hex(0x1a1210));
                c.Set(x + 2, y + 2, StreetPalette.Hex(0x1a1210));
                c.Set(x + 3, y - 1, StreetPalette.Hex(0x1a1210));
                break;
            case CookStage.Burnt:
                c.Set(x - 1, y + 1, StreetPalette.Hex(0xc85414));
                c.Set(x + 2, y, StreetPalette.Hex(0x6a5e5a));
                break;
        }
    }

    private static void Skewer(PixelCanvas c, string dish, CookStage stage, int x, int y)
    {
        switch (dish)
        {
            case "cookedfish":
                {
                    Color body = Tint(stage, 0x8cacc4, 0xd0903a);
                    c.Ellipse(x - 5, y - 2, 9, 7, body);
                    c.Polygon([new(x + 3, y + 1), new(x + 6, y - 2), new(x + 6, y + 4)], body.Darkened(0.25f));
                    c.Rect(x - 4, y + 3, 6, 1, body.Lightened(0.25f));
                    c.Set(x - 3, y, StreetPalette.Hex(0x14161c));
                    break;
                }

            case "roasteel":
                {
                    Color body = Tint(stage, 0x5a6e42, 0x9a5c26);
                    for (int i = 0; i < 5; i++)
                    {
                        c.Rect(x - 5 + (i * 2), y + (i % 2 == 0 ? -2 : 1), 3, 4, body);
                    }

                    c.Set(x - 5, y - 1, StreetPalette.Hex(0xd8d0a0));
                    break;
                }

            case "cookedrabbit":
                {
                    // Stretched along the stick: a long back, heavy haunches and the legs hanging.
                    Color body = Tint(stage, 0xd89488, 0xa8601e);
                    c.Rect(x - 4, y - 2, 8, 3, body);
                    c.Ellipse(x, y - 3, 6, 6, body);
                    c.Rect(x - 6, y - 1, 3, 2, body.Darkened(0.15f));
                    c.Line(x - 3, y + 1, x - 5, y + 5, body.Darkened(0.2f));
                    c.Line(x + 3, y + 2, x + 6, y + 6, body.Darkened(0.2f), 2);
                    c.Rect(x - 3, y - 2, 6, 1, body.Lightened(0.2f));
                    break;
                }

            case "roastpigeon":
                {
                    Color body = Tint(stage, 0xe0a898, 0xb86c24);
                    c.Ellipse(x - 4, y - 2, 8, 8, body);
                    c.Rect(x - 5, y + 4, 2, 2, StreetPalette.Hex(0xe8dcc0));
                    c.Rect(x + 3, y + 4, 2, 2, StreetPalette.Hex(0xe8dcc0));
                    break;
                }

            case "friedbacon":
                {
                    Color meat = Tint(stage, 0xd86a6a, 0x9a3a1c);
                    Color fat = Tint(stage, 0xf0d8d0, 0xe0a860);
                    foreach (int dx in new[] { -4, 1 })
                    {
                        for (int row = 0; row < 8; row++)
                        {
                            c.Rect(x + dx + (row / 2 % 2), y + row - 1, 3, 1, row % 3 == 1 ? fat : meat);
                        }
                    }

                    break;
                }

            default:
                {
                    Color cap = Tint(stage, 0xc8b49c, 0x8a5428);
                    foreach (int dx in new[] { -5, 0, 5 })
                    {
                        c.Rect(x + dx - 2, y - 1, 5, 3, cap);
                        c.Rect(x + dx - 1, y - 2, 3, 1, cap);
                        c.Rect(x + dx, y + 2, 1, 2, cap.Lightened(0.3f));
                    }

                    break;
                }
        }

        Marks(c, stage, x, y);
    }

    private static void Ember(PixelCanvas c, string dish, CookStage stage, int x, int y)
    {
        // A little bed of ash with a coal or two under whatever lies in it.
        c.Rect(x - 5, y + 2, 11, 2, StreetPalette.Hex(0x6a5e62));
        c.Set(x - 3, y + 3, StreetPalette.Hex(0xe8601c));
        c.Set(x + 3, y + 2, StreetPalette.Hex(0xf08a2a));
        switch (dish)
        {
            case "bakedpotato":
                {
                    Color skin = Tint(stage, 0xb8946a, 0x9a6630);
                    c.Ellipse(x - 5, y - 2, 7, 5, skin);
                    c.Ellipse(x - 1, y - 1, 7, 5, skin.Darkened(0.12f));
                    if (CookRules.IsReady(stage))
                    {
                        c.Rect(x - 3, y - 1, 3, 1, StreetPalette.Hex(0xf8e8a0));
                    }

                    break;
                }

            case "bakedapple":
                {
                    Color skin = Tint(stage, 0xc03430, 0x9a4a22);
                    foreach (int dx in new[] { -3, 2 })
                    {
                        c.Ellipse(x + dx - 2, y - 3, 5, 6, skin);
                        c.Set(x + dx, y - 4, StreetPalette.Hex(0x5a3a1c));
                    }

                    break;
                }

            case "roastcorn":
                {
                    Color kernel = Tint(stage, 0xf4e47a, 0xd89828);
                    c.Rect(x - 6, y - 2, 11, 4, kernel);
                    for (int i = 0; i < 5; i++)
                    {
                        c.Set(x - 5 + (i * 2), y - 1, kernel.Darkened(0.3f));
                        c.Set(x - 4 + (i * 2), y, kernel.Darkened(0.3f));
                    }

                    c.Rect(x + 5, y - 1, 2, 2, StreetPalette.Hex(0x7a9a3a));
                    break;
                }

            default:
                {
                    // A little black pan with two eggs in it.
                    c.Rect(x - 6, y - 1, 11, 3, StreetPalette.Hex(0x34323c));
                    c.Rect(x + 5, y, 4, 1, StreetPalette.Hex(0x57545f));
                    Color white = Tint(stage, 0xd8e0dc, 0xf4ecd0);
                    c.Rect(x - 5, y - 2, 4, 2, white);
                    c.Rect(x, y - 2, 4, 2, white);
                    Color yolk = Tint(stage, 0xf0a820, 0xf8b830);
                    c.Rect(x - 4, y - 2, 2, 1, yolk);
                    c.Rect(x + 1, y - 2, 2, 1, yolk);
                    break;
                }
        }

        Marks(c, stage, x, y - 1);
    }

    private static void Pot(PixelCanvas c, string dish, CookStage stage, int x, int y)
    {
        Color iron = StreetPalette.Hex(0x4a4854);
        Color rim = StreetPalette.Hex(0x8a8794);
        c.Line(x - 6, y, x, BarRow + 1, rim);
        c.Line(x + 6, y, x, BarRow + 1, rim);
        c.Rect(x - 7, y, 15, 7, iron);
        c.Rect(x - 6, y + 7, 13, 2, iron.Darkened(0.2f));
        c.Rect(x - 5, y + 9, 11, 1, iron.Darkened(0.4f));
        c.Rect(x - 8, y, 17, 2, rim);
        c.Rect(x - 5, y + 3, 1, 4, rim);
        (int raw, int done) = dish switch
        {
            "mushroomstew" => (0xb8a890, 0x8a5426),
            "boiledcrayfish" => (0x6a7a58, 0xc86a38),
            "nettlesoup" => (0x4a8a34, 0x7aa828),
            "pumpkinsoup" => (0xe89430, 0xf07c18),
            _ => (0xd84838, 0xb8281c),
        };
        c.Rect(x - 6, y - 1, 13, 2, Tint(stage, raw, done));
        if (dish == "boiledcrayfish")
        {
            Color shell = Tint(stage, 0x5a5a30, 0xe04a2c);
            foreach (int dx in new[] { -5, 3 })
            {
                c.Rect(x + dx, y - 4, 1, 3, shell);
                c.Rect(x + dx + 2, y - 4, 1, 3, shell);
                c.Rect(x + dx, y - 2, 3, 1, shell);
            }
        }
        else if (stage != CookStage.Burnt)
        {
            c.Set(x - 3, y - 1, Tint(stage, raw, done).Lightened(0.35f));
            c.Set(x + 2, y - 1, Tint(stage, raw, done).Lightened(0.35f));
        }

        if (stage == CookStage.Catching)
        {
            // Boiling over: the food runs down the side.
            c.Rect(x + 4, y + 2, 2, 4, Tint(stage, raw, done));
        }
        else if (stage == CookStage.Burnt)
        {
            c.Rect(x - 7, y + 2, 15, 1, StreetPalette.Hex(0x1a1210));
        }
    }
}
