namespace Markwardt.ZombieSurvival;

internal sealed partial class FigureRenderer
{
    /// <summary>The first vest id that is a garment of a character (apron, lab coat, robe and so on) instead of worn armor.</summary>
    public static readonly int FirstGarment = 13;

    // Garments: the torso part is drawn with the vest before the head, the skirt of a long coat and the sleeves after the near arm and leg, so a coat hangs over the walking legs.
    private static bool IsGarment(int vest)
        => vest >= FirstGarment;

    private static bool HasSkirt(int vest)
        => vest is 13 or 14 or 15 or 18 or 21 or 22 or 26;

    private static bool HasSleeves(int vest)
        => vest is 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22;

    private Color GarmentColor(int vest)
    {
        Color color = vest switch
        {
            13 => new Color(0.9f, 0.88f, 0.8f),
            14 => new Color(0.4f, 0.26f, 0.15f),
            15 => new Color(0.9f, 0.92f, 0.92f),
            16 => new Color(0.42f, 0.34f, 0.3f),
            17 => look.Shirt.Mixed(new Color(0.2f, 0.32f, 0.52f), 0.55f),
            18 => new Color(0.11f, 0.11f, 0.14f),
            19 => new Color(0.55f, 0.5f, 0.34f),
            20 => new Color(0.16f, 0.3f, 0.6f),
            21 => new Color(0.68f, 0.58f, 0.4f),
            22 => new Color(0.22f, 0.26f, 0.22f),
            23 => new Color(0.5f, 0.16f, 0.2f),
            24 => new Color(0.2f, 0.56f, 0.56f),
            25 => new Color(0.92f, 0.8f, 0.32f),
            _ => new Color(0.12f, 0.12f, 0.15f),
        };
        return zombie ? color.Mixed(dirt, 0.28f) : color;
    }

    private void DrawGarmentTorso(FigureBuffer b, FigureLayout l)
    {
        int g = look.Vest;
        Color main = GarmentColor(g);
        Color dark = main.Darkened(0.35f);
        Color white = new(0.92f, 0.92f, 0.88f);
        Color gold = new(0.86f, 0.7f, 0.22f);
        Vector2 from = l.Hip.Lerp(l.ChestTop, g == 23 ? 0.5f : (g == 24 ? 0.84f : 0.15f));
        Vector2 to = l.Hip.Lerp(l.ChestTop, g == 24 ? 1.02f : 0.98f);
        float radiusA = spec.Waist + (g == 24 ? 0.6f : 1.3f);
        float radiusB = spec.ChestR + (g == 24 ? 0.9f : 1.5f);
        b.Begin();
        b.Capsule(from, to, radiusA, radiusB, (t, w) =>
        {
            switch (g)
            {
                case 13:
                    return w > -0.1f && t > 0.05f && t < 0.9f ? (t > 0.82f ? new Color(0.3f, 0.44f, 0.7f) : main) : (w < -0.55f && t > 0.4f && t < 0.5f ? dark : default);
                case 14:
                    return w > -0.2f && t > 0.05f ? (t > 0.84f || w > 0.62f ? dark : (w < 0.1f && t > 0.3f && t < 0.42f ? main.Lightened(0.2f) : main)) : default;
                case 15:
                    return w > 0.04f && w < 0.4f && t > 0.12f && t < 0.88f ? default : (w >= 0.4f && w < 0.55f ? main.Darkened(0.14f) : (w < 0f && t > 0.3f && t < 0.42f ? main.Darkened(0.16f) : main));
                case 16:
                    return w > 0.2f && w < 0.34f && t > 0.1f ? default : (t < 0.1f ? dark : (w > 0.42f && (int)(t * 14f) % 3 == 0 ? white.Darkened(0.2f) : main));
                case 17:
                    return w > 0.3f && w < 0.46f ? white.Darkened(0.4f) : (t > 0.08f && t < 0.16f ? dark : (w > -0.1f && w < 0.4f && t > 0.58f && t < 0.76f ? main.Lightened(0.14f) : main));
                case 18:
                    return t > 0.84f && w > -0.1f ? white : (w > 0.3f && w < 0.4f ? dark.Lightened(0.1f) : main);
                case 19:
                    return t > 0.08f && t < 0.17f ? new Color(0.14f, 0.12f, 0.1f) : (w > 0.28f && w < 0.5f && t > 0.4f ? new Color(0.14f, 0.16f, 0.26f) : (w > -0.05f && w < 0.2f && t > 0.6f && t < 0.7f ? gold : main));
                case 20:
                    return w > 0.28f && w < 0.4f ? white : (w > -0.14f && w < 0.02f ? white : main);
                case 21:
                    return t > 0.16f && t < 0.26f ? dark : (t > 0.9f ? main.Lightened(0.15f) : (w > 0.2f && (int)(t * 12f) % 3 == 0 && w < 0.5f ? dark : main));
                case 22:
                    return w > -0.1f && w < 0.5f && t > 0.15f && t < 0.35f ? dark : (t > 0.88f ? main.Lightened(0.12f) : main);
                case 23:
                    return t < 0.12f ? (((int)(w * 9f) & 1) == 0 ? gold.Darkened(0.2f) : main) : (w > 0.1f && w < 0.26f ? main.Lightened(0.14f) : main);
                case 24:
                    return (int)(t * 9f) % 3 == 0 ? white.Darkened(0.15f) : main;
                case 25:
                    return (w > 0.3f && w < 0.5f) || (w < -0.3f && w > -0.5f) ? ((int)(t * 20f) % 3 == 0 ? dark : main) : default;
                default:
                    return w > -0.15f && t > 0.04f && t < 0.9f ? (t > 0.82f ? white : main) : default;
            }
        });
        b.End(0.3f);
        if (g == 20)
        {
            Vector2 whistle = l.Hip.Lerp(l.ChestTop, 0.6f) + new Vector2(spec.ChestR * 0.55f, 0f);
            b.Stamp(whistle, new Color(0.9f, 0.82f, 0.3f));
            b.Stamp(whistle + new Vector2(1f, 0f), new Color(0.9f, 0.82f, 0.3f));
        }
    }

