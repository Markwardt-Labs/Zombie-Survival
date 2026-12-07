namespace Markwardt.ZombieSurvival;

/// <summary>Which edge of a zone a gate sits on. Going out through one side always arrives at the opposite side of the next zone.</summary>
public enum GateSide
{
    North,
    South,
    East,
    West,
}

/// <summary>Helpers for gate sides.</summary>
public static class GateSideExtensions
{
    extension(GateSide side)
    {
        /// <summary>Gets the side the paired gate is on.</summary>
        public GateSide Opposite
            => side switch
            {
                GateSide.North => GateSide.South,
                GateSide.South => GateSide.North,
                GateSide.East => GateSide.West,
                _ => GateSide.East,
            };

        /// <summary>Gets the unit vector that points from the edge into the zone.</summary>
        public Vector2 Inward
            => side switch
            {
                GateSide.North => new Vector2(0, 1),
                GateSide.South => new Vector2(0, -1),
                GateSide.East => new Vector2(-1, 0),
                _ => new Vector2(1, 0),
            };

        /// <summary>Gets whether the side is the top or bottom edge, where gates are placed by x.</summary>
        public bool IsHorizontalEdge
            => side is GateSide.North or GateSide.South;
    }
}
