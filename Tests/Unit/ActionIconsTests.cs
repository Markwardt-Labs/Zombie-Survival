namespace Markwardt.ZombieSurvival;

public class ActionIconsTests(Node testScene) : TestClass(testScene)
{
    private static Interaction Make(string prompt, ActionIcon icon, string? second = null, ActionIcon secondIcon = ActionIcon.None, bool refused = false, Action? brace = null)
        => new() { Prompt = prompt, Primary = static () => { }, Icon = icon, Anchor = ActionAnchor.Person(Vector2.Zero), SecondaryPrompt = second, SecondaryIcon = secondIcon, IsRefused = refused, Brace = brace };

    [Test]
    public void PromptsAreClassifiedByTheirWords()
    {
        ActionIcons.FromPrompt("E  Open door").ShouldBe(ActionIcon.Open);
        ActionIcons.FromPrompt("E  Open barricaded door").ShouldBe(ActionIcon.Open);
        ActionIcons.FromPrompt("R  Close door").ShouldBe(ActionIcon.Close);
        ActionIcons.FromPrompt("R  Barricade door (2 planks) [1/5]").ShouldBe(ActionIcon.Barricade);
        ActionIcons.FromPrompt("X  Remove barricade (+2 planks)").ShouldBe(ActionIcon.Unbarricade);
        ActionIcons.FromPrompt("C  Hold to push the wardrobe against the door").ShouldBe(ActionIcon.Brace);
        ActionIcons.FromPrompt("R  Repair door (3 planks)").ShouldBe(ActionIcon.Repair);
        ActionIcons.FromPrompt("E  Hide in the dumpster").ShouldBe(ActionIcon.Hide);
        ActionIcons.FromPrompt("E  Come out").ShouldBe(ActionIcon.Leave);
        ActionIcons.FromPrompt("E  Search the cabinet").ShouldBe(ActionIcon.Search);
        ActionIcons.FromPrompt("E  Enter Marlow House").ShouldBe(ActionIcon.Enter);
        ActionIcons.FromPrompt("Climb the stairs").ShouldBe(ActionIcon.ClimbUp);
        ActionIcons.FromPrompt("Go down the stairs").ShouldBe(ActionIcon.ClimbDown);
        ActionIcons.FromPrompt("Climb the ladder").ShouldBe(ActionIcon.Ladder);
        ActionIcons.FromPrompt("E  Talk to Vera").ShouldBe(ActionIcon.Talk);
        ActionIcons.FromPrompt("E  Recruit Dan (2 beans)").ShouldBe(ActionIcon.Recruit);
        ActionIcons.FromPrompt("E  Trade with Marta").ShouldBe(ActionIcon.Trade);
        ActionIcons.FromPrompt("E  Rest here (set respawn)").ShouldBe(ActionIcon.Rest);
        ActionIcons.FromPrompt("E  Read the contract board").ShouldBe(ActionIcon.Contract);
        ActionIcons.FromPrompt("E  Pick up the bear trap").ShouldBe(ActionIcon.PickUp);
        ActionIcons.FromPrompt("E  Unlock the safe (red key)").ShouldBe(ActionIcon.Unlock);
        ActionIcons.FromPrompt("E  Pick the lock (lockpick set)").ShouldBe(ActionIcon.Unlock);
        ActionIcons.FromPrompt("E  Clear the rubble").ShouldBe(ActionIcon.Smash);
        ActionIcons.FromPrompt("E  Hold to chop the live cable with your axe").ShouldBe(ActionIcon.Smash);
        ActionIcons.FromPrompt("E  Hold to throw the breaker").ShouldBe(ActionIcon.Switch);
        ActionIcons.FromPrompt("E  Hold to tune the car radio").ShouldBe(ActionIcon.Radio);
        ActionIcons.FromPrompt("E  Collect rain water (3)").ShouldBe(ActionIcon.Collect);
        ActionIcons.FromPrompt("E  Pick berries").ShouldBe(ActionIcon.Forage);
        ActionIcons.FromPrompt("E  Fish (hold, until something bites)").ShouldBe(ActionIcon.Fish);
        ActionIcons.FromPrompt("E  Feed Rex (can of beans)").ShouldBe(ActionIcon.Pet);
        ActionIcons.FromPrompt("E  Survey Mercy Checkpoint: claim it as an outpost").ShouldBe(ActionIcon.Map);
        ActionIcons.FromPrompt("E  Eat a meal (1 beans from stash)").ShouldBe(ActionIcon.Eat);
        ActionIcons.FromPrompt("E  Frobnicate").ShouldBe(ActionIcon.Switch);
        ActionIcons.FromPrompt(null).ShouldBe(ActionIcon.Inspect);
    }

    [Test]
    public void PromptsThatOnlyExplainAreBlocked()
    {
        ActionIcons.FromPrompt("Zombies are too close to hide").ShouldBe(ActionIcon.Blocked);
        ActionIcons.FromPrompt("Locked: needs a lockpick set or a key").ShouldBe(ActionIcon.Blocked);
        ActionIcons.FromPrompt("A demolitions specialist is needed").ShouldBe(ActionIcon.Blocked);
        ActionIcons.FromPrompt("Vera is hiding: clear the building first").ShouldBe(ActionIcon.Blocked);
    }

