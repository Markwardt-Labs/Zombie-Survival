namespace Markwardt.ZombieSurvival;

public class LandmarkTests(Node testScene) : TestClass(testScene)
{
    private static readonly BuildingType[] landmarks = [.. Enum.GetValues<BuildingType>().Where(BuildingTypes.IsLandmark)];

    // The building kinds of the four ordinary streets of seed 12345 as generated before the landmark kinds existed.
    private static readonly string[] oldStreets =
    [
        "School,House,Apartments,Warehouse,Diner,Highrise,CornerShop,Pharmacy,Tenement,Office,Garage,Hardware,Brownstone,PoliceStation,CornerShop,Apartments,CornerShop,Garage,Pharmacy,Apartments,Brownstone,Hotel,Tenement,Bakery,Highrise,Garage,PoliceStation",
        "Garage,Office,CornerShop,Garage,Office,Cottage,Bakery,CornerShop,Garage,Office,Theater,Bank,Apartments,Bakery,House,Tenement,Highrise,School,Church,Tenement,Cottage,Bar,Pharmacy,Bank,Garage,Highrise,Bakery,Hardware,Apartments,Hotel,Highrise",
        "Brownstone,Diner,Tenement,Clinic,House,Tenement,Hardware,Library,Supermarket,Cottage,Warehouse,CornerShop,Theater,Cottage,Diner,Office,Bar,Laundromat,Tenement,Pharmacy,Office,Clinic,Apartments,Brownstone,Office,Bakery,House,Apartments,Tenement,Laundromat,Diner,House,Office,Hardware",
        "Highrise,Bar,Warehouse,Cottage,Office,Bar,Clinic,PoliceStation,Apartments,Diner,House,Highrise,Apartments,Clinic,Laundromat,Tenement,Bakery,Apartments,Garage,Bar,Tenement,Highrise,Hardware,Theater,Brownstone,Tenement,Warehouse,Apartments,Bakery,Tenement,Hotel",
    ];

    private static readonly int[] seeds = [7, 123, 5, 12345, 99, 2024];

    [Test]
    public void TheOrdinaryStreetsOfASeedAreUnchangedByTheLandmarkKinds()
    {
        CityMap map = CityMap.Generate(12345);
        for (int street = 0; street < oldStreets.Length; street++)
        {
            string actual = string.Join(",", map.Buildings.Where(b => b.Street == street && !b.IsManor).Select(b => b.Type));
            actual.ShouldBe(oldStreets[street], $"street {street}");
        }
    }

    [Test]
    public void LandmarkKindsAreAppendedAfterTheOldOnes()
    {
        landmarks.Length.ShouldBe(11);
        Enum.GetValues<BuildingType>().Where(t => !BuildingTypes.IsLandmark(t)).Max().ShouldBe(BuildingType.Manor);
        landmarks.ShouldAllBe(t => (int)t > (int)BuildingType.Manor);
    }

    [Test]
    public void EveryLandmarkHasASizeInRange()
    {
        foreach (BuildingType type in landmarks)
        {
            Vector2I range = BuildingSizes.Range(type);
            range.X.ShouldBeGreaterThanOrEqualTo(200, $"{type}");
            range.Y.ShouldBeLessThanOrEqualTo(420, $"{type}");
            range.Y.ShouldBeGreaterThan(range.X);
            BuildingSizes.WallRange(type).X.ShouldBeGreaterThan(150);
        }
    }

    [Test]
    public void EveryLandmarkPaintsAnImageWithWindowsAndADoor()
    {
        foreach (BuildingType type in landmarks)
        {
            BuildingKind kind = Enum.Parse<BuildingKind>(type.ToString());
            Vector2I range = FacadePainter.WidthRange(kind);
            for (int ruin = 0; ruin <= 3; ruin++)
            {
                FacadeResult facade = FacadePainter.Paint(new FacadeSpec { Kind = kind, Seed = 31 + ruin, Width = range.X + 20, Ruin = ruin });
                Image image = facade.Texture.GetImage();
                int solid = 0;
                for (int y = 0; y < image.GetHeight(); y += 2)
                {
                    for (int x = 0; x < image.GetWidth(); x += 2)
                    {
                        solid += image.GetPixel(x, y).A > 0.5f ? 1 : 0;
                    }
                }

                solid.ShouldBeGreaterThan(2000, $"{type} ruin {ruin}");
                facade.Openings.Count.ShouldBeGreaterThan(0, $"{type} ruin {ruin}");
                facade.Floors.ShouldBeInRange(1, 4);
                facade.DoorOpening.Size.X.ShouldBeGreaterThan(8);
                facade.Name.ShouldNotBeNullOrWhiteSpace();
            }
        }
    }

