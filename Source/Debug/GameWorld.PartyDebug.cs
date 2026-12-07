namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Recruits survivors straight into the local player's party, for automated runs. Returns how many joined.</summary>
    public int DebugRecruitParty(int count)
    {
        int joined = 0;
        foreach (SurvivorEncounter encounter in Encounters.Where(e => !Survivors.HasRecruited(e.Id)).Take(count))
        {
            if (Survivors.Add(encounter) && Survivors.TrySetRole(encounter.Id, SurvivorRole.Party, -1, Local.DisplayName))
            {
                joined++;
            }
        }

        BroadcastSurvivors();
        SyncPartyActors();
        return joined;
    }

    /// <summary>Puts the whole party of the local player in a place of a zone, for automated runs.</summary>
    public void DebugTeleportParty(int zone, Vector2 position)
    {
        EnsureView(zone);
        int index = 0;
        foreach (PartyActor member in partyActors.Values.Where(a => a.Leader == Local.DisplayName).OrderBy(a => a.Id))
        {
            member.Teleport(zone, position + new Vector2(-50f - (index * 12f), (index % 2 == 0 ? -8f : 8f)));
            index++;
        }
    }

    /// <summary>Describes the party for automated runs.</summary>
    public string DebugPartySummary()
        => string.Join(" | ", partyActors.Values.OrderBy(a => a.Id).Select(a => $"{a.MemberName}:{City.Zones[a.Zone].Name}@{a.Position.X:0},{a.Position.Y:0} hp={a.Health:0} {(a.Down ? "down" : a.Clip.ToString())}"));
}
