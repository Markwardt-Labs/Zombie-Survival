namespace Markwardt.ZombieSurvival;

public class HordeAggressionTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void SpotsAreKindsOfPlaceAndFloor()
    {
        HordeAggressionRules.SpotOf(ZoneKind.Street, 0).ShouldBe(HordeSpot.Street);
        HordeAggressionRules.SpotOf(ZoneKind.Tunnel, 0).ShouldBe(HordeSpot.Street);
        HordeAggressionRules.SpotOf(ZoneKind.Yard, 0).ShouldBe(HordeSpot.Street);
        HordeAggressionRules.SpotOf(ZoneKind.Room, 0).ShouldBe(HordeSpot.GroundFloor);
        HordeAggressionRules.SpotOf(ZoneKind.Room, 1).ShouldBe(HordeSpot.UpperFloor);
        HordeAggressionRules.SpotOf(ZoneKind.Room, 3).ShouldBe(HordeSpot.UpperFloor);
        HordeAggressionRules.SpotOf(ZoneKind.Roof, 2).ShouldBe(HordeSpot.Roof);
    }

    [Test]
    public void EveryLevelHuntsThePlayersOnTheStreet()
    {
        foreach (HordeAggression level in Enum.GetValues<HordeAggression>())
        {
            HordeAggressionRules.CanHunt(level, ZoneKind.Street, 0, false, false).ShouldBeTrue();
        }
    }

    [Test]
    public void UnspottedPlayersInsideAreHuntedFromTheLevelThatReachesThem()
    {
        bool[] ground = [false, true, true, true];
        bool[] upper = [false, false, true, true];
        bool[] roof = [false, false, false, true];
        foreach (HordeAggression level in Enum.GetValues<HordeAggression>())
        {
            HordeAggressionRules.CanHunt(level, ZoneKind.Room, 0, false, false).ShouldBe(ground[(int)level]);
            HordeAggressionRules.CanHunt(level, ZoneKind.Room, 1, false, false).ShouldBe(upper[(int)level]);
            HordeAggressionRules.CanHunt(level, ZoneKind.Room, 2, false, false).ShouldBe(upper[(int)level]);
            HordeAggressionRules.CanHunt(level, ZoneKind.Roof, 3, false, false).ShouldBe(roof[(int)level]);
        }
    }

    [Test]
    public void ASpottedPlayerIsFollowedInsideAtEveryLevel()
    {
        foreach (HordeAggression level in Enum.GetValues<HordeAggression>())
        {
            HordeAggressionRules.CanHunt(level, ZoneKind.Room, 0, false, true).ShouldBeTrue();
            HordeAggressionRules.CanHunt(level, ZoneKind.Room, 2, false, true).ShouldBeTrue();
            HordeAggressionRules.CanHunt(level, ZoneKind.Roof, 3, false, true).ShouldBeTrue();
        }
    }

    [Test]
    public void HidingPlayersAreOnlyHuntedFromTheThirdLevelAndRoofsOnlyAtTheLast()
    {
        foreach (HordeAggression level in new[] { HordeAggression.Street, HordeAggression.GroundFloor })
        {
            HordeAggressionRules.CanHunt(level, ZoneKind.Street, 0, true, false).ShouldBeFalse();
            HordeAggressionRules.CanHunt(level, ZoneKind.Room, 0, true, true).ShouldBeFalse();
            HordeAggressionRules.SeeksHidden(level).ShouldBeFalse();
        }

        HordeAggressionRules.CanHunt(HordeAggression.AnyFloor, ZoneKind.Street, 0, true, false).ShouldBeTrue();
        HordeAggressionRules.CanHunt(HordeAggression.AnyFloor, ZoneKind.Room, 0, true, false).ShouldBeTrue();
        HordeAggressionRules.CanHunt(HordeAggression.AnyFloor, ZoneKind.Room, 2, true, false).ShouldBeTrue();
        HordeAggressionRules.CanHunt(HordeAggression.AnyFloor, ZoneKind.Roof, 0, true, false).ShouldBeFalse();
        HordeAggressionRules.CanHunt(HordeAggression.Relentless, ZoneKind.Roof, 0, true, false).ShouldBeTrue();
        HordeAggressionRules.SeeksHidden(HordeAggression.AnyFloor).ShouldBeTrue();
    }
}
