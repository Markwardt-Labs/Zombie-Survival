namespace Markwardt.ZombieSurvival;

/// <summary>Where a special location stands in one world: the building, the ground floor room and the spot of the person.</summary>
/// <param name="Location">The location.</param>
/// <param name="Building">The id of the building.</param>
/// <param name="Zone">The zone id of the room the person stands in.</param>
/// <param name="Position">Where they stand in that room.</param>
public sealed record SpecialPlan(SpecialLocation Location, int Building, int Zone, Vector2 Position)
{
    /// <summary>Gets the id talk counts, trust and flags are kept under.</summary>
    public int Speaker => Location.SpeakerId;

    /// <summary>Gets the extra residents of the place and where they stand, planned when the room is dressed (<see cref="PlaceDressing.Apply"/>); empty for a place with one resident.</summary>
    public List<HandPlan> Hands { get; } = [];

    /// <summary>Returns whether two plans put the same place in the same building and spot; the planned helpers, which come later, do not count.</summary>
    public bool Equals(SpecialPlan? other)
        => other != null && Location == other.Location && Building == other.Building && Zone == other.Zone && Position == other.Position;

    /// <inheritdoc />
    public override int GetHashCode()
        => HashCode.Combine(Location, Building, Zone, Position);
}
