namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, SafehousePlan> safehouseByBuilding = [];

    private readonly Dictionary<int, SafehousePlan> safehouseByZone = [];

    private readonly Dictionary<string, float> cacheTimers = [];

    private readonly Dictionary<string, int> cacheFills = [];

    private readonly Dictionary<string, int> respawnPoints = [];

    private int localRespawn = -1;

    private float cacheCheck;

    /// <summary>Gets every safehouse of the city: a building with a safe bed and a supply cache. They are found by walking in, never marked.</summary>
    public IReadOnlyList<SafehousePlan> Safehouses { get; private set; } = [];

    /// <summary>Gets the building of the safehouse where the local player respawns, or minus one for the start or the manor.</summary>
    public int RespawnBuilding => localRespawn;

    /// <summary>Sets the seconds left until every emptied supply cache refills, for automated runs.</summary>
    public void DebugCacheClock(float left)
    {
        foreach (string key in cacheTimers.Keys.ToList())
        {
            cacheTimers[key] = left;
        }
    }

    private void InitSafehouses()
    {
        HashSet<int> excluded = [.. Encounters.Select(e => e.Id), .. SpecialistEncounters.Select(e => e.Building), .. City.Sources.Values];
        Safehouses = SafehousePlanner.Plan(City.Buildings, City.Zones, Seed, City.DistrictOf, excluded);
        SafehousePlanner.Apply(City.Zones, Safehouses);
        foreach (SafehousePlan plan in Safehouses)
        {
            safehouseByBuilding[plan.Building] = plan;
            safehouseByZone[plan.Zone] = plan;
        }
    }

    /// <summary>Returns the safehouse where the local player respawns, or null when they have none.</summary>
    private SafehousePlan? SafehouseRespawn()
        => safehouseByBuilding.GetValueOrDefault(localRespawn);

    /// <summary>Returns the building a player respawns in, as it is stored with their save.</summary>
    private int SavedRespawn(PlayerActor player)
        => player.IsLocal ? localRespawn : respawnPoints.TryGetValue(player.DisplayName, out int building) ? building : savedPlayers.GetValueOrDefault(player.DisplayName)?.Respawn ?? -1;

    private Interaction? SafehouseInteraction(ZoneInfo zone, Vector2 position)
    {
        if (!zone.IsRoom || !safehouseByZone.TryGetValue(zone.Id, out SafehousePlan? plan) || !SafehouseRules.NearBed(position, plan.Bed))
        {
            return null;
        }

        if (BuildingHeld(plan.Building))
        {
            return Interaction.Refused("Zombies still hold this building: clear it first", ActionIcon.Rest, new ActionAnchor(plan.Bed, 24f));
        }

        return new Interaction { Prompt = "E  Rest here (set respawn)", Primary = () => RestAtSafehouse(plan), Icon = ActionIcon.Rest, Anchor = new ActionAnchor(plan.Bed, 24f) };
    }

    private void RestAtSafehouse(SafehousePlan plan)
    {
        Local.Health = MaxHealthNow;
        Local.Stamina = PlayerActor.MaxStamina;
        Survival.Sleep();
        localRespawn = plan.Building;
        Local.StartWork(CrewTool.None, restBendSeconds);
        PlayOwn("pickup");
        if (IsHost)
        {
            respawnPoints[Local.DisplayName] = plan.Building;
            SaveGame();
        }
        else
        {
            RpcId(1, nameof(RpcRespawnSet), plan.Building);
        }
    }

    // A client rested on a safehouse bed: remember the respawn for their save and save the game, if they really stand in that building.
    private void HostRespawnSet(int peer, int building)
    {
        if (building == BedrollRules.RespawnMarker && Players.TryGetValue(peer, out PlayerActor? sleeper) && traps.BedrollOf(peer) is { } roll && roll.Zone == sleeper.Zone)
        {
            respawnPoints[sleeper.DisplayName] = building;
            CountLiving("rests");
            SaveGame();
            return;
        }

        if (OutpostWorkRules.RespawnOutpost(building) >= 0)
        {
            if (CotHolds(building) && Players.TryGetValue(peer, out PlayerActor? guest) && OutpostWorkSpot(OutpostWorkRules.RespawnOutpost(building)) is { } cot && cot.Zone == guest.Zone)
            {
                respawnPoints[guest.DisplayName] = building;
                SaveGame();
            }

            return;
        }

        if (!safehouseByBuilding.TryGetValue(building, out SafehousePlan? plan) || !Players.TryGetValue(peer, out PlayerActor? player) || player.Zone != plan.Zone)
        {
            return;
        }

        respawnPoints[player.DisplayName] = building;
        SaveGame();
    }

    private List<(string Id, int Count)> SafehouseCacheLoot(int zoneId, int containerId, List<(string Id, int Count)> loot)
    {
        if (!safehouseByZone.TryGetValue(zoneId, out SafehousePlan? plan) || plan.Container != containerId)
        {
            return loot;
        }

        string key = SafehouseRules.CacheKey(zoneId, containerId);
        int fill = cacheFills.GetValueOrDefault(key);
        cacheFills[key] = fill + 1;
        return SafehouseRules.CacheLoot(SeededRandom.From(Seed, 741, zoneId, fill));
    }

    // Starts the refill clock of every emptied cache and refills the ones whose time has come, for every machine.
    private void HostCacheTick(float dt)
    {
        cacheCheck += dt;
        if (cacheCheck < 1f)
        {
            return;
        }

        float elapsed = cacheCheck;
        cacheCheck = 0f;
        foreach (SafehousePlan plan in Safehouses)
        {
            string key = SafehouseRules.CacheKey(plan.Zone, plan.Container);
            if (!searchedSet.Contains(key))
            {
                cacheTimers.Remove(key);
                continue;
            }

            float left = cacheTimers.GetValueOrDefault(key, SafehouseRules.CacheRefillSeconds) - elapsed;
            if (left > 0f)
            {
                cacheTimers[key] = left;
                continue;
            }

            cacheTimers.Remove(key);
            searchedSet.Remove(key);
            if (HasPeers)
            {
                Rpc(nameof(RpcCacheRefilled), plan.Zone, plan.Container);
            }
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcRespawnSet(int building)
    {
        if (IsHost && built)
        {
            HostRespawnSet(Multiplayer.GetRemoteSenderId(), building);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcCacheRefilled(int zone, int container)
    {
        if (built && !IsHost)
        {
            searchedSet.Remove(ContainerKey(zone, container));
        }
    }
}
