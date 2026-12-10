namespace Markwardt.ZombieSurvival;

public class SaveRoundTripTests(Node testScene) : TestClass(testScene)
{
    private static readonly JsonSerializerOptions options = new() { WriteIndented = false, IncludeFields = false };

    private static T Again<T>(T value)
        => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value, options), options)!;

    [Test]
    public void ADogWithEveryCommandSurvivesTheJsonRoundTripAndABaseDogFollows()
    {
        DogRoster roster = new();
        roster.Adopt(1, DogBreed.Mutt, "Rex", "Ann", true).ShouldNotBeNull();
        roster.Adopt(2, DogBreed.Mutt, "Bo", "Bea", true).ShouldNotBeNull();
        roster.Adopt(3, DogBreed.Mutt, "Cy", "Bea", true)!.AtBase.ShouldBeTrue();
        roster.Command(1, "Ann", DogCommand.Guard).ShouldBeTrue();
        roster.Command(2, "Bea", DogCommand.Fetch).ShouldBeTrue();

        DogRoster loaded = new();
        loaded.Load(Again(roster.ToData()));
        loaded.Find(1)!.Command.ShouldBe(DogCommand.Guard);
        loaded.Find(2)!.Command.ShouldBe(DogCommand.Fetch);
        loaded.EverAdopted.ShouldBe(3);
        loaded.Find(3)!.AtBase.ShouldBeTrue();

        roster.SendToBase(1, true).ShouldBeTrue();
        DogRoster again = new();
        again.Load(Again(roster.ToData()));
        again.Find(1)!.AtBase.ShouldBeTrue();
        again.Find(1)!.Command.ShouldBe(DogCommand.Follow);
        again.Find(2)!.Command.ShouldBe(DogCommand.Fetch);
    }

    [Test]
    public void PetsFollowingAndAtTheBaseSurviveTheSaveAndOldSavesHaveNone()
    {
        PetRoster roster = new();
        roster.Add(1, PetSpecies.Cat, 4, "Tuxedo", "Ann", true);
        roster.Add(2, PetSpecies.Canary, 1, "Sunny", "Ann", true);
        roster.SendHome(2, "Ann", true).ShouldBeTrue();
        SaveData saved = Again(new SaveData { Name = "pets", Pets = roster.ToData() });
        PetRoster loaded = new();
        loaded.Load(saved.Pets);
        loaded.Find(1)!.Owner.ShouldBe("Ann");
        loaded.Find(1)!.Variant.ShouldBe(4);
        loaded.Find(2)!.AtBase.ShouldBeTrue();
        loaded.FollowingCount("Ann").ShouldBe(1);
        loaded.BaseCount.ShouldBe(1);
        JsonSerializer.Deserialize<SaveData>("{\"Name\":\"old\"}", options)!.Pets.Members.ShouldBeEmpty();
    }

    [Test]
    public void ABedrollAndTheBarterLogAndTheMarketComeBackAsTheyWereSaved()
    {
        BedrollSave? bedroll = Again(new BedrollSave { Zone = 3, X = 120.5f, Y = 88f });
        bedroll.Zone.ShouldBe(3);
        bedroll.X.ShouldBe(120.5f);
        BedrollRules.ToSave(null).ShouldBeNull();

        BarterLog log = new();
        log.Add(new BarterEntry(4, "Marta", "bandage", 2, [new TradeStack("scrap", 3), new TradeStack("cloth", 1)]));
        log.Add(new BarterEntry(5, "Marta", "medkit", 1, [new TradeStack("fuel", 1)]));
        BarterLog back = new();
        back.Load(Again(log.ToData()));
        back.Total.ShouldBe(2);
        back.Lines().ShouldBe(log.Lines());

        MarketMemory market = new();
        market.Note("scrap", 6, 2, 3);
        MarketMemory marketBack = new();
        marketBack.Load(Again(market.ToData()));
        marketBack.Bought("scrap", 3).ShouldBe(6);
        marketBack.Sold("scrap", 3).ShouldBe(2);
    }

    [Test]
    public void SkillsDialogueRumoursAndDiscoveryRoundTripThroughJson()
    {
        SkillSet skills = new();
        skills.Add(SkillKind.Melee, 150);
        skills.Add(SkillKind.Marksmanship, 90);
        skills.Add(SkillKind.Mechanics, 45);
        SkillSet skillsBack = new();
        skillsBack.Load(Again(skills.ToData()));
        foreach (SkillKind kind in Enum.GetValues<SkillKind>())
        {
            skillsBack.Xp(kind).ShouldBe(skills.Xp(kind), kind.ToString());
        }

        DialogueState dialogue = new();
        dialogue.Talk(5);
        dialogue.AddTrust(5, 2);
        dialogue.SetFlag("helped.marta");
        dialogue.Use("5.rest", 7);
        DialogueState dialogueBack = new();
        dialogueBack.Load(Again(dialogue.ToData()));
        dialogueBack.Talked(5).ShouldBe(1);
        dialogueBack.Trust(5).ShouldBe(2);
        dialogueBack.Flags.ShouldContain("helped.marta");
        dialogueBack.Used("5.rest", 7).ShouldBe(1);

        Discovery discovery = new();
        discovery.Raise(DiscoveryFlag.Everything);
        discovery.SeeItem("bandage");
        Discovery discoveryBack = new();
        discoveryBack.Load(Again(discovery.ToData()));
        discoveryBack.HasSeen("bandage").ShouldBeTrue();
        discoveryBack.Has(DiscoveryFlag.Everything).ShouldBeFalse();
    }

    [Test]
    public void TheWholeSaveRoundTripsWithEveryNewestFieldFilled()
    {
        DogRoster dogs = new();
        dogs.Adopt(7, DogBreed.Mutt, "Rex", "Ann", true);
        dogs.Command(7, "Ann", DogCommand.Guard);
        SaveData save = new()
        {
            Name = "Ann",
            Seed = 12345,
            Dogs = dogs.ToData(),
            Living = new LivingData { Market = [["scrap", "3", "1", "2"]], Legendary = ["x"], Counters = new Dictionary<string, int> { ["a"] = 4 }, RaidTypes = ["Standard"] },
            Players = new Dictionary<string, PlayerSave>
            {
                ["Ann"] = new PlayerSave
                {
                    Sick = 12f,
                    Respawn = BedrollRules.RespawnMarker,
                    Bedroll = new BedrollSave { Zone = 2, X = 10f, Y = 20f },
                    Barter = new BarterData { Total = 3, Entries = [new BarterEntry(2, "Marta", "bandage", 1, [new TradeStack("scrap", 2)])] },
                    Skills = new Dictionary<string, int> { ["Mechanics"] = 40 },
                    Heard = [new HeardRumor { Key = "loot", Place = 4, Label = "x" }],
                    Discovery = new DiscoveryData { Flags = ["Crafting"], Items = ["bandage"] },
                    Locations = new LocationData { Known = ["Source:Food", "Place:3"], Tracked = "Source:Food", Archived = ["Place:3"] },
                },
            },
        };

        string first = JsonSerializer.Serialize(save, options);
        SaveData back = JsonSerializer.Deserialize<SaveData>(first, options)!;
        JsonSerializer.Serialize(back, options).ShouldBe(first);
        back.Players["Ann"].Bedroll!.X.ShouldBe(10f);
        back.Players["Ann"].Barter!.Entries[0].Paid[0].Count.ShouldBe(2);
        back.Players["Ann"].Respawn.ShouldBe(BedrollRules.RespawnMarker);
        back.Players["Ann"].Locations!.Archived.ShouldBe(["Place:3"]);
        back.Dogs.Members[0].Command.ShouldBe(nameof(DogCommand.Guard));
    }

    [Test]
    public void AnOldSaveWithNoNewFieldsStillLoadsWithSafeDefaults()
    {
        SaveData old = JsonSerializer.Deserialize<SaveData>("{\"Version\":1,\"Name\":\"Old\",\"Seed\":4,\"Players\":{\"Old\":{\"Health\":80}}}", options)!;
        old.Dogs.Members.ShouldBeEmpty();
        old.Living.Counters.ShouldBeEmpty();
        old.Players["Old"].Bedroll.ShouldBeNull();
        old.Players["Old"].Barter.ShouldBeNull();
        old.Players["Old"].Discovery.ShouldBeNull();
        old.Players["Old"].Locations.ShouldBeNull();
        JsonSerializer.Deserialize<PlayerSave>("{\"Locations\":{\"Known\":[\"Place:3\"]}}", options)!.Locations!.Archived.ShouldBeEmpty();
        DogRoster roster = new();
        roster.Load(JsonSerializer.Deserialize<DogData>("{\"Members\":[{\"Id\":3,\"Name\":\"Rex\",\"Owner\":\"Ann\"}]}", options)!);
        roster.Find(3)!.Command.ShouldBe(DogCommand.Follow);
    }

    [Test]
    public void EachGameKeepsItsOwnCharacterForItsPlayers()
    {
        string look = new SurvivorLook { Female = true, HairStyle = 3, Shirt = 8, Beard = 0, Pack = 4 }.Encode();
        SaveData save = new() { Name = "Ada", Players = new Dictionary<string, PlayerSave> { ["Ada"] = new() { Look = look } } };
        SurvivorLook.Decode(Again(save).Players["Ada"].Look!).Encode().ShouldBe(look);
        JsonSerializer.Deserialize<PlayerSave>("{\"Health\":80}", options)!.Look.ShouldBeNull();

        PlayerSave before = save.Players["Ada"];
        PlayerSave.Departed(before, null, [], [], 90f, -1, Vector2.Zero, -1).Look.ShouldBe(look);
        string other = new SurvivorLook { Shirt = 2 }.Encode();
        PlayerSave.Departed(before, null, [], [], 90f, -1, Vector2.Zero, -1, look: other).Look.ShouldBe(other);
    }

    [Test]
    public void ThePartlyUsedTankOfACarIsKeptWithItsDriver()
    {
        PlayerSave driver = new() { Fuel = 150f };
        Again(new SaveData { Players = new Dictionary<string, PlayerSave> { ["Ada"] = driver } }).Players["Ada"].Fuel.ShouldBe(150f);
        PlayerSave.Departed(driver, null, [], [], 90f, -1, Vector2.Zero, -1, fuel: 40f).Fuel.ShouldBe(40f);
        JsonSerializer.Deserialize<PlayerSave>("{\"Health\":80}", options)!.Fuel.ShouldBe(0f);

        // Of a client the host knows only the gauge stage, which must read back unchanged.
        for (int stage = 0; stage <= FuelGauge.MaxStage; stage++)
        {
            FuelGauge.Stage(FuelGauge.Seconds(stage)).ShouldBe(stage);
        }
    }

    [Test]
    public void StrangersCarryNoSavedStateAndTheirEncodingSurvivesAJoin()
    {
        StrangerSpot spot = StrangerPlan.Make(4, StrangerPlan.IdBase + 5, 1, new Vector2(100f, 200f), true);
        List<StrangerSpot> back = StrangerPlan.Decode(StrangerPlan.Encode([spot]), 4);
        back.Count.ShouldBe(1);
        back[0].ShouldBe(spot);
    }

    [Test]
    public void TheNinthRoundItemsKindsAndSurvivorsSurviveTheJsonRoundTrip()
    {
        ProgressStats stats = new();
        stats.AddKill(ZombieKind.Swarmer);
        stats.AddKill(ZombieKind.Miasma);
        stats.AddKill(ZombieKind.Juggernaut);
        ProgressStats loaded = new();
        loaded.Load(Again(stats.ToData()));
        loaded.KindKills[ZombieKind.Swarmer].ShouldBe(1);
        loaded.KindKills[ZombieKind.Miasma].ShouldBe(1);
        loaded.KindKills[ZombieKind.Juggernaut].ShouldBe(1);

        InventoryData bag = new() { Slots = [.. ItemCatalogNinth.All.Take(12).Select(i => ItemStack.Create(i.Id, 1))] };
        InventoryData back = Again(bag);
        back.Slots.Select(i => i!.Id).ShouldBe(bag.Slots.Select(i => i!.Id));

        SurvivorData data = new() { Members = [new SurvivorMember { Id = 3, Name = "Ann", Missed = 2, Personality = "Sociable" }, new SurvivorMember { Id = 4, Name = "Bo" }] };
        SurvivorRoster roster = new(new CampaignState(new Dictionary<SourceKind, int>(), id => new Vector2(id * 100f, 0f)));
        roster.Load(Again(data));
        roster.Find(3)!.Missed.ShouldBe(2);
        RelationRules.Between(4, 3, TemperamentRules.Of("Sociable"), 4, Temperament.Even).ShouldBe(RelationRules.Between(4, 4, Temperament.Even, 3, TemperamentRules.Of("Sociable")));
    }

    [Test]
    public void TestRunsKeepTheirSavesAndSettingsApartFromThePlayers()
    {
        UserFiles.Saves.ShouldBe("user://automation/saves");
        UserFiles.Settings.ShouldBe("user://automation/settings.json");
    }
}
