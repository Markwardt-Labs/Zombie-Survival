namespace Markwardt.ZombieSurvival;

/// <summary>The lairs of the big dead: the pen, cage and nest props and their guards, the gnawers buried beside rubble, and the tether that keeps a guard at its lair.</summary>
public class LairTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    [Test]
    public void EveryLairPropHasAPainterARuleAndADistrictGuard()
    {
        foreach (string id in LairPlan.PropIds)
        {
            StreetPropCatalog.TryGet(id, out StreetPropDef? def).ShouldBeTrue(id);
            StreetPropContext.Has(id).ShouldBeTrue(id);
            StreetArt.HasPainter(id).ShouldBeTrue(id);
            PixelCanvas canvas = StreetArt.Prop(id, 1);
            canvas.Width.ShouldBe(def!.Width, id);
            canvas.Height.ShouldBe(def.Height, id);
            LairPlan.Districts(id).ShouldNotBeEmpty(id);
            foreach (District district in LairPlan.Districts(id))
            {
                StreetPropContext.Allows(id, district).ShouldBeTrue($"{id} in {district}");
                LairPlan.GuardOf(id, district).ShouldNotBeNull($"{id} in {district}");
            }
        }

        LairPlan.GuardOf("lair_pen", District.Military).ShouldBe(ZombieKind.Juggernaut);
        LairPlan.GuardOf("lair_nest", District.Industrial).ShouldBe(ZombieKind.HiveMother);
        LairPlan.GuardOf("lair_pen", District.Suburbs).ShouldBeNull();
    }

    [Test]
    public void LairsStandInTheirDistrictsAndTheSitesRepeatAndCanBeStoodOn()
    {
        int lairs = 0;
        int gnawers = 0;
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo street in map.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                foreach (StreetProp prop in street.StreetProps.Where(p => LairPlan.IsLair(p.Id)))
                {
                    LairPlan.Districts(prop.Id).ShouldContain(street.District, $"{prop.Id} in {street.District}");
                    lairs++;
                }

                IReadOnlyList<LairSite> sites = LairPlan.Sites(street, map.Rubble, seed);
                LairPlan.Sites(street, map.Rubble, seed).Select(s => (s.Kind, s.Spot)).ShouldBe(sites.Select(s => (s.Kind, s.Spot)));
                sites.Count(s => s.Kind == ZombieKind.Gnawer).ShouldBeLessThanOrEqualTo(2);
                foreach (LairSite site in sites)
                {
                    street.CanStandBody(site.Spot).ShouldBeTrue($"{site.Prop} {site.Kind} in street {street.Id}");
                    if (site.Kind == ZombieKind.Gnawer)
                    {
                        LairPlan.BuriesGnawers(street.District).ShouldBeTrue();
                        gnawers++;
                    }
                }
            }
        }

        lairs.ShouldBeGreaterThan(0);
        gnawers.ShouldBeGreaterThan(0);
    }

    [Test]
    public void ASiteIsOpenOnlyOnceItsKindHasUnlockedAndOnlyNearAPlayer()
    {
        LairSite juggernaut = new(1, 0, new Vector2(1000f, 300f), ZombieKind.Juggernaut, "lair_pen");
        LairPlan.Open(juggernaut, 4).ShouldBeFalse();
        LairPlan.Open(juggernaut, 5).ShouldBeTrue();
        LairPlan.InRange(juggernaut, new Vector2(1000f + LairPlan.WakeRange - 5f, 300f)).ShouldBeTrue();
        LairPlan.InRange(juggernaut, new Vector2(1000f + LairPlan.WakeRange + 5f, 300f)).ShouldBeFalse();
        LairPlan.Open(new LairSite(1, 1, Vector2.Zero, ZombieKind.Gnawer, "rubble"), 4).ShouldBeTrue();
        LairPlan.Open(new LairSite(1, 1, Vector2.Zero, ZombieKind.Gnawer, "rubble"), 3).ShouldBeFalse();
    }

    [Test]
    public void AGuardWanderingPastItsLeashIsPulledBackToTheLair()
    {
        Vector2 home = new(500f, 300f);
        Vector2 away = new(1f, 0f);
        LairPlan.Pull(home + new Vector2(LairPlan.Leash - 5f, 0f), home, away).ShouldBe(away);
        LairPlan.Pull(home + new Vector2(LairPlan.Leash + 20f, 0f), home, away).X.ShouldBeLessThan(0f);
    }

    [Test]
    public void ACoverHidesABodyOnlyWhenItIsTallInFrontAndOverlapsEnough()
    {
        Vector2 pen = new(500f, 300f);
        LairPlan.Covers(new Vector2(500f, 330f), 100f, 60f, pen, 120f, 56f).ShouldBeTrue();
        LairPlan.Covers(new Vector2(500f, 270f), 100f, 60f, pen, 120f, 56f).ShouldBeFalse("behind the pen");
        LairPlan.Covers(new Vector2(500f, 330f), 100f, 10f, pen, 120f, 56f).ShouldBeFalse("flat on the ground");
        LairPlan.Covers(new Vector2(500f, 400f), 100f, 60f, pen, 120f, 56f).ShouldBeFalse("too far in front to reach it");
        LairPlan.Covers(new Vector2(700f, 330f), 100f, 60f, pen, 120f, 56f).ShouldBeFalse("beside it");
        LairPlan.Covers(new Vector2(500f, 330f), 10f, 90f, pen, 120f, 56f).ShouldBeFalse("a thin pole");
    }

    [Test]
    public void NoLairOrGuardInTheSharedCitiesStandsBehindATallPropOrVehicle()
    {
        int checkedLairs = 0;
        foreach (int seed in seeds)
        {
            foreach (ZoneInfo street in TestCities.Get(seed).Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                foreach (StreetProp lair in street.StreetProps.Where(p => LairPlan.IsLair(p.Id)))
                {
                    checkedLairs++;
                    Vector2 spot = LairPlan.GuardSpot(lair);
                    StreetPropDef def = StreetPropCatalog.Get(lair.Id);
                    foreach (StreetProp other in street.StreetProps.Where(p => !ReferenceEquals(p, lair)))
                    {
                        StreetPropDef cover = StreetPropCatalog.Get(other.Id);
                        LairPlan.Covers(other.Position, cover.Width, cover.Height, lair.Position, def.Width, def.Height).ShouldBeFalse($"{other.Id} hides {lair.Id} in street {street.Id} (seed {seed})");
                        LairPlan.Covers(other.Position, cover.Width, cover.Height, spot, 44f, 84f).ShouldBeFalse($"{other.Id} hides the guard of {lair.Id} in street {street.Id} (seed {seed})");
                    }
                }
            }
        }

        checkedLairs.ShouldBeGreaterThan(0);
    }
}
