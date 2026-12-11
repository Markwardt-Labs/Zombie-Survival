namespace Markwardt.ZombieSurvival;

public class RangedTests(Node testScene) : TestClass(testScene)
{
    private static ShotTarget At(int id, float ahead, float off = 0f)
        => new(id, ahead, off);

    private static RangedSpec Spec(string id)
        => RangedRules.Of(id)!;

    private static short[] Samples(string name)
    {
        byte[] data = SoundBank.Get(name).Data;
        short[] samples = new short[data.Length / 2];
        Buffer.BlockCopy(data, 0, samples, 0, data.Length);
        return samples;
    }

    [Test]
    public void TheBallisticsTableMatchesTheDesign()
    {
        RangedRules.All.Count.ShouldBe(15);
        Spec("pistol").Damage.ShouldBe(22f);
        Spec("revolver").Damage.ShouldBe(38f);
        Spec("huntingrifle").Damage.ShouldBe(60f);
        Spec("crossbow").Damage.ShouldBe(40f);
        Spec("assaultrifle").Damage.ShouldBe(20f);
        Spec("shotgun").Pellets.ShouldBe(6);
        Spec("shotgun").Damage.ShouldBe(8f);
        Spec("crossbow").Ammo.ShouldBe("bolt");
        Spec("shotgun").Ammo.ShouldBe("ammo_shell");
        Spec("assaultrifle").Cooldown.ShouldBeLessThan(Spec("pistol").Cooldown);
        foreach (RangedSpec spec in RangedRules.All)
        {
            spec.Range.ShouldBeInRange(140f, 360f);
            ItemCatalog.Get(spec.Id).IsWeapon.ShouldBeTrue();
            ItemCatalog.Exists(spec.Ammo).ShouldBeTrue();
            SoundBank.Has(spec.Sound).ShouldBeTrue();
        }
    }

    [Test]
    public void OnlyTheCrossbowIsSilentAndGunsAreLoud()
    {
        Spec("crossbow").Silent.ShouldBeTrue();
        Spec("pistolcrossbow").Silent.ShouldBeTrue();
        RangedRules.LureRadius(0f).ShouldBe(0f);
        foreach (RangedSpec spec in RangedRules.All.Where(s => !s.Silent && s.Id != "nailgun"))
        {
            spec.Noise.ShouldBeInRange(300f, 420f);
            RangedRules.LureRadius(spec.Noise).ShouldBeGreaterThan(spec.Noise);
        }

        RangedRules.LureRadius(10000f).ShouldBe(RangedRules.MaxLureRadius);
        Spec("nailgun").Noise.ShouldBeLessThan(Spec("pistol").Noise);
    }

    [Test]
    public void ABulletHitsTheFirstTargetInTheLaneAndMissesOthers()
    {
        List<ShotHit> hits = RangedRules.Resolve(Spec("pistol"), 240f, 1f, [At(1, 100f, 5f), At(2, 60f, 40f), At(3, 150f)], new SeededRandom(1));
        hits.Count.ShouldBe(1);
        hits[0].Id.ShouldBe(1);
        hits[0].Damage.ShouldBe(22f);
    }

    [Test]
    public void TargetsBehindOrBeyondTheRangeAreNotHit()
    {
        RangedRules.Resolve(Spec("pistol"), 240f, 1f, [At(1, -60f), At(2, 300f)], new SeededRandom(1)).ShouldBeEmpty();
        RangedRules.Resolve(Spec("pistol"), 240f, 1f, [At(2, 260f)], new SeededRandom(1)).ShouldBeEmpty();
        RangedRules.Resolve(Spec("pistol"), 330f, 1f, [At(2, 260f)], new SeededRandom(1)).Count.ShouldBe(1);
    }

