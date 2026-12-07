namespace Markwardt.ZombieSurvival;

/// <summary>One action the player can rebind: its input map name, its title in the controls list and its default keys.</summary>
/// <param name="Name">The input map action name.</param>
/// <param name="Title">The title shown in the controls list.</param>
/// <param name="Group">The heading it is listed under.</param>
/// <param name="Defaults">The default keys, one per slot at most.</param>
/// <param name="Locked">Whether the player may not change it.</param>
public sealed record KeyAction(string Name, string Title, string Group, Key[] Defaults, bool Locked = false);

/// <summary>The outcome of a rebind attempt.</summary>
/// <param name="Applied">Whether any binding changed.</param>
/// <param name="Message">What to tell the player.</param>
/// <param name="Displaced">The action that lost or swapped its key to make room, if any.</param>
public sealed record RebindResult(bool Applied, string Message, string? Displaced);

/// <summary>The keys bound to each action, two slots per action, with conflict handling and the saved form. It holds no engine state, so it can be tested alone.</summary>
public sealed class BindingTable
{
    /// <summary>The number of keys an action can have.</summary>
    public static readonly int Slots = 2;

    private readonly IReadOnlyList<KeyAction> catalog;

    private readonly Dictionary<string, Key[]> keys = [];

    /// <summary>Creates a table holding the default keys of a catalog.</summary>
    public BindingTable(IReadOnlyList<KeyAction> catalog)
    {
        this.catalog = catalog;
        ResetAll();
    }

    /// <summary>Gets the actions in the table.</summary>
    public IReadOnlyList<KeyAction> Catalog => catalog;

    /// <summary>Builds a table from the saved form. Unknown actions and keys are ignored, an action without a usable saved key keeps its defaults, and a key already taken by a reserved or an earlier saved action is dropped from an action that still has its defaults.</summary>
    public static BindingTable FromSaved(IReadOnlyList<KeyAction> catalog, IReadOnlyDictionary<string, string[]>? saved)
    {
        BindingTable table = new(catalog);
        if (saved == null)
        {
            return table;
        }

        HashSet<Key> used = [];
        foreach (KeyAction action in catalog.Where(a => a.Locked))
        {
            used.UnionWith(table.keys[action.Name]);
        }

        HashSet<string> custom = [];
        foreach (KeyAction action in catalog.Where(a => !a.Locked))
        {
            if (!saved.TryGetValue(action.Name, out string[]? names) || names == null)
            {
                continue;
            }

            Key[] parsed = new Key[Slots];
            int count = 0;
            for (int slot = 0; slot < Slots && slot < names.Length; slot++)
            {
                if (Enum.TryParse(names[slot], out Key key) && Enum.IsDefined(key) && key != Key.None && key != Key.Escape && used.Add(key))
                {
                    parsed[count++] = key;
                }
            }

            if (count > 0)
            {
                table.keys[action.Name] = parsed;
                custom.Add(action.Name);
            }
        }

        foreach (KeyAction action in catalog.Where(a => !a.Locked && !custom.Contains(a.Name)))
        {
            Key[] kept = new Key[Slots];
            int count = 0;
            foreach (Key key in table.keys[action.Name].Where(k => k != Key.None && used.Add(k)))
            {
                kept[count++] = key;
            }

            table.keys[action.Name] = kept;
        }

        return table;
    }

    /// <summary>Returns the key in a slot of an action, or none.</summary>
    public Key Get(string action, int slot)
        => keys.TryGetValue(action, out Key[]? found) && slot >= 0 && slot < found.Length ? found[slot] : Key.None;

    /// <summary>Returns the keys an action has, in slot order.</summary>
    public IReadOnlyList<Key> Keys(string action)
        => keys.TryGetValue(action, out Key[]? found) ? found.Where(k => k != Key.None).ToList() : [];

