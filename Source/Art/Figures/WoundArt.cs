namespace Markwardt.ZombieSurvival;

/// <summary>The wounds that show on a zombie as its health drops: up to three small blood marks laid over the torso and limbs, chosen from the zombie's seed. They are drawn as separate sprites over the figure, so no new figure frames exist and only <see cref="Variants"/> small textures are ever cached.</summary>
public static class WoundArt
{
    /// <summary>The number of different wound textures.</summary>
    public static readonly int Variants = 6;

    /// <summary>The most wounds shown at once, reached at the last stage.</summary>
    public static readonly int MostMarks = 3;

    /// <summary>The most pixels a mark follows the torso away from where it sits on the idle pose, so a wild frame never throws a mark off the body.</summary>
    public static readonly float MaxDrift = 3f;

    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Texture2D, BodyBox> boxes = [];

    private static readonly Color blood = new(0.62f, 0.08f, 0.1f);

    private static readonly Color dark = new(0.32f, 0.04f, 0.07f);

    private static readonly Color wet = new(0.86f, 0.22f, 0.2f);

    /// <summary>Returns how wounded a zombie looks for its share of health left: 0 for unhurt or nearly so, then 1, 2 and 3 as it falls under three quarters, a half and a quarter.</summary>
    public static int Stage(float healthFraction) => healthFraction switch
    {
        > 0.75f => 0,
        > 0.5f => 1,
        > 0.25f => 2,
        _ => 3,
    };

    /// <summary>Returns the marks a stage shows for a seed. Each stage keeps the marks of the one before and adds one, and the same seed always gives the same marks. X is the share of the width of the torso band from its back edge and Y the share of the height of the figure up from its feet, so a mark lies on the body whatever the pose. <see cref="BodyOf"/> gives the box they are measured in.</summary>
    public static IReadOnlyList<(int Variant, float X, float Y)> Marks(int seed, int stage)
    {
        int count = Math.Clamp(stage, 0, MostMarks);
        List<(int, float, float)> marks = [];
        uint state = (uint)seed * 2654435761u;
        for (int i = 0; i < count; i++)
        {
            state = (state * 1664525u) + 1013904223u;
            int variant = (int)((state >> 8) % (uint)Variants);
            state = (state * 1664525u) + 1013904223u;
            float x = 0.08f + (((state >> 8) % 100) / 100f * 0.5f);
            state = (state * 1664525u) + 1013904223u;
            float y = 0.28f + (((state >> 8) % 100) / 100f * 0.4f);
            marks.Add((variant, x, y));
        }

        return marks;
    }

    /// <summary>Measures a figure frame facing right: the left edge and width of its torso band (the rows between a third and two thirds of the way down) and its top and bottom rows, as pixels of the frame.</summary>
    public static (float Left, float Span, float Top, float Bottom) BodyOf(Image frame)
    {
        int top = frame.GetHeight();
        int bottom = -1;
        for (int y = 0; y < frame.GetHeight(); y++)
        {
            for (int x = 0; x < frame.GetWidth(); x++)
            {
                if (frame.GetPixel(x, y).A > 0.5f)
                {
                    top = Math.Min(top, y);
                    bottom = Math.Max(bottom, y);
                    break;
                }
            }
        }

        if (bottom < 0)
        {
            return (0f, frame.GetWidth(), 0f, frame.GetHeight());
        }

        float height = bottom - top + 1;
        int from = (int)(top + (height / 3f));
        int to = (int)(top + (height * 2f / 3f));
        int left = frame.GetWidth();
        int right = 0;
        for (int y = from; y <= to; y++)
        {
            for (int x = 0; x < frame.GetWidth(); x++)
            {
                if (frame.GetPixel(x, y).A > 0.5f)
                {
                    left = Math.Min(left, x);
                    right = Math.Max(right, x);
                }
            }
        }

        return (left, Math.Max(4, right - left + 1), top, bottom + 1);
    }