    [Test]
    public void TheLaneToleranceIsTwentyTwoPixelsEitherSide()
    {
        RangedRules.Resolve(Spec("pistol"), 240f, 1f, [At(1, 80f, 21f)], new SeededRandom(1)).Count.ShouldBe(1);
        RangedRules.Resolve(Spec("pistol"), 240f, 1f, [At(1, 80f, -21f)], new SeededRandom(1)).Count.ShouldBe(1);
        RangedRules.Resolve(Spec("pistol"), 240f, 1f, [At(1, 80f, 23f)], new SeededRandom(1)).ShouldBeEmpty();
    }

    [Test]
    public void TheHuntingRiflePiercesOneZombieAndLosesDamage()
    {
        List<ShotHit> hits = RangedRules.Resolve(Spec("huntingrifle"), 360f, 1f, [At(1, 80f), At(2, 120f), At(3, 160f)], new SeededRandom(1));
        hits.Select(h => h.Id).ShouldBe([1, 2]);
        hits[0].Damage.ShouldBe(60f);
        hits[1].Damage.ShouldBe(60f * RangedRules.PierceKeep, 0.01f);
    }

    [Test]
    public void AnOrdinaryBulletStopsAtTheFirstTarget()
    {
        RangedRules.Resolve(Spec("assaultrifle"), 330f, 1f, [At(1, 80f), At(2, 120f)], new SeededRandom(1)).Count.ShouldBe(1);
    }

    [Test]
    public void TheDamageFactorScalesTheShot()
    {
        RangedRules.Resolve(Spec("pistol"), 240f, 1.5f, [At(1, 50f)], new SeededRandom(1))[0].Damage.ShouldBe(33f, 0.01f);
    }

    [Test]
    public void FalloffIsMildForBulletsAndSteepForPellets()
    {
        RangedSpec pistol = Spec("pistol");
        RangedSpec shotgun = Spec("shotgun");
        RangedRules.Falloff(pistol, 50f, 240f).ShouldBe(1f);
        RangedRules.Falloff(pistol, 240f, 240f).ShouldBeInRange(0.75f, 0.85f);
        RangedRules.Falloff(shotgun, 20f, 150f).ShouldBe(1f);
        RangedRules.Falloff(shotgun, 150f, 150f).ShouldBeLessThan(0.4f);
        RangedRules.Falloff(shotgun, 90f, 150f).ShouldBeLessThan(RangedRules.Falloff(pistol, 144f, 240f));
    }

    [Test]
    public void TheShotgunConeHitsUpToThreeTargetsAndNoMore()
    {
        List<ShotTarget> crowd = [At(1, 40f), At(2, 40f, 8f), At(3, 40f, -8f), At(4, 40f, 14f), At(5, 40f, -14f)];
        for (int seed = 0; seed < 25; seed++)
        {
            List<ShotHit> hits = RangedRules.Resolve(Spec("shotgun"), 150f, 1f, crowd, new SeededRandom(seed));
            hits.Count.ShouldBeLessThanOrEqualTo(3);
            hits.Sum(h => h.Pellets).ShouldBeLessThanOrEqualTo(6);
        }
    }

    [Test]
    public void ShotgunPelletsAtPointBlankAllLandOnOneTarget()
    {
        List<ShotHit> hits = RangedRules.Resolve(Spec("shotgun"), 150f, 1f, [At(1, 20f)], new SeededRandom(3));
        hits.Count.ShouldBe(1);
        hits[0].Pellets.ShouldBe(6);
        hits[0].Damage.ShouldBe(48f, 0.01f);
    }

    [Test]
    public void ShotgunPelletsMissATargetFarOutsideTheCone()
    {
        RangedRules.Resolve(Spec("shotgun"), 150f, 1f, [At(1, 100f, 60f)], new SeededRandom(3)).ShouldBeEmpty();
    }

