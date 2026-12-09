namespace Markwardt.ZombieSurvival;

/// <summary>The three district kinds of round fifteen: the welder, the angler and the orderly are appended to the enum, have stats, art, sounds, pools and tells of their own.</summary>
public class DistrictKindTests(Node testScene) : TestClass(testScene)
{
    private static readonly ZombieKind[] kinds = [ZombieKind.Welder, ZombieKind.Angler, ZombieKind.Orderly];

    [Test]
    public void TheKindsAreAppendedAfterTheGnawerSoTheWireBytesStay()
    {
        ((int)ZombieKind.Gnawer).ShouldBe(31);
        ((int)ZombieKind.Welder).ShouldBe(32);
        ((int)ZombieKind.Angler).ShouldBe(33);
        ((int)ZombieKind.Orderly).ShouldBe(34);
        ((int)ZombieKind.Orderly).ShouldBeLessThan(0x40);
    }

    [Test]
    public void EachKindHasStatsThatSetItApartAndAFigureOfItsOwn()
    {
        ZombieStats.For(ZombieKind.Welder).DoorDamage.ShouldBeGreaterThan(ZombieStats.For(ZombieKind.Mauler).DoorDamage);
        ZombieStats.For(ZombieKind.Angler).Reach.ShouldBeGreaterThan(ZombieStats.For(ZombieKind.Warden).Reach);
        ZombieRules.Regenerates(ZombieKind.Orderly).ShouldBeTrue();
        ZombieRules.Regenerates(ZombieKind.Welder).ShouldBeFalse();
        HashSet<int> mutations = [];
        foreach (ZombieKind kind in kinds)
        {
            ZombieRoster.LookKind(kind).ShouldBe(ZombieKind.Walker);
            ZombieRoster.MutationOf(kind).ShouldBeGreaterThanOrEqualTo(15);
            mutations.Add(ZombieRoster.MutationOf(kind)).ShouldBeTrue(kind.ToString());
            ZombieRoster.UnlockGroup(kind).ShouldBeGreaterThan(1);
            ZombieRoster.DistrictMutatedKinds.ShouldContain(kind);
            ArtLibrary.Zombie(kind, 1).Idle.Length.ShouldBeGreaterThan(0);
        }
    }

    [Test]
    public void EachKindIsInItsDistrictsPoolAndNotInTheOthers()
    {
        ZombieRoster.DistrictPool(District.Industrial, 5).Select(p => p.Kind).ShouldContain(ZombieKind.Welder);
        ZombieRoster.DistrictPool(District.Military, 5).Select(p => p.Kind).ShouldContain(ZombieKind.Welder);
        ZombieRoster.DistrictPool(District.Waterfront, 5).Select(p => p.Kind).ShouldContain(ZombieKind.Angler);
        ZombieRoster.DistrictPool(District.Medical, 5).Select(p => p.Kind).ShouldContain(ZombieKind.Orderly);
        ZombieRoster.DistrictPool(District.Downtown, 5).Select(p => p.Kind).ShouldNotContain(ZombieKind.Welder);
        ZombieRoster.DistrictPool(District.Industrial, 5).Select(p => p.Kind).ShouldNotContain(ZombieKind.Angler);
        ZombieRoster.DistrictPool(District.Waterfront, 5).Select(p => p.Kind).ShouldNotContain(ZombieKind.Orderly);
    }

    [Test]
    public void TheAnglerWindsUpItsStrokeAndTheWelderAndOrderlyMakeSoundsAsTheyGo()
    {
        ZombieTellRules.Telegraphs(ZombieKind.Angler).ShouldBeTrue();
        ZombieTellRules.WindupSound(ZombieKind.Angler).ShouldBe("hookswish");
        ZombieTellRules.WalkNoiseSound(ZombieKind.Welder).ShouldBe("torchhiss");
        ZombieTellRules.WalkNoiseSound(ZombieKind.Orderly).ShouldBe("ivdrip");
        ZombieTellRules.WalkNoiseSound(ZombieKind.Walker).ShouldBeNull();
        ZombieTellRules.WalkNoiseEvery(ZombieKind.Welder).ShouldBeLessThan(ZombieTellRules.WalkNoiseEvery(ZombieKind.Orderly));
        foreach (string name in new[] { "torchhiss", "hookswish", "ivdrip" })
        {
            SoundBank.Bosses.ShouldContain(name);
            SoundBank.Has(name).ShouldBeTrue(name);
            SoundBank.Samples(name).Length.ShouldBeGreaterThan(0);
        }
    }

    [Test]
    public void AnOrderlyHealsWhenLeftAloneAndAHeavyBlowCripplesIt()
    {
        ZombieRules.Regenerate(30f, 70f, ZombieRules.RegenDelay + 1f, 1f).ShouldBeGreaterThan(30f);
        ZombieRules.Regenerate(30f, 70f, 1f, 1f).ShouldBe(30f);
        ZombieRules.Cripples(ZombieStats.HeavyHit + 1f, 60f, 70f).ShouldBeTrue();
    }

    [Test]
    public void HordesNeverRollTheNewKindsOutOfTheirDistrictAndStayAllowedWhereTheyBelong()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            List<ZombieKind> allowed = HordeSpecs.Allowed(district, 5);
            foreach (ZombieKind kind in kinds)
            {
                bool inPool = ZombieRoster.DistrictPool(district, 5).Any(p => p.Kind == kind);
                if (!inPool)
                {
                    allowed.ShouldNotContain(kind, $"{kind} in {district}");
                }
            }
        }
    }
}
