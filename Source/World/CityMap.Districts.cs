namespace Markwardt.ZombieSurvival;

public sealed partial class CityMap
{
    /// <summary>The width of the street of each planned district.</summary>
    public static readonly int DistrictStreetWidth = 3200;

    /// <summary>The number of planned districts beyond midtown, from Downtown to Old Town.</summary>
    public static readonly int PlannedDistricts = 6;

    private static readonly int sewerWidth = 2400;

    private readonly List<RubbleSite> rubble = [];

    private AccessPlan plan = new();

    /// <summary>Gets the heaps of rubble that block the collapsed streets of the Medical District.</summary>
    public IReadOnlyList<RubbleSite> Rubble => rubble;

    /// <summary>Returns the zone id of the street of a planned district, from Downtown to Old Town.</summary>
    public static int StreetZoneOf(District district)
        => StreetCount + (int)district - (int)District.Downtown;

    /// <summary>Returns the zone id of the tunnel that leads into a district, or minus one when it is reached without one (the Medical District).</summary>
    public int TunnelInto(District district)
        => district switch
        {
            District.Downtown => TunnelBase,
            District.Military => TunnelBase + 1,
            District.Industrial => TunnelBase + 2,
            District.Waterfront => TunnelBase + 3,
            District.OldTown => TunnelBase + 4,
            _ => -1,
        };

    private static int TunnelBase => StreetCount + PlannedDistricts;

    private void BuildDistrictZones()
    {
        SeededRandom random = SeededRandom.From(Seed, 6);
        List<float> stations = [random.Range(300, 600), random.Range(1100, 1400), random.Range(1900, 2200)];
        if (random.Chance(0.4f))
        {
            stations.RemoveAt(random.Int(0, 3));
        }

        plan = new AccessPlan
        {
            Stations = stations.Select(x => MathF.Round(x)).ToArray(),
            SubwayX = MathF.Round(random.Range(1550, 1750)),
            RubbleX = MathF.Round(random.Range(2650, 2800)),
            MedicalManholeX = MathF.Round(random.Range(350, 500)),
            Heaps = [MathF.Round(random.Range(2250, 2400)), MathF.Round(random.Range(1550, 1700)), MathF.Round(random.Range(900, 1050))],
            MilitaryArrival = MathF.Round(random.Range(350, 600)),
            MilitaryManholeX = MathF.Round(random.Range(2500, 2800)),
            IndustrialArrival = MathF.Round(random.Range(350, 600)),
            LargeSewerX = MathF.Round(random.Range(2500, 2800)),
            WaterfrontArrival = MathF.Round(random.Range(350, 600)),
            CatacombX = MathF.Round(random.Range(2500, 2800)),
            OldTownArrival = MathF.Round(random.Range(350, 600)),
        };
        string[] streetNames = ["Cityline Avenue", "Mercy Row", "Harrow Road", "Greywater Works", "Basin Quay", "Old Town Square"];
        District[] districts = [District.Downtown, District.Medical, District.Military, District.Industrial, District.Waterfront, District.OldTown];
        for (int i = 0; i < PlannedDistricts; i++)
        {
            ZoneInfo street = AddZone(ZoneKind.Street, DistrictStreetWidth, ZoneHeight, new Rect2(40, FloorTop, DistrictStreetWidth - 80, FloorBottom - FloorTop), streetIndex: StreetCount + i, seed: SeededRandom.From(Seed, 2, StreetCount + i).Int(1, int.MaxValue), name: streetNames[i]);
            street.District = districts[i];
            street.Access = AccessOf(districts[i]);
        }

        AddTunnel(District.Downtown, DistrictStreetWidth, 216, 120, "Cityline Subway");
        AddTunnel(District.Military, sewerWidth, 216, 120, "Mercy Sewer");
        AddTunnel(District.Industrial, sewerWidth, 216, 120, "Harrow Sewer");
        AddTunnel(District.Waterfront, sewerWidth, 216, 120, "The Basin Culvert");
        AddTunnel(District.OldTown, sewerWidth, 236, 92, "The Catacombs");
        alleyPlans[StreetZoneOf(District.Downtown)] = [plan.RubbleX];
    }

