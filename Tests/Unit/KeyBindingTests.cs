namespace Markwardt.ZombieSurvival;

public class KeyBindingTests(Node testScene) : TestClass(testScene)
{
    private static BindingTable Fresh()
        => new(KeyBindings.Catalog);

    [Test]
    public void DefaultsKeepTheOriginalLayout()
    {
        BindingTable table = Fresh();
        table.Get("interact", 0).ShouldBe(Key.E);
        table.Get("move_left", 0).ShouldBe(Key.A);
        table.Get("move_left", 1).ShouldBe(Key.Left);
        table.Get("menu", 0).ShouldBe(Key.Tab);
        table.Get("inventory", 0).ShouldBe(Key.I);
        table.Get("inventory", 1).ShouldBe(Key.None);
        table.Get("sprint", 1).ShouldBe(Key.None);
        table.Keys("attack").ShouldBe([Key.Space]);
        table.IsCustom().ShouldBeFalse();
        table.ToSaved().ShouldBeEmpty();
    }

    [Test]
    public void EveryInputActionIsInTheCatalogOnce()
    {
        HashSet<string> catalog = KeyBindings.Catalog.Select(a => a.Name).ToHashSet();
        catalog.Count.ShouldBe(KeyBindings.Catalog.Count);
        List<string> declared = typeof(GameInput).GetFields().Where(f => f.FieldType == typeof(StringName)).Select(f => ((StringName)f.GetValue(null)!).ToString()).ToList();
        declared.Count.ShouldBeGreaterThan(15);
        foreach (string name in declared)
        {
            catalog.ShouldContain(name);
        }
    }

    [Test]
    public void NoTwoDefaultsShareAKey()
    {
        List<Key> all = KeyBindings.Catalog.SelectMany(a => a.Defaults).ToList();
        all.Distinct().Count().ShouldBe(all.Count);
    }

    [Test]
    public void ABindToAFreeKeyChangesOnlyThatSlot()
    {
        BindingTable table = Fresh();
        RebindResult result = table.Rebind("interact", 0, Key.G);
        result.Applied.ShouldBeTrue();
        result.Displaced.ShouldBeNull();
        table.Get("interact", 0).ShouldBe(Key.G);
        table.Holder(Key.E).ShouldBeNull();
        table.ToSaved().Keys.ShouldBe(["interact"]);
    }

    [Test]
    public void ABindToAKeyInUseSwapsWithTheReplacedKey()
    {
        BindingTable table = Fresh();
        RebindResult result = table.Rebind("interact", 0, Key.Q);
        result.Applied.ShouldBeTrue();
        result.Displaced.ShouldBe("quick_heal");
        result.Message.ShouldContain("Swapped");
        table.Get("interact", 0).ShouldBe(Key.Q);
        table.Get("quick_heal", 0).ShouldBe(Key.E);
        table.ToSaved().Keys.OrderBy(k => k).ShouldBe(["interact", "quick_heal"]);
    }

    [Test]
    public void SwappingTwoSlotsOfOneActionKeepsBothKeys()
    {
        BindingTable table = Fresh();
        table.Rebind("move_left", 0, Key.Left).Applied.ShouldBeTrue();
        table.Get("move_left", 0).ShouldBe(Key.Left);
        table.Get("move_left", 1).ShouldBe(Key.A);
    }

    [Test]
    public void AnAlternateKeyCannotTakeTheOnlyKeyOfAnotherAction()
    {
        BindingTable table = Fresh();
        RebindResult result = table.Rebind("sprint", 1, Key.E);
        result.Applied.ShouldBeFalse();
        result.Message.ShouldContain("Interact");
        table.Get("interact", 0).ShouldBe(Key.E);
        table.Get("sprint", 1).ShouldBe(Key.None);
        table.IsCustom().ShouldBeFalse();
    }

    [Test]
    public void AnAlternateKeyMayTakeASpareKeyOfAnotherAction()
    {
        BindingTable table = Fresh();
        RebindResult result = table.Rebind("sprint", 1, Key.Up);
        result.Applied.ShouldBeTrue();
        result.Displaced.ShouldBe("move_up");
        table.Keys("move_up").ShouldBe([Key.W]);
        table.Keys("sprint").ShouldBe([Key.Shift, Key.Up]);
    }

    [Test]
    public void EscapeAndReservedKeysAreRefused()
    {
        BindingTable table = Fresh();
        table.Rebind("interact", 0, Key.Escape).Applied.ShouldBeFalse();
        table.Rebind("interact", 0, Key.Key3).Applied.ShouldBeFalse();
        table.Rebind("interact", 0, Key.None).Applied.ShouldBeFalse();
        table.Rebind("pause", 0, Key.P).Applied.ShouldBeFalse();
        table.Rebind("nonsense", 0, Key.P).Applied.ShouldBeFalse();
        table.Get("interact", 0).ShouldBe(Key.E);
        table.IsCustom().ShouldBeFalse();
    }

