namespace Markwardt.ZombieSurvival;

/// <summary>Paints what lies round a body: the pools under it and the things that slipped from it. There are only a few dozen small pictures, cached for the whole session.</summary>
public static class CorpseArt
{
    private static readonly Dictionary<int, ImageTexture> pools = [];

    private static readonly Dictionary<CorpseLitter, ImageTexture> litter = [];

    /// <summary>Gets the texture of a pool of a kind, shape and stage (1 to 3). Main thread only.</summary>
    public static Texture2D Pool(PoolKind kind, int shape, int stage)
    {
        int key = ((int)kind * 100) + (shape * 10) + stage;
        if (!pools.TryGetValue(key, out ImageTexture? texture))
        {
            texture = PaintPool(kind, shape, stage).ToTexture();
            pools[key] = texture;
        }

        return texture;
    }

    /// <summary>Gets the texture of a piece of litter. Main thread only.</summary>
    public static Texture2D Litter(CorpseLitter kind)
    {
        if (!litter.TryGetValue(kind, out ImageTexture? texture))
        {
            texture = PaintLitter(kind).ToTexture();
            litter[kind] = texture;
        }

        return texture;
    }

    /// <summary>Paints a flat, ragged pool that is wider at each stage and grows from the same shape.</summary>
    public static PixelCanvas PaintPool(PoolKind kind, int shape, int stage)
    {
        int step = Math.Clamp(stage, 1, 3);
        int width = 10 + (step * 8);
        int height = 3 + step;
        (Color body, Color edge, Color shine) = kind switch
        {
            PoolKind.Ooze => (new Color(0.38f, 0.52f, 0.12f, 0.85f), new Color(0.26f, 0.36f, 0.08f, 0.75f), new Color(0.66f, 0.78f, 0.3f, 0.9f)),
            PoolKind.Water => (new Color(0.16f, 0.3f, 0.38f, 0.65f), new Color(0.12f, 0.22f, 0.28f, 0.5f), new Color(0.6f, 0.78f, 0.86f, 0.75f)),
            PoolKind.Ash => (new Color(0.09f, 0.08f, 0.08f, 0.82f), new Color(0.2f, 0.17f, 0.15f, 0.6f), new Color(0.46f, 0.42f, 0.38f, 0.75f)),
            _ => (new Color(0.4f, 0.03f, 0.05f, 0.9f), new Color(0.28f, 0.02f, 0.04f, 0.8f), new Color(0.66f, 0.12f, 0.12f, 0.95f)),
        };
        PixelCanvas canvas = new(width + 6, height + 2);
        float cx = (width + 6) / 2f;
        float cy = (height + 2) / 2f;
        for (int y = 0; y < canvas.Height; y++)
        {
            for (int x = 0; x < canvas.Width; x++)
            {
                float dx = (x + 0.5f - cx) / (width / 2f);
                float dy = (y + 0.5f - cy) / (height / 2f);
                float wave = FigureMath.Hash(shape + 5, (x - (int)cx) / 3, y > cy ? 1 : 0);
                float d = MathF.Sqrt((dx * dx) + (dy * dy)) - ((wave - 0.5f) * 0.45f);
                if (d <= 1f)
                {
                    canvas.Set(x, y, d > 0.72f ? edge : body);
                }
            }
        }

        // A drop or two thrown clear of the edge, and the wet highlight.
        for (int i = 0; i < step; i++)
        {
            int x = (int)(FigureMath.Hash(shape, i, 3) * (canvas.Width - 2));
            int y = (int)(FigureMath.Hash(shape, i, 7) * (canvas.Height - 1));
            canvas.Set(x, y, edge);
        }

        int glint = (int)(cx - (width * 0.24f) + (FigureMath.Hash(shape, 9, 1) * width * 0.4f));
        canvas.Set(glint, (int)cy - 1, shine);
        canvas.Set(glint + 1, (int)cy - 1, shine);
        return canvas;
    }

