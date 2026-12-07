namespace Markwardt.ZombieSurvival;

/// <summary>The key bindings in use: the catalog of actions, the player's table, applying it to the input map and naming keys for prompts.</summary>
public static class KeyBindings
{
    /// <summary>The prompt tokens that stand for an action: a prompt starting with the letter and two spaces shows that action's key.</summary>
    private static readonly Dictionary<char, string> tokens = new()
    {
        ['E'] = "interact",
        ['R'] = "secondary",
        ['C'] = "brace",
        ['X'] = "unbarricade",
    };

    private static BindingTable? table;

    /// <summary>Gets the actions that can be listed and rebound, with their default keys. Locked ones, such as pause and the item keys, only reserve their keys.</summary>
    public static readonly IReadOnlyList<KeyAction> Catalog =
    [
        new("move_up", "Move up", "Movement", [Key.W, Key.Up]),
        new("move_down", "Move down", "Movement", [Key.S, Key.Down]),
        new("move_left", "Move left", "Movement", [Key.A, Key.Left]),
        new("move_right", "Move right", "Movement", [Key.D, Key.Right]),
        new("sprint", "Sprint", "Movement", [Key.Shift]),
        new("attack", "Attack", "Combat", [Key.Space]),
        new("secondary", "Barricade, repair, close", "Combat", [Key.R]),
        new("quick_heal", "Quick heal", "Combat", [Key.Q]),
        new("reload", "Reload gun or bow", "Combat", [Key.T]),
        new("flashlight", "Flashlight", "Combat", [Key.F]),
        new("interact", "Interact", "World", [Key.E]),
        new("unbarricade", "Remove barricade", "World", [Key.X]),
        new("brace", "Push furniture", "World", [Key.C]),
        new("party", "Party orders (hold)", "World", [Key.Y]),
        new("menu", "Game menu", "Menus", [Key.Tab]),
        new("inventory", "Inventory", "Menus", [Key.I]),
        new("survey", "Survey and compass", "Menus", [Key.B]),
        new("people", "People", "Menus", [Key.N]),
        new("skills", "Skills", "Menus", [Key.K]),
        new("journal", "Journal", "Menus", [Key.J]),
        new("pause", "Pause", "Fixed", [Key.Escape], true),
        new("slot1", "Item 1", "Fixed", [Key.Key1], true),
        new("slot2", "Item 2", "Fixed", [Key.Key2], true),
        new("slot3", "Item 3", "Fixed", [Key.Key3], true),
        new("slot4", "Item 4", "Fixed", [Key.Key4], true),
        new("slot5", "Item 5", "Fixed", [Key.Key5], true),
        new("slot6", "Item 6", "Fixed", [Key.Key6], true),
        new("slot7", "Item 7", "Fixed", [Key.Key7], true),
        new("slot8", "Item 8", "Fixed", [Key.Key8], true),
    ];

    /// <summary>Gets a number that changes whenever the bindings or the key hint setting change, so cached text can be redone.</summary>
    public static int Revision { get; private set; }

    /// <summary>Gets the player's bindings, loaded from the settings the first time.</summary>
    public static BindingTable Table => table ??= BindingTable.FromSaved(Catalog, GameSettings.Current.Keys);

    /// <summary>Returns the key name of an action, such as "E" or "Space"; "-" when it has no key.</summary>
    public static string Label(StringName action)
        => KeyName(Table.Get(action, 0));

    /// <summary>Returns the printed name of a key as the player's keyboard layout labels it.</summary>
    public static string KeyName(Key key)
    {
        if (key == Key.None)
        {
            return "-";
        }

        Key label = DisplayServer.GetName() == "headless" ? Key.None : DisplayServer.KeyboardGetLabelFromPhysical(key);
        return OS.GetKeycodeString(label == Key.None ? key : label);
    }

    /// <summary>Writes the current bindings to the settings file and the input map.</summary>
    public static void Save()
    {
        GameSettings settings = GameSettings.Current;
        settings.Keys = Table.ToSaved();
        settings.Save();
        Apply();
    }

    /// <summary>Puts every action back to its default keys and saves.</summary>
    public static void ResetAll()
    {
        Table.ResetAll();
        Save();
    }

    /// <summary>Marks the text that depends on key names or on the key hint setting as out of date.</summary>
    public static void Touch()
        => Revision++;

    /// <summary>Replaces the keyboard events of every action in the input map with the bound keys. Mouse and gamepad events are left alone.</summary>
    public static void Apply()
    {
        foreach (KeyAction action in Catalog.Where(a => !a.Locked))
        {
            StringName name = action.Name;
            if (!InputMap.HasAction(name))
            {
                continue;
            }

            foreach (InputEvent existing in InputMap.ActionGetEvents(name).Where(e => e is InputEventKey).ToList())
            {
                InputMap.ActionEraseEvent(name, existing);
            }

            foreach (Key key in Table.Keys(action.Name))
            {
                InputMap.ActionAddEvent(name, new InputEventKey { PhysicalKeycode = key });
            }
        }

        Touch();
    }

    /// <summary>Rewrites a prompt that starts with a default key token such as "E  Open door": the token becomes the key bound to that action, or is removed when key hints are off. Other text is returned as it is.</summary>
    public static string Rewrite(string? text, Func<string, string> labelOf, bool hints)
    {
        if (string.IsNullOrEmpty(text) || text.Length < 4 || text[1] != ' ' || text[2] != ' ' || !tokens.TryGetValue(text[0], out string? action))
        {
            return text ?? string.Empty;
        }

        if (!hints)
        {
            return text[3..];
        }

        string label = labelOf(action);
        return label == text[..1] ? text : $"{label}  {text[3..]}";
    }

    /// <summary>Rewrites a prompt with the player's bindings and key hint setting.</summary>
    public static string Rewrite(string? text)
        => Rewrite(text, name => KeyName(Table.Get(name, 0)), GameSettings.Current.ShowKeyHints);

    /// <summary>Builds the lines of the key reminder in the pause menu from the bindings.</summary>
    public static IReadOnlyList<string> PauseHints(Func<string, string> labelOf)
    {
        string[] move = ["move_up", "move_left", "move_down", "move_right"];
        string[] names = move.Select(labelOf).ToArray();
        string moveText = names.All(n => n.Length == 1) ? string.Concat(names) : string.Join('/', names);
        return
        [
            $"Move  {moveText}    Sprint  {labelOf("sprint")}",
            $"Attack  {labelOf("attack")} / Click    Interact  {labelOf("interact")}    Flashlight  {labelOf("flashlight")}",
            $"Barricade  {labelOf("secondary")}    Unbarricade  {labelOf("unbarricade")}    Push furniture  {labelOf("brace")}    Heal  {labelOf("quick_heal")}    Items  1 to 8",
            $"Menu  {labelOf("menu")}  (A and D change page)    Inventory  {labelOf("inventory")}    Map  {labelOf("survey")}    People  {labelOf("people")}    Pause  Esc",
            $"Skills  {labelOf("skills")}    Journal  {labelOf("journal")}  (notes, requests, goals, stats, awards, hints, radio, jobs)",
            $"Reload gun or bow  {labelOf("reload")}    Party orders (hold)  {labelOf("party")}",
        ];
    }
}
