namespace Markwardt.ZombieSurvival;

/// <summary>What an encounter may ask of the world. The game implements it on the host; tests use a recording stand in.</summary>
public interface IEncounterHost
{
    /// <summary>Gets how many groups of the campaign are revealed, which scales what spawns and what is given.</summary>
    int Group { get; }

    /// <summary>Gets whether it is night in the world, which some encounters answer in their own way.</summary>
    bool Night => false;

    /// <summary>Gets the hour of the world day, for the happenings that turn as the day goes.</summary>
    float Hour => 12f;

    /// <summary>Gets the clock the moving parts of encounters follow, for sounds that go with a motion.</summary>
    double Clock => 0d;

    /// <summary>Draws the dead of a street within a distance toward a point, as a noise there does.</summary>
    void Lure(int zone, Vector2 position, float radius)
    {
    }

    /// <summary>Hands items to a player, wherever their machine is.</summary>
    void Give(int peer, IReadOnlyList<(string Id, int Count)> loot);

    /// <summary>Makes a figure at a place say a line in a speech bubble on every machine.</summary>
    void Bark(int zone, Vector2 position, string text);

    /// <summary>Plays a positional sound on every machine.</summary>
    void Sound(string name, int zone, Vector2 position);

    /// <summary>Sets a flag of an encounter on every machine.</summary>
    void Flag(EncounterPlan plan, string flag);

    /// <summary>Spawns zombies of the street around a point, between two distances from it.</summary>
    void SpawnZombies(int zone, Vector2 around, int count, float min, float max);

    /// <summary>Spawns hostile survivors, one at each point; the first is a leader when the campaign is far enough.</summary>
    void SpawnRaiders(int zone, IReadOnlyList<Vector2> at);

    /// <summary>Marks a stash of supplies in the street near a point, as a crate that can be opened.</summary>
    void PlaceStash(int zone, Vector2 around, int seed);

    /// <summary>Points a player at the nearest source building they have not connected, as a radio signal does.</summary>
    void Reveal(int peer, int zone, Vector2 from);

    /// <summary>Lifts the mood of the survivors of the base: each is forgiven one missed meal.</summary>
    void Morale();

    /// <summary>Returns whether a living player is within a distance of a point of a street.</summary>
    bool PlayerNear(int zone, Vector2 position, float radius);
}
