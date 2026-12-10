namespace Markwardt.ZombieSurvival;

/// <summary>What a <see cref="NpcBody"/> needs of the world: the threats around, friends close by, walkable ground and the effects of a swing.</summary>
public interface INpcWorld
{
    /// <summary>Returns the zombies of a zone.</summary>
    IReadOnlyList<IThreatSource> Threats(int zone);

    /// <summary>Returns how much fighting strength the friends of a person at a place add (<see cref="GameWorld.AllyPower"/>).</summary>
    float AllyPower(int zone, Vector2 at, int exceptKey);

    /// <summary>Returns whether a step from a place to another in a zone is allowed.</summary>
    bool CanMove(int zone, Vector2 from, Vector2 to);

    /// <summary>Returns where a person standing in burning fuel jumps to, or null when they are not in it.</summary>
    Vector2? FireEscape(int zone, Vector2 position);

    /// <summary>Resolves the blow of a person who just swung.</summary>
    void Strike(NpcBody body);

    /// <summary>Plays a sound at a place.</summary>
    void Sound(string name, Vector2 position, int zone);
}
