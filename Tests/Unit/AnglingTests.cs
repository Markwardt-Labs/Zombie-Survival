namespace Markwardt.ZombieSurvival;

public sealed class AnglingTests : TestClass
{
    private static readonly float step = 1f / 30f;

    public AnglingTests(Node testScene)
        : base(testScene)
    {
    }

    [Test]
    public void ReelingWhileItRestsLandsEveryKindOfAnySize()
    {
        foreach (CatchLook look in Enum.GetValues<CatchLook>())
        {
            foreach (float size in new[] { 0f, 0.5f, 1f })
            {
                for (int seed = 1; seed <= 8; seed++)
                {
                    Play(look, size, seed, fight => !fight.Running).ShouldBe(FightOutcome.Landed, $"{look} {size} {seed}");
                }
            }
        }
    }

    [Test]
    public void ReelingAgainstARunBreaksTheLineAndSlackLetsTheHookFall()
    {
        for (int seed = 1; seed <= 8; seed++)
        {
            Play(CatchLook.Pike, 1f, seed, _ => true).ShouldBe(FightOutcome.Snapped, $"pike {seed}");
            Play(CatchLook.Catfish, 0.8f, seed, _ => true).ShouldBe(FightOutcome.Snapped, $"catfish {seed}");
            Play(CatchLook.Perch, 0.2f, seed, _ => false).ShouldBe(FightOutcome.Slipped, $"perch {seed}");
        }

        // Nothing at the end of the line pulls, so it can only be dragged in.
        Play(CatchLook.Boot, 0f, 1, _ => true).ShouldBe(FightOutcome.Landed);
        Play(CatchLook.Crayfish, 1f, 1, _ => true).ShouldBe(FightOutcome.Landed);
    }

    [Test]
    public void GroundbaitDrawsItsOwnKindAndABigFishWeighsAndFeedsMore()
    {
        int plain = 0;
        int baited = 0;
        for (int i = 0; i < 600; i++)
        {
            plain += ForageRules.RollCatch(SeededRandom.From(3, 8400, i), District.Waterfront, 0).Look == CatchLook.Carp ? 1 : 0;
            baited += ForageRules.RollCatch(SeededRandom.From(3, 8400, i), District.Waterfront, 0, bait: "sweetcorn").Look == CatchLook.Carp ? 1 : 0;
        }

        baited.ShouldBeGreaterThan(plain + 120);
        AnglingRules.Grams(CatchLook.Carp, 1f).ShouldBe(AnglingRules.GramsOf(CatchLook.Carp).Max);
        FishCatch carp = new() { Name = "a carp", Item = "fish", Count = 2, IsFish = true, Look = CatchLook.Carp };
        AnglingRules.Portions(carp, 0.9f).ShouldBe(3);
        AnglingRules.Portions(carp, 0.1f).ShouldBe(2);
        AnglingRules.Weight(340).ShouldBe("340 g");
        AnglingRules.Weight(2400).ShouldBe("2.4 kg");
        foreach (string bait in AnglingRules.Baits)
        {
            ItemCatalog.Get(bait).ShouldNotBeNull();
        }
    }

    [Test]
    public void TheHeaviestOfEachKindAndTheGroundbaitSurviveSaving()
    {
        ForageState state = new();
        state.Record(CatchLook.Pike, 4000, "Ana").ShouldBeTrue();
        state.Record(CatchLook.Pike, 2000, "Bo").ShouldBeFalse();
        state.Record(CatchLook.Boot, 0, "Bo").ShouldBeFalse();
        state.ThrowChum(7, "berries", 100.0).ShouldBeTrue();
        state.ThrowChum(7, "sweetcorn", 110.0).ShouldBeFalse();
        state.ThrowChum(8, "scrap", 110.0).ShouldBeFalse();

        ForageState loaded = new();
        loaded.Load(JsonSerializer.Deserialize<ForageData>(JsonSerializer.Serialize(state.ToData()))!);
        loaded.Records.Keys.ShouldBe([CatchLook.Pike]);
        loaded.Records[CatchLook.Pike].Grams.ShouldBe(4000);
        loaded.Records[CatchLook.Pike].Angler.ShouldBe("Ana");
        loaded.Records[CatchLook.Pike].Count.ShouldBe(2);
        loaded.Chum(7, 120.0).ShouldBe("berries");
        loaded.Chum(7, 100.0 + AnglingRules.ChumSeconds).ShouldBe(string.Empty);

        // A save from before angling has neither.
        loaded.Load(JsonSerializer.Deserialize<ForageData>("{\"Fish\":3}")!);
        loaded.Records.ShouldBeEmpty();
        loaded.Chum(7, 120.0).ShouldBe(string.Empty);
    }