    /// <summary>Measures a figure frame like <see cref="BodyOf"/> and remembers it per texture, so a walk or attack frame is read from its pixels once. Main thread only.</summary>
    public static (float Left, float Span, float Top, float Bottom) BodyOfFrame(Texture2D frame)
    {
        if (!boxes.TryGetValue(frame, out BodyBox? box))
        {
            Image image = frame.GetImage();
            box = new BodyBox(BodyOf(image), image);
            boxes.Add(frame, box);
        }

        return box.Value;
    }

    /// <summary>Moves a mark point (in pixels of a frame facing right) onto the body shown in that frame: the nearest pixel that is solid with solid pixels around it, so a mark never floats in the air beside a thin build or an outstretched arm. A point already on the body stays. Main thread only.</summary>
    public static Vector2 Snap(Texture2D frame, Vector2 point)
    {
        BodyOfFrame(frame);
        return boxes.TryGetValue(frame, out BodyBox? box) ? Snap(box.Image, point) : point;
    }

    /// <summary>Moves a point onto the nearest pixel of an image that is solid with solid pixels at least two (or, failing that, one) pixels around it, searching up to <see cref="SnapReach"/> pixels; the point itself when there is none.</summary>
    public static Vector2 Snap(Image frame, Vector2 point)
    {
        for (int margin = 2; margin >= 1; margin--)
        {
            Vector2? found = null;
            float best = float.MaxValue;
            int cx = (int)MathF.Round(point.X);
            int cy = (int)MathF.Round(point.Y);
            for (int y = cy - SnapReach; y <= cy + SnapReach; y++)
            {
                for (int x = cx - SnapReach; x <= cx + SnapReach; x++)
                {
                    float distance = ((x - point.X) * (x - point.X)) + ((y - point.Y) * (y - point.Y));
                    if (distance < best && Solid(frame, x, y, margin))
                    {
                        best = distance;
                        found = new Vector2(x, y);
                    }
                }
            }

            if (found is { } result)
            {
                return result;
            }
        }

        return point;
    }

    /// <summary>The most pixels <see cref="Snap(Image, Vector2)"/> moves a mark.</summary>
    public static readonly int SnapReach = 9;

    private static bool Solid(Image frame, int x, int y, int margin)
    {
        for (int dy = -margin; dy <= margin; dy++)
        {
            for (int dx = -margin; dx <= margin; dx++)
            {
                int px = x + dx;
                int py = y + dy;
                if (px < 0 || py < 0 || px >= frame.GetWidth() || py >= frame.GetHeight() || frame.GetPixel(px, py).A < 0.5f)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private sealed record BodyBox((float Left, float Span, float Top, float Bottom) Value, Image Image);

    /// <summary>Returns the size of a wound texture.</summary>
    public static Vector2I SizeOf(int variant)
        => (variant % 3) switch { 0 => new Vector2I(5, 5), 1 => new Vector2I(7, 7), _ => new Vector2I(6, 9) };

    /// <summary>Paints one wound: a spot of blood, a slash or a drip, with a wet highlight on the upper left and no outline.</summary>
    public static PixelCanvas Paint(int variant)
    {
        Vector2I size = SizeOf(variant);
        PixelCanvas c = new(size.X, size.Y);
        int w = size.X;
        int h = size.Y;
        switch (variant % 3)
        {
            case 0:
                c.Rect(1, 1, 3, 3, blood);
                c.Rect(0, 2, 5, 1, blood);
                c.Rect(2, 0, 1, 5, blood);
                c.Set(2, 2, dark);
                c.Set(1, 1, wet);
                break;
            case 1:
                c.Line(1, 1, w - 2, h - 2, dark, 1);
                c.Line(2, 1, w - 2, h - 3, blood, 1);
                c.Line(1, 3, w - 3, h - 2, blood, 1);
                c.Set(1, 1, wet);
                c.Set(w - 2, h - 2, dark);
                break;
            default:
                c.Rect(1, 0, 4, 3, blood);
                c.Rect(0, 1, 6, 1, blood);
                c.Rect(2, 3, 2, h - 5, blood);
                c.Set(3, h - 2, dark);
                c.Set(2, h - 1, blood);
                c.Set(1, 0, wet);
                c.Set(2, 1, dark);
                break;
        }

        if (variant >= 3)
        {
            c.Set(w - 1, 0, dark);
            c.Set(0, h - 1, dark);
        }

        return c;
    }
}
