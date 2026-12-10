namespace Markwardt.ZombieSurvival;

internal sealed partial class FigureRenderer
{
    /// <summary>The first vest id that is a garment of a character (apron, lab coat, robe and so on) instead of worn armor.</summary>
    public static readonly int FirstGarment = 13;

    // Garments: the torso part is drawn with the vest before the head, the skirt of a long coat and the sleeves after the near arm and leg, so a coat hangs over the walking legs.
    private static bool IsGarment(int vest)
        => vest >= FirstGarment;

    private static bool HasSkirt(int vest)
        => vest is 13 or 14 or 15 or 18 or 21 or 22 or 26 or 28 or 30 or 34 or 35 or 36 or 37 or 39 or 43 or 45 or 47 or 49 or 52 or 53 or 55;

    private static bool HasSleeves(int vest)
        => vest is 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22 or 27 or 28 or 29 or 30 or 31 or 34 or 37 or 39 or 41 or 42 or 45 or 46 or 47 or 48 or 50 or 53 or 54 or 55;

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
            27 => new Color(0.14f, 0.2f, 0.36f),
            28 => new Color(0.94f, 0.94f, 0.9f),
            29 => new Color(0.28f, 0.4f, 0.58f),
            30 => new Color(0.88f, 0.8f, 0.18f),
            31 => new Color(0.4f, 0.46f, 0.4f),
            32 => new Color(0.2f, 0.62f, 0.6f),
            33 => new Color(0.72f, 0.16f, 0.18f),
            34 => new Color(0.9f, 0.92f, 0.94f),
            35 => new Color(0.36f, 0.44f, 0.3f),
            36 => new Color(0.92f, 0.9f, 0.86f),
            37 => new Color(0.62f, 0.5f, 0.34f),
            38 => new Color(0.2f, 0.2f, 0.24f),
            39 => new Color(0.92f, 0.66f, 0.14f),
            40 => new Color(0.7f, 0.2f, 0.22f),
            >= 52 => GangColor(vest),
            >= 41 => EleventhColor(vest),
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
                case 27:
                    return t > 0.84f && w > -0.1f ? new Color(0.55f, 0.65f, 0.8f) : (t > 0.1f && t < 0.17f ? new Color(0.08f, 0.08f, 0.1f) : (w > 0.3f && w < 0.46f && t > 0.55f && t < 0.68f ? gold : main));
                case 28:
                    return t > 0.88f ? main.Darkened(0.1f) : (w > 0.2f && w < 0.5f ? (((int)(t * 11f) & 1) == 0 && w > 0.3f && w < 0.4f ? dark : main.Darkened(0.1f)) : main);
                case 29:
                    return w > 0.3f && w < 0.4f ? dark : (w > -0.3f && w < 0.1f && t > 0.3f && t < 0.46f ? new Color(0.12f, 0.12f, 0.14f) : (t > 0.1f && t < 0.16f ? dark : main));
                case 30:
                    return t > 0.42f && t < 0.5f ? new Color(0.78f, 0.8f, 0.78f) : (w > 0.28f && w < 0.4f ? dark : (t > 0.9f ? main.Darkened(0.2f) : main));
                case 31:
                    return w > -0.05f && t > 0.04f && t < 0.78f ? new Color(0.3f, 0.4f, 0.5f) : (t > 0.86f && w > -0.1f ? white.Darkened(0.2f) : main);
                case 32:
                    return ((int)(t * 9f) + (int)((w + 1f) * 5f)) % 3 == 0 ? new Color(0.92f, 0.45f, 0.58f) : (t > 0.88f ? main.Lightened(0.2f) : main);
                case 33:
                    return (w > 0.4f || w < -0.4f) ? white : (t > 0.46f && t < 0.58f ? white : main);
                case 34:
                    return t > 0.88f ? new Color(0.9f, 0.5f, 0.6f) : (w > 0.28f && w < 0.46f && t > 0.52f && t < 0.7f ? new Color(0.8f, 0.2f, 0.2f) : main);
                case 35:
                    return t > 0.9f ? main.Darkened(0.2f) : (w > -0.3f && t > 0.82f ? main.Lightened(0.2f) : (int)(t * 12f) % 4 == 0 && w > 0f ? main.Darkened(0.12f) : main);
                case 36:
                    return w > -0.2f && t > 0.05f && t < 0.92f ? ((((int)(t * 13f) * 7) + ((int)((w + 1f) * 6f) * 3)) % 11 == 0 ? new Color(0.68f, 0.14f, 0.14f) : (t > 0.84f ? white.Darkened(0.2f) : main)) : (w < -0.55f && t > 0.42f && t < 0.5f ? dark : default);
                case 37:
                    return t < 0.1f ? dark : (w > 0.24f && w < 0.36f ? dark.Lightened(0.1f) : (t > 0.9f ? main.Darkened(0.12f) : main));
                case 38:
                    return w > -0.2f && t > 0.06f && t < 0.9f ? (w > 0.24f && w < 0.34f && (int)(t * 10f) % 3 == 0 ? gold : (t > 0.84f ? white : main)) : default;
                case 39:
                    return t < 0.12f ? dark : (w > 0.3f && w < 0.44f ? main.Darkened(0.28f) : (t > 0.48f && t < 0.58f && w > -0.2f ? main.Darkened(0.14f) : main));
                case 40:
                    return t > 0.8f ? (((int)(w * 6f) & 1) == 0 ? main : main.Darkened(0.22f)) : (w > 0.2f && w < 0.5f && t > 0.38f ? (t > 0.45f && (int)(t * 16f) % 3 == 0 ? main.Darkened(0.25f) : main) : default);
                case >= 52:
                    return GangTorso(g, t, w, main, dark, white);
                case >= 41:
                    return EleventhTorso(g, t, w, main, dark, white);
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
            18 or 37 or 47 => l.Hip.Lerp(ankle, 0.82f),
            52 or 53 => l.Hip.Lerp(knee, 1.15f),
            15 or 21 or 39 or 43 or 49 => l.Hip.Lerp(knee, 1.15f),
            _ => l.Hip.Lerp(knee, 0.7f),
        };
        float width = g is 13 or 14 or 26 or 36 or 52 ? spec.ThighR * 1.1f : spec.ThighR * 1.9f;
        b.Begin();
        b.Capsule(l.Hip, end, spec.Waist + 0.9f, width, (t, w) =>
        {
            if (g is 13 or 14 or 26 or 36)
            {
                return w > -0.2f ? (t > 0.9f ? main.Darkened(0.2f) : main) : default;
            }

            if (g >= FirstGangGarment)
            {
                return GangSkirt(g, t, w, main);
            }

            if (g == 15 && w > 0.1f && w < 0.5f)
            {
                return default;
            }

            if (g == 18 && t > 0.92f)
            {
                return main.Lightened(0.1f);
            }

            if (g is 35 or 37 && t > 0.9f)
            {
                return main.Darkened(0.22f);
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
