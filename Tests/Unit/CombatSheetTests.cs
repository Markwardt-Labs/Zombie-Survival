namespace Markwardt.ZombieSurvival;

/// <summary>The combat balance sheets: weapons, armor and zombie kinds are held to sane bounds, outliers are flagged, and no single weapon trivializes the late hordes.</summary>
public class CombatSheetTests(Node testScene) : TestClass(testScene)
{
    private static float Median(IEnumerable<float> values)
    {
        List<float> sorted = values.Order().ToList();
        return sorted[sorted.Count / 2];
    }

    private static List<WeaponRow> Melee()
        => CombatSheet.Weapons().Where(w => !w.Ranged).ToList();

    [Test]
    public void EveryWeaponIsOnTheSheetWithSaneNumbers()
    {
        List<WeaponRow> sheet = CombatSheet.Weapons();
        sheet.Count.ShouldBe(ItemCatalog.All.Count(i => i.IsWeapon && i.Cooldown > 0f && !RangedRules.IsRanged(i.Id)) + RangedRules.All.Count);
        sheet.Select(w => w.Id).Distinct().Count().ShouldBe(sheet.Count);
        foreach (WeaponRow weapon in sheet)
        {
            weapon.Dps.ShouldBeGreaterThan(5f, weapon.Id);
            weapon.Dps.ShouldBeLessThan(110f, weapon.Id);
            weapon.Range.ShouldBeInRange(15f, 400f, weapon.Id);
            weapon.Noise.ShouldBeInRange(0f, 450f, weapon.Id);
            weapon.Lifetime.ShouldBeGreaterThan(8f, weapon.Id);
        }
    }

    [Test]
    public void NoMeleeWeaponIsAnOutlierInDamageOrReach()
    {
        List<WeaponRow> melee = Melee();
        float median = Median(melee.Select(w => w.Dps));
        melee.Where(w => w.Dps > median * 2.1f).Select(w => w.Id).ShouldBeEmpty();
        melee.Where(w => w.Dps < median * 0.3f).Select(w => w.Id).ShouldBeEmpty();
        melee.Where(w => w.Range < 17f || w.Range > 65f).Select(w => w.Id).ShouldBeEmpty();
        melee.Where(w => w.Range > 50f).ShouldAllBe(w => w.Dps < median * 0.8f, "long reach is paid for in damage");
        melee.Where(w => w.Noise < 240f).ShouldAllBe(w => w.Dps <= median * 1.05f, "a quiet swing hits no harder than the usual");
        melee.Where(w => w.Noise > 240f).ShouldAllBe(w => w.Lifetime > 0f);
    }

    [Test]
    public void SilentGunsAreWeakerThanLoudOnesAndNoGunOutrunsTheMelee()
    {
        List<WeaponRow> guns = CombatSheet.Weapons().Where(w => w.Ranged).ToList();
        float melee = Median(Melee().Select(w => w.Dps));
        guns.Where(g => g.Noise <= 0f).ShouldAllBe(g => g.Dps < melee, "silence is paid for in damage");
        guns.Where(g => g.Noise > 0f).Max(g => g.Dps).ShouldBeLessThan(melee * 3f);
        guns.Where(g => g.Noise > 0f && g.Dps > melee * 1.4f).ShouldAllBe(g => g.Noise >= 320f, "strong guns are loud");
        guns.Where(g => g.Range >= 300f).ShouldAllBe(g => g.Noise <= 0f || g.Noise >= 360f);
    }

    [Test]
    public void ArmorTradesProtectionAgainstNoiseAndHeat()
    {
        List<ArmorRow> armor = CombatSheet.Armor();
        armor.Select(a => a.Id).Distinct().Count().ShouldBe(armor.Count);
        armor.ShouldAllBe(a => a.Protection > 0f && a.Protection <= 0.3f && a.Absorbs >= 40f && a.Noise >= 0.8f && a.Noise <= 1.3f);
        armor.Where(a => a.Protection >= 0.2f).ShouldAllBe(a => a.Noise >= 1.05f, "strong armor is loud");
        armor.Where(a => a.Noise < 1f).ShouldAllBe(a => a.Protection <= 0.1f, "a quiet piece protects little");
        armor.Where(a => a.Warmth >= 0.25f).ShouldAllBe(a => a.Protection <= 0.12f, "a warm piece protects little");
        armor.Where(a => a.Protection >= 0.2f).ShouldAllBe(a => a.Warmth <= 0.05f, "strong armor is not warm");
        armor.Where(a => a.Slot == ArmorSlot.Head).Max(a => a.Protection).ShouldBeGreaterThan(armor.Where(a => a.Slot == ArmorSlot.Head).Min(a => a.Protection) * 3f);
        ArmorRules.All.Where(a => a.Slot == ArmorSlot.Body).Max(a => a.Reduction).ShouldBeLessThanOrEqualTo(0.3f);
    }

