namespace Markwardt.ZombieSurvival;

internal sealed partial class FigureRenderer
{
    // Round eight hair behind the head: twin buns (14), dreadlocks (15), a top knot (18) and a shag (19).
    private void DrawHairBackNinth(FigureBuffer b, FigurePose pose, int style, Func<float, float, Vector2> w, float s)
    {
        switch (style)
        {
            case 14:
                foreach (float v in new[] { -5.2f, -3.2f })
                {
                    Vector2 bun = w(-3.4f * s, v * s);
                    b.Capsule(bun, bun, 1.9f * s, 1.9f * s, (t, x) => x < -0.3f ? hair.Shadowed(0.15f) : hair);
                }

                break;
            case 15:
                for (int i = 0; i < 4; i++)
                {
                    Vector2 root = w((-1.6f - (i * 0.7f)) * s, (-2.2f + (i * 0.8f)) * s);
                    Vector2 end = w((-4.6f - (i * 0.5f) - (pose.HairSwing * (0.8f + (i * 0.3f)))) * s, (6f + (i * 1.2f)) * s);
                    int index = i;
                    b.Capsule(root, end, 1.2f * s, 0.9f * s, (t, x) => ((int)(t * 9f) + index & 1) == 0 ? hair.Shadowed(0.2f) : hair);
                }

                break;
            case 18:
                Vector2 knot = w(-0.8f * s, -6.6f * s);
                b.Capsule(knot, knot, 2.1f * s, 2f * s, (t, x) => x < -0.3f ? hair.Shadowed(0.15f) : hair);
                break;
            case 22:
                Vector2 curtain = w((-4.6f - (pose.HairSwing * 1.3f)) * s, 7.4f * s);
                b.Capsule(w(-3f * s, -1.4f * s), curtain, 2.6f * s, 2.2f * s, (t, x) => t > 0.55f && (int)((t * 14f) + (x * 4f)) % 4 == 0 ? hair.Shadowed(0.2f) : hair);
                break;
            case 23:
                Vector2 low = w(-4.8f * s, 1.8f * s);
                b.Capsule(low, low, 2.1f * s, 2.1f * s, (t, x) => x < -0.3f ? hair.Shadowed(0.16f) : hair);
                break;
            case 24:
                Vector2 high = w(-3.2f * s, -4.6f * s);
                b.Capsule(high, w((-7.4f - (pose.HairSwing * 1.6f)) * s, 1.6f * s), 2.2f * s, 1f * s, (t, x) => t > 0.4f && (int)((t * 12f) + (x * 3f)) % 3 == 0 ? hair.Shadowed(0.2f) : hair);
                b.Capsule(high, high, 1.1f * s, 1.1f * s, (t, x) => look.Shirt.Shadowed(0.1f).Lightened(0.2f));
                break;
            case 27:
                Vector2 fall = w((-4.2f - pose.HairSwing) * s, 5.6f * s);
                b.Capsule(w(-3f * s, -1.6f * s), fall, 2.5f * s, 1.8f * s, (t, x) => t > 0.5f && (int)((t * 12f) + (x * 4f)) % 4 == 0 ? hair.Shadowed(0.2f) : hair);
                break;
            default:
                Vector2 end2 = w((-4.2f - (pose.HairSwing * 1.2f)) * s, 4.6f * s);
                b.Capsule(w(-3f * s, -2f * s), end2, 2.7f * s, 2.3f * s, (t, x) => t > 0.5f && (int)((t * 12f) + (x * 4f)) % 3 == 0 ? hair.Shadowed(0.2f) : hair);
                break;
        }
    }

    // Round ten front hair: a cropped pixie with a short fringe (20), a flat top (21), long hair with full bangs (22) and a cap of hair over a low bun (23).
    private static bool HairCoversTenth(int style, float u, float v, bool cap)
    {
        switch (style)
        {
            case 20:
                bool pixie = Sq((u - 1.4f) / 2.6f) + Sq((v + 1.8f) / 1.3f) <= 1f && v < -0.9f;
                return (cap && (u > -3.4f || v < -2.2f)) || pixie;
            case 21:
                return cap || (u > -3.6f && u < 3.4f && v < -2.4f && v > -8.1f);
            case 22:
                bool bangs = Sq((u - 1.2f) / 4.4f) + Sq((v + 0.6f) / 2.4f) <= 1f && v < 0.4f && u > -2f;
                return cap || bangs;
            case 25:
                // Rows braided to the scalp: stripes of skin between them.
                return cap;
            case 26:
                bool spikes = u > -4.4f && u < 3.6f && v < -3.6f && v > -6.4f - (2.2f * (1f - MathF.Abs(((u + 20f) % 2.2f / 1.1f) - 1f)));
                return cap || spikes;
            case 27:
                bool lock27 = Sq((u - 2.9f) / 1.3f) + Sq((v + 0.2f) / 3.2f) <= 1f && u > 2.1f && v < 2.2f;
                return (cap && !(u > 0.6f && u < 2.1f && v > -3.8f)) || lock27;
            default:
                return cap;
        }
    }

