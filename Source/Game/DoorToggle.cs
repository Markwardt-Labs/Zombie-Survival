namespace Markwardt.ZombieSurvival;

/// <summary>Rules of the open door key at a gate door: it opens a shut door or closes an open one without going through.</summary>
public static class DoorToggle
{
    /// <summary>Returns whether the key does anything: a broken door has nothing to toggle and a door with furniture against it cannot be opened.</summary>
    public static bool Available(DoorState door)
        => !door.Broken && (door.Open || !door.Braced);

    /// <summary>Returns the prompt chip of the key, or null when there is none. A barricaded shut door shows none because the main key already says it opens it.</summary>
    public static string? Prompt(DoorState door)
        => !Available(door) ? null : door.Open ? "Z  Close door" : door.Barricade > 0 ? null : "Z  Open door";
}
