namespace Markwardt.ZombieSurvival;

/// <summary>What ails a person of the crew or the party. Each one has a look of its own and lines of its own (<see cref="AilmentRules"/>, <see cref="AilmentShow"/>).</summary>
[Flags]
public enum PersonAilment : byte
{
    /// <summary>Nothing.</summary>
    None = 0,

    /// <summary>Went without a meal: stooped over an empty bowl.</summary>
    Hungry = 1,

    /// <summary>Foul water: green, doubled over the stomach and retching. Never together with <see cref="Hungry"/>.</summary>
    Sick = 2,

    /// <summary>Wounded: bandaged and holding the hurt arm.</summary>
    Hurt = 4,
}
