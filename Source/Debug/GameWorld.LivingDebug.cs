namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Gets the strangers out in the streets, for automated runs.</summary>
    public IEnumerable<StrangerSpot> DebugStrangers => strangers.Select(s => s.Spot);

    /// <summary>Lays the local player's bedroll where they stand without needing one in the bag, for automated runs.</summary>
    public void DebugLayBedroll()
    {
        if (IsHost)
        {
            HostPlaceTrap(Local.PeerId, TrapKind.Bedroll);
        }
    }

    /// <summary>Starts a raid of a type now with half a second of warning, for automated runs. The warning picks its own type, so the type is set after it. Does nothing without a base that draws raids.</summary>
    public void DebugStartRaid(RaidType type)
    {
        if (RaidActive)
        {
            return;
        }

        raidType = type;
        raidWarned = true;
        raidClock = 0.5f;
    }

    /// <summary>Ends a raid that is on the way the end of the wave does, for automated runs.</summary>
    public void DebugEndRaid()
    {
        if (RaidActive)
        {
            EndRaid();
        }
    }
}
