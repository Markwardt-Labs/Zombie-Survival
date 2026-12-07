namespace Markwardt.ZombieSurvival;

public class TradeTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [1, 7, 42, 12345];

    private static Inventory Bag(params (string Id, int Count)[] items)
    {
        Inventory bag = new();
        foreach ((string id, int count) in items)
        {
            bag.Add(id, count);
        }

        return bag;
    }

    [Test]
    public void EveryItemHasAValueFromOneToForty()
    {
        foreach (ItemDef def in ItemCatalog.All)
        {
            ItemValues.Of(def.Id).ShouldBeInRange(ItemValues.Min, ItemValues.Max, def.Id);
        }
    }

    [Test]
    public void ValuesFollowWhatAnItemIsWorth()
    {
        ItemValues.Of("nails").ShouldBeLessThan(ItemValues.Of("beans"));
        ItemValues.Of("beans").ShouldBeLessThan(ItemValues.Of("bandage"));
        ItemValues.Of("bandage").ShouldBeLessThan(ItemValues.Of("medkit"));
        ItemValues.Of("bat").ShouldBeLessThan(ItemValues.Of("axe"));
        ItemValues.Of("axe").ShouldBeLessThan(ItemValues.Of("chainsaw"));
        ItemValues.Of("scrap").ShouldBeLessThan(ItemValues.Of("generatorpart"));
    }

    [Test]
    public void OffersAreTheSameForTheSameSeedAndDifferWithTheVisit()
    {
        string Write(IEnumerable<TradeOffer> offers) => string.Join(";", offers.Select(o => $"{TradeStack.Describe(o.Ask)}>{o.Give.Describe()}x{o.Stock}{o.Special}"));
        Write(TradePlan.Offers(42, 3, District.Medical)).ShouldBe(Write(TradePlan.Offers(42, 3, District.Medical)));
        Write(TradePlan.Offers(42, 3, District.Medical)).ShouldNotBe(Write(TradePlan.Offers(42, 4, District.Medical)));
        Write(TradePlan.Offers(42, 3, District.Medical)).ShouldNotBe(Write(TradePlan.Offers(42, 3, District.Military)));
    }

    [Test]
    public void EveryTraderHasSixToEightDealsWithOneRareOne()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            foreach (int seed in seeds)
            {
                for (int visit = 1; visit <= 6; visit++)
                {
                    List<TradeOffer> offers = TradePlan.Offers(seed, visit, district);
                    offers.Count.ShouldBeInRange(TradePlan.MinOffers, TradePlan.MaxOffers, $"{district} {seed} {visit}");
                    offers.Count(o => o.Special).ShouldBe(1);
                    offers.Select(o => o.Give.Item).Distinct().Count().ShouldBe(offers.Count, $"{district} {seed} {visit} repeats a good");
                }
            }
        }
    }

    [Test]
    public void EveryDealAsksAQuarterMoreThanItGivesAndUsesRealItems()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            foreach (int seed in seeds)
            {
                for (int visit = 1; visit <= 8; visit++)
                {
                    foreach (TradeOffer offer in TradePlan.Offers(seed, visit, district))
                    {
                        string where = $"{district} {seed} {visit} {offer.Give.Describe()}";
                        ItemCatalog.Exists(offer.Give.Item).ShouldBeTrue(where);
                        offer.Give.Count.ShouldBeGreaterThan(0);
                        offer.Ask.Count.ShouldBeInRange(1, 3, where);
                        offer.Ask.ShouldAllBe(a => ItemCatalog.Exists(a.Item) && a.Count > 0 && a.Item != offer.Give.Item, where);
                        offer.Ask.Select(a => a.Item).Distinct().Count().ShouldBe(offer.Ask.Count, where);
                        ItemValues.Of(offer.Ask).ShouldBeGreaterThanOrEqualTo(TradePlan.Needed(ItemValues.Of(offer.Give.Item) * offer.Give.Count), where);
                        offer.Stock.ShouldBeInRange(1, offer.Special ? 1 : 3, where);
                    }
                }
            }
        }
    }

    [Test]
    public void SurfaceTradersSellFoodMedicineAndMaterialsAndLaterOnesSellTheirDistrictsGoods()
    {
        TradePlan.GivePool(District.Suburbs).ShouldContain("bandage");
        TradePlan.GivePool(District.Midtown).ShouldContain("beans");
        TradePlan.GivePool(District.Midtown).ShouldNotContain("steelplate");
        foreach (District district in new[] { District.Medical, District.Military, District.Industrial, District.Waterfront, District.OldTown })
        {
            IReadOnlyList<string> pool = TradePlan.GivePool(district);
            pool.ShouldContain("steelplate");
            pool.ShouldContain(ItemCatalogDistricts.Of(district).First(id => !ItemCatalog.Get(id).IsWeapon));
            pool.ShouldNotContain("beans");
            TradePlan.AskPool(district).ShouldAllBe(id => ItemCatalog.Get(id).Kind == ItemKind.Material);
        }

        TradePlan.AskPool(District.Suburbs).ShouldContain("scrap");
        TradePlan.AskPool(District.Suburbs).ShouldNotContain("campfire_kit");
    }

    [Test]
    public void TheRareDealGivesAWeaponOfTheDistrictMedkitsOrAResearchPart()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            IReadOnlyList<TradeStack> pool = TradePlan.SpecialPool(district);
            pool.ShouldContain(s => s.Item == "medkit" && s.Count == 2);
            pool.ShouldAllBe(s => ItemCatalog.Exists(s.Item));
            pool.Any(s => ItemCatalog.Get(s.Item).IsWeapon).ShouldBeTrue(district.ToString());
        }

        TradePlan.SpecialPool(District.Military).Where(s => ItemCatalog.Get(s.Item).IsWeapon).ShouldAllBe(s => ItemCatalogDistricts.Of(District.Military).Contains(s.Item));
        TradePlan.SpecialPool(District.Waterfront).ShouldContain(s => s.Item == "harpoon");
    }

    [Test]
    public void TradersComeEveryTwelveToTwentyMinutesAndStaySix()
    {
        TradeRules.VisitSeconds.ShouldBe(360f);
        foreach (int seed in Enumerable.Range(1, 40))
        {
            float wait = TradeRules.NextWait(SeededRandom.From(seed, 723, 1));
            (wait + TradeRules.VisitSeconds).ShouldBeInRange(720f, 1200f);
        }
    }

    [Test]
    public void ZombiesWithinThreeHundredPixelsStopTheTrading()
    {
        Vector2 stall = new(1000f, 284f);
        TradeRules.ZombieBlocker(stall, [new Vector2(1250f, 286f)]).ShouldBe("Zombies too close to trade");
        TradeRules.ZombieBlocker(stall, [new Vector2(1310f, 286f)]).ShouldBeNull();
        TradeRules.ZombieBlocker(stall, []).ShouldBeNull();
    }

    [Test]
    public void AStallIsOnlyReachedFromNearby()
    {
        TradeRules.InReach(new Vector2(1030f, 290f), new Vector2(1000f, 284f)).ShouldBeTrue();
        TradeRules.InReach(new Vector2(1100f, 290f), new Vector2(1000f, 284f)).ShouldBeFalse();
        TradeRules.InReach(new Vector2(1000f, 330f), new Vector2(1000f, 284f)).ShouldBeFalse();
    }

    [Test]
    public void ADealNeedsTheItemsStockAndRoomInTheBag()
    {
        TradeOffer offer = new() { Ask = [new TradeStack("beans", 3)], Give = new TradeStack("bandage", 1), Stock = 2 };
        TradeRules.Blocker(offer, Bag(("beans", 3)), null).ShouldBeNull();
        TradeRules.Blocker(offer, Bag(("beans", 2)), null).ShouldBe("You do not have the items");
        TradeRules.Blocker(offer, Bag(("beans", 3)), "Zombies too close to trade").ShouldBe("Zombies too close to trade");
        TradeRules.Blocker(new TradeOffer { Ask = offer.Ask, Give = offer.Give, Stock = 0 }, Bag(("beans", 3)), null).ShouldBe("Sold out");
    }

    [Test]
    public void AFullBagStillTakesTheGoodsWhenThePaymentFreesASlot()
    {
        Inventory full = new();
        for (int i = 0; i < Inventory.SlotCount - 1; i++)
        {
            full.Slots[i] = ItemStack.Create(i % 2 == 0 ? "bat" : "crowbar");
        }

        full.Slots[Inventory.SlotCount - 1] = ItemStack.Create("beans", 3);
        TradeStack give = new("bandage", 1);
        TradeRules.Fits(full, [new TradeStack("beans", 3)], give).ShouldBeTrue();
        TradeRules.Fits(full, [new TradeStack("beans", 2)], give).ShouldBeFalse();
        full.CountOf("beans").ShouldBe(3);
    }

    [Test]
    public void ThePaymentLeavesTheBagAndStaysOutOnARefundOnlyWhenGivenBack()
    {
        Inventory bag = Bag(("beans", 5), ("planks", 2));
        TradeOffer offer = new() { Ask = [new TradeStack("beans", 3), new TradeStack("planks", 2)], Give = new TradeStack("medkit", 1), Stock = 1 };
        TradeRules.CanPay(bag, offer.Ask).ShouldBeTrue();
        foreach (TradeStack stack in offer.Ask)
        {
            bag.Remove(stack.Item, stack.Count).ShouldBeTrue();
        }

        bag.CountOf("beans").ShouldBe(2);
        bag.CountOf("planks").ShouldBe(0);
        TradeRules.CanPay(bag, offer.Ask).ShouldBeFalse();
    }

    [Test]
    public void StallsStayClearOfTheDoorsAndAlleysToAvoid()
    {
        List<(float Center, float Half)> avoid = [(1000f, 90f), (1400f, 90f)];
        foreach (int seed in Enumerable.Range(1, 60))
        {
            float x = TradeRules.PickSpot(SeededRandom.From(seed, 724), 1200f, 6000f, avoid);
            x.ShouldBeInRange(260f, 5740f);
            avoid.All(a => Math.Abs(a.Center - x) > a.Half).ShouldBeTrue($"seed {seed} x {x}");
        }
    }

    [Test]
    public void TheVisitSurvivesTheWayToOtherMachines()
    {
        TradeVisit visit = new() { Id = 4, Zone = 2, X = 1500f, Y = 284f, District = District.Industrial, Name = "Gus", LookCode = new SurvivorLook().Encode(), Left = 200f, Offers = TradePlan.Offers(9, 4, District.Industrial) };
        TradeVisit? copy = TradeVisit.FromJson(visit.ToJson());
        copy.ShouldNotBeNull();
        copy.Id.ShouldBe(4);
        copy.District.ShouldBe(District.Industrial);
        copy.Position.ShouldBe(new Vector2(1500f, 284f));
        copy.Offers.Count.ShouldBe(visit.Offers.Count);
        copy.Offers[0].Ask.Select(a => a.Describe()).ShouldBe(visit.Offers[0].Ask.Select(a => a.Describe()));
        copy.Offers.Select(o => o.Stock).ShouldBe(visit.Offers.Select(o => o.Stock));
        copy.Look.Accessory.ShouldBe(TradeRules.HatAccessory);
        TradeVisit.FromJson(string.Empty).ShouldBeNull();
        TradeVisit.FromJson("{ not json").ShouldBeNull();
    }

    [Test]
    public void TheTraderHasAHatAndAStallThatArePainted()
    {
        SurvivorLook plain = TradeRules.LookOf(5, 1) with { Accessory = 0 };
        SurvivorLook hatted = TradeRules.LookOf(5, 1);
        hatted.Accessory.ShouldBe(TradeRules.HatAccessory);
        FigureFrames a = ArtLibrary.Survivor(plain, WeaponStyle.None);
        FigureFrames b = ArtLibrary.Survivor(hatted, WeaponStyle.None);
        a.Idle[0].GetImage().GetData().SequenceEqual(b.Idle[0].GetImage().GetData()).ShouldBeFalse();
        PixelCanvas stall = TraderArt.PaintStall();
        stall.Width.ShouldBe(TraderArt.StallWidth);
        stall.Height.ShouldBe(TraderArt.StallHeight);
        PixelCanvas counter = TraderArt.PaintCounter();
        counter.Width.ShouldBe(TraderArt.CounterWidth);
        foreach (PixelCanvas canvas in new[] { stall, counter })
        {
            int opaque = 0;
            for (int y = 0; y < canvas.Height; y++)
            {
                for (int x = 0; x < canvas.Width; x++)
                {
                    opaque += canvas.Get(x, y).A > 0.5f ? 1 : 0;
                }
            }

            opaque.ShouldBeGreaterThan(300);
        }
    }

    [Test]
    public void ThePlayerSaveRemembersTheRespawnAndTheCampfireKitIsMadeAtABase()
    {
        new PlayerSave().Respawn.ShouldBe(-1);
        PlayerSave? back = JsonSerializer.Deserialize<PlayerSave>(JsonSerializer.Serialize(new PlayerSave { Respawn = 17 }));
        back!.Respawn.ShouldBe(17);
        ItemCatalog.Exists(ItemCatalogTrade.CampfireKit).ShouldBeTrue();
        Recipes.Find(ItemCatalogTrade.CampfireKit).ShouldNotBeNull();
        Recipes.Find(ItemCatalogTrade.CampfireKit)!.Inputs.Keys.ShouldBe(["planks", "cloth", "fuel"], true);
    }
}