    /// <summary>Returns the action and slot holding a key, or null.</summary>
    public (string Action, int Slot)? Holder(Key key)
    {
        foreach (KeyAction action in catalog)
        {
            for (int slot = 0; slot < Slots; slot++)
            {
                if (key != Key.None && Get(action.Name, slot) == key)
                {
                    return (action.Name, slot);
                }
            }
        }

        return null;
    }

    /// <summary>Binds a key to a slot of an action. A key another slot already has swaps places with the key being replaced.</summary>
    public RebindResult Rebind(string action, int slot, Key key)
    {
        KeyAction? info = catalog.FirstOrDefault(a => a.Name == action);
        if (info == null || info.Locked || slot < 0 || slot >= Slots)
        {
            return new RebindResult(false, "That action cannot be changed.", null);
        }

        if (key is Key.None or Key.Escape)
        {
            return new RebindResult(false, "That key cannot be bound.", null);
        }

        Key old = Get(action, slot);
        if (old == key)
        {
            return new RebindResult(false, "Already bound to that key.", null);
        }

        (string Action, int Slot)? holder = Holder(key);
        if (holder != null && catalog.First(a => a.Name == holder.Value.Action).Locked)
        {
            return new RebindResult(false, "That key is reserved.", null);
        }

        if (slot == 1 && Get(action, 0) == Key.None)
        {
            slot = 0;
            old = Key.None;
        }

        if (holder != null && holder.Value.Action != action && old == Key.None && Keys(holder.Value.Action).Count == 1)
        {
            string owner = catalog.First(a => a.Name == holder.Value.Action).Title;
            return new RebindResult(false, $"{owner} needs that key. Give {owner} another one first.", null);
        }

        keys[action][slot] = key;
        if (holder == null)
        {
            return new RebindResult(true, string.Empty, null);
        }

        (string other, int otherSlot) = holder.Value;
        keys[other][otherSlot] = old;
        string title = catalog.First(a => a.Name == other).Title;
        if (other != action && old != Key.None)
        {
            return new RebindResult(true, $"Swapped keys with {title}.", other);
        }

        if (other == action)
        {
            Normalize(other);
            return new RebindResult(true, string.Empty, null);
        }

        Normalize(other);
        return new RebindResult(true, Keys(other).Count == 0 ? $"{title} has no key now." : $"Took the key from {title}.", other);
    }

    /// <summary>Clears the alternate key of an action; the first key cannot be cleared.</summary>
    public bool Clear(string action, int slot)
    {
        if (slot < 1 || slot >= Slots || !keys.TryGetValue(action, out Key[]? found) || found[slot] == Key.None || catalog.First(a => a.Name == action).Locked)
        {
            return false;
        }

        found[slot] = Key.None;
        return true;
    }

    /// <summary>Puts every action back to its default keys.</summary>
    public void ResetAll()
    {
        keys.Clear();
        foreach (KeyAction action in catalog)
        {
            keys[action.Name] = Defaults(action);
        }
    }

    /// <summary>Returns whether any key differs from the default.</summary>
    public bool IsCustom()
        => catalog.Any(a => !keys[a.Name].SequenceEqual(Defaults(a)));

    /// <summary>Returns the saved form: only the actions that differ from the defaults, with key names.</summary>
    public Dictionary<string, string[]> ToSaved()
    {
        Dictionary<string, string[]> saved = [];
        foreach (KeyAction action in catalog)
        {
            if (!keys[action.Name].SequenceEqual(Defaults(action)))
            {
                saved[action.Name] = keys[action.Name].Select(k => k.ToString()).ToArray();
            }
        }

        return saved;
    }

    private static Key[] Defaults(KeyAction action)
    {
        Key[] result = new Key[Slots];
        for (int i = 0; i < Slots && i < action.Defaults.Length; i++)
        {
            result[i] = action.Defaults[i];
        }

        return result;
    }

    private void Normalize(string action)
    {
        Key[] found = keys[action];
        if (found[0] == Key.None && found[1] != Key.None)
        {
            found[0] = found[1];
            found[1] = Key.None;
        }
    }
}
