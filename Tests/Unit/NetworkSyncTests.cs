namespace Markwardt.ZombieSurvival;

public class NetworkSyncTests(Node testScene) : TestClass(testScene)
{
    private static CampaignState Campaign(params Vector2[] points)
        => new(new Dictionary<SourceKind, int> { [SourceKind.Food] = 3 }, id => points[id]);

    private static WelcomeData FullWelcome()
    {
        float step = CampaignState.OutpostRange - 50f;
        CampaignState campaign = Campaign(new Vector2(0, 0), new Vector2(step, 0), new Vector2(step * 2f, 0), new Vector2(step * 3f, 0));
        campaign.SetBase(0);
        campaign.AddOutpost(1);
        campaign.AddOutpost(2);
        campaign.AddOutpost(3);
        return new WelcomeData
        {
            Seed = 424242,
            Manor = "{\"reached\":true}",
            Searched = ["3:0", "3:1", "12:4", SecretRooms.Key(9), SecretRooms.Key(31), SafehouseRules.CacheKey(7, 2)],
            Doors = new Dictionary<int, DoorSave> { [5] = new() { Health = 33f, Barricade = 2, Open = true, BraceProp = 4, BraceSide = 1, WreckedProp = 6 } },
            Roster = [["12", "Other", "look", "1"]],
            Player = new PlayerSave { Locations = new LocationData { Known = ["Source:Food", "Place:3"], Pity = 2f, Tracked = "Place:3", Archived = ["Source:Food"] }, Respawn = 17, Zone = 3, X = 40f, Y = 280f, Inventory = new InventoryData { Slots = [new ItemStack { Id = "pistol", Loaded = 7 }, null, new ItemStack { Id = "ammo_9mm", Count = 20 }] } },
            Phase = 2,
            Hour = 13.5f,
            Cleared = [4, 8],
            ClearedRubble = [2, 3],
            Campaign = campaign.ToData(),
            Sites = [new EventSiteSync { Id = 3, Kind = 1, Zone = 2, X = 100f, Y = 280f, Prop = "crate", Seed = 77, Age = 61.5f, Opened = true }],
            Difficulty = 3,
            Progress = new ProgressSync { Achievements = ["first_blood"] },
        };
    }

    [Test]
    public void TheWelcomeCarriesTheSearchedSetWithStashesLocksAndCachesThroughJson()
    {
        WelcomeData welcome = FullWelcome();
        WelcomeData back = WelcomeData.FromJson(welcome.ToJson()).ShouldNotBeNull();
        back.Seed.ShouldBe(424242);
        back.Searched.ShouldBe(welcome.Searched);
        back.Searched.ShouldContain(SecretRooms.Key(9));
        back.Searched.ShouldContain(SafehouseRules.CacheKey(7, 2));
        back.Difficulty.ShouldBe(3);
        back.Phase.ShouldBe(2);
        back.Hour.ShouldBe(13.5f);
        back.Cleared.ShouldBe([4, 8]);
        back.ClearedRubble.ShouldBe([2, 3]);
        back.Roster.Single().ShouldBe(["12", "Other", "look", "1"]);
    }

    [Test]
    public void TheWelcomeCarriesTheCampaignOutpostsAndDoors()
    {
        WelcomeData back = WelcomeData.FromJson(FullWelcome().ToJson()).ShouldNotBeNull();
        back.Campaign.Base.ShouldBe(0);
        back.Campaign.Outposts.ShouldBe([1, 2, 3]);
        CampaignState joined = Campaign(new Vector2(0, 0), new Vector2(1, 0), new Vector2(2, 0), new Vector2(3, 0));
        joined.Load(back.Campaign, 4);
        joined.Base.ShouldBe(0);
        joined.Outposts.Order().ShouldBe([1, 2, 3]);
        DoorSave door = back.Doors[5];
        door.Health.ShouldBe(33f);
        door.Barricade.ShouldBe(2);
        door.Open.ShouldBeTrue();
        door.BraceProp.ShouldBe(4);
        door.WreckedProp.ShouldBe(6);
    }

