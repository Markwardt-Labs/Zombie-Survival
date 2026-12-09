namespace Markwardt.ZombieSurvival;

/// <summary>The elites, bosses and the four kinds of the bosses round: heavy blows are telegraphed by the figure, the dying fall three ways, a crowd never steps in time, the idle dead do different things, and the pitcher, bellringer, shroud and gnawer fit the roster, the pools and the horde rules.</summary>
public class BossTellTests(Node testScene) : TestClass(testScene)
{
    private static readonly ZombieKind[] heavy = [ZombieKind.Brute, ZombieKind.Mauler, ZombieKind.Grinder, ZombieKind.Sapper, ZombieKind.Warden, ZombieKind.Juggernaut, ZombieKind.Riot, ZombieKind.Soldier, ZombieKind.HiveMother, ZombieKind.Revenant, ZombieKind.Pitcher];

    private static string Hash(Image image)
        => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData()));

    [Test]
    public void EveryHeavyBlowGathersBeforeItLandsAndOrdinaryOnesDoNot()
    {
        foreach (ZombieKind kind in heavy)
        {
            ZombieTellRules.Telegraphs(kind).ShouldBeTrue(kind.ToString());
            ZombieTellRules.Stage(kind, 0.05f).ShouldBe(AttackStage.Windup);
            ZombieTellRules.Stage(kind, 0.66f).ShouldBe(AttackStage.Strike);
            ZombieTellRules.Stage(kind, 0.99f).ShouldBe(AttackStage.Recover);
            ZombieTellRules.HeftNow(kind, AttackStage.Windup).ShouldNotBe(Heft.None);
            ZombieTellRules.HeftNow(kind, AttackStage.Strike).ShouldBe(Heft.None);
        }

        foreach (ZombieKind kind in new[] { ZombieKind.Walker, ZombieKind.Runner, ZombieKind.Screamer, ZombieKind.Crawler })
        {
            ZombieTellRules.Telegraphs(kind).ShouldBeFalse();
            ZombieTellRules.Stage(kind, 0.1f).ShouldBe(AttackStage.None);
            ZombieTellRules.Posture(kind, AttackStage.Windup).ShouldBe(FigurePosture.Plain);
        }
    }

    [Test]
    public void ARaisedArmLeansBackAndAShoulderChargeLeansForwardThenEveryBlowLunges()
    {
        ZombieTellRules.Posture(ZombieKind.Brute, AttackStage.Windup).Lean.ShouldBeLessThan(0f);
        ZombieTellRules.Posture(ZombieKind.Pitcher, AttackStage.Windup).Lean.ShouldBeLessThan(0f);
        ZombieTellRules.Posture(ZombieKind.Juggernaut, AttackStage.Windup).Lean.ShouldBeGreaterThan(0f);
        ZombieTellRules.Posture(ZombieKind.Juggernaut, AttackStage.Windup).Squash.ShouldBeLessThan(1f);
        ZombieTellRules.Posture(ZombieKind.HiveMother, AttackStage.Windup).Squash.ShouldBeGreaterThan(1f);
        foreach (ZombieKind kind in heavy)
        {
            ZombieTellRules.Posture(kind, AttackStage.Strike).Lean.ShouldBeGreaterThan(0.1f);
            ZombieTellRules.Posture(kind, AttackStage.Recover).ShouldBe(FigurePosture.Plain);
        }
    }

    [Test]
    public void TheBigOnesAlwaysSagToTheirKneesAndTheRestDieThreeWays()
    {
        foreach (ZombieKind kind in new[] { ZombieKind.Warden, ZombieKind.Grinder, ZombieKind.Juggernaut, ZombieKind.HiveMother, ZombieKind.Brute })
        {
            for (int id = 0; id < 20; id++)
            {
                ZombieTellRules.DeathOf(id, kind).ShouldBe(DeathStyle.Slump);
            }
        }

        HashSet<DeathStyle> seen = [];
        for (int id = 0; id < 60; id++)
        {
            seen.Add(ZombieTellRules.DeathOf(id, ZombieKind.Walker));
            ZombieTellRules.DeathOf(id, ZombieKind.Walker).ShouldBe(ZombieTellRules.DeathOf(id, ZombieKind.Walker));
        }

        seen.Count.ShouldBe(3);
        ZombieTellRules.DeathDelay(DeathStyle.Fall).ShouldBe(0f);
        ZombieTellRules.DeathDelay(DeathStyle.Slump).ShouldBeGreaterThan(ZombieTellRules.DeathDelay(DeathStyle.Reel));
        ZombieTellRules.DeathPose(DeathStyle.Slump).Lean.ShouldBeGreaterThan(0f);
        ZombieTellRules.DeathPose(DeathStyle.Reel).Lean.ShouldBeLessThan(0f);
    }

    [Test]
    public void ACrowdIsOutOfStepInPhaseAndPace()
    {
        HashSet<float> phases = [];
        for (int id = 0; id < 100; id++)
        {
            float phase = ZombieTellRules.PhaseOffset(id);
            phase.ShouldBeInRange(0f, 1.1f);
            phases.Add(MathF.Round(phase, 2));
            ZombieTellRules.GaitRate(id).ShouldBeInRange(0.9f, 1.12f);
        }

        phases.Count.ShouldBeGreaterThan(60);
        ZombieTellRules.Sprints(ZombieKind.Runner).ShouldBeTrue();
        ZombieTellRules.Sprints(ZombieKind.Gnawer).ShouldBeTrue();
        ZombieTellRules.Sprints(ZombieKind.Walker).ShouldBeFalse();
        ZombieTellRules.Sprints(ZombieKind.Brute).ShouldBeFalse();
    }

    [Test]
    public void TheIdleDeadKneelOverBodiesHuddleRoundFiresAndFaceWallsOnlyIndoors()
    {
        int kneeling = 0;
        int huddling = 0;
        HashSet<ZombieIdle> outdoors = [];
        HashSet<ZombieIdle> indoors = [];
        for (int id = 0; id < 80; id++)
        {
            if (ZombieTellRules.PickIdle(id, 100, new IdleContext(true, false, false)) == ZombieIdle.Kneel)
            {
                kneeling++;
            }

            if (ZombieTellRules.PickIdle(id, 100, new IdleContext(false, true, false)) == ZombieIdle.Huddle)
            {
                huddling++;
            }

            for (int slot = 0; slot < 6; slot++)
            {
                outdoors.Add(ZombieTellRules.PickIdle(id, slot * ZombieTellRules.IdleStretch, new IdleContext(false, false, false)));
                indoors.Add(ZombieTellRules.PickIdle(id, slot * ZombieTellRules.IdleStretch, new IdleContext(false, false, true)));
            }

            ZombieTellRules.PickIdle(id, 55, new IdleContext(false, false, true)).ShouldBe(ZombieTellRules.PickIdle(id, 55, new IdleContext(false, false, true)));
        }

        kneeling.ShouldBeGreaterThan(40);
        huddling.ShouldBeGreaterThan(45);
        outdoors.ShouldNotContain(ZombieIdle.FaceWall);
        outdoors.ShouldNotContain(ZombieIdle.Kneel);
        indoors.ShouldContain(ZombieIdle.FaceWall);
        indoors.ShouldContain(ZombieIdle.Sway);
        indoors.ShouldContain(ZombieIdle.Scratch);
        ZombieTellRules.IdleLean(ZombieIdle.FaceWall, 3, 10).ShouldBeGreaterThan(0f);
        ZombieTellRules.IdleLean(ZombieIdle.Stand, 3, 10).ShouldBe(0f);
    }

    [Test]
    public void ABellRingsForAMomentAndTheShroudHidesInTheDark()
    {
        ZombieTellRules.BellRinging(-1f).ShouldBeFalse();
        ZombieTellRules.BellRinging(0.2f).ShouldBeTrue();
        ZombieTellRules.BellRinging(ZombieTellRules.RingSeconds + 0.01f).ShouldBeFalse();
        ZombieTellRules.BellSwing(5f).ShouldBe(0f);
        ZombieTellRules.RingEvery.ShouldBeGreaterThan(ZombieTellRules.RingSeconds * 3f);
        ZombieTellRules.Visibility(ZombieKind.Shroud, true).ShouldBeLessThan(0.5f);
        ZombieTellRules.Visibility(ZombieKind.Shroud, false).ShouldBe(1f);
        ZombieTellRules.Visibility(ZombieKind.Walker, true).ShouldBe(1f);
        ZombieTellRules.ActBits(true, false, false).ShouldBe((byte)1);
        ZombieTellRules.ActBits(false, true, true).ShouldBe((byte)6);
    }

    [Test]
    public void ABrickLandsWhereTheTargetStoodAndOnlyHurtsNearIt()
    {
        float standoff = ZombieStats.For(ZombieKind.Pitcher).Standoff;
        ZombieTellRules.BrickLanding(new Vector2(0f, 0f), new Vector2(150f, 4f), standoff).ShouldBe(new Vector2(150f, 4f));
        Vector2 far = ZombieTellRules.BrickLanding(new Vector2(0f, 0f), new Vector2(900f, 0f), standoff);
        far.X.ShouldBe(standoff + 110f, 0.01f);
        ZombieTellRules.BrickDamage(12f, 0f).ShouldBe(12f);
        ZombieTellRules.BrickDamage(12f, ZombieTellRules.BrickRadius + 1f).ShouldBe(0f);
        ZombieTellRules.BrickDamage(12f, 10f).ShouldBeInRange(6f, 12f);
        ThrownDebris.HeightAt(0f).ShouldBe(ThrownDebris.HandHeight, 0.01f);
        ThrownDebris.HeightAt(1f).ShouldBe(0f, 0.01f);
        ThrownDebris.HeightAt(0.5f).ShouldBeGreaterThan(ThrownDebris.HandHeight);
        ZombieTellRules.BrickFlight.ShouldBeGreaterThan(0.5f);
    }

    [Test]
    public void TheFourNewKindsFitTheRosterTheRulesAndTheHordes()
    {
        ZombieKind[] kinds = [ZombieKind.Pitcher, ZombieKind.Bellringer, ZombieKind.Shroud, ZombieKind.Gnawer];
        ((int)ZombieKind.Pitcher).ShouldBe(28);
        ((int)ZombieKind.Gnawer).ShouldBe(31);
        ZombieStats.For(ZombieKind.Pitcher).Standoff.ShouldBeGreaterThan(100f);
        ZombieRoster.Ambushes(ZombieKind.Gnawer).ShouldBeTrue();
        foreach (ZombieKind kind in kinds)
        {
            ZombieRoster.IsDistrictKind(kind).ShouldBeTrue();
            ZombieRoster.LookKind(kind).ShouldBe(ZombieKind.Walker);
            ZombieRoster.UnlockGroup(kind).ShouldBeGreaterThan(1);
            ZombieRoster.Pool(5).ShouldNotContain(kind);
            ZombieStats.For(kind).DoorDamage.ShouldBeLessThan(ZombieStats.For(ZombieKind.Brute).DoorDamage / 2f);
            Enum.GetValues<District>().Any(d => ZombieRoster.DistrictPool(d, 5).Any(p => p.Kind == kind)).ShouldBeTrue(kind.ToString());
            ZombieRoster.BossMutatedKinds.ShouldContain(kind);
            ZombieRoster.MutationOf(kind).ShouldBeInRange(10, 13);
            ElitePlan.Loot(kind, 5).ShouldContain(l => l.Id == "medkit");
        }

        foreach (District district in Enum.GetValues<District>().Where(d => d > District.Midtown))
        {
            for (int group = 1; group <= 5; group++)
            {
                HordeSpecs.Allowed(district, group).ShouldNotContain(ZombieKind.Gnawer);
            }
        }

        PlayerPower power = HordePower.PlayerAt(4);
        foreach (ZombieKind kind in kinds)
        {
            float cost = HordePower.Cost(kind, 5, power);
            float.IsFinite(cost).ShouldBeTrue();
            cost.ShouldBeGreaterThan(0f);
            cost.ShouldBeLessThan(HordePower.Cost(ZombieKind.Juggernaut, 5, power) * 2f);
        }

        List<ZombieKind> trimmed = HordePower.Trim([.. Enumerable.Repeat(ZombieKind.Pitcher, 30), .. Enumerable.Repeat(ZombieKind.Shroud, 30)], 5, power, 0.5f, 0.5f);
        HordePower.Load(trimmed, 5, power, 0.5f).ShouldBeLessThanOrEqualTo(0.5f + 0.001f);
        ZombieRoster.Tint(ZombieKind.Shroud).ShouldNotBe(Colors.White);
        foreach (ZombieKind kind in kinds)
        {
            for (float roll = 0f; roll < 1f; roll += 0.005f)
            {
                foreach (District district in Enum.GetValues<District>())
                {
                    ZombieKind rolled = ZombieRoster.Roll(district, ZombieSetting.Horde, 5, roll);
                    rolled.ShouldNotBe(ZombieKind.Gnawer);
                }
            }
        }
    }

    [Test]
    public void EachNewAndHeavyKindIsDrawnWithItsOwnGearAndRepeats()
    {
        HashSet<string> hashes = [];
        foreach (ZombieKind kind in new[] { ZombieKind.Pitcher, ZombieKind.Bellringer, ZombieKind.Shroud, ZombieKind.Gnawer, ZombieKind.Juggernaut })
        {
            int mutation = ZombieRoster.MutationOf(kind);
            mutation.ShouldBeGreaterThan(9);
            hashes.Add(Hash(ArtLibrary.Zombie(kind, 0).Idle[0].GetImage())).ShouldBeTrue(kind.ToString());
            Hash(ArtLibrary.Zombie(kind, 0).Idle[0].GetImage()).ShouldBe(Hash(ArtLibrary.Zombie(kind, 0).Idle[0].GetImage()));
            ZombieKind plain = ZombieRoster.LookKind(kind);
            FigureLook look = FigureLook.RandomZombie(Enum.Parse<FigureKind>(plain.ToString()), 13);
            Hash(FigureSheet.Paint(look, FigureWeapon.None).Frames.First()).ShouldNotBe(Hash(FigureSheet.Paint(look with { Mutation = mutation }, FigureWeapon.None).Frames.First()), kind.ToString());
        }
    }

    [Test]
    public void EveryWindupAndBossSoundExists()
    {
        foreach (string name in SoundBank.Bosses)
        {
            SoundBank.Has(name).ShouldBeTrue(name);
        }

        foreach (ZombieKind kind in new[] { ZombieKind.Warden, ZombieKind.Grinder, ZombieKind.Juggernaut, ZombieKind.Riot, ZombieKind.Soldier })
        {
            SoundBank.Has(ZombieTellRules.WindupSound(kind)!).ShouldBeTrue(kind.ToString());
        }

        ZombieTellRules.WindupSound(ZombieKind.Walker).ShouldBeNull();
    }
}
