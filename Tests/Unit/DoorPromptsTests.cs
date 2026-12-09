namespace Markwardt.ZombieSurvival;

public class DoorPromptsTests(Node testScene) : TestClass(testScene)
{
    private static readonly string braceChip = "C  Hold to push the wardrobe against the door";

    private static DoorState Make(string state)
    {
        DoorState door = new(70f);
        switch (state)
        {
            case "open":
                door.Open = true;
                break;
            case "barricaded":
                door.AddBarricade();
                break;
            case "barricaded open":
                door.AddBarricade();
                door.Open = true;
                break;
            case "braced":
                door.AddBrace(0, 1);
                break;
            case "broken":
                door.Hit(10000f);
                break;
        }

        return door;
    }

    private static readonly string[] states = ["shut", "open", "barricaded", "barricaded open", "braced", "broken"];

    private static Interaction Build(DoorPrompt prompt)
        => new() { Prompt = prompt.Prompt, Primary = static () => { }, Icon = prompt.Icon, Anchor = ActionAnchor.Person(Vector2.Zero), SecondaryPrompt = prompt.Second, SecondaryIcon = prompt.SecondIcon, IsRefused = prompt.Refused };

    [Test]
    public void NoTwoChipsOfAGateDoorShareAnIconInAnyState()
    {
        foreach (string state in states)
        {
            foreach (int planks in new[] { 0, 2, 5 })
            {
                DoorState door = Make(state);
                DoorPrompt prompt = DoorPrompts.Gate(door, "Enter the building", ActionIcon.Travel, planks, door.Braced || door.Open ? null : braceChip);
                IReadOnlyList<ActionChip> chips = ActionChips.Build(Build(prompt));
                chips.Select(c => c.Icon).ShouldBeUnique($"{state} with {planks} planks");
            }
        }
    }

    [Test]
    public void NoTwoChipsOfADoorwayShareAnIconInAnyState()
    {
        foreach (string state in states)
        {
            foreach (int planks in new[] { 0, 2, 5 })
            {
                DoorState door = Make(state);
                DoorPrompt? prompt = DoorPrompts.Doorway(door, planks, door.Braced || door.Open ? null : braceChip);
                if (prompt != null)
                {
                    ActionChips.Build(Build(prompt)).Select(c => c.Icon).ShouldBeUnique($"{state} with {planks} planks");
                }
            }
        }
    }

    [Test]
    public void GoingThroughAShutGateDoorShowsTheTravelIconAndOpeningItShowsTheOpenIcon()
    {
        DoorPrompt shut = DoorPrompts.Gate(Make("shut"), "Enter the building", ActionIcon.Travel, 0, null);
        IReadOnlyList<ActionChip> chips = ActionChips.Build(Build(shut));
        chips[0].Icon.ShouldBe(ActionIcon.Travel);
        chips[1].Icon.ShouldBe(ActionIcon.Open);
        chips[1].Action.ShouldBe("open_door");
        DoorPrompt stairs = DoorPrompts.Gate(Make("shut"), "Climb the stairs", ActionIcon.TravelUp, 0, null);
        ActionChips.Build(Build(stairs))[0].Icon.ShouldBe(ActionIcon.TravelUp);
    }

    [Test]
    public void AnOpenGateDoorGoesThroughOnEAndClosesOnZ()
    {
        IReadOnlyList<ActionChip> chips = ActionChips.Build(Build(DoorPrompts.Gate(Make("open"), "Enter the building", ActionIcon.Travel, 0, null)));
        chips.Select(c => c.Icon).ShouldBe([ActionIcon.Travel, ActionIcon.Close]);
    }

    [Test]
    public void ABarricadedOrBracedGateDoorShowsTheOpenIconBecauseTheMainKeyDoesNotGoThrough()
    {
        DoorPrompt barricaded = DoorPrompts.Gate(Make("barricaded"), "Enter the building", ActionIcon.Travel, 0, null);
        barricaded.Prompt.ShouldBe("E  Open barricaded door");
        barricaded.Icon.ShouldBe(ActionIcon.Open);
        DoorPrompt braced = DoorPrompts.Gate(Make("braced"), "Enter the building", ActionIcon.Travel, 0, null);
        braced.Refused.ShouldBeTrue();
        braced.Icon.ShouldBe(ActionIcon.Open);
    }

    [Test]
    public void ADoorwayOpensAndClosesOnEWithTheOpenAndCloseIcons()
    {
        DoorPrompts.Doorway(Make("shut"), 0, null)!.Icon.ShouldBe(ActionIcon.Open);
        DoorPrompts.Doorway(Make("open"), 0, null)!.Icon.ShouldBe(ActionIcon.Close);
        DoorPrompts.Doorway(Make("barricaded"), 0, null)!.Icon.ShouldBe(ActionIcon.Open);
    }

    [Test]
    public void AnOpenDoorwayCanAlwaysBeClosedAndBarricadedNoMatterWhoStandsInTheGap()
    {
        DoorPrompt? prompt = DoorPrompts.Doorway(Make("open"), 5, null);
        prompt.ShouldNotBeNull();
        prompt.Refused.ShouldBeFalse();
        prompt.Primary.ShouldBe(DoorPrimary.Close);
        prompt.Icon.ShouldBe(ActionIcon.Close);
        prompt.Extra.ShouldBe(DoorExtra.Barricade);
        ActionChips.Build(Build(prompt)).ShouldAllBe(c => !c.Blocked);
    }

    [Test]
    public void ABrokenDoorwayOffersRepairOnlyWithPlanks()
    {
        DoorPrompts.Doorway(Make("broken"), 2, null).ShouldBeNull();
        DoorPrompt? repair = DoorPrompts.Doorway(Make("broken"), 3, null);
        repair.ShouldNotBeNull();
        repair.Primary.ShouldBe(DoorPrimary.Repair);
        repair.Icon.ShouldBe(ActionIcon.Repair);
    }
}
