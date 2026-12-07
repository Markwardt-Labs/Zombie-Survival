#if DEBUG
namespace Markwardt.ZombieSurvival;

public class ModTests(Node testScene) : TestClass(testScene)
{
    private static WeaponMod Mod(string id)
        => ModRules.Find(id)!;

    private static int Plenty(string id)
        => 99;

    private static bool Everything(string id)
        => true;

    [Test]
    public void TheSevenModsExistWithCostsAndAtLeastOneTarget()
    {
        ModRules.All.Count.ShouldBe(7);
        foreach (WeaponMod mod in ModRules.All)
        {
            (mod.Melee || mod.Ranged).ShouldBeTrue();
            mod.Cost.ShouldNotBeEmpty();
            mod.Cost.Keys.ShouldAllBe(id => ItemCatalog.Exists(id));
            if (mod.Station != null)
            {
                BaseProjects.Find(mod.Station).ShouldNotBeNull();
            }
        }
    }

    [Test]
    public void ParseDropsUnknownRepeatedAndExtraMods()
    {
        ModRules.Parse(null).ShouldBeEmpty();
        ModRules.Parse("").ShouldBeEmpty();
        ModRules.Parse("sharpened,nonsense,sharpened").ShouldBe(["sharpened"]);
        ModRules.Parse("sharpened,weighted,spiked").Count.ShouldBe(ModRules.MaxMods);
        ModRules.Has("sharpened,weighted", "weighted").ShouldBeTrue();
        ModRules.Has("sharpened", "weighted").ShouldBeFalse();
        ModRules.Describe("sharpened,scope").ShouldBe("Sharpened, Scope");
    }

    [Test]
    public void AWeaponTakesAtMostTwoMods()
    {
        ItemStack bat = ItemStack.Create("bat");
        bat = ModRules.Apply(bat, Mod("sharpened"));
        bat = ModRules.Apply(bat, Mod("weighted"));
        bat = ModRules.Apply(bat, Mod("spiked"));
        ModRules.Parse(bat.Mods).ShouldBe(["sharpened", "weighted"]);
        ModRules.Blocker(bat, Mod("spiked"), Everything, Plenty).ShouldBe("Two mods at most");
        ModRules.Blocker(bat, Mod("sharpened"), Everything, Plenty).ShouldBe("Already fitted");
    }

    [Test]
    public void BlockersCoverWeaponKindStationsAndMaterials()
    {
        ItemStack bat = ItemStack.Create("bat");
        ItemStack pistol = ItemStack.Create("pistol");
        ModRules.Blocker(null, Mod("sharpened"), Everything, Plenty).ShouldBe("Hold a weapon first");
        ModRules.Blocker(ItemStack.Create("bandage"), Mod("sharpened"), Everything, Plenty).ShouldBe("Hold a weapon first");
        ModRules.Blocker(bat, Mod("sharpened"), Everything, Plenty).ShouldBeNull();
        ModRules.Blocker(bat, Mod("suppressor"), Everything, Plenty).ShouldNotBeNull();
        ModRules.Blocker(pistol, Mod("sharpened"), Everything, Plenty).ShouldNotBeNull();
        ModRules.Blocker(pistol, Mod("suppressor"), Everything, Plenty).ShouldBeNull();
        ModRules.Blocker(pistol, Mod("suppressor"), _ => false, Plenty).ShouldStartWith("Needs the");
        ModRules.Blocker(pistol, Mod("suppressor"), Everything, _ => 0).ShouldBe("Missing materials");
    }

    [Test]
    public void ReinforcingAddsDurabilityAtOnce()
    {
        ItemStack bat = ItemStack.Create("bat");
        ItemStack fitted = ModRules.Apply(bat, Mod("reinforced"));
        ModRules.MaxDurability(bat).ShouldBe(bat.Def.Durability);
        ModRules.MaxDurability(fitted).ShouldBe((int)Math.Round(bat.Def.Durability * 1.4));
        fitted.Durability.ShouldBeGreaterThan(bat.Durability);
        fitted.Durability.ShouldBeLessThanOrEqualTo(ModRules.MaxDurability(fitted));
    }

