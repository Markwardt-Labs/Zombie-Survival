namespace Markwardt.ZombieSurvival;

/// <summary>The blockers of a zone sorted into columns by x, so a question about one point looks at a handful of them instead of every prop of a street.</summary>
public sealed class BlockerIndex
{
    private static readonly float width = 64f;

    private readonly Rect2[][] solid;

    private readonly Rect2[][] reach;

    /// <summary>Builds the columns from the blockers as they are now; the reach of a blocker is the ground a body may not stand on because of it.</summary>
    public BlockerIndex(BlockerList blockers, Func<Rect2, Rect2> bodyReach)
    {
        Version = blockers.Version;
        float end = 0f;
        foreach (Rect2 blocker in blockers)
        {
            end = Math.Max(end, bodyReach(blocker).End.X);
        }

        int columns = (int)(end / width) + 1;
        List<Rect2>[] near = new List<Rect2>[columns];
        List<Rect2>[] wide = new List<Rect2>[columns];
        for (int i = 0; i < columns; i++)
        {
            near[i] = [];
            wide[i] = [];
        }

        foreach (Rect2 blocker in blockers)
        {
            Rect2 grown = bodyReach(blocker);
            int last = Math.Clamp((int)(grown.End.X / width), 0, columns - 1);
            for (int i = Math.Clamp((int)(grown.Position.X / width), 0, columns - 1); i <= last; i++)
            {
                near[i].Add(blocker);
                wide[i].Add(grown);
            }
        }

        solid = [.. near.Select(c => c.ToArray())];
        reach = [.. wide.Select(c => c.ToArray())];
    }

    /// <summary>Gets the version of the list the columns were built from.</summary>
    public int Version { get; }

    /// <summary>Returns every blocker that can cover a point with this x.</summary>
    public ReadOnlySpan<Rect2> Solid(float x)
        => solid[Column(x)];

    /// <summary>Returns the body reach of every blocker that can cover a point with this x.</summary>
    public ReadOnlySpan<Rect2> Reach(float x)
        => reach[Column(x)];

    private int Column(float x)
        => Math.Clamp((int)(x / width), 0, solid.Length - 1);
}