    [Test]
    public void TheWelcomeCarriesTheWorldEventSitesWithTheirAgeAndOpenedFlag()
    {
        EventSiteSync site = WelcomeData.FromJson(FullWelcome().ToJson())!.Sites.Single();
        site.Id.ShouldBe(3);
        site.Kind.ShouldBe(1);
        site.Zone.ShouldBe(2);
        site.Age.ShouldBe(61.5f);
        site.Opened.ShouldBeTrue();
        site.Prop.ShouldBe("crate");
        site.Seed.ShouldBe(77);
    }

    [Test]
    public void TheWelcomeKeepsTheSavedProfileOfARejoiningPlayerIncludingTheMagazine()
    {
        PlayerSave save = WelcomeData.FromJson(FullWelcome().ToJson())!.Player.ShouldNotBeNull();
        save.Respawn.ShouldBe(17);
        save.Zone.ShouldBe(3);
        save.Inventory.Slots[0]!.Id.ShouldBe("pistol");
        save.Inventory.Slots[0]!.Loaded.ShouldBe(7);
        save.Inventory.Slots[1].ShouldBeNull();
        save.Inventory.Slots[2]!.Count.ShouldBe(20);
        save.Locations!.Known.ShouldBe(["Source:Food", "Place:3"]);
        save.Locations.Tracked.ShouldBe("Place:3");
        save.Locations.Pity.ShouldBe(2f);
        save.Locations.Archived.ShouldBe(["Source:Food"]);
    }

    [Test]
    public void AWelcomeFromAnOlderHostWithMissingFieldsStillReadsWithDefaults()
    {
        WelcomeData back = WelcomeData.FromJson("{\"Seed\":9}").ShouldNotBeNull();
        back.Seed.ShouldBe(9);
        back.Searched.ShouldBeEmpty();
        back.Sites.ShouldBeEmpty();
        back.Campaign.Base.ShouldBe(-1);
        back.Difficulty.ShouldBe(1);
        back.Progress.ShouldBeNull();
    }

    [Test]
    public void SecretKeysAndContainerKeysNeverCollideInTheSearchedSet()
    {
        HashSet<string> keys = [];
        for (int i = 0; i < 200; i++)
        {
            keys.Add(SecretRooms.Key(i)).ShouldBeTrue();
            keys.Add(SafehouseRules.CacheKey(i, i % 5)).ShouldBeTrue();
        }

        keys.Count(k => k.StartsWith("secret:", StringComparison.Ordinal)).ShouldBe(200);
        keys.Where(k => !k.StartsWith("secret:", StringComparison.Ordinal)).All(k => k.Split(':').Length == 2 && int.TryParse(k.Split(':')[0], out _)).ShouldBeTrue();
    }

    [Test]
    public void TrapsSurviveTheJoinSnapshotAndASprungOneIsLeftOut()
    {
        TrapRoster host = new();
        TrapState bear = host.Place(TrapKind.Bear, 3, new Vector2(100.4f, 280f), 55)!;
        TrapState wire = host.Place(TrapKind.Tripwire, 3, new Vector2(200f, 282f), 55)!;
        TrapState alarm = host.Place(TrapKind.Noise, 2, new Vector2(40f, 270f), 77)!;
        wire.Sprung = true;
        TrapRoster joined = new();
        joined.Load(host.Serialize());
        joined.All.Select(t => t.Id).Order().ShouldBe([bear.Id, alarm.Id]);
        joined.Find(bear.Id)!.Owner.ShouldBe(55);
        joined.Find(bear.Id)!.Position.X.ShouldBe(100f);
        joined.Find(alarm.Id)!.Timer.ShouldBe(TrapRules.NoiseSeconds, 0.11f);
        joined.CountOf(55).ShouldBe(1);
    }

