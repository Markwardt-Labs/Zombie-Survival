namespace Markwardt.ZombieSurvival;

public class ServiceBoardTests(Node testScene) : TestClass(testScene)
{
    private static DialogueSpeaker Speaker(SpecialLocation location)
        => new() { Id = location.SpeakerId, Kind = DialogueKind.Place, Name = location.Character.Name, Personality = location.Character.Personality, Tone = location.Character.Tone, Look = location.Character.Look, Home = 0, Place = location, Cost = [] };

    private static DialogueContext Context(SpecialLocation location, int trust = 5, IReadOnlyDictionary<string, int>? uses = null, ItemStack? held = null, bool wounded = true, bool sick = true)
        => new()
        {
            Speaker = Speaker(location),
            Seed = 9,
            Day = 9,
            Hour = 11f,
            Visits = 2,
            Trust = trust,
            Reputation = 5,
            Bag = ItemCatalog.All.ToDictionary(i => i.Id, _ => 40),
            Discovered = new HashSet<DiscoveryFlag> { DiscoveryFlag.Everything },
            Uses = uses ?? new Dictionary<string, int>(),
            Held = held,
            HealthFraction = wounded ? 0.4f : 1f,
            Sick = sick,
            HasDog = true,
            DogNeedsCare = true,
            ArmorWorn = 1,
            ArmorWear = 0.5f,
            Vars = new Dictionary<string, string> { ["district"] = "Midtown", ["street"] = "Main", ["player"] = "Ada", ["place"] = "Shop" },
        };

    private static ItemStack WornWeapon()
    {
        ItemStack bat = ItemStack.Create("bat");
        return bat with { Durability = Math.Max(1, ModRules.MaxDurability(bat) / 3) };
    }

    private static IEnumerable<string> Listed(DialogueTree tree)
        => tree.Nodes.SelectMany(n => n.Choices).SelectMany(c => c.Effects).Where(e => e.Kind == DialogueEffectKind.OpenPanel).SelectMany(e => e.Arg2.Split(','));

    [Test]
    public void EveryMenuLikeNodeOfEveryPlaceIsListedByAPanelAndNoTalkChoiceLeadsToIt()
    {
        foreach (SpecialLocation location in SpecialCatalog.All)
        {
            DialogueTree tree = DialogueCatalog.All[location.TreeKey];
            HashSet<string> menus = [.. tree.Nodes.Where(n => ServiceBoard.KindOf(n) != null).Select(n => n.Id)];
            menus.Count.ShouldBeGreaterThan(0, location.Key);
            HashSet<string> listed = [.. Listed(tree)];
            listed.SetEquals(menus).ShouldBeTrue($"{location.Key}: panels list {string.Join(',', listed)} but the menu nodes are {string.Join(',', menus)}");
            tree.Find("svc")!.Choices.Where(c => c.Next != null && menus.Contains(c.Next)).Select(c => c.Text).ShouldBeEmpty($"{location.Key}: a choice of the services node still walks into a menu node");
            tree.Validate().ShouldBeEmpty(location.Key);
        }
    }

    [Test]
    public void TheServicesNodeOffersOneChoiceForEachKindOfPanel()
    {
        foreach (SpecialLocation location in SpecialCatalog.All)
        {
            DialogueTree tree = DialogueCatalog.All[location.TreeKey];
            List<DialogueEffect> openers = [.. tree.Find("svc")!.Choices.SelectMany(c => c.Effects).Where(e => e.Kind == DialogueEffectKind.OpenPanel)];
            openers.Select(e => e.Arg).Distinct().Count().ShouldBe(openers.Count, location.Key);
            foreach (DialogueEffect opener in openers)
            {
                PanelKind kind = Enum.Parse<PanelKind>(opener.Arg);
                opener.Arg2.Split(',').ShouldAllBe(id => ServiceBoard.KindOf(tree.Find(id)!) == kind, location.Key);
            }
        }
    }

