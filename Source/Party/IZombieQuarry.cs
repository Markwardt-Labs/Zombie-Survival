namespace Markwardt.ZombieSurvival;

/// <summary>A non-player figure that zombies may go after: a party member or a discovered waiting survivor.</summary>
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
}
