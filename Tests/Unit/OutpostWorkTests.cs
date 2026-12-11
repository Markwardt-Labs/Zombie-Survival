namespace Markwardt.ZombieSurvival;

public sealed class OutpostWorkTests : TestClass
{
    private static readonly int[] seeds = [4, 15, 12345];

    public OutpostWorkTests(Node testScene)
        : base(testScene)
    {
    }

    [Test]
    public void ACisternFillsFasterInRainAndWithAKeeperAndStopsWhenFull()
    {
        OutpostWorkState dry = Built(OutpostWorkKind.Cistern);
        OutpostWorkState wet = Built(OutpostWorkKind.Cistern);
        OutpostWorkState tended = Built(OutpostWorkKind.Cistern);
        Pass(dry, OutpostWorkRules.DripSeconds + 1f);
        Pass(wet, OutpostWorkRules.DripSeconds + 1f, rain: true);
        Pass(tended, OutpostWorkRules.DripSeconds + 1f, kept: true);
        dry.At(7)!.Stock.ShouldBe(1);
        wet.At(7)!.Stock.ShouldBe(4);
        tended.At(7)!.Stock.ShouldBe(1);
        tended.At(7)!.Progress.ShouldBeGreaterThan(dry.At(7)!.Progress);
        Pass(dry, OutpostWorkRules.DripSeconds * 50f);
        dry.At(7)!.Stock.ShouldBe(OutpostWorkRules.CisternHolds);
        dry.Empty(7).ShouldBe(OutpostWorkRules.CisternHolds);
        dry.Empty(7).ShouldBe(0);
        OutpostWorkRules.Take(new SeededRandom(1), OutpostWorkKind.Cistern, 3).ShouldBe([("cleanwater", 3)]);
    }

    [Test]
    public void ABenchHandsOverOneThingForEachFind()
    {
        for (int seed = 1; seed < 20; seed++)
        {
            List<(string Id, int Count)> loot = OutpostWorkRules.Take(new SeededRandom(seed), OutpostWorkKind.Bench, OutpostWorkRules.BenchHolds);
            loot.Sum(l => l.Count).ShouldBe(OutpostWorkRules.BenchHolds);
            loot.ShouldAllBe(l => ItemCatalog.Get(l.Id).Kind == ItemKind.Material);
        }
    }

    [Test]
    public void AWatchFireBurnsDownAndTakesNoMoreWhenStokedHigh()
    {
        OutpostWorkState state = Built(OutpostWorkKind.WatchFire);
        state.At(7)!.Lit.ShouldBeFalse();
        int planks = 0;
        while (state.Feed(7))
        {
            planks++;
        }

        planks.ShouldBe(3);
        state.At(7)!.Lit.ShouldBeTrue();
        Pass(state, OutpostWorkRules.FireHolds + 1f);
        state.At(7)!.Lit.ShouldBeFalse();
        Built(OutpostWorkKind.Cot).Feed(7).ShouldBeFalse();
    }

    [Test]
    public void ALostOutpostIsStrippedAndAGivenUpOneLosesItsWork()
    {
        OutpostWorkState state = Built(OutpostWorkKind.Bench);
        Pass(state, OutpostWorkRules.SortSeconds * 2f);
        state.Tick(1f, false, _ => false, _ => true, _ => false).ShouldBeTrue();
        state.At(7)!.Stock.ShouldBe(0);
        state.Build(7, OutpostWorkKind.Cot).ShouldBeFalse();
        state.Tick(1f, false, _ => false, _ => false, _ => false).ShouldBeTrue();
        state.At(7).ShouldBeNull();
    }

