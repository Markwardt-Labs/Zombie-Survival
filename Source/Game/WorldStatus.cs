namespace Markwardt.ZombieSurvival;

/// <summary>The few facts of the host's world that clients need to draw it and cannot work out alone: what kind of day the base has, which raid is on, how far the escalation has gone, the standing with each faction, the smoke of an aftermath raid on its way and how many enemy camps are freed. Eight bytes on the wire (the raid stage shares the flag byte).</summary>
/// <param name="Day">The kind of day the base rolled at dawn.</param>
/// <param name="Raid">The type of the raid that is on or was last.</param>
/// <param name="RaidOn">Whether a raid is on, from the warning to its end.</param>
/// <param name="Tier">The escalation tier from 0 to 5.</param>
/// <param name="Traders">The rank with the traders from 0 to 4.</param>
/// <param name="Wardens">The rank with the wardens from 0 to 4.</param>
/// <param name="Ashen">The dread of the Ashen from 0 to 4.</param>
/// <param name="Smoke">Whether the dead are gathering for an aftermath raid.</param>
/// <param name="FreedCamps">How many enemy camps have been freed.</param>
/// <param name="Stage">Where the raid stands: quiet, the warning, on, or just held or overrun (<see cref="RaidLook"/>).</param>
public readonly record struct WorldStatus(BaseDayKind Day, RaidType Raid, bool RaidOn, int Tier, int Traders, int Wardens, int Ashen, bool Smoke, int FreedCamps, RaidStage Stage = RaidStage.Quiet)
{
    /// <summary>The seconds between sends of an unchanged status, so a player who joins later gets it soon.</summary>
    public static readonly float RefreshSeconds = 4f;

    /// <summary>Gets the status of a world where nothing has happened yet.</summary>
    public static WorldStatus None => new(BaseDayKind.Ordinary, RaidType.Standard, false, 0, 0, 0, 0, false, 0);

    /// <summary>Returns the bytes sent to clients.</summary>
    public byte[] Encode()
        => [(byte)Day, (byte)Raid, (byte)((RaidOn ? 1 : 0) | (Smoke ? 2 : 0) | ((int)Stage << 2)), (byte)Math.Clamp(Tier, 0, 5), (byte)Math.Clamp(Traders, 0, 4), (byte)Math.Clamp(Wardens, 0, 4), (byte)Math.Clamp(Ashen, 0, 4), (byte)Math.Clamp(FreedCamps, 0, 255)];

    /// <summary>Reads the bytes a host sent, or returns null for anything that is not a status, so a bad packet changes nothing.</summary>
    public static WorldStatus? Decode(byte[] data)
    {
        if (data.Length != 8 || !Enum.IsDefined((BaseDayKind)data[0]) || !Enum.IsDefined((RaidType)data[1]) || data[2] > 19 || (data[2] >> 2) > (int)RaidStage.Overrun || data[3] > 5 || data[4] > 4 || data[5] > 4 || data[6] > 4)
        {
            return null;
        }

        return new WorldStatus((BaseDayKind)data[0], (RaidType)data[1], (data[2] & 1) != 0, data[3], data[4], data[5], data[6], (data[2] & 2) != 0, data[7], (RaidStage)(data[2] >> 2));
    }
}
