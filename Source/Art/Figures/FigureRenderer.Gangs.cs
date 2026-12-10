namespace Markwardt.ZombieSurvival;

internal sealed partial class FigureRenderer
{
    /// <summary>The first garment id of the hostile gangs: 52 butcher's smock, 53 oilskin coat, 54 prison jumpsuit, 55 sacking coat.</summary>
    public static readonly int FirstGangGarment = 52;

    private static readonly Color gangBlood = new(0.5f, 0.04f, 0.05f);

    private static Color GangColor(int vest)
        => vest switch
        {
            52 => new Color(0.86f, 0.82f, 0.74f),
            53 => new Color(0.93f, 0.7f, 0.1f),
            54 => new Color(0.9f, 0.43f, 0.08f),
            _ => new Color(0.46f, 0.34f, 0.19f),
        };

    private static Color GangTorso(int g, float t, float w, Color main, Color dark, Color white)
        => g switch
        {
            // A white smock gone brown, soaked red down the front, with a leather strap over the shoulder.
            52 => w > -0.15f && w < 0.55f && t < 0.62f && (((int)(t * 13f) * 7) + ((int)((w + 1f) * 7f) * 5)) % 4 != 0 ? gangBlood
                : w > -0.34f && w < -0.16f && t > 0.4f ? new Color(0.22f, 0.12f, 0.07f)
                : (((int)(t * 11f) * 3) + ((int)((w + 1f) * 5f) * 7)) % 13 == 0 ? gangBlood.Lightened(0.08f) : main,

            // Yellow oilskin with a storm flap, black toggles and a deep collar.
            53 => t > 0.86f ? main.Darkened(0.3f) : w > 0.26f && w < 0.46f ? ((int)(t * 12f) % 3 == 0 ? new Color(0.1f, 0.1f, 0.12f) : main.Darkened(0.14f)) : w < -0.45f ? main.Darkened(0.2f) : main,

            // Prison orange with a zip, a stencilled number patch and a canvas belt.
            54 => t > 0.22f && t < 0.3f ? new Color(0.2f, 0.18f, 0.14f)
                : w > 0.02f && w < 0.56f && t > 0.54f && t < 0.76f ? ((int)(w * 14f) % 2 == 0 && t > 0.59f && t < 0.71f ? new Color(0.12f, 0.12f, 0.14f) : white)
                : w > -0.2f && w < -0.08f ? dark : main,

            // Sacking tied with twine, patched, with straw sticking out at the neck and waist.
            _ => (t > 0.9f || t < 0.12f) && (int)((w + 1f) * 9f) % 2 == 0 ? new Color(0.9f, 0.76f, 0.34f)
                : t > 0.26f && t < 0.34f ? new Color(0.78f, 0.66f, 0.42f)
                : w > -0.5f && w < -0.1f && t > 0.46f && t < 0.68f ? new Color(0.36f, 0.4f, 0.24f)
                : w > 0.1f && w < 0.44f && t > 0.6f && t < 0.8f ? new Color(0.56f, 0.2f, 0.16f)
                : ((int)(t * 16f) + (int)((w + 1f) * 7f)) % 2 == 0 ? main : main.Darkened(0.12f),
        };

    private static Color GangSkirt(int g, float t, float w, Color main)
        => g switch
        {
            // Only the apron of the smock hangs in front, red at the hem.
            52 => w > -0.2f ? (t > 0.55f && (int)((w + 1f) * 8f) % 3 != 0 ? gangBlood : t > 0.9f ? main.Darkened(0.25f) : main) : default,
            53 => t > 0.9f ? main.Darkened(0.25f) : w > 0.3f && w < 0.4f ? main.Darkened(0.14f) : main,

            // A ragged hem of sacking and straw.
            _ => t > 0.86f ? ((int)((w + 1f) * 7f) % 2 == 0 ? new Color(0.9f, 0.76f, 0.34f) : default) : t > 0.4f && w > 0.1f && w < 0.5f && t < 0.66f ? new Color(0.3f, 0.34f, 0.2f) : main,
        };

    // A fisher's sou'wester: a low crown, a short front brim and a long tail down the back of the neck.
    private static Color? SouwesterPixel(float u, float v, Color shell)
    {
        float dome = Sq((u + 0.4f) / 5.6f) + Sq((v + 1.4f) / 4.8f);
        bool front = u > 1f && u < 7.6f && v > -2.4f + ((u - 1f) * 0.14f) && v < -1f + ((u - 1f) * 0.22f);
        bool tail = u < -2f && u > -8f && v > -1.4f && v < 3.6f && v < -u - 2f && v > (-u * 0.55f) - 3.6f;
        if (tail)
        {
            return shell.Darkened(v > 1.4f ? 0.24f : 0.14f);
        }

        if (front)
        {
            return shell.Darkened(0.2f);
        }

        if (dome > 1f || v > -1.2f)
        {
            return null;
        }

        return v > -2.2f ? shell.Darkened(0.3f) : u > -1.4f && u < 0f ? shell.Lightened(0.22f) : shell;
    }

    // A sack pulled over the head and tied at the throat: two ragged eye holes and a stitched mouth.
    private static Color? SackHoodPixel(float u, float v, Color shell)
    {
        float head = Sq((u - 0.2f) / 6.2f) + Sq((v - 0.1f) / 6.6f);
        bool peak = v < -5.2f && v > -8.4f && u > -4.6f && u < -1f && v > -8.4f + MathF.Abs(u + 2.8f) * 1.6f;
        bool twine = v > 4.6f && v < 6f && u > -3.8f && u < 3.6f;
        if (twine)
        {
            return new Color(0.4f, 0.26f, 0.14f);
        }

        if (head > 1f && !peak)
        {
            return null;
        }

        bool eye = v > -1.4f && v < 0.6f && ((u > 0f && u < 1.6f) || (u > 3f && u < 4.6f));
        if (eye)
        {
            return new Color(0.07f, 0.05f, 0.04f);
        }

        bool mouth = u > 0.2f && u < 4.8f && v > 2.2f && v < 3.2f;
        bool stitch = u > 0.2f && u < 4.8f && v > 1.4f && v < 4f && (int)MathF.Floor(u * 1.1f) % 2 == 0;
        if (mouth || stitch)
        {
            return new Color(0.24f, 0.14f, 0.1f);
        }

        return (int)(MathF.Floor(u * 1.2f) + MathF.Floor(v * 1.2f)) % 2 == 0 ? shell : shell.Darkened(0.13f);
    }
}