    [Test]
    public void EveryServiceOfEveryPlaceShowsAsARowWithItsEffects()
    {
        foreach (SpecialLocation location in SpecialCatalog.All)
        {
            DialogueTree tree = DialogueCatalog.All[location.TreeKey];
            DialogueContext context = Context(location, held: WornWeapon());
            int expected = tree.Nodes.Where(n => ServiceBoard.KindOf(n) != null).SelectMany(n => n.Choices).Count(c => c.Effects.Count > 0 && (c.When?.Invoke(context) ?? true) && ((c.Needs?.Invoke(context) ?? true) || c.Known == null || c.Known(context)));
            int rows = 0;
            foreach (PanelKind kind in Enum.GetValues<PanelKind>())
            {
                string[] nodes = [.. tree.Nodes.Where(n => ServiceBoard.KindOf(n) == kind).Select(n => n.Id)];
                ServiceBoard board = new(tree, kind, nodes, context);
                rows += board.Entries.Count;
                foreach (ServiceEntry entry in board.Entries.Where(e => e.Enabled))
                {
                    board.Take(entry.Index).ShouldNotBeEmpty($"{location.Key} {entry.Title}");
                }
            }

            rows.ShouldBe(expected, location.Key);
            rows.ShouldBeGreaterThan(0, location.Key);
        }
    }

    [Test]
    public void ADealRowShowsItsPaymentGoodsAndDailyUses()
    {
        SpecialLocation doctor = SpecialCatalog.All.First(l => l.Service == SpecialService.Doctor);
        DialogueTree tree = DialogueCatalog.All[doctor.TreeKey];
        ServiceBoard board = new(tree, PanelKind.Shop, ["svc.stock"], Context(doctor, trust: 0, uses: new Dictionary<string, int> { ["bandage"] = 1 }));
        ServiceEntry bandage = board.Entries.First(e => e.Gains.Any(g => g.Item == "bandage"));
        bandage.Costs.ShouldBe([new ItemAmount("cloth", PlaceRules.Ask("bandage", 2, "cloth", false))]);
        bandage.Gains.ShouldBe([new ItemAmount("bandage", 2)]);
        bandage.PerDay.ShouldBe(3);
        bandage.Used.ShouldBe(1);
        bandage.Left.ShouldBe(2);
        bandage.Enabled.ShouldBeTrue();
        ShopModel.Counter(board)[0].Rows.First(r => r.Goods.Item == "bandage").Note.ShouldBe("2 of 3 left today");

        ServiceBoard spent = new(tree, PanelKind.Shop, ["svc.stock"], Context(doctor, trust: 0, uses: new Dictionary<string, int> { ["bandage"] = 3 }));
        ServiceEntry gone = spent.Entries.First(e => e.Gains.Any(g => g.Item == "bandage"));
        gone.Enabled.ShouldBeFalse();
        gone.Reason.ShouldNotBeNullOrEmpty();
        spent.Take(gone.Index).ShouldBeEmpty();
    }

    [Test]
    public void ATrustGatedDealOnlyListsWhenTheTrustIsReached()
    {
        SpecialLocation doctor = SpecialCatalog.All.First(l => l.Service == SpecialService.Doctor);
        DialogueTree tree = DialogueCatalog.All[doctor.TreeKey];
        ServiceBoard stranger = new(tree, PanelKind.Shop, ["svc.stock"], Context(doctor, trust: 0));
        ServiceBoard friend = new(tree, PanelKind.Shop, ["svc.stock"], Context(doctor, trust: PlaceRules.FriendTrust));
        stranger.Entries.ShouldNotContain(e => e.Gains.Any(g => g.Item == "medkit"));
        friend.Entries.ShouldContain(e => e.Gains.Any(g => g.Item == "medkit"));
        friend.Entries.First(e => e.Gains.Any(g => g.Item == "bandage")).Costs[0].Count.ShouldBeLessThan(stranger.Entries.First(e => e.Gains.Any(g => g.Item == "bandage")).Costs[0].Count + 1);
    }

