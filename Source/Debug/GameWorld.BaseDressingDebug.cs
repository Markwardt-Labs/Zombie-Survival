namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Stops the radio story from playing more broadcasts, so a screenshot run is not covered by a dialogue box, for automated runs.</summary>
    public void DebugMuteStory()
        => storyLastAt = 1e9;

    /// <summary>Returns how many of the wardens in front of the base hold a clipboard, for automated runs.</summary>
    public int DebugWardenBoards()
        => wardens.Count(w => IsInstanceValid(w) && w.HoldsBoard);

    /// <summary>Gives the survivors on the roster these roles in turn whether or not the sources behind them are connected, for automated runs.</summary>
    public void DebugForceRoles(params SurvivorRole[] roles)
    {
        int index = 0;
        foreach (SurvivorMember member in Survivors.Members.Where(m => m.Specialist == null).ToList())
        {
            member.Role = roles[index++ % roles.Length];
        }

        BroadcastSurvivors();
        crewTimer = 0f;
    }

    /// <summary>Starts a world event that lasts a minute, or ends it, so a screenshot run sees it for a while.</summary>
    public void DebugHoldEvent(WorldEventKind kind)
    {
        eventKind = kind;
        eventLeft = kind == WorldEventKind.None ? 0f : 60f;
    }
}
