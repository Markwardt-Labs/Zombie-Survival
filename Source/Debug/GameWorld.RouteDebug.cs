namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Makes the midtown building nearest to the first station the base, for automated runs.</summary>
    public int DebugRouteBase()
    {
        RouteNode station = City.Nodes[0];
        BuildingInfo start = City.Buildings.Where(b => !b.IsManor && City.DistrictOf(b.Street) == District.Midtown).OrderBy(b => City.BuildingPoint(b.Id).DistanceTo(station.Plane)).First();
        Campaign.SetBase(start.Id);
        BroadcastCampaign();
        return start.Id;
    }

    /// <summary>Claims outposts, buildings and nodes, from the base toward a point on the plane until the point is within reach, for automated runs. Returns the ids claimed.</summary>
    public List<int> DebugClaimToward(Vector2 target, int limit = 12)
    {
        List<int> claimed = [];
        for (int i = 0; i < limit; i++)
        {
            HashSet<int> network = Campaign.Outposts.Append(Campaign.Base).ToHashSet();
            if (network.Any(n => City.OutpostPoint(n).DistanceTo(target) <= CampaignState.OutpostRange))
            {
                break;
            }

            int? hop = City.Buildings.Where(b => !b.IsManor).Select(b => b.Id).Concat(City.Nodes.Select(n => n.Id))
                .Where(id => !Campaign.IsNode(id) && network.Any(n => City.OutpostPoint(n).DistanceTo(City.OutpostPoint(id)) <= Math.Min(n == Campaign.Base ? CampaignState.BaseRange : CampaignState.OutpostRange, CampaignState.OutpostRange)))
                .OrderBy(id => City.OutpostPoint(id).DistanceTo(target))
                .Select(id => (int?)id)
                .FirstOrDefault();
            if (hop == null || !Campaign.AddOutpost(hop.Value))
            {
                break;
            }

            claimed.Add(hop.Value);
        }

        BroadcastCampaign();
        return claimed;
    }

    /// <summary>Claims a node as an outpost without paying, for automated runs.</summary>
    public bool DebugClaim(int id)
    {
        bool added = Campaign.AddOutpost(id);
        BroadcastCampaign();
        return added;
    }

    /// <summary>Gives the first recruitable survivors the keeper role at the first outposts, for automated runs. Returns how many keep one.</summary>
    public int DebugKeepers(int count)
    {
        int kept = 0;
        foreach (int outpost in Campaign.Outposts.Order().Take(count).ToList())
        {
            SurvivorEncounter? encounter = Encounters.FirstOrDefault(e => !Survivors.HasRecruited(e.Id));
            if (encounter != null && Survivors.Add(encounter) && Survivors.TrySetRole(encounter.Id, SurvivorRole.Outpost, outpost))
            {
                kept++;
            }
        }

        BroadcastSurvivors();
        return kept;
    }

    /// <summary>Starts a route incident on an outpost now, for automated runs.</summary>
    public void DebugRouteIncident(RouteIncident kind, int outpost)
        => StartRouteIncident(kind, outpost, 3);

    /// <summary>Empties the fuel in the tank and the bag of the local player, for automated runs.</summary>
    public void DebugEmptyTank()
    {
        fuelLeft = 0f;
        Local.Bag.Remove("fuel", Local.Bag.CountOf("fuel"));
        BagChanged();
    }

    /// <summary>Summarizes the routes, for automated runs.</summary>
    public string DebugRouteSummary()
        => $"base={Campaign.Base} outposts={string.Join(',', Campaign.Outposts.Order())} blocked={string.Join(',', Campaign.Blocked.Order())} network={Campaign.Network().Count} links={Campaign.Links().Count} worstRisk={WorstRisk()} longest={string.Join('>', Campaign.LongestRoute())} pending={routePending} zombies={Zombies.Values.Count(z => z.Alive)}";
}
