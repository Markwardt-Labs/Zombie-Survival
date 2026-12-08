namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the thrown weapons: a knife, an axe, a javelin and bolas. They are used from the bag, fly along the lane at the first zombie ahead and are spent.</summary>
public static class ThrowRules
{
    /// <summary>The seconds between two throws.</summary>
    public static readonly float Cooldown = 0.45f;

    /// <summary>Gets every thrown weapon.</summary>
    public static IReadOnlyList<ThrowSpec> All { get; } =
    [
        new("throwingknife", 18f, 230f, 0, new MeleeEffect(2f, 4f, 1f, 0f, 0f), 0f),
        new("throwingaxe", 36f, 190f, 0, new MeleeEffect(0f, 0f, 0f, 0.8f, 1f), 0f),
        new("javelin", 32f, 280f, 1, default, 0f),
        new("bolas", 3f, 210f, 1, default, 3.5f),
    ];

    /// <summary>Returns the spec of a thrown weapon, or null when the item is not one.</summary>
    public static ThrowSpec? Of(string itemId)
        => All.FirstOrDefault(s => s.Id == itemId);

    /// <summary>Returns the name of the sound of a throw.</summary>
    public static string SoundOf(string itemId)
        => itemId switch
        {
            "throwingknife" => "knifethrow",
            "throwingaxe" => "axethrow",
            "javelin" => "javelinthrow",
            _ => "bolasthrow",
        };

    /// <summary>Returns whether an item is thrown.</summary>
    public static bool IsThrown(string itemId)
        => Of(itemId) != null;
}
