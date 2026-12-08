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

    /// <summary>Sets the type of the next raid and starts its warning now, for automated runs.</summary>
    public void DebugStartRaid(RaidType type)
    {
        raidType = type;
        raidTimer = 0f;
    }
}
