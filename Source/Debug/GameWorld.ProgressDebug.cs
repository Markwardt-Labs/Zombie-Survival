namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Changes the campaign directly and redraws everything that shows it, for automated runs.</summary>
    public void DebugCampaign(Action<CampaignState> change)
    {
        change(Campaign);
        BroadcastCampaign();
        RefreshBaseMarkers();
    }

    /// <summary>Fills the counters of the progress systems with plausible numbers, for automated runs.</summary>
    public void DebugFillProgress()
    {
        Campaign.Kills = 140;
        foreach ((ZombieKind kind, int count) in new[] { (ZombieKind.Walker, 70), (ZombieKind.Runner, 31), (ZombieKind.Brute, 9), (ZombieKind.Riot, 6), (ZombieKind.Screamer, 7), (ZombieKind.Bloater, 5), (ZombieKind.Crawler, 4), (ZombieKind.Stalker, 8) })
        {
            for (int i = 0; i < count; i++)
            {
                Progress.AddKill(kind);
            }
        }

        Progress.Distance = 10450f;
        Progress.Nights = 4;
        Progress.Deaths = 1;
        Progress.HostileKills = 12;
        Progress.Tunnels = 1;
        Progress.Raids = 2;
        Progress.Blockages = 1;
        Progress.SafeDrinks = 11;
        Progress.NoHitHordes = 1;
        foreach (District district in new[] { District.Suburbs, District.Midtown, District.Downtown, District.Medical })
        {
            Progress.Visit(district);
        }

        searchedSet.UnionWith(Enumerable.Range(0, 58).Select(i => $"debug:{i}"));
        clearedBuildings.UnionWith(Enumerable.Range(0, 5));
        Campaign.Crafted = 9;
    }

    /// <summary>Reads every note, shows every hint and earns every award, for checking the long journal lists in automated runs.</summary>
    public void DebugFillJournal()
    {
        for (int i = 0; i < NoteCatalog.Count; i++)
        {
            Journal.Add(i);
        }

        foreach (Hint hint in HintPlan.All)
        {
            Progress.ShowHint(hint.Id);
        }

        achievements.UnionWith(AchievementCatalog.All.Select(a => a.Id));
        Hud.RefreshJournal();
    }

    /// <summary>Unlocks only the first achievements of the catalog and clears the rest, so the awards page shows both icons and dark plates, for automated runs.</summary>
    public void DebugSomeAchievements(int count)
    {
        achievements.Clear();
        achievements.UnionWith(AchievementCatalog.All.Take(count).Select(a => a.Id));
        Hud.RefreshJournal();
    }

    /// <summary>Marks the first hints as shown and offers the next, for automated runs. Returns whether one was offered.</summary>
    public bool DebugHints(int shown)
    {
        foreach (Hint hint in HintPlan.All.Take(shown))
        {
            Progress.ShowHint(hint.Id);
        }

        return OfferHint(PlayedSeconds);
    }
}
