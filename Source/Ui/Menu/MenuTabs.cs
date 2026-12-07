namespace Markwardt.ZombieSurvival;

/// <summary>Pure facts about the menu tabs: order, names, hotkeys and moving between them.</summary>
public static class MenuTabs
{
    /// <summary>Gets the tabs from left to right.</summary>
    public static IReadOnlyList<MenuTab> Order { get; } = Enum.GetValues<MenuTab>();

    /// <summary>Returns the name shown on a tab.</summary>
    public static string Title(MenuTab tab)
        => tab switch
        {
            MenuTab.Map => "Map",
            _ => tab.ToString(),
        };

    /// <summary>Returns the input action that opens a tab directly, or null when it has none.</summary>
    public static string? Hotkey(MenuTab tab)
        => tab switch
        {
            MenuTab.Inventory => "inventory",
            MenuTab.Skills => "skills",
            MenuTab.Journal => "journal",
            MenuTab.Map => "survey",
            MenuTab.People => "people",
            _ => null,
        };

    /// <summary>Returns the tab a number of steps away, wrapping around the strip.</summary>
    public static MenuTab Step(MenuTab tab, int steps)
    {
        int count = Order.Count;
        return Order[(((int)tab + steps) % count + count) % count];
    }

    /// <summary>Returns the tab a number of steps away among the tabs that are shown, wrapping around the strip. A tab that is not shown steps to the first one.</summary>
    public static MenuTab Step(MenuTab tab, int steps, IReadOnlyList<MenuTab> shown)
    {
        int index = shown.ToList().IndexOf(tab);
        if (shown.Count == 0)
        {
            return tab;
        }

        return index < 0 ? shown[0] : shown[(((index + steps) % shown.Count) + shown.Count) % shown.Count];
    }

    /// <summary>Returns the key hint of a tab, such as "I", or an empty text when it has no hotkey or key hints are off.</summary>
    public static string Hint(MenuTab tab, Func<string, string> labelOf, bool hints)
        => hints && Hotkey(tab) is { } action ? labelOf(action) : string.Empty;

    /// <summary>Returns the tab from a number, or the first tab when it is out of range.</summary>
    public static MenuTab FromIndex(int index)
        => index >= 0 && index < Order.Count ? Order[index] : MenuTab.Character;
}

/// <summary>Remembers the tab last shown, for the length of the run: the first opening shows the character page.</summary>
public static class MenuMemory
{
    /// <summary>Gets the tab the menu was last on, or null before it was ever opened.</summary>
    public static MenuTab? Last { get; private set; }

    /// <summary>Returns the tab a plain open shows.</summary>
    public static MenuTab Opening()
        => Last ?? MenuTab.Character;

    /// <summary>Returns the tab a plain open shows: the last one when it is still shown, otherwise the character page.</summary>
    public static MenuTab Opening(IReadOnlyList<MenuTab> shown)
        => Last is { } last && shown.Contains(last) ? last : MenuTab.Character;

    /// <summary>Records the tab that is showing.</summary>
    public static void Remember(MenuTab tab)
        => Last = tab;

    /// <summary>Forgets the last tab, as at the start of a session.</summary>
    public static void Reset()
        => Last = null;
}
