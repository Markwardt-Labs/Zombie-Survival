namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Spawns the given kinds in a row beside the local player, for automated runs.</summary>
    public List<ZombieActor> DebugSpawnKinds(IEnumerable<ZombieKind> kinds, float start, float gap, bool aggro)
    {
        List<ZombieActor> row = [];
        foreach (ZombieKind kind in kinds)
        {
            Vector2 at = Local.Position + new Vector2(start + (row.Count * gap), ((row.Count % 2) * 10) - 5);
            ZombieActor zombie = SpawnZombie(kind, Local.Zone, at);
            zombie.Aggro = aggro;
            row.Add(zombie);
        }

        return row;
    }

    /// <summary>Spawns a zombie of a kind as the elite of a source beside the local player, for automated runs.</summary>
    public ZombieActor DebugSpawnElite(ZombieKind kind, SourceKind source, Vector2 offset)
    {
        ZombieActor zombie = SpawnZombie(kind, Local.Zone, Local.Position + offset);
        zombie.MakeElite(source, ZombieGroup);
        return zombie;
    }

    /// <summary>Hits a zombie the way a blow would and handles its death, for automated runs.</summary>
    public bool DebugHit(ZombieActor zombie, float damage)
    {
        bool killed = zombie.TakeHit(damage, Vector2.Zero, Local.PeerId);
        if (killed)
        {
            OnZombieKilled(zombie);
        }

        return killed;
    }

    /// <summary>Runs the lair placement of a zone at once, for automated runs.</summary>
    public int DebugLairs(int zone)
    {
        lairZones.Add(zone);
        HostEnsureLairs(City.Zones[zone]);
        return Zombies.Values.Count(z => z.Zone == zone && z.State == ZombieState.Dormant);
    }

    /// <summary>Returns how many living zombies in a zone a hive mother birthed, for automated runs.</summary>
    public int DebugBrood(ZombieActor mother)
        => Zombies.Values.Count(z => z.Parent == mother.Id && z.Alive);

    /// <summary>Places the elite of a source and goes into its building, for automated runs.</summary>
    public ZombieActor? DebugEnterEliteBuilding(SourceKind source)
    {
        EliteSpawn? plan = Elites.Of(source);
        if (plan == null)
        {
            return null;
        }

        BuildingInfo building = City.Buildings[plan.Building];
        ZoneInfo room = City.Zones[building.Rooms[0]];
        HostEnsureSpawned(building);
        DebugTeleport(room.Id, EliteSpot(room) + new Vector2(-70f, 8f));
        return Zombies.Values.FirstOrDefault(z => z.EliteSource == source);
    }

    /// <summary>Restores the local player to full health, for automated runs.</summary>
    public void DebugHeal()
        => Local.Heal(1000f);

    /// <summary>Sets the local flashlight, for automated runs.</summary>
    public void DebugFlashlight(bool on)
        => Local.SetFlashlight(on);
}
