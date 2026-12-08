namespace Markwardt.ZombieSurvival;

public class DoorToggleTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void AShutDoorOffersOpeningAndAnOpenDoorOffersClosing()
    {
        DoorState door = new(70f);
        DoorToggle.Available(door).ShouldBeTrue();
        DoorToggle.Prompt(door).ShouldBe("Z  Open door");
        door.Open = true;
        DoorToggle.Available(door).ShouldBeTrue();
        DoorToggle.Prompt(door).ShouldBe("Z  Close door");
    }

    [Test]
    public void ABrokenDoorOffersNothing()
    {
        DoorState door = new(70f);
        door.Hit(10000f);
        DoorToggle.Available(door).ShouldBeFalse();
        DoorToggle.Prompt(door).ShouldBeNull();
    }

    [Test]
    public void ABarricadedShutDoorOpensButShowsNoChipBecauseTheMainKeyDoesTheSame()
    {
        DoorState door = new(70f);
        door.AddBarricade();
        DoorToggle.Available(door).ShouldBeTrue();
        DoorToggle.Prompt(door).ShouldBeNull();
        door.Open = true;
        DoorToggle.Prompt(door).ShouldBe("Z  Close door");
    }

    [Test]
    public void ADoorWithFurnitureAgainstItCannotBeOpened()
    {
        DoorState door = new(70f);
        door.AddBrace(0, 1).ShouldBeTrue();
        DoorToggle.Available(door).ShouldBeFalse();
        DoorToggle.Prompt(door).ShouldBeNull();
    }

    [Test]
    public void TheKeyIsBoundToZByDefaultAndAnOldSettingsFileStillGetsIt()
    {
        KeyBindings.ActionOfToken("Z  Open door").ShouldBe("open_door");
        GameInput.OpenDoor.ToString().ShouldBe("open_door");
        BindingTable old = BindingTable.FromSaved(KeyBindings.Catalog, new Dictionary<string, string[]> { ["interact"] = ["G"] });
        old.Get("open_door", 0).ShouldBe(Key.Z);
        BindingTable fresh = BindingTable.FromSaved(KeyBindings.Catalog, null);
        fresh.Get("open_door", 0).ShouldBe(Key.Z);
    }

    [Test]
    public void TheMarkerShowsAnOpenOrCloseChipOnTheDoorKey()
    {
        Interaction shut = Make("Z  Open door    R  Barricade door (2 planks) [0/5]");
        IReadOnlyList<ActionChip> chips = ActionChips.Build(shut);
        chips.Count.ShouldBe(3);
        chips[1].Icon.ShouldBe(ActionIcon.Open);
        chips[1].Action.ShouldBe("open_door");
        chips[2].Action.ShouldBe("secondary");
        Interaction open = Make("Z  Close door");
        ActionChips.Build(open)[1].Icon.ShouldBe(ActionIcon.Close);
    }

    private static Interaction Make(string second)
        => new() { Prompt = "E  Go through the door", Primary = static () => { }, Icon = ActionIcon.Travel, Anchor = ActionAnchor.Person(Vector2.Zero), SecondaryPrompt = second, SecondaryIcon = ActionIcon.Barricade };
}
