namespace Markwardt.ZombieSurvival;

public class SprintGateTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void HoldingSprintGivesRepeatedBurstsInsteadOfStalling()
    {
        SprintGate gate = new();
        float stamina = 100f;
        float delay = 0f;
        int bursts = 0;
        bool wasSprinting = false;
        for (float t = 0f; t < 30f; t += 0.016f)
        {
            bool sprinting = gate.Allows(stamina);
            if (sprinting)
            {
                stamina = Math.Max(0f, stamina - (26f * 0.016f));
                delay = 0.9f;
                if (!wasSprinting)
                {
                    bursts++;
                }
            }
            else
            {
                delay = Math.Max(0f, delay - 0.016f);
                if (delay <= 0f)
                {
                    stamina = Math.Min(100f, stamina + (22f * 0.016f));
                }
            }

            wasSprinting = sprinting;
        }

        bursts.ShouldBeGreaterThan(5);
    }

    [Test]
    public void AWindedPlayerNeedsSomeStaminaBackBeforeSprinting()
    {
        SprintGate gate = new();
        gate.Allows(50f).ShouldBeTrue();
        gate.Allows(1f).ShouldBeFalse();
        gate.Allows(10f).ShouldBeFalse();
        gate.Allows(SprintGate.ResumeAt - 1f).ShouldBeFalse();
        gate.Allows(SprintGate.ResumeAt).ShouldBeTrue();
        gate.Allows(15f).ShouldBeTrue();
    }

    [Test]
    public void TheBreathComesBackWithTheSprintKeyUp()
    {
        SprintGate gate = new();
        gate.Allows(1f).ShouldBeFalse();
        gate.Recover(SprintGate.ResumeAt - 1f);
        gate.Winded.ShouldBeTrue();
        gate.Recover(SprintGate.ResumeAt);
        gate.Winded.ShouldBeFalse();
    }
}
