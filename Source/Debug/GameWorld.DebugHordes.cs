namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Starts a horde of walkers that all hunt wherever the player is, for automated runs.</summary>
    public void DebugHordeNow(int count)
        => StartHorde(DebugHordeSpec(count, HordeAggression.Relentless));

    /// <summary>Starts a horde of walkers at a level of aggression, all active unless a count of active ones is given, for automated runs.</summary>
    public void DebugHordeAt(int count, HordeAggression aggression, int active = -1)
        => StartHorde(DebugHordeSpec(count, aggression, active));

    /// <summary>Rolls a horde the way the director does, without starting it, for automated runs.</summary>
    public HordeSpec DebugRollHorde()
        => RollHorde();

    private HordeSpec DebugHordeSpec(int count, HordeAggression aggression, int active = -1)
        => new()
        {
            Index = 9000 + director.HordesSurvived,
            Tier = 0,
            Group = ZombieGroup,
            Kind = HordeKind.Mixed,
            Kinds = [.. Enumerable.Repeat(ZombieKind.Walker, count)],
            Active = active < 0 ? count : active,
            Aggression = aggression,
            Arrival = HordeArrival.Scattered,
            Cohesion = HordeCohesion.Normal,
            Waves = 1,
            WaveGap = 12f,
            Lure = false,
            LureSeconds = 0f,
            HasLeader = false,
            Duration = 120f,
        };

    /// <summary>Runs the zombies and the horde plan for some seconds of game time at once, without the director, hazards or saving, for automated runs.</summary>
    public void DebugHordeStep(float dt)
    {
        IndexZombies();
        CountChasers(dt);
        foreach (ZombieActor zombie in Zombies.Values.ToList())
        {
            zombie.HostThink(dt);
        }

        TickHorde(dt);
    }

    /// <summary>Kills a zombie the way a blow does, with the kill counted and its effects, for automated runs.</summary>
    public void DebugKillZombie(ZombieActor zombie)
    {
        if (zombie.TakeHit(100000f, Vector2.Zero, Local.PeerId))
        {
            OnZombieKilled(zombie);
        }
    }

    /// <summary>Returns where the horde zombies put down next would be centred, the street and x of each anchor of the wave in progress, for automated runs.</summary>
    public IReadOnlyList<(int Street, float X)> DebugWaveAnchors()
        => [.. waveAnchors.Select(a => (a.Street, a.X))];

    /// <summary>Returns the street and x of the point lured hordes walk to, or null, for automated runs.</summary>
    public (int Street, float X)? DebugHordeLure => hordeLure;

    /// <summary>Removes a player added by <see cref="DebugAddRemotePlayer"/>, for automated runs.</summary>
    public void DebugRemovePlayer(int peer)
        => RemovePlayer(peer);
}