    private void DrawGarmentSkirt(FigureBuffer b, FigureLayout l)
    {
        int g = look.Vest;
        if (!HasSkirt(g))
        {
            return;
        }

        Color main = GarmentColor(g);
        Vector2 knee = (l.KneeN + l.KneeF) / 2f;
        Vector2 ankle = (l.AnkleN + l.AnkleF) / 2f;
        Vector2 end = g switch
        {
            18 => l.Hip.Lerp(ankle, 0.82f),
            15 or 21 => l.Hip.Lerp(knee, 1.15f),
            _ => l.Hip.Lerp(knee, 0.7f),
        };
        float width = g is 13 or 14 or 26 ? spec.ThighR * 1.1f : spec.ThighR * 1.9f;
        b.Begin();
        b.Capsule(l.Hip, end, spec.Waist + 0.9f, width, (t, w) =>
        {
            if (g is 13 or 14 or 26)
            {
                return w > -0.2f ? (t > 0.9f ? main.Darkened(0.2f) : main) : default;
            }

            if (g == 15 && w > 0.1f && w < 0.5f)
            {
                return default;
            }

            if (g == 18 && t > 0.92f)
            {
                return main.Lightened(0.1f);
            }

            return g == 21 && t < 0.12f ? main.Darkened(0.4f) : main;
        }, true, false);
        b.End(0.3f);
    }

    private void DrawGarmentSleeves(FigureBuffer b, FigureLayout l)
    {
        int g = look.Vest;
        if (!HasSleeves(g))
        {
            return;
        }

        Color main = GarmentColor(g);
        Vector2 wrist = l.ElbowN.Lerp(l.HandN, g == 16 || g == 19 ? 0.82f : 0.78f);
        b.Begin();
        b.Capsule(l.Shoulder, l.ElbowN, spec.ArmR * 1.25f, spec.ArmR * 1.05f, (t, w) => w > 0.2f ? main.Lightened(0.08f) : main);
        b.Capsule(l.ElbowN, wrist, spec.ForeR * (g == 18 ? 1.5f : 1.2f), spec.ForeR * (g == 18 ? 1.4f : 0.95f), (t, w) => t > 0.82f ? (g == 15 || g == 16 ? main.Darkened(0.2f) : main.Darkened(0.3f)) : (g == 20 && w > -0.1f && w < 0.1f ? new Color(0.92f, 0.92f, 0.88f) : main), true, false);
        b.End(0.3f);
    }
}
