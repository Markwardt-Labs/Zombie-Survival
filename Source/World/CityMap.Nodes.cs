namespace Markwardt.ZombieSurvival;

public sealed partial class CityMap
{
    private static readonly string[] stationNames = ["Cityline Station", "Parkside Station", "Harrow Station"];

    private List<RouteNode>? nodes;

    /// <summary>Gets the outpost nodes that are not buildings: the subway stations, the rubble checkpoint of the Medical District and the junctions of the sewers and catacombs. They are built from the zones on first use.</summary>
    public IReadOnlyList<RouteNode> Nodes => nodes ??= BuildNodes();

    /// <summary>Returns the node with an outpost id, or null for a building or an unknown id.</summary>
    public RouteNode? NodeOf(int id)
        => id >= CampaignState.NodeBase && id - CampaignState.NodeBase < Nodes.Count ? Nodes[id - CampaignState.NodeBase] : null;

    /// <summary>Returns the node a point of a zone stands at, or null.</summary>
    public RouteNode? NodeNear(int zone, float x, float reach)
        => Nodes.Where(n => n.Zone == zone && Math.Abs(n.X - x) <= reach).OrderBy(n => Math.Abs(n.X - x)).FirstOrDefault();

    /// <summary>Returns where an outpost, a building or a node, is on the city-wide plane.</summary>
    public Vector2 OutpostPoint(int id)
        => NodeOf(id)?.Plane ?? BuildingPoint(id);

    /// <summary>Returns the zone and x where an outpost is reached: the street in front of a building's door, or the zone of a node.</summary>
    public (int Zone, float X) OutpostSpot(int id)
    {
        if (NodeOf(id) is { } node)
        {
            return (node.Zone, node.X);
        }

        BuildingInfo building = Buildings[id];
        return building.IsManor ? (Manor.StreetZone, StreetWidth - 200f) : (building.Street, building.DoorX);
    }

    /// <summary>Returns the district an outpost lies in.</summary>
    public District OutpostDistrict(int id)
        => NodeOf(id) is { } node ? Zones[node.Zone].District : Zones[OutpostSpot(id).Zone].District;

    /// <summary>Returns how the place of an outpost is crossed.</summary>
    public AccessType OutpostAccess(int id)
        => NodeOf(id) is { } node ? Zones[node.Zone].Access : Zones[OutpostSpot(id).Zone].Access;

    /// <summary>Returns the name of an outpost, a building or a node.</summary>
    public string OutpostName(int id)
        => NodeOf(id)?.Name ?? Buildings[id].Name;

    private List<RouteNode> BuildNodes()
    {
        List<RouteNode> list = [];
        ZoneInfo subway = Zones[TunnelInto(District.Downtown)];
        int station = 0;
        foreach (GateInfo gate in subway.Gates.Where(g => g.Kind == GateKind.StationStairs).OrderBy(g => g.Position))
        {
            float x = Math.Min(gate.Position + 100f, subway.Floor.End.X - 40f);
            list.Add(new RouteNode { Id = CampaignState.NodeBase + list.Count, Name = stationNames[station++], Kind = RouteNodeKind.Station, Zone = subway.Id, X = x, Plane = CampaignState.AccessPlane(subway.District, x) });
        }

        ZoneInfo medical = Zones[StreetZoneOf(District.Medical)];
        GateInfo edge = medical.Gates.First(g => g.Kind == GateKind.RubbleEdge);
        list.Add(new RouteNode { Id = CampaignState.NodeBase + list.Count, Name = "Mercy Checkpoint", Kind = RouteNodeKind.Checkpoint, Zone = medical.Id, X = edge.Position + 110f, Plane = CampaignState.Plane(medical.Id, edge.Position + 110f) });
        foreach (District district in new[] { District.Military, District.Industrial, District.Waterfront, District.OldTown })
        {
            ZoneInfo tunnel = Zones[TunnelInto(district)];
            float x = tunnel.Width / 2f;
            string name = tunnel.Name.StartsWith("The ", StringComparison.Ordinal) ? tunnel.Name[4..] : tunnel.Name;
            list.Add(new RouteNode { Id = CampaignState.NodeBase + list.Count, Name = $"{name} Junction", Kind = RouteNodeKind.Junction, Zone = tunnel.Id, X = x, Plane = CampaignState.AccessPlane(district, x) });
        }

        return list;
    }
}
