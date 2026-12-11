namespace Markwardt.ZombieSurvival;

public class GroundPersistenceTests(Node testScene) : TestClass(testScene)
{
    private static T Again<T>(T value)
        => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value))!;

    [Test]
    public void BodiesNearAPlayerAreKeptBeforeFresherOnesAndAreCapped()
    {
        List<(CorpseSave, bool)> bodies = [];
        for (int i = 0; i < CorpseRules.KeptCorpses + 10; i++)
        {
            bodies.Add((new CorpseSave { Id = i, Age = i }, false));
        }

        bodies.Add((new CorpseSave { Id = 900, Age = 200f }, true));
        bodies.Add((new CorpseSave { Id = 901, Age = ZombieActor.CorpseLifetime - 1f }, true));

        List<CorpseSave> kept = CorpseRules.Keep(bodies);
        kept.Count.ShouldBe(CorpseRules.KeptCorpses);
        kept[0].Id.ShouldBe(900);
        kept[1].Id.ShouldBe(0);
        kept.ShouldNotContain(c => c.Id == 901);
    }

    [Test]
    public void StainsComeBackAsTheyLayAndOnlyUnfadedPrintsReturn()
    {
        BurstEffect burst = new(FxKind.Blood, new SeededRandom(3)) { Position = new Vector2(120f, 240f), Zone = 4 };
        for (int i = 0; i < 60 && !burst.Settled; i++)
        {
            burst._Process(0.05);
        }

        burst._Process(10.0);
        StainSave saved = Again(burst.ToSave());
        BurstEffect back = BurstEffect.Restore(saved);
        back.Settled.ShouldBeTrue();
        back.Zone.ShouldBe(4);
        back.Position.ShouldBe(burst.Position);
        back.Modulate.ShouldBe(burst.Modulate);
        back.ToSave().Drops.ShouldBe(saved.Drops);
        saved.Drops.Count.ShouldBeGreaterThan(0);

        // A blow the host does not watch leaves the same stains at once, every drop down below the wound.
        BurstEffect unseen = BurstEffect.Landed(FxKind.Blood, new SeededRandom(3), new Vector2(120f, 240f), 4);
        unseen.Settled.ShouldBeTrue();
        unseen.ToSave().Drops.Where((_, i) => i % 3 == 1).ShouldAllBe(y => y > 0);
        unseen.ToSave().Drops.Count.ShouldBe(saved.Drops.Count);
        unseen.Free();

        // Moving between a waiting node and a view keeps the stains counted.
        int counted = BurstEffect.StainedCount;
        Node2D first = new();
        Node2D second = new();
        TestScene.AddChild(first);
        TestScene.AddChild(second);
        first.AddChild(back);
        first.RemoveChild(back);
        second.AddChild(back);
        BurstEffect.StainedCount.ShouldBe(counted);
        BurstEffect.StainsToSave(second).Count.ShouldBe(1);
        burst.Free();
        first.Free();
        second.Free();
        BurstEffect.StainedCount.ShouldBe(counted - 2);

        FootprintTrail trail = new();
        trail.Add(new Vector2(40f, 250f), true, false, PrintSurface.Blood, 4);
        trail.AddTire(new Vector2(60f, 250f), true, PrintSurface.Mud);
        List<PrintSave> prints = [.. trail.ToSave(4)];
        FootprintTrail again = new();
        foreach (PrintSave print in prints)
        {
            again.Restore(Again(print));
        }

        again.Restore(new PrintSave { Surface = (int)PrintSurface.Wet, Age = 1000f });
        again.ToSave(4).ShouldBe(prints);
        trail.Free();
        again.Free();
    }

    [Test]
    public void ASaveKeepsBodiesAndGroundAndOldSavesHaveNeither()
    {
        SaveData save = new()
        {
            Corpses = [new CorpseSave { Id = 7, Kind = (int)ZombieKind.Brute, Variant = 3, Zone = 2, Charred = true, Age = 50f }],
            Ground = new GroundData { Wet = 0.5f, Snow = 0.25f, Marks = [0f, 1f], Prints = [new PrintSave { Zone = 2, Surface = 1 }] },
        };
        SaveData loaded = Again(save);
        loaded.Corpses.ShouldBe(save.Corpses);
        loaded.Ground.Wet.ShouldBe(0.5f);
        loaded.Ground.Marks.ShouldBe(save.Ground.Marks);
        loaded.Ground.Prints.ShouldBe(save.Ground.Prints);

        SaveData old = JsonSerializer.Deserialize<SaveData>("{\"Name\":\"old\"}")!;
        old.Corpses.ShouldBeEmpty();
        old.Ground.Stains.ShouldBeEmpty();
        old.Ground.Wet.ShouldBe(0f);
        WelcomeData.FromJson("{}")!.Ground.Prints.ShouldBeEmpty();
    }

    [Test]
    public void TooManyBodiesAreClearedOldestAndUnseenFirst()
    {
        List<(float, bool)> few = [.. Enumerable.Range(0, CorpseRules.LyingCorpses).Select(i => (20f + i, false))];
        CorpseRules.Surplus(few).ShouldBeEmpty();

        // The older half is in view, so the unseen bodies go, oldest first, and nothing anyone is looking at.
        List<(float Age, bool InView)> bodies = [.. Enumerable.Range(0, CorpseRules.LyingCorpses + 30).Select(i => (20f + i, i >= 70))];
        List<int> gone = CorpseRules.Surplus(bodies);
        gone.Count.ShouldBe(30);
        gone.ShouldAllBe(i => !bodies[i].InView);
        gone.ShouldBe(Enumerable.Range(40, 30).Reverse());

        // Past the hard limit even bodies in view go, but never one that has only just fallen.
        List<(float, bool)> seen = [.. Enumerable.Range(0, CorpseRules.MostCorpses + 25).Select(i => (i < 10 ? 1f : 20f + i, true))];
        List<int> cleared = CorpseRules.Surplus(seen);
        cleared.Count.ShouldBe(25);
        cleared.ShouldAllBe(i => i >= 10);
        CorpseRules.Surplus([.. Enumerable.Repeat((1f, false), CorpseRules.MostCorpses * 2)]).ShouldBeEmpty();
    }
}
