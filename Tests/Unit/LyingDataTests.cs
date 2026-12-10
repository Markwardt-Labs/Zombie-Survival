namespace Markwardt.ZombieSurvival;

public class LyingDataTests(Node testScene) : TestClass(testScene)
{
    private static readonly JsonSerializerOptions options = new() { WriteIndented = false, IncludeFields = false };

    private static T Again<T>(T value)
        => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value, options), options)!;

    [Test]
    public void ArmedTrapsAreSavedUnderTheirOwnerWithoutSpentOnesAndBedrolls()
    {
        TrapRoster roster = new();
        TrapState wire = roster.Place(TrapKind.Tripwire, 3, new Vector2(100f, 280f), 1)!;
        wire.OwnerName = "Ann";
        wire.Timer = 4f;
        TrapState spent = roster.Place(TrapKind.Bear, 3, new Vector2(140f, 280f), 1)!;
        spent.OwnerName = "Ann";
        spent.Sprung = true;
        roster.Place(TrapKind.Bedroll, 3, new Vector2(180f, 280f), 1)!.OwnerName = "Ann";

        TrapSave kept = Again(new LyingData { Traps = roster.ToSave() }).Traps.ShouldHaveSingleItem();
        kept.Kind.ShouldBe((int)TrapKind.Tripwire);
        kept.Zone.ShouldBe(3);
        kept.X.ShouldBe(100f);
        kept.Timer.ShouldBe(4f);
        kept.Owner.ShouldBe("Ann");
    }

    [Test]
    public void ARestoredTrapGoesBackToItsOwnerUnderANewPeerNumberAndCountsAgainstTheLimit()
    {
        TrapRoster roster = new();
        TrapState trap = roster.Restore(new TrapSave { Kind = (int)TrapKind.Spike, Zone = 2, X = 50f, Y = 270f, Owner = "Bea" });
        roster.PickableNear(77, 2, trap.Position).ShouldBeNull();
        roster.Claim("Ann", 1).ShouldBeEmpty();
        roster.Claim("Bea", 77).ShouldHaveSingleItem();
        roster.CountOf(77).ShouldBe(1);
        roster.PickableNear(77, 2, trap.Position).ShouldBe(trap);
        roster.Place(TrapKind.Bear, 2, new Vector2(90f, 270f), 77)!.Id.ShouldNotBe(trap.Id);
    }

    [Test]
    public void FiresSitesAndTheHordeSurviveTheSaveAndOldSavesHaveNothingLying()
    {
        HordeSpec horde = new()
        {
            Index = 2,
            Tier = 1,
            Group = 3,
            Kind = HordeKind.Pack,
            Kinds = [ZombieKind.Runner, ZombieKind.Walker],
            Active = 2,
            Aggression = HordeAggression.AnyFloor,
            Arrival = HordeArrival.Left,
            Cohesion = HordeCohesion.Tight,
            Waves = 1,
            WaveGap = 8f,
            Lure = false,
            LureSeconds = 0f,
            HasLeader = true,
            Duration = 60f,
        };
        SaveData saved = Again(new SaveData
        {
            Lying = new LyingData
            {
                Campfires = [new Campfire { Id = 4, Zone = 1, X = 10f, Y = 280f, Left = 123f }],
                Sites = [new EventSiteSync { Id = 6, Kind = (int)EventSiteKind.Crate, Zone = 1, X = 30f, Y = 270f, Prop = "supply_crate", Seed = 12, Age = 40f, Opened = true }],
                NextSiteId = 7,
                Caches = ["304:0"],
                Signals = new() { ["304:0"] = 5 },
                Horde = horde,
            },
        });

        saved.Lying.Campfires.ShouldHaveSingleItem().Left.ShouldBe(123f);
        EventSiteSync site = saved.Lying.Sites.ShouldHaveSingleItem();
        site.Opened.ShouldBeTrue();
        site.Age.ShouldBe(40f);
        saved.Lying.NextSiteId.ShouldBe(7);
        saved.Lying.Signals["304:0"].ShouldBe(5);
        saved.Lying.Caches.ShouldBe(["304:0"]);
        saved.Lying.Horde!.Kinds.ShouldBe([ZombieKind.Runner, ZombieKind.Walker]);
        saved.Lying.Horde.Leader.ShouldBe(ZombieKind.Runner);
        saved.Lying.Horde.Aggression.ShouldBe(HordeAggression.AnyFloor);

        LyingData old = JsonSerializer.Deserialize<SaveData>("{\"Name\":\"old\"}", options)!.Lying;
        old.Traps.ShouldBeEmpty();
        old.Campfires.ShouldBeEmpty();
        old.Sites.ShouldBeEmpty();
        old.Horde.ShouldBeNull();
    }

    [Test]
    public void AResumedHordeIsCalledAgainAfterTheBreath()
    {
        PacingDirector director = new(1);
        director.Resume(15f);
        director.Update(14f, 0, 1).ShouldBeEmpty();
        director.Update(2f, 0, 1).ShouldContain(e => e.Kind == DirectorEventKind.Scream);
        director.Update(PacingDirector.WarningSeconds + 0.1f, 0, 1).ShouldContain(e => e.Kind == DirectorEventKind.SpawnHorde);
    }

    [Test]
    public void GuardsPartyCrewAndTheBedrollWaitSurviveTheSaveAndOldSavesHaveNone()
    {
        SaveData saved = Again(new SaveData
        {
            Lying = new LyingData
            {
                Guards = [new GuardSave { Hostile = true, Kind = (int)HostileKind.Leader, Variant = 3, Zone = 1, X = 20f, Y = 280f, Health = 0.5f, Sites = [4, 5], Band = 2, BandAge = 30f }],
                Party = [new PartySave { Member = 7, Health = 0f, Down = true, DownFor = 22f, Zone = 1, X = 50f, Y = 285f }],
                Holding = ["Ann"],
                CrewDown = [new CrewDownSave { Key = 9, Zone = 2, X = 1f, Y = 2f, DownFor = 6f }],
                WaitingDown = [new CrewDownSave { Key = 4, Zone = 5, X = 3f, Y = 4f, DownFor = 11f }],
            },
            Players = new() { ["Ann"] = new PlayerSave { BedrollWait = 90f } },
        });

        GuardSave guard = saved.Lying.Guards.ShouldHaveSingleItem();
        guard.Sites.ShouldBe([4, 5]);
        guard.Health.ShouldBe(0.5f);
        saved.Lying.Party.ShouldHaveSingleItem().DownFor.ShouldBe(22f);
        saved.Lying.Holding.ShouldBe(["Ann"]);
        saved.Lying.CrewDown.ShouldHaveSingleItem().DownFor.ShouldBe(6f);
        saved.Lying.WaitingDown.ShouldHaveSingleItem().DownFor.ShouldBe(11f);
        saved.Players["Ann"].BedrollWait.ShouldBe(90f);
        PlayerSave.Departed(null, null, [], [], 80f, 1, Vector2.Zero, -1, bedrollWait: 45f).BedrollWait.ShouldBe(45f);

        SaveData old = JsonSerializer.Deserialize<SaveData>("{\"Lying\":{},\"Players\":{\"Ann\":{}}}", options)!;
        old.Lying.Guards.ShouldBeEmpty();
        old.Lying.Party.ShouldBeEmpty();
        old.Lying.Holding.ShouldBeEmpty();
        old.Lying.CrewDown.ShouldBeEmpty();
        old.Lying.WaitingDown.ShouldBeEmpty();
        old.Players["Ann"].BedrollWait.ShouldBe(0f);
    }

    [Test]
    public void AHurtDogIsStillLyingAfterTheSaveAndOldSavesHaveItOnItsFeet()
    {
        DogRoster roster = new();
        DogMember dog = roster.Adopt(1, DogBreed.Mutt, "Rex", "Ann", false)!;
        dog.DownFor = 12f;
        DogRoster loaded = new();
        loaded.Load(Again(roster.ToData()));
        loaded.Find(1)!.DownFor.ShouldBe(12f);
        JsonSerializer.Deserialize<DogSave>("{}", options)!.DownFor.ShouldBeLessThan(0f);
    }
}
