namespace Markwardt.ZombieSurvival;

/// <summary>Round fifteen world polish: the wall and roof details of every district, the interior props of the thinnest rooms, the four ground marks, the hospital cross signs on the skyline and the grand hotel sign that no window covers.</summary>
public class WorldFifteenthTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static string Hash(Image image)
        => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData()));

    [Test]
    public void TheNewInteriorPropsAreUniquePaintedDistinctUnsearchableAndEveryThinRoomGetsSome()
    {
        PropCatalog.FifteenthIds.Count.ShouldBe(17);
        PropCatalog.FifteenthIds.Distinct().Count().ShouldBe(17);
        HashSet<string> hashes = [];
        foreach (string id in PropCatalog.FifteenthIds)
        {
            PropDef def = PropCatalog.Get(id);
            def.Container.ShouldBe(ContainerKind.None, id);
            def.Hiding.ShouldBeFalse(id);
            InteriorArt.HasPainter(id).ShouldBeTrue(id);
            PixelCanvas canvas = InteriorArt.Prop(id, 4);
            canvas.Width.ShouldBe(def.Width, id);
            canvas.Height.ShouldBe(def.Height, id);
            hashes.Add(Hash(canvas.Image)).ShouldBeTrue($"{id} looks like another prop");
        }

        foreach (RoomType room in InteriorGenerator.FifteenthThinRooms)
        {
            PropCatalog.FifteenthIds.Count(id => PropCatalog.Get(id).Rooms.Contains(room)).ShouldBeGreaterThanOrEqualTo(2, room.ToString());
        }
    }

    [Test]
    public void TheSharedCitiesPlaceTheNewRoomPropsOnlyWhereTheyBelongAndNoSearchableFurnitureIsTheirs()
    {
        HashSet<string> used = [];
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in map.Buildings.Where(b => !b.IsManor))
            {
                foreach (int id in building.Rooms)
                {
                    foreach (PlacedProp prop in map.Zones[id].Props.Where(p => PropCatalog.FifteenthIds.Contains(p.Def.Id)))
                    {
                        used.Add(prop.Def.Id);
                        map.Zones[id].Sections.Any(s => prop.Def.Rooms.Contains(s.Type)).ShouldBeTrue($"{prop.Def.Id} in a room it does not belong to");
                    }
                }
            }
        }

        // Every one of them turns up somewhere, the hymn board and the cash trolley of the rare rooms too.
        used.ShouldBe(PropCatalog.FifteenthIds, ignoreOrder: true);
    }

    [Test]
    public void EveryDistrictPaintsItsTwoNewWallDetailsAndTheRoofItemsStandOnTheRoofLine()
    {
        HashSet<string> features = [];
        HashSet<string> roofs = [];
        object gate = new();
        BuildingKind[] kinds = [BuildingKind.House, BuildingKind.Cottage, BuildingKind.Apartments, BuildingKind.Tenement, BuildingKind.Brownstone, BuildingKind.Office, BuildingKind.Warehouse, BuildingKind.CornerShop, BuildingKind.Diner, BuildingKind.Hotel, BuildingKind.Clinic, BuildingKind.Garage, BuildingKind.Highrise, BuildingKind.Bank];
        List<(BuildingKind Kind, int Seed, District District)> specs = [.. Enum.GetValues<District>().SelectMany(d => kinds.SelectMany(k => Enumerable.Range(1, 24).Select(seed => (k, seed, d))))];
        Parallel.ForEach(specs, entry =>
        {
            (BuildingKind kind, int seed, District district) = entry;
            Vector2I range = FacadePainter.WidthRange(kind);
            FacadeSpec spec = new() { Kind = kind, Seed = seed * 31, Width = seed % 2 == 0 ? range.X : range.Y, District = district, Ruin = seed % 4 };
            FacadeContext f = FacadePainter.Compose(spec);
            lock (gate)
            {
                foreach (string name in FacadeVariety.FifteenthWallNames(district).Where(f.Features.Contains))
                {
                    features.Add($"{district}:{name}");
                }
            }

            foreach (RoofItem item in f.RoofItems.Where(i => FacadeVariety.FifteenthRoofNames.Contains(i.Name)))
            {
                lock (gate)
                {
                    roofs.Add(item.Name);
                }

                if (!item.Measured)
                {
                    continue;
                }

                for (int x = item.X; x < item.X + item.Width; x++)
                {
                    Math.Abs(item.Bottom - f.Roof.TopAt(x)).ShouldBeLessThanOrEqualTo(1, $"{kind} {seed} {item.Name} column {x}");
                }
            }
        });

        foreach (District district in Enum.GetValues<District>())
        {
            FacadeVariety.FifteenthWallNames(district).Count.ShouldBe(2);
            foreach (string name in FacadeVariety.FifteenthWallNames(district))
            {
                features.ShouldContain($"{district}:{name}", $"{district} never paints {name}; found {string.Join(",", features)}");
            }
        }

        roofs.Count.ShouldBe(FacadeVariety.FifteenthRoofNames.Count, string.Join(",", roofs));
    }

    [Test]
    public void TheFourNewGroundMarksAreDistinctPlannedAfterTheOlderOnesAndStayInTheirDistricts()
    {
        GroundMark[] added = [.. Enum.GetValues<GroundMark>().Where(m => m >= GroundMark.DroppedMasks)];
        added.Length.ShouldBe(4);
        HashSet<string> hashes = [];
        foreach (GroundMark mark in added)
        {
            PixelCanvas painted = GroundDetail.Mark(mark);
            painted.Width.ShouldBeGreaterThan(40);
            hashes.Add(Hash(painted.Image)).ShouldBeTrue(mark.ToString());
        }

        HashSet<GroundMark> planned = [];
        foreach (District district in Enum.GetValues<District>())
        {
            for (int chunk = 0; chunk < 80; chunk++)
            {
                List<GroundMarkAt> marks = GroundPlan.Marks((chunk * 31) + 7, chunk, 0f, 900f, 900f, district);
                int first = marks.FindIndex(m => m.Mark >= GroundMark.DroppedMasks);
                if (first >= 0)
                {
                    marks.Skip(first).All(m => m.Mark >= GroundMark.DroppedMasks).ShouldBeTrue("older marks stay in front");
                }

                foreach (GroundMarkAt mark in marks.Where(m => m.Mark >= GroundMark.DroppedMasks))
                {
                    planned.Add(mark.Mark);
                    StreetPropContext.AllowsMark(mark.Mark, district).ShouldBeTrue($"{mark.Mark} in {district}");
                    mark.Y.ShouldBeInRange(CityMap.BaseY, CityMap.BaseY + 150f);
                }
            }
        }

        planned.Count.ShouldBe(4);
        StreetPropContext.AllowsMark(GroundMark.LimeLine, District.Suburbs).ShouldBeFalse();
        StreetPropContext.AllowsMark(GroundMark.SpentFlares, District.OldTown).ShouldBeFalse();
    }

    [Test]
    public void EveryHospitalCrossOnTheSkylineStandsOnAPostAndNeverFloats()
    {
        int crosses = 0;
        foreach (int seed in new[] { 1, 2, 3, 4, 5, 6 })
        {
            foreach (Image layer in GroundSky.SkylineLayers(seed, SkyPhase.Day, District.Medical))
            {
                for (int x = 0; x < layer.GetWidth(); x++)
                {
                    List<int> red = [];
                    for (int y = 0; y < layer.GetHeight(); y++)
                    {
                        Color c = layer.GetPixel(x, y);
                        // The towers are blue grey in the haze, so only a cross, however faded, is redder than it is blue.
                        if (c.A > 0.9f && c.R > c.B + 0.02f)
                        {
                            red.Add(y);
                        }
                    }

                    if (red.Count < 6)
                    {
                        continue;
                    }

                    crosses++;
                    for (int y = red.Max() + 1; y <= red.Max() + 8; y++)
                    {
                        layer.GetPixel(x, y).A.ShouldBeGreaterThan(0.9f, $"seed {seed} column {x} row {y}: a cross floats in the sky");
                    }
                }
            }
        }

        crosses.ShouldBeGreaterThan(0);
    }

    [Test]
    public void TheGrandHotelSignSitsAboveTheTopRowOfWindows()
    {
        int checkedHotels = 0;
        foreach (District district in Enum.GetValues<District>())
        {
            for (int seed = 1; seed < 400 && checkedHotels < 40; seed++)
            {
                if (FacadeStyles.Of(BuildingKind.Hotel, seed * 31, district) != FacadeStyle.GrandHotel)
                {
                    continue;
                }

                Vector2I range = FacadePainter.WidthRange(BuildingKind.Hotel);
                FacadeContext f = FacadePainter.Compose(new FacadeSpec { Kind = BuildingKind.Hotel, Seed = seed * 31, Width = seed % 2 == 0 ? range.X : range.Y, District = district, Ruin = seed % 4 });
                checkedHotels++;
                foreach (FacadeOpening window in f.Openings.Where(o => !o.Shop))
                {
                    Rect2I box = new(window.CenterX - (window.Width / 2), window.Top, window.Width, window.Height);
                    f.SignArea.Intersects(box).ShouldBeFalse($"{district} seed {seed}: window at {box} under the sign {f.SignArea}");
                }
            }
        }

        checkedHotels.ShouldBeGreaterThan(5);
    }
}
