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
    public void TheMeleePerksGiveSwingsOfTheirOwnThatOtherPeersSee()
    {
        SwingRules.ForMelee(0).ShouldBe(FigureSwing.None);
        FigureSwing[] earned = [.. Enumerable.Range(0, 11).Select(SwingRules.ForMelee).Distinct()];
        earned.ShouldBe([FigureSwing.None, FigureSwing.Heavy, FigureSwing.Whirl]);
        foreach (FigureSwing swing in Enum.GetValues<FigureSwing>())
        {
            SwingRules.FromWire(SwingRules.ToWire(AnimClip.Attack, swing)).ShouldBe((AnimClip.Attack, swing));
            SwingRules.ToWire(AnimClip.Walk, swing).ShouldBe(AnimClip.Walk);
        }
    }

    [Test]
    public void AThrownWeaponArrivesAfterTheHandLetsGoAndPassesTheNearerFirst()
    {
        float near = ThrowRules.ArrivalSeconds(60f, 200f);
        float far = ThrowRules.ArrivalSeconds(200f, 200f);
        near.ShouldBeGreaterThan(ThrowRules.ReleaseSeconds);
        far.ShouldBeGreaterThan(near);
        far.ShouldBe(ThrowRules.ReleaseSeconds + ThrowRules.FlightSeconds(200f), 0.001f);
        ThrowRules.ArrivalSeconds(500f, 200f).ShouldBe(far, 0.001f);
    }

    [Test]
    public void AThingHandedOverLeavesTheHandAndAThingTakenArrivesInIt()
    {
        HandOverRules.At(0f, false).ShouldBe((0, true));
        HandOverRules.At(0.5f, false).ShouldBe((1, true));
        HandOverRules.At(0.9f, false).ShouldBe((0, false));
        HandOverRules.At(0f, true).ShouldBe((0, false));
        HandOverRules.At(0.4f, true).ShouldBe((1, true));
        HandOverRules.At(0.9f, true).ShouldBe((0, true));
        foreach (string id in new[] { "javelin", "bandage", "bat" })
        {
            Rect2I held = ItemIcons.InHand(ItemIcons.Icon(id)).Image.GetUsedRect();
            Math.Max(held.Size.X, held.Size.Y).ShouldBeInRange(4, ItemIcons.InHandSize + 2, id);
        }
    }

    [Test]
    public void OtherPlayersHearAReload()
        => new[] { "reload_out", "reload_in", "reload_done", "hammer", "ladlestir" }.ShouldAllBe(s => OwnSoundRules.Passes(s));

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
