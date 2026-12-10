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
    public void TheGroundTheBaseIsPlannedOnLeavesOutCartsHeapsAndShovedFurniture()
    {
        ZoneInfo yard = new() { Id = 0, Kind = ZoneKind.Yard, Width = 1000f, Height = 690f, Floor = new Rect2(0f, 0f, 1000f, 690f) };
        Rect2 wall = new(10f, 20f, 40f, 10f);
        Rect2 shelf = new(300f, 100f, 30f, 12f);
        yard.Blockers.AddRange([wall, shelf]);
        List<Rect2> made = [.. yard.Blockers];

        HaulState haul = new();
        haul.SetOut([(0, new Vector2(500f, 400f))], [(0, new Vector2(700f, 400f), SalvageKind.Lumber)]);
        HaulBodies bodies = new();
        bodies.Apply([yard], haul, _ => { });
        Rect2 sandbags = new(100f, 300f, 50f, 10f);
        Rect2 shoved = new(420f, 90f, 30f, 12f);
        yard.Blockers.Remove(shelf);
        yard.Blockers.AddRange([shoved, sandbags]);
        bodies.In(0).Count().ShouldBe(2);

        BaseLayoutPlan.MadeBlockers(yard.Blockers, bodies.In(0).Append(sandbags), [(shelf, shoved)]).ShouldBe(made, ignoreOrder: true);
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

    [Test]
    public void StandingCartsAndHeapedPalletsBlockButLeaveEveryStreetWalkable()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap city = TestCities.Get(seed);
            HaulState haul = new();
            (List<(int Zone, Vector2 Position)> carts, List<(int Zone, Vector2 Position, SalvageKind Kind)> piles) = HaulPlanner.Plan(city, (_, _, _) => true);
            haul.SetOut(carts, piles);
            List<(NavGrid Grid, ZoneInfo Zone, List<(Vector2 From, Vector2 To)> Ways)> before = [.. city.Zones.Where(z => z.Kind == ZoneKind.Street).Select(z =>
            {
                NavGrid grid = new(z);
                List<Vector2> ends = [.. z.Gates.Select(z.Arrival)];
                return (grid, z, ends.Skip(1).Where(e => grid.CanReach(ends[0], e)).Select(e => (ends[0], e)).ToList());
            })];
            Dictionary<int, int> counts = city.Zones.ToDictionary(z => z.Id, z => z.Blockers.Count);
            HaulBodies bodies = new();
            try
            {
                HashSet<int> changed = [];
                bodies.Apply(city.Zones, haul, z => changed.Add(z));
                changed.Count.ShouldBeGreaterThan(5);
                Cart cart = haul.Carts[0];
                ZoneInfo street = city.Zones[cart.Zone];
                street.CanStand(cart.Position).ShouldBeFalse();
                street.LineClear(cart.Position + new Vector2(-30f, -2f), cart.Position + new Vector2(30f, -2f)).ShouldBeFalse("it breaks sight like any large prop");
                foreach ((_, ZoneInfo zone, List<(Vector2 From, Vector2 To)> ways) in before)
                {
                    NavGrid grid = new(zone);
                    ways.ShouldAllBe(w => grid.CanReach(w.From, w.To), $"seed {seed} zone {zone.Id}");
                }

                haul.Grab(cart.Id, 1);
                bodies.Apply(city.Zones, haul, _ => { });
                street.CanStand(cart.Position).ShouldBeTrue("a held cart blocks nothing");
                haul.Release(1, cart.Zone, new Vector2(street.Gates[0].Position, street.Standing(street.Gates[0]).Y), true);
                bodies.Apply(city.Zones, haul, _ => { });
                street.CanStand(haul.Cart(cart.Id)!.Position).ShouldBeTrue("a cart never shuts a way through");
            }
            finally
            {
                bodies.Apply(city.Zones, new HaulState(), _ => { });
            }

            city.Zones.ShouldAllBe(z => z.Blockers.Count == counts[z.Id]);
        }
    }

    [Test]
    public void ACartIsNotRunNoseFirstIntoAProp()
    {
        ZoneInfo zone = new() { Id = 0, Kind = ZoneKind.Street, Width = 600, Height = CityMap.ZoneHeight, Floor = new Rect2(40f, 216f, 520f, 120f) };
        zone.Blockers.Add(new Rect2(300f, 240f, 40f, 40f));
        HaulRules.CartFits(zone, new Vector2(300f - HaulRules.CartAhead - HaulRules.CartNose + 4f, 260f), true).ShouldBeFalse();
        HaulRules.CartFits(zone, new Vector2(300f - HaulRules.CartAhead - HaulRules.CartNose - 4f, 260f), true).ShouldBeTrue();
        HaulRules.CartFits(zone, new Vector2(358f, 260f), false).ShouldBeFalse();
        HaulRules.CartFits(zone, new Vector2(358f, 260f), true).ShouldBeTrue();
        HaulRules.CartFits(zone, new Vector2(120f, 335.8f), true).ShouldBeTrue("the near edge of the street does not stop a cart");
    }

    [Test]
    public void StreetsNoAlleyJoinsToTheManorHaveAWayToPassLoadsHome()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap city = TestCities.Get(seed);
            bool Home(ZoneInfo zone)
                => zone.Gates.Any(g => HaulRules.WayHome(city, zone, g.Position));

            foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                // The Medical District wheels over the rubble edge into Downtown instead.
                bool wanted = zone.District is not (District.Suburbs or District.Midtown or District.Medical);
                Home(zone).ShouldBe(wanted, $"seed {seed} {zone.District}");
            }
        }
    }

    [Test]
    public void StatsCountTheLoadsBroughtHome()
    {
        StatsRows.Build(new Dictionary<PlayStat, int> { [PlayStat.Hauls] = 4 }, new ProgressStats(), 10, "Normal").ShouldContain(("Loads brought home", "4"));
        StatsRows.Build(new Dictionary<PlayStat, int>(), new ProgressStats(), 10, "Normal").ShouldNotContain(r => r.Label == "Loads brought home");
    }
}