    [Test]
    public void MeleeModsStackTheirFactors()
    {
        ModRules.MeleeDamage("").ShouldBe(1f);
        ModRules.MeleeDamage("sharpened").ShouldBe(1.15f, 0.001f);
        ModRules.MeleeDamage("spiked").ShouldBe(1.1f, 0.001f);
        ModRules.MeleeDamage("sharpened,spiked").ShouldBe(1.265f, 0.001f);
        ModRules.Knockback("weighted").ShouldBe(1.4f, 0.001f);
        ModRules.Knockback("sharpened").ShouldBe(1f);
    }

    [Test]
    public void RangedModsChangeRangeMagazineAndNoise()
    {
        RangedSpec pistol = RangedRules.Of("pistol")!;
        ModRules.Range("scope").ShouldBe(1.3f, 0.001f);
        ModRules.Range("").ShouldBe(1f);
        ModRules.Magazine(pistol, "extended").ShouldBe(15);
        ModRules.Magazine(pistol, "").ShouldBe(10);
        ModRules.ShotNoise(pistol, "suppressor").ShouldBe(RangedRules.SuppressedNoise);
        ModRules.ShotNoise(pistol, "").ShouldBe(pistol.Noise);
        ModRules.ShotNoise(RangedRules.Of("crossbow")!, "suppressor").ShouldBe(0f);
    }

    [Test]
    public void AttackNoiseUsesTheShotNoiseForGunsAndTheSwingForMelee()
    {
        ModRules.AttackNoise(ItemStack.Create("pistol")).ShouldBe(320f);
        ModRules.AttackNoise(ItemStack.Create("pistol") with { Mods = "suppressor" }).ShouldBe(120f);
        ModRules.AttackNoise(ItemStack.Create("crossbow")).ShouldBe(0f);
        ModRules.AttackNoise(ItemStack.Create("bat")).ShouldBeGreaterThanOrEqualTo(240f);
        ModRules.AttackNoise(null).ShouldBeGreaterThanOrEqualTo(240f);
    }

    [Test]
    public void TheEncodedAttackCarriesTheWeaponAndItsMods()
    {
        ModRules.Encode(null).ShouldBe("");
        ModRules.Encode(ItemStack.Create("bat")).ShouldBe("bat");
        string encoded = ModRules.Encode(ItemStack.Create("bat") with { Mods = "sharpened" });
        encoded.ShouldBe("bat+sharpened");
        ModRules.Split(encoded).ShouldBe(("bat", "sharpened"));
        ModRules.Split("bat").ShouldBe(("bat", ""));
    }

    [Test]
    public void ModsAndLoadedRoundsSurviveJsonAndOldSavesStillLoad()
    {
        ItemStack gun = ItemStack.Create("pistol") with { Mods = "suppressor,extended", Loaded = 7 };
        ItemStack back = JsonSerializer.Deserialize<ItemStack>(JsonSerializer.Serialize(gun))!;
        back.Mods.ShouldBe("suppressor,extended");
        back.Loaded.ShouldBe(7);

        ItemStack old = JsonSerializer.Deserialize<ItemStack>("{\"Id\":\"bat\",\"Count\":1,\"Durability\":40}")!;
        old.Id.ShouldBe("bat");
        old.Mods.ShouldBe("");
        old.Loaded.ShouldBe(0);
    }

    [Test]
    public void EveryWeaponStillHasItsCombatStatsAfterTheNewOnesJoin()
    {
        foreach (RangedSpec spec in RangedRules.All)
        {
            ItemDef def = ItemCatalog.Get(spec.Id);
            def.Style.ShouldNotBe(WeaponStyle.None);
            def.Durability.ShouldBeGreaterThan(0);
        }
    }
}
#endif
