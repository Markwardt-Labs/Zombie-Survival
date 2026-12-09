namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, IReadOnlyList<LairSite>> lairSites = [];

    private readonly Dictionary<(int Zone, int Index), int> lairOccupants = [];

    private readonly HashSet<(int Zone, int Index)> lairSpent = [];

    /// <summary>Gets the lair sites of a street, planned once from the finished street (<see cref="LairPlan"/>).</summary>
    public IReadOnlyList<LairSite> LairSitesOf(int zone)
    {
        if (!lairSites.TryGetValue(zone, out IReadOnlyList<LairSite>? sites))
        {
            sites = LairPlan.Sites(City.Zones[zone], City.Rubble, Seed);
            lairSites[zone] = sites;
        }

        return sites;
    }

    /// <summary>Fills the lairs near players and lets go of the ones nobody is near: the guard of a pen, cage or nest stands in it and the gnawer lies buried beside its rubble while a player is within <see cref="LairPlan.WakeRange"/>. A guard that dies or a gnawer that has burst out is spent for good; a zombie that was only removed for being far from everyone is replaced when someone comes back (host only).</summary>
    private void HostTickLairSites()
    {
        foreach (((int Zone, int Index) key, int id) in lairOccupants.ToList())
        {
            if (!Zombies.TryGetValue(id, out ZombieActor? zombie))
            {
                lairOccupants.Remove(key);
            }
            else if (!zombie.Alive || (zombie.Kind == ZombieKind.Gnawer && zombie.State != ZombieState.Dormant))
            {
                lairOccupants.Remove(key);
                lairSpent.Add(key);
            }
        }

        int group = ZombieGroup;
        foreach (PlayerActor player in Players.Values.Where(p => !p.Dead).ToList())
        {
            ZoneInfo zone = City.Zones[player.Zone];
            if (zone.Kind != ZoneKind.Street)
            {
                continue;
            }

            foreach (LairSite site in LairSitesOf(zone.Id))
            {
                (int, int) key = (site.Zone, site.Index);
                if (lairSpent.Contains(key) || lairOccupants.ContainsKey(key) || !LairPlan.Open(site, group) || !LairPlan.InRange(site, player.Position))
                {
                    continue;
                }

                ZombieActor guard = SpawnZombie(site.Kind, site.Zone, site.Spot);
                if (site.Kind != ZombieKind.Gnawer)
                {
                    guard.Tether = site.Spot;
                }

                lairOccupants[key] = guard.Id;
            }
        }
    }

    /// <summary>Returns how many lair sites are occupied now.</summary>
    internal int LairsOccupied => lairOccupants.Count;
}
