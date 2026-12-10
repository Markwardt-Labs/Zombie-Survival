namespace Markwardt.ZombieSurvival;

public class SurvivorStoryTests(Node testScene) : TestClass(testScene)
{
    private static DialogueContext Context(SurvivorStory story, Dictionary<string, int>? bag = null, HashSet<string>? flags = null, DialogueKind kind = DialogueKind.Survivor)
        => new()
        {
            Speaker = new DialogueSpeaker { Id = 7, Kind = kind, Name = "Mara", Trade = SurvivorTrade.Cook, Cost = [new SurvivorCost("beans", 1)] },
            Story = story,
            Bag = bag ?? [],
            Flags = flags ?? [],
        };

    private static void Pick(DialogueSession session, Func<DialogueOption, bool> which)
        => session.Choose(session.Options.ToList().FindIndex(o => which(o)));

    [Test]
    public void EveryStoryIsCompleteAndAsksAndGivesRealItems()
    {
        SurvivorStories.All.Select(s => s.Id).Distinct().Count().ShouldBe(SurvivorStories.All.Count);
        SurvivorStories.All.Select(s => s.Thing).Distinct().Count().ShouldBe(Enum.GetValues<Belonging>().Length);
        foreach (SurvivorStory story in SurvivorStories.All)
        {
            ItemCatalog.Exists(story.Want).ShouldBeTrue(story.Id);
            ItemCatalog.Exists(story.Gift).ShouldBeTrue(story.Id);
            story.Gift.ShouldNotBe(story.Want, story.Id);
            story.GiftCount.ShouldBeInRange(1, 10, story.Id);
            foreach (string line in new[] { story.Past, story.Memory, story.Ask, story.Thanks, story.After }.Concat(story.Barks))
            {
                line.Length.ShouldBeInRange(5, 170, story.Id);
                line.ShouldNotContain(((char)0x2014).ToString());
            }

            story.Barks.ShouldAllBe(b => b.Length <= 48);
        }
    }

    [Test]
    public void PeopleOfACityTellDifferentStoriesAndTheSameOnesEveryTime()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap city = TestCities.Get(seed);
            List<SurvivorEncounter> planned = SurvivorPlanner.Plan(city.Buildings, city.Zones, seed);
            IReadOnlyDictionary<int, SurvivorStory> stories = SurvivorStories.Assign(seed, planned.Select(e => (e.Id, e.Trade)));
            stories.Values.Select(s => s.Id).Distinct().Count().ShouldBe(Math.Min(planned.Count, SurvivorStories.All.Count));
            foreach (IGrouping<SurvivorTrade, SurvivorEncounter> trade in planned.GroupBy(e => e.Trade))
            {
                trade.Select(e => stories[e.Id].Work).Distinct().Count().ShouldBe(Math.Min(trade.Count(), SurvivorStories.WorkOf(trade.Key).Count));
            }

