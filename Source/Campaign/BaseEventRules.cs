namespace Markwardt.ZombieSurvival;

/// <summary>A day of the base that is about the people in it: nothing is gained or lost but a mood.</summary>
public enum BaseEventKind : byte
{
    /// <summary>An ordinary day.</summary>
    None = 0,

    /// <summary>The survivors eat well together.</summary>
    Feast = 1,

    /// <summary>The survivors see off one of their own.</summary>
    Funeral = 2,

    /// <summary>Two rivals have words.</summary>
    Fight = 3,

    /// <summary>Two friends marry.</summary>
    Wedding = 4,
}

/// <summary>The pure rules of the base events: which one a day brings and what it does to the mood of the survivors. They are flavour with a bark, a sound and a small change in the missed meals, and they take nothing from the stash and give nothing to it.</summary>
public static class BaseEventRules
{
    /// <summary>The fewest survivors a feast needs.</summary>
    public static readonly int FeastCrew = 3;

    /// <summary>The fewest dishes in the stash that a feast needs.</summary>
    public static readonly int FeastDishes = 4;

    /// <summary>The chance a day has a feast when it can.</summary>
    public static readonly float FeastChance = 0.2f;

    /// <summary>The chance a day has a fight when there are rivals.</summary>
    public static readonly float FightChance = 0.15f;

    /// <summary>The share of fights a bunk curtain keeps from happening, and a demolitions expert's calm.</summary>
    public static readonly float CurtainShare = 0.6f;

    /// <summary>Returns the ids of the foods that count as a dish for a feast.</summary>
    public static bool IsDish(string item)
        => ItemCatalogNinth.DishIds.Contains(item) || item is "soup" or "meal" or "venisonstew" or "farmersoup" or "cornbread" or "chickensoup" or "honeycake";

    /// <summary>Returns the event a day brings from what the base has: a death yesterday always brings a funeral, a pair's wedding day a wedding, then a fight between rivals or a feast by chance.</summary>
    public static BaseEventKind Roll(int seed, int day, int crew, int dishes, bool lostYesterday, bool weddingToday, bool rivals, bool feastTable, float fightFactor = 1f)
    {
        if (lostYesterday)
        {
            return BaseEventKind.Funeral;
        }

        if (weddingToday)
        {
            return BaseEventKind.Wedding;
        }

        SeededRandom random = SeededRandom.From(seed, 8203, day);
        float fight = random.Float();
        float feast = random.Float();
        if (rivals && fight < FightChance * fightFactor)
        {
            return BaseEventKind.Fight;
        }

        return crew >= FeastCrew && dishes >= FeastDishes && feast < FeastChance * (feastTable ? 2f : 1f) ? BaseEventKind.Feast : BaseEventKind.None;
    }

    /// <summary>Returns the factor on the chance of a fight from a bunk curtain and a calm hand.</summary>
    public static float FightFactor(bool curtains, bool demolitions)
        => (curtains ? 1f - CurtainShare : 1f) * SpecialistEffects.FightFactor(demolitions);

    /// <summary>Returns how many missed meals the event takes off each survivor: a feast or a wedding lifts the whole base by two, a funeral by one with a memorial and none without, and a fight by none.</summary>
    public static int Relief(BaseEventKind kind, bool memorial, bool feastTable)
        => kind switch
        {
            BaseEventKind.Feast => feastTable ? 3 : 2,
            BaseEventKind.Wedding => 2,
            BaseEventKind.Funeral => memorial ? 1 : 0,
            _ => 0,
        };

    /// <summary>Returns the name of the cue played at the base for an event.</summary>
    public static string Sound(BaseEventKind kind)
        => kind switch
        {
            BaseEventKind.Feast => "toast",
            BaseEventKind.Funeral => "funeralbell",
            BaseEventKind.Fight => "scuffle",
            BaseEventKind.Wedding => "weddingchime",
            _ => string.Empty,
        };

    /// <summary>Returns the bark situation the crew speaks in after an event.</summary>
    public static BarkSituation Situation(BaseEventKind kind)
        => kind switch
        {
            BaseEventKind.Feast => BarkSituation.Feast,
            BaseEventKind.Funeral => BarkSituation.Funeral,
            BaseEventKind.Fight => BarkSituation.Fight,
            _ => BarkSituation.Wedding,
        };
}
