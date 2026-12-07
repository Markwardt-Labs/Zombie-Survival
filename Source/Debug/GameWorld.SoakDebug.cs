namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Starts a raid on the base now, skipping the warning, for automated runs.</summary>
    public void DebugStartRaid()
    {
        if (Campaign.Base < 0 || RaidActive)
        {
            return;
        }

        StartRaid();
    }

    /// <summary>Kills the elite guardian of every source and tells the other players, for automated runs.</summary>
    public void DebugKillElites()
    {
        foreach (SourceKind kind in Enum.GetValues<SourceKind>())
        {
            Elites.Kill(kind);
        }

        BroadcastEliteData();
    }

    /// <summary>Adds every planned specialist to the roster and tells the other players, for automated runs.</summary>
    public int DebugRecruitSpecialists()
    {
        int joined = SpecialistEncounters.Count(e => Survivors.Add(e));
        BroadcastSurvivors();
        return joined;
    }

    /// <summary>Returns a one line fingerprint of everything the host saves, for comparing a game with its reloaded copy in automated runs.</summary>
    public string DebugFingerprint()
    {
        SaveData save = BuildSave();
        return $"base={save.Campaign.Base} outposts={string.Join(',', save.Campaign.Outposts.Order())} projects={string.Join(',', save.Campaign.Projects.Order())} survivors={save.Survivors.Members.Count} stash={save.Stash.Values.Sum()} searched={save.Searched.Count} cleared={save.Cleared.Count} requests={save.Requests.Active.Count} players={string.Join(',', save.Players.Keys)}";
    }
}
