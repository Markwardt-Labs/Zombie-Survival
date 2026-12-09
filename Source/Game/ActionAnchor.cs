namespace Markwardt.ZombieSurvival;

/// <summary>Where the action marker of an interaction hovers: the foot of the target in zone coordinates and how tall the target stands above it.</summary>
/// <param name="Foot">The ground point of the target.</param>
/// <param name="Height">The height of the target above its foot, in pixels.</param>
public readonly record struct ActionAnchor(Vector2 Foot, float Height)
{
    /// <summary>The height used for a target without a sprite height: about a person's head.</summary>
    public static readonly float PersonHeight = 34f;

    /// <summary>Returns an anchor at the foot of a person sized target.</summary>
    public static ActionAnchor Person(Vector2 foot)
        => new(foot, PersonHeight);

    /// <summary>Returns an anchor over a sprite of a given height.</summary>
    public static ActionAnchor Over(Vector2 foot, float height)
        => new(foot, height);

    /// <summary>Returns the anchor of a gate: the spot where it is used, with the height of its door, stairs or ladder.</summary>
    public static ActionAnchor ForGate(ZoneInfo zone, GateInfo gate)
        => new(zone.Standing(gate), gate.Kind switch
        {
            GateKind.StairsUp or GateKind.StairsDown => 58f,
            GateKind.RoofLadder or GateKind.BackLadder => 64f,
            GateKind.Manhole => 16f,
            GateKind.SubwayEntrance or GateKind.StationStairs => 40f,
            GateKind.LargeSewer or GateKind.Catacomb => 30f,
            _ => 56f,
        });

    /// <summary>Returns the anchor of a door between two rooms: the middle of its gap.</summary>
    public static ActionAnchor ForDoorway(Doorway doorway)
        => new(new Vector2(doorway.X, doorway.Y), 52f);
}