    // Round eight front hair: a side swept fringe (16) and an undercut with shaved sides (17).
    private static bool HairCoversNinth(int style, float u, float v, bool cap, ref bool shaved)
    {
        if (style == 16)
        {
            bool fringe = Sq((u - 2.4f) / 3.2f) + Sq((v + 1.6f) / 1.7f) <= 1f && v < -0.6f;
            return cap || fringe;
        }

        if (style == 19)
        {
            return cap;
        }

        if (style == 25 && cap)
        {
            shaved = (int)MathF.Floor((v + 20f) * 0.85f) % 2 == 0;
            return true;
        }

        if (style >= 20)
        {
            return HairCoversTenth(style, u, v, cap);
        }

        if (cap && (u < -2.8f || v > -2.4f))
        {
            shaved = true;
            return true;
        }

        return cap;
    }

    // Round eight hats, drawn as stamped rows like the older ones: 21 fur ushanka, 22 sun visor, 23 fedora, 24 turban, 25 welding mask pushed up, 26 cowboy hat.
    private void DrawNinthAccessory(FigureBuffer b, Func<float, float, Vector2> w, Action<float, float, float, Color> row)
    {
        switch (look.Accessory)
        {
            case 21:
                Color fur = new(0.52f, 0.4f, 0.3f);
                row(-6.5f, -2.4f, 1.6f, fur.Lightened(0.16f));
                row(-5.6f, -4.4f, 4f, fur);
                row(-4.6f, -5f, 4.6f, fur.Shadowed(0.08f));
                row(-3.7f, -5.2f, 4.8f, fur.Shadowed(0.22f));
                b.Stamp(w(-4.6f, -2.6f), fur.Shadowed(0.2f));
                b.Stamp(w(-4.8f, -1.6f), fur.Shadowed(0.3f));
                b.Stamp(w(3.9f, -2.8f), fur.Shadowed(0.2f));
                break;
            case 22:
                Color band = new(0.92f, 0.92f, 0.88f);
                Color visor = new(0.24f, 0.5f, 0.78f);
                row(-4.4f, -4.4f, 4.2f, band);
                row(-3.7f, -4.6f, 4.6f, band.Shadowed(0.18f));
                row(-3.0f, 1.5f, 8f, visor);
                break;
            case 23:
                Color felt = new(0.46f, 0.36f, 0.28f);
                row(-6.5f, -2.2f, 1.8f, felt.Lightened(0.12f));
                row(-5.6f, -3.6f, 3.6f, felt);
                row(-4.7f, -4.2f, 4f, new Color(0.18f, 0.14f, 0.12f));
                row(-3.9f, -6.4f, 7.6f, felt.Shadowed(0.15f));
                row(-3.2f, -5.6f, 6.6f, felt.Shadowed(0.4f));
                break;
            case 24:
                Color wrap = new(0.9f, 0.84f, 0.7f);
                row(-6.6f, -2.8f, 1.8f, wrap.Lightened(0.1f));
                row(-5.8f, -4.4f, 4.2f, wrap);
                row(-4.9f, -5.2f, 4.8f, wrap.Shadowed(0.1f));
                row(-4.0f, -5.4f, 5f, wrap.Shadowed(0.22f));
                row(-3.2f, -5.2f, 4.6f, wrap.Shadowed(0.36f));
                b.Stamp(w(2.2f, -5.5f), new Color(0.74f, 0.22f, 0.2f));
                break;
            case 25:
                Color shell = new(0.32f, 0.34f, 0.4f);
                row(-4.8f, -4f, 4.6f, shell.Lightened(0.1f));
                row(-4.0f, -4.4f, 5f, shell);
                row(-3.2f, -4.4f, 5f, shell.Shadowed(0.3f));
                row(-4.0f, 0.8f, 3.2f, new Color(0.5f, 0.74f, 0.6f));
                break;
            default:
                Color hat = new(0.7f, 0.56f, 0.34f);
                row(-6.5f, -2f, 1.6f, hat.Lightened(0.14f));
                row(-5.6f, -3.4f, 3.4f, hat);
                row(-4.7f, -3.8f, 3.8f, new Color(0.4f, 0.24f, 0.16f));
                row(-3.9f, -8.6f, 9.2f, hat.Shadowed(0.15f));
                row(-3.2f, -7.4f, 8f, hat.Shadowed(0.4f));
                break;
        }
    }
}
