namespace Markwardt.ZombieSurvival;

/// <summary>One piece of a zone that holds water.</summary>
/// <param name="Zone">The zone it stands in.</param>
/// <param name="Index">The index of the piece among the zone's props, or among its street props.</param>
/// <param name="Kind">What kind of water it is.</param>
/// <param name="PropId">The piece as it is drawn.</param>
/// <param name="Seed">The seed of the piece.</param>
/// <param name="Look">The look it is drawn with.</param>
/// <param name="Foot">The middle of its foot.</param>
/// <param name="Width">Its width.</param>
/// <param name="Height">Its height.</param>
public readonly record struct WaterSpot(int Zone, int Index, WaterSourceKind Kind, string PropId, int Seed, int Look, Vector2 Foot, float Width, float Height)
{
    /// <summary>Gets the key the drinks drawn from it are counted under.</summary>
    public string Key => $"{Zone}:{Index}";
}
