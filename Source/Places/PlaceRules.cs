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

    /// <summary>How near to the door a zombie must be, in pixels, when a player it hunts goes into a place, to be able to follow.</summary>
    public static readonly float FollowRange = 300f;

    /// <summary>How long after a player went in the zombies that were after them may still follow, in seconds.</summary>
    public static readonly float FollowSeconds = 20f;

    /// <summary>How far from the door of a lived-in place no zombie is put down in the street, in pixels.</summary>
    public static readonly float FrontageClear = 140f;

    private static readonly int firstSpeaker = -100;

    private static readonly int firstHandSpeaker = -1000;

    /// <summary>Returns the speaker id of a location: below the trader key, one for each location.</summary>
    public static int SpeakerId(int location)
        => firstSpeaker - location;

    /// <summary>Returns the location of a speaker id, or minus one when it is not a place.</summary>
    public static int LocationOf(int speaker)
        => speaker <= firstSpeaker ? firstSpeaker - speaker : -1;

    /// <summary>Returns the speaker id of an extra resident of a location, below every place keeper: the number of the location and of the person.</summary>
    public static int HandSpeakerId(int location, int index)
        => firstHandSpeaker - ((location * 4) + index);

    /// <summary>Returns whether a zombie may go through a door into a building: it always may when nobody lives there any more or it is in the building already, and otherwise only when it hunts a player who went in, was no farther than <see cref="FollowRange"/> from the zombie when they did, and went in no more than <see cref="FollowSeconds"/> ago. A zombie that wanders, thins out or hunts someone who is not a player never may.</summary>
    /// <param name="residentLives">Whether any resident of the building is alive.</param>
    /// <param name="insideAlready">Whether the zombie is in the building already, going from room to room.</param>
    /// <param name="huntsPlayer">Whether the zombie is after a player, and not a person of the city.</param>
    /// <param name="distanceWhenEntered">The distance between the zombie and the player at the moment the player went in, in pixels, or a large number when it did not hunt them then.</param>
    /// <param name="secondsSinceEntered">The seconds since that player went in.</param>
    public static bool MayEnter(bool residentLives, bool insideAlready, bool huntsPlayer, float distanceWhenEntered, float secondsSinceEntered)
        => !residentLives || insideAlready || (huntsPlayer && distanceWhenEntered <= FollowRange && secondsSinceEntered <= FollowSeconds);

    /// <summary>Returns the x a zombie is put at in a street in front of a place: an x within <see cref="FrontageClear"/> of a door moves out to the edge of that stretch, on the side it was on.</summary>
    public static float ClearFrontage(float x, float doorX)
        => Math.Abs(x - doorX) >= FrontageClear ? x : doorX + (x >= doorX ? FrontageClear : -FrontageClear);

    /// <summary>Returns how many of a payment item a deal asks for goods: the goods are worth at most the payment divided by one plus the margin. Never fewer than one and capped at <see cref="MaxAsk"/>.</summary>
    public static int Ask(string give, int giveCount, string pay, bool friend)
    {
        float need = ItemValues.Of(give) * giveCount * (1f + (friend ? FriendMargin : Margin));
        return Math.Clamp((int)MathF.Ceiling(need / ItemValues.Of(pay)), 1, MaxAsk);
    }

    /// <summary>Returns whether a deal keeps at least the margin: what is asked is worth at least the goods plus the share.</summary>
    public static bool KeepsMargin(string give, int giveCount, string pay, int payCount, bool friend)
        => ItemValues.Of(pay) * payCount >= ItemValues.Of(give) * giveCount * (1f + (friend ? FriendMargin : Margin)) - 0.001f;

    /// <summary>Returns what a counter service puts in front of a visitor, by the key its use is counted under, or null for one that serves nothing, such as a drill or a resoled boot.</summary>
    public static PlaceServing? Serving(string service)
        => service switch
        {
            "plate" => new PlaceServing(45f, 20f),
            "bowl" => new PlaceServing(40f, 25f),
            "pancake" => new PlaceServing(35f, 5f),
            "ration" => new PlaceServing(30f, 5f),
            "rasher" => new PlaceServing(22f, 0f),
            "egg" or "strip" => new PlaceServing(20f, 0f),
            "honey" => new PlaceServing(8f, 0f),
            "cup" or "nettle" => new PlaceServing(0f, 25f),
            "tonic" => new PlaceServing(0f, 15f),
            "warm" => new PlaceServing(0f, 15f, true),
            _ => null,
        };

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

/// <summary>A hot plate or cup handed over a counter.</summary>
/// <param name="Food">The food it gives.</param>
/// <param name="Water">The water it gives.</param>
/// <param name="WarmsThrough">Whether a seat at the stove comes with it, which warms and dries the visitor.</param>
public readonly record struct PlaceServing(float Food, float Water, bool WarmsThrough = false);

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
