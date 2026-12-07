namespace Markwardt.ZombieSurvival;

public class RequestTests(Node testScene) : TestClass(testScene)
{
    private static RequestContext Full()
        => new()
        {
            Group = 1,
            Clear = [3, 8],
            Scout = [2, 5, 7],
            Recover = [new RecoverSpot(4, 40, 1), new RecoverSpot(6, 61, 0)],
            CanDefend = true,
        };

    [Test]
    public void DelaysAndDeadlinesStayInTheirRanges()
    {
        for (int i = 0; i < 200; i++)
        {
            SeededRandom random = new(i);
            RequestPlan.NextDelay(random).ShouldBeInRange(8f * 60f, 15f * 60f);
            RequestPlan.Deadline(random).ShouldBeInRange(15f * 60f, 25f * 60f);
        }

        RequestPlan.MaxActive.ShouldBe(3);
    }

    [Test]
    public void SameSeedMakesTheSameRequest()
    {
        for (int seed = 0; seed < 40; seed++)
        {
            SurvivorRequest a = RequestPlan.Create(new SeededRandom(seed), 1, 9, "Mara", Full());
            SurvivorRequest b = RequestPlan.Create(new SeededRandom(seed), 1, 9, "Mara", Full());
            JsonSerializer.Serialize(a).ShouldBe(JsonSerializer.Serialize(b));
            a.Left.ShouldBe(a.Total);
            a.Reward.ShouldNotBeEmpty();
        }

        Enumerable.Range(0, 60).Select(s => RequestPlan.Create(new SeededRandom(s), 1, 9, "Mara", Full()).Kind).Distinct().Count().ShouldBe(6);
    }

    [Test]
    public void KindsOnlyComeWhenTheContextAllowsThem()
    {
        RequestContext bare = new();
        for (int seed = 0; seed < 200; seed++)
        {
            RequestKind kind = RequestPlan.Pick(new SeededRandom(seed), bare);
            kind.ShouldBeOneOf(RequestKind.Fetch, RequestKind.Medicine);
        }

        RequestPlan.Weights(Full()).ShouldAllBe(w => w.Weight > 0f);
        RequestPlan.Weights(bare).Count(w => w.Weight > 0f).ShouldBe(2);
    }

    [Test]
    public void EachKindFillsInWhatItNeeds()
    {
        for (int seed = 0; seed < 300; seed++)
        {
            SurvivorRequest request = RequestPlan.Create(new SeededRandom(seed), 5, 2, "Dex", Full());
            switch (request.Kind)
            {
                case RequestKind.Fetch:
                    RequestPlan.FetchItems(0).ShouldContain(request.Item);
                    request.Count.ShouldBeGreaterThan(0);
                    break;
                case RequestKind.Medicine:
                    request.Item.ShouldBeOneOf("antiseptic", "medkit");
                    break;
                case RequestKind.Clear:
                    new[] { 3, 8 }.ShouldContain(request.Building);
                    break;
                case RequestKind.Scout:
                    new[] { 2, 5, 7 }.ShouldContain(request.Building);
                    break;
                case RequestKind.Recover:
                    (request.Building, request.Zone, request.Container).ShouldBeOneOf((4, 40, 1), (6, 61, 0));
                    request.Item.ShouldBe(ItemCatalogNotes.Keepsake);
                    break;
                case RequestKind.Defend:
                    request.Building.ShouldBe(-1);
                    break;
            }

            request.Reward.Keys.ShouldAllBe(id => ItemCatalog.Exists(id) && id != request.Item);
        }
    }

    [Test]
    public void FetchItemsGetRarerWithTheGroup()
    {
        RequestPlan.Tier(1).ShouldBe(0);
        RequestPlan.Tier(2).ShouldBe(0);
        RequestPlan.Tier(3).ShouldBe(1);
        RequestPlan.Tier(5).ShouldBe(2);
        for (int tier = 0; tier < 3; tier++)
        {
            RequestPlan.FetchItems(tier).ShouldAllBe(id => ItemCatalog.Exists(id));
        }

        RequestPlan.FetchItems(0).ShouldContain("beans");
        RequestPlan.FetchItems(2).ShouldNotContain("beans");
        RequestPlan.Reward(new SeededRandom(1), RequestKind.Clear, 1, "none").Count.ShouldBe(3);
        RequestPlan.Reward(new SeededRandom(1), RequestKind.Fetch, 1, "none").Count.ShouldBe(2);
    }

