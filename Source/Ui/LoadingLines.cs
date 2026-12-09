namespace Markwardt.ZombieSurvival;

/// <summary>The short lines shown under the loading message: scraps of the world as someone would find them (a note on a door, a voice on the radio, a thing overheard). They are flavour only and never hint at mechanics or at anything the player has not found, so they obey progressive disclosure.</summary>
public static class LoadingLines
{
    /// <summary>The words a line must never use, because they name things the player may not have discovered yet or tell how to play.</summary>
    public static readonly string[] Forbidden = ["beacon", "raid", "horde", "outpost", "manor", "trader", "craft", "project", "recipe", "press", "click", "key", "skill", "level", "unlock", "tip", "hint", "quest", "boss", "secret", "cache", "legendary", "tunnel", "subway", "sewer"];

    /// <summary>Gets every line.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        "A radio somewhere is still counting. Nobody answers it.",
        "Scratched into a bus stop: DAY 41. STILL HERE.",
        "The streetlights came on by themselves last night. Nobody asked why.",
        "A child's drawing is taped to a shop window. The sun has a face.",
        "Somebody keeps winding the clock above the pharmacy.",
        "The wind carries the smell of rain and old smoke.",
        "A note on a door: GONE NORTH. DON'T FOLLOW.",
        "The dogs stopped barking weeks ago. Then one started again.",
        "There is a wedding ring on the dashboard, and nobody in the car.",
        "Pigeons still roost in the church. They do not seem to mind.",
        "A kettle whistles in a building with no power.",
        "The quiet is the loud part.",
        "Somewhere a piano is missing its middle notes.",
        "Rain on a tin roof sounds like applause from far away.",
        "Chalk on the pavement: a hopscotch grid, half washed out.",
        "A voice on the radio: tired, steady, never off the air.",
        "The bakery smells of bread that was never baked.",
        "Every window on the street is dark but one.",
        "A shopping cart rolls by itself down the hill and stops at the corner.",
        "Someone left a lantern on the steps. It was still warm.",
        "Do not wake the quiet house. It is not quiet.",
        "The river is the only thing in the city that still moves with purpose.",
        "A scarecrow stands in a front garden, dressed like the owner.",
        "It gets cold fast once the sun goes down.",
        "Somebody wrote a poem on the back of a ration card.",
        "The old sirens are silent, but the memory of them still wakes people.",
        "A gull stands on a car roof and watches you walk past.",
        "Behind the curtain of the diner, a table is set for two.",
        "Boots by the door, side by side. Their owner is long gone.",
        "The moon is bright tonight. That is good and bad.",
        "A bell rings once, far off, and does not ring again.",
        "Lamplight in a window. Then not.",
    ];

    /// <summary>Picks the line for a seed.</summary>
    public static string Pick(int seed)
        => All[(int)((uint)(seed * 2654435761u) % (uint)All.Count)];
}

/// <summary>The one quiet line under the death screen, as the world goes dark. Plain flavour, no advice.</summary>
public static class DeathLines
{
    /// <summary>Gets every line.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        "Everything goes quiet.",
        "The cold comes up through the floor.",
        "Somewhere, a radio keeps counting.",
        "The street holds its breath, then lets it go.",
        "The light narrows to a point.",
        "A long way off, a bell.",
        "Then nothing, and then the morning.",
    ];

    /// <summary>Picks the line for a seed.</summary>
    public static string Pick(int seed)
        => All[(int)((uint)(seed * 2654435761u) % (uint)All.Count)];
}
