namespace Markwardt.ZombieSurvival;

public class ArtVarietyTests(Node testScene) : TestClass(testScene)
{
    private static int Hash(Image image)
        => HashCode.Combine(image.GetWidth(), image.GetHeight(), Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData())));

    [Test]
    public void RoomSurfacesAreDeterministicAndUseManyWallAndFloorVariants()
    {
        CityMap city = TestCities.Get(15);
        HashSet<int> walls = [];
        HashSet<int> floors = [];
        HashSet<SurfaceWear> wears = [];
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Sections.Count > 0))
        {
            SurfaceLook[] first = InteriorSurfaces.ForZone(zone, city);
            SurfaceLook[] second = InteriorSurfaces.ForZone(zone, city);
            first.ShouldBe(second);
            foreach (SurfaceLook look in first)
            {
                look.Wall.ShouldBeInRange(0, InteriorSurfaces.WallVariants - 1);
                look.Floor.ShouldBeInRange(0, InteriorSurfaces.FloorVariants - 1);
                walls.Add(look.Wall);
                floors.Add(look.Floor);
                wears.Add(look.Wear);
            }
        }

        walls.Count.ShouldBeGreaterThanOrEqualTo(9);
        floors.Count.ShouldBeGreaterThanOrEqualTo(9);
        wears.Count.ShouldBeGreaterThanOrEqualTo(3);
    }

    [Test]
    public void EveryWallAndFloorVariantOfARoomPaintsADistinctTile()
    {
        foreach (RoomType room in new[] { RoomType.Bedroom, RoomType.Kitchen, RoomType.Storage })
        {
            HashSet<int> walls = [];
            HashSet<int> floors = [];
            for (int v = 0; v < InteriorSurfaces.WallVariants; v++)
            {
                SurfaceLook look = new(SurfaceGroup.Home, v, v, SurfaceWear.None);
                walls.Add(Hash(InteriorWallStyles.Wall(room, look).Image));
                floors.Add(Hash(InteriorFloorStyles.Floor(room, look).Image));
            }

            walls.Count.ShouldBeGreaterThanOrEqualTo(10, room.ToString());
            floors.Count.ShouldBeGreaterThanOrEqualTo(10, room.ToString());
        }
    }

    [Test]
    public void GroundPlansRepeatAndStayInsideTheStylesOfTheirDistrict()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            (IReadOnlyList<int> sidewalks, IReadOnlyList<int> curbs) = GroundPlan.StylesOf(district);
            sidewalks.Count.ShouldBeGreaterThanOrEqualTo(2, district.ToString());
            curbs.Count.ShouldBeGreaterThanOrEqualTo(2, district.ToString());
            List<GroundSegment> a = GroundPlan.Segments(77, 3, 1536f, 2048f, district);
            List<GroundSegment> b = GroundPlan.Segments(77, 3, 1536f, 2048f, district);
            a.ShouldBe(b);
            foreach (GroundSegment segment in a)
            {
                sidewalks.ShouldContain(segment.Sidewalk);
                curbs.ShouldContain(segment.Curb);
                segment.X1.ShouldBeGreaterThan(segment.X0);
            }

            GroundPlan.Marks(77, 3, 1536f, 2048f, 4000f, district).ShouldBe(GroundPlan.Marks(77, 3, 1536f, 2048f, 4000f, district));
            GroundPlan.Grass(77, 3, 1536f, 2048f, district).ShouldBe(GroundPlan.Grass(77, 3, 1536f, 2048f, district));
        }

        GroundDetail.SidewalkStyles.ShouldBeGreaterThanOrEqualTo(7);
        GroundDetail.CurbStyles.ShouldBeGreaterThanOrEqualTo(5);
        Enum.GetValues<GroundMark>().Length.ShouldBeGreaterThanOrEqualTo(15);
        for (int i = 0; i < GroundDetail.SidewalkStyles; i++)
        {
            GroundDetail.Sidewalk(i).Width.ShouldBeGreaterThan(0);
        }
    }

    [Test]
    public void EachDistrictHasItsOwnSkylineMixAndLitWindows()
    {
        HashSet<string> mixes = [];
        foreach (District district in Enum.GetValues<District>())
        {
            float[] weights = SkylineStyle.Weights(district);
            weights.Length.ShouldBe(Enum.GetValues<TowerKind>().Length, district.ToString());
            weights.Sum().ShouldBeGreaterThan(0f);
            mixes.Add(string.Join(",", weights));
            SkylineStyle.LitPercent(district).ShouldBeInRange(0, 100);
            SkylineStyle.HeightScale(district).ShouldBeGreaterThan(0f);
        }

        mixes.Count.ShouldBe(Enum.GetValues<District>().Length);
    }

    [Test]
    public void NewGarmentsAndAccessoriesSurviveSavingAndOldLooksStayValid()
    {
        SurvivorLook look = new() { Accessory = SurvivorLook.MaxAccessory, Vest = SurvivorLook.MaxVest, Shirt = 2, Pant = 1 };
        SurvivorLook back = SurvivorLook.Decode(look.Encode());
        back.Accessory.ShouldBe(SurvivorLook.MaxAccessory);
        back.Vest.ShouldBe(SurvivorLook.MaxVest);

        SurvivorLook old = SurvivorLook.Decode("2,1,1,0,1,0,1,5,0,7");
        old.Accessory.ShouldBe(5);
        old.Vest.ShouldBe(7);
        SurvivorLook.GlassesAccessory.ShouldNotBe(TradeRules.HatAccessory);
        SurvivorLook.Decode("1,1,1,1,1,1,0,99,9,99").Accessory.ShouldBe(SurvivorLook.MaxAccessory);
    }

    [Test]
    public void HostileBandsLookDifferentInEveryDistrictAndPlainWithoutOne()
    {
        FigureLook plain = HostileArt.Look(HostileKind.Raider, 2);
        HashSet<FigureLook> looks = [];
        foreach (District district in Enum.GetValues<District>())
        {
            looks.Add(HostileArt.Look(HostileKind.Raider, 2, district));
        }

        looks.Count.ShouldBeGreaterThanOrEqualTo(7);
        HostileArt.Look(HostileKind.Raider, 2, District.Suburbs).ShouldBe(plain);
        HostileArt.Look(HostileKind.Raider, 2, District.Medical).ShouldBe(HostileArt.Look(HostileKind.Raider, 2, District.Medical));
    }

    [Test]
    public void DogsHaveSeveralCoatsAndTheSameIdAlwaysGetsTheSameOne()
    {
        HashSet<int> coats = [];
        for (int id = 0; id < 80; id++)
        {
            int coat = DogRules.CoatFor(id);
            coat.ShouldBeInRange(0, DogArt.Coats - 1);
            DogRules.CoatFor(id).ShouldBe(coat);
            coats.Add(coat);
        }

        coats.Count.ShouldBe(DogArt.Coats);
    }

    [Test]
    public void EveryKindOfBuildingPaintsManyDifferentFacades()
    {
        foreach (BuildingKind kind in new[] { BuildingKind.House, BuildingKind.Tenement, BuildingKind.Bar, BuildingKind.Office, BuildingKind.Bank, BuildingKind.Hotel, BuildingKind.CornerShop, BuildingKind.Warehouse })
        {
            Vector2I range = FacadePainter.WidthRange(kind);
            HashSet<int> hashes = [];
            for (int seed = 1; seed <= 10; seed++)
            {
                hashes.Add(Hash(FacadePainter.Paint(new FacadeSpec { Kind = kind, Seed = seed * 7919, Width = range.X + seed, Ruin = seed % 4 }).Texture.GetImage()));
            }

            hashes.Count.ShouldBeGreaterThanOrEqualTo(9, kind.ToString());
        }
    }

    [Test]
    public void NeighbouringBuildingsOfAStreetNeverShareAFacade()
    {
        CityMap city = TestCities.Get(4);
        int checkedPairs = 0;
        foreach (IGrouping<int, BuildingInfo> street in city.Buildings.Where(b => !b.IsManor).GroupBy(b => b.Street))
        {
            BuildingInfo[] row = [.. street.OrderBy(b => b.CenterX)];
            for (int i = 1; i < row.Length; i++)
            {
                BuildingInfo a = row[i - 1];
                BuildingInfo b = row[i];
                (a.Type, a.Seed, a.Width, a.Ruin).ShouldNotBe((b.Type, b.Seed, b.Width, b.Ruin), $"buildings {a.Id} and {b.Id}");
                if (a.Type == b.Type && checkedPairs < 12)
                {
                    checkedPairs++;
                    Hash(ArtLibrary.Facade(a).Texture.GetImage()).ShouldNotBe(Hash(ArtLibrary.Facade(b).Texture.GetImage()), $"buildings {a.Id} and {b.Id}");
                }
            }
        }
    }
}
