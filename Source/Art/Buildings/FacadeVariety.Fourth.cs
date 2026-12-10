namespace Markwardt.ZombieSurvival;

internal static partial class FacadeVariety
{
    private static readonly Color[] curtainColors = [new(0.74f, 0.7f, 0.6f), new(0.62f, 0.3f, 0.32f), new(0.34f, 0.46f, 0.56f), new(0.8f, 0.78f, 0.72f), new(0.4f, 0.5f, 0.38f), new(0.58f, 0.44f, 0.6f)];

    /// <summary>The fourth round pass, from a random of its own: curtains and blinds in windows, and a laundry line, a pigeon coop or a roof garden on the flat part of the roof. Nothing is painted over anything already used.</summary>
    private static void FourthPass(FacadeContext f)
    {
        RandomNumberGenerator r = new() { Seed = ((ulong)(uint)f.Seed * 374761393UL) + 53UL };
        r.Randi();
        Curtains(f, r);
        RoofExtra(f, r);
    }

    /// <summary>Draws curtains (a strip down each side of the glass, tied or drawn across), blinds (stripes over the upper part) or a bare shade in some windows; ruined buildings keep fewer.</summary>
    private static void Curtains(FacadeContext f, RandomNumberGenerator r)
    {
        float chance = f.Ruin switch { 0 => 0.34f, 1 => 0.26f, 2 => 0.14f, _ => 0.06f };
        foreach (FacadeOpening window in f.Openings.Where(o => !o.Shop && o.Width is >= 8 and <= 30 && o.Height >= 8).ToList())
        {
            if (r.Randf() > chance)
            {
                continue;
            }

            int x = window.CenterX - (window.Width / 2);
            int y = window.Top;
            if (!f.C.In(x, y) || !f.C.In(x + window.Width - 1, y + window.Height - 1))
            {
                continue;
            }

            Color cloth = curtainColors[r.RandiRange(0, curtainColors.Length - 1)];
            int style = r.RandiRange(0, 2);
            f.Veil(0.45f, () =>
            {
                if (style == 0)
                {
                    int side = Math.Max(2, window.Width / 4);
                    f.C.Rect(x, y, side, window.Height, cloth);
                    f.C.Rect(x + window.Width - side, y, side, window.Height, cloth.Shadowed(0.15f));
                    f.C.Rect(x, y, window.Width, 1, cloth.Highlighted(0.25f));
                    f.C.Rect(x + 1, y + 1, 1, window.Height - 2, cloth.Highlighted(0.2f));
                }
                else if (style == 1)
                {
                    int drop = Math.Max(3, window.Height * r.RandiRange(35, 80) / 100);
                    for (int py = y; py < y + drop; py += 2)
                    {
                        f.C.Rect(x, py, window.Width, 1, cloth.Highlighted(0.15f));
                        f.C.Rect(x, py + 1, window.Width, 1, cloth.Shadowed(0.25f));
                    }

                    f.C.Rect(x, y + drop, window.Width, 1, cloth.Shadowed(0.5f));
                }
                else
                {
                    f.C.Rect(x, y, window.Width, window.Height / 2, cloth);
                    f.C.Rect(x, y + (window.Height / 2) - 1, window.Width, 1, cloth.Shadowed(0.3f));
                    f.C.Rect(x + (window.Width / 2), y, 1, window.Height / 2, cloth.Shadowed(0.2f));
                }
            });
        }
    }

    /// <summary>Puts one flat rooftop extra on a roof that has room: a laundry line between two posts, a pigeon coop or a row of planters.</summary>
    private static void RoofExtra(FacadeContext f, RandomNumberGenerator r)
    {
        if (r.Randf() > 0.5f)
        {
            return;
        }

        int kind = r.RandiRange(0, 2);
        int width = kind switch { 0 => 26, 1 => 14, _ => 22 };
        int height = kind switch { 0 => 14, 1 => 12, _ => 7 };
        for (int attempt = 0; attempt < 10; attempt++)
        {
            int x = r.RandiRange(8, Math.Max(9, f.W - width - 10));
            if (!f.Roof.Level(x - 1, x + width + 1, 1, out int top) || top < height + 4 || top >= f.H - 20)
            {
                continue;
            }

            if (!Clear(f, x - 1, top - height - 1, width + 2, height + 1))
            {
                continue;
            }

            Color post = new(0.34f, 0.3f, 0.3f);
            Color wood = new(0.5f, 0.38f, 0.26f);
            if (kind == 0)
            {
                f.C.Rect(x, top - 12, 1, 12, post);
                f.C.Rect(x + width - 1, top - 12, 1, 12, post);
                for (int dx = 1; dx < width - 1; dx++)
                {
                    f.C.Set(x + dx, top - 11 + (dx % 6 == 3 ? 1 : 0), new Color(0.2f, 0.2f, 0.22f));
                }

                for (int i = 0; i < 4; i++)
                {
                    Color cloth = curtainColors[r.RandiRange(0, curtainColors.Length - 1)];
                    int cx = x + 3 + (i * 6);
                    f.C.Rect(cx, top - 10, 4, r.RandiRange(4, 7), cloth);
                    f.C.Set(cx, top - 10, cloth.Highlighted(0.3f));
                }
            }
            else if (kind == 1)
            {
                f.C.Rect(x + 1, top - 5, 12, 5, wood);
                f.C.Rect(x + 1, top - 5, 12, 1, wood.Highlighted(0.25f));
                f.C.Polygon([new Vector2I(x, top - 5), new Vector2I(x + 7, top - 11), new Vector2I(x + 14, top - 5)], wood.Shadowed(0.25f));
                f.C.Rect(x + 3, top - 4, 2, 2, new Color(0.1f, 0.08f, 0.08f));
                f.C.Rect(x + 8, top - 4, 2, 2, new Color(0.1f, 0.08f, 0.08f));
                f.C.Rect(x + 11, top - 6, 2, 1, new Color(0.62f, 0.64f, 0.7f));
            }
            else
            {
                for (int i = 0; i < 3; i++)
                {
                    int px = x + (i * 7);
                    f.C.Rect(px, top - 3, 6, 3, new Color(0.56f, 0.3f, 0.22f));
                    f.C.Rect(px + 1, top - 6, 4, 3, new Color(0.3f, 0.52f, 0.3f));
                    f.C.Set(px + 2, top - 7, new Color(0.9f, 0.5f, 0.6f));
                }
            }

            f.AddRoofItem(kind switch { 0 => "Laundry", 1 => "PigeonCoop", _ => "Planters" }, x, width, top, top - height);
            f.Use(x - 1, top - height - 1, width + 2, height + 1);
            break;
        }
    }
}
