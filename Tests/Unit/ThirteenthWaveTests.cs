namespace Markwardt.ZombieSurvival;

public class ThirteenthWaveTests(Node testScene) : TestClass(testScene)
{

    [Test]
    public void NewItemsExistWithIconsRecipesAndAUse()
    {
        foreach (ItemDef def in ItemCatalogThirteenth.All)
        {
            ItemCatalog.Get(def.Id).ShouldBeSameAs(def);
            ItemIcons.Icon(def.Id).Image.GetData().Any(b => b != 0).ShouldBeTrue(def.Id);
            ItemCatalogThirteenth.Made.Any(r => r.Output == def.Id).ShouldBeTrue(def.Id);
        }

        foreach (string id in new[] { "flashbang", "pipebomb", "oillantern" })
        {
            GadgetRules.IsBagGadget(id).ShouldBeTrue(id);
        }

        GadgetRules.ThrowKindOf("flashbang").ShouldBe(GadgetRules.ThrowFlashbang);
        GadgetRules.ThrowKindOf("pipebomb").ShouldBe(GadgetRules.ThrowPipeBomb);
    }

    [Test]
    public void LootTakesWeightFromEntriesThatHaveIt()
    {
        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            foreach ((string id, float _, string takes) in ItemCatalogThirteenth.Swaps(kind))
            {
                LootTable.Entries(kind).Any(e => e.Id == id).ShouldBeTrue($"{kind} {id}");
                ItemCatalog.Exists(takes).ShouldBeTrue(takes);
            }
        }
    }

    [Test]
    public void DistrictPoolsHoldTheirNewGoods()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            foreach ((string id, float _, string _) in ItemCatalogThirteenth.DistrictSwaps(district))
            {
                LootTable.DistrictPool(district).Any(e => e.Id == id).ShouldBeTrue($"{district} {id}");
            }
        }
    }

    [Test]
    public void ABlastFallsOffAndAFlashSparesWhatHasNoEyes()
    {
        GadgetRules.BlastAt(0f).ShouldBe(GadgetRules.BlastDamage);
        GadgetRules.BlastAt(GadgetRules.BlastRadius).ShouldBe(GadgetRules.BlastRimDamage);
        GadgetRules.BlastAt(GadgetRules.BlastRadius + 1f).ShouldBe(0f);
        GadgetRules.StunSeconds(ZombieKind.Walker, false).ShouldBe(GadgetRules.FlashStunSeconds);
        GadgetRules.StunSeconds(ZombieKind.Brute, true).ShouldBeLessThan(GadgetRules.FlashStunSeconds);
        GadgetRules.StunSeconds(ZombieKind.HiveMother, true).ShouldBe(0f);
    }

    [Test]
    public void TheNailGunPinsAndEatsNails()
    {
        RangedSpec gun = RangedRules.Of("nailgun").ShouldNotBeNull();
        gun.Ammo.ShouldBe("nails");
        gun.PinSeconds.ShouldBeGreaterThan(0f);
        RangedRules.RecoveryChance(gun.Ammo).ShouldBe(0f);
        FieldUseLook.Reload("nailgun").ShouldBe(CrewTool.Magazine);
        ItemCatalog.Get("nailgun").Style.ShouldBe(WeaponStyle.Pistol);
        WeaponLooks.Of("nailgun").ShouldNotBeNull().Shape.ShouldBe("nailgun");
    }

    [Test]
    public void ASetLanternNeverGoesOffAndComesBackAsItsItem()
    {
        TrapRules.KindOf("oillantern").ShouldBe(TrapKind.Lantern);
        TrapRules.ItemOf(TrapKind.Lantern).ShouldBe("oillantern");
        TrapRules.SteppedOn(TrapKind.Lantern).ShouldBeFalse();
    }

    [Test]
    public void AThrownThingCanBeGivenBackAsItsItem()
    {
        foreach (string id in new[] { "firecracker", "flare", "molotov", "smokebomb", "flashbang", "pipebomb" })
        {
            GadgetRules.ItemOfThrow(GadgetRules.ThrowKindOf(id)).ShouldBe(id);
        }
    }

    [Test]
    public void AGangLeaderShakesOffAFlashSooner()
        => GadgetRules.DazeSeconds(HostileKind.Leader).ShouldBeLessThan(GadgetRules.DazeSeconds(HostileKind.Raider));

    [Test]
    public void TheNewThingsHaveFeats()
    {
        foreach (PlayStat stat in new[] { PlayStat.BombKills, PlayStat.Dazed, PlayStat.Pinned, PlayStat.LanternsSet })
        {
            AchievementCatalog.All.ShouldContain(a => a.Stat == stat, stat.ToString());
        }
    }
}
