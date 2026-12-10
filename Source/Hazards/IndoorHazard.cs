namespace Markwardt.ZombieSurvival;

/// <summary>What a room can do to someone careless inside a building. Appended to only: the number is part of a hazard's id.</summary>
public enum IndoorHazardKind
{
    /// <summary>Floorboards gone soft with rot, which give way under a heavy step.</summary>
    Floor,

    /// <summary>A waterlogged ceiling hanging by its laths, which a loud noise brings down.</summary>
    Ceiling,
}

/// <summary>One indoor hazard of a floor of a building.</summary>
public sealed record IndoorHazard
{
    /// <summary>Gets the number of the hazard, made from its zone and kind, so a save keeps meaning the same one.</summary>
    public required int Id { get; init; }

    public required IndoorHazardKind Kind { get; init; }

    public required int Zone { get; init; }

    public required int Building { get; init; }

    /// <summary>Gets the middle of the ground it covers: the soft boards, or what lies under the sagging ceiling.</summary>
    public required Vector2 Position { get; init; }

    /// <summary>Gets the number its look is drawn from.</summary>
    public required int Seed { get; init; }

    /// <summary>Returns the number of the hazard of a kind on a floor.</summary>
    public static int IdOf(int zone, IndoorHazardKind kind)
        => (zone * 10) + (int)kind;
}