    [Test]
    public void WorksSurviveSavingAndOldSavesHaveNone()
    {
        OutpostWorkState state = Built(OutpostWorkKind.WatchFire);
        state.Feed(7);
        state.Build(CampaignState.NodeBase + 1, OutpostWorkKind.Cistern);
        SaveData save = JsonSerializer.Deserialize<SaveData>(JsonSerializer.Serialize(new SaveData { OutpostWorks = state.ToData() }))!;
        OutpostWorkState loaded = new();
        loaded.Load(save.OutpostWorks);
        loaded.Works.Select(w => (w.Outpost, w.Kind, w.Fuel)).ShouldBe(state.Works.Select(w => (w.Outpost, w.Kind, w.Fuel)));
        loaded.Load(JsonSerializer.Deserialize<SaveData>("{}")!.OutpostWorks);
        loaded.Works.ShouldBeEmpty();
        OutpostWorkRules.RespawnOutpost(OutpostWorkRules.RespawnMarker(CampaignState.NodeBase)).ShouldBe(CampaignState.NodeBase);
        OutpostWorkRules.RespawnOutpost(BedrollRules.RespawnMarker).ShouldBe(-1);
    }

    [Test]
    public void EveryOutpostHasASpotOnItsOwnFrontClearOfDoorsAndTheKeeper()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            List<string> wrong = [];
            int sought = 0;
            foreach (int id in city.Buildings.Where(b => !b.IsManor && b.Id % 3 == 0).Select(b => b.Id).Concat(city.Nodes.Select(n => n.Id)))
            {
                sought++;
                if (OutpostWorkSite.Of(city, id) is not var (zoneId, foot))
                {
                    wrong.Add($"{id} has none");
                    continue;
                }

                ZoneInfo zone = city.Zones[zoneId];
                MarkerGround ground = MarkerGround.Of(city, id)!;
                if (!zone.Floor.Grow(1f).HasPoint(foot) || zone.Gates.Any(g => zone.NearGate(g, foot)) || (Math.Abs(foot.X - ground.KeeperSpot.X) < 28f && Math.Abs(foot.Y - ground.KeeperSpot.Y) < 20f))
                {
                    wrong.Add($"{id} at {foot}");
                }
            }

            wrong.ShouldBeEmpty($"seed {seed} of {sought}");
        }

        OutpostWorkSite.Of(TestCities.Get(4), TestCities.Get(4).Buildings.First(b => b.IsManor).Id).ShouldBeNull();
    }

    [Test]
    public void EveryPictureStaysOnItsGroundAndShowsWhatItHolds()
    {
        foreach (OutpostWorkKind? kind in OutpostWorkRules.Kinds.Select(k => (OutpostWorkKind?)k).Prepend(null))
        {
            PixelCanvas canvas = OutpostWorkArt.Paint(kind, 3);
            canvas.Spilled.ShouldBe(0, $"{kind}");
            for (int y = canvas.Height - 6; y < canvas.Height; y++)
            {
                for (int x = 0; x < canvas.Width; x++)
                {
                    if (canvas.Get(x, y).A > 0.5f)
                    {
                        // The blocker is as wide as the work, centred on its foot.
                        Math.Abs(x + 0.5f - OutpostWorkArt.Middle).ShouldBeLessThanOrEqualTo((OutpostWorkSite.Width / 2f) + 1f, $"{kind} at {x},{y}");
                    }
                }
            }
        }

        foreach ((OutpostWorkKind kind, int most) in new[] { (OutpostWorkKind.Cistern, 6), (OutpostWorkKind.Bench, 8), (OutpostWorkKind.WatchFire, 3) })
        {
            List<byte[]> looks = Enumerable.Range(0, most + 1).Select(level => OutpostWorkArt.Paint(kind, level).Image.GetData()).ToList();
            for (int i = 1; i < looks.Count; i++)
            {
                looks[i].SequenceEqual(looks[i - 1]).ShouldBeFalse($"{kind} {i}");
            }
        }
    }

    private static OutpostWorkState Built(OutpostWorkKind kind)
    {
        OutpostWorkState state = new();
        state.Build(7, kind).ShouldBeTrue();
        return state;
    }

    private static void Pass(OutpostWorkState state, float seconds, bool rain = false, bool kept = false)
        => state.Tick(seconds, rain, _ => true, _ => false, _ => kept);
}
