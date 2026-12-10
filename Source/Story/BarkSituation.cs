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

    /// <summary>Early morning at the base.</summary>
    Morning,

    /// <summary>A meal is being cooked or eaten.</summary>
    Meal,

    /// <summary>The evening at the base, after work.</summary>
    Evening,

    /// <summary>A guard keeps watch while the others sleep.</summary>
    NightWatch,

    /// <summary>A warning of a tide of crawlers.</summary>
    RaidCrawlers,

    /// <summary>A warning of an armored push.</summary>
    RaidArmor,

    /// <summary>A warning of a swarm of runners from both ends.</summary>
    RaidSwarm,

    /// <summary>A warning of a siege from the tunnels.</summary>
    RaidSiege,

    /// <summary>A warning of a raid in the dark.</summary>
    RaidNight,

    /// <summary>A warning of a screamer calling the dead.</summary>
    RaidCaller,

    /// <summary>A warning of spitters.</summary>
    RaidSpit,

    /// <summary>A survivor speaks of what the players have done, by their standing.</summary>
    Deeds,

    /// <summary>The base has a feast.</summary>
    Feast,

    /// <summary>The base sees off one of its own.</summary>
    Funeral,

    /// <summary>Two rivals at the base have words.</summary>
    Fight,

    /// <summary>Two friends at the base marry.</summary>
    Wedding,

    /// <summary>A survivor speaks about a friend at the base.</summary>
    Friends,

    /// <summary>A survivor speaks about a rival at the base.</summary>
    Rivals,

    /// <summary>People who have come home after the beacon, or who live to see it, speak of it.</summary>
    Homecoming,
}