    [Test]
    public void BindingTheKeyAlreadyThereChangesNothing()
    {
        BindingTable table = Fresh();
        table.Rebind("interact", 0, Key.E).Applied.ShouldBeFalse();
    }

    [Test]
    public void OnlyTheSecondKeyCanBeCleared()
    {
        BindingTable table = Fresh();
        table.Clear("move_up", 0).ShouldBeFalse();
        table.Clear("move_up", 1).ShouldBeTrue();
        table.Keys("move_up").ShouldBe([Key.W]);
        table.Clear("move_up", 1).ShouldBeFalse();
    }

    [Test]
    public void ResetPutsEverythingBack()
    {
        BindingTable table = Fresh();
        table.Rebind("interact", 0, Key.G);
        table.Rebind("move_up", 1, Key.P);
        table.IsCustom().ShouldBeTrue();
        table.ResetAll();
        table.IsCustom().ShouldBeFalse();
        table.Get("interact", 0).ShouldBe(Key.E);
        table.Keys("move_up").ShouldBe([Key.W, Key.Up]);
    }

    [Test]
    public void SavedBindingsComeBackAsTheyWere()
    {
        BindingTable table = Fresh();
        table.Rebind("interact", 0, Key.Q);
        table.Rebind("move_up", 1, Key.G);
        table.Clear("move_up", 1);
        string json = JsonSerializer.Serialize(table.ToSaved());
        Dictionary<string, string[]> saved = JsonSerializer.Deserialize<Dictionary<string, string[]>>(json)!;
        BindingTable loaded = BindingTable.FromSaved(KeyBindings.Catalog, saved);
        foreach (KeyAction action in KeyBindings.Catalog)
        {
            for (int slot = 0; slot < BindingTable.Slots; slot++)
            {
                loaded.Get(action.Name, slot).ShouldBe(table.Get(action.Name, slot));
            }
        }
    }

    [Test]
    public void AnOldSettingsFileWithoutBindingsGivesTheDefaults()
    {
        BindingTable none = BindingTable.FromSaved(KeyBindings.Catalog, null);
        none.IsCustom().ShouldBeFalse();
        BindingTable empty = BindingTable.FromSaved(KeyBindings.Catalog, new Dictionary<string, string[]>());
        empty.IsCustom().ShouldBeFalse();
    }

    [Test]
    public void UnknownActionsAndKeyNamesInASavedFileAreIgnored()
    {
        Dictionary<string, string[]> saved = new()
        {
            ["teleport"] = ["G"],
            ["interact"] = ["NotAKey", "99999"],
            ["flashlight"] = ["Escape"],
            ["reload"] = ["G"],
        };
        BindingTable table = BindingTable.FromSaved(KeyBindings.Catalog, saved);
        table.Get("interact", 0).ShouldBe(Key.E);
        table.Get("flashlight", 0).ShouldBe(Key.F);
        table.Get("reload", 0).ShouldBe(Key.G);
    }

    [Test]
    public void ASavedFileWithTheSameKeyTwiceKeepsOnlyTheFirstOwner()
    {
        Dictionary<string, string[]> saved = new()
        {
            ["reload"] = ["G"],
            ["interact"] = ["G", "H"],
            ["quick_heal"] = ["Key1"],
        };
        BindingTable table = BindingTable.FromSaved(KeyBindings.Catalog, saved);
        table.Get("reload", 0).ShouldBe(Key.G);
        table.Keys("interact").ShouldBe([Key.H]);
        table.Get("quick_heal", 0).ShouldBe(Key.Q);
        foreach (KeyAction action in KeyBindings.Catalog)
        {
            foreach (Key key in table.Keys(action.Name))
            {
                table.Holder(key)!.Value.Action.ShouldBe(action.Name);
            }
        }
    }

    [Test]
    public void ASavedKeyTakenFromAnUnchangedActionLeavesThatActionWithoutIt()
    {
        BindingTable table = BindingTable.FromSaved(KeyBindings.Catalog, new Dictionary<string, string[]> { ["interact"] = ["Q"] });
        table.Get("interact", 0).ShouldBe(Key.Q);
        table.Get("quick_heal", 0).ShouldBe(Key.None);
    }

    [Test]
    public void PromptTokensNameTheirAction()
    {
        KeyBindings.ActionOfToken("E  Open door").ShouldBe("interact");
        KeyBindings.ActionOfToken("R  Close door").ShouldBe("secondary");
        KeyBindings.ActionOfToken("X  Remove barricade (+2 planks)").ShouldBe("unbarricade");
        KeyBindings.ActionOfToken("C  Hold to push").ShouldBe("brace");
        KeyBindings.WithoutToken("R  Barricade door (2 planks) [1/5]").ShouldBe("Barricade door (2 planks) [1/5]");
    }

