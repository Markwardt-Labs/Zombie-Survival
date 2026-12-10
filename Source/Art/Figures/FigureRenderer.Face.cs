namespace Markwardt.ZombieSurvival;

internal sealed partial class FigureRenderer
{
    // Facial hair is painted over the face before the eyes and mouth, so the mouth stays readable through a beard; zombies have none.
    private void DrawBeard(FigureBuffer b, float tilt, Vector2 c, float hs)
    {
        if (look.Beard == 0 || zombie)
        {
            return;
        }

        float cosT = MathF.Cos(tilt);
        float sinT = MathF.Sin(tilt);
        Vector2 lightLocal = FigureBuffer.Light.Rotated(-tilt);
        Color color = look.Beard == 1 ? hair.Mixed(skin, 0.5f) : hair;
        int rr = (int)MathF.Ceiling((spec.HeadRy + 9f) * hs);
        b.Begin();
        for (int y = (int)c.Y - rr; y <= (int)c.Y + rr; y++)
        {
            for (int x = (int)c.X - rr; x <= (int)c.X + rr; x++)
            {
                float px = x + 0.5f - c.X;
                float py = y + 0.5f - c.Y;
                float u = ((px * cosT) + (py * sinT)) / hs;
                float v = ((-px * sinT) + (py * cosT)) / hs;
                if (!BeardCovers(look.Beard, u, v))
                {
                    continue;
                }

                if (look.Beard == 1 && FigureMath.Hash(seed + 11, (int)MathF.Floor(u) + 30, (int)MathF.Floor(v) + 30) > 0.62f)
                {
                    continue;
                }

                Vector2 n = new((u + 0.8f) / 6f, (v - 2f) / 6f);
                float len = n.Length();
                float s = len < 0.01f ? 0.3f : n.Dot(lightLocal) / len * MathF.Min(1f, len * 1.4f);
                if (FigureMath.Hash(seed + 7, (int)MathF.Floor(u) + 20, (int)MathF.Floor(v) + 20) > 0.84f)
                {
                    s -= 0.5f;
                }

                b.Put(x, y, FigureBuffer.Tone(color, FigureBuffer.Level(s)));
            }
        }

        b.End(0.28f);
    }

    private static bool BeardCovers(int kind, float u, float v)
    {
        bool jaw = Sq((u - 0.8f) / 4f) + Sq((v - 1.5f) / 4.1f) <= 1f;
        bool mustache = Sq((u - 3.5f) / 1.8f) + Sq((v - 1.9f) / 0.8f) <= 1f;
        return kind switch
        {
            1 => jaw && v > 1.7f && u > -0.6f,
            2 => Sq((u - 3.1f) / 1.8f) + Sq((v - 4.4f) / 1.9f) <= 1f && v > 3.2f,
            3 => mustache,
            6 => (Sq((u - 0.6f) / 4.5f) + Sq((v - 3.7f) / 3.9f) <= 1f && v > 1.6f && u > -2.4f) || (Sq((u - 1.8f) / 2.6f) + Sq((v - 7.4f) / 3.6f) <= 1f) || (u > -2.4f && u < 0.2f && v > 0f && v <= 1.8f) || mustache,
            7 => u > -2.4f && u < 2.8f && v > -0.6f && v < 4.8f && (u < 0.2f || v > 2.2f),
            4 => (jaw && v > 1.9f && u > -1.4f) || mustache,
            _ => (Sq((u - 0.6f) / 4.5f) + Sq((v - 3.7f) / 3.9f) <= 1f && v > 1.6f && u > -2.4f) || (u > -2.4f && u < 0.2f && v > 0f && v <= 1.8f) || mustache,
        };
    }
}