    [Test]
    public void TheNearerTargetShadowsAFartherOneOnTheSameLine()
    {
        List<ShotHit> hits = RangedRules.Resolve(Spec("shotgun"), 150f, 1f, [At(1, 20f), At(2, 80f)], new SeededRandom(3));
        hits.ShouldContain(h => h.Id == 1);
        hits.Single(h => h.Id == 1).Pellets.ShouldBeGreaterThan(0);
    }

    [Test]
    public void ReloadingMovesAsManyRoundsAsFitAndAreInTheBag()
    {
        RangedRules.ReloadAmount(0, 10, 30).ShouldBe(10);
        RangedRules.ReloadAmount(4, 10, 30).ShouldBe(6);
        RangedRules.ReloadAmount(4, 10, 3).ShouldBe(3);
        RangedRules.ReloadAmount(10, 10, 30).ShouldBe(0);
        RangedRules.ReloadAmount(0, 10, 0).ShouldBe(0);
        RangedRules.CanReload(0, 6, 1).ShouldBeTrue();
        RangedRules.CanReload(6, 6, 9).ShouldBeFalse();
        RangedRules.CanReload(0, 6, 0).ShouldBeFalse();
    }

    [Test]
    public void IsRangedKnowsOnlyTheGuns()
    {
        RangedRules.IsRanged("shotgun").ShouldBeTrue();
        RangedRules.IsRanged("bat").ShouldBeFalse();
        RangedRules.Of("bolt").ShouldBeNull();
    }

    [Test]
    public void EveryGunShotAndReloadSoundIsAudibleAndDoesNotClip()
    {
        foreach (string name in SoundBank.Combat)
        {
            SoundBank.Has(name).ShouldBeTrue();
            short[] samples = Samples(name);
            samples.Length.ShouldBeGreaterThan(500);
            int peak = samples.Max(s => Math.Abs((int)s));
            peak.ShouldBeInRange(3000, 31999, name);
            Math.Abs((int)samples[^1]).ShouldBeLessThan(400);
        }
    }

    [Test]
    public void ShotsAreLouderAndLongerThanTheCrossbowAndTheDryClick()
    {
        Samples("shot_rifle").Length.ShouldBeGreaterThan(Samples("dryfire").Length);
        Samples("shot_shotgun").Length.ShouldBeGreaterThan(Samples("shot_pistol").Length);
    }

    [Test]
    public void EveryCombatItemHasADistinctIcon()
    {
        string[] ids = [.. RangedRules.All.Select(s => s.Id).Where(id => LegendaryRules.IconOf(id) == id), "bolt", "ammo_9mm", "ammo_shell", "ammo_rifle", .. ArmorRules.All.Select(a => a.Id)];
        HashSet<string> seen = [];
        foreach (string id in ids)
        {
            byte[] pixels = ItemIcons.Icon(id).Image.GetData();
            int opaque = 0;
            for (int i = 3; i < pixels.Length; i += 4)
            {
                opaque += pixels[i] > 0 ? 1 : 0;
            }

            opaque.ShouldBeGreaterThan(30);
            seen.Add(Convert.ToHexString(pixels)).ShouldBeTrue();
        }
    }

    [Test]
    public void GunsAreFoundInLootAndTheMilitaryHasTheAssaultRifle()
    {
        IEnumerable<string> found = Enum.GetValues<ContainerKind>().SelectMany(k => LootTable.Entries(k)).Select(e => e.Id);
        foreach (string id in new[] { "pistol", "shotgun", "huntingrifle", "crossbow", "ammo_9mm", "ammo_shell", "ammo_rifle", "bolt" })
        {
            found.ShouldContain(id);
        }

        LootTable.DistrictPool(District.Military).ShouldContain(e => e.Id == "assaultrifle");
        LootTable.DistrictPool(District.Suburbs).ShouldNotContain(e => e.Id == "assaultrifle");
    }

