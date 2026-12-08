namespace Markwardt.ZombieSurvival;

/// <summary>The rules behind the pops, the status the host sends, the alert of the dead, the wardens, contract markers and the camps that wear the enemy thin.</summary>
public class CueRulesTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void PopsAreSpacedAndBoundedAndEveryKindHasAGlyph()
    {
        CueRules.May(CueKind.Glint, 0.1, 0).ShouldBeFalse();
        CueRules.May(CueKind.Glint, 0.5, 0).ShouldBeTrue();
        CueRules.May(CueKind.Deposit, 5.0, CueRules.MostAlive).ShouldBeFalse();
        foreach (CueKind kind in Enum.GetValues<CueKind>())
        {
            CueRules.Life(kind).ShouldBeGreaterThan(0f);
            CueRules.GlyphKey(kind, string.Empty).ShouldNotBeNullOrEmpty();
            CueRules.Spacing(kind).ShouldBeGreaterThan(0f);
        }

        CueRules.GlyphKey(CueKind.Deposit, "beans").ShouldBe("item:beans");
        CueRules.GlyphKey(CueKind.Deposit, string.Empty).ShouldBe("crate");
        CueRules.IsPrivate(CueKind.Glint).ShouldBeTrue();
        CueRules.IsPrivate(CueKind.Deposit).ShouldBeFalse();
    }

    [Test]
    public void ATraderShowsAnArrowForADearOrCheapDayAndAHeartForGoodStanding()
    {
        CueRules.PriceMood(0.08f).ShouldBe(CueKind.PriceUp);
        CueRules.PriceMood(-0.08f).ShouldBe(CueKind.PriceDown);
        CueRules.PriceMood(0.01f).ShouldBeNull();
        CueRules.TraderFond(1).ShouldBeFalse();
        CueRules.TraderFond(2).ShouldBeTrue();
        float mood = TradeMarket.DayMood(4, 7, ["beans", "water", "bandage"]);
        mood.ShouldBeInRange(-TradeMarket.WobbleCap, TradeMarket.WobbleCap);
        TradeMarket.DayMood(4, 7, ["beans", "water", "bandage"]).ShouldBe(mood);
        TradeMarket.DayMood(4, 7, []).ShouldBe(0f);
    }

    [Test]
    public void TheStatusSurvivesTheWireAndABadPacketChangesNothing()
    {
        WorldStatus status = new(BaseDayKind.Inspection, RaidType.TunnelSiege, true, 3, 2, 4, 1, true, 5);
        WorldStatus.Decode(status.Encode()).ShouldBe(status);
        WorldStatus.Decode(WorldStatus.None.Encode()).ShouldBe(WorldStatus.None);
        WorldStatus.Decode([]).ShouldBeNull();
        WorldStatus.Decode([9, 0, 0, 0, 0, 0, 0, 0]).ShouldBeNull();
        WorldStatus.Decode([0, 99, 0, 0, 0, 0, 0, 0]).ShouldBeNull();
        WorldStatus.Decode([0, 0, 0, 7, 0, 0, 0, 0]).ShouldBeNull();
        WorldStatus.Decode([0, 0, 0, 0, 9, 0, 0, 0]).ShouldBeNull();
        new WorldStatus(BaseDayKind.Quiet, RaidType.Standard, false, 9, 9, 9, 9, false, 999).Encode().Length.ShouldBe(8);
    }

    [Test]
    public void SmokeRisesOnlyAfterTheBeaconWhenARaidIsNear()
    {
        AftermathRules.SmokeOn(BeaconPhase.Won, false, 60f).ShouldBeTrue();
        AftermathRules.SmokeOn(BeaconPhase.Won, false, 400f).ShouldBeFalse();
        AftermathRules.SmokeOn(BeaconPhase.Won, true, 60f).ShouldBeFalse();
        AftermathRules.SmokeOn(BeaconPhase.Idle, false, 60f).ShouldBeFalse();
        AftermathRules.SmokeOn(BeaconPhase.Won, false, 0f).ShouldBeFalse();
    }

    [Test]
    public void QuietAndInspectionDaysDressTheBaseAndCalmTheBirds()
    {
        BaseDayRules.LookOf(BaseDayKind.Quiet).ShouldBe(BaseDayLook.Quiet);
        BaseDayRules.LookOf(BaseDayKind.Inspection).ShouldBe(BaseDayLook.Inspection);
        BaseDayRules.LookOf(BaseDayKind.Visitor).ShouldBe(BaseDayLook.None);
        CritterRules.Calm(DirectorPhase.Quiet, BaseDayKind.Ordinary).ShouldBe(1f);
        CritterRules.Calm(DirectorPhase.Horde, BaseDayKind.Quiet).ShouldBe(1f);
        CritterRules.Calm(DirectorPhase.Horde, BaseDayKind.Ordinary).ShouldBe(0f);
        (float close, float run) = CritterRules.Soothed(100f, 200f, 1f);
        close.ShouldBeLessThan(100f);
        run.ShouldBeLessThan(200f);
        CritterRules.Soothed(100f, 200f, 0f).ShouldBe((100f, 200f));
    }

    [Test]
    public void TheDeadAreWaryAtTheEdgeOfNoticeAndRestlessInBadWeather()
    {
        ZombieAlertRules.Stage(true, true, true, true).ShouldBe(ZombieAlertRules.Calm);
        ZombieAlertRules.Stage(false, true, true, true).ShouldBe(ZombieAlertRules.Searching);
        ZombieAlertRules.Stage(false, false, true, true).ShouldBe(ZombieAlertRules.GivingUp);
        ZombieAlertRules.Stage(false, false, false, true).ShouldBe(ZombieAlertRules.Wary);
        ZombieAlertRules.Stage(false, false, false, false).ShouldBe(ZombieAlertRules.Calm);
        ZombieAlertRules.Halts(ZombieAlertRules.Wary, 0.5f).ShouldBeTrue();
        ZombieAlertRules.Halts(ZombieAlertRules.Wary, 2f).ShouldBeFalse();
        ZombieAlertRules.Halts(ZombieAlertRules.Calm, 0f).ShouldBeFalse();
        ZombieAlertRules.Restlessness(0.6f).ShouldBeGreaterThan(ZombieAlertRules.Restlessness(1f));
        FigurePosture plain = FigurePosture.Plain;
        ZombieAlertRules.Adjust(plain, ZombieAlertRules.Calm, 1f, 1f).ShouldBe(plain);
        ZombieAlertRules.Adjust(plain, ZombieAlertRules.GivingUp, 1f, 1f).Lean.ShouldBeGreaterThan(0.05f);
        FigurePosture crouch = plain with { Squash = 0.78f };
        ZombieAlertRules.Adjust(crouch, ZombieAlertRules.Wary, 1f, 1f).ShouldBe(crouch);
        ZombieAlertRules.PuffScale(0.7f).ShouldBe(0.7f);
        ZombieAlertRules.PuffScale(0.1f).ShouldBe(0.5f);
    }

    [Test]
    public void WardensWalkTheStreetAtHighRankAndStandAtTheGateOnInspectionDays()
    {
        WardenPatrolRules.Count(2, BaseDayKind.Ordinary).ShouldBe(0);
        WardenPatrolRules.Count(3, BaseDayKind.Ordinary).ShouldBe(1);
        WardenPatrolRules.Count(4, BaseDayKind.Ordinary).ShouldBe(2);
        WardenPatrolRules.Count(0, BaseDayKind.Inspection).ShouldBe(2);
        WardenPatrolRules.Look(4, 0).Accessory.ShouldBe(WardenPatrolRules.CapAccessory);
        WardenPatrolRules.Look(4, 0).ShouldBe(WardenPatrolRules.Look(4, 0));
        for (float time = 0f; time < 60f; time += 3.7f)
        {
            float x = WardenPatrolRules.X(1, time, 100f, 300f, 200f, false);
            x.ShouldBeInRange(100f, 300f);
        }

        WardenPatrolRules.X(0, 5f, 100f, 300f, 200f, true).ShouldBe(166f);
        WardenPatrolRules.X(1, 5f, 100f, 300f, 200f, true).ShouldBe(234f);
    }

    [Test]
    public void AContractMarkerShowsLateAndDone()
    {
        ContractMarkers.StateOf(false, 500f, 600f).ShouldBe(ContractMarkState.Open);
        ContractMarkers.StateOf(false, 60f, 600f).ShouldBe(ContractMarkState.Late);
        ContractMarkers.StateOf(false, 0f, 0f).ShouldBe(ContractMarkState.Open);
        ContractMarkers.StateOf(true, 10f, 600f).ShouldBe(ContractMarkState.Done);
    }

    [Test]
    public void FreedCampsLeaveTheEnemyThreadbare()
    {
        HostileArt.WearTier(0).ShouldBe(0);
        HostileArt.WearTier(1).ShouldBe(1);
        HostileArt.WearTier(2).ShouldBe(1);
        HostileArt.WearTier(3).ShouldBe(2);
        FigureLook fresh = HostileArt.Look(HostileKind.Raider, 2, District.Military);
        FigureLook thin = HostileArt.Look(HostileKind.Raider, 2, District.Military, 1);
        FigureLook bare = HostileArt.Look(HostileKind.Raider, 2, District.Military, 2);
        thin.Pack.ShouldBe(0);
        thin.ShouldNotBe(fresh);
        bare.Vest.ShouldBe(0);
        bare.Helmet.ShouldBe(0);
        HostileArt.Look(HostileKind.Raider, 2, District.Military, 0).ShouldBe(fresh);
        HostileArt.Key(HostileKind.Raider, 2, District.Military, 1).ShouldNotBe(HostileArt.Key(HostileKind.Raider, 2, District.Military));
        HostileArt.Look(HostileKind.Leader, 1, District.Midtown, 2).Vest.ShouldBe(HostileArt.Look(HostileKind.Leader, 1, District.Midtown).Vest);
    }
}
