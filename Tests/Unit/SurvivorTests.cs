namespace Markwardt.ZombieSurvival;

public class SurvivorTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [1, 7, 42, 12345, 99999];

    private static SurvivorEncounter Meet(int id, SurvivorTrade trade = SurvivorTrade.Scout, string? name = null)
        => new()
        {
            Id = id,
            Zone = 0,
            Position = Vector2.Zero,
            Name = name ?? $"Person{id}",
            Trade = trade,
            Personality = "Quiet.",
            Look = new SurvivorLook(),
            Cost = [],
        };

    private static (SurvivorRoster Roster, CampaignState Campaign) Make(params SourceKind[] connected)
    {
        Dictionary<SourceKind, int> sites = [];
        List<Vector2> points = [new Vector2(0, 0)];
        foreach (SourceKind kind in connected)
        {
            sites[kind] = points.Count;
            points.Add(new Vector2(100f * points.Count, 0));
        }

        points.Add(new Vector2(300, 400));
        points.Add(new Vector2(350, 400));
        CampaignState campaign = new(sites, id => points[id]);
        campaign.SetBase(0);
        return (new SurvivorRoster(campaign), campaign);
    }

    private static (SurvivorRoster Roster, CampaignState Campaign) Staffed(SurvivorTrade trade, SurvivorRole role, params SourceKind[] connected)
    {
        (SurvivorRoster roster, CampaignState campaign) = Make(connected);
        roster.Add(Meet(1, trade));
        roster.TrySetRole(1, role).ShouldBeTrue();
        return (roster, campaign);
    }

    [Test]
    public void PlanningIsDeterministicAndDiffersBetweenSeeds()
    {
        CityMap city = CityMap.Generate(42);
        string first = string.Join(";", SurvivorPlanner.Plan(city.Buildings, city.Zones, 42).Select(e => $"{e.Id}{e.Name}{e.Trade}{e.Zone}{e.Position}{e.Look.Encode()}{SurvivorCost.Describe(e.Cost)}"));
        string again = string.Join(";", SurvivorPlanner.Plan(city.Buildings, city.Zones, 42).Select(e => $"{e.Id}{e.Name}{e.Trade}{e.Zone}{e.Position}{e.Look.Encode()}{SurvivorCost.Describe(e.Cost)}"));
        again.ShouldBe(first);
        first.ShouldNotBeEmpty();
        List<int> ids = SurvivorPlanner.Plan(city.Buildings, city.Zones, 42).Select(e => e.Id).ToList();
        List<int> others = SurvivorPlanner.Plan(city.Buildings, city.Zones, 43).Select(e => e.Id).ToList();
        ids.ShouldNotBe(others);
    }

    [Test]
    public void AboutOneBuildingInSixHoldsASurvivorAndNeverTheManor()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            List<SurvivorEncounter> encounters = SurvivorPlanner.Plan(city.Buildings, city.Zones, seed);
            int candidates = city.Buildings.Count(b => !b.IsManor);
            encounters.Count.ShouldBe((int)MathF.Round(candidates / 6f));
            encounters.Count.ShouldBeGreaterThan(0);
            encounters.Select(e => e.Id).Distinct().Count().ShouldBe(encounters.Count);
            foreach (SurvivorEncounter encounter in encounters)
            {
                city.Buildings[encounter.Id].IsManor.ShouldBeFalse();
                ZoneInfo zone = city.Zones[encounter.Zone];
                zone.IsRoom.ShouldBeTrue();
                zone.BuildingId.ShouldBe(encounter.Id);
                zone.CanStand(encounter.Position).ShouldBeTrue();
            }
        }
    }

    [Test]
    public void NoSurvivorSharesANameWithAKeeperOrAResidentOfAPlace()
    {
        HashSet<string> taken = [.. SpecialCatalog.All.Select(l => l.Character.Name).Concat(PlaceHands.All.Select(h => h.Name)).SelectMany(n => n.Split(' '))];
        SurvivorNames.Female.Concat(SurvivorNames.Male).Where(taken.Contains).ShouldBeEmpty();
        SurvivorNames.Female.Concat(SurvivorNames.Male).ShouldBeUnique();
    }

    [Test]
    public void NamesAreUniqueInACityAndTheListsAreLongEnough()
    {
        (SurvivorNames.Female.Count + SurvivorNames.Male.Count).ShouldBeGreaterThanOrEqualTo(40);
        SurvivorNames.Female.Intersect(SurvivorNames.Male).ShouldBeEmpty();
        SurvivorNames.Personalities.Count.ShouldBeGreaterThanOrEqualTo(20);
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            List<string> names = SurvivorPlanner.Plan(city.Buildings, city.Zones, seed).Select(e => e.Name).ToList();
            names.Distinct().Count().ShouldBe(names.Count);
        }

        List<string> many = Enumerable.Range(0, SurvivorNames.Female.Count * 2 + 1).Select(i => SurvivorPlanner.Name(5, true, i)).ToList();
        many.Distinct().Count().ShouldBe(many.Count);
    }

    [Test]
    public void PaymentsAreOneOrTwoOfTheFourSimpleItems()
    {
        string[] allowed = ["beans", "water", "bandage", "bar"];
        List<SurvivorEncounter> all = [];
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            all.AddRange(SurvivorPlanner.Plan(city.Buildings, city.Zones, seed));
        }

        all.ShouldAllBe(e => e.Cost.Count <= 2 && e.Cost.All(c => allowed.Contains(c.Item) && (c.Count == 1 || c.Count == 2)));
        all.Any(e => e.Cost.Count == 0).ShouldBeTrue();
        all.Any(e => e.Cost.Count > 0).ShouldBeTrue();
        new SurvivorCost("beans", 2).Describe().ShouldBe("2 beans");
        new SurvivorCost("bandage", 1).Describe().ShouldBe("1 bandage");
        new SurvivorCost("bar", 2).Describe().ShouldBe("2 bars");
    }

    [Test]
    public void CapacityGrowsWithFoodAndOutposts()
    {
        (SurvivorRoster roster, CampaignState campaign) = Make(SourceKind.Food);
        roster.Capacity.ShouldBe(2 + 3);
        campaign.AddOutpost(2).ShouldBeTrue();
        roster.Capacity.ShouldBe(2 + 3 + 1);
        (SurvivorRoster bare, _) = Make();
        bare.Capacity.ShouldBe(2);
    }

    [Test]
    public void ARosterRefusesPeopleBeyondCapacityAndAnyoneRecruitedBefore()
    {
        (SurvivorRoster roster, _) = Make();
        roster.Add(Meet(1)).ShouldBeTrue();
        roster.Add(Meet(1)).ShouldBeFalse();
        roster.Add(Meet(2)).ShouldBeTrue();
        roster.IsFull.ShouldBeTrue();
        roster.Add(Meet(3)).ShouldBeFalse();
        roster.Remove(1).ShouldBeTrue();
        roster.Add(Meet(1)).ShouldBeFalse();
        roster.HasRecruited(1).ShouldBeTrue();
        roster.Add(Meet(3)).ShouldBeTrue();
    }

    [Test]
    public void RolesStayLockedUntilTheirSourceIsConnected()
    {
        (SurvivorRoster closed, _) = Make();
        closed.RoleBlocker(SurvivorRole.Guard).ShouldBeNull();
        closed.RoleBlocker(SurvivorRole.Idle).ShouldBeNull();
        closed.RoleBlocker(SurvivorRole.Farmer).ShouldBe("Needs the Food source connected");
        closed.RoleBlocker(SurvivorRole.Crafter).ShouldBe("Needs the Building materials source connected");
        closed.RoleBlocker(SurvivorRole.Engineer).ShouldBe("Needs the Parts and tools source connected");
        closed.RoleBlocker(SurvivorRole.Medic).ShouldBe("Needs the Medicine source connected");
        closed.RoleBlocker(SurvivorRole.Outpost).ShouldNotBeNull();
        (SurvivorRoster open, _) = Make(SourceKind.Food, SourceKind.Materials, SourceKind.Parts, SourceKind.Medicine);
        open.RoleBlocker(SurvivorRole.Farmer).ShouldBeNull();
        open.RoleBlocker(SurvivorRole.Crafter).ShouldBeNull();
        open.RoleBlocker(SurvivorRole.Engineer).ShouldBeNull();
        open.RoleBlocker(SurvivorRole.Medic).ShouldBeNull();
    }

    [Test]
    public void ALockedRoleCannotBeGivenAndNextRoleSkipsIt()
    {
        (SurvivorRoster roster, _) = Make(SourceKind.Food);
        roster.Add(Meet(1));
        roster.TrySetRole(1, SurvivorRole.Medic).ShouldBeFalse();
        SurvivorMember member = roster.Find(1)!;
        List<SurvivorRole> seen = [];
        for (int i = 0; i < 8; i++)
        {
            member.Role = roster.NextRole(member, "Ann");
            seen.Add(member.Role);
        }

        seen.ShouldBe([SurvivorRole.Guard, SurvivorRole.Farmer, SurvivorRole.Party, SurvivorRole.Idle, SurvivorRole.Guard, SurvivorRole.Farmer, SurvivorRole.Party, SurvivorRole.Idle]);
    }

    [Test]
    public void AnOutpostHasOneKeeperAndIsMannedWhileTheyStay()
    {
        (SurvivorRoster roster, CampaignState campaign) = Make(SourceKind.Food);
        int outpost = 2;
        campaign.AddOutpost(outpost);
        campaign.AddOutpost(3);
        roster.Add(Meet(1));
        roster.Add(Meet(2));
        roster.IsManned(outpost).ShouldBeFalse();
        roster.TrySetRole(1, SurvivorRole.Outpost, outpost).ShouldBeTrue();
        roster.IsManned(outpost).ShouldBeTrue();
        roster.TrySetRole(2, SurvivorRole.Outpost, outpost).ShouldBeTrue();
        roster.Find(2)!.Outpost.ShouldBe(3);
        roster.FreeOutposts(null).ShouldBeEmpty();
        roster.Add(Meet(3)).ShouldBeTrue();
        roster.TrySetRole(3, SurvivorRole.Outpost).ShouldBeFalse();
        campaign.RemoveOutpost(outpost);
        roster.IsManned(outpost).ShouldBeFalse();
        roster.Validate().ShouldBeTrue();
        roster.Find(1)!.Role.ShouldBe(SurvivorRole.Idle);
        roster.Validate().ShouldBeFalse();
    }

    [Test]
    public void ATradeThatMatchesTheRoleDoublesTheWork()
    {
        Staffed(SurvivorTrade.Farmer, SurvivorRole.Farmer, SourceKind.Food).Roster.FarmYield.ShouldBe(2);
        Staffed(SurvivorTrade.Cook, SurvivorRole.Farmer, SourceKind.Food).Roster.FarmYield.ShouldBe(2);
        Staffed(SurvivorTrade.Scout, SurvivorRole.Farmer, SourceKind.Food).Roster.FarmYield.ShouldBe(1);
        Staffed(SurvivorTrade.Soldier, SurvivorRole.Guard).Roster.GuardStrength.ShouldBe(2);
        Staffed(SurvivorTrade.Cook, SurvivorRole.Guard).Roster.GuardStrength.ShouldBe(1);
        Staffed(SurvivorTrade.Carpenter, SurvivorRole.Crafter, SourceKind.Materials).Roster.CraftSpeed.ShouldBe(2);
        Staffed(SurvivorTrade.Mechanic, SurvivorRole.Engineer, SourceKind.Parts).Roster.EngineerLevel.ShouldBe(2);
        Staffed(SurvivorTrade.Nurse, SurvivorRole.Medic, SourceKind.Medicine).Roster.MedicHealing.ShouldBe(2f);
        Staffed(SurvivorTrade.Soldier, SurvivorRole.Medic, SourceKind.Medicine).Roster.MedicHealing.ShouldBe(1f);
    }

    [Test]
    public void WorkStopsWhenTheSourceIsLostAndIdlersDoNothing()
    {
        (SurvivorRoster roster, CampaignState campaign) = Staffed(SurvivorTrade.Scout, SurvivorRole.Farmer, SourceKind.Food);
        roster.FarmYield.ShouldBe(1);
        campaign.SetBase(-1);
        roster.FarmYield.ShouldBe(0);
        roster.IsWorking(roster.Find(1)!).ShouldBeFalse();
        (SurvivorRoster idle, _) = Staffed(SurvivorTrade.Soldier, SurvivorRole.Idle);
        idle.GuardStrength.ShouldBe(0);
        idle.FarmYield.ShouldBe(0);
    }

    [Test]
    public void ScoutsWatchOutpostsTwiceAsWell()
    {
        (SurvivorRoster roster, CampaignState campaign) = Make();
        campaign.AddOutpost(2);
        campaign.AddOutpost(3);
        roster.Add(Meet(1, SurvivorTrade.Scout));
        roster.Add(Meet(2, SurvivorTrade.Cook));
        roster.TrySetRole(1, SurvivorRole.Outpost, 2);
        roster.TrySetRole(2, SurvivorRole.Outpost, 3);
        roster.OutpostWatch(2).ShouldBe(2);
        roster.OutpostWatch(3).ShouldBe(1);
        roster.OutpostWatch(0).ShouldBe(0);
    }

    [Test]
    public void OneFoodItemFeedsTwoSurvivorsInTheOrderBeansBarSodaWater()
    {
        (SurvivorRoster roster, _) = Make(SourceKind.Food);
        for (int i = 1; i <= 3; i++)
        {
            roster.Add(Meet(i));
        }

        Dictionary<string, int> stash = new() { ["water"] = 5, ["soda"] = 5, ["bar"] = 1, ["beans"] = 1 };
        MealResult result = roster.Feed(stash);
        result.Eaten.ShouldBe(new Dictionary<string, int> { ["beans"] = 1, ["bar"] = 1 });
        stash["beans"].ShouldBe(0);
        stash["bar"].ShouldBe(0);
        stash["soda"].ShouldBe(5);
        result.Hungry.ShouldBeEmpty();
        roster.Members.ShouldAllBe(m => m.Missed == 0);
        roster.Feed(new Dictionary<string, int> { ["water"] = 1 }).Eaten.ShouldBe(new Dictionary<string, int> { ["water"] = 1 });
    }

    [Test]
    public void SurvivorsLeaveAfterThreeMissedMeals()
    {
        (SurvivorRoster roster, _) = Make();
        roster.Add(Meet(1));
        roster.Add(Meet(2));
        Dictionary<string, int> none = [];
        roster.Feed(none).Hungry.Count.ShouldBe(2);
        roster.Feed(none).Hungry.Count.ShouldBe(2);
        MealResult last = roster.Feed(none);
        last.Left.Select(m => m.Id).ShouldBe([1, 2]);
        roster.Count.ShouldBe(0);
        roster.HasRecruited(1).ShouldBeTrue();
    }

    [Test]
    public void TheHungriestEatFirstAndAMealResetsTheCount()
    {
        (SurvivorRoster roster, _) = Make(SourceKind.Food);
        roster.Add(Meet(1));
        roster.Add(Meet(2));
        roster.Add(Meet(3));
        roster.Find(3)!.Missed = 1;
        MealResult result = roster.Feed(new Dictionary<string, int> { ["beans"] = 1 });
        result.Hungry.Select(m => m.Id).ShouldBe([2]);
        roster.Find(3)!.Missed.ShouldBe(0);
        roster.Find(1)!.Missed.ShouldBe(0);
        roster.Find(2)!.Missed.ShouldBe(1);
        roster.Feed(new Dictionary<string, int> { ["beans"] = 2 }).Hungry.ShouldBeEmpty();
        roster.Find(2)!.Missed.ShouldBe(0);
    }

    [Test]
    public void TheRosterRoundTripsThroughJsonWithRolesAsText()
    {
        (SurvivorRoster roster, CampaignState campaign) = Make(SourceKind.Food);
        campaign.AddOutpost(2);
        roster.Add(Meet(4, SurvivorTrade.Nurse, "Mara"));
        roster.Add(Meet(9, SurvivorTrade.Soldier, "Gus"));
        roster.TrySetRole(4, SurvivorRole.Farmer);
        roster.TrySetRole(9, SurvivorRole.Outpost, 2);
        roster.Find(9)!.Missed = 2;
        roster.Remove(4);
        string json = JsonSerializer.Serialize(roster.ToData());
        json.ShouldContain("\"Outpost\"");
        json.ShouldContain("\"Soldier\"");
        (SurvivorRoster loaded, CampaignState other) = Make(SourceKind.Food);
        other.AddOutpost(2);
        loaded.Load(JsonSerializer.Deserialize<SurvivorData>(json)!);
        loaded.Count.ShouldBe(1);
        SurvivorMember member = loaded.Find(9)!;
        (member.Name, member.Trade, member.Role, member.Outpost, member.Missed).ShouldBe(("Gus", SurvivorTrade.Soldier, SurvivorRole.Outpost, 2, 2));
        loaded.HasRecruited(4).ShouldBeTrue();
        loaded.Add(Meet(4)).ShouldBeFalse();
        loaded.IsManned(2).ShouldBeTrue();
    }

    [Test]
    public void AnOutpostOnlyLinksTheNetworkWhileItsKeeperStays()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int> { [SourceKind.Food] = 2 }, id => new Vector2(id * 1000f, 0));
        SurvivorRoster roster = new(campaign);
        campaign.IsManned = roster.IsManned;
        campaign.SetBase(0);
        campaign.AddOutpost(1);
        campaign.IsConnected(SourceKind.Food).ShouldBeFalse();
        roster.Add(Meet(1));
        roster.TrySetRole(1, SurvivorRole.Outpost, 1).ShouldBeTrue();
        campaign.IsConnected(SourceKind.Food).ShouldBeTrue();
        roster.Remove(1);
        campaign.IsConnected(SourceKind.Food).ShouldBeFalse();
        campaign.Unmanned().ShouldBe([1]);
    }
}
