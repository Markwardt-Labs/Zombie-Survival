namespace Markwardt.ZombieSurvival;

public class ActionIconsTests(Node testScene) : TestClass(testScene)
{
    private static Interaction Make(string prompt, ActionIcon icon, string? second = null, ActionIcon secondIcon = ActionIcon.None, bool refused = false, Action? brace = null)
        => new() { Prompt = prompt, Primary = static () => { }, Icon = icon, Anchor = ActionAnchor.Person(Vector2.Zero), SecondaryPrompt = second, SecondaryIcon = secondIcon, IsRefused = refused, Brace = brace };

    [Test]
    public void PromptsAreClassifiedByTheirWords()
    {
        (string Prompt, ActionIcon Icon)[] cases =
        [
            ("E  Open door", ActionIcon.Open),
            ("E  Open barricaded door", ActionIcon.Open),
            ("R  Close door", ActionIcon.Close),
            ("R  Barricade door (2 planks) [1/5]", ActionIcon.Barricade),
            ("X  Remove barricade (+2 planks)", ActionIcon.Unbarricade),
            ("C  Hold to push the wardrobe against the door", ActionIcon.Brace),
            ("R  Repair door (3 planks)", ActionIcon.Repair),
            ("E  Hide in the dumpster", ActionIcon.Hide),
            ("E  Come out", ActionIcon.Hide),
            ("E  Search the cabinet", ActionIcon.Search),
            ("E  Check the snare", ActionIcon.Search),
            ("E  Enter Marlow House", ActionIcon.Travel),
            ("E  Board the sewer boat", ActionIcon.Travel),
            ("E  Take the alley", ActionIcon.Travel),
            ("Climb the stairs", ActionIcon.TravelUp),
            ("Climb the ladder", ActionIcon.TravelUp),
            ("Climb up the manhole", ActionIcon.TravelUp),
            ("Go down the stairs", ActionIcon.TravelDown),
            ("Go down to the street", ActionIcon.TravelDown),
            ("Climb down the manhole", ActionIcon.TravelDown),
            ("E  Talk to Vera", ActionIcon.Talk),
            ("E  Recruit Dan (2 beans)", ActionIcon.Recruit),
            ("E  Trade with Marta", ActionIcon.Trade),
            ("E  Give 2 medicine to the traveler", ActionIcon.Trade),
            ("E  Rest here (set respawn)", ActionIcon.Rest),
            ("E  Sit by the fire", ActionIcon.Fire),
            ("E  Read the contract board", ActionIcon.Read),
            ("E  Pick up the bear trap", ActionIcon.Take),
            ("E  Pick berries", ActionIcon.Take),
            ("E  Collect rain water (3)", ActionIcon.Take),
            ("E  Fish (hold, until something bites)", ActionIcon.Take),
            ("E  Unlock the safe (red key)", ActionIcon.Unlock),
            ("E  Pick the lock (lockpick set)", ActionIcon.Unlock),
            ("E  Clear the rubble", ActionIcon.Smash),
            ("E  Hold to chop the live cable with your axe", ActionIcon.Smash),
            ("E  Hold to throw the breaker", ActionIcon.Use),
            ("E  Hold to tune the car radio", ActionIcon.Use),
            ("E  Survey Mercy Checkpoint: claim it as an outpost", ActionIcon.Use),
            ("E  Feed Rex (can of beans)", ActionIcon.Pet),
            ("E  Eat a meal (1 can of beans from storage)", ActionIcon.Eat),
            ("E  Dress the soldier's wound (bandage)", ActionIcon.Heal),
            ("E  Frobnicate", ActionIcon.Use),
        ];
        foreach ((string prompt, ActionIcon icon) in cases)
        {
            ActionIcons.FromPrompt(prompt).ShouldBe(icon, prompt);
        }

        ActionIcons.FromPrompt(null).ShouldBe(ActionIcon.Read);
    }

    [Test]
    public void PromptsThatSayWhatIsMissingGiveTheBlockedIcon()
    {
        ActionIcons.FromPrompt("Zombies are too close to hide").ShouldBe(ActionIcon.Blocked);
        ActionIcons.FromPrompt("Locked: needs a lockpick set or a key").ShouldBe(ActionIcon.Blocked);
        ActionIcons.FromPrompt("A demolitions specialist is needed").ShouldBe(ActionIcon.Blocked);
        ActionIcons.FromPrompt("Vera is hiding: clear the building first").ShouldBe(ActionIcon.Blocked);
    }

