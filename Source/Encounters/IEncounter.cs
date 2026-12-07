namespace Markwardt.ZombieSurvival;

/// <summary>The rules of one kind of encounter. Implementations hold no state: the plan is fixed by the seed, what happened is in <see cref="EncounterState"/>, and the registry owns one instance of each.</summary>
public interface IEncounter
{
    /// <summary>Gets the kind this implements.</summary>
    EncounterKind Kind { get; }

    /// <summary>Gets the name used in banners and docs.</summary>
    string Name { get; }

    /// <summary>Returns how likely the kind is in a street of a district; zero means never.</summary>
    float Weight(District district);

    /// <summary>Lays out an encounter at a site from a seeded random, or returns null when it does not fit there.</summary>
    EncounterPlan? Plan(EncounterSite site, SeededRandom random);

    /// <summary>Returns what the player can do from where they stand, or null.</summary>
    EncounterAction? Interact(EncounterPlan plan, EncounterState state, EncounterWho who);

    /// <summary>Runs a step on the host for a player; returns false when it was refused, in which case what the player paid is given back.</summary>
    bool Act(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step);

    /// <summary>Runs on the host every frame while the world runs: barks, timers and spawns.</summary>
    void Tick(IEncounterHost host, EncounterPlan plan, EncounterState state, float dt);

    /// <summary>Returns what the encounter looks like now, painted with <see cref="PixelCanvas"/>.</summary>
    EncounterPicture Draw(EncounterPlan plan, EncounterState state);

    /// <summary>Draws the moving parts (sparks, gas, flames, signal waves) over the pictures every frame.</summary>
    void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock);

    /// <summary>Returns the damage a player standing at a point takes every tick, or zero. Each machine asks it for its own player.</summary>
    float Hazard(EncounterPlan plan, EncounterState state, double clock, EncounterWho who);
}
