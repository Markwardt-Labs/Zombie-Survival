namespace Markwardt.ZombieSurvival;

/// <summary>A wall piece of a tunnel: which kind, the middle of its lower edge and the seed of its look.</summary>
public readonly record struct TunnelWallPiece(string Id, Vector2 At, int Seed)
{
    /// <summary>Gets the part of the wall the piece covers.</summary>
    public Rect2 Rect
    {
        get
        {
            TunnelWallDef def = TunnelWall.Get(Id);
            return new Rect2(At.X - (def.Width / 2), At.Y - def.Height, def.Width, def.Height);
        }
    }
}
