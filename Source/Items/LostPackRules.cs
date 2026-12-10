namespace Markwardt.ZombieSurvival;

/// <summary>What of the lost half of a bag lies spoiled where its owner fell, as bits.</summary>
[Flags]
public enum LostKinds : byte
{
    /// <summary>Nothing was lost.</summary>
    None = 0,

    /// <summary>A smashed bottle and trodden pills.</summary>
    Medicine = 1,

    /// <summary>A burst tin and crumbs.</summary>
    Food = 2,

    /// <summary>Bent nails, splinters and torn cloth.</summary>
    Materials = 4,

    /// <summary>Loose shells and a snapped arrow.</summary>
    Ammo = 8,

    /// <summary>Torn papers and odds and ends.</summary>
    Oddments = 16,
}

/// <summary>Pure rules of the spilled pack that stays where a survivor died, showing what was lost with it. It is only a sight: nothing of it can be taken back.</summary>
public static class LostPackRules
{
    /// <summary>The seconds a spill lies before it is gone, as long as a body.</summary>
    public static readonly float Lifetime = 300f;

    /// <summary>The seconds at the end over which it fades.</summary>
    public static readonly float FadeSeconds = 20f;

    /// <summary>The most spills lying at once.</summary>
    public static readonly int Most = 12;

    /// <summary>Returns what lies spoiled for the things lost.</summary>
    public static LostKinds Of(IEnumerable<(string Id, ItemKind Kind)> lost)
    {
        LostKinds kinds = LostKinds.None;
        foreach ((string id, ItemKind kind) in lost)
        {
            kinds |= IsAmmo(id) ? LostKinds.Ammo : kind switch
            {
                ItemKind.Medicine => LostKinds.Medicine,
                ItemKind.Food => LostKinds.Food,
                ItemKind.Material => LostKinds.Materials,
                _ => LostKinds.Oddments,
            };
        }

        return kinds;
    }

    /// <summary>Returns the alpha of a spill of an age.</summary>
    public static float Alpha(float age)
        => Math.Clamp((Lifetime - age) / FadeSeconds, 0f, 1f);

    private static bool IsAmmo(string id)
        => id.StartsWith("ammo_", StringComparison.Ordinal) || id is "arrow" or "bolt" or "slingstone";
}