    [Test]
    public void BurstMainsLeaveAPoolInSeveralDistrictsAfterEveryOlderSite()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap city = TestCities.Get(seed);
            List<ForageSite> sites = ForagePlan.Plan(city, seed);
            List<ForageSite> floods = sites.Where(s => s.Flooded).ToList();
            floods.Count.ShouldBeGreaterThanOrEqualTo(3, $"{seed}");
            floods.ShouldContain(s => s.District == District.Suburbs, $"{seed}");
            floods.Select(s => s.District).ShouldBeUnique($"{seed}");
            floods.ShouldAllBe(s => s.Kind == ForageKind.Pond && s.District != District.Waterfront);
            floods.Min(s => s.Id).ShouldBeGreaterThan(sites.Where(s => !s.Flooded).Max(s => s.Id));
            foreach (ForageSite pool in floods)
            {
                sites.Where(s => s.Zone == pool.Zone && s.Id != pool.Id && Math.Abs(s.Position.Y - pool.Position.Y) < 14f)
                    .ShouldAllBe(s => Math.Abs(s.Position.X - pool.Position.X) >= s.HalfWidth + pool.HalfWidth - 2f);
                ForagePlan.Hidden(ForagePlan.Fronts(city.Zones[pool.Zone], city.PlannedEncounters.Where(p => p.Zone == pool.Zone)), ForageKind.Pond, pool.Position).ShouldBeFalse();
            }
        }
    }

    [Test]
    public void ABurstMainPoolLiesInViewAndACatchLandsBesideWhatStandsInFront()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap city = TestCities.Get(seed);
            List<ForageSite> pools = ForagePlan.Plan(city, seed).Where(s => s.Flooded).ToList();

            // Nothing but a sliver of a few pixels is drawn over the water of any of them.
            foreach (ForageSite pool in pools)
            {
                ZoneInfo zone = city.Zones[pool.Zone];
                List<(Vector2 Foot, float Width, float Height)> standing = [.. ForagePlan.Fronts(zone, city.PlannedEncounters.Where(e => e.Zone == pool.Zone)).Where(f => f.Height > 12f && !zone.StreetProps.Any(s => s.Position == f.Foot && StreetPropCatalog.IsDecal(s.Id)))];
                ForagePlan.CoverOf(standing, pool.Position).ShouldBeLessThanOrEqualTo(60f, $"seed {seed} pool {pool.Id}");
            }
        }

        ForageSite pond = new() { Id = 1, Zone = 0, Kind = ForageKind.Pond, Position = new Vector2(500f, 280f), District = District.Suburbs };
        ForageRules.LandingSpot(pond, 506f, []).ShouldBe(506f);
        ForageRules.LandingSpot(pond, 530f, [(new Vector2(530f, 300f), 30f, 30f)]).ShouldNotBe(530f);
        ForageRules.LandingSpot(pond, 530f, [(new Vector2(530f, 270f), 30f, 30f)]).ShouldBe(530f);
        ForageRules.LandingSpot(pond, 500f, [(new Vector2(500f, 300f), 200f, 30f)]).ShouldBeNull();
        ForageRules.InWater(pond, new Vector2(520f, 272f)).ShouldBeTrue();
        ForageRules.InWater(pond, new Vector2(520f, 296f)).ShouldBeFalse();
    }

    [Test]
    public void AFishNeverReeledWhileItRestsShakesTheHookOutThoughItRuns()
    {
        for (int seed = 1; seed <= 8; seed++)
        {
            FishFight fight = new(CatchLook.Carp, 0.2f, seed, 0);
            for (int i = 0; i < 2000 && fight.Outcome == FightOutcome.Fighting; i++)
            {
                fight.Update(step, false);
            }

            fight.Outcome.ShouldBe(FightOutcome.Slipped);

            // The runs alone would not have taken the line out yet: the slack of the rests did it.
            fight.Line.ShouldBeLessThan(FishFight.MaxLine);
        }
    }

    [Test]
    public void TheCatchBoardFindsClearWallInTheManorAndIsRepaintedByARecord()
    {
        CityMap city = TestCities.Get(15);
        List<ZoneInfo> rooms = city.Buildings[city.Manor.BuildingId].Rooms.Select(id => city.Zones[id]).ToList();
        ZoneInfo room = rooms.First(r => CatchWall.Find(r, [], null, null) != null);
        Vector2 at = CatchWall.Find(room, [], null, null)!.Value;
        at.Y.ShouldBe(CatchWall.Bottom);
        RoomFittings.Taken(room, WallDecorRules.Offsets(room), [], true).ShouldAllBe(t => !t.Intersects(CatchWall.Rect(at)));
        if (CatchWall.Find(room, [], at.X, null) is { } other && other.Y == at.Y)
        {
            Math.Abs(other.X - at.X).ShouldBeGreaterThanOrEqualTo((ForageArt.BoardWidth / 2f) + 34f);
        }

        // A furnished building has no bare stretch of wall, and the board still hangs: nearly every possible base shows it.
        List<BuildingInfo> homes = city.Buildings.Where(b => !b.IsManor && b.Rooms.Count > 0).Take(40).ToList();
        homes.Count(b => b.Rooms.Any(id => CatchWall.Find(city.Zones[id], [], null, null) != null)).ShouldBe(homes.Count);
        foreach (ZoneInfo furnished in homes.Take(10).SelectMany(b => b.Rooms).Select(id => city.Zones[id]))
        {
            if (CatchWall.Find(furnished, [], null, null) is { } hung)
            {
                furnished.Windows.Where(w => w.Side == GateSide.North).ShouldAllBe(w => !CatchWall.Rect(hung).Intersects(new Rect2(w.Position - (w.Width / 2f), ZoneInfo.FloorTop - w.Sill - w.Height, w.Width, w.Height)));
            }
        }

        ForageState state = new();
        state.Record(CatchLook.Trout, 300, "Ana");
        Texture2D small = ForageArt.CatchBoard(state.Records);
        small.GetWidth().ShouldBe(ForageArt.BoardWidth);
        state.Record(CatchLook.Trout, 3500, "Ana");
        ForageArt.CatchBoard(state.Records).ShouldNotBeSameAs(small);
        ForageArt.MountedLength(CatchLook.Trout, 3500).ShouldBeGreaterThan(ForageArt.MountedLength(CatchLook.Trout, 300));
        ForageArt.Flood(1).GetWidth().ShouldBe(ForageArt.PondWidth);
    }

    private static FightOutcome Play(CatchLook look, float size, int seed, Func<FishFight, bool> reel)
    {
        FishFight fight = new(look, size, seed, 0);
        for (int i = 0; i < 3000 && fight.Outcome == FightOutcome.Fighting; i++)
        {
            fight.Update(step, reel(fight));
        }

        return fight.Outcome;
    }
}