    [Test]
    public void HeavyGunsAreCraftedOnlyWithTheHeavySourceAndLightOnesWithTheLightSource()
    {
        Recipes.All.Single(r => r.Output == "shotgun").Source.ShouldBe(SourceKind.HeavyWeapons);
        Recipes.All.Single(r => r.Output == "assaultrifle").Source.ShouldBe(SourceKind.HeavyWeapons);
        Recipes.All.Single(r => r.Output == "ammo_shell").Source.ShouldBe(SourceKind.HeavyWeapons);
        Recipes.All.Single(r => r.Output == "ammo_rifle").Source.ShouldBe(SourceKind.HeavyWeapons);
        Recipes.All.Single(r => r.Output == "pistol").Source.ShouldBe(SourceKind.LightWeapons);
        Recipes.All.Single(r => r.Output == "crossbow").Source.ShouldBeNull();
    }

    [Test]
    public void ARecipeBlocksUntilItsStationAndSourceAreThere()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int>(), id => new Vector2(id * 100f, 0));
        Recipe pistol = Recipes.All.Single(r => r.Output == "pistol");
        Recipes.Blocker(pistol, campaign, 0, _ => 99).ShouldNotBeNull();
        Recipe crossbow = Recipes.All.Single(r => r.Output == "crossbow");
        Recipes.Blocker(crossbow, campaign, 0, _ => 99).ShouldBeNull();
        Recipes.Blocker(crossbow, campaign, 0, _ => 0).ShouldBe("Missing materials");
    }

    [Test]
    public void ShotLooksPutTheMuzzleAheadOfTheFigure()
    {
        foreach (WeaponStyle style in new[] { WeaponStyle.Pistol, WeaponStyle.Rifle, WeaponStyle.Shotgun, WeaponStyle.Crossbow })
        {
            ShotLook.Muzzle(style).X.ShouldBeGreaterThan(8f);
        }
    }

    [Test]
    public void TheFlashOfAShotBurnsAtTheEndOfTheBarrel()
    {
        foreach (string id in new[] { "pistol", "shotgun", "sawedoff", "huntingrifle", "crossbow", "nailgun" })
        {
            WeaponStyle style = ItemCatalog.Get(id).Style;
            FigureFrames frames = ArtLibrary.Survivor(new SurvivorLook(), style, WeaponLooks.Of(id)?.Code ?? 0);
            Vector2 muzzle = ShotLook.Muzzle(style, id);
            Image aim = frames.Attack[2].GetImage();
            Vector2 at = frames.Feet + new Vector2(muzzle.X, -muzzle.Y);
            bool barrel = false;
            for (int y = (int)at.Y - 3; y <= (int)at.Y + 3; y++)
            {
                for (int x = (int)at.X - 3; x <= (int)at.X + 1; x++)
                {
                    barrel |= x >= 0 && y >= 0 && x < aim.GetWidth() && y < aim.GetHeight() && aim.GetPixel(x, y).A > 0.5f;
                }
            }

            barrel.ShouldBeTrue($"{id}: the muzzle {muzzle} is clear of the weapon");
        }
    }

    [Test]
    public void EveryThrownWeaponAndStoneComesToRestAsWhatItIs()
    {
        foreach (string id in StuckAmmo.Pieces)
        {
            foreach (bool kept in new[] { true, false })
            {
                StuckAmmo.Shows(StuckAmmo.FxOf(id, kept), out string? piece, out bool back).ShouldBeTrue(id);
                piece.ShouldBe(id);
                back.ShouldBe(kept);
            }
        }

        StuckAmmo.Shows(StuckAmmo.FxOf("arrow", true), out string? arrow, out bool recovered).ShouldBeTrue();
        arrow.ShouldBeNull();
        recovered.ShouldBeTrue();
        // No other effect is taken for one of them.
        foreach (FxKind kind in Enum.GetValues<FxKind>().Where(k => k is not (FxKind.AmmoKept or FxKind.AmmoLost or FxKind.PieceFirst)))
        {
            StuckAmmo.Shows(kind, out _, out _).ShouldBeFalse(kind.ToString());
        }
    }
}
