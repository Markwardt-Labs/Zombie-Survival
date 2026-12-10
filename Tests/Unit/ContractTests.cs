namespace Markwardt.ZombieSurvival;

public class ContractTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static readonly Dictionary<int, ContractContext> contexts = [];

    private static ContractContext Context(int seed = 4, int day = 0, int group = 1, DifficultyLevel difficulty = DifficultyLevel.Normal, bool everything = true)
    {
        if (!contexts.TryGetValue(seed, out ContractContext? basis))
        {
            basis = Build(seed);
            contexts[seed] = basis;
        }

        return basis with
        {
            Day = day,
            Group = group,
            Difficulty = difficulty,
            Outposts = everything ? [1, 2] : [],
            Destinations = everything ? [3, 4] : [],
            CanDefend = everything,
        };
    }

    private static ContractContext Build(int seed = 4, int day = 0, int group = 1, DifficultyLevel difficulty = DifficultyLevel.Normal, bool everything = true)
    {
        CityMap city = TestCities.Get(seed);
        Dictionary<District, IReadOnlyList<ContractSpot>> sites = ContractSites.Plan(city, EncounterPlanner.Plan(city));
        return new ContractContext
        {
            Seed = seed,
            Day = day,
            Group = group,
            Difficulty = difficulty,
            Districts = sites.Keys.Order().ToList(),
            Sites = sites,
            Outposts = everything ? [1, 2] : [],
            Destinations = everything ? [3, 4] : [],
            CanDefend = everything,
        };
    }

    private static string Describe(IEnumerable<Contract> jobs)
        => string.Join("|", jobs.Select(j => $"{j.Kind}:{j.District}:{j.Item}:{j.Count}:{j.Building}:{j.Person}:{j.Seed}:{string.Join(",", j.Reward.Select(r => r.Key + r.Value))}:{j.Reputation}:{string.Join(",", j.Spots.Select(s => $"{s.Zone}/{s.X}/{s.Y}"))}"));

    private static Contract Job(ContractKind kind, int count = 5)
        => new() { Kind = kind, Count = count, Item = "planks", Reputation = 10, Total = 100f, Left = 100f, Reward = new Dictionary<string, int> { ["planks"] = 4 } };

    [Test]
    public void TheBoardIsTheSameForTheSameSeedAndDay()
    {
        foreach (int seed in seeds.Take(1))
        {
            Describe(ContractPlan.Board(Context(seed, 3))).ShouldBe(Describe(ContractPlan.Board(Context(seed, 3))));
        }

        Describe(ContractPlan.Board(Context(4, 1))).ShouldNotBe(Describe(ContractPlan.Board(Context(4, 2))));
    }

    [Test]
    public void TheBoardListsThreeDifferentAvailableKinds()
    {
        foreach (int seed in seeds)
        {
            for (int day = 0; day < 8; day++)
            {
                ContractContext context = Context(seed, day);
                List<Contract> board = ContractPlan.Board(context);
                board.Count.ShouldBe(3);
                board.Select(j => j.Kind).Distinct().Count().ShouldBe(3);
                List<ContractKind> available = ContractPlan.Available(context);
                board.ShouldAllBe(j => available.Contains(j.Kind));
            }
        }
    }

    [Test]
    public void KindsWithoutTheirPlacesAreNotOffered()
    {
        List<ContractKind> bare = ContractPlan.Available(Context(everything: false));
        bare.ShouldNotContain(ContractKind.Deliver);
        bare.ShouldNotContain(ContractKind.Escort);
        bare.ShouldNotContain(ContractKind.Defend);
        bare.ShouldContain(ContractKind.Fetch);
        ContractPlan.Available(Context()).Count.ShouldBeInRange(18, 26);
        ContractPlan.Available(Context()).ShouldContain(ContractKind.Resupply);
    }

    [Test]
    public void EveryKindIsBuiltWithItsTargetAndReward()
    {
        ContractContext context = Context();
        foreach (ContractKind kind in Enum.GetValues<ContractKind>())
        {
            Contract job = ContractPlan.Create(kind, context, SeededRandom.From(4, 1, (int)kind));
            job.Kind.ShouldBe(kind);
            job.Reward.Count.ShouldBeGreaterThan(0);
            job.Reputation.ShouldBeGreaterThan(0);
            job.Left.ShouldBe(job.Total);
            switch (kind)
            {
                case ContractKind.Clear:
                    job.Count.ShouldBeGreaterThanOrEqualTo(4);
                    break;
                case ContractKind.Fetch:
                    ItemCatalog.Get(job.Item).ShouldNotBeNull();
                    job.Count.ShouldBeGreaterThanOrEqualTo(2);
                    break;
                case ContractKind.Deliver:
                    context.Outposts.ShouldContain(job.Building);
                    break;
                case ContractKind.Escort:
                    context.Destinations.ShouldContain(job.Building);
                    job.Person.ShouldNotBeEmpty();
                    break;
                case ContractKind.Survey:
                    job.Spots.Count.ShouldBe(3);
                    break;
                case ContractKind.Salvage:
                    job.Spots.Count.ShouldBe(1);
                    break;
            }
        }
    }

    [Test]
    public void RewardsGrowWithTheGroupAndTheDifficulty()
    {
        foreach (ContractKind kind in Enum.GetValues<ContractKind>())
        {
            int Total(int group, DifficultyLevel difficulty)
            {
                int sum = 0;
                for (int i = 0; i < 40; i++)
                {
                    Contract job = ContractPlan.Create(kind, Context(group: group, difficulty: difficulty), SeededRandom.From(4, 2 + i, (int)kind));
                    sum += job.Reward.Values.Sum() + job.Reputation;
                }

                return sum;
            }

            Total(4, DifficultyLevel.Normal).ShouldBeGreaterThan(Total(1, DifficultyLevel.Normal), kind.ToString());
            Total(2, DifficultyLevel.Hard).ShouldBeGreaterThan(Total(2, DifficultyLevel.Easy), kind.ToString());
        }
    }

    [Test]
    public void TheReputationLevelAddsABonusToWhatIsPaid()
    {
        Contract job = Job(ContractKind.Fetch);
        job.Reward["planks"] = 10;
        ContractPlan.PaidReward(job, 1)["planks"].ShouldBe(10);
        ContractPlan.PaidReward(job, 5)["planks"].ShouldBe(11);
        ContractPlan.PaidReward(job, 10)["planks"].ShouldBe(12);
    }

    [Test]
    public void LevelsFollowTheThresholdsAndHaveTitles()
    {
        ContractRules.LevelOf(0).ShouldBe(1);
        ContractRules.LevelOf(29).ShouldBe(1);
        ContractRules.LevelOf(30).ShouldBe(2);
        ContractRules.LevelOf(1049).ShouldBe(9);
        ContractRules.LevelOf(1050).ShouldBe(10);
        ContractRules.LevelOf(99999).ShouldBe(10);
        ContractRules.Titles.Length.ShouldBe(ContractRules.MaxLevel);
        ContractRules.Titles.Distinct().Count().ShouldBe(10);
        ContractRules.TitleOf(1).ShouldBe("Drifter");
        ContractRules.TitleOf(99).ShouldBe(ContractRules.Titles[^1]);
        ContractRules.NextOf(10).ShouldBe(1050);
        ContractRules.StartOf(3).ShouldBe(80);
    }

    [Test]
    public void TradersAskFivePercentLessForEveryThirdLevel()
    {
        ContractRules.TradeDiscount(1).ShouldBe(0f);
        ContractRules.TradeDiscount(2).ShouldBe(0f);
        ContractRules.TradeDiscount(3).ShouldBe(0.05f, 0.0001f);
        ContractRules.TradeDiscount(5).ShouldBe(0.05f, 0.0001f);
        ContractRules.TradeDiscount(6).ShouldBe(0.10f, 0.0001f);
        ContractRules.TradeDiscount(9).ShouldBe(0.15f, 0.0001f);
        ContractRules.TradeDiscount(10).ShouldBe(0.15f, 0.0001f);
        ContractRules.PerkAt(3).ShouldNotBeNull();
        ContractRules.PerkAt(4).ShouldBeNull();
    }

    [Test]
    public void TheDiscountNeverAsksLessThanTheTraderGives()
    {
        List<TradeOffer> offers =
        [
            new() { Give = new TradeStack("bandage", 1), Ask = [new TradeStack("scrap", 10), new TradeStack("nails", 6)] },
            new() { Give = new TradeStack("ammo_9mm", 12), Ask = [new TradeStack("planks", 4)] },
            new() { Give = new TradeStack("medkit", 1), Ask = [new TradeStack("cloth", 1)] },
        ];
        foreach (int level in new[] { 1, 3, 6, 9, 10 })
        {
            List<TradeOffer> cut = ContractRules.Discount(offers, level);
            cut.Count.ShouldBe(offers.Count);
            for (int i = 0; i < offers.Count; i++)
            {
                int before = offers[i].Ask.Sum(a => ItemValues.Of(a.Item) * a.Count);
                int after = cut[i].Ask.Sum(a => ItemValues.Of(a.Item) * a.Count);
                after.ShouldBeLessThanOrEqualTo(before);
                after.ShouldBeGreaterThanOrEqualTo(Math.Min(before, ItemValues.Of(offers[i].Give.Item) * offers[i].Give.Count));
                cut[i].Ask.ShouldAllBe(a => a.Count >= 1);
                cut[i].Give.ShouldBe(offers[i].Give);
            }
        }

        ContractRules.Discount(offers, 1)[0].Ask.Sum(a => a.Count).ShouldBe(16);
        ContractRules.Discount(offers, 9)[0].Ask.Sum(a => a.Count).ShouldBeLessThan(16);
    }

    [Test]
    public void AJobIsTakenFromTheBoardUntilThreeAreActive()
    {
        ContractState state = new();
        state.NewBoard(0, ContractPlan.Board(Context()));
        state.Offers.Count.ShouldBe(3);
        state.Offers.Select(o => o.Id).Distinct().Count().ShouldBe(3);
        int first = state.Offers[0].Id;
        state.Accept(first).ShouldNotBeNull();
        state.Accept(first).ShouldBeNull();
        state.Offers.Count.ShouldBe(2);
        state.Active.Count.ShouldBe(1);

        state.NewBoard(1, ContractPlan.Board(Context(day: 1)));
        state.Accept(state.Offers[0].Id).ShouldNotBeNull();
        state.Accept(state.Offers[0].Id).ShouldNotBeNull();
        state.Full.ShouldBeTrue();
        state.Accept(state.Offers[0].Id).ShouldBeNull();
        state.Active.Count.ShouldBe(3);
        state.Find(first).ShouldNotBeNull();
        state.FindActive(first).ShouldNotBeNull();
    }

    [Test]
    public void AbandonFailAndCompleteLeaveTheStateStraight()
    {
        ContractState state = new();
        state.NewBoard(0, [Job(ContractKind.Clear), Job(ContractKind.Hunt), Job(ContractKind.Survey)]);
        Contract a = state.Accept(state.Offers[0].Id)!;
        Contract b = state.Accept(state.Offers[0].Id)!;
        Contract c = state.Accept(state.Offers[0].Id)!;

        state.Abandon(a.Id).ShouldBeTrue();
        state.Abandon(a.Id).ShouldBeFalse();
        state.Abandoned.ShouldBe(1);
        state.Reputation.ShouldBe(0);

        state.Fail(b);
        state.Failed.ShouldBe(1);
        state.Fail(b);
        state.Failed.ShouldBe(1);

        c.Reputation = 35;
        state.Complete(c).ShouldBeTrue();
        state.Complete(c).ShouldBeFalse();
        state.Completed.ShouldBe(1);
        state.Reputation.ShouldBe(35);
        state.Level.ShouldBe(2);
        state.Active.Count.ShouldBe(0);
    }

    [Test]
    public void TimeCountsDownOnTakenJobsOnly()
    {
        ContractState state = new();
        state.NewBoard(0, [Job(ContractKind.Clear), Job(ContractKind.Hunt)]);
        Contract taken = state.Accept(state.Offers[0].Id)!;
        state.Tick(30f);
        taken.Left.ShouldBe(70f, 0.001f);
        state.Offers[0].Left.ShouldBe(100f, 0.001f);
        state.Tick(500f);
        taken.Left.ShouldBe(0f);
    }

    [Test]
    public void TheStateSurvivesAJsonRoundtrip()
    {
        ContractState state = new();
        state.NewBoard(5, ContractPlan.Board(Context(day: 5)));
        state.Accept(state.Offers[0].Id);
        state.Active[0].Progress = 2;
        Contract done = Job(ContractKind.Salvage);
        done.Reputation = 100;
        state.NewBoard(6, [done]);
        state.Accept(done.Id);
        state.Complete(done);

        string json = JsonSerializer.Serialize(state.ToData());
        ContractData data = JsonSerializer.Deserialize<ContractData>(json)!;
        ContractState loaded = new();
        loaded.Load(data);

        loaded.Day.ShouldBe(6);
        loaded.Reputation.ShouldBe(100);
        loaded.Completed.ShouldBe(1);
        Describe(loaded.Active).ShouldBe(Describe(state.Active));
        Describe(loaded.Offers).ShouldBe(Describe(state.Offers));
        loaded.Active[0].Progress.ShouldBe(2);
        loaded.NextId.ShouldBeGreaterThanOrEqualTo(state.NextId);
        JsonSerializer.Serialize(loaded.ToData()).ShouldBe(json);
    }

    [Test]
    public void AnEmptySaveLoadsAsABlankState()
    {
        ContractState state = new();
        state.Load(new ContractData());
        state.Day.ShouldBe(-1);
        state.Offers.Count.ShouldBe(0);
        state.Level.ShouldBe(1);
        state.NextId.ShouldBe(1);
    }

    [Test]
    public void GoalAndReadyFollowTheKind()
    {
        Contract clear = Job(ContractKind.Clear, 8);
        clear.Goal.ShouldBe(8);
        clear.Ready.ShouldBeFalse();
        clear.Progress = 8;
        clear.Ready.ShouldBeTrue();

        Contract fetch = Job(ContractKind.Fetch, 5);
        fetch.Progress = 99;
        fetch.Ready.ShouldBeFalse();

        Contract survey = Job(ContractKind.Survey);
        survey.Spots = [new ContractSpot(), new ContractSpot(), new ContractSpot()];
        survey.Goal.ShouldBe(3);

        Contract hunt = Job(ContractKind.Hunt);
        hunt.Goal.ShouldBe(1);
        hunt.Progress = 1;
        hunt.Ready.ShouldBeTrue();
    }

    [Test]
    public void SitesAreTheSameForTheSameSeedAndKeepOffTheLane()
    {
        foreach (int seed in seeds.Take(1))
        {
            CityMap city = CityMap.Generate(seed);
            List<EncounterPlan> encounters = EncounterPlanner.Plan(city);
            Dictionary<District, IReadOnlyList<ContractSpot>> first = ContractSites.Plan(city, encounters);
            CityMap again = CityMap.Generate(seed);
            Dictionary<District, IReadOnlyList<ContractSpot>> second = ContractSites.Plan(again, EncounterPlanner.Plan(again));
            Describe(first.SelectMany(p => p.Value).Select(s => new Contract { Spots = [s] })).ShouldBe(Describe(second.SelectMany(p => p.Value).Select(s => new Contract { Spots = [s] })));
            first.Values.Sum(v => v.Count).ShouldBeGreaterThan(3);
            foreach (ContractSpot spot in first.Values.SelectMany(v => v))
            {
                ZoneInfo zone = city.Zones.First(z => z.Id == spot.Zone);
                zone.CanStand(spot.Point, true).ShouldBeTrue($"seed {seed} spot {spot.Point}");
                spot.Y.ShouldBeLessThan(CityMap.LaneY - 10f);
                encounters.Where(e => e.Zone == spot.Zone).ShouldAllBe(e => Math.Abs(e.Anchor.X - spot.X) >= ContractSites.Clearance.Encounter);
                city.Buildings.Where(b => b.Street == spot.Zone).ShouldAllBe(b => Math.Abs(b.DoorX - spot.X) >= ContractSites.Clearance.Door);
            }
        }
    }

    [Test]
    public void AtLeastOneDistrictCanHostASurvey()
    {
        foreach (int seed in seeds)
        {
            ContractContext context = Context(seed);
            context.Sites.Any(s => s.Value.Count >= 3).ShouldBeTrue($"seed {seed}");
            ContractPlan.Available(context).ShouldContain(ContractKind.Survey);
        }
    }

    [Test]
    public void ABoardHangsInARealRoom()
    {
        CityMap city = TestCities.Get(4);
        ZoneInfo[] rooms = city.Zones.Where(z => z.Kind == ZoneKind.Room).Take(25).ToArray();
        int found = 0;
        foreach (ZoneInfo room in rooms)
        {
            float? x = ContractBoards.FindX(room, room.Width / 2f);
            if (x != null)
            {
                found++;
                x.Value.ShouldBeInRange(50f, room.Width - 50f);
                room.CanStand(new Vector2(x.Value, room.Floor.Position.Y + 14f), true).ShouldBeTrue();
                ContractBoards.FindX(room, room.Width / 2f).ShouldBe(x);
            }
        }

        found.ShouldBeGreaterThan(rooms.Length / 2);
    }

    [Test]
    public void TheTrackerLineShowsProgressAndReadiness()
    {
        Func<int, string> place = id => $"Place {id}";
        Contract clear = Job(ContractKind.Clear, 10);
        clear.District = District.Downtown;
        clear.Progress = 4;
        ContractText.Tracker(clear, place, _ => 0).ShouldBe("Contract: clear Downtown  4 / 10");
        clear.Progress = 10;
        ContractText.Tracker(clear, place, _ => 0).ShouldContain("report at a board");

        Contract fetch = Job(ContractKind.Fetch, 5);
        ContractText.Tracker(fetch, place, _ => 2).ShouldContain("2 / 5");
        ContractText.Tracker(fetch, place, _ => 9).ShouldContain("hand in");

        Contract deliver = Job(ContractKind.Deliver);
        deliver.Building = 7;
        ContractText.Tracker(deliver, place, _ => 0).ShouldContain("Place 7");

        foreach (ContractKind kind in Enum.GetValues<ContractKind>())
        {
            Contract job = Job(kind);
            job.Spots = [new ContractSpot(), new ContractSpot(), new ContractSpot()];
            ContractText.Title(job, place).ShouldNotBeEmpty();
            ContractText.Detail(job).ShouldNotBeEmpty();
            ContractText.Short(job, place).ShouldNotBeEmpty();
            ContractText.Tracker(job, place, _ => 0).ShouldStartWith("Contract:");
            ContractText.RewardLine(job).ShouldContain("reputation");
            string.Concat(ContractText.Title(job, place), ContractText.Detail(job)).ShouldNotContain("\u2014");
        }
    }

    [Test]
    public void ParcelsGoBackOutOfAKeptBagAsFarAsItStillHoldsThem()
    {
        InventoryData bag = new() { Slots = [ItemStack.Create("planks", 4), null, ItemStack.Create("scrap", 2), ItemStack.Create("planks", 3)] };
        InventoryData left = ContractRules.WithoutParcels(bag, "planks", 5);
        left.Slots[0]!.Count.ShouldBe(2);
        left.Slots[3].ShouldBeNull();
        left.Slots[2]!.Count.ShouldBe(2);
        bag.Slots[3]!.Count.ShouldBe(3, "the old bag is not changed");
        ContractRules.WithoutParcels(bag, "planks", 20).Slots.Count(s => s?.Id == "planks").ShouldBe(0);
    }
}
