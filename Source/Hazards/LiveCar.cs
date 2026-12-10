namespace Markwardt.ZombieSurvival;

/// <summary>A parked car whose alarm is still live: a street prop of a zone, found by its index.</summary>
public sealed record LiveCar
{
    /// <summary>Gets the number of the car, made from its zone and prop index, so a save keeps meaning the same car.</summary>
    public required int Id { get; init; }

    public required int Zone { get; init; }

    public required int PropIndex { get; init; }

    public required StreetProp Prop { get; init; }

    /// <summary>Gets the ground the car stands on.</summary>
    public required Rect2 Box { get; init; }

    /// <summary>Gets where the dead go when the car calls them: the road in front of it.</summary>
    public required Vector2 Call { get; init; }

    /// <summary>Returns the number of the car that stands at a prop index of a zone.</summary>
    public static int IdOf(int zone, int propIndex)
        => (zone * 10000) + propIndex;
}
