namespace Markwardt.ZombieSurvival;

/// <summary>The key bindings in use: the catalog of actions, the player's table, applying it to the input map and naming keys for prompts.</summary>
public static class KeyBindings
{
    /// <summary>The prompt tokens that stand for an action: a prompt starting with the letter and two spaces is done with that action's key.</summary>
    private static readonly Dictionary<char, string> tokens = new()
    {
        ['E'] = "interact",
        ['R'] = "secondary",
        ['C'] = "brace",
        ['X'] = "unbarricade",
        ['Z'] = "open_door",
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
        new("crouch", "Crouch (hold)", "Movement", [Key.Ctrl]),
        new("attack", "Attack", "Combat", [Key.Space]),
        new("secondary", "Barricade, repair", "Combat", [Key.R]),
        new("quick_heal", "Quick heal", "Combat", [Key.Q]),
        new("reload", "Reload gun or bow", "Combat", [Key.T]),
        new("flashlight", "Flashlight", "Combat", [Key.F]),
        new("interact", "Interact", "World", [Key.E]),
        new("unbarricade", "Remove barricade", "World", [Key.X]),
        new("open_door", "Open or close door", "World", [Key.Z]),
        new("brace", "Push furniture", "World", [Key.C]),
        new("party", "Party orders (hold)", "World", [Key.Y]),
        new("menu", "Game menu", "Menus", [Key.Tab]),
        new("inventory", "Inventory", "Menus", [Key.I]),
        new("survey", "Locations and compass", "Menus", [Key.B]),
        new("people", "People", "Menus", [Key.N]),
        new("skills", "Skills", "Menus", [Key.K]),
        new("journal", "Journal", "Menus", [Key.J]),
        new("base", "Base", "Menus", [Key.H]),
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

    /// <summary>Returns a text with every {action} token, such as {interact}, replaced by the current key of that action, so help text follows the player's own bindings.</summary>
    public static string Fill(string text)
        => text.Contains('{', StringComparison.Ordinal) ? System.Text.RegularExpressions.Regex.Replace(text, @"\{([a-z_0-9]+)\}", m => Catalog.Any(a => a.Name == m.Groups[1].Value) ? Label(m.Groups[1].Value) : m.Value) : text;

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

    /// <summary>Returns whether a prompt starts with a key token such as "E  ".</summary>
    public static bool HasToken(string? text)
        => ActionOfToken(text) != null;

    /// <summary>Returns the action name of the key token a prompt starts with, or null when it has none.</summary>
    public static string? ActionOfToken(string? text)
        => text is { Length: >= 4 } && text[1] == ' ' && text[2] == ' ' && tokens.TryGetValue(text[0], out string? action) ? action : null;

    /// <summary>Returns a prompt without its leading key token.</summary>
    public static string WithoutToken(string? text)
        => HasToken(text) ? text![3..] : text ?? string.Empty;

    /// <summary>Builds the lines of the key reminder in the pause menu from the bindings. With a test of which actions are unlocked, only the keys of mechanics the player found are listed; without one, every key is.</summary>
    public static IReadOnlyList<string> PauseHints(Func<string, string> labelOf, Func<string, bool>? unlocked = null)
    {
        bool Has(string action)
            => unlocked?.Invoke(action) ?? true;

        string[] move = ["move_up", "move_left", "move_down", "move_right"];
        string[] names = move.Select(labelOf).ToArray();
        string moveText = names.All(n => n.Length == 1) ? string.Concat(names) : string.Join('/', names);
        List<string> lines = [];
        AddLine(lines, [$"Move  {moveText}", Has("sprint") ? $"Sprint  {labelOf("sprint")}" : null, Has("crouch") ? $"Crouch (hold)  {labelOf("crouch")}" : null]);
        AddLine(lines, [$"Attack  {labelOf("attack")} / Click", $"Interact  {labelOf("interact")}", $"Open or close door  {labelOf("open_door")}", Has("flashlight") ? $"Flashlight  {labelOf("flashlight")}" : null]);
        AddLine(lines, [Has("secondary") ? $"Barricade  {labelOf("secondary")}" : null, Has("unbarricade") ? $"Unbarricade  {labelOf("unbarricade")}" : null, Has("brace") ? $"Push furniture  {labelOf("brace")}" : null, Has("quick_heal") ? $"Heal  {labelOf("quick_heal")}" : null, Has("slots") ? "Items  1 to 8" : null]);
        AddLine(lines, [$"Menu  {labelOf("menu")}  ({labelOf("move_left")} and {labelOf("move_right")} change page)", $"Inventory  {labelOf("inventory")}", Has("survey") ? $"Locations  {labelOf("survey")}" : null, Has("people") ? $"People  {labelOf("people")}" : null, "Pause  Esc"]);
        AddLine(lines, [Has("skills") ? $"Skills  {labelOf("skills")}" : null, Has("journal") ? $"Journal  {labelOf("journal")}" : null, Has("base") ? $"Base  {labelOf("base")}" : null]);
        AddLine(lines, [Has("reload") ? $"Reload gun or bow  {labelOf("reload")}" : null, Has("party") ? $"Party orders (hold)  {labelOf("party")}" : null]);
        return lines;
    }

    private static void AddLine(List<string> lines, IEnumerable<string?> parts)
    {
        string line = string.Join("    ", parts.OfType<string>());
        if (line.Length > 0)
        {
            lines.Add(line);
        }
    }
}
