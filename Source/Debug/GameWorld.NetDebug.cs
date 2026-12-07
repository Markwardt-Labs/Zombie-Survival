namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Returns a short stable hash of strings, for comparing state between machines in automated runs.</summary>
    public static string DebugHash(IEnumerable<string> values)
    {
        uint hash = 2166136261u;
        foreach (string value in values.Order(StringComparer.Ordinal))
        {
            foreach (char c in value)
            {
                hash = (hash ^ c) * 16777619u;
            }

            hash = (hash ^ 0x7Cu) * 16777619u;
        }

        return hash.ToString("x8", System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>Describes the host owned state that every machine must agree on, for automated runs: searched set, found stashes, doors, story, traps, flares, campfires, trader, event sites and the base stash.</summary>
    public string DebugNetDigest()
    {
        string secrets = string.Join(',', Secrets.Where(s => IsSecretFound(s.Building)).Select(s => s.Building).Order());
        string stash = DebugHash(Manor.Stash.Where(s => s.Value > 0).Select(s => $"{s.Key}={s.Value}"));
        string trade = trader == null ? "none" : $"{trader.Id}@{trader.Zone}:{string.Join('/', trader.Offers.Select(o => o.Stock))}";
        string doorHash = DebugHash(City.Gates.Where(g => g.HasDoor).Select(g => g.DoorId).Concat(City.DoorwaysById.Keys).Distinct().Select(id => $"{id}:{Door(id).Open}:{Door(id).Barricade}:{Door(id).BraceProp}"));
        string trapList = string.Join(',', traps.All.Where(t => !t.Sprung).Select(t => $"{t.Id}:{t.Kind}:{t.Owner}").Order());
        string eventSiteList = string.Join(',', eventSites.Select(s => $"{s.Id}:{s.Kind}:{(s.Opened ? 1 : 0)}").Order());
        string fires = string.Join(',', campfires.Select(f => f.Id).Order());
        string flareIds = string.Join(',', flares.Select(f => f.Id).Order());
        return $"searched={searchedSet.Count}/{DebugHash(searchedSet)} secrets=[{secrets}] stash={stash} story={storyDone.Count}/{DebugHash(storyDone)} ending={endingSeen} trader={trade} doors={doorHash} cleared={clearedBuildings.Count} rubble={clearedRubble.Count} traps=[{trapList}] flares=[{flareIds}] fires=[{fires}] sites=[{eventSiteList}] event={eventKind} manor={Manor.Reached}/{Manor.Upgrades.Count} party={partyActors.Count}";
    }

    /// <summary>Describes what may legitimately differ between machines or settle a moment later, for automated runs.</summary>
    public string DebugNetLocal()
        => $"hour={lighting.Cycle.Hour:0.0} phase={Phase} peers={Players.Count} bag={DebugBagDigest()} zone={Local.Zone}";

    /// <summary>Returns the local hour of the day, for automated runs.</summary>
    public float DebugHour => lighting.Cycle.Hour;

    /// <summary>Returns the respawn building the host stored for a player name, or minus one, for automated runs.</summary>
    public int DebugRespawnOf(string name)
        => respawnPoints.GetValueOrDefault(name, -1);

    /// <summary>Returns the number of times a guard strike was shown in the local zone, for automated runs.</summary>
    public int DebugStrikesShown => strikesShown;

    /// <summary>Returns the total health of the living zombies of a zone, for automated runs.</summary>
    public float DebugZoneHealth(int zone)
        => Zombies.Values.Where(z => z.Zone == zone && z.Alive).Sum(z => z.Health);

    /// <summary>Opens the hidden stash of a building for a peer through the real host path, for automated runs (host only).</summary>
    public void DebugFindSecret(int peer, int building)
        => HostSecret(peer, building);

    /// <summary>Searches a container for a peer through the real host path, for automated runs (host only).</summary>
    public void DebugSearchFor(int peer, int zone, int container)
        => HostSearch(peer, zone, container);

    /// <summary>Describes the saved profile of a player name that left, for automated runs (host only).</summary>
    public string DebugSavedProfile(string name)
        => savedPlayers.TryGetValue(name, out PlayerSave? save) ? $"bag={DebugHash(save.Inventory.Slots.Where(s => s != null).Select(s => $"{s!.Id}x{s.Count}:{s.Loaded}"))} respawn={save.Respawn} health={save.Health:0}" : "none";

    /// <summary>Describes the bag of the local player as sorted item counts, for automated runs.</summary>
    public string DebugBagDigest()
        => DebugHash(Local.Bag.Slots.Where(s => s != null).Select(s => $"{s!.Id}x{s.Count}:{s.Loaded}"));

    /// <summary>Empties the bag of the local player, for automated runs.</summary>
    public void DebugClearBag()
    {
        Array.Fill(Local.Bag.Slots, null);
        BagChanged();
    }

    /// <summary>Removes every zombie of a zone except the ones named, for automated runs (host only).</summary>
    public void DebugClearZoneExcept(int zone, HashSet<int> keep)
    {
        foreach (ZombieActor zombie in Zombies.Values.Where(z => z.Zone == zone && !keep.Contains(z.Id)).ToList())
        {
            RemoveZombie(zombie);
        }
    }

    /// <summary>Returns the ids of the peers other than this machine, for automated runs.</summary>
    public List<int> DebugOtherPeers()
        => Players.Keys.Where(k => k != Local.PeerId).ToList();
}