    [Test]
    public void AMirroredTrapWithAKnownIdIsIgnoredAndNewIdsStayAboveIt()
    {
        TrapRoster client = new();
        client.Mirror(new TrapState { Id = 8, Kind = TrapKind.Spike, Zone = 1, Position = Vector2.Zero, Owner = 2 });
        client.Mirror(new TrapState { Id = 8, Kind = TrapKind.Bear, Zone = 1, Position = Vector2.One, Owner = 3 });
        client.All.Count.ShouldBe(1);
        client.Find(8)!.Kind.ShouldBe(TrapKind.Spike);
        client.Place(TrapKind.Bear, 1, Vector2.Zero, 2)!.Id.ShouldBeGreaterThan(8);
    }

    [Test]
    public void ABearTrapAndASpikeTrapAreSpentWhenTheySpringButATripwireRearms()
    {
        TrapRules.EffectOf(TrapKind.Bear).Breaks.ShouldBeTrue();
        TrapRules.EffectOf(TrapKind.Spike).Breaks.ShouldBeTrue();
        TrapRules.EffectOf(TrapKind.Tripwire).Breaks.ShouldBeFalse();
        TrapRules.CanPlace(TrapRules.MaxPerPlayer - 1).ShouldBeTrue();
        TrapRules.CanPlace(TrapRules.MaxPerPlayer).ShouldBeFalse();
    }

    [Test]
    public void TheTraderVisitKeepsItsStockAndOffersThroughTheNetworkJson()
    {
        TradeVisit visit = new()
        {
            Id = 4,
            Zone = 2,
            X = 1900f,
            Y = 280f,
            Name = "Marta",
            Left = 120f,
            Offers = [new TradeOffer { Ask = [new TradeStack("beans", 3), new TradeStack("water", 2)], Give = new TradeStack("bandage", 2), Stock = 2 }, new TradeOffer { Ask = [new TradeStack("gears", 4)], Give = new TradeStack("medkit", 1), Stock = 0, Special = true }],
        };
        visit.Offers[0].Stock--;
        TradeVisit back = TradeVisit.FromJson(visit.ToJson()).ShouldNotBeNull();
        back.Id.ShouldBe(4);
        back.Position.ShouldBe(new Vector2(1900f, 280f));
        back.Offers.Select(o => o.Stock).ShouldBe([1, 0]);
        back.Offers[0].Ask.ShouldBe([new TradeStack("beans", 3), new TradeStack("water", 2)]);
        back.Offers[1].Special.ShouldBeTrue();
        TradeVisit.FromJson(string.Empty).ShouldBeNull();
    }

    [Test]
    public void CampfiresRoundTripAndABadTextGivesNoFires()
    {
        List<Campfire> fires = [new Campfire { Id = 1, Zone = 3, X = 20f, Y = 280f, Left = 300f }, new Campfire { Id = 2, Zone = 1, X = 900f, Y = 270f, Left = 12.5f }];
        List<Campfire> back = Campfire.FromJson(Campfire.ToJson(fires));
        back.Select(f => (f.Id, f.Zone, f.Position, f.Left)).ShouldBe(fires.Select(f => (f.Id, f.Zone, f.Position, f.Left)));
        Campfire.FromJson("not json").ShouldBeEmpty();
        Campfire.FromJson(string.Empty).ShouldBeEmpty();
    }

    [Test]
    public void ARangedShotTravelsAsItsItemIdAndModsAndTheMagazineIsNotPartOfIt()
    {
        ItemStack gun = new() { Id = "pistol", Loaded = 4, Mods = $"{ModRules.Suppressor},{ModRules.Scope}" };
        (string id, string mods) = ModRules.Split(ModRules.Encode(gun));
        id.ShouldBe("pistol");
        ModRules.Has(mods, ModRules.Suppressor).ShouldBeTrue();
        ModRules.Has(mods, ModRules.Scope).ShouldBeTrue();
        (string plain, string none) = ModRules.Split(ModRules.Encode(new ItemStack { Id = "crossbow" }));
        plain.ShouldBe("crossbow");
        none.ShouldBeEmpty();
        RangedRules.Of("pistol").ShouldNotBeNull();
        RangedRules.Of("not_a_gun").ShouldBeNull();
    }