    [Test]
    public void EveryLandmarkKindFollowsAnOrdinaryInterior()
    {
        foreach (BuildingType type in landmarks)
        {
            BuildingTypes.IsLandmark(BuildingTypes.InteriorOf(type)).ShouldBeFalse();
            InteriorGenerator.Programs(type).ShouldNotBeEmpty();
            InteriorGenerator.Programs(type).ShouldBe(InteriorGenerator.Programs(BuildingTypes.InteriorOf(type)));
        }
    }

    [Test]
    public void DistrictStreetsAreDeterministic()
    {
        foreach (int seed in seeds)
        {
            string Describe(CityMap map) => string.Join(";", map.Buildings.Where(b => map.DistrictOf(b.Street) >= District.Downtown).Select(b => $"{b.Type}{b.Name}{b.Width}{b.CenterX}"));
            Describe(CityMap.Generate(seed)).ShouldBe(Describe(CityMap.Generate(seed)));
        }
    }

    [Test]
    public void EveryPlannedDistrictHasItsLandmarks()
    {
        (District District, BuildingType[] Types)[] expected =
        [
            (District.Downtown, [BuildingType.PowerPlant, BuildingType.RadioTower]),
            (District.Medical, [BuildingType.Hospital]),
            (District.Military, [BuildingType.Armory, BuildingType.Barracks]),
            (District.Industrial, [BuildingType.Foundry, BuildingType.ConstructionYard]),
            (District.Waterfront, [BuildingType.PumpStation, BuildingType.GridHub]),
            (District.OldTown, [BuildingType.CivilDefense, BuildingType.Cathedral]),
        ];
        foreach (int seed in seeds)
        {
            CityMap map = CityMap.Generate(seed);
            foreach ((District district, BuildingType[] types) in expected)
            {
                List<BuildingType> built = map.Buildings.Where(b => !b.IsManor && map.DistrictOf(b.Street) == district).Select(b => b.Type).ToList();
                foreach (BuildingType type in types)
                {
                    built.ShouldContain(type, $"seed {seed} {district}");
                }

                built.Where(BuildingTypes.IsLandmark).ShouldAllBe(t => types.Contains(t), $"seed {seed} {district} has a landmark of another district");
            }

            map.Buildings.Where(b => !b.IsManor && map.DistrictOf(b.Street) < District.Downtown).ShouldAllBe(b => !BuildingTypes.IsLandmark(b.Type));
        }
    }

    [Test]
    public void SourcesOfTheLaterGroupsStandInLandmarks()
    {
        foreach (int seed in seeds)
        {
            CityMap map = CityMap.Generate(seed);
            foreach (SourceDef def in SourceCatalog.All.Where(d => d.Group >= 3))
            {
                BuildingInfo building = map.Buildings[map.Sources[def.Kind]];
                bool ok = BuildingTypes.IsLandmark(building.Type) || def.Kind == SourceKind.Medicine;
                ok.ShouldBeTrue($"seed {seed} {def.Kind} is in a {building.Type}");
            }
        }
    }

    [Test]
    public void LandmarkBuildingsKeepTheirDistrictNames()
    {
        CityMap map = CityMap.Generate(7);
        foreach (BuildingInfo building in map.Buildings.Where(b => BuildingTypes.IsLandmark(b.Type)))
        {
            building.Name.ShouldNotBeNullOrWhiteSpace();
        }

        map.Buildings.First(b => b.Type == BuildingType.Hospital).Name.ShouldContain("Hospital");
        map.Buildings.First(b => b.Type == BuildingType.Cathedral).Name.ShouldContain("Cathedral");
    }
}
