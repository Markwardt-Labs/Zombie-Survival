namespace Markwardt.ZombieSurvival;

/// <summary>The dressing the base wears for a day: a laid table, candles, bunting or lanterns, or nothing.</summary>
public enum BaseDayLook : byte
{
    /// <summary>An ordinary day.</summary>
    None,

    /// <summary>A feast: the long table is laid.</summary>
    Feast,

    /// <summary>A funeral: candles and a grave marker.</summary>
    Funeral,

    /// <summary>A wedding: bunting and flowers.</summary>
    Wedding,

    /// <summary>An inspection: wardens with clipboards at the gate.</summary>
    Inspection,

    /// <summary>A quiet day: lanterns and laundry.</summary>
    Quiet,
}
