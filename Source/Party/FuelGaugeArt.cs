namespace Markwardt.ZombieSurvival;

/// <summary>Paints the small fuel parts of a car: the dash dial seen through the windshield and the jerry can that stands on the rear deck.</summary>
public static class FuelGaugeArt
{
    private static readonly Dictionary<int, ImageTexture> dials = [];

    private static ImageTexture? can;

    /// <summary>Where the centre of the dial sits in the pixels of the car sprite, which faces right.</summary>
    public static readonly Vector2 DialSpot = new(41.5f, 8.5f);

    /// <summary>Where the centre of the jerry can sits in the pixels of the car sprite, which faces right.</summary>
    public static readonly Vector2 CanSpot = new(8f, 5.5f);

    /// <summary>Returns the dial for a gauge stage, painted the first time: a dark face with a red zone on the left, a needle and a lit rim.</summary>
    public static ImageTexture Dial(int stage)
    {
        stage = Math.Clamp(stage, 0, FuelGauge.MaxStage);
        if (!dials.TryGetValue(stage, out ImageTexture? texture))
        {
            texture = PaintDial(stage).ToTexture();
            dials[stage] = texture;
        }

        return texture;
    }

    /// <summary>Returns the sprite of a red jerry can with a pale cap, painted the first time.</summary>
    public static ImageTexture Can()
        => can ??= PaintCan().ToTexture();

    /// <summary>Paints the dial of a gauge stage for sheets and tests.</summary>
    public static PixelCanvas PaintDial(int stage)
    {
        PixelCanvas canvas = new(7, 5);
        Color face = new(0.06f, 0.07f, 0.07f);
        canvas.Rect(0, 0, 7, 5, new Color(0.62f, 0.64f, 0.66f));
        canvas.Rect(1, 1, 5, 3, face);
        canvas.Put(1, 3, new Color(0.85f, 0.18f, 0.12f));
        canvas.Put(2, 3, new Color(0.85f, 0.18f, 0.12f));
        canvas.Put(5, 3, new Color(0.35f, 0.75f, 0.3f));
        Color needle = stage <= 1 ? new Color(1f, 0.55f, 0.2f) : new Color(0.95f, 0.95f, 0.85f);
        switch (stage)
        {
            case 0:
                canvas.Put(1, 2, needle);
                canvas.Put(2, 3, needle);
                break;
            case 1:
                canvas.Put(2, 2, needle);
                canvas.Put(3, 3, needle);
                break;
            case 2:
                canvas.Put(3, 1, needle);
                canvas.Put(3, 2, needle);
                canvas.Put(3, 3, needle);
                break;
            default:
                canvas.Put(5, 2, needle);
                canvas.Put(4, 3, needle);
                break;
        }

        return canvas;
    }

    /// <summary>Paints the jerry can.</summary>
    public static PixelCanvas PaintCan()
    {
        PixelCanvas canvas = new(7, 8);
        Color red = new(0.72f, 0.14f, 0.1f);
        canvas.Bevel(1, 2, 5, 5, red, 0.3f, 0.35f);
        canvas.Rect(2, 1, 2, 1, new Color(0.75f, 0.72f, 0.6f));
        canvas.Rect(4, 1, 2, 1, red.Darkened(0.3f));
        canvas.Rect(2, 4, 3, 1, red.Darkened(0.35f));
        canvas.Outline(new Color(0.05f, 0.04f, 0.04f));
        return canvas;
    }
}