    [Test]
    public void EveryPieceWornCountsInTheFootstepNoise()
    {
        foreach (ArmorDef piece in ArmorRules.All)
        {
            ClothingRules.Of(piece.Id).Noise.ShouldBeGreaterThanOrEqualTo(0.8f, piece.Id);
        }

        ClothingRules.NoiseFactor([new ItemStack { Id = "bikehelmet", Durability = 10 }]).ShouldBe(1f);
        ClothingRules.NoiseFactor([new ItemStack { Id = "hockeymask", Durability = 10 }, new ItemStack { Id = "motojacket", Durability = 10 }]).ShouldBe(1f);
    }

    [Test]
    public void ZombieKindsScaleWithTheGroupAndStayInTheirBands()
    {
        List<ZombieRow> first = CombatSheet.Zombies(1);
        List<ZombieRow> last = CombatSheet.Zombies(ZombieRoster.MaxGroup);
        first.Count.ShouldBe(last.Count);
        for (int i = 0; i < first.Count; i++)
        {
            ZombieRow a = first[i];
            ZombieRow b = last[i];
            b.Health.ShouldBe(a.Health * ZombieRoster.HealthFactor(ZombieRoster.MaxGroup) / ZombieRoster.HealthFactor(1), 0.01f);
            b.Speed.ShouldBeGreaterThan(a.Speed);
            a.Dps.ShouldBeInRange(3f, 20f, a.Kind.ToString());
            a.Notice.ShouldBeInRange(130f, 360f, a.Kind.ToString());
            ZombieRoster.LimitSpeed(a.Speed, ZombieStats.For(a.Kind).Speed).ShouldBeLessThanOrEqualTo(126f, a.Kind.ToString());
        }

        first.Single(z => z.Kind == ZombieKind.Walker).Value.ShouldBeLessThan(first.Single(z => z.Kind == ZombieKind.Brute).Value);
        first.Where(z => z.Speed > ZombieRoster.PlayerWalk).ShouldAllBe(z => z.Health < 70f, "fast zombies are fragile");
        first.Where(z => z.Health >= 150f).ShouldAllBe(z => z.Speed <= 80f, "tough zombies are slow");
        first.Where(z => z.Notice >= 300f).ShouldAllBe(z => z.Health <= 40f, "far-sighted zombies are fragile");
    }

    [Test]
    public void NoSingleWeaponTrivializesTheLateHordesAndTheEarlyOnesAreFair()
    {
        List<WeaponRow> sheet = CombatSheet.Weapons();
        Dictionary<string, float> late = sheet.ToDictionary(w => w.Id, w => ThreatModel.HealthLost(w, 5, 60));
        late.Where(l => l.Value < 0.75f).Select(l => l.Key).ShouldBeEmpty();
        float best = late.Values.Min();
        float median = Median(late.Values);
        (median / best).ShouldBeLessThan(5f);
        WeaponRow bat = sheet.Single(w => w.Id == "bat");
        ThreatModel.HealthLost(bat, 2, 12).ShouldBeInRange(0.15f, 1.2f);
        ThreatModel.HealthLost(bat, 5, 60).ShouldBeGreaterThan(ThreatModel.HealthLost(bat, 2, 12) * 3f);
    }

    [Test]
    public void ArmorHelpsInTheModelButNeverEnoughToCarryAWeakWeapon()
    {
        WeaponRow bat = CombatSheet.Weapons().Single(w => w.Id == "bat");
        float bare = ThreatModel.HealthLost(bat, 5, 60);
        float armored = ThreatModel.HealthLost(bat, 5, 60, ArmorRules.MaxReduction);
        armored.ShouldBeLessThan(bare);
        armored.ShouldBeGreaterThan(0.5f);
        ThreatModel.Horde(5, 60).Count.ShouldBe(60);
        ThreatModel.Horde(5, 60).Distinct().Count().ShouldBeGreaterThan(3);
    }
}
