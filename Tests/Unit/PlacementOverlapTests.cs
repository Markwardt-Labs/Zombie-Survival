namespace Markwardt.ZombieSurvival;

/// <summary>Things placed by separate planners must not hide one another: the base props and the furniture, rotten boards and furniture, the scenery of streets, tunnels and roofs and the pieces of street encounters.</summary>
public class PlacementOverlapTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static float Share(Rect2 under, Rect2 over)
        => under.Intersection(over).Area / under.Area;

    [Test]
    public void BaseBoardsAndTheStashStayInSight()
    {
        List<string> hidden = [];
        List<string> stashes = [];
        int boards = 0;
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (BuildingInfo building in city.Buildings.Where(b => !b.IsManor && b.Rooms.Count >= 2 && b.HasRoof).Take(8).Append(city.Buildings[city.Manor.BuildingId]))
            {
                BaseLayout layout = BaseLayoutPlan.ForCity(city, building.Id, BaseProjects.All.Select(p => p.Id), seed);
                foreach (BaseSpot spot in layout.Spots.Where(s => city.Zones[s.Zone].IsRoom))
                {
                    BasePropInfo info = spot.Info;
                    List<PlacedProp> front = [.. city.Zones[spot.Zone].Props.Where(p => p.Def.Placement is PropPlacement.Back or PropPlacement.Floor && p.FootY > spot.SortY + 0.5f)];
                    if (info.Stand == BaseStand.Wall)
                    {
                        boards++;
                        Rect2 board = new(spot.Foot.X - (info.Width / 2f), ZoneInfo.FloorTop - info.Hang - info.Height, info.Width, info.Height);
                        if (front.Sum(p => Share(board, WallDecorRules.StandingRect(p))) > 0.6f)
                        {
                            hidden.Add($"seed {seed} zone {spot.Zone} {spot.Prop} at {spot.Foot.X}");
                        }
                    }
                    else if (spot.Prop == BaseProp.Stash)
                    {
                        Rect2 stash = new(spot.Foot.X - (info.Width / 2f), spot.Foot.Y - info.Height, info.Width, info.Height);
                        IEnumerable<Rect2> others = front.Select(WallDecorRules.StandingRect).Concat(layout.In(spot.Zone)
                            .Where(s => s != spot && s.Info.Stand == BaseStand.Floor && s.SortY > spot.SortY + 0.5f)
                            .Select(s => new Rect2(s.Foot.X - (s.Info.Width / 2f), s.Foot.Y - s.Info.Height, s.Info.Width, s.Info.Height)));
                        if (others.Sum(o => Share(stash, o)) > 0.3f)
                        {
                            stashes.Add($"seed {seed} zone {spot.Zone}");
                        }
                    }
                }
            }
        }

        boards.ShouldBeGreaterThan(100);

        // A base with no wall or floor left to spare still hangs the board.
        hidden.Count.ShouldBeLessThan(boards / 20, string.Join("; ", hidden));
        stashes.ShouldBeEmpty();
    }

    [Test]
    public void NoRottenBoardsLieBehindTallFurniture()
    {
        int hazards = 0;
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (IndoorHazard hazard in IndoorHazardPlanner.Plan(city, new HashSet<int>()))
            {
                hazards++;
                Rect2 lying = IndoorHazardRules.Box(hazard.Kind, hazard.Position);
                city.Zones[hazard.Zone].Props
                    .Where(p => p.Def.Placement is PropPlacement.Back or PropPlacement.Floor && p.FootY > hazard.Position.Y)
                    .ShouldAllBe(p => Share(lying, WallDecorRules.StandingRect(p)) <= 0.35f);
            }
        }

        hazards.ShouldBeGreaterThan(100);
    }

    [Test]
    public void ASearchablePieceLostBehindSceneryIsKnownToBeHidden()
    {
        StreetProp behind = new() { Id = "suitcase_st", Position = new Vector2(500f, 240f), Seed = 1, Flip = false };
        StreetProp front = new() { Id = "subway_car", Position = new Vector2(500f, 244f), Seed = 1, Flip = false };
        OcclusionRules.Buried([behind, front], 0).ShouldBeTrue();
        OcclusionRules.Buried([behind, front], 1).ShouldBeFalse();
        OcclusionRules.Buried([behind, front with { Position = new Vector2(900f, 244f) }], 0).ShouldBeFalse();
    }

    [Test]
    public void AWidePieceDoesNotRunThroughAMiddlingRowOfPostsInTheStreet()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (EncounterPlan plan in city.PlannedEncounters)
            {
                ZoneInfo zone = city.Zones[plan.Zone];
                HashSet<int> gone = city.HiddenProps(zone);
                foreach ((float left, float right, float foot, float height) in StagedGround.Pieces(plan))
                {
                    for (int i = 0; i < zone.StreetProps.Count; i++)
                    {
                        StreetProp prop = zone.StreetProps[i];
                        if (gone.Contains(i) || prop.Id != "queue_stanchions" || zone.Containers.Any(c => c.PropIndex == i))
                        {
                            continue;
                        }

                        StreetPropDef def = StreetPropCatalog.Get(prop.Id);
                        bool covered = right - left >= def.Width && Math.Min(right, prop.Position.X + (def.Width / 2f)) - Math.Max(left, prop.Position.X - (def.Width / 2f)) >= def.Width * 0.9f;
                        (covered && StagedGround.Swallowed(prop.Position, def.Width, def.Height, left, right, foot, height)).ShouldBeFalse($"seed {seed} zone {zone.Id} {prop.Id} at {prop.Position}");
                    }
                }
            }
        }
    }
}