    /// <summary>Paints a piece of litter with a dark outline.</summary>
    public static PixelCanvas PaintLitter(CorpseLitter kind)
    {
        PixelCanvas c = new(11, 8);
        Color dark = new(0.1f, 0.08f, 0.09f);
        void Block(int x, int y, int w, int h, Color color)
        {
            c.Rect(x - 1, y, w + 2, h, dark);
            c.Rect(x, y - 1, w, h + 2, dark);
            c.Rect(x, y, w, h, color);
        }

        switch (kind)
        {
            case CorpseLitter.Shoe:
                Block(2, 3, 3, 3, new Color(0.55f, 0.32f, 0.2f));
                Block(4, 5, 5, 1, new Color(0.55f, 0.32f, 0.2f));
                c.Set(3, 3, new Color(0.85f, 0.8f, 0.7f));
                break;
            case CorpseLitter.Glasses:
                Block(1, 4, 3, 2, new Color(0.66f, 0.86f, 0.94f));
                Block(6, 4, 3, 2, new Color(0.66f, 0.86f, 0.94f));
                c.Rect(4, 4, 2, 1, new Color(0.2f, 0.18f, 0.2f));
                c.Set(2, 4, Colors.White);
                break;
            case CorpseLitter.Keys:
                Block(2, 3, 3, 3, new Color(0.78f, 0.68f, 0.3f));
                c.Set(3, 4, dark);
                c.Line(5, 5, 9, 5, new Color(0.82f, 0.84f, 0.88f));
                c.Line(5, 4, 8, 3, new Color(0.62f, 0.64f, 0.7f));
                c.Set(8, 6, new Color(0.82f, 0.84f, 0.88f));
                break;
            case CorpseLitter.Wallet:
                Block(2, 4, 6, 3, new Color(0.46f, 0.26f, 0.14f));
                c.Rect(3, 3, 4, 1, new Color(0.46f, 0.7f, 0.42f));
                c.Rect(2, 5, 6, 1, new Color(0.62f, 0.38f, 0.2f));
                break;
            case CorpseLitter.Phone:
                Block(3, 3, 5, 3, new Color(0.18f, 0.24f, 0.34f));
                c.Line(3, 3, 7, 5, new Color(0.7f, 0.86f, 1f));
                c.Set(5, 3, new Color(0.7f, 0.86f, 1f));
                break;
            case CorpseLitter.Photo:
                Block(2, 2, 6, 5, new Color(0.94f, 0.92f, 0.86f));
                c.Rect(3, 3, 4, 3, new Color(0.46f, 0.62f, 0.8f));
                c.Rect(4, 4, 2, 2, new Color(0.84f, 0.62f, 0.5f));
                break;
            case CorpseLitter.LunchTin:
                Block(2, 3, 7, 4, new Color(0.3f, 0.46f, 0.72f));
                c.Rect(4, 1, 3, 1, dark);
                c.Rect(2, 3, 7, 1, new Color(0.54f, 0.7f, 0.92f));
                c.Set(5, 4, new Color(0.92f, 0.9f, 0.8f));
                break;
            case CorpseLitter.DogTags:
                c.Line(1, 2, 5, 5, new Color(0.62f, 0.64f, 0.7f));
                c.Line(9, 2, 5, 5, new Color(0.46f, 0.48f, 0.54f));
                Block(3, 5, 2, 2, new Color(0.86f, 0.88f, 0.92f));
                Block(6, 5, 2, 2, new Color(0.7f, 0.72f, 0.78f));
                break;
            case CorpseLitter.Badge:
                Block(4, 2, 3, 4, new Color(0.9f, 0.74f, 0.24f));
                c.Rect(3, 3, 5, 2, new Color(0.9f, 0.74f, 0.24f));
                c.Set(5, 3, new Color(0.2f, 0.3f, 0.6f));
                c.Set(4, 2, new Color(1f, 0.94f, 0.6f));
                break;
            case CorpseLitter.Pills:
                Block(2, 4, 5, 3, new Color(0.92f, 0.56f, 0.12f));
                Block(7, 4, 1, 3, new Color(0.92f, 0.92f, 0.9f));
                c.Rect(3, 4, 2, 3, new Color(0.94f, 0.92f, 0.84f));
                c.Set(9, 6, new Color(0.96f, 0.96f, 0.96f));
                break;
            case CorpseLitter.Flowers:
                c.Line(2, 6, 7, 4, new Color(0.3f, 0.5f, 0.24f));
                c.Line(2, 6, 7, 6, new Color(0.24f, 0.4f, 0.2f));
                Block(7, 3, 2, 2, new Color(0.9f, 0.86f, 0.82f));
                c.Rect(8, 5, 2, 2, new Color(0.84f, 0.4f, 0.5f));
                c.Set(6, 3, new Color(0.9f, 0.7f, 0.3f));
                break;
        }

        return c;
    }
}