    [Test]
    public void PromptsWithoutATokenHaveNoAction()
    {
        KeyBindings.ActionOfToken("Blocked by furniture").ShouldBeNull();
        KeyBindings.ActionOfToken("Escape the area").ShouldBeNull();
        KeyBindings.ActionOfToken("E Open").ShouldBeNull();
        KeyBindings.ActionOfToken(null).ShouldBeNull();
        KeyBindings.HasToken(string.Empty).ShouldBeFalse();
        KeyBindings.WithoutToken("Blocked by furniture").ShouldBe("Blocked by furniture");
        KeyBindings.WithoutToken(null).ShouldBe(string.Empty);
    }

    [Test]
    public void ThePauseHintsFollowTheBindings()
    {
        string Label(string action) => action switch { "interact" => "G", "move_up" => "W", "move_left" => "A", "move_down" => "S", "move_right" => "D", _ => "Z" };
        List<string> lines = KeyBindings.PauseHints(Label).ToList();
        lines[0].ShouldContain("Move  WASD");
        lines.Any(l => l.Contains("Interact  G", StringComparison.Ordinal)).ShouldBeTrue();
        lines.Any(l => l.Contains("Crouch (hold)  Z", StringComparison.Ordinal)).ShouldBeTrue();
        lines.Any(l => l.Contains("Journal  Z", StringComparison.Ordinal)).ShouldBeTrue();
        lines.Any(l => l.Contains("Base  Z", StringComparison.Ordinal)).ShouldBeTrue();
        KeyBindings.PauseHints(Label, action => action != "base").Any(l => l.Contains("Base  ", StringComparison.Ordinal)).ShouldBeFalse();
        lines.Any(l => l.Contains("Open or close door  Z", StringComparison.Ordinal)).ShouldBeTrue();
        string Arrows(string action) => action.StartsWith("move", StringComparison.Ordinal) ? "Left" : "Z";
        KeyBindings.PauseHints(Arrows)[0].ShouldContain("Left/Left/Left/Left");
    }

    [Test]
    public void AReboundKeyReachesEveryTextThatNamesIt()
    {
        BindingTable table = KeyBindings.Table;
        try
        {
            table.Rebind("interact", 0, Key.G);
            table.Rebind("skills", 0, Key.P);
            table.Rebind("brace", 0, Key.V);
            table.Rebind("move_left", 0, Key.Comma);
            string interact = KeyBindings.Label(GameInput.Interact);
            interact.ShouldBe(KeyBindings.KeyName(Key.G));

            DialogueContext context = new() { Speaker = new DialogueSpeaker { Id = 1, Kind = DialogueKind.Place, Name = "Reed" } };
            DialogueText.Fill("hold {interact}.", context).ShouldBe($"hold {interact}.");
            KeyBindings.Fill(ContractText.Detail(new Contract { Kind = ContractKind.Strip })).ShouldContain($"Hold {interact} ");
            NoteCatalog.All.Select(n => KeyBindings.Fill(n.Text)).Any(t => t.Contains($"hold {KeyBindings.Label(GameInput.Brace)} ", StringComparison.Ordinal)).ShouldBeTrue();
            NoteCatalog.All.Select(n => KeyBindings.Fill(n.Text)).Any(t => t.Contains($"Press {KeyBindings.Label(GameInput.Skills)} ", StringComparison.Ordinal)).ShouldBeTrue();
            KeyBindings.PauseHints(action => action == "move_left" ? "Comma" : "Z").Any(l => l.Contains("(Comma and Z change page)", StringComparison.Ordinal)).ShouldBeTrue();
        }
        finally
        {
            table.ResetAll();
            KeyBindings.Touch();
        }
    }

    [Test]
    public void NoTextNamesAKeyByItsLetter()
    {
        System.Text.RegularExpressions.Regex literal = new(@"\b([Pp]ress|[Hh]old|[Tt]ap) ([A-Z]|Tab|Space|Shift|Ctrl)\b");
        IEnumerable<string> texts = NoteCatalog.All.Select(n => n.Text)
            .Concat(HintPlan.All.Select(h => h.Text))
            .Concat(ItemCatalog.All.Select(i => i.Description))
            .Concat(Enum.GetValues<ContractKind>().Select(k => ContractText.Detail(new Contract { Kind = k })));
        texts.Where(t => literal.IsMatch(t)).ShouldBeEmpty();
    }

    [Test]
    public void KeyNamesAreReadable()
    {
        KeyBindings.KeyName(Key.None).ShouldBe("-");
        KeyBindings.KeyName(Key.Space).ShouldNotBeEmpty();
        KeyBindings.KeyName(Key.Shift).ShouldNotBe("-");
    }
}
