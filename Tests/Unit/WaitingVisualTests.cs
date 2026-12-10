namespace Markwardt.ZombieSurvival;

public class WaitingVisualTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void ADownedMemberChangesAsTheWaitRunsOut()
    {
        int[] stages = [.. new[] { 0f, 19f, 21f, 41f, 59f }.Select(PartyRules.DownStage)];
        stages.ShouldBe([0, 0, 1, 2, 2]);
        PartyRules.DownPool(0f).ShouldBeLessThan(PartyRules.DownPool(20f));
        PartyRules.DownPool(59f).ShouldBe(1f);
        PartyRules.DownBreath(5f).ShouldBeLessThan(PartyRules.DownBreath(30f));
        PartyRules.DownWave(1f).ShouldBeGreaterThan(PartyRules.DownWave(27f));
        PartyRules.DownWave(45f).ShouldBe(0);

        DownedSigns signs = new();
        signs.Show(true, 1f, true, PartyRules.DownSeconds);
        signs.Stage.ShouldBe(0);
        signs.Wave.ShouldBeGreaterThan(0);
        float early = signs.Spread;
        signs.Show(true, 45f, true, PartyRules.DownSeconds);
        signs.Stage.ShouldBe(2);
        signs.Wave.ShouldBe(0);
        signs.Spread.ShouldBeGreaterThan(early);
        signs.Show(false, 0f, true, PartyRules.DownSeconds);
        signs.Stage.ShouldBe(-1);
        signs.Spread.ShouldBe(0f);
        signs.Pool.Free();
        signs.Free();
    }

    [Test]
    public void AProppedFigureHoldsItsPoseAndRisesFromThere()
    {
        // Painted up front, since a figure shown before its art is ready has no frames yet.
        ArtLibrary.Zombie(ZombieKind.Walker, 1);
        ActorSprite sprite = new();
        sprite.ShowZombie(ZombieKind.Walker, 1);
        sprite.Play(AnimClip.Die);
        sprite.Step(2f);
        int flat = sprite.Frame;
        sprite.Sprawl(2, 1);
        sprite.Frame.ShouldBe(flat - 2);
        sprite.Play(AnimClip.Rise, true);
        sprite.Frame.ShouldBeInRange(flat - 3, flat - 1);
        sprite.Propped.ShouldBe(0);
        sprite.Free();
    }

    [Test]
    public void ASleptInBedrollLooksItAndStaysSoForALateJoiner()
    {
        TrapRoster roster = new();
        TrapState roll = roster.Place(TrapKind.Bedroll, 2, new Vector2(40f, 280f), 7)!;
        TrapArt.Spent(roll).ShouldBeFalse();
        roll.Timer = FieldRules.BedrollCooldown;
        TrapArt.Spent(roll).ShouldBeTrue();
        TrapArt.Get(TrapKind.Bedroll, true).GetImage().GetData().ShouldNotBe(TrapArt.Get(TrapKind.Bedroll, false).GetImage().GetData());

        TrapRoster joined = new();
        joined.Load(roster.Serialize());
        TrapArt.Spent(joined.Find(roll.Id)!).ShouldBeTrue();
    }

    [Test]
    public void OnlyJobsWithNothingAtASiteCandleTheBoard()
    {
        ContractRules.TimeOnlyOnBoard(new Contract { Kind = ContractKind.Clear, Total = 100f }).ShouldBeTrue();
        ContractRules.TimeOnlyOnBoard(new Contract { Kind = ContractKind.Medevac, Total = 100f }).ShouldBeTrue();
        ContractRules.TimeOnlyOnBoard(new Contract { Kind = ContractKind.Stakeout, Total = 100f }).ShouldBeFalse();
        ContractRules.TimeOnlyOnBoard(new Contract { Kind = ContractKind.Patrol, Total = 100f }).ShouldBeFalse();
        ContractRules.TimeOnlyOnBoard(new Contract { Kind = ContractKind.Clear }).ShouldBeFalse();

        ContractBoardView board = new();
        board.ShowDeadlines([4, 1], false);
        board.DeadlinesShown.ShouldBe("4.1");
        board.GetChildren().OfType<ColorRect>().Single().Position.X.ShouldBeGreaterThan(0f);
        board.ShowDeadlines([0], true);
        board.DeadlinesShown.ShouldBe("0");
        board.ShowDeadlines([], true);
        board.DeadlinesShown.ShouldBeEmpty();
        board.Free();
    }

    [Test]
    public void ACarriedCandleKeepsItsStageAndItsRedCross()
    {
        CarriedCandle candle = new();
        candle.Stage.ShouldBe(-1);
        candle.Set(3, true);
        candle.Stage.ShouldBe(3);
        candle.Medicine.ShouldBeTrue();
        candle.Set(-1, false);
        candle.Stage.ShouldBe(-1);
        candle.Free();
    }

    [Test]
    public void DownedDogsAndPeopleAndASlackWireShowTheWaitPassing()
    {
        int[] dog = [.. new[] { 0f, 20f, 35f }.Select(seconds => DogRules.DownFrame(seconds) / 2)];
        dog.ShouldBe([0, 1, 2]);
        PartyRules.DownPosture(2f, 20f).Up.ShouldBe(0);
        PartyRules.DownPosture(19.5f, 20f).Up.ShouldBe(2);
        TrapVisual.SlackOf(TrapRules.TripwireRearm).ShouldBe(2);
        TrapVisual.SlackOf(1f).ShouldBe(1);
        TrapVisual.SlackOf(0f).ShouldBe(0);
    }
}