    [Test]
    public void EveryGateKindHasAnIconInEveryKindOfZone()
    {
        foreach (GateKind kind in Enum.GetValues<GateKind>())
        {
            foreach (ZoneKind zone in Enum.GetValues<ZoneKind>())
            {
                ActionIcons.ForGate(kind, zone, GateSide.North).ShouldNotBe(ActionIcon.None);
                ActionIcons.ForGate(kind, zone, GateSide.South).ShouldNotBe(ActionIcon.Blocked);
            }
        }

        ActionIcons.ForGate(GateKind.StairsUp, ZoneKind.Room, GateSide.North).ShouldBe(ActionIcon.ClimbUp);
        ActionIcons.ForGate(GateKind.StairsDown, ZoneKind.Room, GateSide.North).ShouldBe(ActionIcon.ClimbDown);
        ActionIcons.ForGate(GateKind.RoofLadder, ZoneKind.Street, GateSide.North).ShouldBe(ActionIcon.Ladder);
        ActionIcons.ForGate(GateKind.FrontDoor, ZoneKind.Street, GateSide.North).ShouldBe(ActionIcon.Enter);
        ActionIcons.ForGate(GateKind.FrontDoor, ZoneKind.Room, GateSide.South).ShouldBe(ActionIcon.Leave);
    }

    [Test]
    public void EveryManorFurnishingAndLockMethodHasAnIcon()
    {
        foreach (ManorSpecial special in Enum.GetValues<ManorSpecial>().Where(s => s != ManorSpecial.None))
        {
            ActionIcons.ForSpecial(special).ShouldNotBe(ActionIcon.Switch);
        }

        foreach (LockMethod method in Enum.GetValues<LockMethod>())
        {
            ActionIcons.ForLock(method).ShouldNotBe(ActionIcon.None);
        }

        ActionIcons.ForLock(LockMethod.Force).ShouldBe(ActionIcon.Smash);
        ActionIcons.ForLock(LockMethod.None).ShouldBe(ActionIcon.Lock);
    }

    [Test]
    public void EveryIconHasPaintedArtOfTheExpectedSize()
    {
        Enum.GetValues<ActionIcon>().Where(i => i != ActionIcon.None).ShouldAllBe(i => ActionIconArt.Painted.Contains(i));
        foreach (ActionIcon icon in ActionIconArt.Painted)
        {
            foreach (bool blocked in new[] { false, true })
            {
                PixelCanvas canvas = ActionIconArt.Paint(icon, blocked);
                canvas.Width.ShouldBe(ActionIconArt.Size);
                canvas.Height.ShouldBe(ActionIconArt.Size);
                int solid = 0;
                for (int y = 0; y < canvas.Height; y++)
                {
                    for (int x = 0; x < canvas.Width; x++)
                    {
                        solid += canvas.Get(x, y).A > 0.5f ? 1 : 0;
                    }
                }

                if (icon != ActionIcon.None)
                {
                    solid.ShouldBeGreaterThan(20, icon.ToString());
                }
            }
        }
    }

    [Test]
    public void KeycapsAreWiderForLongKeyNames()
    {
        KeycapArt.Width("E").ShouldBe(9);
        KeycapArt.Width("R").ShouldBe(9);
        KeycapArt.Width("Space").ShouldBeGreaterThan(KeycapArt.Width("E"));
        KeycapArt.Width("Shift").ShouldBe(KeycapArt.Width("Space"));
        KeycapArt.Width("Tab").ShouldBeLessThan(KeycapArt.Width("Shift"));
        KeycapArt.TextOf("Escape").ShouldBe("ESC");
        KeycapArt.TextOf("Backspace").ShouldBe("BKSP");
        KeycapArt.TextOf("Semicolon").ShouldBe("SEMIC");
        KeycapArt.TextOf(string.Empty).ShouldBe("-");
        foreach (string label in new[] { "E", "Space", "Shift", "F11", "-" })
        {
            PixelCanvas cap = KeycapArt.Paint(label);
            cap.Width.ShouldBe(KeycapArt.Width(label));
            cap.Height.ShouldBe(KeycapArt.Height);
        }
    }

    [Test]
    public void ChipsAreTheMainActionThenOneForEachSecondaryKey()
    {
        IReadOnlyList<ActionChip> chips = ActionChips.Build(Make("E  Open door", ActionIcon.Open, "R  Barricade door (2 planks)    C  Hold to push the wardrobe    X  Pull the furniture away", ActionIcon.Barricade));
        chips.Select(c => (c.Icon, c.Action)).ShouldBe(
        [
            (ActionIcon.Open, "interact"),
            (ActionIcon.Barricade, "secondary"),
            (ActionIcon.Brace, "brace"),
            (ActionIcon.Unbarricade, "unbarricade"),
        ]);
        chips[0].Label.ShouldBe("Open door");
        chips[1].Label.ShouldBe("Barricade door (2 planks)");
    }

    [Test]
    public void ARefusedInteractionIsOneBlockedChipWithoutAKey()
    {
        IReadOnlyList<ActionChip> chips = ActionChips.Build(Interaction.Refused("Zombies are too close to hide", ActionIcon.Hide, ActionAnchor.Person(Vector2.Zero)));
        chips.Count.ShouldBe(1);
        chips[0].Icon.ShouldBe(ActionIcon.Hide);
        chips[0].Blocked.ShouldBeTrue();
        chips[0].Action.ShouldBeNull();
    }

    [Test]
    public void APromptWithAnotherKeyTokenUsesThatKey()
    {
        IReadOnlyList<ActionChip> chips = ActionChips.Build(Make("R  Barricade door (2 planks)", ActionIcon.Barricade, "C  Hold to push the wardrobe"));
        chips.Select(c => c.Action).ShouldBe(["secondary", "brace"]);
        ActionChips.Build(Make("The dog wags its tail", ActionIcon.Pet)).Single().Action.ShouldBeNull();
    }
}
