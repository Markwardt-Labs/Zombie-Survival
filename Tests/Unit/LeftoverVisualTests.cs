namespace Markwardt.ZombieSurvival;

public class LeftoverVisualTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void CrouchingInTheShadeHidesAndDimsTheFigure()
    {
        FigureTellRules.InShade(true, StealthRules.NoticeFactor(true, true, false, false, true, false)).ShouldBeTrue();
        FigureTellRules.InShade(true, StealthRules.NoticeFactor(false, true, false, false, true, false)).ShouldBeFalse();
        FigureTellRules.InShade(true, StealthRules.NoticeFactor(true, true, true, false, true, false)).ShouldBeFalse();
        FigureTellRules.InShade(false, 0.3f).ShouldBeFalse();
        FigureTellRules.Posture(FigureTell.Shadowed).Tint.R.ShouldBeLessThan(0.9f);
    }

    [Test]
    public void ACryThrowsTheHeadBackAndSpikesMakeALimp()
    {
        FigureTellRules.Posture(FigureTell.Howling).Lean.ShouldBeLessThan(0f);
        FigureTellRules.Posture(FigureTell.Pricked).Lean.ShouldBeGreaterThan(0.1f);
        FigureTellRules.Posture(FigureTell.Pricked).Rate.ShouldBeLessThan(1f);
        Enum.GetValues<FigureTell>().Where(t => t != FigureTell.None).Select(t => (uint)t).Distinct().Count().ShouldBe(Enum.GetValues<FigureTell>().Length - 1);
    }

    [Test]
    public void SkillPipsFollowTheUnlockedPerks()
    {
        SkillBadgeRules.Tier(SkillKind.Melee, 2).ShouldBe(0);
        SkillBadgeRules.Tier(SkillKind.Melee, 3).ShouldBe(1);
        SkillBadgeRules.Tier(SkillKind.Melee, 10).ShouldBe(4);
        SkillBadgeRules.Tier(SkillKind.Scavenging, 10).ShouldBe(4);
        SkillBadgeRules.UnlocksPerk(SkillKind.Melee, 5).ShouldBeTrue();
        SkillBadgeRules.UnlocksPerk(SkillKind.Melee, 4).ShouldBeFalse();
        SkillSet skills = new();
        SkillBadgeRules.Pack(skills).ShouldBe(0);
        skills.Add(SkillKind.Stealth, SkillRules.XpFor(5));
        int packed = SkillBadgeRules.Pack(skills);
        SkillBadgeRules.TierOf(packed, (int)SkillKind.Stealth).ShouldBe(2);
        SkillBadgeRules.TierOf(packed, (int)SkillKind.Melee).ShouldBe(0);
        Enum.GetValues<SkillKind>().Select(k => SkillBadgeRules.ColorOf((int)k)).Distinct().Count().ShouldBe(Enum.GetValues<SkillKind>().Length);
    }

    [Test]
    public void FriendsStandTogetherAndRivalsApart()
    {
        SocialStanceRules.MoodOf(Bond.Friends, Temperament.Loner).ShouldBe(CrewMood.Friendly);
        SocialStanceRules.MoodOf(Bond.Rivals, Temperament.Even).ShouldBe(CrewMood.Cold);
        SocialStanceRules.MoodOf(Bond.None, Temperament.Loner).ShouldBe(CrewMood.Apart);
        SocialStanceRules.MoodOf(Bond.None, Temperament.Social).ShouldBe(CrewMood.Plain);
        SocialStanceRules.Lean(CrewMood.Friendly).ShouldBeGreaterThan(0f);
        SocialStanceRules.Lean(CrewMood.Cold).ShouldBeLessThan(0f);
        SocialStanceRules.FacesRight(CrewMood.Friendly, 10f, 50f).ShouldBeTrue();
        SocialStanceRules.FacesRight(CrewMood.Cold, 10f, 50f).ShouldBeFalse();
        SocialStanceRules.FacesRight(CrewMood.Apart, 50f, 10f).ShouldBeTrue();
        Vector2 spot = SocialStanceRules.FriendSpot(new Vector2(100f, 40f), 3);
        Math.Abs(spot.X - 100f).ShouldBe(SocialStanceRules.FriendGap);
        SocialStanceRules.RivalSpot(new Vector2(110f, 40f), new Vector2(100f, 40f)).X.ShouldBe(100f + SocialStanceRules.RivalGap);
        SocialStanceRules.RivalSpot(new Vector2(300f, 40f), new Vector2(100f, 40f)).X.ShouldBe(300f);
        SocialStanceRules.MayGather(RoutineActivity.Chatting).ShouldBeTrue();
        SocialStanceRules.MayGather(RoutineActivity.Crafting).ShouldBeFalse();
        SocialStanceRules.Sits(RoutineActivity.Resting).ShouldBeTrue();
    }

    [Test]
    public void ASpentArrowStaysThenLeaves()
    {
        StuckAmmo.StageAt(0.2f, true).ShouldBe(0);
        StuckAmmo.StageAt(StuckAmmo.StuckSeconds + 0.1f, true).ShouldBe(1);
        StuckAmmo.StageAt(StuckAmmo.StuckSeconds + StuckAmmo.LeaveSeconds + 0.1f, true).ShouldBe(2);
        StuckAmmo.StageAt(StuckAmmo.StuckSeconds * 0.45f + 0.05f, false).ShouldBe(1);
        StuckAmmo.StageAt(StuckAmmo.StuckSeconds * 0.45f + 0.05f, true).ShouldBe(0);
    }

    [Test]
    public void EyesInTheDarkBlinkSlowly()
    {
        DarkEyes.IsOpen(0.2f, false).ShouldBeTrue();
        DarkEyes.IsOpen(1.5f, false).ShouldBeFalse();
        DarkEyes.IsOpen(1.5f, true).ShouldBeTrue();
        (1f / DarkEyes.CycleSeconds).ShouldBeLessThan(3f);
    }

    [Test]
    public void RainShrinksFires()
    {
        FireLight.RainShrink(0f).ShouldBe(1f);
        FireLight.RainShrink(1f).ShouldBeLessThan(0.7f);
        FireLight.RainShrink(5f).ShouldBe(FireLight.RainShrink(1f));
    }

    [Test]
    public void TheCompassNeedleColorsByKind()
    {
        Enum.GetValues<LocationKind>().Select(k => CompassView.NeedleOf(k)).Distinct().Count().ShouldBe(Enum.GetValues<LocationKind>().Length);
        CompassView.NeedleOf(null).ShouldBe(CompassView.NeedleOf(LocationKind.Source));
    }

    [Test]
    public void GasMaskAndHazmatHaveTheirOwnLooks()
    {
        ArmorRules.HeadLook([new ItemStack { Id = "gasmask", Count = 1, Durability = 70 }]).ShouldNotBe(ArmorRules.HeadLook([new ItemStack { Id = "hockeymask", Count = 1, Durability = 70 }]));
        ArmorRules.BodyLook([null, new ItemStack { Id = "hazmat", Count = 1, Durability = 120 }]).ShouldNotBe(ArmorRules.BodyLook([null, new ItemStack { Id = "bodyarmor", Count = 1, Durability = 100 }]));
        SurvivorLook.Decode((new SurvivorLook() with { Helmet = 4 }).Encode()).Helmet.ShouldBe(4);
    }
}
