namespace Markwardt.ZombieSurvival;

public class LifeSixteenTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static readonly CrewTool[] newTools = [CrewTool.Basket, CrewTool.Bucket, CrewTool.Crowbar, CrewTool.Lockpick, CrewTool.Hand, CrewTool.Shovel];

    [Test]
    public void EveryHeldActionHasItsOwnToolInTheHands()
    {
        FieldUseLook.Picking.ShouldBe(CrewTool.Basket);
        FieldUseLook.Drawing.ShouldBe(CrewTool.Bucket);
        FieldUseLook.Prying(true).ShouldBe(CrewTool.Crowbar);
        FieldUseLook.Prying(false).ShouldBe(CrewTool.Hand);
        FieldUseLook.ForLock(LockMethod.Lockpick).ShouldBe(CrewTool.Lockpick);
        FieldUseLook.ForLock(LockMethod.Force).ShouldBe(CrewTool.Crowbar);
        FieldUseLook.ForLock(LockMethod.Key).ShouldBe(CrewTool.Hand);
        FieldUseLook.ForIcon(ActionIcon.Smash).ShouldBe(CrewTool.Crowbar);
        FieldUseLook.ForIcon(ActionIcon.Unlock).ShouldBe(CrewTool.Lockpick);
        FieldUseLook.ForIcon(ActionIcon.Pet).ShouldBe(CrewTool.Hand);
        FieldUseLook.ForIcon(ActionIcon.Talk).ShouldBe(CrewTool.None);
        FieldUseLook.Sparks(CrewTool.Crowbar).ShouldBeTrue();
        FieldUseLook.Sparks(CrewTool.Basket).ShouldBeFalse();
        FieldUseLook.Swing(CrewTool.Shovel).ShouldBe(CrewPose.Hoe);
        FieldUseLook.Swing(CrewTool.Crowbar).ShouldBe(CrewPose.Hammer);
        foreach (CrewTool tool in newTools)
        {
            FieldUseLook.Raised(tool).ShouldBeFalse(tool.ToString());
            ((int)tool).ShouldBeLessThan(0x80, "the top bit of the work byte says the figure bends");
            Enum.IsDefined(tool).ShouldBeTrue();
        }
    }

    [Test]
    public void EveryNewToolIsPaintedAndHasAGrip()
    {
        foreach (CrewTool tool in newTools)
        {
            PixelCanvas canvas = BaseDetailArt.Paint(BaseDetailArt.Tool(tool));
            canvas.Width.ShouldBeGreaterThan(5, tool.ToString());
            BaseDetailArt.Grip(tool).ShouldNotBe(new Vector2(4f, 4f), tool.ToString());
        }
    }

    [Test]
    public void APlantShowsRipeBareAndSproutingAsItRegrows()
    {
        ForageState state = new();
        double now = 1000.0;
        ForageLook.PlantStage(state, 5, now).ShouldBe(ForageLook.PlantRipe);
        state.Pick(5, now);
        ForageLook.PlantStage(state, 5, now + 10.0).ShouldBe(ForageLook.PlantBare);
        double sproutAt = now + (ForageRules.RegrowSeconds * (1.0 - ForageLook.SproutShare));
        ForageLook.PlantStage(state, 5, sproutAt - 5.0).ShouldBe(ForageLook.PlantBare);
        ForageLook.PlantStage(state, 5, sproutAt + 5.0).ShouldBe(ForageLook.PlantSprouting);
        ForageLook.PlantStage(state, 5, now + ForageRules.RegrowSeconds + 1.0).ShouldBe(ForageLook.PlantRipe);
        ForageSite site = new() { Id = 5, Zone = 0, Kind = ForageKind.Plant, Position = Vector2.Zero, District = District.Midtown };
        ForageLook.Key(site, state, now + 10.0).ShouldBe(ForageLook.PlantBare);
        ForageLook.Key(site, state, sproutAt + 5.0).ShouldBe(ForageLook.PlantSprouting);
    }

    [Test]
    public void EachStageOfEachPlantLooksDifferent()
    {
        foreach (PlantKind kind in Enum.GetValues<PlantKind>())
        {
            byte[] ripe = ForageArt.Plant(kind, 0, ForageLook.PlantRipe).GetImage().GetData();
            byte[] bare = ForageArt.Plant(kind, 0, ForageLook.PlantBare).GetImage().GetData();
            byte[] sprout = ForageArt.Plant(kind, 0, ForageLook.PlantSprouting).GetImage().GetData();
            ripe.SequenceEqual(bare).ShouldBeFalse(kind.ToString());
            bare.SequenceEqual(sprout).ShouldBeFalse(kind.ToString());
            ripe.SequenceEqual(sprout).ShouldBeFalse(kind.ToString());
        }
    }

    [Test]
    public void HandsOnAPlantOrABarrelNeedTheRightToolWithinReach()
    {
        Vector2 site = new(300f, 200f);
        ForageLook.HandsOn(ForageKind.Plant, CrewTool.Basket, site, site + new Vector2(10f, 8f)).ShouldBeTrue();
        ForageLook.HandsOn(ForageKind.Plant, CrewTool.Bucket, site, site).ShouldBeFalse();
        ForageLook.HandsOn(ForageKind.Barrel, CrewTool.Bucket, site, site + new Vector2(-20f, 5f)).ShouldBeTrue();
        ForageLook.HandsOn(ForageKind.Barrel, CrewTool.Basket, site, site).ShouldBeFalse();
        ForageLook.HandsOn(ForageKind.Plant, CrewTool.Basket, site, site + new Vector2(60f, 0f)).ShouldBeFalse();
        ForageLook.HandsOn(ForageKind.Plant, CrewTool.Basket, site, site + new Vector2(0f, 40f)).ShouldBeFalse();
        ForageLook.HandsOn(ForageKind.Pond, CrewTool.Basket, site, site).ShouldBeFalse();
    }

    [Test]
    public void TheNewCrittersHaveFramesVoicesAndHours()
    {
        foreach (CritterKind kind in new[] { CritterKind.Cormorant, CritterKind.Rooster, CritterKind.Roach })
        {
            CritterRules.Frames(kind).ShouldBeGreaterThanOrEqualTo(4);
            CritterRules.Call(kind).ShouldNotBeNull();
            SoundBank.Has(CritterRules.Call(kind)!.Sound).ShouldBeTrue(kind.ToString());
            CritterRules.Speeds(kind).Flee.ShouldBeGreaterThan(CritterRules.Speeds(kind).Stroll);
            for (int variant = 0; variant < CritterRules.Variants(kind); variant++)
            {
                for (int frame = 0; frame < CritterRules.Frames(kind); frame++)
                {
                    CritterArt.Texture(CritterArt.Key(kind, variant, frame)).GetWidth().ShouldBeGreaterThan(4);
                }
            }
        }

        CritterRules.Active(CritterKind.Rooster, 6f, 0.3f, 0f).ShouldBeTrue();
        CritterRules.Active(CritterKind.Rooster, 14f, 0f, 0f).ShouldBeFalse();
        CritterRules.Active(CritterKind.Cormorant, 12f, 0f, 0f).ShouldBeTrue();
        CritterRules.Active(CritterKind.Roach, 12f, 0f, 0f).ShouldBeFalse();
        CritterRules.Active(CritterKind.Roach, 23f, 0.9f, 0f).ShouldBeTrue();
        CritterRules.Flies(CritterKind.Cormorant).ShouldBeTrue();
        CritterRules.Flies(CritterKind.Rooster).ShouldBeFalse();
        SoundBank.Has(CritterRules.FlushSound).ShouldBeTrue();
        foreach (CritterKind kind in Enum.GetValues<CritterKind>())
        {
            if (CritterRules.Call(kind) is { } call)
            {
                SoundBank.Has(call.Sound).ShouldBeTrue($"{kind}: {call.Sound}");
                call.MaxGap.ShouldBeGreaterThanOrEqualTo(call.MinGap);
                call.MinGap.ShouldBeGreaterThan(2f, "no animal calls more than every couple of seconds");
            }
        }
    }

    [Test]
    public void BirdsBreakCoverOnlyAtANearbyShotAndOnlyTheOnesThatFly()
    {
        CritterRules.Flushes(CritterKind.Pigeon, 200f).ShouldBeTrue();
        CritterRules.Flushes(CritterKind.Gull, 400f).ShouldBeTrue();
        CritterRules.Flushes(CritterKind.Crow, 900f).ShouldBeFalse();
        CritterRules.Flushes(CritterKind.Cat, 50f).ShouldBeFalse();
        CritterRules.Flushes(CritterKind.Owl, 50f).ShouldBeFalse();
        CritterRules.Flushes(CritterKind.Hen, 50f).ShouldBeFalse();
    }

    [Test]
    public void TheNewAnimalsAreSeededComeAfterTheOlderOnesAndAreFoundInTheCities()
    {
        HashSet<CritterKind> seen = [];
        CritterKind[] added = [CritterKind.Cormorant, CritterKind.Rooster, CritterKind.Roach];
        foreach (CityMap city in TestCities.Get(seeds))
        {
            foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                IReadOnlyList<CritterSpot> first = AmbientCritters.Plan(city, zone);
                IReadOnlyList<CritterSpot> again = AmbientCritters.Plan(city, zone);
                first.Select(s => (s.Kind, s.Position, s.Variant, s.Seed)).ShouldBe(again.Select(s => (s.Kind, s.Position, s.Variant, s.Seed)));
                int firstNew = first.ToList().FindIndex(s => added.Contains(s.Kind));
                if (firstNew >= 0)
                {
                    first.Skip(firstNew).All(s => added.Contains(s.Kind)).ShouldBeTrue("a new animal sits among the older ones");
                }

                seen.UnionWith(first.Select(s => s.Kind));
                if (zone.District == District.Waterfront)
                {
                    first.Count(s => s.Kind == CritterKind.Cormorant).ShouldBeGreaterThan(0);
                }
                else
                {
                    first.ShouldNotContain(s => s.Kind == CritterKind.Cormorant);
                }
            }
        }

        seen.ShouldContain(CritterKind.Cormorant);
        seen.ShouldContain(CritterKind.Roach);
        seen.ShouldContain(CritterKind.Rooster);
    }

    [Test]
    public void TheNewLoopsAreSeededAfterTheOlderOnesAndKeepToTheirHours()
    {
        HashSet<AmbientLoopKind> seen = [];
        foreach (CityMap city in TestCities.Get(seeds))
        {
            foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                IReadOnlyList<AmbientLoop> loops = AmbientLoops.Plan(city, zone);
                loops.Count.ShouldBeLessThanOrEqualTo(AmbientLoops.MaxPerZone);
                IReadOnlyList<AmbientLoop> again = AmbientLoops.Plan(city, zone);
                loops.Select(l => (l.Kind, l.Position, l.Seed)).ShouldBe(again.Select(l => (l.Kind, l.Position, l.Seed)));
                AmbientLoopKind[] added = [AmbientLoopKind.FlySwarm, AmbientLoopKind.StreetMoths, AmbientLoopKind.RoofCat];
                int firstNew = loops.ToList().FindIndex(l => added.Contains(l.Kind));
                if (firstNew >= 0)
                {
                    loops.Skip(firstNew).All(l => added.Contains(l.Kind)).ShouldBeTrue("a new loop sits among the older ones");
                }

                seen.UnionWith(loops.Select(l => l.Kind));
                loops.Count(l => l.Kind == AmbientLoopKind.RoofCat).ShouldBeLessThanOrEqualTo(2);
            }
        }

        seen.ShouldContain(AmbientLoopKind.FlySwarm);
        seen.ShouldContain(AmbientLoopKind.StreetMoths);
        seen.ShouldContain(AmbientLoopKind.RoofCat);
        AmbientLoops.ShownAt(AmbientLoopKind.FlySwarm, 0f).ShouldBeTrue();
        AmbientLoops.ShownAt(AmbientLoopKind.FlySwarm, 0.9f).ShouldBeFalse();
        AmbientLoops.ShownAt(AmbientLoopKind.StreetMoths, 0f).ShouldBeFalse();
        AmbientLoops.ShownAt(AmbientLoopKind.StreetMoths, 0.9f).ShouldBeTrue();
        AmbientLoops.ShownAt(AmbientLoopKind.RoofCat, 0.9f).ShouldBeTrue();
        AmbientLoops.Call(AmbientLoopKind.FlySwarm)!.Sound.ShouldBe("flybuzz");
        AmbientLoops.Call(AmbientLoopKind.Flag).ShouldBeNull();
        foreach (AmbientLoopKind kind in new[] { AmbientLoopKind.FlySwarm, AmbientLoopKind.StreetMoths, AmbientLoopKind.RoofCat })
        {
            AmbientLoops.Pace(kind).ShouldBeGreaterThanOrEqualTo(0.14f, "a loop never changes more than about seven times a second");
        }
    }

    [Test]
    public void TheNewCalmPosesComeAtTheirHoursAndAreAllPainted()
    {
        NpcIdleContext plain = new(false, false, false, false, false);
        NpcIdleRules.Allowed(plain, 12.5f).ShouldContain(NpcIdlePose.Eat);
        NpcIdleRules.Allowed(plain, 9f).ShouldNotContain(NpcIdlePose.Eat);
        NpcIdleRules.Allowed(plain, 23f).ShouldContain(NpcIdlePose.Warm);
        NpcIdleRules.Allowed(plain, 12f).ShouldNotContain(NpcIdlePose.Warm);
        NpcIdleRules.Allowed(plain, 12f).ShouldContain(NpcIdlePose.Mend);
        NpcIdleRules.Allowed(plain, 23f).ShouldNotContain(NpcIdlePose.Mend);
        NpcIdleRules.Allowed(plain, 12f).ShouldContain(NpcIdlePose.ReadMap);
        NpcIdleContext guard = plain with { Guard = true };
        NpcIdleRules.Allowed(guard, 12f).ShouldNotContain(NpcIdlePose.Mend);
        NpcIdleRules.Allowed(guard, 12f).Count(p => p == NpcIdlePose.Clean).ShouldBeGreaterThan(NpcIdleRules.Allowed(plain, 12f).Count(p => p == NpcIdlePose.Clean));
        NpcIdleRules.NeedsLight(NpcIdlePose.Read, 23f).ShouldBeTrue();
        NpcIdleRules.NeedsLight(NpcIdlePose.Read, 12f).ShouldBeFalse();
        NpcIdleRules.NeedsLight(NpcIdlePose.Warm, 23f).ShouldBeFalse();
        foreach (NpcIdlePose pose in new[] { NpcIdlePose.Eat, NpcIdlePose.Mend, NpcIdlePose.Clean, NpcIdlePose.ReadMap, NpcIdlePose.Warm })
        {
            FigureAnimator.IdlePose(pose).Length.ShouldBeGreaterThanOrEqualTo(3, pose.ToString());
            NpcIdleRules.Rate(pose).ShouldBeLessThanOrEqualTo(4.5f);
        }

        HashSet<NpcIdlePose> picked = [];
        for (int key = 1; key < 400; key++)
        {
            for (int minute = 0; minute < 40; minute++)
            {
                picked.Add(NpcIdleRules.Pick(key, minute * 20.0, 12.5f, plain));
                picked.Add(NpcIdleRules.Pick(key, minute * 20.0, 21f, plain));
            }
        }

        picked.ShouldContain(NpcIdlePose.Eat);
        picked.ShouldContain(NpcIdlePose.Warm);
        picked.ShouldContain(NpcIdlePose.Mend);
        picked.ShouldContain(NpcIdlePose.Clean);
        picked.ShouldContain(NpcIdlePose.ReadMap);
    }

    [Test]
    public void ADogOnGuardStandsAndAHurtDogLimps()
    {
        DogRules.Limps(DogRules.MaxHealth * 0.3f).ShouldBeTrue();
        DogRules.Limps(DogRules.MaxHealth).ShouldBeFalse();
        DogRules.Limps(0f).ShouldBeFalse();
    }
}
