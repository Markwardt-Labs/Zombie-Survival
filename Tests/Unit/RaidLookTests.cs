namespace Markwardt.ZombieSurvival;

public class RaidLookTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EveryRaidTypeHasALookWithTorchesAndFigures()
    {
        foreach (RaidType type in Enum.GetValues<RaidType>())
        {
            RaidLook.Figures(type).ShouldBeInRange(3, RaidLook.MostFigures);
            RaidLook.TorchOf(type).A.ShouldBe(1f);
            RaidLook.MarchSeconds(type).ShouldBeGreaterThan(5f);
            Enum.IsDefined(RaidLook.FigureOf(type)).ShouldBeTrue();
        }

        RaidLook.TorchOf(RaidType.NightRaid).ShouldNotBe(RaidLook.TorchOf(RaidType.Standard));
        RaidLook.TorchOf(RaidType.SpitterVolley).G.ShouldBeGreaterThan(RaidLook.TorchOf(RaidType.SpitterVolley).R);
        Enum.GetValues<RaidType>().Select(RaidLook.FigureOf).Distinct().Count().ShouldBeGreaterThanOrEqualTo(6);
    }

    [Test]
    public void TheSideIsTheSameEverywhereAndBothForSwarmAndSiege()
    {
        RaidLook.Side(RaidType.RunnerSwarm, 5, 12345).ShouldBe(2);
        RaidLook.Side(RaidType.TunnelSiege, 5, 12345).ShouldBe(2);
        RaidLook.Side(RaidType.Standard, 5, 12345).ShouldBe(RaidLook.Side(RaidType.Standard, 5, 12345));
        Enumerable.Range(1, 40).Select(day => RaidLook.Side(RaidType.Standard, day, 15)).Distinct().Count().ShouldBe(2);
    }

    [Test]
    public void TheStageFollowsTheRaidAndTheOutcomeFadesAfterAWhile()
    {
        RaidLook.StageOf(true, false, RaidStage.Quiet, 0f).ShouldBe(RaidStage.Warning);
        RaidLook.StageOf(false, true, RaidStage.Held, 1f).ShouldBe(RaidStage.Raid);
        RaidLook.StageOf(false, false, RaidStage.Held, 10f).ShouldBe(RaidStage.Held);
        RaidLook.StageOf(false, false, RaidStage.Overrun, 10f).ShouldBe(RaidStage.Overrun);
        RaidLook.StageOf(false, false, RaidStage.Overrun, RaidLook.OutcomeSeconds + 1f).ShouldBe(RaidStage.Quiet);
        RaidLook.StageOf(false, false, RaidStage.Quiet, 0f).ShouldBe(RaidStage.Quiet);
        RaidLook.Marching(RaidStage.Warning).ShouldBeTrue();
        RaidLook.Marching(RaidStage.Raid).ShouldBeTrue();
        RaidLook.Marching(RaidStage.Held).ShouldBeFalse();
        RaidLook.Ransacked(RaidStage.Overrun).ShouldBeTrue();
        RaidLook.Ransacked(RaidStage.Held).ShouldBeFalse();
    }

    [Test]
    public void TheFrontWearsMoreWithEveryEscalationTier()
    {
        RaidLook.BannerStage(0).ShouldBe(0);
        for (int tier = 1; tier <= EscalationRules.MaxTier; tier++)
        {
            RaidLook.BannerStage(tier).ShouldBeGreaterThan(RaidLook.BannerStage(tier - 1));
            RaidLook.SootSmears(tier).ShouldBeGreaterThanOrEqualTo(RaidLook.SootSmears(tier - 1));
        }

        RaidLook.SootSmears(2).ShouldBe(0);
        RaidLook.SootSmears(EscalationRules.MaxTier).ShouldBeGreaterThan(0);
    }

    [Test]
    public void TheStageSurvivesTheWireAndABadStageIsRefused()
    {
        foreach (RaidStage stage in Enum.GetValues<RaidStage>())
        {
            WorldStatus status = new(BaseDayKind.Ordinary, RaidType.SpitterVolley, stage is RaidStage.Warning or RaidStage.Raid, 4, 1, 2, 3, true, 2, stage);
            WorldStatus.Decode(status.Encode()).ShouldBe(status);
        }

        WorldStatus.Decode([0, 0, 28, 0, 0, 0, 0, 0]).ShouldBeNull();
    }

    [Test]
    public void TheRaidArtPaintsForEveryStageAndFigure()
    {
        for (int stage = 1; stage <= 5; stage++)
        {
            SocialArt.ImageOf(SocialArt.RaidBanner(stage)).GetHeight().ShouldBeGreaterThan(20);
        }

        for (int frame = 0; frame < 3; frame++)
        {
            SocialArt.ImageOf(SocialArt.HeldFlag(frame)).GetWidth().ShouldBeGreaterThan(20);
        }

        foreach (RaidFigure figure in Enum.GetValues<RaidFigure>())
        {
            SocialArt.ImageOf(SocialArt.RaidFigureKey(figure)).GetHeight().ShouldBeGreaterThan(20);
        }

        BasePropArt.Stages(BaseProp.Stash).ShouldBe(BaseStages.RansackedStash + 1);
        BasePropArt.Paint(BaseProp.Stash, 0, BaseStages.RansackedStash).Width.ShouldBeGreaterThan(0);
    }

    [Test]
    public void EveryHidingPlaceHasACueThatFitsItsKind()
    {
        foreach (string id in Shelters.StreetIds)
        {
            HideCue cue = SocialVisualRules.CueOf(id);
            if (id.Contains("tent", StringComparison.Ordinal))
            {
                cue.ShouldBe(HideCue.Bed, id);
            }
            else if (id is "dumpster" or "shipping_container" or "container_stack")
            {
                cue.ShouldBe(HideCue.Lid, id);
            }
            else if (id.Contains("bus", StringComparison.Ordinal) || id.Contains("car", StringComparison.Ordinal) || id.Contains("boat", StringComparison.Ordinal) || id.Contains("truck", StringComparison.Ordinal) || id.Contains("van", StringComparison.Ordinal))
            {
                cue.ShouldBe(HideCue.Vehicle, id);
            }
        }

        foreach (PropDef prop in PropCatalog.All.Where(p => p.Hiding))
        {
            HideCue cue = SocialVisualRules.CueOf(prop.Id);
            if (prop.Id.Contains("bed", StringComparison.Ordinal) || prop.Id.Contains("bunk", StringComparison.Ordinal))
            {
                cue.ShouldBe(HideCue.Bed, prop.Id);
            }

            SocialArt.ImageOf(SocialArt.Hide(cue, Math.Max(8, prop.Width), Math.Max(8, prop.Height))).GetWidth().ShouldBeGreaterThan(0);
        }
    }

    [Test]
    public void TheDoorShoveAndTheLeaderAreInTheRegistry()
    {
        MechanicVisuals.All.Any(m => m.Id == "door.shove" && m.Status == VisualStatus.Visible).ShouldBeTrue();
        MechanicVisuals.All.Any(m => m.Id == "horde.leader" && m.Status == VisualStatus.Visible).ShouldBeTrue();
        FigureTell.Leader.ShouldNotBe(FigureTell.None);
    }
}
