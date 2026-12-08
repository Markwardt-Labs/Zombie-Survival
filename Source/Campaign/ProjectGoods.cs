namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of what the comfort projects put into the base storage with every harvest (a harvest is <see cref="SurvivorRoster.FarmInterval"/> seconds).</summary>
public static class ProjectGoods
{
    /// <summary>The clean water of the rain collector for each harvest, in a dry spell.</summary>
    public static readonly float RainWater = 0.34f;

    /// <summary>The herbs of the greenhouse for each harvest.</summary>
    public static readonly float GreenhouseHerbs = 0.34f;

    /// <summary>The scrap of the salvage yard for each harvest.</summary>
    public static readonly float YardScrap = 0.2f;

    /// <summary>The share of the harvests of a salvage yard that also bring a gear or a fitting.</summary>
    public static readonly float YardPartsChance = 0.12f;

    /// <summary>Returns the clean water the rain collector gathers in a harvest: twice as much in a storm, and with the barrel network half as much again in a dry spell and three times in a storm.</summary>
    public static float Water(bool collector, bool raining, bool network = false)
        => collector ? RainWater * (raining ? (network ? 3f : 2f) : (network ? 1.5f : 1f)) : 0f;

    /// <summary>Returns the scrap a salvage yard strips in a harvest.</summary>
    public static float Scrap(bool yard)
        => yard ? YardScrap : 0f;

    /// <summary>Returns the herbs the greenhouse grows in a harvest.</summary>
    public static float Herbs(bool greenhouse)
        => greenhouse ? GreenhouseHerbs : 0f;

    /// <summary>Returns the extra chance a craft keeps its materials from the tool wall.</summary>
    public static float ToolWallSave(bool toolWall)
        => toolWall ? 0.08f : 0f;

    /// <summary>Returns the factor on how long a hot cup or meal lasts with a hearth room.</summary>
    public static float HearthFactor(bool hearth)
        => hearth ? 1.5f : 1f;

    /// <summary>Returns the factor on how long a cut bleeds with a dressing station.</summary>
    public static float BleedFactor(bool station)
        => station ? 0.67f : 1f;

    /// <summary>Returns how many traps a player may keep out with or without a trap shed.</summary>
    public static int TrapLimit(bool shed)
        => TrapRules.MaxPerPlayer + (shed ? 2 : 0);
}
