namespace Markwardt.ZombieSurvival;

/// <summary>Live car alarms, leaked fuel and broken glass: where they are planned, what reaches them, what they remember and how they look.</summary>
public class StreetHazardTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    [Test]
    public void TheSameCityPlansTheSameHazardsAndEveryStreetHasEachKind()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            StreetHazardPlan plan = StreetHazardPlanner.Plan(city);
            StreetHazardPlan again = StreetHazardPlanner.Plan(city);
            again.Cars.Select(c => c.Id).ShouldBe(plan.Cars.Select(c => c.Id));
            again.Spills.ShouldBe(plan.Spills);
            again.Glass.ShouldBe(plan.Glass);
            foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                plan.Cars.ShouldContain(c => c.Zone == street.Id, $"seed {seed} street {street.Id}");
                plan.Spills.ShouldContain(s => s.Zone == street.Id, $"seed {seed} street {street.Id}");
                plan.Glass.ShouldContain(g => g.Zone == street.Id, $"seed {seed} street {street.Id}");
            }
        }
    }

    [Test]
    public void TheCityCarriesTheHazardsPlannedBeforeAnythingStandsInItsStreets()
    {
        // A joined machine gets the handcarts before it first looks at a hazard, so the plan may not wait for that look.
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            StreetHazardPlan plan = StreetHazardPlanner.Plan(city);
            city.StreetHazards.Cars.Select(c => c.Id).ShouldBe(plan.Cars.Select(c => c.Id));
            city.StreetHazards.Spills.ShouldBe(plan.Spills);
            city.StreetHazards.Glass.ShouldBe(plan.Glass);
        }
    }

    [Test]
    public void HazardsStandWhereTheyCanBeSeenAndNeverAtTheStartOrADoor()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            StreetHazardPlan plan = StreetHazardPlanner.Plan(city);
            foreach (LiveCar car in plan.Cars)
            {
                StreetHazardPlanner.CarIds.ShouldContain(car.Prop.Id);
                city.Zones[car.Zone].StreetProps[car.PropIndex].ShouldBe(car.Prop);
            }

            foreach ((int zone, Vector2 at, float half) in plan.Spills.Select(s => (s.Zone, s.Position, s.Radius)).Concat(plan.Glass.Select(g => (g.Zone, g.Position, g.HalfWidth))))
            {
                ZoneInfo street = city.Zones[zone];
                street.CanStandBody(at).ShouldBeTrue();
                street.StreetProps.ShouldNotContain(p => StreetHazardPlanner.Covers(p, at, half));
                street.Gates.ShouldNotContain(g => Math.Abs(street.Standing(g).X - at.X) < half && Math.Abs(street.Standing(g).Y - at.Y) < 40f);
                if (zone == city.StartZone)
                {
                    at.X.ShouldBeGreaterThan(city.Start.X + 300f);
                }
            }

            foreach (FuelSpill spill in plan.Spills)
            {
                city.Zones[spill.Zone].CanStandBody(spill.Can).ShouldBeTrue();
            }
        }
    }

    [Test]
    public void SwingsAndShotsReachOnlyWhatTheyShould()
    {
        Rect2 car = StreetHazardRules.CarBox(new Vector2(500f, 275f), 100, 18);
        StreetHazardRules.SwingHits(car, new Vector2(420f, 280f), true, 30f).ShouldBeTrue();
        StreetHazardRules.SwingHits(car, new Vector2(420f, 280f), false, 30f).ShouldBeFalse();
        StreetHazardRules.SwingHits(car, new Vector2(420f, 320f), true, 30f).ShouldBeFalse("across the road");

        StreetHazardRules.ShotMeets(new Vector2(200f, 270f), true, 300f, car).ShouldBe(250f);
        StreetHazardRules.ShotMeets(new Vector2(200f, 270f), true, 200f, car).ShouldBeNull("out of range");
        StreetHazardRules.ShotMeets(new Vector2(200f, 270f), false, 300f, car).ShouldBeNull("behind");
        StreetHazardRules.ShotMeets(new Vector2(200f, 320f), true, 300f, car).ShouldBeNull("another lane");

        StreetHazardRules.Sparks(RangedRules.Of("pistol")!).ShouldBeTrue();
        StreetHazardRules.Sparks(RangedRules.Of("crossbow")!).ShouldBeFalse();
    }

    [Test]
    public void OnlyAHeadOnRunBumpsACar()
    {
        Rect2 car = StreetHazardRules.CarBox(new Vector2(500f, 275f), 100, 18);
        StreetHazardRules.Bumps(car, new Vector2(430f, 266f), new Vector2(441f, 266f)).ShouldBeTrue("into its end");
        StreetHazardRules.Bumps(car, new Vector2(500f, 292f), new Vector2(500f, 282f)).ShouldBeTrue("up into its side");
        StreetHazardRules.Bumps(car, new Vector2(441f, 280f), new Vector2(455f, 280f)).ShouldBeFalse("along beside it");
        StreetHazardRules.Bumps(car, new Vector2(441f, 266f), new Vector2(430f, 266f)).ShouldBeFalse("away from it");
    }

    [Test]
    public void EveryWayOutOfALeakEndsClearOfItShortestFirst()
    {
        Vector2 center = new(500f, 300f);
        float radius = 40f;
        foreach (Vector2 offset in new[] { Vector2.Zero, new Vector2(25f, 4f), new Vector2(-38f, 0f), new Vector2(0f, -11f) })
        {
            Vector2 from = center + offset;
            Vector2[] ways = StreetHazardRules.WaysOut(center, radius, from, 10f);
            ways.Length.ShouldBe(4);
            ways.ShouldAllBe(w => !StreetHazardRules.InSpill(center, radius, w, 5f));
            ways.Select(w => w.DistanceTo(from)).ShouldBeInOrder();
        }
    }

    [Test]
    public void ACrouchedStepOnGlassIsSilentAndARunCarriesFarthest()
    {
        StreetHazardRules.StepNoise(true, false).ShouldBe(0f);
        StreetHazardRules.StepNoise(false, true).ShouldBeGreaterThan(StreetHazardRules.StepNoise(false, false));
        StreetHazardRules.OnGlass(new Vector2(100f, 280f), 30f, new Vector2(125f, 284f)).ShouldBeTrue();
        StreetHazardRules.OnGlass(new Vector2(100f, 280f), 30f, new Vector2(100f, 295f)).ShouldBeFalse("walked around");
        StreetHazardRules.InSpill(new Vector2(100f, 280f), 50f, new Vector2(140f, 280f)).ShouldBeTrue();
        StreetHazardRules.InSpill(new Vector2(100f, 280f), 50f, new Vector2(140f, 292f)).ShouldBeFalse();
    }

    [Test]
    public void AnAlarmRunsFlatAndAFireBurnsOutForGood()
    {
        StreetHazardState state = new();
        state.Armed(7).ShouldBeTrue();
        state.Ring(7, 3f);
        state.Armed(7).ShouldBeFalse();
        state.Advance(4f);
        state.Spent(7).ShouldBeTrue();
        state.Ringing.ShouldBeEmpty();

        state.Burn(2, 5f);
        state.Wet(2).ShouldBeFalse();
        state.Burning.ShouldContainKey(2);
        state.Advance(6f);
        state.Burning.ShouldBeEmpty();
        state.Wet(2).ShouldBeFalse();
    }

    [Test]
    public void ASaveKeepsWhatWasUsedUpAndAJoinerHearsWhatIsGoingOn()
    {
        StreetHazardState state = new();
        state.Ring(1, 9f);
        state.Burn(2, 4f);
        state.Drain(3);

        string json = JsonSerializer.Serialize(new SaveData { StreetHazards = state.ToSave() });
        StreetHazardState loaded = new();
        loaded.Load(JsonSerializer.Deserialize<SaveData>(json)!.StreetHazards);
        (loaded.Spent(1), loaded.Wet(2), loaded.Drained(3)).ShouldBe((true, false, true));
        (loaded.Ringing.Count, loaded.Burning.Count).ShouldBe((0, 0));

        StreetHazardState joined = new();
        joined.Load(JsonSerializer.Deserialize<StreetHazardData>(JsonSerializer.Serialize(state.ToSync()))!);
        joined.Ringing[1].ShouldBe(9f);
        joined.Burning[2].ShouldBe(4f);
        joined.Spent(1).ShouldBeFalse();

        JsonSerializer.Deserialize<SaveData>("{}")!.StreetHazards.Spent.ShouldBeEmpty();
    }

    [Test]
    public void EachHazardHasAHintOnceItWasSeen()
    {
        HintContext blind = new(0, false, false, new Dictionary<PlayStat, int>());
        foreach ((string id, HintContext seen) in new[] { ("livecar", blind with { SawLiveCar = true }), ("fuel", blind with { SawFuelSpill = true }), ("glass", blind with { SawGlass = true }) })
        {
            Hint hint = HintPlan.Find(id)!;
            hint.When(blind).ShouldBeFalse(id);
            hint.When(seen).ShouldBeTrue(id);
        }
    }

    [Test]
    public void TheArtFitsItsCanvasAndTheLampsSitOnTheCar()
    {
        HazardArt.PaintSpill(54, 3, false).Spilled.ShouldBe(0);
        HazardArt.PaintSpill(40, 1, true).Spilled.ShouldBe(0);
        HazardArt.PaintGlass(35, 5).Spilled.ShouldBe(0);
        HazardArt.PaintCan(false, false).Spilled.ShouldBe(0);
        HazardArt.PaintCan(true, true).Spilled.ShouldBe(0);

        CityMap city = TestCities.Get(4);
        foreach (LiveCar car in StreetHazardPlanner.Plan(city).Cars.Take(6))
        {
            Image image = ArtLibrary.StreetPropIn(car.Prop.Id, car.Prop.Seed, city.Zones[car.Zone].District).GetImage();
            (Vector2 dash, Vector2 rear, Vector2 front) = LiveCarNode.Spots(image, car.Prop.Flip);
            foreach (Vector2 at in new[] { dash, rear, front })
            {
                Math.Abs(at.X).ShouldBeLessThanOrEqualTo(image.GetWidth() / 2f);
                at.Y.ShouldBeInRange(-image.GetHeight(), 0f);
            }
        }
    }
}