            IReadOnlyDictionary<int, SurvivorStory> again = SurvivorStories.Assign(seed, planned.AsEnumerable().Reverse().Select(e => (e.Id, e.Trade)));
            planned.ShouldAllBe(e => again[e.Id].Id == stories[e.Id].Id && again[e.Id].Work == stories[e.Id].Work);
        }
    }

    [Test]
    public void EveryBelongingIsPaintedAndLooksDifferentOnceTheFavourIsDone()
    {
        HashSet<string> seen = [];
        foreach (Belonging thing in Enum.GetValues<Belonging>())
        {
            byte[] before = BelongingArt.Paint(thing, false).Image.GetData();
            byte[] after = BelongingArt.Paint(thing, true).Image.GetData();
            before.ShouldNotBe(after, thing.ToString());
            seen.Add(Convert.ToBase64String(before)).ShouldBeTrue(thing.ToString());
        }
    }

    [Test]
    public void ABelongingStandsOnTheFloorBesideItsOwner()
    {
        CityMap city = TestCities.Get(4);
        foreach (SurvivorEncounter encounter in SurvivorPlanner.Plan(city.Buildings, city.Zones, 4))
        {
            Vector2 foot = BelongingSpot.Find(city.Zones[encounter.Zone], encounter.Position, encounter.Id);
            foot.DistanceTo(encounter.Position).ShouldBeLessThan(32f);
            city.Zones[encounter.Zone].CanStand(foot).ShouldBeTrue($"building {encounter.Id}");
        }
    }

    [Test]
    public void TheFavourTakesTheItemRaisesTrustAndGivesSomethingBack()
    {
        SurvivorStory story = SurvivorStories.Find("radio")!;
        DialogueTree tree = DialogueCatalog.All["survivor.cook"];
        DialogueSession session = new(tree, Context(story));
        session.Begin();
        Pick(session, o => o.Text.Contains(story.Name, StringComparison.Ordinal));
        session.Options.ShouldContain(o => !o.Enabled && o.Text.Contains("batteries", StringComparison.Ordinal));

        session = new DialogueSession(tree, Context(story, new Dictionary<string, int> { ["battery"] = 2 }));
        session.Begin();
        Pick(session, o => o.Text.Contains(story.Name, StringComparison.Ordinal));
        session.Text.ShouldContain(story.Memory);
        int give = session.Options.ToList().FindIndex(o => o.Enabled && o.Text.StartsWith("Give them", StringComparison.Ordinal));
        IReadOnlyList<DialogueEffect> effects = session.Choose(give);
        effects.Select(e => e.Kind).ShouldBe([DialogueEffectKind.Take, DialogueEffectKind.Trust, DialogueEffectKind.Flag, DialogueEffectKind.Give, DialogueEffectKind.Xp]);
        session.Text.ShouldContain(story.Thanks);
    }

    [Test]
    public void ADoneFavourIsRememberedAndNotOfferedAgain()
    {
        SurvivorStory story = SurvivorStories.Find("pot")!;
        foreach ((string key, DialogueKind kind) in new[] { ("survivor.cook", DialogueKind.Survivor), ("member", DialogueKind.Member), ("party", DialogueKind.Party), ("stranger", DialogueKind.Stranger) })
        {
            DialogueContext context = Context(story, new Dictionary<string, int> { ["beans"] = 5 }, [SurvivorStory.DoneFlag(7)], kind);
            DialogueTree tree = DialogueCatalog.All[key];
            tree.Nodes.ShouldContain(n => n.Id == "story", key);
            DialogueSession session = new(tree, context);
            session.Begin();
            session.Options.ShouldNotContain(o => o.Text.Contains("pot?", StringComparison.Ordinal), key);
        }
    }

    [Test]
    public void LinesAreNotSaidAgainUntilTheOthersWere()
    {
        IReadOnlyList<string> lines = BarkPlan.Lines(BarkSituation.Idle, SurvivorTrade.Cook);
        List<string> recent = [];
        for (int i = 0; i < lines.Count; i++)
        {
            recent.Add(BarkPlan.PickFresh(lines, i * 13, recent)!);
        }

        recent.Distinct().Count().ShouldBe(lines.Distinct().Count());
        BarkPlan.PickFresh(lines, 5, recent).ShouldBe(recent[0]);
    }

    [Test]
    public void ARequestComesWithAReasonThatDiffers()
    {
        HashSet<string> reasons = [];
        for (int id = 0; id < 40; id++)
        {
            string reason = RequestRules.Reason(new SurvivorRequest { Id = id, Member = 3, Kind = RequestKind.Fetch });
            reason.ShouldBe(RequestRules.Reason(new SurvivorRequest { Id = id, Member = 3, Kind = RequestKind.Fetch }));
            reasons.Add(reason);
        }

        reasons.Count.ShouldBeGreaterThanOrEqualTo(6);
    }
}
