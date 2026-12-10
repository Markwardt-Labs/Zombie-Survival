namespace Markwardt.ZombieSurvival;

public class FeralTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    [Test]
    public void APackWarnsBeforeItChargesAndCalmsWhenGivenRoom()
    {
        float notice = FeralRules.Notice(false, false);
        FeralRules.Next(PackMood.Calm, 0f, notice + 1f, notice).ShouldBe(PackMood.Calm);
        FeralRules.Next(PackMood.Calm, 0f, notice - 1f, notice).ShouldBe(PackMood.Warning);
        FeralRules.Next(PackMood.Warning, 0.1f, 20f, notice).ShouldBe(PackMood.Warning);
        FeralRules.Next(PackMood.Warning, FeralRules.MinWarnSeconds, 20f, notice).ShouldBe(PackMood.Hunting);
        FeralRules.Next(PackMood.Warning, FeralRules.WarnSeconds, notice, notice).ShouldBe(PackMood.Hunting);
        FeralRules.Next(PackMood.Warning, FeralRules.WarnSeconds, notice + FeralRules.HoldMargin + 5f, notice).ShouldBe(PackMood.Warning);
        FeralRules.Next(PackMood.Warning, 0.5f, notice + FeralRules.CalmMargin + 1f, notice).ShouldBe(PackMood.Calm);
        FeralRules.Next(PackMood.Warning, 9f, float.PositiveInfinity, notice).ShouldBe(PackMood.Calm);
    }

    [Test]
    public void NightMakesDogsBolderAndCreepingLetsOneCloser()
    {
        FeralRules.Notice(true, false).ShouldBeGreaterThan(FeralRules.Notice(false, false));
        FeralRules.Notice(false, true).ShouldBeLessThan(FeralRules.Notice(false, false));
    }

    [Test]
    public void OnlyLoudNoisesFrighten()
    {
        FeralRules.ScareReach(FeralRules.LoudNoise - 1f).ShouldBe(0f);
        FeralRules.ScareReach(FeralRules.LoudNoise).ShouldBeGreaterThan(0f);
        FeralRules.ScareReach(5000f).ShouldBe(FeralRules.MostNoiseReach);
        FeralRules.ScareReach(GadgetRules.FirecrackerRadius).ShouldBeGreaterThan(0f);
    }

    [Test]
    public void APackBreaksWhenHalfOfItIsGone()
    {
        FeralRules.Thinned(2, 2).ShouldBeFalse();
        FeralRules.Thinned(2, 1).ShouldBeTrue();
        FeralRules.Thinned(3, 2).ShouldBeFalse();
        FeralRules.Thinned(3, 1).ShouldBeTrue();
        FeralRules.Thinned(5, 3).ShouldBeFalse();
        FeralRules.Thinned(5, 2).ShouldBeTrue();
        FeralRules.Thinned(1, 0).ShouldBeFalse();
    }

    [Test]
    public void AHunterCanBeShakenOff()
    {
        FeralRules.GivesUp(true, 0f, 100f).ShouldBeFalse();
        FeralRules.GivesUp(false, 0f, 100f).ShouldBeTrue();
        FeralRules.GivesUp(true, FeralRules.LoseSeconds + 0.1f, 100f).ShouldBeTrue();
        FeralRules.GivesUp(true, 0f, FeralRules.Leash + 1f).ShouldBeTrue();
        FeralRules.RunSpeed.ShouldBeLessThan(84f * 1.62f);
    }

    [Test]
    public void PacksKeepOffTheStartingAndManorStreetsAndDenOnFreeGround()
    {
        foreach (int seed in seeds)
        {
            CityMap city = TestCities.Get(seed);
            IReadOnlyList<FeralPack> packs = FeralPlanner.Plan(city);
            packs.Count.ShouldBeGreaterThanOrEqualTo(FeralPlanner.FewestPacks, $"seed {seed}");
            packs.Select(p => p.Zone).Distinct().Count().ShouldBe(packs.Count);
            foreach (FeralPack pack in packs)
            {
                ZoneInfo street = city.Zones[pack.Zone];
                street.Kind.ShouldBe(ZoneKind.Street);
                pack.Zone.ShouldNotBe(city.StartZone);
                pack.Zone.ShouldNotBe(city.Manor.StreetZone);
                street.CanStandBody(pack.Den).ShouldBeTrue($"seed {seed} zone {pack.Zone}");
                (int day, int night) = FeralPlanner.Size(street.District);
                pack.Dogs.Count(d => !d.NightOnly).ShouldBe(day);
                pack.Dogs.Count(d => d.NightOnly).ShouldBe(night);
                pack.Dogs.Count(d => d.Alpha).ShouldBe(1);
                pack.Dogs.Select(d => d.Id).Distinct().Count().ShouldBe(pack.Dogs.Count);
            }
        }
    }

    [Test]
    public void TheSameCityGetsTheSamePacks()
    {
        CityMap city = TestCities.Get(15);
        IReadOnlyList<FeralPack> first = FeralPlanner.Plan(city);
        IReadOnlyList<FeralPack> again = FeralPlanner.Plan(city);
        again.Select(p => (p.Zone, p.Den, p.Seed)).ShouldBe(first.Select(p => (p.Zone, p.Den, p.Seed)));
        again.SelectMany(p => p.Dogs).ShouldBe(first.SelectMany(p => p.Dogs));
    }

    [Test]
    public void WhatHappenedToThePacksIsSaved()
    {
        FeralRoster roster = new();
        roster.Kill(81);
        roster.Search(8);
        roster.Rout(8);
        SaveData save = new() { Ferals = roster.ToData() };
        SaveData? read = JsonSerializer.Deserialize<SaveData>(JsonSerializer.Serialize(save));
        FeralRoster loaded = new();
        loaded.Load(read!.Ferals);
        loaded.IsDead(81).ShouldBeTrue();
        loaded.IsDead(80).ShouldBeFalse();
        loaded.Searched(8).ShouldBeTrue();
        loaded.Routed(8).ShouldBeTrue();
        loaded.Load(new SaveData().Ferals);
        loaded.IsDead(81).ShouldBeFalse();
    }

    [Test]
    public void ADenHoldsTheSameRealThingsOnEveryTry()
    {
        for (int zone = 0; zone < 12; zone++)
        {
            List<(string Id, int Count)> loot = FeralLoot.Roll(12345, zone);
            loot.ShouldBe(FeralLoot.Roll(12345, zone));
            loot.ShouldAllBe(l => ItemCatalog.Exists(l.Id) && l.Count > 0);
        }
    }

    [Test]
    public void TrapsCatchDogsAndOnlyJawsHoldThem()
    {
        foreach (TrapKind kind in (TrapKind[])[TrapKind.Bear, TrapKind.Spike, TrapKind.Caltrops, TrapKind.Glass, TrapKind.Fire, TrapKind.Tripwire])
        {
            TrapRules.UnderFoot(kind, new Vector2(100f, 100f), new Vector2(106f, 104f)).ShouldBeTrue(kind.ToString());
            (FeralRules.TrapHold(kind) > 0f).ShouldBe(kind == TrapKind.Bear, kind.ToString());
        }

        TrapRules.UnderFoot(TrapKind.Noise, Vector2.Zero, Vector2.Zero).ShouldBeFalse();
        TrapRules.UnderFoot(TrapKind.Bedroll, Vector2.Zero, Vector2.Zero).ShouldBeFalse();
        TrapRules.UnderFoot(TrapKind.Bear, Vector2.Zero, new Vector2(TrapRules.TriggerX + 2f, 0f)).ShouldBeFalse();
        FeralRules.TrapLimp(TrapKind.Caltrops).ShouldBeGreaterThan(0f);
        FeralRules.TrapLimp(TrapKind.Bear).ShouldBeGreaterThan(0f);
        TrapRules.SpikeDamage.ShouldBeLessThan(FeralRules.AlphaHealth);
        FeralArt.Count(FeralState.Held).ShouldBe(2);
        Differences(FeralArt.Paint(new FeralDog(80, DogBreed.Husky, 0, 3, false, false), FeralState.Held, 0), FeralArt.Paint(new FeralDog(80, DogBreed.Husky, 0, 3, false, false), FeralState.Held, 1)).ShouldBeGreaterThan(40);
    }

    [Test]
    public void EveryStateOfAWildDogIsPaintedAndTheWarningLooksUnlikeStanding()
    {
        FeralDog dog = new(80, DogBreed.Husky, 0, 3, false, false);
        foreach (FeralState state in Enum.GetValues<FeralState>())
        {
            for (int frame = 0; frame < FeralArt.Count(state); frame++)
            {
                PixelCanvas art = FeralArt.Paint(dog, state, frame);
                Opaque(art).ShouldBeGreaterThan(100, $"{state} {frame}");
            }
        }

        Differences(FeralArt.Paint(dog, FeralState.Growl, 0), FeralArt.Paint(dog, FeralState.Stand, 0)).ShouldBeGreaterThan(40);
        Differences(FeralArt.Paint(dog, FeralState.Run, 0), FeralArt.Paint(dog, FeralState.Run, 2)).ShouldBeGreaterThan(20);
        Differences(FeralDenArt.PaintDen(5, false), FeralDenArt.PaintDen(5, true)).ShouldBeGreaterThan(40);
    }

    [Test]
    public void TheDogSoundsAreRealAndTheFeatsAreListed()
    {
        foreach (string name in SoundBank.Ferals)
        {
            SoundBank.Has(name).ShouldBeTrue(name);
            SoundBank.Synthesize(name).Length.ShouldBeGreaterThan(1000, name);
        }

        AchievementCatalog.All.Count(a => a.Stat is PlayStat.PacksRouted or PlayStat.FeralsFed or PlayStat.DensSearched).ShouldBe(4);
        HintPlan.Find("ferals").ShouldNotBeNull();
    }

    private static int Opaque(PixelCanvas canvas)
    {
        int count = 0;
        for (int y = 0; y < canvas.Height; y++)
        {
            for (int x = 0; x < canvas.Width; x++)
            {
                count += canvas.Get(x, y).A > 0.5f ? 1 : 0;
            }
        }

        return count;
    }

    private static int Differences(PixelCanvas a, PixelCanvas b)
    {
        int count = 0;
        for (int y = 0; y < a.Height; y++)
        {
            for (int x = 0; x < a.Width; x++)
            {
                count += a.Get(x, y).IsEqualApprox(b.Get(x, y)) ? 0 : 1;
            }
        }

        return count;
    }
}
