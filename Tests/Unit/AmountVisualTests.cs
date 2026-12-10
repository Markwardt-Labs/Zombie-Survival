namespace Markwardt.ZombieSurvival;

public class AmountVisualTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void TheCandleBurnsDownWithTheTimeLeft()
    {
        int[] stages = [.. new[] { 1f, 0.6f, 0.4f, 0.2f, 0f }.Select(AmountShowRules.CandleStage)];
        stages.ShouldBe([4, 3, 2, 1, 0]);
        stages.Select(s => AmountArt.Candle(s).GetImage().GetData()).Select(Convert.ToBase64String).Distinct().Count().ShouldBe(AmountShowRules.CandleStages);
    }

    [Test]
    public void TheStillFillsAndTheSandbagsPileUp()
    {
        AmountShowRules.StillLevel(0f, 100f).ShouldBe(0);
        AmountShowRules.StillLevel(1f, 100f).ShouldBe(1);
        AmountShowRules.StillLevel(50f, 100f).ShouldBe(3);
        AmountShowRules.StillLevel(500f, 100f).ShouldBe(AmountShowRules.StillLevels);
        AmountArt.Still(1).GetImage().GetData().ShouldNotBe(AmountArt.Still(5).GetImage().GetData());

        AmountShowRules.WatchPile(0, 30).ShouldBe(0);
        AmountShowRules.WatchPile(1, 30).ShouldBe(1);
        AmountShowRules.WatchPile(15, 30).ShouldBe(2);
        AmountShowRules.WatchPile(30, 30).ShouldBe(AmountShowRules.WatchPiles);
        AmountArt.Sandbags(1).GetImage().GetData().ShouldNotBe(AmountArt.Sandbags(3).GetImage().GetData());
    }

    [Test]
    public void TheTallyChalksAShareOfTen()
    {
        AmountShowRules.Strokes(0, 12).ShouldBe(0);
        AmountShowRules.Strokes(1, 40).ShouldBe(1);
        AmountShowRules.Strokes(6, 12).ShouldBe(5);
        AmountShowRules.Strokes(20, 12).ShouldBe(AmountShowRules.TallyStrokes);
        AmountArt.TallySlate([3]).GetImage().GetData().ShouldNotBe(AmountArt.TallySlate([7]).GetImage().GetData());
    }

    [Test]
    public void CracksStayInsideTheFurniture()
    {
        for (int index = 0; index < 6; index++)
        {
            foreach (Vector2I point in AmountShowRules.Crack(40, 24, 9, index))
            {
                new Rect2I(0, 0, 40, 24).HasPoint(point).ShouldBeTrue();
            }

            AmountShowRules.Crack(40, 24, 9, index).ShouldBe(AmountShowRules.Crack(40, 24, 9, index));
        }
    }

    [Test]
    public void ABraceWearsAsItsDoorLosesHealth()
    {
        DoorState door = new(70f);
        door.AddBrace(0, 1).ShouldBeTrue();
        door.Health = door.MaxHealth;
        Sprite2D sprite = new() { Texture = AmountArt.SickPallet(), Centered = false };
        BraceStrain strain = new(() => door, sprite, 4);
        strain._Process(0.1);
        strain.StageNow.ShouldBe(0);
        door.Hit(door.MaxHealth * 0.8f);
        strain._Process(0.1);
        strain.StageNow.ShouldBe(3);
        strain.Free();
        sprite.Free();
    }
}