    private void AddTunnel(District district, int width, int top, int depth, string name)
    {
        int index = Zones.Count;
        ZoneInfo tunnel = AddZone(ZoneKind.Tunnel, width, ZoneHeight, new Rect2(40, top, width - 80, depth), streetIndex: index, seed: SeededRandom.From(Seed, 2, index).Int(1, int.MaxValue), name: name);
        tunnel.District = district;
        tunnel.Access = AccessOf(district);
    }

    private static AccessType AccessOf(District district)
        => district switch
        {
            District.Downtown => AccessType.Subway,
            District.Medical => AccessType.Rubble,
            District.Military or District.Industrial => AccessType.Sewer,
            District.Waterfront => AccessType.LargeSewer,
            District.OldTown => AccessType.Catacomb,
            _ => AccessType.Street,
        };

    private void FillDistrictStreets()
    {
        for (int i = 0; i < PlannedDistricts; i++)
        {
            District district = District.Downtown + i;
            int[] counts = new int[Enum.GetValues<BuildingType>().Length];
            FillStreet(SeededRandom.From(Seed, 5, i), counts, StreetZoneOf(district), DistrictProfiles.Of(district));
        }
    }

    private void ConnectDistricts()
    {
        ZoneInfo downtown = Zones[StreetZoneOf(District.Downtown)];
        ZoneInfo medical = Zones[StreetZoneOf(District.Medical)];
        ZoneInfo military = Zones[StreetZoneOf(District.Military)];
        ZoneInfo industrial = Zones[StreetZoneOf(District.Industrial)];
        ZoneInfo waterfront = Zones[StreetZoneOf(District.Waterfront)];
        ZoneInfo oldTown = Zones[StreetZoneOf(District.OldTown)];
        ZoneInfo subway = Zones[TunnelInto(District.Downtown)];
        ZoneInfo sewerA = Zones[TunnelInto(District.Military)];
        ZoneInfo sewerB = Zones[TunnelInto(District.Industrial)];
        ZoneInfo large = Zones[TunnelInto(District.Waterfront)];
        ZoneInfo catacomb = Zones[TunnelInto(District.OldTown)];

        float entrance = ClearX(Zones[0], plan.SubwayX, 80f);
        GateInfo subwayEntrance = Connect(Zones[0], GateSide.North, entrance, subway, entrance, GateKind.SubwayEntrance, 30, false).A;
        foreach (float station in plan.Stations)
        {
            Connect(subway, GateSide.North, station, downtown, station, GateKind.StationStairs, 30, false);
        }

        GateInfo rubbleEdge = Connect(downtown, GateSide.North, plan.RubbleX, medical, plan.RubbleX, GateKind.RubbleEdge, 34, false).A;
        AddRubble(medical);
        GateInfo medicalManhole = ConnectManhole(medical, ClearX(medical, plan.MedicalManholeX, 80f), sewerA, plan.MilitaryArrival, military);
        GateInfo militaryManhole = ConnectManhole(military, ClearX(military, plan.MilitaryManholeX, 80f), sewerB, plan.IndustrialArrival, industrial);
        GateInfo largeSewer = Connect(industrial, GateSide.North, ClearX(industrial, plan.LargeSewerX, 80f), large, 300, GateKind.LargeSewer, 30, false).A;
        Connect(large, GateSide.North, sewerWidth - 300, waterfront, plan.WaterfrontArrival, GateKind.LargeSewer, 30, false);
        GateInfo hidden = Connect(waterfront, GateSide.North, ClearX(waterfront, plan.CatacombX, 80f), catacomb, 300, GateKind.Catacomb, 30, false).A;
        Connect(catacomb, GateSide.North, sewerWidth - 300, oldTown, plan.OldTownArrival, GateKind.Catacomb, 30, false);
        entrances = [subwayEntrance.Id, rubbleEdge.Id, medicalManhole.Id, militaryManhole.Id, largeSewer.Id, hidden.Id];
    }

    private GateInfo ConnectManhole(ZoneInfo street, float streetX, ZoneInfo sewer, float arrival, ZoneInfo next)
    {
        GateInfo down = Connect(street, GateSide.North, streetX, sewer, 300, GateKind.Manhole, 26, false).A;
        Connect(sewer, GateSide.North, sewerWidth - 300, next, arrival, GateKind.Manhole, 26, false);
        return down;
    }

    private int[] entrances = [];

