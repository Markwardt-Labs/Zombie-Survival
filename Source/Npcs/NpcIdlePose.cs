namespace Markwardt.ZombieSurvival;

/// <summary>What a calm person does while they wait: a pose painted as a few frames, chosen from the person's key and the time. The numbers index the painted set.</summary>
public enum NpcIdlePose
{
    /// <summary>The ordinary standing idle.</summary>
    None = 0,

    /// <summary>Sitting on the floor with the legs out and the hands on the knees.</summary>
    Sit = 1,

    /// <summary>Leaning back with the arms folded.</summary>
    Lean = 2,

    /// <summary>Holding an open book.</summary>
    Read = 3,

    /// <summary>Hammering at a bench.</summary>
    Hammer = 4,

    /// <summary>Stirring a pot.</summary>
    Stir = 5,

    /// <summary>Writing on a board.</summary>
    Write = 6,

    /// <summary>Lying under a blanket with the eyes shut, only in a home at night.</summary>
    Sleep = 7,

    /// <summary>Looking out with a hand over the brow.</summary>
    LookOut = 8,

    /// <summary>Stretching with both arms up.</summary>
    Stretch = 9,

    /// <summary>Walking a short beat back and forth; it uses the walk frames and moves only the figure, never the person.</summary>
    Pace = 10,

    /// <summary>Eating from a bowl or a tin, at the meal hours.</summary>
    Eat = 11,

    /// <summary>Mending a garment with a needle and thread.</summary>
    Mend = 12,

    /// <summary>Cleaning a rifle with a rag, a guard's chore.</summary>
    Clean = 13,

    /// <summary>Reading a folded street map, a finger on the route.</summary>
    ReadMap = 14,

    /// <summary>Rubbing the hands together against the cold, in the small hours.</summary>
    Warm = 15,
}
