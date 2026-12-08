namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of what the comfort projects put into the base storage with every harvest (a harvest is <see cref="SurvivorRoster.FarmInterval"/> seconds).</summary>
public static class ProjectGoods
{
    /// <summary>The clean water of the rain collector for each harvest, in a dry spell.</summary>
    public static readonly float RainWater = 0.34f;

    /// <summary>The herbs of the greenhouse for each harvest.</summary>
    public static readonly float GreenhouseHerbs = 0.34f;

    /// <summary>Returns the clean water the rain collector gathers in a harvest: twice as much in a storm.</summary>
    public static float Water(bool collector, bool raining)
        => collector ? RainWater * (raining ? 2f : 1f) : 0f;

    /// <summary>Returns the herbs the greenhouse grows in a harvest.</summary>
    public static float Herbs(bool greenhouse)
        => greenhouse ? GreenhouseHerbs : 0f;

    /// <summary>Returns the extra chance a craft keeps its materials from the tool wall.</summary>
    public static float ToolWallSave(bool toolWall)
        => toolWall ? 0.08f : 0f;
}
