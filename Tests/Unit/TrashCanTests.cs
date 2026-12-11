namespace Markwardt.ZombieSurvival;

public class TrashCanTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void ABurningCanIsLeftAlone()
    {
        int burning = Enumerable.Range(1, 200).First(TrashCanRules.Burns);
        int cold = Enumerable.Range(1, 200).First(seed => !TrashCanRules.Burns(seed));
        TrashCanRules.CanTip(Can(TrashCanRules.PropId, cold)).ShouldBeTrue();
        TrashCanRules.CanTip(Can(TrashCanRules.PropId, burning)).ShouldBeFalse();
        TrashCanRules.CanTip(Can("mailbox", cold)).ShouldBeFalse();
    }

    [Test]
    public void ACrouchedSurvivorLowersItMoreQuietly()
    {
        TrashCanRules.NoiseOf(false).ShouldBe(TrashCanRules.Noise);
        TrashCanRules.NoiseOf(true).ShouldBeLessThan(TrashCanRules.Noise / 2f);
        TrashCanRules.NoiseOf(true).ShouldBeGreaterThan(0f);
    }

    [Test]
    public void WhatFallsOutIsOftenNothingAndNeverMoreThanTwoThings()
    {
        int empty = 0;
        int full = 0;
        for (int i = 0; i < 400; i++)
        {
            List<(string Id, int Count)> loot = TrashCanRules.Loot(SeededRandom.From(15, 9800, i));
            loot.Sum(l => l.Count).ShouldBeLessThanOrEqualTo(2);
            loot.ShouldAllBe(l => ItemCatalog.Exists(l.Id));
            empty += loot.Count == 0 ? 1 : 0;
            full += loot.Sum(l => l.Count) == 2 ? 1 : 0;
        }

        empty.ShouldBeInRange(80, 200);
        full.ShouldBeGreaterThan(0);
        TrashCanRules.Contents.ShouldAllBe(id => ItemCatalog.Exists(id));
    }

    [Test]
    public void TheCitiesHaveCansToTip()
    {
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap city = TestCities.Get(seed);
            city.Zones.Where(z => z.HasStreetProps).SelectMany(z => z.StreetProps).Count(TrashCanRules.CanTip).ShouldBeGreaterThan(0);
        }
    }

    [Test]
    public void AFallenCanIsPaintedForEveryPaintAndStandsOnItsSpot()
    {
        for (int look = 0; look < StreetArt.Variants(TrashCanRules.PropId); look++)
        {
            PixelCanvas lying = TrashCanArt.Paint(look);
            lying.Width.ShouldBe(TrashCanArt.Width);
            lying.Height.ShouldBe(TrashCanArt.Height);
            // The drum lies across the spot the can stood on, and it is far wider than the standing can was.
            lying.Get(TrashCanArt.Foot, TrashCanArt.Height - 5).A.ShouldBeGreaterThan(0.9f);
            Enumerable.Range(0, 5).Any(x => lying.Get(x, TrashCanArt.Height - 2).A > 0f).ShouldBeTrue();
            lying.Get(TrashCanArt.Foot, 0).A.ShouldBe(0f);
        }
    }

    [Test]
    public void TippedCansAreSaved()
    {
        SaveData save = new() { TippedCans = [TrashCanRules.Key(3, 7)] };
        string json = JsonSerializer.Serialize(save);
        JsonSerializer.Deserialize<SaveData>(json)!.TippedCans.ShouldBe(["3:7"]);
        new WelcomeData().TippedCans.ShouldBeEmpty();
        new SaveData().TippedCans.ShouldBeNull();
    }

    private static StreetProp Can(string id, int seed)
        => new() { Id = id, Position = Vector2.Zero, Seed = seed };
}
