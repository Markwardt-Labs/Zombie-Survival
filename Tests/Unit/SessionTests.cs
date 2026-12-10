namespace Markwardt.ZombieSurvival;

/// <summary>Joining, leaving and what a player takes with them from one session to the next.</summary>
public class SessionTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void TwoPlayersOfOneNameNeverShareAProfile()
    {
        PlayerNames.Unique("Survivor", []).ShouldBe("Survivor");
        PlayerNames.Unique("Survivor", ["Survivor"]).ShouldBe("Survivor 2");
        PlayerNames.Unique("Survivor", ["Survivor", "Survivor 2"]).ShouldBe("Survivor 3");
        PlayerNames.Unique("Anna", ["Survivor"]).ShouldBe("Anna");
        WelcomeData.FromJson(new WelcomeData { Name = "Survivor 2" }.ToJson())!.Name.ShouldBe("Survivor 2");
    }

    [Test]
    public void LeavingAHostedGameFreesItsPort()
    {
        MultiplayerApi multiplayer = TestScene.Multiplayer;
        ENetMultiplayerPeer first = new();
        int port = 0;
        for (int candidate = 28600; port == 0 && candidate < 28620; candidate++)
        {
            if (first.CreateServer(candidate, 2) == Error.Ok)
            {
                port = candidate;
            }
        }

        port.ShouldBeGreaterThan(0);
        multiplayer.MultiplayerPeer = first;
        GameWorld.GoOffline(multiplayer);
        multiplayer.MultiplayerPeer.ShouldBeOfType<OfflineMultiplayerPeer>();
        ENetMultiplayerPeer again = new();
        again.CreateServer(port, 2).ShouldBe(Error.Ok);
        again.Close();
        GC.KeepAlive(first);
    }

    [Test]
    public void StorageTakesOnlyWhatItCanGiveBackUnchanged()
    {
        Inventory bag = new();
        bag.Slots[0] = ItemStack.Create("bikehelmet");
        bag.Slots[1] = ItemStack.Create("bikehelmet") with { Durability = 5 };
        bag.Slots[2] = ItemStack.Create("flashlight") with { Durability = 0 };
        bag.Slots[3] = ItemStack.Create("scrap", 6);
        bag.Slots[4] = new ItemStack { Id = "leatherjacket" };
        bag.CountStorable("bikehelmet").ShouldBe(1);
        bag.CountStorable("flashlight").ShouldBe(0);
        bag.CountStorable("leatherjacket").ShouldBe(1);
        bag.CountStorable("scrap").ShouldBe(6);
        bag.RemoveStorable("bikehelmet", 2).ShouldBeFalse();
        bag.RemoveStorable("bikehelmet", 1).ShouldBeTrue();
        bag.Slots[0].ShouldBeNull();
        bag.Slots[1]!.Durability.ShouldBe(5);
        bag.Remove("bikehelmet", 1).ShouldBeTrue();
    }

    [Test]
    public void ASceneClearedFromTheBaseNoLongerStandsInTheWayOfWhoeverWasSavedThere()
    {
        CityMap city = CityMap.Generate(4);
        IReadOnlyList<RoomScene> plans = RoomScenes.Plan(city.Buildings, city.Zones, city.Seed, new HashSet<int>());
        RoomScenes.Apply(city.Zones, plans);
        RoomScene plan = plans.First(p => city.Zones[p.Zone].CanStand(new Vector2(p.X, p.FootY), true) == false);
        ZoneInfo floor = city.Zones[plan.Zone];
        RoomScenes.SetStowed(city.Zones, plans, floor.BuildingId, true);
        floor.CanStand(new Vector2(plan.X, plan.FootY), true).ShouldBeTrue();
    }
}
