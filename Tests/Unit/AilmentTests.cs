namespace Markwardt.ZombieSurvival;

public class AilmentTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EachThingThatAilsAPersonShowsItsOwnWay()
    {
        AilmentRules.Of(0, true, 1f).ShouldBe(PersonAilment.None);
        AilmentRules.Of(1, false, 1f).ShouldBe(PersonAilment.Hungry);
        AilmentRules.Of(1, true, 1f).ShouldBe(PersonAilment.Sick);
        AilmentRules.Of(0, false, 0.4f).ShouldBe(PersonAilment.Hurt);
        AilmentRules.Of(2, true, 0.4f).ShouldBe(PersonAilment.Sick | PersonAilment.Hurt);

        PersonAilment[] ills = [PersonAilment.Hungry, PersonAilment.Sick, PersonAilment.Hurt];
        ills.Select(AilmentRules.StanceOf).Distinct().Count().ShouldBe(3);
        ills.Select(a => AilmentRules.Line(a, 1, 0)).Distinct().Count().ShouldBe(3);
        AilmentRules.Line(PersonAilment.None, 0, 0).ShouldBeNull();
        FigurePosture sick = AilmentRules.Posture(FigurePosture.Plain, PersonAilment.Sick);
        sick.Tint.G.ShouldBeGreaterThan(sick.Tint.R);
        sick.Lean.ShouldBeGreaterThan(0f);
        AilmentRules.Posture(FigurePosture.Plain, PersonAilment.Hungry).ShouldBe(FigurePosture.Plain);
        AilmentRules.Word(1, true).ShouldBe("sick");
        AilmentRules.Word(1, false).ShouldBe("hungry");
        AilmentRules.Word(0, true).ShouldBeEmpty();
    }

    [Test]
    public void SicknessFromFoulWaterIsKeptOnTheRosterAndLoadsWithOldSaves()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int>(), id => new Vector2(id * 100f, 0f));
        SurvivorRoster roster = new(campaign);
        roster.Load(JsonSerializer.Deserialize<SurvivorData>("{\"Members\":[{\"Id\":3,\"Missed\":1}]}")!);
        SurvivorMember member = roster.Members.Single();
        member.Sick.ShouldBeFalse();

        Dictionary<string, int> stash = new() { ["beans"] = 4 };
        roster.Feed(stash, 0.5f, () => 0.1f);
        member.Sick.ShouldBeTrue();
        SurvivorData sent = JsonSerializer.Deserialize<SurvivorData>(JsonSerializer.Serialize(roster.ToData()))!;
        sent.Members.Single().Sick.ShouldBeTrue();
        roster.Feed(stash, 0.5f, () => 0.9f);
        member.Sick.ShouldBeFalse();
    }

    [Test]
    public void TheSickRetchInBoutsAndNotAllAtOnce()
    {
        double[] times = [.. Enumerable.Range(0, 90).Select(i => i * 0.5)];
        double share = times.Count(t => AilmentRules.Retching(1, t)) / (double)times.Length;
        share.ShouldBeInRange(0.1, 0.35);
        times.Any(t => AilmentRules.Retching(1, t) != AilmentRules.Retching(2, t)).ShouldBeTrue();
    }

    [Test]
    public void EachPoseOfTheAilingPaintsDifferently()
    {
        SurvivorEncounter someone = SurvivorPlanner.Plan(TestCities.Get(4).Buildings, TestCities.Get(4).Zones, 4)[0];
        FigureLook look = GestureSource.Of(someone.Look, WeaponStyle.None, 0).Figure();
        List<string> pictures = [.. Enum.GetValues<AilmentStance>().Select(s => Convert.ToBase64String(FigureSheet.PaintAilment(look, s).Frames[0].GetData()))];
        pictures.Distinct().Count().ShouldBe(pictures.Count);
        SoundBank.Ailments.ShouldAllBe(n => SoundBank.Has(n));
    }
}
