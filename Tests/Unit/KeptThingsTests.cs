namespace Markwardt.ZombieSurvival;

/// <summary>The medal case, the remarks of the base, the things held up when found and the spill where a survivor died.</summary>
public class KeptThingsTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    [Test]
    public void TheMedalCaseHangsWhatWasEarned()
    {
        MedalRules.Hung(new HashSet<string>()).ShouldBeEmpty();
        MedalRules.Hung(new HashSet<string> { "first_blood", "pack_rat", "no such feat" }).ShouldBe(["first_blood", "pack_rat"]);
        HashSet<string> all = [.. AchievementCatalog.All.Select(a => a.Id)];
        MedalRules.Hung(all).Count.ShouldBe(MedalRules.Room);
        MedalRules.Cups(0).ShouldBe(0);
        MedalRules.Cups(all.Count).ShouldBe(MedalRules.MostCups);
        BasePropInfo info = BaseCatalog.Info(BaseProp.MedalCase);
        Vector2I last = MedalRules.Slot(MedalRules.Room - 1);
        (last.X + 7).ShouldBeLessThanOrEqualTo(info.Width - 3);
        (last.Y + 10).ShouldBeLessThanOrEqualTo(info.Height - 2);
    }

    [Test]
    public void TheMedalCaseAndTheReadoutsFindAWallInTheManorHoweverBuiltUp()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            foreach (IEnumerable<string> projects in new[] { [], BaseProjects.All.Take(6).Select(p => p.Id), BaseProjects.All.Select(p => p.Id) })
            {
                BaseLayout layout = BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, projects, seed, null, BaseDayLook.None, 12, Enum.GetValues<Specialist>());
                foreach (BaseProp prop in new[] { BaseProp.MedalCase, BaseProp.TallyWall, BaseProp.PinBoard })
                {
                    layout.Spots.ShouldContain(s => s.Prop == prop, $"seed {seed} {prop}");
                }
            }
        }
    }

    [Test]
    public void EveryRemarkedThingCanStandInABaseAndItsLinesAreShort()
    {
        HashSet<BaseProp> placeable = [BaseProp.Stash, BaseProp.TallyWall, BaseProp.PinBoard, BaseProp.MedalCase, BaseProp.Bedroll, BaseProp.Memorial, BaseProp.FeastTable];
        foreach (BaseProject project in BaseProjects.All)
        {
            placeable.UnionWith(BaseCatalog.SitesOf(project.Id).Concat(BaseCatalog.DecorOf(project.Id)).Concat(BaseCatalog.DressingOf(project.Id)).Select(s => s.Prop));
        }

        placeable.UnionWith(Enum.GetValues<Specialist>().Select(s => BaseCatalog.RigOf(s).Prop));
        // The vehicle, the boat and the handcar are put down by their own rule.
        placeable.UnionWith(BaseLayoutPlan.ForCity(TestCities.Get(4), TestCities.Get(4).Manor.BuildingId, BaseProjects.All.Select(p => p.Id), 4).Spots.Select(s => s.Prop));
        List<string> lines = [.. Enum.GetValues<RemarkTopic>().SelectMany(BaseRemarks.About)];
        foreach (BaseProp prop in Enum.GetValues<BaseProp>())
        {
            if (BaseRemarks.About(prop).Count > 0)
            {
                placeable.ShouldContain(prop);
                lines.AddRange(BaseRemarks.About(prop));
            }
        }

        lines.Count.ShouldBeGreaterThan(100);
        lines.Distinct().Count().ShouldBe(lines.Count);
        lines.ShouldAllBe(l => l.Length <= BaseRemarks.LongestLine);
        Enum.GetValues<RemarkTopic>().ShouldAllBe(t => BaseRemarks.About(t).Count > 0);
    }

    [Test]
    public void OnlyNearThingsAreSpokenOf()
    {
        BaseRemarks.Near(new Vector2(100f, 200f), new Vector2(200f, 100f)).ShouldBeTrue();
        BaseRemarks.Near(new Vector2(100f, 200f), new Vector2(500f, 200f)).ShouldBeFalse();
        BaseRemarks.Near(new Vector2(100f, 400f), new Vector2(100f, 100f)).ShouldBeFalse();
    }

    [Test]
    public void TheFindsWorthASecondLookAreHeldUpFirstAndOnce()
    {
        FoundShow.Pick([]).ShouldBeEmpty();
        FoundShow.Pick([("scrap", ItemKind.Material), ("beans", ItemKind.Food), ("bat", ItemKind.Weapon), ("beans", ItemKind.Food), ("bandage", ItemKind.Medicine)])
            .ShouldBe(["bat", "bandage", "beans"]);
    }

    [Test]
    public void TheLostPackShowsTheKindsOfWhatWasLost()
    {
        LostPackRules.Of([]).ShouldBe(LostKinds.None);
        LostPackRules.Of([("beans", ItemKind.Food), ("ammo_9mm", ItemKind.Material), ("arrow", ItemKind.Material)]).ShouldBe(LostKinds.Food | LostKinds.Ammo);
        LostPackRules.Of([("bandage", ItemKind.Medicine), ("scrap", ItemKind.Material), ("whistle", ItemKind.Gadget)]).ShouldBe(LostKinds.Medicine | LostKinds.Materials | LostKinds.Oddments);
        LostPackRules.Alpha(0f).ShouldBe(1f);
        LostPackRules.Alpha(LostPackRules.Lifetime).ShouldBe(0f);
        for (int kinds = 1; kinds < 32; kinds++)
        {
            LostPackArt.Paint((LostKinds)kinds, kinds).Image.IsInvisible().ShouldBeFalse($"{kinds}");
        }
    }

    [Test]
    public void LostPacksAreKeptWithTheGroundAndOldSavesHaveNone()
    {
        GroundData data = new() { LostPacks = [new LostPackSave { Zone = 1, X = 40f, Y = 220f, Kinds = (int)LostKinds.Food, Look = 2, Age = 12f }] };
        JsonSerializer.Deserialize<GroundData>(JsonSerializer.Serialize(data))!.LostPacks.ShouldBe(data.LostPacks);
        JsonSerializer.Deserialize<GroundData>("{}")!.LostPacks.ShouldBeEmpty();
    }
}
