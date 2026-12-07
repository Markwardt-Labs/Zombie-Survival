namespace Markwardt.ZombieSurvival;

public class ManorTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void UpgradesNeedMaterialsAndRequirements()
    {
        ManorState manor = new();
        ManorUpgradeInfo gate = ManorState.Catalog.First(i => i.Upgrade == ManorUpgrade.GateReinforced);
        ManorUpgradeInfo fortified = ManorState.Catalog.First(i => i.Upgrade == ManorUpgrade.GateFortified);
        manor.CanBuy(gate).ShouldBeFalse();
        foreach (KeyValuePair<string, int> cost in gate.Cost.Concat(fortified.Cost))
        {
            manor.Deposit(cost.Key, cost.Value);
        }

        manor.CanBuy(fortified).ShouldBeFalse();
        manor.Buy(gate).ShouldBeTrue();
        manor.GateLevel.ShouldBe(1);
        manor.MaxGateHealth.ShouldBeGreaterThan(300f);
        manor.CanBuy(fortified).ShouldBeTrue();
    }

    [Test]
    public void GateBreaksAndWallsSoftenBlows()
    {
        ManorState plain = new();
        ManorState walled = new();
        walled.Upgrades.Add(ManorUpgrade.WallSpiked);
        walled.Upgrades.Add(ManorUpgrade.WallBarricaded);
        plain.HitGate(50);
        walled.HitGate(50);
        walled.GateHealth.ShouldBeGreaterThan(plain.GateHealth);
        while (!plain.GateBroken)
        {
            plain.HitGate(50);
        }

        plain.GateBroken.ShouldBeTrue();
    }

    [Test]
    public void StateRoundTripsThroughTheNetworkForm()
    {
        ManorState a = new() { Reached = true };
        a.Upgrades.Add(ManorUpgrade.Garden);
        a.Deposit("planks", 7);
        ManorState b = new();
        b.Apply(a.Serialize());
        b.Reached.ShouldBeTrue();
        b.Upgrades.ShouldContain(ManorUpgrade.Garden);
        b.Stash["planks"].ShouldBe(7);
    }

    [Test]
    public void DoorsBreakAndCanBeBarricaded()
    {
        DoorState door = new(100);
        door.AddBarricade().ShouldBeTrue();
        door.MaxHealth.ShouldBeGreaterThan(150f);
        door.Hit(door.Health).ShouldBeTrue();
        door.Broken.ShouldBeTrue();
        door.Repair();
        door.Broken.ShouldBeFalse();
        DoorState loaded = new(100);
        loaded.Load(door.ToSave());
        loaded.Barricade.ShouldBe(1);
    }

    [Test]
    public void ShutDoorsBlockZombiesUntilOpenedOrBroken()
    {
        DoorState door = new(100);
        door.Passable.ShouldBeFalse();
        door.Open = true;
        door.Passable.ShouldBeTrue();
        door.Open = false;
        door.Hit(200);
        door.Passable.ShouldBeTrue();
        DoorState loaded = new(100);
        loaded.Load(new DoorSave { Health = 50, Barricade = 1, Open = true });
        loaded.Open.ShouldBeTrue();
        loaded.ToSave().Open.ShouldBeTrue();
    }

    [Test]
    public void SaveDataRoundTripsThroughJson()
    {
        SaveData data = new()
        {
            Name = "A",
            Seed = 9,
            Upgrades = ["Garden"],
            Stash = new() { ["nails"] = 3 },
            Doors = new() { [4] = new DoorSave { Health = 20, Barricade = 2 } },
            Players = new() { ["A"] = new PlayerSave { Health = 55 } },
        };
        SaveData? loaded = JsonSerializer.Deserialize<SaveData>(JsonSerializer.Serialize(data));
        loaded.ShouldNotBeNull();
        loaded.Doors[4].Barricade.ShouldBe(2);
        loaded.Players["A"].Health.ShouldBe(55f);
        loaded.Stash["nails"].ShouldBe(3);
    }
}