    [Test]
    public void TextsDeliveriesAndGoalsFollowTheKind()
    {
        SurvivorRequest fetch = new() { Kind = RequestKind.Fetch, Item = "beans", Count = 4 };
        RequestRules.Text(fetch, "x").ShouldBe("Bring 4 canned beans to the base storage.");
        RequestRules.Delivery(fetch).ShouldBe(("beans", 4));
        RequestFacts three = new() { Stash = id => id == "beans" ? 3 : 0 };
        RequestRules.IsMet(fetch, three).ShouldBeFalse();
        RequestRules.Progress(fetch, three).ShouldBe("3 of 4 in storage");
        RequestRules.IsMet(fetch, new RequestFacts { Stash = _ => 4 }).ShouldBeTrue();

        SurvivorRequest clear = new() { Kind = RequestKind.Clear, Building = 3 };
        RequestRules.Text(clear, "Corner Shop on Maple Street").ShouldContain("Corner Shop on Maple Street");
        RequestRules.Delivery(clear).ShouldBeNull();
        RequestRules.IsMet(clear, new RequestFacts()).ShouldBeFalse();
        RequestRules.IsMet(clear, new RequestFacts { Cleared = b => b == 3 }).ShouldBeTrue();

        SurvivorRequest scout = new() { Kind = RequestKind.Scout, Building = 5 };
        RequestRules.IsMet(scout, new RequestFacts()).ShouldBeFalse();
        RequestRules.IsMet(scout, new RequestFacts { Inside = b => b == 5 }).ShouldBeTrue();
        scout.Met = true;
        RequestRules.IsMet(scout, new RequestFacts()).ShouldBeTrue();

        SurvivorRequest defend = new() { Kind = RequestKind.Defend };
        RequestRules.IsMet(defend, new RequestFacts { Stash = _ => 99 }).ShouldBeFalse();
        defend.Met = true;
        RequestRules.IsMet(defend, new RequestFacts()).ShouldBeTrue();

        SurvivorRequest recover = new() { Kind = RequestKind.Recover, Item = ItemCatalogNotes.Keepsake, Count = 1, Building = 4 };
        RequestRules.Delivery(recover).ShouldBe((ItemCatalogNotes.Keepsake, 1));
        RequestRules.IsMet(recover, new RequestFacts { Stash = id => id == ItemCatalogNotes.Keepsake ? 1 : 0 }).ShouldBeTrue();
        foreach (RequestKind kind in Enum.GetValues<RequestKind>())
        {
            RequestRules.Text(new SurvivorRequest { Kind = kind, Item = "bandage", Count = 2 }, "somewhere").ShouldNotContain('\u2014'.ToString());
        }
    }

    [Test]
    public void TimeFormatsAndLoyaltyStartsAboveThree()
    {
        RequestRules.FormatTime(725f).ShouldBe("12:05");
        RequestRules.FormatTime(0.2f).ShouldBe("0:01");
        RequestRules.FormatTime(-4f).ShouldBe("0:00");
        RequestRules.TimeFraction(new SurvivorRequest { Left = 300f, Total = 1200f }).ShouldBe(0.25f);
        RequestRules.TimeFraction(new SurvivorRequest()).ShouldBe(0f);
        RequestRules.LoyaltyBonus(0).ShouldBe(0f);
        RequestRules.LoyaltyBonus(3).ShouldBe(0f);
        RequestRules.LoyaltyBonus(4).ShouldBe(0.25f);
    }

    [Test]
    public void StateCompletesFailsAndCountsDownTime()
    {
        RequestState state = new();
        SurvivorRequest a = RequestPlan.Create(new SeededRandom(1), state.TakeId(), 7, "Mara", Full());
        SurvivorRequest b = RequestPlan.Create(new SeededRandom(2), state.TakeId(), 8, "Dex", Full());
        state.Add(a);
        state.Add(b);
        state.Full.ShouldBeFalse();
        state.Add(RequestPlan.Create(new SeededRandom(3), state.TakeId(), 9, "Ivo", Full()));
        state.Full.ShouldBeTrue();

        float before = a.Left;
        state.Tick(10f);
        a.Left.ShouldBe(before - 10f);
        state.Tick(100000f);
        a.Left.ShouldBe(0f);

        state.Loyalty(7).ShouldBe(0);
        for (int i = 1; i <= 4; i++)
        {
            state.Complete(new SurvivorRequest { Id = 100 + i, Member = 7 }).ShouldBe(i);
        }

        state.Bonus(7).ShouldBe(0.25f);
        state.Bonus(8).ShouldBe(0f);
        state.Completed.ShouldBe(4);
        state.Fail(b);
        state.Failed.ShouldBe(1);
        state.Loyalty(8).ShouldBe(0);
        state.Active.Count.ShouldBe(2);
    }

    [Test]
    public void StateRoundTripsThroughJson()
    {
        RequestState state = new() { Next = 321f };
        state.Add(RequestPlan.Create(new SeededRandom(4), state.TakeId(), 7, "Mara", Full()));
        state.Add(RequestPlan.Create(new SeededRandom(5), state.TakeId(), 8, "Dex", Full()));
        state.Active[0].Met = true;
        state.Complete(new SurvivorRequest { Member = 7 });
        state.Fail(new SurvivorRequest { Member = 8 });
        SaveData save = new() { Requests = state.ToData() };
        SaveData back = JsonSerializer.Deserialize<SaveData>(JsonSerializer.Serialize(save))!;

        RequestState loaded = new();
        loaded.Load(back.Requests);
        JsonSerializer.Serialize(loaded.ToData()).ShouldBe(JsonSerializer.Serialize(state.ToData()));
        loaded.Next.ShouldBe(321f);
        loaded.Loyalty(7).ShouldBe(1);
        loaded.Completed.ShouldBe(1);
        loaded.Active[0].Met.ShouldBeTrue();
        loaded.TakeId().ShouldBeGreaterThan(2);
        new SaveData().Requests.Active.ShouldBeEmpty();
    }

    [Test]
    public void LoyalSurvivorsWorkAQuarterHarder()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int> { [SourceKind.Food] = 1 }, id => new Vector2(100f * id, 0));
        campaign.SetBase(0);
        SurvivorRoster roster = new(campaign);
        SurvivorEncounter meet = new() { Id = 1, Zone = 0, Position = Vector2.Zero, Name = "Mara", Trade = SurvivorTrade.Farmer, Personality = "Quiet.", Look = new SurvivorLook(), Cost = [] };
        roster.Add(meet).ShouldBeTrue();
        roster.TrySetRole(1, SurvivorRole.Farmer).ShouldBeTrue();
        roster.FarmYield.ShouldBe(2);
        roster.FarmYieldExact.ShouldBe(2f);
        roster.LoyaltyBonus = _ => 0.25f;
        roster.FarmYieldExact.ShouldBe(2.5f);
        roster.FarmYield.ShouldBe(3);
    }
}
