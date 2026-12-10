namespace Markwardt.ZombieSurvival;

/// <summary>How the people who are not the player work, swing, rummage, keep a party and pace.</summary>
public class PeopleGestureTests(Node testScene) : TestClass(testScene)
{
    private static readonly CrewPose[] labours = [CrewPose.Hoe, CrewPose.Hammer, CrewPose.Dress, CrewPose.Stir, CrewPose.Eat, CrewPose.Study];

    [Test]
    public void EveryLabourMovesTheArmsAndKeepsTheFeetOnTheGround()
    {
        FigureLook look = ArtLibrary.FigureOf(new SurvivorLook());
        foreach (CrewPose pose in Enum.GetValues<CrewPose>())
        {
            BaseCrewRules.Labours(pose).ShouldBe(labours.Contains(pose), pose.ToString());
        }

        foreach (CrewPose pose in labours)
        {
            (Image[] frames, Vector2[] hands, _, int hit) = FigureSheet.PaintWork(look, pose);
            frames.Length.ShouldBe(BaseCrewRules.WorkFrames, pose.ToString());
            hit.ShouldBeInRange(0, frames.Length - 1);
            hands.Distinct().Count().ShouldBeGreaterThan(1, pose.ToString());
            hands.ShouldAllBe(h => h.Y < 0f);
            BaseCrewRules.WorkRate(pose).ShouldBeGreaterThan(0f, pose.ToString());
        }
    }

    [Test]
    public void TheToolOfAWorkerFollowsTheStroke()
    {
        BaseCrewRules.ToolAim(CrewPose.Hammer, BaseCrewRules.StrikeFrame).ShouldBeGreaterThan(BaseCrewRules.ToolAim(CrewPose.Hammer, 0));
        BaseCrewRules.ToolAim(CrewPose.Hoe, BaseCrewRules.StrikeFrame).ShouldBeGreaterThan(BaseCrewRules.ToolAim(CrewPose.Hoe, 1));
        BaseCrewRules.PictureAim(CrewTool.Hammer).ShouldBe(-90f);
        BaseCrewRules.PictureAim(CrewTool.Bowl).ShouldBe(0f);
    }

    [Test]
    public void APartyShowsHungerKeepsApartAndWatchesWhileTheLeaderSearches()
    {
        PartyRules.Posture(false, 0).ShouldBe(FigurePosture.Plain);
        PartyRules.Posture(false, 2).Squash.ShouldBeLessThan(PartyRules.Posture(false, 1).Squash);
        PartyRules.Posture(true, 1).Squash.ShouldBeLessThan(PartyRules.HoldPosture.Squash);
        PartyRules.HungryLine(2).ShouldNotBe(PartyRules.HungryLine(1));

        PartyRules.Crowded(new Vector2(3f, 2f)).ShouldBeTrue();
        PartyRules.Crowded(new Vector2(40f, 0f)).ShouldBeFalse();
        PartyRules.ShoulderApart(Vector2.Zero, true).Y.ShouldBeLessThan(0f);
        PartyRules.ShoulderApart(Vector2.Zero, false).Y.ShouldBeGreaterThan(0f);

        PartyRules.Watching(AnimClip.Search).ShouldBeTrue();
        PartyRules.Watching(AnimClip.Walk).ShouldBeFalse();
    }

    [Test]
    public void SomeoneRummagingBendsToWhatStandsBesideThem()
    {
        CityMap city = TestCities.Get(4);
        ZoneInfo street = city.Zones.First(z => z.HasStreetProps);
        SearchStanceRules.Beside(street, Vector2.Zero, true, SearchStance.Kneel).ShouldBe(SearchStance.Kneel);

        int reached = 0;
        int stooped = 0;
        foreach (ZoneInfo zone in city.Zones.Where(z => !z.HasStreetProps))
        {
            foreach (PlacedProp prop in zone.Props.Where(p => p.Def.Height + p.Def.WallHeight >= SearchStanceRules.Tall))
            {
                SearchStance stance = SearchStanceRules.Beside(zone, new Vector2(prop.X, prop.FootY), true, SearchStance.Kneel);
                reached += stance == SearchStance.Reach ? 1 : 0;
                stooped += stance == SearchStance.Stoop ? 1 : 0;
            }
        }

        reached.ShouldBeGreaterThan(0);
        stooped.ShouldBeGreaterThan(0);
    }

    [Test]
    public void APacingFigureOnlyWalksWhileItMoves()
    {
        int walking = 0;
        int standing = 0;
        (float Offset, bool Walking, bool Right) last = NpcIdleRules.Pace(7, 0.0);
        for (double seconds = 0.05; seconds < 40.0; seconds += 0.05)
        {
            (float Offset, bool Walking, bool Right) now = NpcIdleRules.Pace(7, seconds);
            float moved = now.Offset - last.Offset;
            Math.Abs(now.Offset).ShouldBeLessThanOrEqualTo(NpcIdleRules.PaceRange);
            Math.Abs(moved).ShouldBeLessThan(2f);
            if (now.Walking && last.Walking && now.Right == last.Right)
            {
                (moved > 0f).ShouldBe(now.Right);
                walking++;
            }
            else if (!now.Walking && !last.Walking)
            {
                moved.ShouldBe(0f, 0.001f);
                standing++;
            }

            last = now;
        }

        walking.ShouldBeGreaterThan(0);
        standing.ShouldBeGreaterThan(0);
    }

    [Test]
    public void OneCorneredStandsAndFightsInsteadOfDithering()
    {
        float standing = SurvivorDefenseRules.Cornered(0f, SurvivorDefenseRules.CorneredSeconds - 0.1f);
        standing.ShouldBe(0f);
        standing = SurvivorDefenseRules.Cornered(standing, SurvivorDefenseRules.CorneredSeconds);
        standing.ShouldBe(SurvivorDefenseRules.StandSeconds);

        // Fighting clears the time stuck, and they still stand.
        SurvivorDefenseRules.Cornered(standing - 0.25f, 0f).ShouldBeGreaterThan(1f);
        SurvivorDefenseRules.StandSeconds.ShouldBeGreaterThan(SurvivorDefenseRules.AttackCooldown);
    }

    [Test]
    public void EveryHostileHasSwingsInTheirOwnClothesWithTheirOwnWeapon()
    {
        foreach (HostileKind kind in Enum.GetValues<HostileKind>())
        {
            GestureSource source = HostileArt.Gestures(kind, 1);
            source.Key.ShouldBe(HostileArt.Key(kind, 1));
            source.Weapon.ShouldNotBe(FigureWeapon.None);
        }
    }
}
