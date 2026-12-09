namespace Markwardt.ZombieSurvival;

public class ZombieTypeTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void FirstGroupOnlyHasTheOriginalKinds()
    {
        IReadOnlyList<ZombieKind> pool = ZombieRoster.Pool(1);
        pool.ShouldBe([ZombieKind.Walker, ZombieKind.Runner, ZombieKind.Brute], ignoreOrder: true);
        for (float roll = 0f; roll < 1f; roll += 0.01f)
        {
            foreach (ZombieSetting setting in Enum.GetValues<ZombieSetting>())
            {
                ZombieRoster.Roll(setting, 1, roll).ShouldBeOneOf(ZombieKind.Walker, ZombieKind.Runner, ZombieKind.Brute);
            }
        }
    }

    [Test]
    public void EachGroupUnlocksItsKinds()
    {
        ZombieRoster.Pool(2).ShouldContain(ZombieKind.Riot);
        ZombieRoster.Pool(2).ShouldNotContain(ZombieKind.Screamer);
        ZombieRoster.Pool(3).ShouldContain(ZombieKind.Screamer);
        ZombieRoster.Pool(3).ShouldContain(ZombieKind.Bloater);
        ZombieRoster.Pool(3).ShouldNotContain(ZombieKind.Crawler);
        ZombieRoster.Pool(4).ShouldContain(ZombieKind.Crawler);
        ZombieRoster.Pool(4).ShouldContain(ZombieKind.Burned);
        ZombieRoster.Pool(5).Count.ShouldBe(Enum.GetValues<ZombieKind>().Count(k => !ZombieRoster.IsDistrictKind(k)));
        ZombieRoster.Pool(5).ShouldNotContain(ZombieKind.Stalker);
        ZombieRoster.Pool(99).Count.ShouldBe(ZombieRoster.Pool(5).Count);
    }

    [Test]
    public void RollsNeverGiveAKindThatIsNotUnlockedAndEventuallyGiveAll()
    {
        for (int group = 1; group <= 5; group++)
        {
            HashSet<ZombieKind> seen = [];
            foreach (ZombieSetting setting in Enum.GetValues<ZombieSetting>())
            {
                for (float roll = 0f; roll < 1f; roll += 0.002f)
                {
                    ZombieKind kind = ZombieRoster.Roll(setting, group, roll);
                    ZombieRoster.UnlockGroup(kind).ShouldBeLessThanOrEqualTo(group);
                    seen.Add(kind);
                }
            }

            seen.ShouldBe(ZombieRoster.Pool(group), ignoreOrder: true);
        }
    }

    [Test]
    public void SpecialShareGrowsWithTheGroupAndHordesAreMostVaried()
    {
        ZombieRoster.SpecialShare(ZombieSetting.Street, 1).ShouldBe(0f);
        for (int group = 2; group <= 5; group++)
        {
            foreach (ZombieSetting setting in Enum.GetValues<ZombieSetting>())
            {
                ZombieRoster.SpecialShare(setting, group).ShouldBeGreaterThan(ZombieRoster.SpecialShare(setting, group - 1) - 0.0001f);
            }

            ZombieRoster.SpecialShare(ZombieSetting.Horde, group).ShouldBeGreaterThan(ZombieRoster.SpecialShare(ZombieSetting.Building, group));
        }
    }

    [Test]
    public void ScalingIsSmallAndStartsAtOne()
    {
        ZombieRoster.HealthFactor(1).ShouldBe(1f);
        ZombieRoster.SpeedFactor(1).ShouldBe(1f);
        ZombieRoster.DensityFactor(1).ShouldBe(1f);
        ZombieRoster.HealthFactor(2).ShouldBe(1.06f, 0.0001f);
        ZombieRoster.SpeedFactor(2).ShouldBe(1.03f, 0.0001f);
        ZombieRoster.HealthFactor(5).ShouldBe(1.24f, 0.0001f);
        ZombieRoster.SpeedFactor(5).ShouldBe(1.12f, 0.0001f);
        ZombieRoster.HealthFactor(40).ShouldBe(ZombieRoster.HealthFactor(5));
    }

    [Test]
    public void CountsScaleUpToTheCap()
    {
        ZombieRoster.Scale(4, 1, 7).ShouldBe(4);
        ZombieRoster.Scale(5, 5, 7).ShouldBe(7);
        ZombieRoster.Scale(20, 5, 24).ShouldBe(24);
        ZombieRoster.Scale(20, 5, 22).ShouldBe(22);
        ZombieRoster.Scale(30, 5, 24).ShouldBe(30);
    }

    [Test]
    public void StatsScaleHealthByGroup()
    {
        ZombieStats.For(ZombieKind.Walker, 1).Health.ShouldBe(42f);
        ZombieStats.For(ZombieKind.Walker, 3).Health.ShouldBe(42f * 1.12f, 0.001f);
    }

    [Test]
    public void OnlyBrutesAndSappersBreakBarricadesFast()
    {
        float brute = ZombieStats.For(ZombieKind.Brute).DoorDamage;
        ZombieStats.For(ZombieKind.Sapper).DoorDamage.ShouldBeGreaterThan(brute);
        ZombieStats.For(ZombieKind.Welder).DoorDamage.ShouldBeGreaterThan(brute);
        ZombieStats.For(ZombieKind.Welder).DoorDamage.ShouldBeLessThan(ZombieStats.For(ZombieKind.Sapper).DoorDamage);
        foreach (ZombieKind kind in Enum.GetValues<ZombieKind>().Where(k => k is not (ZombieKind.Brute or ZombieKind.Sapper or ZombieKind.Mauler or ZombieKind.Welder)))
        {
            ZombieStats.For(kind).DoorDamage.ShouldBeLessThan(brute / 2f);
        }
    }

    [Test]
    public void RiotArmorOnlyStopsLightHits()
    {
        ZombieStats riot = ZombieStats.For(ZombieKind.Riot);
        riot.Absorb(10f).ShouldBe(4f, 0.001f);
        riot.Absorb(ZombieStats.HeavyHit).ShouldBe(ZombieStats.HeavyHit);
        riot.Absorb(40f).ShouldBe(40f);
        ZombieStats.For(ZombieKind.Walker).Absorb(10f).ShouldBe(10f);
    }

    [Test]
    public void SlowZombiesAlmostKeepUpAndFastOnesOutwalkButNotOutsprint()
    {
        foreach (ZombieKind kind in Enum.GetValues<ZombieKind>().Where(k => k != ZombieKind.HiveMother))
        {
            float speed = ZombieStats.For(kind).Speed;
            for (int group = 1; group <= ZombieRoster.MaxGroup; group++)
            {
                foreach (float scale in new[] { 0.85f, 1f, 1.18f })
                {
                    float limited = ZombieRoster.LimitSpeed(speed * scale * ZombieRoster.SpeedFactor(group), speed);
                    if (speed > ZombieRoster.PlayerWalk)
                    {
                        limited.ShouldBeGreaterThan(ZombieRoster.PlayerWalk);
                        limited.ShouldBeLessThan(ZombieRoster.PlayerSprint);
                    }
                    else
                    {
                        limited.ShouldBeLessThan(ZombieRoster.PlayerWalk);
                    }
                }
            }
        }

        ZombieStats.For(ZombieKind.Walker).Speed.ShouldBeGreaterThan(ZombieRoster.PlayerWalk * 0.75f);
    }

    [Test]
    public void OnlyTheScreamerAndTheSpitterKeepTheirDistanceAndEveryKindIsDefined()
    {
        ZombieStats.For(ZombieKind.Screamer).Standoff.ShouldBeGreaterThan(100f);
        ZombieStats.For(ZombieKind.Spitter).Standoff.ShouldBeGreaterThan(100f);
        foreach (ZombieKind kind in Enum.GetValues<ZombieKind>())
        {
            ZombieStats stats = ZombieStats.For(kind);
            stats.Health.ShouldBeGreaterThan(0f);
            stats.Speed.ShouldBeGreaterThan(0f);
            if (kind is not (ZombieKind.Screamer or ZombieKind.Spitter or ZombieKind.Howler or ZombieKind.Pitcher))
            {
                stats.Standoff.ShouldBe(0f);
            }

            Enum.IsDefined(Enum.Parse<FigureKind>(ZombieRoster.LookKind(kind).ToString())).ShouldBeTrue();
        }
    }

    [Test]
    public void NetworkNumbersOfTheOriginalKindsAreUnchanged()
    {
        ((byte)ZombieKind.Walker).ShouldBe((byte)0);
        ((byte)ZombieKind.Runner).ShouldBe((byte)1);
        ((byte)ZombieKind.Brute).ShouldBe((byte)2);
    }

    [Test]
    public void OnlyTheLyingInWaitKindsAmbush()
    {
        ZombieRoster.Ambushes(ZombieKind.Crawler).ShouldBeTrue();
        ZombieRoster.Ambushes(ZombieKind.Stalker).ShouldBeTrue();
        ZombieRoster.Ambushes(ZombieKind.Swimmer).ShouldBeTrue();
        ZombieRoster.Ambushes(ZombieKind.Walker).ShouldBeFalse();
        ZombieRoster.Ambushes(ZombieKind.Drowned).ShouldBeFalse();
        ZombieRoster.HidesInDark(ZombieKind.Stalker).ShouldBeTrue();
        ZombieRoster.HidesInDark(ZombieKind.Crawler).ShouldBeFalse();
    }

    [Test]
    public void NetworkNumbersOfTheDistrictKindsAreAppendedAndLeaveRoomForTheEliteBit()
    {
        ((byte)ZombieKind.Stalker).ShouldBe((byte)8);
        ((byte)ZombieKind.Warden).ShouldBe((byte)15);
        ((byte)ZombieKind.Spitter).ShouldBe((byte)16);
        ((byte)ZombieKind.Sapper).ShouldBe((byte)17);
        foreach (ZombieKind kind in Enum.GetValues<ZombieKind>())
        {
            ((byte)kind).ShouldBeLessThan((byte)0x80);
        }
    }

    [Test]
    public void TheFirstTwoDistrictsRollExactlyAsTheGroupBasedPool()
    {
        foreach (District district in new[] { District.Suburbs, District.Midtown })
        {
            foreach (ZombieSetting setting in Enum.GetValues<ZombieSetting>())
            {
                for (int group = 1; group <= 5; group++)
                {
                    for (float roll = 0f; roll < 1f; roll += 0.01f)
                    {
                        ZombieRoster.Roll(district, setting, group, roll).ShouldBe(ZombieRoster.Roll(setting, group, roll));
                    }

                    ZombieRoster.Scale(7, group, 10, district).ShouldBe(ZombieRoster.Scale(7, group, 10));
                }
            }
        }

        ZombieRoster.DistrictPool(District.Midtown, 3).Select(p => p.Kind).ShouldBe([ZombieKind.Riot, ZombieKind.Screamer, ZombieKind.Bloater], ignoreOrder: true);
        ZombieRoster.DistrictPool(District.Suburbs, 1).ShouldBeEmpty();
    }

    [Test]
    public void EachLaterDistrictHasItsOwnKinds()
    {
        static IEnumerable<ZombieKind> Kinds(District district) => ZombieRoster.DistrictPool(district, 5).Select(p => p.Kind);
        Kinds(District.Downtown).ShouldBe([ZombieKind.Stalker, ZombieKind.Screamer, ZombieKind.Howler, ZombieKind.Prowler, ZombieKind.Lurker, ZombieKind.Swarmer, ZombieKind.Bellringer], ignoreOrder: true);
        Kinds(District.Medical).ShouldBe([ZombieKind.Crawler, ZombieKind.Bloater, ZombieKind.Burned, ZombieKind.Spitter, ZombieKind.Sludge, ZombieKind.Rotter, ZombieKind.Miasma, ZombieKind.Shroud, ZombieKind.Orderly], ignoreOrder: true);
        Kinds(District.Military).ShouldBe([ZombieKind.Soldier, ZombieKind.Drowned, ZombieKind.Sapper, ZombieKind.Mauler, ZombieKind.Juggernaut, ZombieKind.Shroud, ZombieKind.Pitcher, ZombieKind.Welder], ignoreOrder: true);
        Kinds(District.Industrial).ShouldBe([ZombieKind.Brute, ZombieKind.HiveMother, ZombieKind.Sapper, ZombieKind.Spitter, ZombieKind.Sludge, ZombieKind.Mauler, ZombieKind.Rotter, ZombieKind.Miasma, ZombieKind.Juggernaut, ZombieKind.Pitcher, ZombieKind.Gnawer, ZombieKind.Welder], ignoreOrder: true);
        Kinds(District.Waterfront).ShouldBe([ZombieKind.Swimmer, ZombieKind.Grinder, ZombieKind.Ripper, ZombieKind.Prowler, ZombieKind.Lurker, ZombieKind.Swarmer, ZombieKind.Gnawer, ZombieKind.Angler], ignoreOrder: true);
        Kinds(District.OldTown).ShouldBe([ZombieKind.Revenant, ZombieKind.Ripper, ZombieKind.Howler, ZombieKind.Prowler, ZombieKind.Lurker, ZombieKind.Swarmer, ZombieKind.Juggernaut, ZombieKind.Bellringer], ignoreOrder: true);
        foreach (District district in Enum.GetValues<District>())
        {
            Kinds(district).ShouldNotContain(ZombieKind.Warden);
            ZombieRoster.DistrictPool(district, 5).ShouldAllBe(p => p.Weight > 0f);
        }
    }

    [Test]
    public void LaterDistrictsRollTheirKindsAndBasicsAndEventuallyEveryOne()
    {
        foreach (District district in Enum.GetValues<District>().Where(d => d > District.Midtown))
        {
            HashSet<ZombieKind> allowed = [.. ZombieRoster.DistrictPool(district, 5).Select(p => p.Kind), ZombieKind.Walker, ZombieKind.Runner];
            HashSet<ZombieKind> seen = [];
            foreach (ZombieSetting setting in Enum.GetValues<ZombieSetting>())
            {
                for (float roll = 0f; roll < 1f; roll += 0.002f)
                {
                    ZombieKind kind = ZombieRoster.Roll(district, setting, 5, roll);
                    allowed.ShouldContain(kind);
                    seen.Add(kind);
                    if (setting == ZombieSetting.Horde)
                    {
                        kind.ShouldNotBe(ZombieKind.HiveMother);
                    }
                }
            }

            foreach ((ZombieKind kind, float _) in ZombieRoster.DistrictPool(district, 5))
            {
                seen.ShouldContain(kind);
            }

            seen.ShouldContain(ZombieKind.Walker);
        }
    }

    [Test]
    public void LaterDistrictsAreDenserAndMoreSpecial()
    {
        ZombieRoster.DistrictDensity(District.Suburbs).ShouldBe(1f);
        ZombieRoster.DistrictDensity(District.Midtown).ShouldBe(1f);
        ZombieRoster.DistrictDensity(District.Downtown).ShouldBe(1.1f, 0.0001f);
        float previous = 1f;
        foreach (District district in Enum.GetValues<District>().Where(d => d >= District.Downtown))
        {
            ZombieRoster.DistrictDensity(district).ShouldBeGreaterThan(previous - 0.0001f);
            ZombieRoster.DistrictDensity(district).ShouldBeLessThanOrEqualTo(1.6f);
            previous = ZombieRoster.DistrictDensity(district);
        }

        ZombieRoster.Scale(10, 1, 20, District.OldTown).ShouldBe(16);
        ZombieRoster.Scale(10, 1, 20, District.Downtown).ShouldBe(11);
        ZombieRoster.DistrictShare(ZombieSetting.Street, District.OldTown).ShouldBeGreaterThan(ZombieRoster.DistrictShare(ZombieSetting.Street, District.Downtown));
        ZombieRoster.DistrictShare(ZombieSetting.Street, District.Midtown).ShouldBe(0f);
    }

    [Test]
    public void GroupScalingStillAppliesInLaterDistricts()
    {
        ZombieStats.For(ZombieKind.Soldier, 5).Health.ShouldBe(ZombieStats.For(ZombieKind.Soldier).Health * 1.24f, 0.001f);
        ZombieRoster.Scale(10, 5, 40, District.Military).ShouldBe((int)MathF.Round(10 * 1.32f * 1.3f));
    }

    [Test]
    public void TheNewKindsHaveTheirIntendedStats()
    {
        ZombieStats soldier = ZombieStats.For(ZombieKind.Soldier);
        soldier.Armor.ShouldBeGreaterThan(0f);
        soldier.Armor.ShouldBeLessThan(ZombieStats.For(ZombieKind.Riot).Armor);
        soldier.Health.ShouldBeGreaterThan(ZombieStats.For(ZombieKind.Riot).Health);
        ZombieStats.For(ZombieKind.Warden).Health.ShouldBeGreaterThanOrEqualTo(400f);
        ZombieStats.For(ZombieKind.HiveMother).Speed.ShouldBeLessThan(10f);
        ZombieStats.For(ZombieKind.Grinder).Damage.ShouldBeGreaterThan(ZombieStats.For(ZombieKind.Brute).Damage);
        ZombieStats.For(ZombieKind.Grinder).Speed.ShouldBeLessThan(ZombieStats.For(ZombieKind.Brute).Speed);
        ZombieStats.For(ZombieKind.Stalker).Detect.ShouldBeLessThan(ZombieStats.For(ZombieKind.Walker).Detect);
    }

    [Test]
    public void DrownedAreFastInSewerWaterAndSwimmersInTheLargeSewer()
    {
        ZombieRoster.WaterSpeed(ZombieKind.Drowned, ZoneKind.Tunnel, AccessType.Sewer).ShouldBe(1.5f);
        ZombieRoster.WaterSpeed(ZombieKind.Drowned, ZoneKind.Tunnel, AccessType.LargeSewer).ShouldBe(1.5f);
        ZombieRoster.WaterSpeed(ZombieKind.Drowned, ZoneKind.Tunnel, AccessType.Subway).ShouldBe(1f);
        ZombieRoster.WaterSpeed(ZombieKind.Drowned, ZoneKind.Street, AccessType.Sewer).ShouldBe(1f);
        ZombieRoster.WaterSpeed(ZombieKind.Swimmer, ZoneKind.Tunnel, AccessType.LargeSewer).ShouldBeGreaterThan(1f);
        ZombieRoster.WaterSpeed(ZombieKind.Walker, ZoneKind.Tunnel, AccessType.Sewer).ShouldBe(1f);
    }

    [Test]
    public void StalkersSeeAFlashlightTwiceAsFarAndRiseFromFurtherAway()
    {
        ZombieRoster.DetectFactor(ZombieKind.Stalker, true).ShouldBe(2f);
        ZombieRoster.DetectFactor(ZombieKind.Stalker, false).ShouldBe(1f);
        ZombieRoster.DetectFactor(ZombieKind.Walker, true).ShouldBe(1f);
        ZombieRoster.WakeRadius(ZombieKind.Stalker, true, true).ShouldBeGreaterThan(ZombieRoster.WakeRadius(ZombieKind.Stalker, true, false) * 1.5f);
        ZombieRoster.WakeRadius(ZombieKind.Crawler, false, true).ShouldBe(ZombieRoster.WakeRadius(ZombieKind.Crawler, false, false));
    }

    [Test]
    public void RevenantsHealOnlyAfterFourQuietSecondsAndAreCrippledByBigBlows()
    {
        ZombieRules.Regenerates(ZombieKind.Revenant).ShouldBeTrue();
        ZombieRules.Regenerates(ZombieKind.Walker).ShouldBeFalse();
        ZombieRules.Regenerate(50f, 100f, 3.9f, 1f).ShouldBe(50f);
        ZombieRules.Regenerate(50f, 100f, 4f, 1f).ShouldBeGreaterThan(50f);
        ZombieRules.Regenerate(99f, 100f, 9f, 5f).ShouldBe(100f);
        ZombieRules.Cripples(ZombieStats.HeavyHit, 100f, 100f).ShouldBeTrue();
        ZombieRules.Cripples(10f, 100f, 100f).ShouldBeFalse();
        ZombieRules.Cripples(10f, 20f, 100f).ShouldBeTrue();
        ZombieRules.Cripples(2f, 14f, 100f).ShouldBeFalse();
    }

    [Test]
    public void AHiveMotherStopsBirthingAtTheCapAndBirthsMostlyWalkers()
    {
        ZombieRules.HiveMayBirth(ZombieRules.HiveCap - 1).ShouldBeTrue();
        ZombieRules.HiveMayBirth(ZombieRules.HiveCap).ShouldBeFalse();
        ZombieRules.HiveCap.ShouldBe(6);
        ZombieRules.HiveKind(0.9f).ShouldBe(ZombieKind.Walker);
        ZombieRules.HiveKind(0.1f).ShouldBe(ZombieKind.Crawler);
    }

    [Test]
    public void TheGrinderShockWaveFadesWithDistance()
    {
        ZombieRules.BlastAt(0f).ShouldBe(ZombieRules.BlastDamage);
        ZombieRules.BlastAt(ZombieRules.BlastRadius / 2f).ShouldBeLessThan(ZombieRules.BlastAt(0f));
        ZombieRules.BlastAt(ZombieRules.BlastRadius).ShouldBe(0f);
    }

    [Test]
    public void TheRaidNeverRollsAWardenAndSeldomAHiveMother()
    {
        BeaconPlan.Weight(ZombieKind.Warden).ShouldBe(0f);
        BeaconPlan.Weight(ZombieKind.HiveMother).ShouldBe(0.3f);
        BeaconPlan.Weight(ZombieKind.Stalker).ShouldBe(1f);
        for (float roll = 0f; roll < 1f; roll += 0.0005f)
        {
            BeaconPlan.Roll(roll).ShouldNotBe(ZombieKind.Warden);
        }
    }

    [Test]
    public void TheSpitterSpitsFromAFairDistanceAndLeavesAShortPuddle()
    {
        float standoff = ZombieStats.For(ZombieKind.Spitter).Standoff;
        ZombieRules.MaySpit(0f, 150f, 10f, standoff, true).ShouldBeTrue();
        ZombieRules.MaySpit(0.5f, 150f, 10f, standoff, true).ShouldBeFalse();
        ZombieRules.MaySpit(0f, 20f, 10f, standoff, true).ShouldBeFalse();
        ZombieRules.MaySpit(0f, standoff + 400f, 10f, standoff, true).ShouldBeFalse();
        ZombieRules.MaySpit(0f, 150f, 200f, standoff, true).ShouldBeFalse();
        ZombieRules.MaySpit(0f, 150f, 10f, standoff, false).ShouldBeFalse();
        HazardPatch.LifeOf(HazardKind.Acid).ShouldBeLessThan(HazardPatch.LifeOf(HazardKind.Gas));
        HazardPatch.RadiusOf(HazardKind.Acid).ShouldBeLessThan(HazardPatch.RadiusOf(HazardKind.Gas));
        HazardPatch.DamageOf(HazardKind.Acid).ShouldBeGreaterThan(0f);
        HazardPatch.DamageOf(HazardKind.Acid).ShouldBeLessThan(HazardPatch.DamageOf(HazardKind.Fire));
        ((byte)HazardKind.Acid).ShouldBe((byte)2);
        ZombieStats.For(ZombieKind.Spitter).Health.ShouldBeLessThan(ZombieStats.For(ZombieKind.Walker).Health);
    }

    [Test]
    public void TheSapperNeverTiresOfDoorsAndTheNewKindsReuseWalkerFigures()
    {
        ZombieRules.NeverTiresOfDoors(ZombieKind.Sapper).ShouldBeTrue();
        ZombieRules.NeverTiresOfDoors(ZombieKind.Brute).ShouldBeFalse();
        foreach (ZombieKind kind in new[] { ZombieKind.Spitter, ZombieKind.Sapper })
        {
            ZombieRoster.LookKind(kind).ShouldBe(ZombieKind.Walker);
            ZombieRoster.OutfitOf(kind).ShouldNotBeNull();
            ZombieRoster.Tint(kind).ShouldNotBe(Colors.White);
            ZombieRoster.IsDistrictKind(kind).ShouldBeTrue();
            ZombieRoster.IsSpecial(kind).ShouldBeTrue();
        }

        ZombieRoster.OutfitOf(ZombieKind.Walker).ShouldBeNull();
        ZombieRoster.Tint(ZombieKind.Walker).ShouldBe(Colors.White);
        ZombieRoster.LookKind(ZombieKind.Brute).ShouldBe(ZombieKind.Brute);
        ZombieRoster.UnlockGroup(ZombieKind.Spitter).ShouldBe(3);
        ZombieRoster.UnlockGroup(ZombieKind.Sapper).ShouldBe(4);
        ZombieRoster.Ambushes(ZombieKind.Spitter).ShouldBeFalse();
    }

    [Test]
    public void HazardsReachAMeasuredAreaOnTheGround()
    {
        HazardPatch gas = new(HazardKind.Gas, 0, new Vector2(100f, 200f), 1);
        gas.Contains(new Vector2(100f, 200f)).ShouldBeTrue();
        gas.Contains(new Vector2(140f, 205f)).ShouldBeTrue();
        gas.Contains(new Vector2(100f, 240f)).ShouldBeFalse();
        gas.Contains(new Vector2(200f, 200f)).ShouldBeFalse();
        gas.Free();
    }
}
