namespace Markwardt.ZombieSurvival;

/// <summary>Handcarts and salvage: loading, wheeling, saving, where they stand and how they look.</summary>
public class HaulTests(Node testScene) : TestClass(testScene)
{
    private static HaulState Street()
    {
        HaulState haul = new();
        haul.SetOut([(2, new Vector2(300f, 270f))], [.. Enumerable.Range(0, 4).Select(i => (2, new Vector2(340f + (i * 8f), 260f), (SalvageKind)i))]);
        return haul;
    }

    [Test]
    public void OnlyOnePairOfHandsHoldsACartAtATime()
    {
        HaulState haul = Street();
        haul.Grab(1, 0).ShouldBeFalse();
        haul.Grab(1, 5).ShouldBeTrue();
        haul.Grab(1, 7).ShouldBeFalse();
        haul.HeldBy(5)!.Id.ShouldBe(1);
        haul.Release(7, 2, Vector2.Zero, true).ShouldBeFalse();
        haul.Release(5, 3, new Vector2(80f, 250f), false).ShouldBeTrue();
        haul.HeldBy(5).ShouldBeNull();
        (haul.Cart(1)!.Zone, haul.Cart(1)!.Position, haul.Cart(1)!.FacingRight).ShouldBe((3, new Vector2(80f, 250f), false));
    }

    [Test]
    public void ACartTakesThreeLoadsAndATakenPileGathersAgain()
    {
        HaulState haul = Street();
        haul.Heave(1, 1, 100.0).ShouldBeTrue();
        haul.Heave(1, 1, 100.0).ShouldBeFalse("the pallet is bare");
        haul.Heave(1, 2, 100.0).ShouldBeTrue();
        haul.Heave(1, 3, 100.0).ShouldBeTrue();
        haul.Heave(1, 4, 100.0).ShouldBeFalse("the bed is full");
        haul.Cart(1)!.Loads.ShouldBe([SalvageKind.Lumber, SalvageKind.Masonry, SalvageKind.ScrapIron]);
        haul.TakeTop(1).ShouldBe(SalvageKind.ScrapIron);
        haul.Unload(1).ShouldBe([SalvageKind.Lumber, SalvageKind.Masonry]);
        haul.Unload(1).ShouldBeEmpty();
        haul.TakeTop(1).ShouldBeNull();

        haul.Refill(100.0, _ => SalvageKind.Machinery).ShouldBeFalse();
        haul.Refill(100.0 + HaulRules.RefillSeconds, _ => SalvageKind.Machinery).ShouldBeTrue();
        (haul.Pile(1)!.Present, haul.Pile(1)!.Kind, haul.Pile(1)!.Taken).ShouldBe((true, SalvageKind.Machinery, 1));
    }

    [Test]
    public void ASaveKeepsCartsAndPilesButNobodyAtTheHandles()
    {
        HaulState haul = Street();
        haul.Heave(1, 2, 50.0);
        haul.Grab(1, 9);
        string json = JsonSerializer.Serialize(new SaveData { Haul = haul.ToData() });
        HaulState loaded = new();
        loaded.Load(JsonSerializer.Deserialize<SaveData>(json)!.Haul, 10);
        loaded.Planned.ShouldBeTrue();
        loaded.Cart(1)!.Pusher.ShouldBe(0);
        loaded.Cart(1)!.Loads.ShouldBe([SalvageKind.Masonry]);
        loaded.Pile(2)!.Present.ShouldBeFalse();

        HaulState synced = new();
        synced.Load(haul.ToData(), 10, true);
        synced.HeldBy(9).ShouldNotBeNull();

        HaulState old = new();
        old.Load(JsonSerializer.Deserialize<SaveData>("{}")!.Haul, 10);
        old.Planned.ShouldBeFalse("a save from before carts has them set out anew");
    }

    [Test]
    public void ALoadIsRealGoodsAndPrisingItOpenGivesHalf()
    {
        foreach (SalvageKind kind in Enum.GetValues<SalvageKind>())
        {
            HaulRules.Name(kind).ShouldNotBeNullOrWhiteSpace();
            HaulRules.Yield(kind).ShouldNotBeEmpty();
            HaulRules.Yield(kind).ShouldAllBe(y => ItemCatalog.Exists(y.Id) && y.Count > 0);
            HaulRules.Prised(kind).Sum(p => p.Count).ShouldBeLessThan(HaulRules.Yield(kind).Sum(y => y.Count));
        }

        HaulRules.Speed(3, false).ShouldBeLessThan(HaulRules.Speed(0, false));
        HaulRules.Speed(3, true).ShouldBeGreaterThan(HaulRules.Speed(3, false));
        HaulRules.Speed(0, true).ShouldBeLessThan(1f);
        HaulRules.Noise(3).ShouldBeGreaterThan(HaulRules.Noise(0));
        HaulRules.Passes(GateKind.Alley).ShouldBeTrue();
        HaulRules.Passes(GateKind.ManorGate).ShouldBeTrue();
        HaulRules.Passes(GateKind.FrontDoor).ShouldBeFalse();
        HaulRules.Passes(GateKind.StairsUp).ShouldBeFalse();
    }

    [Test]
    public void EveryCitySetsACartAndAPileByTheStartWhereOneCanStand()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap city = TestCities.Get(seed);
            (List<(int Zone, Vector2 Position)> carts, List<(int Zone, Vector2 Position, SalvageKind Kind)> piles) = HaulPlanner.Plan(city, (_, _, _) => true);
            carts.Count.ShouldBeGreaterThan(5);
            piles.Count.ShouldBeGreaterThan(10);
            carts.ShouldContain(c => c.Zone == city.StartZone && c.Position.X - city.Start.X < 500f);
            piles.ShouldContain(p => p.Zone == city.StartZone && p.Position.X - city.Start.X < 900f);
            foreach ((int zone, Vector2 position) in carts.Concat(piles.Select(p => (p.Zone, p.Position))))
            {
                city.Zones[zone].Kind.ShouldBe(ZoneKind.Street);
                city.Zones[zone].CanStandBody(position).ShouldBeTrue();
            }

            HaulPlanner.Plan(city, (_, _, _) => true).Piles.ShouldBe(piles);
        }
    }

    [Test]
    public void CartsPilesAndThePushingFigureArePaintedWithoutSpilling()
    {
        SalvageKind[] kinds = Enum.GetValues<SalvageKind>();
        HashSet<string> seen = [];
        foreach (SalvageKind kind in kinds)
        {
            PixelCanvas cart = HaulArt.PaintCart([kind, kind, kind], 1, true);
            PixelCanvas pile = HaulArt.PaintPile(kind, true);
            cart.Spilled.ShouldBe(0);
            pile.Spilled.ShouldBe(0);
            seen.Add(Convert.ToBase64String(pile.Image.GetData())).ShouldBeTrue($"{kind} looks like another");
        }

        HaulArt.PaintCart([], 0, false).Image.GetData().ShouldNotBe(HaulArt.PaintCart([], 2, false).Image.GetData());
        Image[] push = FigureSheet.PaintPush(ArtLibrary.FigureOf(new SurvivorLook()));
        push.Length.ShouldBeGreaterThan(2);
        push.ShouldAllBe(i => !i.GetUsedRect().Size.Equals(Vector2I.Zero));
    }
}
