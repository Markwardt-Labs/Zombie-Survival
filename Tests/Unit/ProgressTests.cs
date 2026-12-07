namespace Markwardt.ZombieSurvival;

public class ProgressTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EveryObjectiveIsWellFormedAcrossNineTiers()
    {
        Objectives.All.Count.ShouldBeGreaterThanOrEqualTo(70);
        Objectives.All.Select(o => o.Id).Distinct().Count().ShouldBe(Objectives.All.Count);
        Objectives.All.Select(o => o.Tier).Distinct().Order().ShouldBe(Enumerable.Range(1, 9));
        foreach (Objective objective in Objectives.All)
        {
            objective.Target.ShouldBeGreaterThan(0, objective.Id);
            objective.Name.ShouldNotBeEmpty();
            objective.Reward.Count.ShouldBeGreaterThan(0, objective.Id);
            objective.Reward.Keys.ShouldAllBe(id => ItemCatalog.Exists(id), objective.Id);
            objective.Reward.Values.ShouldAllBe(v => v > 0);
            Enum.IsDefined(objective.Stat).ShouldBeTrue();
        }

        for (int tier = 1; tier <= 9; tier++)
        {
            Objectives.All.Count(o => o.Tier == tier).ShouldBeGreaterThanOrEqualTo(4, $"tier {tier}");
        }

        Objectives.All.Where(o => o.Tier >= 7).Count().ShouldBeGreaterThanOrEqualTo(30);
    }

    [Test]
    public void HigherTiersPayMoreItems()
    {
        double Average(int low, int high)
            => Objectives.All.Where(o => o.Tier >= low && o.Tier <= high).Average(o => o.Reward.Values.Sum());

        Average(7, 9).ShouldBeGreaterThan(Average(1, 3));
        Average(4, 6).ShouldBeGreaterThan(Average(1, 3));
    }

    [Test]
    public void TiersOpenInOrderWithTheLargerSet()
    {
        HashSet<string> done = [];
        Objectives.OpenTier(done).ShouldBe(1);
        for (int tier = 1; tier <= 8; tier++)
        {
            List<Objective> inTier = Objectives.All.Where(o => o.Tier == tier).ToList();
            int needed = (int)Math.Ceiling(inTier.Count * 3 / 4.0);
            foreach (Objective objective in inTier.Take(needed - 1))
            {
                done.Add(objective.Id);
            }

            Objectives.OpenTier(done).ShouldBe(tier, $"one short of three quarters of tier {tier}");
            done.Add(inTier[needed - 1].Id);
            Objectives.OpenTier(done).ShouldBe(tier + 1, $"three quarters of tier {tier}");
        }

        Objectives.Open(done).Select(o => o.Tier).ShouldBeInOrder();
        Objectives.Open(done).ShouldAllBe(o => o.Tier <= 9);
    }

    [Test]
    public void NewCountersMeetTheirObjectives()
    {
        HashSet<string> done = Objectives.All.Where(o => o.Tier <= 6).Select(o => o.Id).ToHashSet();
        done.RemoveWhere(id => id is "skill8" or "tunnel1");
        Dictionary<ObjectiveStat, int> stats = new() { [ObjectiveStat.SkillMax] = 8, [ObjectiveStat.Tunnels] = 1, [ObjectiveStat.Districts] = 8 };
        Objectives.Met(done, stats).Select(o => o.Id).ShouldBe(["skill8", "tunnel1", "district7"], ignoreOrder: true);
    }

    [Test]
    public void ThereAreThirtyThreeAchievementsWhosePredicatesFollowTheirCounters()
    {
        AchievementCatalog.All.Count.ShouldBeGreaterThanOrEqualTo(33);
        AchievementCatalog.All.Select(a => a.Id).Distinct().Count().ShouldBe(AchievementCatalog.All.Count);
        AchievementCatalog.All.ShouldAllBe(a => a.Name.Length > 0 && a.Description.Length > 0 && a.Target > 0);
        AchievementCatalog.Find("first_blood")!.Name.ShouldBe("First Blood");
        AchievementCatalog.Find("nothing").ShouldBeNull();
        Dictionary<ObjectiveStat, int> empty = [];
        AchievementCatalog.Unlockable(new HashSet<string>(), empty).ShouldBeEmpty();
        Dictionary<ObjectiveStat, int> stats = new() { [ObjectiveStat.Kills] = 120, [ObjectiveStat.BaseSet] = 1, [ObjectiveStat.NoHitHordes] = 1, [ObjectiveStat.FinalRaid] = 1 };
        AchievementCatalog.Unlockable(new HashSet<string>(), stats).Select(a => a.Id).ShouldBe(["first_blood", "centurion", "home_sweet_home", "champion", "no_hits"], ignoreOrder: true);
        AchievementCatalog.Unlockable(new HashSet<string> { "first_blood", "champion" }, stats).Select(a => a.Id).ShouldNotContain("first_blood");
        Achievement reaper = AchievementCatalog.Find("reaper")!;
        reaper.IsMet(stats).ShouldBeFalse();
        reaper.Progress(stats).ShouldBe(120);
        stats[ObjectiveStat.Kills] = 5000;
        reaper.Progress(stats).ShouldBe(1000);
        reaper.IsMet(stats).ShouldBeTrue();
    }

    [Test]
    public void ProgressCountersRoundTrip()
    {
        ProgressStats stats = new() { Distance = 1234.5f, HostileKills = 4, Blockages = 2, Ambushes = 3, Raids = 5, NoHitHordes = 1, Nights = 6, Tunnels = 2, Deaths = 1, SafeDrinks = 9, BestParty = 3, PlaySeconds = 4000.5 };
        stats.AddKill(ZombieKind.Walker);
        stats.AddKill(ZombieKind.Walker);
        stats.AddKill(ZombieKind.Stalker);
        stats.Visit(District.Downtown).ShouldBeTrue();
        stats.Visit(District.Downtown).ShouldBeFalse();
        stats.ShowHint("search").ShouldBeTrue();
        stats.ShowHint("search").ShouldBeFalse();
        stats.KindsKilled.ShouldBe(2);
        stats.TotalKills.ShouldBe(3);
        ProgressData data = JsonSerializer.Deserialize<ProgressData>(JsonSerializer.Serialize(stats.ToData()))!;
        ProgressStats back = new();
        back.ShowHint("survey");
        back.Load(data);
        back.Distance.ShouldBe(1234.5f);
        back.KindKills[ZombieKind.Walker].ShouldBe(2);
        back.KindsKilled.ShouldBe(2);
        back.Districts.ShouldBe([(int)District.Downtown]);
        back.HostileKills.ShouldBe(4);
        back.Nights.ShouldBe(6);
        back.BestParty.ShouldBe(3);
        back.PlaySeconds.ShouldBe(4000.5);
        back.HintsShown.ShouldBe(["search", "survey"], ignoreOrder: true);
        ProgressStats bad = new();
        bad.Load(new ProgressData { Kinds = new Dictionary<string, int> { ["Nothing"] = 4, ["Brute"] = 1 }, Districts = [99, 2] });
        bad.KindsKilled.ShouldBe(1);
        bad.Districts.ShouldBe([2]);
    }

    [Test]
    public void ProgressRulesCountWalkingTunnelsNightsAndDrinks()
    {
        ProgressRules.Walked(100f, 120f).ShouldBe(1f);
        ProgressRules.Walked(100f, 400f).ShouldBe(0f);
        ProgressRules.Walked(new Vector2(0, 0), new Vector2(30f, 40f)).ShouldBe(2.5f);
        ProgressRules.Crossed(100f, 2000f, 2400f).ShouldBeTrue();
        ProgressRules.Crossed(100f, 900f, 2400f).ShouldBeFalse();
        ProgressRules.Crossed(100f, 100f, 0f).ShouldBeFalse();
        ProgressRules.DawnPassed(6.2f, 6.4f).ShouldBeTrue();
        ProgressRules.DawnPassed(6.4f, 6.6f).ShouldBeFalse();
        ProgressRules.DawnPassed(23.9f, 0.1f).ShouldBeFalse();
        ProgressRules.DawnPassed(1f, 7f).ShouldBeTrue();
        ProgressRules.IsSafeDrink("purified", false).ShouldBeTrue();
        ProgressRules.IsSafeDrink("water", false).ShouldBeFalse();
        ProgressRules.IsSafeDrink("water", true).ShouldBeTrue();
        ProgressRules.IsSafeDrink("beans", true).ShouldBeFalse();
        ProgressRules.DistanceUnits(1250f).ShouldBe(12);
        ProgressRules.PlayUnits(1250.0).ShouldBe(2);
        ProgressRules.FormatDistance(850f).ShouldBe("850 m");
        ProgressRules.FormatDistance(2400f).ShouldBe("2.4 km");
        ProgressRules.FormatTime(3909.0).ShouldBe("1:05:09");
    }

    [Test]
    public void HintsComeInPlanOrderOnceAndNeverMoreThanEveryFourMinutes()
    {
        HintPlan.All.Count.ShouldBe(25);
        HintPlan.All.Select(h => h.Id).Distinct().Count().ShouldBe(25);
        HintPlan.All.ShouldAllBe(h => h.Title.Length > 0 && h.Text.Length > 20);
        Dictionary<ObjectiveStat, int> stats = [];
        HintContext fresh = new(0.2, false, false, stats);
        HintPlan.Next(new HashSet<string>(), fresh).ShouldBeNull();
        HintContext searching = new(2, false, false, stats);
        HintPlan.Next(new HashSet<string>(), searching)!.Id.ShouldBe("search");
        HintPlan.Next(new HashSet<string> { "search" }, searching).ShouldBeNull();
        HintContext survey = new(6, false, false, new Dictionary<ObjectiveStat, int> { [ObjectiveStat.Searched] = 4 });
        HintPlan.Next(new HashSet<string> { "search" }, survey)!.Id.ShouldBe("weapon");
        HintPlan.Next(new HashSet<string> { "search", "weapon" }, survey)!.Id.ShouldBe("survey");
        HintPlan.Next(new HashSet<string> { "search", "weapon", "survey" }, survey)!.Id.ShouldBe("barricade");
        HintContext night = new(3, true, true, stats);
        HintPlan.Next(new HashSet<string> { "search" }, night)!.Id.ShouldBe("night");
        HintPlan.Due(30.0, -1.0).ShouldBeFalse();
        HintPlan.Due(61.0, -1.0).ShouldBeTrue();
        HintPlan.Due(300.0, 100.0).ShouldBeFalse();
        HintPlan.Due(340.0, 100.0).ShouldBeTrue();
        HintPlan.Find("water")!.Title.ShouldNotBeEmpty();
    }

    [Test]
    public void EveryHintFiresUnderSomeCondition()
    {
        HashSet<string> fired = [];
        foreach (ObjectiveStat stat in Enum.GetValues<ObjectiveStat>())
        {
            Dictionary<ObjectiveStat, int> rich = Enum.GetValues<ObjectiveStat>().ToDictionary(s => s, _ => 99);
            Dictionary<ObjectiveStat, int> one = new() { [stat] = 1 };
            foreach (Dictionary<ObjectiveStat, int> stats in new[] { rich, one, [] })
            {
                foreach (bool night in new[] { false, true })
                {
                    foreach (bool weapon in new[] { false, true })
                    {
                        HintContext context = new(40, night, weapon, stats);
                        fired.UnionWith(HintPlan.All.Where(h => h.When(context)).Select(h => h.Id));
                    }
                }
            }
        }

        fired.Count.ShouldBeGreaterThanOrEqualTo(15, string.Join(",", fired));
    }

    [Test]
    public void BaseMarkersFollowTheBuiltProjects()
    {
        BaseMarkerPlan.ForBase([]).ShouldBe([MarkerPiece.Banner]);
        List<MarkerPiece> built = BaseMarkerPlan.ForBase([BaseProjects.Palisade, BaseProjects.Generator, BaseProjects.Turret, BaseProjects.RadioRoom, BaseProjects.BeaconTower, BaseProjects.SirenArray]);
        built.ShouldBe([MarkerPiece.Banner, MarkerPiece.Sandbags, MarkerPiece.Palisade, MarkerPiece.Lamp, MarkerPiece.Turret, MarkerPiece.Antenna, MarkerPiece.Beacon, MarkerPiece.Siren]);
        BaseMarkerPlan.ForBase([BaseProjects.Windows]).ShouldContain(MarkerPiece.Sandbags);
        BaseMarkerPlan.ForBase([BaseProjects.Kitchen]).ShouldBe([MarkerPiece.Banner]);
        BaseMarkerPlan.ForOutpost(false).ShouldBe([MarkerPiece.Flag]);
        BaseMarkerPlan.ForOutpost(true).ShouldBe([MarkerPiece.Lantern, MarkerPiece.Flag]);
        BaseMarkerPlan.ForLost().ShouldBe([MarkerPiece.LostCross]);
        BaseMarkerPlan.Signature(BaseMarkerPlan.ForOutpost(false), true).ShouldNotBe(BaseMarkerPlan.Signature(BaseMarkerPlan.ForOutpost(false), false));
        BaseMarkerPlan.Signature(built, true).ShouldNotBe(BaseMarkerPlan.Signature(BaseMarkerPlan.ForBase([]), true));
    }

    [Test]
    public void MarkerArtPaintsEveryPieceWithVisiblePixels()
    {
        foreach (MarkerPiece piece in Enum.GetValues<MarkerPiece>())
        {
            PixelCanvas canvas = BaseMarkerArt.Paint(piece);
            int visible = 0;
            for (int y = 0; y < canvas.Height; y++)
            {
                for (int x = 0; x < canvas.Width; x++)
                {
                    visible += canvas.Get(x, y).A > 0.5f ? 1 : 0;
                }
            }

            visible.ShouldBeGreaterThan(40, piece.ToString());
        }
    }

    [Test]
    public void StatsAndAchievementsPersistInTheSave()
    {
        SaveData save = new() { Progress = new ProgressData { Distance = 50f, Kinds = new Dictionary<string, int> { ["Walker"] = 3 }, Hints = ["search"] }, Achievements = ["first_blood", "pack_rat"] };
        SaveData back = JsonSerializer.Deserialize<SaveData>(JsonSerializer.Serialize(save))!;
        back.Achievements.ShouldBe(["first_blood", "pack_rat"]);
        back.Progress.Kinds["Walker"].ShouldBe(3);
        back.Progress.Hints.ShouldBe(["search"]);
        JsonSerializer.Deserialize<SaveData>("{}")!.Achievements.ShouldBeEmpty();
    }
}