    [Test]
    public void EveryGateKindIsTheTravelFamilyWithUpAndDownWhereTheWayIsVertical()
    {
        ActionIcon[] family = [ActionIcon.Travel, ActionIcon.TravelUp, ActionIcon.TravelDown];
        foreach (GateKind kind in Enum.GetValues<GateKind>())
        {
            foreach (ZoneKind zone in Enum.GetValues<ZoneKind>())
            {
                family.ShouldContain(ActionIcons.ForGate(kind, zone, GateSide.North), $"{kind} {zone}");
                family.ShouldContain(ActionIcons.ForGate(kind, zone, GateSide.South), $"{kind} {zone}");
            }
        }

        ActionIcons.ForGate(GateKind.StairsUp, ZoneKind.Room, GateSide.North).ShouldBe(ActionIcon.TravelUp);
        ActionIcons.ForGate(GateKind.StairsDown, ZoneKind.Room, GateSide.North).ShouldBe(ActionIcon.TravelDown);
        ActionIcons.ForGate(GateKind.RoofLadder, ZoneKind.Street, GateSide.North).ShouldBe(ActionIcon.TravelUp);
        ActionIcons.ForGate(GateKind.RoofLadder, ZoneKind.Roof, GateSide.North).ShouldBe(ActionIcon.TravelDown);
        ActionIcons.ForGate(GateKind.Manhole, ZoneKind.Street, GateSide.North).ShouldBe(ActionIcon.TravelDown);
        ActionIcons.ForGate(GateKind.Manhole, ZoneKind.Tunnel, GateSide.South).ShouldBe(ActionIcon.TravelUp);
        ActionIcons.ForGate(GateKind.FrontDoor, ZoneKind.Street, GateSide.North).ShouldBe(ActionIcon.Travel);
        ActionIcons.ForGate(GateKind.FrontDoor, ZoneKind.Room, GateSide.South).ShouldBe(ActionIcon.Travel);
        ActionIcons.ForGate(GateKind.LargeSewer, ZoneKind.Street, GateSide.North).ShouldBe(ActionIcon.Travel);
        ActionIcons.ForGate(GateKind.Alley, ZoneKind.Street, GateSide.North).ShouldBe(ActionIcon.Travel);
    }

    [Test]
    public void EveryManorFurnishingAndLockMethodHasAnIcon()
    {
        foreach (ManorSpecial special in Enum.GetValues<ManorSpecial>().Where(s => s != ManorSpecial.None))
        {
            ActionIcons.ForSpecial(special).ShouldNotBe(ActionIcon.Use);
        }

        foreach (LockMethod method in Enum.GetValues<LockMethod>())
        {
            ActionIcons.ForLock(method).ShouldNotBe(ActionIcon.None);
        }

        ActionIcons.ForLock(LockMethod.Force).ShouldBe(ActionIcon.Smash);
        ActionIcons.ForLock(LockMethod.None).ShouldBe(ActionIcon.Lock);
        ActionIcons.ForSpecial(ManorSpecial.Bed).ShouldBe(ActionIcon.Rest);
        ActionIcons.ForSpecial(ManorSpecial.Workbench).ShouldBe(ActionIcon.Repair);
    }

    [Test]
    public void EveryIconHasPaintedArtOfTheExpectedSize()
    {
        Enum.GetValues<ActionIcon>().Where(i => i != ActionIcon.None).ShouldAllBe(i => ActionIconArt.Painted.Contains(i));
        foreach (ActionIcon icon in ActionIconArt.Painted.Where(i => i != ActionIcon.None))
        {
            foreach (bool blocked in new[] { false, true })
            {
                PixelCanvas canvas = ActionIconArt.Paint(icon, blocked);
                canvas.Width.ShouldBe(ActionIconArt.Size);
                canvas.Height.ShouldBe(ActionIconArt.Size);
                Solid(canvas).ShouldBeGreaterThan(20, icon.ToString());
            }
        }
    }

    [Test]
    public void NoTwoIconsLookTheSameAndTheTwinsDifferClearly()
    {
        List<ActionIcon> icons = [.. Enum.GetValues<ActionIcon>().Where(i => i != ActionIcon.None)];
        for (int i = 0; i < icons.Count; i++)
        {
            for (int j = i + 1; j < icons.Count; j++)
            {
                Differing(icons[i], icons[j]).ShouldBeGreaterThan(0, $"{icons[i]} and {icons[j]}");
            }
        }

        Differing(ActionIcon.Lock, ActionIcon.Unlock).ShouldBeGreaterThanOrEqualTo(8);
        Differing(ActionIcon.Open, ActionIcon.Close).ShouldBeGreaterThanOrEqualTo(8);
        Differing(ActionIcon.TravelUp, ActionIcon.TravelDown).ShouldBeGreaterThanOrEqualTo(8);
        Differing(ActionIcon.Travel, ActionIcon.TravelUp).ShouldBeGreaterThanOrEqualTo(8);
        Differing(ActionIcon.Barricade, ActionIcon.Unbarricade).ShouldBeGreaterThanOrEqualTo(8);
        Differing(ActionIcon.Craft, ActionIcon.Repair).ShouldBeGreaterThanOrEqualTo(8);
    }

    private static int Solid(PixelCanvas canvas)
    {
        int solid = 0;
        for (int y = 0; y < canvas.Height; y++)
        {
            for (int x = 0; x < canvas.Width; x++)
            {
                solid += canvas.Get(x, y).A > 0.5f ? 1 : 0;
            }
        }

        return solid;
    }

    private static int Differing(ActionIcon a, ActionIcon b)
    {
        PixelCanvas first = ActionIconArt.Paint(a, false);
        PixelCanvas second = ActionIconArt.Paint(b, false);
        int count = 0;
        for (int y = 0; y < first.Height; y++)
        {
            for (int x = 0; x < first.Width; x++)
            {
                count += first.Get(x, y) != second.Get(x, y) ? 1 : 0;
            }
        }

        return count;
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
        IReadOnlyList<ActionChip> chips = ActionChips.Build(Make("E  Open door", ActionIcon.Open, "R  Barricade door (2 planks)    C  Hold to push the wardrobe    X  Hold to pull the furniture away", ActionIcon.Barricade));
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
