namespace Markwardt.ZombieSurvival;

/// <summary>Draws the water round the foot of something that stands in a flooded tunnel: the lowest pixels go under, with a pale line where the surface meets it.</summary>
public static class WaterlineArt
{
    /// <summary>How many pixels of a thing the water covers.</summary>
    public static readonly float Depth = 4f;

    private static readonly Color water = new(0.05f, 0.1f, 0.12f, 0.94f);

    private static readonly Color surface = new(0.34f, 0.5f, 0.56f, 0.8f);

    /// <summary>Draws the water over the span from <paramref name="left"/> to <paramref name="right"/> of a foot at the origin.</summary>
    public static void Draw(CanvasItem target, float left, float right)
    {
        target.DrawRect(new Rect2(left - 1f, -Depth, right - left + 2f, Depth + 1f), water);
        target.DrawRect(new Rect2(left, -Depth, right - left, 1f), surface);
        target.DrawRect(new Rect2(left - 4f, -Depth + 2f, 3f, 1f), surface);
        target.DrawRect(new Rect2(right + 1f, -Depth + 1f, 4f, 1f), surface);
    }

    /// <summary>Returns the left and right edge of what a texture paints in its lowest rows, from the middle of the texture; null when nothing stands there.</summary>
    public static (float Left, float Right)? Foot(Texture2D texture, bool flip)
    {
        using Image image = texture.GetImage();
        int left = image.GetWidth();
        int right = -1;
        for (int y = Math.Max(0, image.GetHeight() - (int)Depth - 1); y < image.GetHeight(); y++)
        {
            for (int x = 0; x < image.GetWidth(); x++)
            {
                if (image.GetPixel(x, y).A > 0.5f)
                {
                    left = Math.Min(left, x);
                    right = Math.Max(right, x + 1);
                }
            }
        }

        if (right < 0)
        {
            return null;
        }

        float middle = texture.GetWidth() / 2;
        return flip ? (texture.GetWidth() - right - middle, texture.GetWidth() - left - middle) : (left - middle, right - middle);
    }
}
