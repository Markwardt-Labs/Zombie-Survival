namespace Markwardt.ZombieSurvival;

/// <summary>Lays out the flames of a burning patch of ground and the puffs of a smoke cloud, so each is as wide as what it does.</summary>
public static class GroundFireRules
{
    /// <summary>The share of the burning radius the flames reach to either side.</summary>
    public static readonly float Reach = 0.92f;

    /// <summary>The depth of the burning oval on the ground as a share of its radius.</summary>
    public static readonly float Squash = 0.36f;

    /// <summary>How many tongues of flame stand on a patch.</summary>
    public static readonly int Tongues = 26;

    /// <summary>Returns where the tongues stand about the middle of a patch of a radius, spread evenly over its oval from the inside out.</summary>
    public static IReadOnlyList<Vector2> Spots(int seed, float radius)
    {
        List<Vector2> spots = new(Tongues);
        float turn = FigureMath.Hash(seed, 0, 41) * MathF.Tau;
        for (int i = 0; i < Tongues; i++)
        {
            // The golden angle keeps neighbours apart however few there are.
            float angle = turn + (i * 2.39996f);
            float reach = MathF.Sqrt((i + 0.5f) / Tongues) * Reach * radius;
            spots.Add(new Vector2(MathF.Round(MathF.Cos(angle) * reach), MathF.Round(MathF.Sin(angle) * reach * Squash)));
        }

        return spots;
    }

    /// <summary>Returns the middle and the half width of each puff of a smoke cloud of a radius at an age: a heap that spreads out from where the bomb broke and churns slowly.</summary>
    public static IReadOnlyList<(Vector2 Center, float Size)> Puffs(float radius, float age)
    {
        float grow = Math.Clamp(age / 1.2f, 0.2f, 1f);
        List<(Vector2, float)> puffs = [];
        for (int i = 0; i < 17; i++)
        {
            float across = ((i * 0.618034f) % 1f * 2f) - 1f;
            float turn = (age * (0.5f + ((i % 3) * 0.2f))) + (i * 2.1f);
            float x = (across * radius * 0.78f * grow) + (MathF.Sin(turn) * 5f);
            float y = (-9f - ((i % 4) * 7f * (1f - (across * across * 0.7f)))) + (MathF.Cos(turn * 0.8f) * 3f);
            float size = (11f + ((i % 5) * 3f)) * (0.55f + (0.45f * grow)) * (1.1f - (Math.Abs(across) * 0.25f));
            puffs.Add((new Vector2(MathF.Round(x), MathF.Round(y)), MathF.Round(size)));
        }

        return puffs;
    }
}
