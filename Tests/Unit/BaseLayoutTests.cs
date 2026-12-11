namespace Markwardt.ZombieSurvival;

public class BaseLayoutTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static List<string> AllProjects()
        => [.. BaseProjects.All.Select(p => p.Id)];

    private static IEnumerable<BuildingInfo> Candidates(CityMap city)
        => city.Buildings.Where(b => !b.IsManor && b.Rooms.Count >= 2 && b.HasRoof).Take(3);

    [Test]
    public void EveryProjectShowsSomethingOrIsKnownToShowElsewhere()
    {
        HashSet<string> elsewhere = [BaseProjects.Windows, BaseProjects.Handcar, BaseProjects.Boatyard, BaseProjects.VehicleBay, BaseProjects.VehicleUpgrade];
        foreach (BaseProject project in BaseProjects.All)
        {
            (BaseCatalog.SitesOf(project.Id).Count > 0 || elsewhere.Contains(project.Id)).ShouldBeTrue(project.Id);
        }
    }

    [Test]
    public void PropsOfTheManorAllFindAPlaceAndNeverOverlap()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            BaseLayout layout = BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, AllProjects(), seed);
            layout.Skipped.ShouldBeEmpty($"seed {seed}: {string.Join(", ", layout.Skipped)}");
            AssertNoOverlap(layout);
        }
    }

    [Test]
    public void PropsOfABuildingBaseNeverOverlapAndMostFindAPlace()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (BuildingInfo building in Candidates(city))
            {
                BaseLayout layout = BaseLayoutPlan.ForCity(city, building.Id, AllProjects(), seed);
                AssertNoOverlap(layout);
                layout.Spots.Count.ShouldBeGreaterThan(AllProjects().Count / 2, $"seed {seed} building {building.Id}");
            }
        }
    }

    [Test]
    public void WhateverABuildingBaseCannotHoldShowsOnItsFront()
    {
        int standing = 0;
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (BuildingInfo building in city.Buildings.Where(b => !b.IsManor && b.Rooms.Count > 0).Take(40))
            {
                BaseLayout layout = BaseLayoutPlan.ForCity(city, building.Id, AllProjects(), seed);
                foreach ((string project, BaseProp prop) in layout.Skipped)
                {
                    BaseMarkerPlan.ForBase([project]).Count.ShouldBeGreaterThan(1, $"seed {seed} building {building.Id}: nothing shows {project} {prop}");
                }

                standing += layout.Spots.Count(s => s.Standing);
            }
        }

        standing.ShouldBeGreaterThan(0);
    }

    [Test]
    public void VehiclesAreNeverCarriedUpstairs()
    {
        string[] bulky = [BaseProjects.VehicleBay, BaseProjects.Boatyard, BaseProjects.Handcar];
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (BuildingInfo building in Candidates(city).Append(city.Buildings[city.Manor.BuildingId]))
            {
                BaseLayout layout = BaseLayoutPlan.ForCity(city, building.Id, bulky, seed);
                foreach (BaseSpot spot in layout.Spots.Where(s => bulky.Contains(s.Project)))
                {
                    int expected = building.IsManor ? city.Manor.YardZone : building.Rooms.Min();
                    spot.Zone.ShouldBe(expected, $"seed {seed} building {building.Id} {spot.Prop}");
                }
            }
        }
    }

    [Test]
    public void TheUpgradesOfTheManorStandClearOfTheTrees()
    {
        CityMap city = TestCities.Get(4);
        ManorGrounds manor = city.Manor;
        float width = city.Zones[manor.YardZone].Width;
        Vector2 workshop = YardScenery.Workshop(manor);
        Vector2 garden = YardScenery.Garden(width, manor);
        Rect2[] upgrades = [new(workshop.X - 58f, workshop.Y - 84f, 116f, 84f), new(garden.X - 64f, garden.Y - 56f, 128f, 56f)];
        foreach (Rect2 tree in manor.Scenery.Where(d => d.Kind == "tree").Select(d => YardScenery.Picture(d.Kind, d.Variant, d.Foot)!.Value))
        {
            foreach (Rect2 upgrade in upgrades)
            {
                tree.Intersects(upgrade).ShouldBeFalse($"{tree} covers {upgrade}");
            }
        }
    }

    [Test]
    public void NoPropOfTheYardIsLostBehindATree()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            ManorGrounds manor = city.Manor;
            List<(Rect2 Area, float Foot)> trees = [.. manor.Scenery.Where(d => d.Kind == "tree").Select(d => (YardScenery.Picture(d.Kind, d.Variant, d.Foot)!.Value, d.Foot.Y))];
            BaseLayout layout = BaseLayoutPlan.ForCity(city, manor.BuildingId, AllProjects(), seed);
            foreach (BaseSpot spot in layout.In(manor.YardZone).Where(s => !s.Ridge && s.Info.Stand == BaseStand.Floor))
            {
                Rect2 picture = new(spot.Foot.X - (spot.Info.Width / 2f), spot.Foot.Y - spot.Info.Height, spot.Info.Width, spot.Info.Height);
                float hidden = trees.Where(t => t.Foot > spot.SortY).Sum(t => t.Area.Intersection(picture).Area);
                hidden.ShouldBeLessThanOrEqualTo((picture.Area * 0.45f) + 1f, $"seed {seed}: {spot.Prop} at {spot.Foot}");
            }
        }
    }

    [Test]
    public void ABareBaseShowsOnlyTheStash()
    {
        CityMap city = TestCities.Get(4);
        BaseLayout layout = BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, [], 4);
        layout.Spots.Where(s => s.Project is not ("tally" or "pins" or "medals")).Count().ShouldBe(1);
        layout.Spots[0].Prop.ShouldBe(BaseProp.Stash);
    }

    [Test]
    public void OnlyBuiltProjectsAppear()
    {
        CityMap city = TestCities.Get(4);
        BaseLayout layout = BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, [BaseProjects.Kitchen], 4);
        layout.Spots.Where(s => !s.Project.StartsWith("decor:") && s.Project is not ("tally" or "pins" or "medals")).Select(s => s.Prop).Order().ShouldBe([BaseProp.Stash, BaseProp.Stove]);
        layout.Spots.Where(s => s.Project.StartsWith("decor:")).Select(s => s.Prop).ShouldBe([BaseProp.PotRail]);
    }

    [Test]
    public void TheLayoutRepeats()
    {
        CityMap city = TestCities.Get(15);
        BaseLayout a = BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, AllProjects(), 15);
        BaseLayout b = BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, AllProjects(), 15);
        a.Spots.ShouldBe(b.Spots);
    }

    [Test]
    public void AProjectAddedLaterNeverMovesTheOthers()
    {
        CityMap city = TestCities.Get(12345);
        List<string> some = [BaseProjects.Kitchen, BaseProjects.Garden, BaseProjects.Workbench];
        BaseLayout before = BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, some, 12345);
        BaseLayout after = BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, [.. some, BaseProjects.Armory], 12345);
        foreach (BaseSpot spot in before.Spots.Where(s => !s.Project.StartsWith("decor:") && !s.Project.StartsWith("dress:") && s.Project is not ("tally" or "pins" or "medals")).Where(s => s.Project.Length == 0 || BaseProjects.All.ToList().FindIndex(p => p.Id == s.Project) < BaseProjects.All.ToList().FindIndex(p => p.Id == BaseProjects.Armory)))
        {
            after.Spots.ShouldContain(spot);
        }
    }

    [Test]
    public void SolidPropsKeepDoorsStairsAndGatesClearAndAreReachable()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            List<BuildingInfo> bases = [city.Buildings[city.Manor.BuildingId], .. Candidates(city)];
            foreach (BuildingInfo building in bases)
            {
                BaseLayout layout = BaseLayoutPlan.ForCity(city, building.Id, AllProjects(), seed);
                foreach (int zoneId in layout.Spots.Select(s => s.Zone).Distinct())
                {
                    ZoneInfo zone = city.Zones[zoneId];
                    List<Rect2> blockers = layout.BlockersIn(zoneId);
                    foreach (GateInfo gate in zone.Gates)
                    {
                        Vector2 arrival = zone.Arrival(gate);
                        Rect2 body = new(arrival.X - ZoneInfo.BodyHalfWidth, arrival.Y - ZoneInfo.BodyHalfDepth, ZoneInfo.BodyHalfWidth * 2f, ZoneInfo.BodyHalfDepth * 2f);
                        blockers.Any(b => b.Intersects(body)).ShouldBeFalse($"seed {seed} zone {zoneId} gate {gate.Id}");
                    }

                    AssertConnected(zone, blockers, $"seed {seed} zone {zoneId}");
                }
            }
        }
    }

    [Test]
    public void BlockersCoverThePaintedBaseOfEverySolidProp()
    {
        foreach (BaseProp prop in Enum.GetValues<BaseProp>())
        {
            BasePropInfo info = BaseCatalog.Info(prop);
            if (!info.Solid)
            {
                continue;
            }

            PixelCanvas canvas = BasePropArt.Paint(prop, 0, 0);
            canvas.Width.ShouldBe(info.Width, prop.ToString());
            canvas.Height.ShouldBe(info.Height, prop.ToString());
            int x0 = int.MaxValue;
            int x1 = -1;
            for (int y = Math.Max(0, canvas.Height - 6); y < canvas.Height; y++)
            {
                for (int x = 0; x < canvas.Width; x++)
                {
                    if (canvas.Get(x, y).A > 0.5f)
                    {
                        x0 = Math.Min(x0, x);
                        x1 = Math.Max(x1, x);
                    }
                }
            }

            (x1 >= 0).ShouldBeTrue($"{prop} paints nothing at its foot");
            (x1 - x0 + 1).ShouldBeLessThanOrEqualTo(info.Width, prop.ToString());
        }
    }

    [Test]
    public void EveryPropAndStagePaintsSomething()
    {
        foreach (BaseProp prop in Enum.GetValues<BaseProp>())
        {
            for (int stage = 0; stage < BasePropArt.Stages(prop); stage++)
            {
                PixelCanvas canvas = BasePropArt.Paint(prop, 0, stage);
                bool any = false;
                for (int y = 0; y < canvas.Height && !any; y++)
                {
                    for (int x = 0; x < canvas.Width && !any; x++)
                    {
                        any = canvas.Get(x, y).A > 0.5f;
                    }
                }

                any.ShouldBeTrue($"{prop} stage {stage}");
            }
        }
    }

    [Test]
    public void DayDressingGoesLastAndNeverMovesProjectProps()
    {
        CityMap city = TestCities.Get(4);
        BaseLayout plain = BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, AllProjects(), 4);
        List<string> few = [BaseProjects.Kitchen, BaseProjects.Garden];
        BaseLayout basic = BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, few, 4);
        BaseLayout feast = BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, few, 4, null, BaseDayLook.Feast);
        BaseLayout funeral = BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, few, 4, null, BaseDayLook.Funeral);
        BaseLayout wedding = BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, few, 4, null, BaseDayLook.Wedding);
        feast.Spots.Any(s => s.Prop == BaseProp.FeastTable).ShouldBeTrue();
        funeral.Spots.Any(s => s.Prop == BaseProp.Memorial).ShouldBeTrue();
        wedding.Spots.Any(s => s.Prop == BaseProp.Bunting).ShouldBeTrue();
        foreach (BaseLayout dressed in new[] { feast, funeral, wedding })
        {
            foreach (BaseSpot spot in basic.Spots.Where(s => s.Project is not ("tally" or "pins" or "medals")))
            {
                dressed.Spots.ShouldContain(spot);
            }
        }

        plain.Spots.Any(s => s.Prop == BaseProp.Bunting).ShouldBeFalse();
    }

    private static void AssertNoOverlap(BaseLayout layout)
    {
        foreach (IGrouping<int, BaseSpot> zone in layout.Spots.GroupBy(s => s.Zone))
        {
            List<(BaseSpot Spot, Rect2 Box)> solids = [.. zone.Where(s => s.Blocker != null).Select(s => (s, s.Blocker!.Value))];
            for (int i = 0; i < solids.Count; i++)
            {
                for (int j = i + 1; j < solids.Count; j++)
                {
                    solids[i].Box.Intersects(solids[j].Box).ShouldBeFalse($"zone {zone.Key}: {solids[i].Spot.Prop} and {solids[j].Spot.Prop}");
                }
            }
        }
    }

    // Floods the floor of a zone on a 6 px grid (body sized, with the blockers of the zone and of the props) from the first gate and requires every other gate and doorway to be reached.
    private static void AssertConnected(ZoneInfo zone, List<Rect2> extra, string label)
    {
        List<Vector2> targets = [.. zone.Gates.Select(g => zone.Arrival(g)), .. zone.Doorways.Select(d => new Vector2(d.X, d.Y))];
        if (targets.Count < 2)
        {
            return;
        }

        float step = 6f;
        Rect2 floor = zone.Floor;
        int columns = (int)(floor.Size.X / step) + 1;
        int rows = (int)(floor.Size.Y / step) + 1;
        bool[,] seen = new bool[columns, rows];
        bool Open(int cx, int cy)
        {
            Vector2 p = new(floor.Position.X + (cx * step), floor.Position.Y + (cy * step));
            if (!floor.HasPoint(p) || !zone.CanStandBody(p))
            {
                return false;
            }

            Rect2 body = new(p.X - ZoneInfo.BodyHalfWidth, p.Y - ZoneInfo.BodyHalfDepth, ZoneInfo.BodyHalfWidth * 2f, ZoneInfo.BodyHalfDepth * 2f);
            return !extra.Any(b => b.Intersects(body));
        }

        (int X, int Y) Cell(Vector2 p)
            => ((int)Math.Round((p.X - floor.Position.X) / step), (int)Math.Round((p.Y - floor.Position.Y) / step));

        (int X, int Y) start = Cell(targets[0]);
        Queue<(int X, int Y)> queue = new();
        queue.Enqueue(start);
        seen[Math.Clamp(start.X, 0, columns - 1), Math.Clamp(start.Y, 0, rows - 1)] = true;
        while (queue.Count > 0)
        {
            (int x, int y) = queue.Dequeue();
            foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                int nx = x + dx;
                int ny = y + dy;
                if (nx < 0 || ny < 0 || nx >= columns || ny >= rows || seen[nx, ny] || !Open(nx, ny))
                {
                    continue;
                }

                seen[nx, ny] = true;
                queue.Enqueue((nx, ny));
            }
        }

        foreach (Vector2 target in targets.Skip(1))
        {
            (int X, int Y) cell = Cell(target);
            bool reached = false;
            for (int dx = -2; dx <= 2 && !reached; dx++)
            {
                for (int dy = -2; dy <= 2 && !reached; dy++)
                {
                    int nx = Math.Clamp(cell.X + dx, 0, columns - 1);
                    int ny = Math.Clamp(cell.Y + dy, 0, rows - 1);
                    reached = seen[nx, ny];
                }
            }

            reached.ShouldBeTrue($"{label}: {target} cut off");
        }
    }

    [Test]
    public void EveryElectricFencePieceFindsRoomOnTheManorFenceLine()
    {
        CityMap city = TestCities.Get(4);
        foreach (int seed in new[] { 6, 39, 50, 58 })
        {
            BaseLayout layout = BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, AllProjects(), seed);
            layout.Spots.Count(s => s.Prop == BaseProp.ElectricFence).ShouldBe(3, $"layout seed {seed}");
            AssertNoOverlap(layout);
        }
    }
}
