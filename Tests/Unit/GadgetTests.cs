namespace Markwardt.ZombieSurvival;

public class GadgetTests(Node testScene) : TestClass(testScene)
{
    private static LureCandidate Zombie(float x, ZombieState state = ZombieState.Wander, bool elite = false, ZombieKind kind = ZombieKind.Walker)
        => new(new Vector2(x, 0f), state, elite, kind);

    [Test]
    public void TheWhistleDrawsEveryAwakeWanderingZombieWithin700PixelsAndNoOther()
    {
        List<LureCandidate> zombies =
        [
            Zombie(100f),
            Zombie(699f),
            Zombie(701f),
            Zombie(300f, ZombieState.Chase),
            Zombie(300f, ZombieState.Dormant),
            Zombie(300f, ZombieState.Dead),
            Zombie(300f, elite: true),
            Zombie(-600f, kind: ZombieKind.Runner),
        ];

        List<int> picked = GadgetRules.Lured(zombies, Vector2.Zero, GadgetRules.WhistleRadius);
        picked.ShouldBe(new[] { 0, 1, 7 });
    }

    [Test]
    public void AFirecrackerReachesFiveHundredPixelsAndAHordeMemberThatIsChasingKeepsChasing()
    {
        GadgetRules.FirecrackerRadius.ShouldBe(500f);
        GadgetRules.Lured([Zombie(499f), Zombie(501f), Zombie(10f, ZombieState.Attack), Zombie(10f, ZombieState.Hurt)], Vector2.Zero, GadgetRules.FirecrackerRadius).ShouldBe(new[] { 0 });
        GadgetRules.CanLure(Zombie(0f, kind: ZombieKind.HiveMother)).ShouldBeFalse();
    }

    [Test]
    public void ALureIsMeasuredFromTheNoiseNotFromTheOrigin()
    {
        GadgetRules.Lured([Zombie(900f), Zombie(1500f)], new Vector2(1000f, 0f), 200f).ShouldBe(new[] { 0 });
    }

    [Test]
    public void AFlareDazzlesEveryoneWithin160PixelsButStalkersAreDrawnToIt()
    {
        Vector2 flare = new(500f, 0f);
        GadgetRules.Dazzled(Zombie(600f, ZombieState.Chase), flare).ShouldBeTrue();
        GadgetRules.Dazzled(Zombie(661f), flare).ShouldBeFalse();
        GadgetRules.Dazzled(Zombie(600f, elite: true), flare).ShouldBeFalse();
        GadgetRules.Dazzled(Zombie(600f, ZombieState.Dormant), flare).ShouldBeFalse();
        GadgetRules.Dazzled(Zombie(600f, kind: ZombieKind.Stalker), flare).ShouldBeFalse();
        GadgetRules.StalkerComes(Zombie(100f, kind: ZombieKind.Stalker), flare).ShouldBeTrue();
        GadgetRules.StalkerComes(Zombie(100f, ZombieState.Dormant, kind: ZombieKind.Stalker), flare).ShouldBeTrue();
        GadgetRules.StalkerComes(Zombie(100f, ZombieState.Chase, kind: ZombieKind.Stalker), flare).ShouldBeFalse();
        GadgetRules.StalkerComes(Zombie(100f), flare).ShouldBeFalse();
        GadgetRules.StalkerComes(Zombie(-100f, kind: ZombieKind.Stalker), flare).ShouldBeFalse();
        GadgetRules.FlareSeconds.ShouldBe(25f);
    }

    [Test]
    public void AThrowLandsAhead160PixelsOrBacksOffFromAWall()
    {
        GadgetRules.Landing(new Vector2(100f, 50f), true, 160f, _ => true).ShouldBe(new Vector2(260f, 50f));
        GadgetRules.Landing(new Vector2(100f, 50f), false, 160f, _ => true).ShouldBe(new Vector2(-60f, 50f));
        Vector2 wall = GadgetRules.Landing(new Vector2(100f, 50f), true, 160f, p => p.X < 190f);
        wall.X.ShouldBeLessThan(190f);
        wall.X.ShouldBeGreaterThan(150f);
        GadgetRules.Landing(new Vector2(100f, 50f), true, 160f, _ => false).ShouldBe(new Vector2(100f, 50f));
    }

    [Test]
    public void ARumourOfUntouchedRoomsNamesTheNearestBuildingWithSixUnsearchedContainers()
    {
        GadgetRules.NearestRich([new MapCandidate(1, 8, 500f), new MapCandidate(2, 5, 10f), new MapCandidate(3, 6, 300f), new MapCandidate(4, 9, 900f)]).ShouldBe(3);
        GadgetRules.NearestRich([new MapCandidate(1, 5, 10f), new MapCandidate(2, 2, 10f)]).ShouldBe(-1);
        GadgetRules.NearestRich([]).ShouldBe(-1);
    }

    [Test]
    public void OnlyTheWhistleFirecrackersFlaresAndMapsAreBagGadgets()
    {
        foreach (string id in new[] { "whistle", "firecracker", "flare", "mapfragment" })
        {
            GadgetRules.IsBagGadget(id).ShouldBeTrue(id);
            ItemCatalog.Get(id).Kind.ShouldBe(ItemKind.Gadget);
        }

        GadgetRules.IsBagGadget("radiopart").ShouldBeFalse();
        GadgetRules.IsBagGadget("lockpick").ShouldBeFalse();
        GadgetRules.IsBagGadget("bodyarmor").ShouldBeFalse();
    }

    [Test]
    public void TheGadgetSoundsExistAndDoNotClip()
    {
        foreach (string name in SoundBank.Gadgets)
        {
            SoundBank.Has(name).ShouldBeTrue(name);
            short[] samples = SoundBank.Samples(name);
            samples.Length.ShouldBeGreaterThan(SoundBank.SampleRate / 10);
            int peak = samples.Max(s => Math.Abs((int)s));
            peak.ShouldBeInRange(6000, 31999);
        }
    }

    [Test]
    public void TheTrapAndKeyItemsAreGadgetsWithIcons()
    {
        foreach (ItemDef def in ItemCatalogGadgets.All)
        {
            ItemCatalog.Get(def.Id).ShouldBeSameAs(def);
            def.Kind.ShouldBe(ItemKind.Gadget);
            ItemIcons.Icon(def.Id).Image.GetData().Any(b => b != 0).ShouldBeTrue(def.Id);
        }
    }

    [Test]
    public void SmokeThickensAtFirstAndThinsOutAtTheEnd()
    {
        PatchVisual.SmokeFade(0f, 10f).ShouldBe(0f);
        PatchVisual.SmokeFade(0.2f, 10f).ShouldBeGreaterThan(0f);
        PatchVisual.SmokeFade(2f, 10f).ShouldBeGreaterThan(PatchVisual.SmokeFade(9f, 10f));
        PatchVisual.SmokeFade(10f, 10f).ShouldBe(0f);
    }
}
