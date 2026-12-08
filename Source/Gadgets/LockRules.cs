namespace Markwardt.ZombieSurvival;

/// <summary>The rules for opening locked containers: which method a bag allows, how long it takes and what it costs.</summary>
public static class LockRules
{
    /// <summary>Seconds of holding still to pick a lock.</summary>
    public static readonly float PickSeconds = 5f;

    /// <summary>Seconds of holding still to pry a lock open.</summary>
    public static readonly float ForceSeconds = 8f;

    /// <summary>Seconds of holding still to turn a key.</summary>
    public static readonly float KeySeconds = 1.4f;

    /// <summary>Durability the forcing tool loses.</summary>
    public static readonly int ForceWear = 20;

    /// <summary>The chance a lockpick set snaps while picking.</summary>
    public static readonly float PickBreakChance = 0.25f;

    /// <summary>How many loot rolls compete for a locked container; the best one is kept.</summary>
    public static readonly int BetterRolls = 3;

    /// <summary>The id of the key an ordinary lock accepts besides the lockpick: the old key.</summary>
    public static readonly string MasterKey = "oldkey";

    /// <summary>Returns whether a held item can pry a lock open.</summary>
    public static bool CanForceWith(string? heldId)
        => heldId is "boltcutters" or "crowbar" or "hammer" or "screwdriver" or "tireiron" or "halligan" or "pickaxe" or "rebarclub";

    /// <summary>Picks the method a bag allows for a lock. A key is used first, then the lockpick, then forcing; a safe only takes its own key.</summary>
    public static LockMethod MethodFor(LockKind kind, string keyId, Func<string, int> have, string? heldId)
    {
        if (kind == LockKind.None)
        {
            return LockMethod.None;
        }

        if (kind == LockKind.Key)
        {
            return have(keyId) > 0 ? LockMethod.Key : LockMethod.None;
        }

        if (have(MasterKey) > 0)
        {
            return LockMethod.Key;
        }

        if (have("lockpick") > 0)
        {
            return LockMethod.Lockpick;
        }

        return CanForceWith(heldId) ? LockMethod.Force : LockMethod.None;
    }

    /// <summary>Returns how many seconds of holding a method takes.</summary>
    public static float SecondsOf(LockMethod method)
        => method switch
        {
            LockMethod.Key => KeySeconds,
            LockMethod.Lockpick => PickSeconds,
            LockMethod.Force => ForceSeconds,
            _ => 0f,
        };

    /// <summary>The durability bolt cutters lose forcing a lock, less than a prying tool because they cut instead of bend.</summary>
    public static readonly int CuttersWear = 8;

    /// <summary>Returns the durability the held tool loses forcing a lock.</summary>
    public static int WearWith(string? heldId)
        => heldId == "boltcutters" ? CuttersWear : ForceWear;

    /// <summary>The share of the forcing time bolt cutters take.</summary>
    public static readonly float CuttersShare = 0.5f;

    /// <summary>Returns how many seconds of holding a method takes with an item in hand: bolt cutters take half the time to force a lock.</summary>
    public static float SecondsWith(LockMethod method, string? heldId)
        => method == LockMethod.Force && heldId == "boltcutters" ? SecondsOf(method) * CuttersShare : SecondsOf(method);

    /// <summary>Returns the id of the item a method uses up, or null when it only wears the tool.</summary>
    public static string? ConsumedBy(LockMethod method, string keyId, bool ordinaryLock)
        => method == LockMethod.Key ? (ordinaryLock ? MasterKey : keyId) : null;

    /// <summary>Returns the name a key is called in prompts.</summary>
    public static string KeyName(string keyId)
        => keyId == "key_a" ? "brass key" : keyId == "key_b" ? "iron key" : "key";

    /// <summary>Returns the prompt of a locked container for what the bag allows.</summary>
    public static string Prompt(LockKind kind, LockMethod method, string keyId, string name, string? heldName)
        => method switch
        {
            LockMethod.Key => kind == LockKind.Key ? $"E  Unlock the {name.ToLowerInvariant()} ({KeyName(keyId)})" : $"E  Unlock the {name.ToLowerInvariant()} (old key)",
            LockMethod.Lockpick => "E  Pick the lock (lockpick set)",
            LockMethod.Force => $"E  Force the lock ({heldName ?? "tool"}, hold)",
            _ => kind == LockKind.Key ? $"Locked: needs the {KeyName(keyId)}" : "Locked: needs a lockpick set or a key",
        };

    /// <summary>Scores what a roll found, so the best of several rolls can be kept: weapons are worth most, then medicine, gadgets, materials and food.</summary>
    public static float Value(IEnumerable<(string Id, int Count)> loot)
    {
        float total = 0f;
        foreach ((string id, int count) in loot)
        {
            ItemDef def = ItemCatalog.Get(id);
            float each = def.Kind switch
            {
                ItemKind.Weapon => 10f + (def.Damage / 6f),
                ItemKind.Medicine => 4f + (def.Heal / 20f),
                ItemKind.Gadget => 3f,
                ItemKind.Tool => 3f,
                ItemKind.Material => 1.2f,
                _ => 1f,
            };
            total += each * Math.Min(count, 3);
        }

        return total;
    }

    /// <summary>Returns the best of several loot rolls by <see cref="Value"/>; the first wins a tie.</summary>
    public static List<(string Id, int Count)> Best(IReadOnlyList<List<(string Id, int Count)>> rolls)
    {
        List<(string Id, int Count)> best = rolls[0];
        for (int i = 1; i < rolls.Count; i++)
        {
            if (Value(rolls[i]) > Value(best))
            {
                best = rolls[i];
            }
        }

        return best;
    }
}
