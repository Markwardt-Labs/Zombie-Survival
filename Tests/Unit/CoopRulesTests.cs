namespace Markwardt.ZombieSurvival;

public class CoopRulesTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void FactorGrowsByHalfForEveryPlayerPastTheFirst()
    {
        CoopRules.ZombieFactor(0).ShouldBe(1f);
        CoopRules.ZombieFactor(1).ShouldBe(1f);
        CoopRules.ZombieFactor(2).ShouldBe(1.5f);
        CoopRules.ZombieFactor(3).ShouldBe(2f);
        CoopRules.ZombieFactor(4).ShouldBe(2.5f);
        CoopRules.ZombieFactor(9).ShouldBe(2.5f);
    }

    [Test]
    public void CountsRoundToNearestAndNeverDropBelowTheBase()
    {
        CoopRules.Scale(10, 1).ShouldBe(10);
        CoopRules.Scale(10, 2).ShouldBe(15);
        CoopRules.Scale(10, 3).ShouldBe(20);
        CoopRules.Scale(10, 4).ShouldBe(25);
        CoopRules.Scale(3, 2).ShouldBe(5);
        CoopRules.Scale(1, 2).ShouldBe(2);
        CoopRules.Scale(0, 4).ShouldBe(0);
        CoopRules.Scale(5, 0).ShouldBe(5);
        for (int count = 0; count < 50; count++)
        {
            for (int players = 1; players <= 6; players++)
            {
                CoopRules.Scale(count, players).ShouldBeGreaterThanOrEqualTo(count);
                CoopRules.Scale(count, players).ShouldBeLessThanOrEqualTo((int)MathF.Ceiling(count * CoopRules.MaxZombieFactor));
            }
        }
    }

    [Test]
    public void HordesMultiplyTheirBaseSize()
    {
        foreach (bool large in new[] { false, true })
        {
            int single = PacingDirector.HordeSize(large, 3, 1);
            PacingDirector.HordeSize(large, 3, 2).ShouldBe(CoopRules.Scale(single, 2));
            PacingDirector.HordeSize(large, 3, 3).ShouldBe(single * 2);
            PacingDirector.HordeSize(large, 3, 4).ShouldBe(CoopRules.Scale(single, 4));
        }

        PacingDirector.HordeSize(false, 0, 1).ShouldBe(8);
        PacingDirector.HordeSize(false, 0, 2).ShouldBe(12);
        PacingDirector.HordeSize(false, 0, 3).ShouldBe(16);
        PacingDirector.HordeSize(true, 4, 1).ShouldBe(46);
        PacingDirector.HordeSize(true, 4, 2).ShouldBe(69);
        PacingDirector.HordeSize(true, 4, 3).ShouldBe(92);
    }

    [Test]
    public void RosterScaleKeepsOnePlayerIdenticalAndScalesTheCapToo()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            for (int group = 1; group <= 5; group++)
            {
                for (int count = 2; count <= 13; count++)
                {
                    ZombieRoster.Scale(count, group, 18, district, 1).ShouldBe(ZombieRoster.Scale(count, group, 18, district));
                    ZombieRoster.Scale(count, group, 18, district, 2).ShouldBeGreaterThanOrEqualTo(ZombieRoster.Scale(count, group, 18, district));
                    ZombieRoster.Scale(count, group, 18, district, 4).ShouldBeGreaterThanOrEqualTo(ZombieRoster.Scale(count, group, 18, district, 2));
                }
            }
        }

        ZombieRoster.Scale(4, 1, 7, District.Suburbs, 2).ShouldBe(6);
        ZombieRoster.Scale(4, 1, 7, District.Suburbs, 3).ShouldBe(8);
        ZombieRoster.Scale(5, 5, 7, District.Suburbs, 1).ShouldBe(7);
        ZombieRoster.Scale(5, 5, 7, District.Suburbs, 2).ShouldBe(10);
        ZombieRoster.Scale(20, 5, 24, District.Suburbs, 2).ShouldBe(36);
        ZombieRoster.Scale(20, 5, 24, District.Suburbs, 4).ShouldBe(60);
        ZombieRoster.Scale(30, 5, 24, District.Suburbs, 2).ShouldBe(45);
    }

    [Test]
    public void RaidsRoofsAndTheFinalRaidScaleWithPlayers()
    {
        RaidPlan.Count(0, 1, 4).ShouldBe(0);
        RaidPlan.Count(2, 1, 1).ShouldBe(RaidPlan.Count(2, 1));
        RaidPlan.Count(2, 1, 2).ShouldBe(CoopRules.Scale(RaidPlan.Count(2, 1), 2));
        RaidPlan.Count(500, 5, 1).ShouldBe(36);
        RaidPlan.Count(500, 5, 4).ShouldBe(90);
        BeaconPlan.Count(12, 1).ShouldBe(BeaconPlan.Count(12));
        BeaconPlan.Count(12, 2).ShouldBe(CoopRules.Scale(BeaconPlan.Count(12), 2));
        BeaconPlan.Count(1000, 4).ShouldBe(400);
        for (float roll = 0f; roll < 1f; roll += 0.01f)
        {
            RoofPlan.ZombieCount(roll, 1).ShouldBe(RoofPlan.ZombieCount(roll));
            RoofPlan.ZombieCount(roll, 3).ShouldBe(RoofPlan.ZombieCount(roll) * 2);
        }
    }
}
