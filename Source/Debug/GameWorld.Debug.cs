namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private bool blockerOverlay;

    /// <summary>Draws the blockers and prop foot lines over every zone view from now on, for checking collider depth by eye (`--debug-blockers`).</summary>
    public void DebugShowBlockers()
    {
        if (blockerOverlay)
        {
            return;
        }

        blockerOverlay = true;
        foreach ((int id, ZoneView view) in views)
        {
            view.AddChild(new BlockerOverlay(City.Zones[id]));
        }
    }

    /// <summary>Moves the local player, for automated runs.</summary>
    public void DebugTeleport(int zone, Vector2 position)
    {
        EnsureView(zone);
        MoveActor(Local, zone, position);
        ApplyLocalZone();
        snapCamera = true;
    }

    /// <summary>Stops the weather sprites and rain from falling and drifting, so a screenshot before and after a walk differs only by the camera, for automated runs.</summary>
    public void DebugFreezeWeather(bool frozen)
    {
        if (skyOverlay != null)
        {
            skyOverlay.DebugFreeze = frozen;
        }

        if (rain != null)
        {
            rain.DebugFreeze = frozen;
        }
    }

    /// <summary>Gets where the camera looks, for automated runs.</summary>
    public Vector2 DebugCameraCenter => camera.Position;

    /// <summary>Walks the local player through a gate at once, for automated runs.</summary>
    public void DebugGate(int gateId)
    {
        GateInfo target = City.Other(City.Gates[gateId]);
        ZoneInfo zone = City.Zones[target.ZoneId];
        DebugTeleport(zone.Id, zone.Arrival(target));
        if (zone.IsRoom)
        {
            HostEnsureSpawned(City.Buildings[zone.BuildingId]);
        }
    }

    /// <summary>Takes a gate the way the player does, with the fade between the zones, for automated runs.</summary>
    public void DebugUseGate(int gateId)
        => UseGate(City.Gates[gateId]);

    /// <summary>Opens a door, for automated runs.</summary>
    public void DebugOpenDoor(int doorId)
        => Door(doorId).Open = true;

    /// <summary>Shuts a door, for automated runs.</summary>
    public void DebugCloseDoor(int doorId)
        => Door(doorId).Open = false;

    /// <summary>Spawns walkers at a place in a zone, aggressive unless told otherwise, for automated runs.</summary>
    public void DebugSpawnAt(int zone, Vector2 position, int count, bool aggro = true)
    {
        for (int i = 0; i < count; i++)
        {
            ZombieActor zombie = SpawnZombie(ZombieKind.Walker, zone, position + new Vector2(i * 20, (i % 3) * 8));
            zombie.Aggro = aggro;
        }
    }

    /// <summary>Counts the zombies of a zone that are drawn right now, for automated runs.</summary>
    public int DebugDrawnZombies(int zone)
        => ZombiesInZone(zone).Count(z => z.Visible);

    /// <summary>Counts the zombies inside the rooms of a building, for automated runs.</summary>
    public int ZombiesInBuilding(BuildingInfo building)
        => Zombies.Values.Count(z => building.Rooms.Contains(z.Zone) && z.Alive);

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
            BroadcastScream(RollHorde());
        }
    }

    /// <summary>Gets where the interaction of the local player is aimed, for automated runs.</summary>
    public ActionAnchor? DebugAimed => current?.Anchor;

    /// <summary>Returns the view of a zone, building it when needed, for automated runs.</summary>
    public ZoneView DebugView(int zone)
        => EnsureView(zone);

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

            ZombieActor zombie = SpawnZombie(kind, Local.Zone, at);
            zombie.Aggro = aggro;
        }
    }

    /// <summary>Sets the health of the local player to a share of the most, and makes them sick when asked, for automated runs.</summary>
    public void DebugWound(float fraction, bool sick)
    {
        Local.Health = MaxHealthNow * Math.Clamp(fraction, 0.05f, 1f);
        if (sick)
        {
            Illness.Sicken(IllnessRules.SickSeconds);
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

    /// <summary>Ends the current horde the way the director does, for automated runs.</summary>
    public void DebugEndHorde()
        => DisperseHorde();

    /// <summary>Counts living zombies on streets and how many of them are leaving, for automated runs.</summary>
    public (int Alive, int Leaving, int Chasing) DebugZombieCounts()
        => (Zombies.Values.Count(z => z.Alive && z.Zone == Local.Zone), Zombies.Values.Count(z => z.Alive && z.Leaving), Zombies.Values.Count(z => z.State is ZombieState.Chase or ZombieState.Attack));

    /// <summary>Returns a snapshot of simulation counts, for automated runs.</summary>
    public string DebugSummary()
        => $"zone={Local.Zone} pos={Local.Position} hp={Local.Health:0} zombies={Zombies.Count} alive={Zombies.Values.Count(z => z.Alive)} phase={Phase} players={Players.Count} kills={kills}";

    /// <summary>Returns how many zone views are built and the nodes under them by zone kind, for the leak check of automated runs.</summary>
    public string DebugViewSummary()
    {
        static int Count(Node node) => 1 + node.GetChildren().Sum(Count);
        return $"{views.Count}: {string.Join(", ", views.Values.GroupBy(v => v.Zone.Kind).Select(g => $"{g.Key} {g.Count()} views avg {g.Average(Count):0} nodes max {g.Max(Count)}"))}";
    }

    /// <summary>Gets how many room views are built now.</summary>
    public int DebugRoomViews => views.Values.Count(v => v.Zone.IsRoom);
}