    [Test]
    public void EveryStoryBeatIdSurvivesTheCommaListOfTheLateJoinMessage()
    {
        List<string> ids = StoryCatalog.All.Select(b => b.Id).ToList();
        ids.ShouldBe(ids.Distinct().ToList());
        ids.ShouldAllBe(id => id.Length > 0 && !id.Contains(','));
        string wire = string.Join(',', ids.Order());
        wire.Split(',', StringSplitOptions.RemoveEmptyEntries).Order().ShouldBe(ids.Order());
    }

    [Test]
    public void TheSurvivorRosterAndPartyLeadersSurviveTheWelcome()
    {
        SurvivorMember member = new() { Id = 5, Name = "Sam", Trade = SurvivorTrade.Soldier, Personality = "calm", Look = "look", Role = SurvivorRole.Party, Outpost = -1, Leader = "Other" };
        SurvivorData data = new() { Members = [member], Recruited = [5, 9] };
        SurvivorData back = JsonSerializer.Deserialize<SurvivorData>(JsonSerializer.Serialize(data))!;
        back.Members.Single().Role.ShouldBe(SurvivorRole.Party);
        back.Members.Single().Leader.ShouldBe("Other");
        back.Recruited.ShouldBe([5, 9]);
    }

    [Test]
    public void TheDigestHashIgnoresOrderAndSeesAnyChange()
    {
        GameWorld.DebugHash(["a", "b", "c"]).ShouldBe(GameWorld.DebugHash(["c", "a", "b"]));
        GameWorld.DebugHash(["a", "b", "c"]).ShouldNotBe(GameWorld.DebugHash(["a", "b", "d"]));
        GameWorld.DebugHash(["ab", "c"]).ShouldNotBe(GameWorld.DebugHash(["a", "bc"]));
    }

    [Test]
    public void AClientWhoLeavesWithoutChangingTheirBagKeepsTheBagTheyJoinedWith()
    {
        PlayerSave joined = new() { Inventory = new InventoryData { Slots = [new ItemStack { Id = "pistol", Loaded = 6 }] }, Sick = 12f, Tracking = "Food", Respawn = 4 };
        PlayerSave kept = PlayerSave.Departed(joined, null, new Dictionary<string, int> { ["Melee"] = 5 }, [], 100f, 2, new Vector2(10f, 20f), 4);
        kept.Inventory.Slots.Single()!.Loaded.ShouldBe(6);
        kept.Sick.ShouldBe(12f);
        kept.Tracking.ShouldBe("Food");
        kept.Skills["Melee"].ShouldBe(5);
        kept.Zone.ShouldBe(2);
        kept.Respawn.ShouldBe(4);
    }

    [Test]
    public void AClientWhoLeavesAfterChangingTheirBagKeepsTheNewestBagAndHurtPlayersWakeWithAtLeastFortyHealth()
    {
        PlayerSave joined = new() { Inventory = new InventoryData { Slots = [new ItemStack { Id = "pistol" }] } };
        InventoryData latest = new() { Slots = [null, new ItemStack { Id = "bandage", Count = 3 }] };
        PlayerSave kept = PlayerSave.Departed(joined, latest, [], [], 12f, 0, Vector2.Zero, -1);
        kept.Inventory.Slots[1]!.Id.ShouldBe("bandage");
        kept.Health.ShouldBe(40f);
        PlayerSave fresh = PlayerSave.Departed(null, null, [], [], 100f, 0, Vector2.Zero, -1);
        fresh.Inventory.Slots.ShouldBeEmpty();
    }
}
