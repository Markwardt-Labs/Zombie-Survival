namespace Markwardt.ZombieSurvival;

/// <summary>Something that happened that the host counts. Only the first two can come from another machine.</summary>
public enum ProgressEvent : byte
{
    Death = 0,
    SafeDrink = 1,
    HostileKill = 2,
    RaidRepelled = 3,
    Blockage = 4,
    Ambush = 5,
}
