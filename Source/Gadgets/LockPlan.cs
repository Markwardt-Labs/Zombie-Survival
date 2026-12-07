namespace Markwardt.ZombieSurvival;

/// <summary>Decides from the world seed which containers are locked and which key opens a safe, so every machine agrees without sending anything.</summary>
public static class LockPlan
{
    /// <summary>The ids of the keys that safes can need.</summary>
    public static readonly string[] KeyIds = ["key_a", "key_b"];

    /// <summary>Returns the share of lockable containers that are locked in a district: more in the planned districts than in the first two.</summary>
    public static float Rate(District district)
        => district is District.Suburbs or District.Midtown ? 0.06f : 0.12f;

    /// <summary>Returns whether a kind of container has a lid or a door a lock fits: open furniture such as fridges, shelves, bookcases and counters cannot be locked.</summary>
    public static bool Lockable(ContainerKind kind)
        => kind is not (ContainerKind.None or ContainerKind.Fridge or ContainerKind.Shelf or ContainerKind.Bookcase or ContainerKind.Counter or ContainerKind.Safe or ContainerKind.Dumpster or ContainerKind.Vending or ContainerKind.Luggage or ContainerKind.Kiosk or ContainerKind.CrashCart);

    /// <summary>Returns how a container is shut. Safes always need a key; other containers are locked at the rate of their district.</summary>
    public static LockKind KindOf(int seed, int zone, int container, District district, ContainerKind kind)
    {
        if (kind == ContainerKind.Safe)
        {
            return LockKind.Key;
        }

        return Lockable(kind) && SeededRandom.From(seed, 7100 + zone, container).Chance(Rate(district)) ? LockKind.Pick : LockKind.None;
    }

    /// <summary>Returns the id of the key that opens a safe.</summary>
    public static string KeyFor(int seed, int zone, int container)
        => KeyIds[SeededRandom.From(seed, 7200 + zone, container).Int(0, KeyIds.Length)];

    /// <summary>Returns whether an item is one of the safe keys.</summary>
    public static bool IsKey(string itemId)
        => KeyIds.Contains(itemId);
}
