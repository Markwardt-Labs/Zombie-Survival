namespace Markwardt.ZombieSurvival;

/// <summary>The looks of the base that grow out of what happened rather than out of what is stored: they are kept in a save and sent to a joining player, so the barrels, the stash shelves and the bunting of a feast do not change with a reload.</summary>
public sealed record DressingData
{
    /// <summary>Gets the seconds of rain the barrels of the base have had since they were last drawn down.</summary>
    public float Rain { get; init; }

    /// <summary>Gets the recent peak of the stash, which shows gaps on the shelves when the stock fell below it.</summary>
    public float StashPeak { get; init; }

    /// <summary>Gets the day the dawn roll below belongs to, or minus one.</summary>
    public int KindDay { get; init; } = -1;

    /// <summary>Gets what the dawn brought on that day, as the number of a <see cref="BaseDayKind"/>.</summary>
    public int Kind { get; init; }

    /// <summary>Gets the day the occasion below belongs to, or minus one.</summary>
    public int LookDay { get; init; } = -1;

    /// <summary>Gets the occasion the base is dressed for on that day, as the number of a <see cref="BaseDayLook"/>.</summary>
    public int Look { get; init; }
}
