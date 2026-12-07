namespace Markwardt.ZombieSurvival;

public class TrapTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EachTrapItemPlacesItsOwnKindAndNoOtherItemDoes()
    {
        foreach (TrapKind kind in Enum.GetValues<TrapKind>())
        {
            string item = TrapRules.ItemOf(kind);
            ItemCatalog.Exists(item).ShouldBeTrue(item);
            TrapRules.KindOf(item).ShouldBe(kind);
        }

        TrapRules.KindOf("flare").ShouldBeNull();
        TrapRules.KindOf("bat").ShouldBeNull();
    }

    [Test]
    public void APlayerCanHaveSixTrapsOutAndTheSeventhIsRefused()
    {
        TrapRoster roster = new();
        for (int i = 0; i < 6; i++)
        {
            roster.Place(TrapKind.Bear, 1, new Vector2(i * 30f, 100f), 5).ShouldNotBeNull();
        }

        roster.Place(TrapKind.Spike, 1, Vector2.Zero, 5).ShouldBeNull();
        roster.CountOf(5).ShouldBe(6);
        roster.Place(TrapKind.Spike, 1, Vector2.Zero, 6).ShouldNotBeNull();
        roster.Remove(roster.All.First(t => t.Owner == 5).Id).ShouldBeTrue();
        roster.Place(TrapKind.Spike, 1, Vector2.Zero, 5).ShouldNotBeNull();
        TrapRules.MaxPerPlayer.ShouldBe(6);
        TrapRules.CanPlace(5).ShouldBeTrue();
        TrapRules.CanPlace(6).ShouldBeFalse();
    }

    [Test]
    public void ABearTrapRootsFor5SecondsAndBitesFor25AndASpikeTrapHurtsOnceFor40AndBreaks()
    {
        TrapEffect bear = TrapRules.EffectOf(TrapKind.Bear);
        bear.Damage.ShouldBe(25f);
        bear.RootSeconds.ShouldBe(5f);
        bear.Breaks.ShouldBeTrue();
        TrapEffect spike = TrapRules.EffectOf(TrapKind.Spike);
        spike.Damage.ShouldBe(40f);
        spike.RootSeconds.ShouldBe(0f);
        spike.Breaks.ShouldBeTrue();
        TrapRules.EffectOf(TrapKind.Tripwire).Damage.ShouldBe(0f);
        TrapRules.EffectOf(TrapKind.Noise).Damage.ShouldBe(0f);
        TrapRules.NoiseSeconds.ShouldBe(20f);
    }

    [Test]
    public void AZombieSetsATrapOffOnlyByWalkingOverItAndAnAlarmIsNeverSteppedOn()
    {
        Vector2 trap = new(200f, 100f);
        TrapRules.Triggers(TrapKind.Bear, trap, new Vector2(210f, 105f), ZombieKind.Walker, ZombieState.Chase).ShouldBeTrue();
        TrapRules.Triggers(TrapKind.Bear, trap, new Vector2(215f, 100f), ZombieKind.Walker, ZombieState.Wander).ShouldBeFalse();
        TrapRules.Triggers(TrapKind.Bear, trap, new Vector2(200f, 111f), ZombieKind.Walker, ZombieState.Wander).ShouldBeFalse();
        TrapRules.Triggers(TrapKind.Bear, trap, trap, ZombieKind.Walker, ZombieState.Dead).ShouldBeFalse();
        TrapRules.Triggers(TrapKind.Bear, trap, trap, ZombieKind.Walker, ZombieState.Dormant).ShouldBeFalse();
        TrapRules.Triggers(TrapKind.Bear, trap, trap, ZombieKind.HiveMother, ZombieState.Wander).ShouldBeFalse();
        TrapRules.Triggers(TrapKind.Noise, trap, trap, ZombieKind.Walker, ZombieState.Wander).ShouldBeFalse();
        TrapRules.Triggers(TrapKind.Tripwire, trap, trap, ZombieKind.Runner, ZombieState.Wander).ShouldBeTrue();
        TrapRules.Triggers(TrapKind.Spike, trap, trap, ZombieKind.Brute, ZombieState.Attack).ShouldBeTrue();
    }

    [Test]
    public void TrapsGoOnTheStreetAndInRoomsOnly()
    {
        TrapRules.CanPlaceIn(ZoneKind.Street).ShouldBeTrue();
        TrapRules.CanPlaceIn(ZoneKind.Room).ShouldBeTrue();
        TrapRules.CanPlaceIn(ZoneKind.Yard).ShouldBeFalse();
        TrapRules.CanPlaceIn(ZoneKind.Tunnel).ShouldBeFalse();
    }

    [Test]
    public void OnlyTheOwnerPicksAnUnsprungTrapUpFromCloseBy()
    {
        TrapRoster roster = new();
        TrapState mine = roster.Place(TrapKind.Bear, 2, new Vector2(100f, 100f), 7)!;
        roster.Place(TrapKind.Spike, 2, new Vector2(100f, 100f), 8);
        roster.PickableNear(7, 2, new Vector2(110f, 100f)).ShouldBe(mine);
        roster.PickableNear(8, 2, new Vector2(110f, 100f))!.Owner.ShouldBe(8);
        roster.PickableNear(9, 2, new Vector2(110f, 100f)).ShouldBeNull();
        roster.PickableNear(7, 3, new Vector2(110f, 100f)).ShouldBeNull();
        roster.PickableNear(7, 2, new Vector2(140f, 100f)).ShouldBeNull();
        mine.Sprung = true;
        roster.PickableNear(7, 2, new Vector2(110f, 100f)).ShouldBeNull();
    }

    [Test]
    public void TheRosterTravelsToANewPlayerAsTextAndIgnoresRepeats()
    {
        TrapRoster host = new();
        host.Place(TrapKind.Noise, 4, new Vector2(10f, 20f), 1);
        TrapState spent = host.Place(TrapKind.Bear, 4, new Vector2(50f, 60f), 2)!;
        spent.Sprung = true;
        host.Place(TrapKind.Tripwire, 5, new Vector2(70f, 80f), 2);
        TrapRoster client = new();
        client.Load(host.Serialize());
        client.Load(host.Serialize());
        client.All.Count.ShouldBe(2);
        client.All.Select(t => t.Kind).ShouldBe(new[] { TrapKind.Noise, TrapKind.Tripwire });
        client.Find(1)!.Position.ShouldBe(new Vector2(10f, 20f));
        client.Find(1)!.Timer.ShouldBe(TrapRules.NoiseSeconds, 0.2f);
        client.Place(TrapKind.Spike, 4, Vector2.Zero, 3)!.Id.ShouldBeGreaterThan(3);
        client.InZone(5).Count().ShouldBe(1);
        client.Load(string.Empty);
        client.Load("[[1,99,0,0,0,0,0]]");
        client.All.Count.ShouldBe(3);
    }

    [Test]
    public void SixRecipesMakeTheTrapsAndForcingTools()
    {
        string[] basic = ["tripwire", "noisetrap"];
        string[] stations = ["beartrap", "spiketrap", "crowbar", "hammer"];
        foreach (string id in basic)
        {
            Recipes.Find(id)!.Station.ShouldBeNull(id);
        }

        foreach (string id in stations)
        {
            string? station = Recipes.Find(id)!.Station;
            station.ShouldNotBeNull(id);
            new[] { BaseProjects.Armory, BaseProjects.Workbench }.ShouldContain(station);
        }

        Recipes.Find("spiketrap")!.Station.ShouldBe(BaseProjects.Armory);
        Recipes.Find("beartrap")!.Station.ShouldBe(BaseProjects.Workbench);
        foreach (TrapKind kind in Enum.GetValues<TrapKind>())
        {
            Recipes.Find(TrapRules.ItemOf(kind)).ShouldNotBeNull();
        }
    }
}
