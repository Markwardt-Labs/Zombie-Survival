namespace Markwardt.ZombieSurvival;

/// <summary>The pure numbers of the special locations: prices from item values, daily limits, the dice, the buffs and the spacing of the places.</summary>
public static class PlaceRules
{
    /// <summary>The share a special location keeps on a deal, as for the wandering trader.</summary>
    public static readonly float Margin = TradePlan.Margin;

    /// <summary>The smaller share a character keeps on a deal for a friend.</summary>
    public static readonly float FriendMargin = 0.1f;

    /// <summary>The trust from which a character gives the friend price and the better services.</summary>
    public static readonly int FriendTrust = 3;

    /// <summary>The most items a deal asks of one kind, so it still fits a bag.</summary>
    public static readonly int MaxAsk = 20;

    /// <summary>The skill experience of one lesson.</summary>
    public static readonly int LessonXp = 15;

    /// <summary>The lessons that can be had in a day at one place.</summary>
    public static readonly int LessonsPerDay = 2;

    /// <summary>The seconds a blessing or a meal lasts.</summary>
    public static readonly float BuffSeconds = 300f;

    /// <summary>The factor on maximum health while steady.</summary>
    public static readonly float SteadyHealth = 1.15f;

    /// <summary>The factor on stamina recovery while hearty.</summary>
    public static readonly float HeartyStamina = 1.25f;

    /// <summary>The chance that a wager is won. The prize is double the stake, so a wager costs a tenth on average.</summary>
    public static readonly float WagerChance = 0.45f;

    /// <summary>The least distance in x between two special buildings on the same street.</summary>
    public static readonly float MinGap = 400f;

    /// <summary>The share of a damaged weapon or armor piece a repair brings back.</summary>
    public static readonly int RepairPercent = 100;

    private static readonly int firstSpeaker = -100;

    /// <summary>Returns the speaker id of a location: below the trader key, one for each location.</summary>
    public static int SpeakerId(int location)
        => firstSpeaker - location;

    /// <summary>Returns the location of a speaker id, or minus one when it is not a place.</summary>
    public static int LocationOf(int speaker)
        => speaker <= firstSpeaker ? firstSpeaker - speaker : -1;

    /// <summary>Returns how many of a payment item a deal asks for goods: the goods are worth at most the payment divided by one plus the margin. Never fewer than one and capped at <see cref="MaxAsk"/>.</summary>
    public static int Ask(string give, int giveCount, string pay, bool friend)
    {
        float need = ItemValues.Of(give) * giveCount * (1f + (friend ? FriendMargin : Margin));
        return Math.Clamp((int)MathF.Ceiling(need / ItemValues.Of(pay)), 1, MaxAsk);
    }

    /// <summary>Returns whether a deal keeps at least the margin: what is asked is worth at least the goods plus the share.</summary>
    public static bool KeepsMargin(string give, int giveCount, string pay, int payCount, bool friend)
        => ItemValues.Of(pay) * payCount >= ItemValues.Of(give) * giveCount * (1f + (friend ? FriendMargin : Margin)) - 0.001f;

    /// <summary>Returns whether a wager is won. It is fixed by the world, the person, the day and how many wagers came before, so reloading does not change the dice.</summary>
    public static bool WagerWon(int seed, int speaker, int day, int count)
        => SeededRandom.From(seed, 733, speaker, (day * 100) + count).Chance(WagerChance);

    /// <summary>Returns the key a use of a limited service is counted under.</summary>
    public static string UseKey(int speaker, string service)
        => $"{speaker}.{service}";

    /// <summary>Returns the share of a weapon or armor piece that is worn down, from zero to one.</summary>
    public static float Wear(int durability, int max)
        => max <= 0 ? 0f : 1f - Math.Clamp(durability / (float)max, 0f, 1f);

    /// <summary>Returns the durability a piece gets back from a repair of a share of its maximum, never above the maximum.</summary>
    public static int Repaired(int durability, int max, int percent)
        => Math.Min(max, durability + (int)MathF.Ceiling(max * percent / 100f));

    /// <summary>Returns the health factor of the buff of a kind.</summary>
    public static float HealthFactor(PlaceBuffKind kind)
        => kind == PlaceBuffKind.Steady ? SteadyHealth : 1f;

    /// <summary>Returns the stamina recovery factor of the buff of a kind.</summary>
    public static float StaminaFactor(PlaceBuffKind kind)
        => kind == PlaceBuffKind.Hearty ? HeartyStamina : 1f;
}

/// <summary>The kinds of strength a place gives for a few minutes.</summary>
public enum PlaceBuffKind
{
    /// <summary>No buff.</summary>
    None,

    /// <summary>A blessing: a steadier body, more health at most.</summary>
    Steady,

    /// <summary>A hot meal or hard drill: stamina comes back faster.</summary>
    Hearty,
}

/// <summary>The strength the local player carries for a while. It belongs to the machine of the player, is not saved and has nothing to show in the interface.</summary>
public sealed class PlaceBuffs
{
    /// <summary>Gets the kind now, or none.</summary>
    public PlaceBuffKind Kind { get; private set; }

    /// <summary>Gets the seconds left.</summary>
    public float Left { get; private set; }

    /// <summary>Gets whether a buff is on.</summary>
    public bool Active => Kind != PlaceBuffKind.None && Left > 0f;

    /// <summary>Gets the factor on maximum health.</summary>
    public float Health => Active ? PlaceRules.HealthFactor(Kind) : 1f;

    /// <summary>Gets the factor on stamina recovery.</summary>
    public float Stamina => Active ? PlaceRules.StaminaFactor(Kind) : 1f;

    /// <summary>Starts a buff, replacing the one before.</summary>
    public void Start(PlaceBuffKind kind, float seconds)
    {
        Kind = kind;
        Left = kind == PlaceBuffKind.None ? 0f : seconds;
    }

    /// <summary>Counts the time down.</summary>
    public void Tick(float dt)
    {
        if (Left <= 0f)
        {
            return;
        }

        Left -= dt;
        if (Left <= 0f)
        {
            Kind = PlaceBuffKind.None;
            Left = 0f;
        }
    }

    /// <summary>Ends the buff, for example on death.</summary>
    public void Clear()
    {
        Kind = PlaceBuffKind.None;
        Left = 0f;
    }
}
