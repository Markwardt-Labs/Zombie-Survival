namespace Markwardt.ZombieSurvival;

/// <summary>Small layout helpers shared by the building painters.</summary>
internal static class FacadeLayout
{
    public static int Roll(int seed, int salt, int count)
        => FacadeCanvas.Hash(seed, salt, 4242) % count;

    /// <summary>Returns the centers of count equal slots between x0 and x1.</summary>
    public static int[] SlotCenters(int x0, int x1, int count)
    {
        int[] centers = new int[count];
        float slot = (x1 - x0) / (float)count;
        for (int i = 0; i < count; i++)
        {
            centers[i] = (int)MathF.Round(x0 + ((i + 0.5f) * slot));
        }

        return centers;
    }

    public static int Clamp(int value, int min, int max)
        => Math.Clamp(value, min, max);
}
