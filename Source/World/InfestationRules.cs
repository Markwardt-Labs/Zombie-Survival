namespace Markwardt.ZombieSurvival;

/// <summary>How the size of a building changes the number of zombies in it, so that big floors are not emptier per area than the small ones were.</summary>
public static class InfestationRules
{
    /// <summary>The total floor area of a building that holds the plain count of zombies.</summary>
    public static readonly float ReferenceArea = 700000f;

    /// <summary>The most a plain count is multiplied by.</summary>
    public static readonly float MaxCrowd = 1.8f;

    /// <summary>Returns the factor a building's plain zombie count is multiplied by: one for a small building, growing with the square root of the floor area of all its floors.</summary>
    public static float Crowd(IEnumerable<ZoneInfo> rooms)
        => Math.Clamp(MathF.Sqrt(rooms.Sum(r => r.Width * r.Height) / ReferenceArea), 1f, MaxCrowd);

    /// <summary>Returns the plain zombie count of a building multiplied by its crowd factor, rounded.</summary>
    public static int Scaled(int count, IEnumerable<ZoneInfo> rooms)
        => (int)MathF.Round(count * Crowd(rooms));

    /// <summary>How far along the starting street from the starting spot a front may be and still belong to the block a new player wakes on.</summary>
    public static readonly float StartBlockReach = 1200f;

    /// <summary>The most dead a building of the starting block holds, before the group, the number of players and the difficulty scale it.</summary>
    public static readonly int StartBlockCap = 3;

    /// <summary>Returns how many zombies a horde in a building holds before the group and district scale it, between 11 and 20. Once the campaign has moved on it is one for every 38 by 340 px of floor, which fills every building of today's size to the top; in the first group it grows with the floor area from 11 in a one floor building to 20 in a tall one, so a new player is not met by twenty.</summary>
    public static int HordeCount(IEnumerable<ZoneInfo> rooms, int group)
    {
        float area = rooms.Sum(r => r.Width * r.Height);
        int full = Math.Clamp((int)(area / 12920f), 11, 20);
        return group > 1 ? full : Math.Min(full, Math.Clamp(8 + (int)(area / 180000f), 11, 20));
    }

    /// <summary>Returns whether a building is one of the first fronts of the starting street, which a new player walks into unarmed.</summary>
    public static bool IsStartBlock(CityMap city, BuildingInfo building)
        => !building.IsManor && building.Street == city.StartZone && building.DoorX <= city.Start.X + StartBlockReach;

    /// <summary>Returns the infestation a building plays as: in the starting block a horde is only a few.</summary>
    public static Infestation Effective(Infestation infestation, bool startBlock)
        => startBlock && infestation == Infestation.Horde ? Infestation.Few : infestation;

    /// <summary>Returns the plain count of a building of few or hidden dead from its roll: scaled by its floor area, except in the starting block, where it stays small.</summary>
    public static int PlainCount(int roll, IEnumerable<ZoneInfo> rooms, bool startBlock)
        => startBlock ? Math.Min(StartBlockCap, roll) : Scaled(roll, rooms);
}
