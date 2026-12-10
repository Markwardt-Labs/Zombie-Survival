namespace Markwardt.ZombieSurvival;

/// <summary>Paints what a person hammers or stirs at when nothing else stands there: an anvil on a stump and a pot over embers on a crate.</summary>
public static class WorkStandArt
{
    private static readonly Dictionary<NpcIdlePose, ImageTexture> textures = [];

    /// <summary>Gets the texture of the work piece of a pose. Main thread only.</summary>
    public static Texture2D Texture(NpcIdlePose pose)
    {
        if (!textures.TryGetValue(pose, out ImageTexture? texture))
        {
            texture = Paint(pose).ToTexture();
            textures[pose] = texture;
        }

        return texture;
    }

    /// <summary>Paints the work piece of a pose, its foot on the bottom row.</summary>
    public static PixelCanvas Paint(NpcIdlePose pose)
        => pose == NpcIdlePose.Stir ? Pot() : Anvil();

    private static PixelCanvas Anvil()
    {
        PixelCanvas canvas = new(18, 20);
        Color wood = new(0.46f, 0.31f, 0.18f);
        Color iron = new(0.3f, 0.32f, 0.37f);

        // The stump, with its sawn top and two splits in the bark.
        canvas.Bevel(4, 9, 10, 10, wood);
        canvas.Rect(5, 9, 8, 1, new Color(0.7f, 0.55f, 0.34f));
        canvas.Line(7, 11, 7, 17, wood.Darkened(0.3f));
        canvas.Line(11, 12, 11, 16, wood.Darkened(0.3f));

        // Foot, waist and face of the anvil, the horn pointing at the worker.
        canvas.Rect(5, 7, 8, 2, iron.Darkened(0.2f));
        canvas.Rect(7, 5, 4, 2, iron.Darkened(0.3f));
        canvas.Rect(4, 2, 12, 3, iron);
        canvas.Rect(4, 2, 12, 1, new Color(0.7f, 0.73f, 0.78f));
        canvas.Rect(1, 3, 3, 1, iron.Lightened(0.2f));
        canvas.Outline(new Color(0.09f, 0.07f, 0.07f));
        return canvas;
    }

    private static PixelCanvas Pot()
    {
        PixelCanvas canvas = new(18, 24);
        Color wood = new(0.5f, 0.35f, 0.2f);
        Color iron = new(0.22f, 0.23f, 0.27f);

        // A crate to bring the pot up to the hands, a few embers under it.
        canvas.Bevel(3, 13, 12, 10, wood);
        canvas.Line(4, 14, 13, 21, wood.Darkened(0.28f));
        canvas.Rect(4, 11, 10, 2, new Color(0.34f, 0.3f, 0.28f));
        canvas.Rect(5, 11, 2, 1, new Color(0.95f, 0.5f, 0.15f));
        canvas.Rect(10, 11, 2, 1, new Color(0.9f, 0.34f, 0.1f));

        // The pot, its rim and what simmers in it.
        canvas.Bevel(3, 4, 12, 7, iron);
        canvas.Rect(2, 3, 14, 2, iron.Lightened(0.28f));
        canvas.Rect(4, 3, 10, 1, new Color(0.76f, 0.5f, 0.2f));
        canvas.Rect(6, 3, 2, 1, new Color(0.9f, 0.72f, 0.34f));
        canvas.Rect(2, 6, 1, 2, iron.Lightened(0.2f));
        canvas.Rect(15, 6, 1, 2, iron.Lightened(0.2f));
        canvas.Outline(new Color(0.09f, 0.07f, 0.07f));
        return canvas;
    }
}