    [Test]
    public void TheWorkbenchListsModsRepairsAndMendingWithTheirPartsAndTheBench()
    {
        SpecialLocation gunsmith = SpecialCatalog.All.First(l => l.Service == SpecialService.Gunsmith);
        DialogueTree tree = DialogueCatalog.All[gunsmith.TreeKey];
        DialogueContext context = Context(gunsmith, held: WornWeapon());
        string[] nodes = [.. tree.Nodes.Where(n => ServiceBoard.KindOf(n) == PanelKind.Craft).Select(n => n.Id)];
        nodes.ShouldContain("svc.mod");
        nodes.ShouldContain("svc.repair");
        ServiceBoard board = new(tree, PanelKind.Craft, nodes, context);
        ServiceEntry sharpened = board.Entries.First(e => e.Title.Contains("Sharpened", StringComparison.Ordinal));
        sharpened.Costs.ShouldContain(new ItemAmount("tape", 1));
        sharpened.Costs.Single(c => c.Item == "scrap").Count.ShouldBe(2 + 3);
        sharpened.Detail.ShouldContain("damage");
        sharpened.Effect.ShouldBe(DialogueEffectKind.Mod);
        sharpened.PerDay.ShouldBe(2);
        ServiceEntry repair = board.Entries.First(e => e.Effect == DialogueEffectKind.Repair);
        repair.Costs.ShouldBe([new ItemAmount("scrap", 3), new ItemAmount("tape", 1)]);
        repair.PerDay.ShouldBe(3);
        board.Take(repair.Index).ShouldContain(e => e.Kind == DialogueEffectKind.Repair);

        BenchModel bench = BenchModel.Of(context);
        bench.Item.ShouldBe("bat");
        bench.Wear.ShouldBeGreaterThan(0.5f);
        bench.WeaponLine.ShouldContain("Condition");
        bench.ArmorLine.ShouldContain("Condition");
        BenchModel.Of(Context(gunsmith)).WeaponLine.ShouldContain("Hold a weapon");
    }

    [Test]
    public void AServiceKeepsItsReasonAndSaysWhatTheSpeakerAnswersAfterwards()
    {
        SpecialLocation doctor = SpecialCatalog.All.First(l => l.Service == SpecialService.Doctor);
        DialogueTree tree = DialogueCatalog.All[doctor.TreeKey];
        string[] nodes = ["svc.heal", "svc.cure"];
        ServiceBoard board = new(tree, PanelKind.Services, nodes, Context(doctor, trust: 0) with { Bag = new Dictionary<string, int>() });
        board.Sections.Count.ShouldBe(2);
        board.Sections[0].Title.ShouldBe("Treatment");
        board.Quote.ShouldNotBeNullOrEmpty();
        ServiceEntry pay = board.Entries[0];
        pay.Enabled.ShouldBeFalse();
        pay.Reason.ShouldNotBeNullOrEmpty();
        pay.Costs.ShouldBe([new ItemAmount("cloth", 3)]);
        pay.Effect.ShouldBe(DialogueEffectKind.Heal);
        pay.Detail.ShouldBe("Heals you fully");
        board.Say(pay.Next!).ShouldNotBeNullOrEmpty();

        ServiceBoard fine = new(tree, PanelKind.Services, nodes, Context(doctor, wounded: false, sick: false));
        fine.Entries.ShouldBeEmpty();
        fine.Quote.ShouldNotBeNullOrEmpty("with nothing to list the speaker still says why");
    }

    [Test]
    public void WagersShowTheirStakeAndLeaveTheOutcomeToTheLine()
    {
        SpecialLocation bar = SpecialCatalog.All.First(l => l.Service == SpecialService.Barkeep);
        DialogueTree tree = DialogueCatalog.All[bar.TreeKey];
        ServiceBoard board = new(tree, PanelKind.Services, ["svc.dice"], Context(bar));
        ServiceEntry bet = board.Entries[0];
        bet.Effect.ShouldBe(DialogueEffectKind.Wager);
        bet.Costs.Count.ShouldBe(1);
        bet.PerDay.ShouldBe(3);
        board.Take(0).ShouldContain(e => e.Kind == DialogueEffectKind.Wager);
        board.Say("svc.roll").ShouldNotBeNullOrEmpty();
    }

