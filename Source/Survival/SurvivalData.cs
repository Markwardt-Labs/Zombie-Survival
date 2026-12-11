namespace Markwardt.ZombieSurvival;

/// <summary>The needs and ailments of one player as stored with their save. A save from before needs existed has none, which loads as a fed and rested survivor.</summary>
public sealed record SurvivalData
{
    /// <summary>Gets how fed the survivor is, from 0 to 100.</summary>
    public float Food { get; init; } = 100f;

    /// <summary>Gets how watered the survivor is, from 0 to 100.</summary>
    public float Water { get; init; } = 100f;

    /// <summary>Gets how rested the survivor is, from 0 to 100.</summary>
    public float Rest { get; init; } = 100f;

    /// <summary>Gets the body temperature from -100 (frozen) over 0 (comfortable) to 100 (heat stroke).</summary>
    public float Temperature { get; init; }

    /// <summary>Gets how soaked the clothes are, from 0 to 100.</summary>
    public float Wetness { get; init; }

    /// <summary>Gets the seconds of fever left.</summary>
    public float Fever { get; init; }

    /// <summary>Gets the seconds a festering wound has left.</summary>
    public float Fester { get; init; }
}
