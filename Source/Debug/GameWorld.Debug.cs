namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Moves the local player, for automated runs.</summary>
    public void DebugTeleport(int zone, Vector2 position)
    {
        if (zone != 0)
        {
            EnsureView(City.Buildings[zone - 1]);
        }

        MoveActor(Local, zone, position);
        ApplyLocalZone();
        snapCamera = true;
    }

    /// <summary>Walks the local player into a building, for automated runs.</summary>
    public void DebugEnter(int buildingId)
    {
        BuildingInfo building = City.Buildings[buildingId];
        EnsureFacade(building);
        EnterBuilding(building);
    }

    /// <summary>Forces a phase of the pacing cycle, for automated runs.</summary>
    public void DebugPhase(DirectorPhase phase)
    {
        List<DirectorEvent> events = [];
        director.Force(phase, phase == DirectorPhase.Warning ? PacingDirector.WarningSeconds : 120f, events);
        foreach (DirectorEvent directorEvent in events)
        {
            if (directorEvent.Kind == DirectorEventKind.PhaseChanged)
            {
                Phase = (DirectorPhase)directorEvent.Count;
                BroadcastPhase();
            }
        }

        if (phase == DirectorPhase.Warning)
        {
            BroadcastScream();
        }
    }

    /// <summary>Spawns zombies near the local player, for automated runs.</summary>
    public void DebugSpawn(int count, ZombieKind kind, float distance, bool aggro)
    {
        for (int i = 0; i < count; i++)
        {
            Vector2 at = Local.Position + new Vector2(distance + (i * 22), ((i % 3) - 1) * 14);
            if (!CanStand(Local.Zone, at, true))
            {
                at = Local.Position + new Vector2(-distance - (i * 22), ((i % 3) - 1) * 14);
            }

            ZombieActor zombie = SpawnZombie(kind, Local.Zone, at, true);
            zombie.Aggro = aggro;
        }
    }

    /// <summary>Gives the local player items, for automated runs.</summary>
    public void DebugGive(string id, int count)
    {
        Local.Bag.Add(id, count);
        BagChanged();
    }

    /// <summary>Adds items to the manor stash, for automated runs.</summary>
    public void DebugStash(string id, int count)
    {
        Manor.Deposit(id, count);
        BroadcastManor();
    }

    /// <summary>Returns a snapshot of simulation counts, for automated runs.</summary>
    public string DebugSummary()
        => $"zone={Local.Zone} pos={Local.Position} hp={Local.Health:0} zombies={Zombies.Count} alive={Zombies.Values.Count(z => z.Alive)} phase={Phase} players={Players.Count} kills={kills}";
}
