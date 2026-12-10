namespace Markwardt.ZombieSurvival;

public class ContextVisualTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void AnEmptiedListIsStillSentForAWhileSoClientsDropTheLastFigures()
    {
        SnapshotTail tail = new();
        tail.Due(0).ShouldBeFalse();
        tail.Due(2).ShouldBeTrue();
        for (int i = 0; i < SnapshotTail.Repeats; i++)
        {
            tail.Due(0).ShouldBeTrue();
        }

        tail.Due(0).ShouldBeFalse();
        tail.Due(1).ShouldBeTrue();
        tail.Due(0).ShouldBeTrue();
    }

    [Test]
    public void AClientDrawsTheFactionRanksTheHostSent()
    {
        WorldStatus sent = WorldStatus.None with { Traders = 3, Wardens = 2, Ashen = 1 };
        SocialVisualRules.Ranks(false, (0, 0, 0), sent).ShouldBe((3, 2, 1));
        SocialVisualRules.Ranks(true, (4, 1, 0), sent).ShouldBe((4, 1, 0));
    }

    [Test]
    public void TheStallPressureTravelsWithTheVisit()
        => TradeVisit.FromJson(new TradeVisit { Id = 2, Pressure = -1 }.ToJson()).ShouldNotBeNull().Pressure.ShouldBe(-1);

    [Test]
    public void TheLooksOfTheBaseSurviveASaveAndReachAJoiningPlayer()
    {
        DressingData dressing = new() { Rain = 42f, StashPeak = 90f, KindDay = 4, Kind = (int)BaseDayKind.Quiet, LookDay = 4, Look = (int)BaseDayLook.Wedding };
        SaveData save = JsonSerializer.Deserialize<SaveData>(JsonSerializer.Serialize(new SaveData { Dressing = dressing })).ShouldNotBeNull();
        save.Dressing.ShouldBe(dressing);
        WelcomeData.FromJson(new WelcomeData { Dressing = dressing }.ToJson()).ShouldNotBeNull().Dressing.ShouldBe(dressing);
        DressingData old = JsonSerializer.Deserialize<SaveData>("{}").ShouldNotBeNull().Dressing;
        old.KindDay.ShouldBe(-1);
        old.LookDay.ShouldBe(-1);
        old.Rain.ShouldBe(0f);
    }

    [Test]
    public void ABodyFirstSeenLateCarriesItsAge()
    {
        float[] ages = [0f, 10f, CorpseRules.FlySeconds + 1f, CorpseRules.DrySeconds + 100f];
        ages.Select(CorpseRules.AgeStep).ShouldBe([0, 1, 2, 3]);
        foreach (int step in new[] { 0, 1, 2, 3 })
        {
            byte bits = ZombieTellRules.ActBits(false, false, true, step);
            ZombieTellRules.CorpseAgeOf(bits).ShouldBe(step);
            (bits & 7).ShouldBe(4);
            CorpseRules.AgeStep(CorpseRules.AgeOfStep(step)).ShouldBe(step);
        }
    }

    [Test]
    public void ADeadPlayerHoldsNoTool()
    {
        PlayerActor actor = new(null!, 7, "Other", SurvivorLook.Decode(string.Empty), false);
        actor.StartWork(CrewTool.Hammer, 5f);
        actor.WorkTool.ShouldBe(CrewTool.Hammer);
        actor.ApplyState(0, Vector2.Zero, true, AnimClip.Die, 0f, work: (int)CrewTool.Hammer);
        actor.Dead.ShouldBeTrue();
        actor.WorkTool.ShouldBe(CrewTool.None);
        actor.WorkWire.ShouldBe((byte)0);
        actor.Free();
    }
}
