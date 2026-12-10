namespace Markwardt.ZombieSurvival;

public class FigureKitTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void CarriedGearShowsAndHandWarmersOnlyInTheCold()
    {
        Func<string, int> bag = item => item is "workgloves" or "medbag" or "handwarmers" ? 1 : 0;
        FigureKitRules.Gear(bag, false).ShouldBe(FigureKit.Gloves | FigureKit.MedBag);
        FigureKitRules.Gear(bag, true).ShouldBe(FigureKit.Gloves | FigureKit.MedBag | FigureKit.Warmers);
        FigureKitRules.Gear(_ => 0, true).ShouldBe(FigureKit.None);
    }

    [Test]
    public void SkillsMarkTheFigureAtTheMarkLevelAndAgainWhenMastered()
    {
        FigureKitRules.Skills(_ => FigureKitRules.MarkLevel - 1).ShouldBe(FigureKit.None);
        FigureKit marked = FigureKitRules.Skills(_ => FigureKitRules.MarkLevel);
        marked.HasFlag(FigureKit.WireCoil).ShouldBeTrue();
        marked.HasFlag(FigureKit.Bracer).ShouldBeTrue();
        marked.HasFlag(FigureKit.SteelBracer).ShouldBeFalse();
        FigureKit second = FigureKitRules.Skills(_ => FigureKitRules.MasteryLevel);
        second.HasFlag(FigureKit.SteelBracer).ShouldBeTrue();
        second.HasFlag(FigureKit.Master).ShouldBeFalse();
        FigureKit mastered = FigureKitRules.Skills(_ => SkillRules.MaxLevel);
        mastered.HasFlag(FigureKit.Master).ShouldBeTrue();
        mastered.HasFlag(FigureKit.SteelBracer).ShouldBeTrue();
        mastered.HasFlag(FigureKit.CrossBandolier).ShouldBeTrue();
        mastered.HasFlag(FigureKit.Goggles).ShouldBeTrue();
    }

    [Test]
    public void SerumStagesRiseWithTheResearchedPowers()
    {
        FigureKitRules.SerumStage(0).ShouldBe(0);
        FigureKitRules.SerumStage(1).ShouldBe(1);
        FigureKitRules.SerumStage(3).ShouldBe(2);
        FigureKitRules.SerumStage(8).ShouldBe(3);
        foreach (int powers in new[] { 0, 1, 3, 8 })
        {
            FigureKitRules.SerumOf(FigureKitRules.Serum(powers) | FigureKit.Boots).ShouldBe(FigureKitRules.SerumStage(powers));
        }
    }

    [Test]
    public void AMatchingTradeDressesForTheWorkAndALoyalOneWearsAKerchief()
    {
        SurvivorLook plain = new() { Vest = 2 };
        SurvivorMember member = new() { Trade = SurvivorTrade.Carpenter, Role = SurvivorRole.Crafter };
        FigureKitRules.AtWork(plain, member, false).Vest.ShouldBe(14);
        FigureKitRules.AtWork(plain, member, true).Kit.ShouldBe(FigureKit.Kerchief);
        member.Role = SurvivorRole.Farmer;
        FigureKitRules.AtWork(plain, member, false).ShouldBe(plain);
        member.Specialist = Specialist.Scientist;
        FigureKitRules.AtWork(plain, member, true).ShouldBe(plain);
    }

    [Test]
    public void TheKitTravelsInTheSnapshotButNotInTheSavedLook()
    {
        FigureKit kit = FigureKit.Apron | FigureKit.Gloves | FigureKit.Kerchief | FigureKit.Battered;
        PlayerWire sent = new(1, 2, new Vector2(3f, 4f), true, AnimClip.Idle, 0, WeaponStyle.Machete, 0, 50f, 0, 0, (uint)kit);
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);
        sent.Write(writer);
        stream.Position = 0;
        using BinaryReader reader = new(stream);
        PlayerWire.Read(reader).ShouldBe(sent);
        stream.Position.ShouldBe(stream.Length);

        SurvivorLook look = new() { Kit = kit };
        SurvivorLook.Decode(look.Encode()).Kit.ShouldBe(FigureKit.None);
        ArtLibrary.FigureOf(look).Kit.ShouldBe(kit);
    }

    [Test]
    public void EveryKitPieceChangesTheFigure()
    {
        FigureLook look = ArtLibrary.FigureOf(new SurvivorLook());
        (FigureKit Worn, FigureKit Mastery)[] marks =
        [
            (FigureKit.Bracer, FigureKit.SteelBracer), (FigureKit.Pouch, FigureKit.BigPouch), (FigureKit.Footwraps, FigureKit.Cowl),
            (FigureKit.Bandages, FigureKit.CrossBand), (FigureKit.ToolBelt, FigureKit.Apron), (FigureKit.Bandolier, FigureKit.CrossBandolier),
            (FigureKit.WireCoil, FigureKit.Goggles),
        ];
        foreach (FigureKit piece in Enum.GetValues<FigureKit>().Where(k => k != FigureKit.None))
        {
            FigureKit under = marks.FirstOrDefault(m => m.Mastery == piece).Worn;
            // The battered mark paints onto worn armor only.
            FigureLook worn = piece == FigureKit.Battered ? ArtLibrary.FigureOf(new SurvivorLook { Vest = 2, Helmet = 2 }) : look;
            Pixels(worn with { Kit = under | piece }).ShouldNotBe(Pixels(worn with { Kit = under }), piece.ToString());
        }
    }

    private static string Pixels(FigureLook look)
    {
        FigurePose pose = FigureAnimator.Idle(FigureKind.Survivor, FigureWeapon.None)[0];
        return Convert.ToBase64String(new FigureRenderer(look, FigureWeapon.None).Render(pose, null).ToImage().GetData());
    }
}
