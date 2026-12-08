namespace Markwardt.ZombieSurvival;

/// <summary>What a speaker is reacting to when they say a short line.</summary>
public enum BarkSituation
{
    /// <summary>Nothing in particular: idle chatter.</summary>
    Idle,

    /// <summary>A zombie is close.</summary>
    Zombie,

    /// <summary>The speaker was just hurt.</summary>
    Hurt,

    /// <summary>The speaker is badly hurt.</summary>
    LowHealth,

    /// <summary>Something worth searching is close.</summary>
    Loot,

    /// <summary>Night has fallen.</summary>
    Night,

    /// <summary>A storm has started.</summary>
    Rain,

    /// <summary>A raid is about to hit the base.</summary>
    Raid,

    /// <summary>A specialist talks about their work.</summary>
    Job,

    /// <summary>An enemy survivor taunts a player.</summary>
    Taunt,

    /// <summary>A trader greets a customer.</summary>
    Greeting,

    /// <summary>A survivor hides from zombies that hold their building.</summary>
    Cower,

    /// <summary>A fog has rolled in.</summary>
    Fog,

    /// <summary>A heatwave has started.</summary>
    Heat,

    /// <summary>The power has gone out.</summary>
    Outage,
}
