namespace Markwardt.ZombieSurvival;

/// <summary>What the dogs dragged home: someone's food bag, rags and now and then something worth the walk.</summary>
public static class FeralLoot
{
    private static readonly string[] food = ["jerky", "beans", "bar", "soup", "meal"];

    private static readonly string[] scraps = ["cloth", "rope", "tape", "bandage"];

    private static readonly string[] prizes = ["medkit", "painkillers", "battery", "nails"];

    /// <summary>Returns the finds of the den of a street, the same on every try.</summary>
    public static List<(string Id, int Count)> Roll(int seed, int zone)
    {
        SeededRandom random = SeededRandom.From(seed, 9922, zone);
        return
        [
            (random.Pick(food), random.Int(2, 4)),
            (random.Pick(scraps), random.Int(1, 3)),
            (random.Pick(prizes), 1),
        ];
    }
}
