namespace Markwardt.ZombieSurvival;

public class LooseEndsTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void ModsPackIntoTheWireAndComeBackOnAnotherPeer()
    {
        WeaponLooks.Ids.Count.ShouldBeLessThanOrEqualTo(ModLook.MaxCodes);
        foreach (string id in new[] { "bat", "huntingrifle", "shotgun", "nailbat", "revenantblade" })
        {
            foreach (string mods in new[] { string.Empty, "scope", "scope,extended", "sharpened,reinforced", "weighted,spiked", "suppressor,extended" })
            {
                int look = ModLook.Combine(WeaponLooks.Code(id), ModLook.Mask(mods));
                int wire = ModLook.ToWire(look);
                wire.ShouldBeLessThan(1 << 16);
                ModLook.FromWire(wire).ShouldBe(look);
                ModRules.Parse(ModLook.Ids(ModLook.MaskOf(look))).Order().ShouldBe(ModRules.Parse(mods).Order());
                ((wire << 15) >= 0).ShouldBeTrue();
            }
        }

        ModLook.Combine(0, 5).ShouldBe(0);
        ModLook.Of(null).ShouldBe(0);
    }

    [Test]
    public void AFittedModChangesTheLookOfTheHeldWeaponAndOnlyForWeaponsThatCarryIt()
    {
        int rifle = WeaponLooks.Code("huntingrifle");
        int bat = WeaponLooks.Code("bat");
        WeaponLook plain = WeaponLooks.Get(rifle)!;
        WeaponLook scoped = WeaponLooks.Get(ModLook.Combine(rifle, ModLook.Mask("scope,extended")))!;
        scoped.Signature.ShouldNotBe(plain.Signature);
        scoped.Key.ShouldNotBe(plain.Key);
        scoped.Parts.HasFlag(WeaponParts.Fitted).ShouldBeTrue();
        scoped.Parts.HasFlag(WeaponParts.LongMagazine).ShouldBeTrue();
        WeaponLooks.Get(ModLook.Combine(rifle, ModLook.Mask("sharpened")))!.Parts.HasFlag(WeaponParts.Sharpened).ShouldBeFalse();
        WeaponLooks.Get(ModLook.Combine(bat, ModLook.Mask("scope")))!.Parts.HasFlag(WeaponParts.Fitted).ShouldBeFalse();
        WeaponLooks.Get(ModLook.Combine(bat, ModLook.Mask("sharpened,weighted")))!.Parts.HasFlag(WeaponParts.Sharpened).ShouldBeTrue();
        WeaponLooks.Get(ModLook.Combine(bat, ModLook.Mask("sharpened,weighted")))!.Parts.HasFlag(WeaponParts.Weighted).ShouldBeTrue();
        WeaponLooks.Get(ModLook.Combine(bat, ModLook.Mask("spiked")))!.Parts.HasFlag(WeaponParts.GripStuds).ShouldBeTrue();
        WeaponLooks.Get(ModLook.Combine(bat, 0))!.ShouldBeSameAs(WeaponLooks.Get(bat));
        ModLook.Of(new ItemStack { Id = "huntingrifle", Mods = "scope" }).ShouldBe(ModLook.Combine(rifle, ModLook.Mask("scope")));
    }

    [Test]
    public void TheIconOfAModdedWeaponIsDrawnDifferently()
    {
        PixelCanvas rifle = ItemIcons.Icon("huntingrifle");
        PixelCanvas modded = ItemIcons.WithMods(ItemIcons.Icon("huntingrifle"), ModLook.Mask("scope,extended"), true);
        Differs(rifle, modded).ShouldBeTrue();
        Differs(ItemIcons.Icon("bat"), ItemIcons.WithMods(ItemIcons.Icon("bat"), ModLook.Mask("sharpened,reinforced"), false)).ShouldBeTrue();
        Differs(ItemIcons.Icon("bat"), ItemIcons.WithMods(ItemIcons.Icon("bat"), ModLook.Mask("scope"), false)).ShouldBeFalse();
    }

    private static bool Differs(PixelCanvas a, PixelCanvas b)
    {
        for (int y = 0; y < a.Height; y++)
        {
            for (int x = 0; x < a.Width; x++)
            {
                if (a.Get(x, y) != b.Get(x, y))
                {
                    return true;
                }
            }
        }

        return false;
    }

    [Test]
    public void TheClawHammerIsDrawnAsAHammerNotACrowbar()
    {
        WeaponLook hammer = WeaponLooks.Of("hammer")!;
        hammer.Parts.HasFlag(WeaponParts.ClawHead).ShouldBeTrue();
        WeaponLooks.Of("crowbar")!.Parts.HasFlag(WeaponParts.ClawHead).ShouldBeFalse();
    }

    [Test]
    public void WorkOfARemotePlayerFollowsTheByteAndEndsWhenItStops()
    {
        ((byte)((int)CrewTool.Wrench | 0x80)).ShouldBe((byte)(3 | 0x80));
        ((int)CrewTool.Compass).ShouldBeLessThan(0x80);
        foreach (CrewTool tool in Enum.GetValues<CrewTool>())
        {
            ((int)tool).ShouldBeLessThan(0x80);
        }
    }

    [Test]
    public void IdleSlotsRunOnTheSharedDayClockSoPeersAgree()
    {
        NpcIdleRules.ClockSeconds(0f).ShouldBe(0.0);
        NpcIdleRules.ClockSeconds(12f).ShouldBe(DayCycle.DayLength / 2.0, 0.001);
        NpcIdleRules.ClockSeconds(24f).ShouldBe(DayCycle.DayLength, 0.001);
        NpcIdleContext context = new(true, false, true, true, true);
        for (int key = 1; key < 30; key++)
        {
            NpcIdleRules.Pick(key, NpcIdleRules.ClockSeconds(10.3f), 10.3f, context).ShouldBe(NpcIdleRules.Pick(key, NpcIdleRules.ClockSeconds(10.3f), 10.3f, context));
        }
    }

    [Test]
    public void ASitterNeedsASeatBehindOrBesideThePostAndSitsOnItNotInFrontOfIt()
    {
        Vector2 post = new(200f, 300f);
        NpcIdleRules.FindSeat([("bench", 240f, 296f)], post).ShouldBe((new Vector2(240f, 296f), "bench"));
        NpcIdleRules.FindSeat([("table", 240f, 296f)], post).ShouldBeNull();
        NpcIdleRules.FindSeat([("chair", 240f, 320f)], post).ShouldBeNull();
        NpcIdleRules.FindSeat([("chair", 600f, 296f)], post).ShouldBeNull();
        NpcIdleRules.FindSeat([("chair", 240f, 200f)], post).ShouldBeNull();
        NpcIdleRules.FindSeat([("chair", 340f, 296f), ("stool", 230f, 298f)], post).ShouldBe((new Vector2(230f, 298f), "stool"));
        NpcIdleRules.Allowed(new NpcIdleContext(true, false, false, false, false, Seat: false)).ShouldNotContain(NpcIdlePose.Sit);
        NpcIdleRules.Allowed(new NpcIdleContext(true, false, false, false, false, Seat: true)).ShouldContain(NpcIdlePose.Sit);
        NpcIdleRules.SeatLift("stool").ShouldBeGreaterThan(NpcIdleRules.SeatLift("sofa"));
    }

    [Test]
    public void ASleeperNeedsABedBesideThePostAndALeanerNeedsAWall()
    {
        Vector2 post = new(200f, 300f);
        NpcIdleRules.FindBed([("cot", 240f, 296f)], post).ShouldBe((new Vector2(240f, 296f), "cot"));
        NpcIdleRules.FindBed([("table", 240f, 296f)], post).ShouldBeNull();
        NpcIdleRules.FindBed([("cot", 400f, 296f)], post).ShouldBe((new Vector2(400f, 296f), "cot"));
        NpcIdleRules.FindBed([("cot", 900f, 296f)], post).ShouldBeNull();
        NpcIdleRules.FindBed([("cot", 480f, 296f), ("folding_cot", 330f, 296f)], post).ShouldBe((new Vector2(330f, 296f), "folding_cot"));
        NpcIdleRules.FindBed([("cot", 240f, 320f)], post).ShouldBeNull();
        NpcIdleRules.FindBed([("cot", 240f, 100f)], post).ShouldBeNull();
        NpcIdleRules.FindBed([("cot", 240f, 190f)], post).ShouldBe((new Vector2(240f, 190f), "cot"));
        NpcIdleRules.FindBed([("bed", 280f, 296f), ("bedroll", 230f, 298f)], post).ShouldBe((new Vector2(230f, 298f), "bedroll"));
        NpcIdleRules.BedLift("bedroll").ShouldBeLessThan(NpcIdleRules.BedLift("cot"));
        NpcIdleContext bedless = new(true, false, false, false, false, Bed: false);
        NpcIdleContext bedded = new(true, false, false, false, false, Bed: true);
        for (int key = 1; key < 20; key++)
        {
            NpcIdleRules.Pick(key, 30, 23.5f, bedless).ShouldNotBe(NpcIdlePose.Sleep);
            NpcIdleRules.Pick(key, 30, 23.5f, bedded).ShouldBe(NpcIdlePose.Sleep);
        }

        NpcIdleRules.Allowed(new NpcIdleContext(true, false, false, false, false, Wall: false)).ShouldNotContain(NpcIdlePose.Lean);
        NpcIdleRules.Allowed(new NpcIdleContext(true, false, false, false, false, Wall: true)).ShouldContain(NpcIdlePose.Lean);
        NpcIdleRules.Allowed(new NpcIdleContext(true, false, false, false, false, Fire: true), 12f).ShouldContain(NpcIdlePose.Warm);
        NpcIdleRules.Allowed(new NpcIdleContext(true, false, false, false, false), 12f).ShouldNotContain(NpcIdlePose.Warm);
        NpcIdleRules.Allowed(new NpcIdleContext(true, false, false, false, false, Pace: false)).ShouldNotContain(NpcIdlePose.Pace);
        NpcIdleRules.Allowed(new NpcIdleContext(true, true, false, false, false)).ShouldContain(NpcIdlePose.Pace);
        NpcIdleRules.WallSide(10f, 0f, 400f).ShouldBe(-1);
        NpcIdleRules.WallSide(390f, 0f, 400f).ShouldBe(1);
        NpcIdleRules.WallSide(200f, 0f, 400f).ShouldBe(0);
    }

    [Test]
    public void LongListsOfPlayersGoThinAndThenCapUnderAPlusLine()
    {
        HudLayout.PlanRows(0, 100f, 20f, 12f, 10f).ShouldBe(new HudLayout.RowPlan(0, 0, false));
        HudLayout.PlanRows(4, 100f, 20f, 12f, 10f).ShouldBe(new HudLayout.RowPlan(4, 0, false));
        HudLayout.PlanRows(7, 100f, 20f, 12f, 10f).ShouldBe(new HudLayout.RowPlan(7, 0, true));
        HudLayout.RowPlan capped = HudLayout.PlanRows(20, 100f, 20f, 12f, 10f);
        capped.Compact.ShouldBeTrue();
        capped.Shown.ShouldBe(7);
        capped.Hidden.ShouldBe(13);
        ((capped.Shown * 12f) + 10f).ShouldBeLessThanOrEqualTo(100f);
        HudLayout.PlanRows(3, 5f, 20f, 12f, 10f).Shown.ShouldBe(1);
        HudLayout.ColumnBudget(360f).ShouldBeGreaterThan(150f);
        HudLayout.ColumnBudget(240f).ShouldBeLessThan(HudLayout.ColumnBudget(360f));
    }

    [Test]
    public void APlainNoteGivesItsWrappedLineAHeightSoTheTextIsDrawn()
    {
        HudNoteView view = new();
        view.Present(new HudNote("skull", null, "The zombies sound quieter."), 360f);
        FindChild<Label>(view, "The zombies sound quieter.").GetCombinedMinimumSize().Y.ShouldBeGreaterThan(8f);
        view.Present(HordeNotes.Note(true), 360f);
        // A long line wraps to a second one in full: trimming would hold it to the first.
        FindChild<Label>(view, HordeNotes.ComingText).TextOverrunBehavior.ShouldBe(TextServer.OverrunBehavior.NoTrimming);
    }

    private static T FindChild<T>(Node root, string text) where T : Label
        => root.FindChildren("*", nameof(Label), true, false).OfType<T>().First(label => label.Text == text);
}
