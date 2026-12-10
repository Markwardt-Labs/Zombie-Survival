namespace Markwardt.ZombieSurvival;

/// <summary>What the figure's hands show for a throw, a reload and sitting down.</summary>
public class GestureTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EveryRangedWeaponShowsAmmunitionGoingIn()
    {
        foreach (RangedSpec spec in RangedRules.All)
        {
            CrewTool tool = FieldUseLook.Reload(spec.Id);
            FieldUseLook.IsReload(tool).ShouldBeTrue(spec.Id);
            FieldUseLook.Raised(tool).ShouldBeTrue(spec.Id);
            BaseDetailArt.Paint(BaseDetailArt.Tool(tool)).Width.ShouldBeGreaterThan(4, spec.Id);
        }

        FieldUseLook.Reload("bat").ShouldBe(CrewTool.None);
    }

    [Test]
    public void AmmunitionComesUpFromTheBeltIntoTheWeapon()
    {
        foreach (CrewTool tool in Enum.GetValues<CrewTool>().Where(FieldUseLook.IsReload))
        {
            FieldUseLook.Lift(tool, 0f).ShouldBe(-9f);
            for (float clock = 0f; clock < 2f; clock += 0.05f)
            {
                FieldUseLook.Lift(tool, clock).ShouldBeInRange(-9f, 0f);
            }
        }
    }

    [Test]
    public void OnlyMagazinesBrassAndHullsFallToTheFloor()
    {
        SpentRounds.Pieces(CrewTool.Magazine).ShouldBe(1);
        SpentRounds.Pieces(CrewTool.Cartridge).ShouldBeGreaterThan(1);
        SpentRounds.Pieces(CrewTool.Shell).ShouldBeGreaterThan(1);
        SpentRounds.Pieces(CrewTool.Arrow).ShouldBe(0);
        SpentRounds.Pieces(CrewTool.Hammer).ShouldBe(0);
    }

    [Test]
    public void EachThrownWeaponHasItsOwnFlight()
    {
        List<int> looks = [.. ThrowRules.All.Select(s => ThrowRules.LookOf(s.Id))];
        looks.Distinct().Count().ShouldBe(ThrowRules.All.Count);
        foreach (ThrowSpec spec in ThrowRules.All)
        {
            int look = ThrowRules.LookOf(spec.Id);
            ThrownVisual.WeaponOf(look).ShouldBe(spec.Id);
            ThrownVisual.SecondsOf(look, 40f).ShouldBeInRange(0.18f, 0.45f);
            ThrownVisual.SecondsOf(look, 300f).ShouldBeInRange(0.18f, 0.45f);
        }

        foreach (string gadget in new[] { "firecracker", "flare", "molotov", "smokebomb" })
        {
            int kind = GadgetRules.ThrowKindOf(gadget);
            ThrownVisual.WeaponOf(kind).ShouldBeNull(gadget);
            ThrownVisual.SecondsOf(kind, 160f).ShouldBe(GadgetRules.FlightSeconds);
        }

        ThrowRules.LookOf("bat").ShouldBe(-1);
    }

    [Test]
    public void TheWorkByteKeepsABitFreeForSitting()
    {
        foreach (CrewTool tool in Enum.GetValues<CrewTool>())
        {
            ((int)tool).ShouldBeLessThan(0x40, tool.ToString());
        }

        SeatArt.Paint().Height.ShouldBe(SeatArt.LogHeight);
    }
}
