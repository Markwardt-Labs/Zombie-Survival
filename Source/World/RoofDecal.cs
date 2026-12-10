namespace Markwardt.ZombieSurvival;

/// <summary>Something painted flat on the surface of a roof: which kind, its middle and the seed of its look.</summary>
public readonly record struct RoofDecal(string Id, Vector2 At, int Seed)
{
    /// <summary>Gets the part of the roof the decal covers.</summary>
    public Rect2 Rect
    {
        get
        {
            Vector2I size = RoofDecals.SizeOf(Id);
            return new Rect2(At.X - (size.X / 2), At.Y - (size.Y / 2), size.X, size.Y);
        }
    }
}
