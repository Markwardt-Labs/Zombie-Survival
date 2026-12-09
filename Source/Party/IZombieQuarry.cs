namespace Markwardt.ZombieSurvival;

/// <summary>A non-player figure that zombies may go after: a party member, a discovered waiting survivor, or a simulated person such as a trader, a stranger or a recruit at work.</summary>
public interface IZombieQuarry
{
    /// <summary>Gets the zone the figure stands in.</summary>
    int Zone { get; }

    /// <summary>Gets where the figure stands in the zone.</summary>
    Vector2 Position { get; }

    /// <summary>Gets whether zombies may go after the figure now.</summary>
    bool Targetable { get; }

    /// <summary>Gets how far the figure's noise carries.</summary>
    float Noise { get; }

    /// <summary>Gets the number that tells this figure from every other one a zombie may hunt (<see cref="NpcKeys"/>).</summary>
    int QuarryKey { get; }

    /// <summary>Gets what the figure is worth in a fight, which adds to the strength of the people next to it (<see cref="NpcRules.PowerOf"/>).</summary>
    float Power { get; }
}