    private void AddRubble(ZoneInfo street)
    {
        foreach (float planned in plan.Heaps)
        {
            float x = ClearX(street, planned, 100f);
            Rect2 block = new(x - 58, FloorTop, 116, FloorBottom - FloorTop);
            rubble.Add(new RubbleSite { Id = rubble.Count, Zone = street.Id, X = x, Block = block });
            street.Blockers.Add(block);
        }
    }

    /// <summary>Finds an x for a gate near a wanted one that is away from every front door, alley and other gate of the street, and stands in front of a wall.</summary>
    private float ClearX(ZoneInfo street, float wanted, float spacing)
    {
        List<float> others = street.Gates.Select(g => g.Position).ToList();
        others.AddRange(Buildings.Where(b => b.Street == street.Id && !b.IsManor).Select(b => b.DoorX));
        float limit = street.Id == 0 ? Manor.SpanX0 - 140 : street.Width - 160;
        for (int step = 0; step < 60; step++)
        {
            foreach (float candidate in new[] { wanted + (step * 24f), wanted - (step * 24f) })
            {
                if (candidate > 260 && candidate < limit && others.All(o => Math.Abs(o - candidate) >= spacing) && rubble.All(r => r.Zone != street.Id || Math.Abs(r.X - candidate) > 140f))
                {
                    return MathF.Round(candidate);
                }
            }
        }

        return MathF.Round(wanted);
    }

    private void AssignDistricts()
    {
        DistrictInfo suburbs = new() { District = District.Suburbs, Access = AccessType.Street, Name = "Residential Suburbs" };
        DistrictInfo midtown = new() { District = District.Midtown, Access = AccessType.Street, Name = "Midtown" };
        Districts.Add(suburbs);
        Districts.Add(midtown);
        for (int street = 0; street < StreetCount; street++)
        {
            DistrictInfo info = street >= StreetCount / 2 ? suburbs : midtown;
            info.Streets.Add(street);
            Zones[street].District = info.District;
        }

        string[] names = ["Downtown", "Medical District", "Military Reserve", "Industrial Zone", "Waterfront Basin", "Old Town"];
        for (int i = 0; i < PlannedDistricts; i++)
        {
            District district = District.Downtown + i;
            DistrictInfo info = new() { District = district, Access = AccessOf(district), Name = names[i] };
            info.Streets.Add(StreetZoneOf(district));
            if (TunnelInto(district) >= 0)
            {
                info.AccessZones.Add(TunnelInto(district));
            }
            else
            {
                info.AccessZones.Add(StreetZoneOf(district));
            }

            info.Entrances.Add(entrances[i]);
            Districts.Add(info);
        }

        Zones[Manor.YardZone].District = District.Midtown;
        foreach (ZoneInfo zone in Zones.Where(z => z.IsRoom || z.IsRoof))
        {
            zone.District = Zones[Buildings[zone.BuildingId].IsManor ? Manor.StreetZone : Buildings[zone.BuildingId].Street].District;
        }
    }

    private void PlaceDistrictProps()
    {
        for (int i = 0; i < PlannedDistricts; i++)
        {
            ZoneInfo street = Zones[StreetZoneOf(District.Downtown + i)];
            PlaceProps(SeededRandom.From(Seed, 3, street.Id), street);
            DistrictDressing.Street(this, street, SeededRandom.From(Seed, 8, street.Id));
            AddVariety(street);
        }

        for (int i = 0; i < PlannedDistricts - 1; i++)
        {
            ZoneInfo tunnel = Zones[TunnelBase + i];
            DistrictDressing.Tunnel(this, tunnel, SeededRandom.From(Seed, 9, tunnel.Id));
            DistrictDressing.TunnelMore(tunnel, SeededRandom.From(Seed, 9100, tunnel.Id));
            DistrictDressing.TunnelSixth(tunnel, SeededRandom.From(Seed, 9200, tunnel.Id));
        }
    }

    /// <summary>The planned x of every gate of the districts, before they are moved off doors.</summary>
    private sealed class AccessPlan
    {
        public float[] Stations { get; init; } = [];

        public float SubwayX { get; init; }

        public float RubbleX { get; init; }

        public float MedicalManholeX { get; init; }

        public float[] Heaps { get; init; } = [];

        public float MilitaryArrival { get; init; }

        public float MilitaryManholeX { get; init; }

        public float IndustrialArrival { get; init; }

        public float LargeSewerX { get; init; }

        public float WaterfrontArrival { get; init; }

        public float CatacombX { get; init; }

        public float OldTownArrival { get; init; }
    }
}
