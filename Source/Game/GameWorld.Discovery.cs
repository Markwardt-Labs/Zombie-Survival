namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private float discoveryTimer;

    private bool discoveryPending;

    /// <summary>Gets what the local player has found out, which decides which tabs, journal pages, recipes and key hints they see.</summary>
    public Discovery Discoveries { get; } = new();

    /// <summary>Records that the local player found something out. It does nothing when it was found already.</summary>
    public void Discover(DiscoveryFlag flag)
    {
        if (Discoveries.Raise(flag))
        {
            Hud.RefreshJournal();
        }
    }

    /// <summary>Returns whether a tab of the game menu is shown to the local player.</summary>
    public bool IsUnlocked(MenuTab tab)
        => DiscoveryRules.TabUnlocked(tab, Discoveries);

    /// <summary>Returns whether a source is known to the local player: its location was found, or it is connected to the network.</summary>
    public bool SourceKnown(SourceKind kind)
        => Discoveries.Has(DiscoveryFlag.Everything) || Locations.Has(LocationId.Of(kind)) || (Campaign.Sites.ContainsKey(kind) && Campaign.IsConnected(kind));

    /// <summary>Returns whether a base project is shown: built, or its source is known and what it follows is built.</summary>
    public bool ProjectRevealed(BaseProject project)
        => Discoveries.Has(DiscoveryFlag.Everything) || (DiscoveryRules.ProjectRevealed(project, SourceKnown, Campaign.HasProject) && (!project.PostVictory || Campaign.Beacon == BeaconPhase.Won || Campaign.HasProject(project.Id)));

    /// <summary>Returns whether a weapon mod is listed in the base panel.</summary>
    public bool ModKnown(WeaponMod mod)
        => DiscoveryRules.ModKnown(mod, Discoveries.HasSeen, id => BaseProjects.Find(id) is not { } project || ProjectRevealed(project));

    /// <summary>Returns the base projects that are shown.</summary>
    public IEnumerable<BaseProject> KnownProjects()
        => BaseProjects.All.Where(ProjectRevealed);

    /// <summary>Returns the recipes that are listed for the local player: their ingredients were held, and their station and source are revealed.</summary>
    public IReadOnlyList<Recipe> KnownRecipes()
    {
        if (Discoveries.Has(DiscoveryFlag.Everything))
        {
            return Recipes.All;
        }

        HashSet<SourceKind> known = Campaign.Sites.Keys.Where(SourceKnown).ToHashSet();
        return DiscoveryRules.KnownRecipes(Recipes.All, Discoveries.HasSeen, id => BaseProjects.Find(id) is not { } project || DiscoveryRules.ProjectRevealed(project, known.Contains, Campaign.HasProject), known.Contains);
    }

    /// <summary>Unlocks everything for the local player, for automated runs.</summary>
    public void DebugUnlockAll()
    {
        Discoveries.UnlockAll();
        DebugLearnAll();
        Hud.RefreshJournal();
    }

    private void LoadDiscovery(PlayerSave? saved)
    {
        Discoveries.Load(saved?.Discovery);
        discoveryPending = saved != null && saved.Discovery == null;
    }

    /// <summary>Looks at the bag and at the shared state every half second, so what the player now holds, knows and has met unlocks the matching pages.</summary>
    private void UpdateDiscovery(float dt)
    {
        discoveryTimer -= dt;
        if (discoveryTimer > 0f || Local == null)
        {
            return;
        }

        discoveryTimer = 0.5f;
        ObserveDiscovery();
    }

    private void ObserveDiscovery()
    {
        if (Local == null || !built)
        {
            return;
        }

        bool backfill = discoveryPending;
        discoveryPending = false;
        IEnumerable<string> held = Local.Bag.Slots.Concat(Local.Bag.Worn).Where(s => s != null).Select(s => s!.Id);
        if (backfill)
        {
            held = held.Concat(Manor.Stash.Where(s => s.Value > 0).Select(s => s.Key)).Concat(Recipes.All.Where(r => r.Station != null && Campaign.HasProject(r.Station)).SelectMany(r => r.Inputs.Keys));
        }

        held = held.ToList();
        Discoveries.SeeItems(held);
        ShareFeats(held);
        DiscoveryFacts facts = FactsNow();
        if (backfill)
        {
            Discoveries.Backfill(facts);
        }
        else
        {
            Discoveries.Observe(facts);
        }
    }

    private DiscoveryFacts FactsNow()
    {
        IReadOnlyDictionary<PlayStat, int> stats = Campaign.Stats;
        ContractState jobs = Contracts;
        return new DiscoveryFacts
        {
            BaseSet = Campaign.Base >= 0,
            InBuilding = CurrentBuilding >= 0,
            Tracking = Tracked != null,
            Located = Locations.Known.Count > 0,
            Outposts = Campaign.Outposts.Count > 0,
            NotesRead = Journal.Read.Count + Math.Min(1, Barter.Total),
            Roster = Survivors.Count,
            Party = Survivors.Members.Any(m => m.Role == SurvivorRole.Party),
            SkillXp = Enum.GetValues<SkillKind>().Sum(Skills.Xp),
            Requests = Requests.Active.Count + Requests.Completed,
            Broadcasts = StoryDone.Count,
            Awards = achievements.Count,
            Hints = Progress.HintsShown.Count,
            Contracts = jobs.Active.Count > 0 || jobs.Completed > 0 || jobs.Abandoned > 0 || jobs.Failed > 0 || jobs.Reputation > 0,
            Kills = stats.GetValueOrDefault(PlayStat.Kills),
            Searched = stats.GetValueOrDefault(PlayStat.Searched),
            Crafted = stats.GetValueOrDefault(PlayStat.Crafted),
            Projects = Campaign.Projects.Count,
            RecipeKnown = Discoveries.Has(DiscoveryFlag.Crafting) || KnownRecipes().Count > 0,
            PlaySeconds = PlayedSeconds,
            Pets = Pets.KeptBy(Local.DisplayName).Count,
        };
    }
}
