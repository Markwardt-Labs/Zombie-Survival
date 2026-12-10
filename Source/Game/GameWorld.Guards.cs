namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly float guardZombieWake = 1000f;

    private static readonly float guardRaiderWake = 850f;

    // Stands in for a cache of the raiders of an ambush: its loot was taken before they showed, so they are kept for as long as they live and stay.
    private static readonly string ambushCache = "ambush";

    private readonly Dictionary<int, (List<int> Sites, string Cache)> zombieGuards = [];

    private readonly Dictionary<int, (List<int> Sites, string Cache)> hostileGuards = [];

    private readonly List<GuardSave> sleepingGuards = [];

    private readonly Dictionary<int, HostileBand> restoredBands = [];

    private float guardTimer;

    // Whatever an event spawned along with loot to open or search is that loot's guard.
    private void TagGuards(int firstZombie, int firstHostile, int firstSite, HashSet<string> cachesBefore)
    {
        List<int> sites = eventSites.Where(s => s.Id >= firstSite && s.CanOpen).Select(s => s.Id).ToList();
        string cache = eventCaches.FirstOrDefault(c => !cachesBefore.Contains(c)) ?? string.Empty;
        if (sites.Count == 0 && cache.Length == 0)
        {
            return;
        }

        foreach (int id in Zombies.Keys.Where(id => id >= firstZombie))
        {
            zombieGuards[id] = (sites, cache);
        }

        foreach (int id in Hostiles.Keys.Where(id => id >= firstHostile))
        {
            hostileGuards[id] = (sites, cache);
        }
    }

    private bool LootLeft(List<int> sites, string cache)
        => cache == ambushCache || (cache.Length > 0 && eventCaches.Contains(cache)) || eventSites.Any(s => s.CanOpen && sites.Contains(s.Id));

    private List<GuardSave> GuardsToSave()
    {
        List<GuardSave> saves = sleepingGuards.Where(g => LootLeft(g.Sites, g.Cache)).ToList();
        foreach ((int id, (List<int> sites, string cache)) in zombieGuards.OrderBy(g => g.Key))
        {
            if (Zombies.TryGetValue(id, out ZombieActor? zombie) && zombie.Alive && !zombie.Leaving && !zombie.Horde && LootLeft(sites, cache))
            {
                saves.Add(new GuardSave { Kind = (int)zombie.Kind, Variant = zombie.Variant, Zone = zombie.Zone, X = zombie.Position.X, Y = zombie.Position.Y, Health = zombie.Health / zombie.MaxHealth, Sites = sites, Cache = cache, Building = zombie.HomeBuilding });
            }
        }

        foreach ((int id, (List<int> sites, string cache)) in hostileGuards.OrderBy(g => g.Key))
        {
            if (Hostiles.TryGetValue(id, out HostileActor? hostile) && hostile.Alive && !hostile.Fleeing && hostile.Band?.Leaving != true && LootLeft(sites, cache))
            {
                saves.Add(new GuardSave { Hostile = true, Kind = (int)hostile.Kind, Variant = hostile.Variant, Zone = hostile.Zone, X = hostile.Position.X, Y = hostile.Position.Y, Health = hostile.Health / hostile.MaxHealth, Sites = sites, Cache = cache, Band = hostile.Band?.Id ?? -1, BandAge = hostile.Band?.Age ?? 0f });
            }
        }

        return saves;
    }

    private void LoadGuards(IEnumerable<GuardSave> guards)
        => sleepingGuards.AddRange(guards.Where(g => g.Zone >= 0 && g.Zone < City.Zones.Count && g.Health > 0f && (g.Hostile ? Enum.IsDefined((HostileKind)g.Kind) : Enum.IsDefined((ZombieKind)g.Kind))));

    // A saved guard is only put down once a player is near, since one put down far from everyone would be cleared away again and leave the loot open (host only).
    private void TickGuards(float dt)
    {
        guardTimer -= dt;
        if (guardTimer > 0f || sleepingGuards.Count == 0)
        {
            return;
        }

        guardTimer = 0.5f;
        foreach (GuardSave guard in sleepingGuards.ToList())
        {
            if (!LootLeft(guard.Sites, guard.Cache))
            {
                sleepingGuards.Remove(guard);
                continue;
            }

            Vector2 spot = new(guard.X, guard.Y);
            float wake = guard.Hostile ? guardRaiderWake : guardZombieWake;
            if (City.Zones[guard.Zone].IsStreetLike && !Players.Values.Any(p => !p.Dead && p.Zone == guard.Zone && p.Position.DistanceTo(spot) < wake))
            {
                continue;
            }

            sleepingGuards.Remove(guard);
            WakeGuard(guard, spot);
        }
    }

    private void WakeGuard(GuardSave guard, Vector2 spot)
    {
        if (!guard.Hostile)
        {
            ZombieActor zombie = SpawnZombie((ZombieKind)guard.Kind, guard.Zone, spot, guard.Variant);
            zombie.Health = zombie.MaxHealth * Math.Clamp(guard.Health, 0.05f, 1f);
            zombie.HomeBuilding = guard.Building;
            zombieGuards[zombie.Id] = (guard.Sites, guard.Cache);
            return;
        }

        HostileBand? band = null;
        if (guard.Band >= 0)
        {
            if (!restoredBands.TryGetValue(guard.Band, out band))
            {
                band = new HostileBand(nextBandId++, HostileBandKind.Caravan) { Age = guard.BandAge };
                restoredBands[guard.Band] = band;
            }

            if (!bands.Contains(band))
            {
                bands.Add(band);
            }
        }

        HostileActor hostile = SpawnHostile((HostileKind)guard.Kind, guard.Zone, spot, band, guard.Variant);
        hostile.Health = hostile.MaxHealth * Math.Clamp(guard.Health, 0.05f, 1f);
        hostileGuards[hostile.Id] = (guard.Sites, guard.Cache);
        if (guard.Cache == ambushCache && Players.Values.Where(p => !p.Dead && p.Zone == guard.Zone).OrderBy(p => p.Position.DistanceTo(spot)).FirstOrDefault() is { } target)
        {
            hostile.AssignTarget(target.PeerId);
        }
    }
}
