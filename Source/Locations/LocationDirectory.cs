namespace Markwardt.ZombieSurvival;

/// <summary>Every location of a world that has to be found, with where it is: the sources, the four specialists, the special places and the survivors in hiding, plus a way to resolve the base, the outposts and the nodes. It is built from the seed alone, so every peer has the same one.</summary>
public sealed class LocationDirectory
{
    private readonly CityMap city;

    private readonly List<LocationInfo> all = [];

    private readonly Dictionary<LocationId, LocationInfo> byId = [];

    /// <summary>Creates the directory of a city from its planned people and places.</summary>
    public LocationDirectory(CityMap city, IReadOnlyList<SurvivorEncounter> survivors, IReadOnlyList<SurvivorEncounter> specialists, IReadOnlyList<SpecialPlan> places)
    {
        this.city = city;
        foreach (KeyValuePair<SourceKind, int> site in city.Sources.OrderBy(s => s.Key))
        {
            SourceDef def = SourceCatalog.Of(site.Key);
            Add(Make(LocationId.Of(site.Key), def.Name, "Source", site.Value, def.Group));
        }

        foreach (SurvivorEncounter encounter in specialists.Where(e => e.Specialist != null))
        {
            Specialist kind = encounter.Specialist!.Value;
            Add(Make(LocationId.Of(kind), $"{encounter.Name}, {SpecialistCatalog.Noun(kind)}", "Specialist", encounter.Home, SpecialistCatalog.Group));
        }

        foreach (SpecialPlan plan in places)
        {
            Add(Make(LocationId.OfPlace(plan.Location.Id), plan.Location.Name, plan.Location.Noun, plan.Building, 0));
        }

        foreach (SurvivorEncounter encounter in survivors)
        {
            Add(Make(LocationId.OfSurvivor(encounter.Id), "A survivor in hiding", "Survivor", encounter.Home, 0));
        }
    }

    /// <summary>Gets every location that has to be found, sources first.</summary>
    public IReadOnlyList<LocationInfo> All => all;

    /// <summary>Returns a location that has to be found, or null.</summary>
    public LocationInfo? Find(LocationId id)
        => byId.GetValueOrDefault(id);

    /// <summary>Returns the locations of a building.</summary>
    public IEnumerable<LocationInfo> InBuilding(int building)
        => all.Where(l => l.Building == building);

    /// <summary>Returns where the base, an outpost or a node is, or null when the campaign has no such thing now. Other kinds are looked up with <see cref="Find"/>.</summary>
    public LocationInfo? Resolve(LocationId id, CampaignState campaign)
    {
        switch (id.Kind)
        {
            case LocationKind.Base when campaign.Base >= 0:
                return Dynamic(id, campaign.Base, "Base");
            case LocationKind.Outpost when campaign.Outposts.Contains(id.Value) && id.Value < CampaignState.NodeBase:
                return Dynamic(id, id.Value, "Outpost");
            case LocationKind.Node when city.NodeOf(id.Value) != null:
                return Dynamic(id, id.Value, "Station");
            default:
                return Find(id);
        }
    }

    private LocationInfo Dynamic(LocationId id, int outpost, string noun)
    {
        (int zone, float x) = city.OutpostSpot(outpost);
        return new LocationInfo
        {
            Id = id,
            Name = city.OutpostName(outpost),
            Noun = noun,
            Building = outpost >= CampaignState.NodeBase ? -1 : outpost,
            Zone = zone,
            X = x,
            Point = city.OutpostPoint(outpost),
            District = city.OutpostDistrict(outpost),
        };
    }

    private LocationInfo Make(LocationId id, string name, string noun, int building, int group)
    {
        BuildingInfo info = city.Buildings[building];
        (int zone, float x) = city.OutpostSpot(building);
        return new LocationInfo { Id = id, Name = name, Noun = noun, Building = building, Zone = zone, X = x, Point = city.BuildingPoint(building), District = city.DistrictOf(info.Street), Group = group };
    }

    private void Add(LocationInfo info)
    {
        all.Add(info);
        byId[info.Id] = info;
    }
}
