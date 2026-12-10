namespace Markwardt.ZombieSurvival;

/// <summary>How a street find was left, so that two of a kind do not look or pay alike. It is read from the seed of the plan with a roll of its own, so nothing about where finds stand changes.</summary>
public enum FindCircumstance
{
    /// <summary>Nothing beside it.</summary>
    Plain,

    /// <summary>Somebody ran: a tipped bag spills the goods of the district, which are taken too.</summary>
    LeftInHaste,

    /// <summary>A survivor sign chalked on the pavement, with the stick of chalk still beside it.</summary>
    Marked,

    /// <summary>There was a struggle: a dropped bandage can be taken, and one of the dead is still close.</summary>
    Struggle,
}

/// <summary>The rules of the circumstances of a find.</summary>
public static class FindCircumstances
{
    /// <summary>Returns how the find of a plan was left: two in five are plain.</summary>
    public static FindCircumstance Of(EncounterPlan plan)
    {
        int roll = SeededRandom.From(plan.Seed, 963).Int(0, 5);
        return roll < 2 ? FindCircumstance.Plain : (FindCircumstance)(roll - 1);
    }

    /// <summary>Returns what the circumstance adds to the find, or null for a plain one.</summary>
    public static (string Id, int Count)? Extra(EncounterPlan plan)
        => Of(plan) switch
        {
            FindCircumstance.LeftInHaste => EncounterLoot.Flavor(plan.District, SeededRandom.From(plan.Seed, 964)),
            FindCircumstance.Marked => ("chalk", 1),
            FindCircumstance.Struggle => ("bandage", 1),
            _ => null,
        };
}
