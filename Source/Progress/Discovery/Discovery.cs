namespace Markwardt.ZombieSurvival;

/// <summary>What one player has found out: the flags that unlock tabs, journal pages and key hints, and the items ever held, which decide what recipes are listed. It is local to the player: each machine fills its own from local events and from the shared state it already receives, and it is saved with the player.</summary>
public sealed class Discovery
{
    /// <summary>The seconds of play after which a loaded game is assumed to know the basic keys.</summary>
    public static readonly double VeteranSeconds = 300.0;

    private readonly HashSet<DiscoveryFlag> flags = [];

    private readonly HashSet<string> items = [];

    private readonly HashSet<MenuTab> fresh = [];

    /// <summary>Gets a number that changes whenever something was found out, so menus can redraw.</summary>
    public int Version { get; private set; }

    /// <summary>Gets the flags raised so far.</summary>
    public IReadOnlySet<DiscoveryFlag> Flags => flags;

    /// <summary>Gets the number of different items ever held.</summary>
    public int ItemCount => items.Count;

    /// <summary>Returns whether a flag is raised.</summary>
    public bool Has(DiscoveryFlag flag)
        => flags.Contains(flag) || flags.Contains(DiscoveryFlag.Everything);

    /// <summary>Raises a flag. Returns true when it was new. A tab that this unlocks is marked new until it is visited.</summary>
    public bool Raise(DiscoveryFlag flag)
        => Raise(flag, false);

    /// <summary>Returns whether an item was ever held.</summary>
    public bool HasSeen(string id)
        => items.Contains(id) || flags.Contains(DiscoveryFlag.Everything);

    /// <summary>Notes that an item was held, raising the flags that belong to it. Returns true when it was new.</summary>
    public bool SeeItem(string id)
        => SeeItem(id, false);

    /// <summary>Notes the items of a bag or storage. Returns true when any was new.</summary>
    public bool SeeItems(IEnumerable<string> ids)
    {
        bool any = false;
        foreach (string id in ids)
        {
            any |= SeeItem(id, false);
        }

        return any;
    }

    /// <summary>Returns whether a tab was unlocked since the player last opened it.</summary>
    public bool IsFresh(MenuTab tab)
        => fresh.Contains(tab);

    /// <summary>Marks a tab that is shown as new again, as when something was added to its page. It stays marked until the tab is visited.</summary>
    public void Mark(MenuTab tab)
    {
        if (DiscoveryRules.TabUnlocked(tab, this) && fresh.Add(tab))
        {
            Version++;
        }
    }

    /// <summary>Marks a tab as seen.</summary>
    public void Visit(MenuTab tab)
        => fresh.Remove(tab);

    /// <summary>Raises the flags that the state of the game shows, while playing. Newly unlocked tabs are marked new.</summary>
    public void Observe(DiscoveryFacts facts)
        => Apply(facts, false);

    /// <summary>Derives the flags from the state of a loaded game, so a player of an older save loses nothing. Nothing is marked new.</summary>
    public void Backfill(DiscoveryFacts facts)
        => Apply(facts, true);

    /// <summary>Raises every flag, for automated runs.</summary>
    public void UnlockAll()
    {
        if (flags.Add(DiscoveryFlag.Everything))
        {
            Version++;
        }
    }

    /// <summary>Returns the saved form.</summary>
    public DiscoveryData ToData()
        => new() { Flags = flags.Where(f => f != DiscoveryFlag.Everything).Select(f => f.ToString()).Order().ToList(), Items = items.Order().ToList() };

    /// <summary>Replaces what was found with a saved form; unknown names are dropped.</summary>
    public void Load(DiscoveryData? data)
    {
        flags.Clear();
        items.Clear();
        fresh.Clear();
        foreach (string name in data?.Flags ?? [])
        {
            if (Enum.TryParse(name == "Map" ? nameof(DiscoveryFlag.Locations) : name, out DiscoveryFlag flag) && flag != DiscoveryFlag.Everything)
            {
                flags.Add(flag);
            }
        }

        items.UnionWith(data?.Items ?? []);
        Version++;
    }

    private bool Raise(DiscoveryFlag flag, bool quiet)
    {
        MenuTab? tab = DiscoveryRules.TabOf(flag);
        bool unlocked = tab is { } known && DiscoveryRules.TabUnlocked(known, this);
        if (!flags.Add(flag))
        {
            return false;
        }

        Version++;
        if (!quiet && tab is { } each && !unlocked && DiscoveryRules.TabUnlocked(each, this))
        {
            fresh.Add(each);
        }

        return true;
    }

    private bool SeeItem(string id, bool quiet)
    {
        bool added = items.Add(id);
        if (added)
        {
            Version++;
        }

        foreach (DiscoveryFlag flag in DiscoveryRules.FlagsOfItem(id))
        {
            Raise(flag, quiet);
        }

        return added;
    }

    private void Apply(DiscoveryFacts facts, bool quiet)
    {
        foreach (string id in facts.Items)
        {
            SeeItem(id, quiet);
        }

        When(facts.BaseSet || facts.InBuilding, DiscoveryFlag.Base, quiet);
        When(facts.BaseSet || facts.InBuilding || facts.Tracking || facts.Outposts || facts.Located, DiscoveryFlag.Locations, quiet);
        When(facts.Roster > 0, DiscoveryFlag.People, quiet);
        When(facts.Party, DiscoveryFlag.Party, quiet);
        When(facts.SkillXp > 0, DiscoveryFlag.Skills, quiet);
        When(facts.NotesRead > 0, DiscoveryFlag.Notes, quiet);
        When(facts.Requests > 0, DiscoveryFlag.Requests, quiet);
        When(facts.Broadcasts > 0, DiscoveryFlag.Radio, quiet);
        When(facts.Awards > 0, DiscoveryFlag.Awards, quiet);
        When(facts.Hints > 0, DiscoveryFlag.Hints, quiet);
        When(facts.Contracts, DiscoveryFlag.Jobs, quiet);
        When(facts.Pets > 0, DiscoveryFlag.Pets, quiet);
        When(facts.Kills > 0 || facts.Searched > 0, DiscoveryFlag.Stats, quiet);
        When(facts.RecipeKnown || facts.Crafted > 0 || facts.Projects > 0, DiscoveryFlag.Crafting, quiet);
        if (quiet && facts.PlaySeconds >= VeteranSeconds)
        {
            Raise(DiscoveryFlag.Sprint, true);
            Raise(DiscoveryFlag.Brace, true);
        }
    }

    private void When(bool condition, DiscoveryFlag flag, bool quiet)
    {
        if (condition)
        {
            Raise(flag, quiet);
        }
    }
}
