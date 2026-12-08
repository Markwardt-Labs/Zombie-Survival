namespace Markwardt.ZombieSurvival;

/// <summary>Where a small sprite stands: the lowest row that has a pixel in any of its frames and the columns it touches in that row, measured from the painted frames so a bird or an animated roof sprite can be put with its feet exactly on a roof line.</summary>
/// <param name="Width">The width of the sprite.</param>
/// <param name="Height">The height of the sprite.</param>
/// <param name="First">The first column with a pixel in the feet row.</param>
/// <param name="Last">The last column with a pixel in the feet row.</param>
/// <param name="FeetRow">The lowest row with a pixel.</param>
public readonly record struct SpriteFoot(int Width, int Height, int First, int Last, int FeetRow)
{
    /// <summary>Measures the feet of a sprite from the images of its frames.</summary>
    public static SpriteFoot Of(IReadOnlyList<Image> frames)
    {
        int width = frames[0].GetWidth();
        int height = frames[0].GetHeight();
        int feet = -1;
        foreach (Image frame in frames)
        {
            for (int y = height - 1; y > feet; y--)
            {
                if (Enumerable.Range(0, width).Any(x => frame.GetPixel(x, y).A > 0.5f))
                {
                    feet = y;
                    break;
                }
            }
        }

        int first = width;
        int last = -1;
        foreach (Image frame in frames)
        {
            for (int x = 0; x < width; x++)
            {
                if (feet >= 0 && frame.GetPixel(x, feet).A > 0.5f)
                {
                    first = Math.Min(first, x);
                    last = Math.Max(last, x);
                }
            }
        }

        return new SpriteFoot(width, height, Math.Min(first, last), last, Math.Max(feet, 0));
    }

    /// <summary>Returns the first and last foot column of the sprite as drawn, mirrored when it is flipped.</summary>
    public (int First, int Last) Facing(bool flip)
        => flip ? (Width - 1 - Last, Width - 1 - First) : (First, Last);
}