    [Test]
    public void TheMoreChoiceAndCostsOfAChoiceShowAsItems()
    {
        DialogueOption option = new("Pay for the dressing (3 cloth)", true, null, false, [new ItemAmount("cloth", 3)]);
        option.Display.ShouldBe("Pay for the dressing");
        option.Price.ShouldBe([new ItemAmount("cloth", 3)]);
        new DialogueOption("Plain (not a cost)", true, null).Display.ShouldBe("Plain (not a cost)");
    }

    [Test]
    public void TheTraderSwapsListAsAShopBoardAndHaggleOpensThePanel()
    {
        DialogueTree tree = DialogueCatalog.All["trader"];
        tree.Validate().ShouldBeEmpty();
        ServiceBoard.KindOf(tree.Find(Fx.TradeSwapsNode)!).ShouldBe(PanelKind.Shop);
        tree.Find("haggle")!.Choices.SelectMany(c => c.Effects).ShouldContain(e => e.Kind == DialogueEffectKind.OpenTrade);
        tree.Find("hub")!.Choices[0].Effects.ShouldBe([Fx.OpenTrade()]);
        Fx.OpenTrade().Closes.ShouldBeFalse();
        Fx.OpenBoard().Closes.ShouldBeTrue();
        Fx.OpenPanel(PanelKind.Craft, "svc.mod").Closes.ShouldBeFalse();
    }

    [Test]
    public void AnOpenPanelEffectReachesTheHostWithItsKindAndNodes()
    {
        List<string> calls = [];
        DialogueEffects.Apply(Fx.OpenPanel(PanelKind.Services, "svc.heal", "svc.cure"), 5, new PanelHost(calls)).ShouldBeFalse();
        calls.ShouldBe(["Services svc.heal,svc.cure"]);
        DialogueEffect? decoded = DialogueEffect.Decode(nameof(DialogueEffectKind.OpenPanel), Fx.OpenPanel(PanelKind.Shop, "svc.stock").Encode());
        decoded.ShouldBe(Fx.OpenPanel(PanelKind.Shop, "svc.stock"));
    }

    [Test]
    public void ALimitFollowsThroughCombinedConditions()
    {
        Req.LimitOf(Req.Left("mod", 2)).ShouldBe(new Limit("mod", 2));
        Req.LimitOf(Req.All(Req.Has("scrap"), Req.Left("repair", 3))).ShouldBe(new Limit("repair", 3));
        Req.LimitOf(Req.Has("scrap")).ShouldBeNull();
        Req.LimitOf(null).ShouldBeNull();
    }

    private sealed class PanelHost(List<string> calls) : IDialogueHost
    {
        public void OpenPanel(PanelKind kind, IReadOnlyList<string> nodes) => calls.Add($"{kind} {string.Join(',', nodes)}");

        public void Take(string item, int count) { }

        public void Give(int speaker, string item, int count) { }

        public void Xp(SkillKind kind, int amount) { }

        public void Heal(float amount) { }

        public void Trust(int speaker, int amount) { }

        public void Reputation(int amount) { }

        public void SetFlag(string flag) { }

        public void Recruit(int speaker) { }

        public void OpenTrade() { }

        public void OpenBoard() { }

        public void AskRequest(int speaker) { }

        public void Reveal(string rumor) { }

        public void ShowHint(string id) { }

        public void SetRole(int speaker, SurvivorRole role) { }

        public void SetHold(bool hold) { }

        public void Use(int speaker, string key) { }

        public void Cure() { }

        public void Repair(int percent) { }

        public void Mend(int percent) { }

        public void FitMod(string mod) { }

        public void Rest() { }

        public void Buff(PlaceBuffKind kind) { }

        public void Wager(int speaker, string item, int count) { }

        public void CareForDog() { }
    }
}
