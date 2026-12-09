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
            List<GroundSegment> a = GroundPlan.Segments(77, 1536f, 2048f, 6000f, district);
            List<GroundSegment> b = GroundPlan.Segments(77, 1536f, 2048f, 6000f, district);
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
    public void SidewalkRunsAreLongCoverTheStreetAndNeverRepeatAStyleInARow()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            (IReadOnlyList<int> sidewalks, IReadOnlyList<int> curbs) = GroundPlan.StylesOf(district);
            for (int seed = 1; seed <= 40; seed++)
            {
                foreach (float width in new[] { 3200f, 6000f, 9100f })
                {
                    List<GroundSegment> runs = GroundPlan.Runs(seed, width, district);
                    runs.ShouldBe(GroundPlan.Runs(seed, width, district));
                    runs[0].X0.ShouldBe(0f);
                    runs[^1].X1.ShouldBe(width);
                    for (int i = 0; i < runs.Count; i++)
                    {
                        GroundSegment run = runs[i];
                        sidewalks.ShouldContain(run.Sidewalk);
                        curbs.ShouldContain(run.Curb);
                        run.Seam.ShouldBe(i > 0);
                        if (i > 0)
                        {
                            run.X0.ShouldBe(runs[i - 1].X1);
                            run.Sidewalk.ShouldNotBe(runs[i - 1].Sidewalk);
                            (run.X0 % 32f).ShouldBe(0f);
                        }

                        float length = run.X1 - run.X0;
                        if (i < runs.Count - 1)
                        {
                            length.ShouldBeInRange(GroundPlan.MinRun, GroundPlan.MaxRun);
                        }
                        else
                        {
                            length.ShouldBeGreaterThanOrEqualTo(runs.Count == 1 ? 0f : GroundPlan.MinRemainder);
                            length.ShouldBeLessThan(GroundPlan.MaxRun + GroundPlan.MinRemainder);
                        }
                    }
                }
            }
        }
    }

    [Test]
    public void ChunkSegmentsAreTheClippedRunsWhateverTheChunkSize()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            int seed = 4242;
            float width = 6000f;
            List<GroundSegment> runs = GroundPlan.Runs(seed, width, district);
            foreach (float size in new[] { 512f, 200f, 1000f })
            {
                for (float x0 = 0f; x0 < width; x0 += size)
                {
                    float x1 = Math.Min(width, x0 + size);
                    List<GroundSegment> segments = GroundPlan.Segments(seed, x0, x1, width, district);
                    segments[0].X0.ShouldBe(x0);
                    segments[^1].X1.ShouldBe(x1);
                    foreach (GroundSegment segment in segments)
                    {
                        float mid = (segment.X0 + segment.X1) / 2f;
                        GroundSegment run = runs.Single(r => mid >= r.X0 && mid < r.X1);
                        segment.Sidewalk.ShouldBe(run.Sidewalk);
                        segment.Curb.ShouldBe(run.Curb);
                        segment.X0.ShouldBeGreaterThanOrEqualTo(run.X0);
                        segment.X1.ShouldBeLessThanOrEqualTo(run.X1);
                        segment.Seam.ShouldBe(segment.X0 == run.X0 && run.X0 > 0f);
                    }
                }
            }
        }
    }

    [Test]
    public void StreetsOfTheSharedCitiesChangeSidewalkRarely()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap city = TestCities.Get(seed);
            int changes = 0;
            float length = 0f;
            foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                List<GroundSegment> runs = GroundPlan.Runs(zone.Seed, zone.Width, zone.District);
                changes += runs.Count - 1;
                length += zone.Width;
                runs.Count.ShouldBeLessThanOrEqualTo(4, zone.Name);
            }

            (changes * 1000f / length).ShouldBeLessThan(0.6f, $"city {seed}");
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
