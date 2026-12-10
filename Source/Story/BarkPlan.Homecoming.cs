namespace Markwardt.ZombieSurvival;

public static partial class BarkPlan
{
    // What is said after the win, by people on their own doorsteps and by the base.
    private static readonly Dictionary<BarkSituation, string[]> homecomingGeneral = new()
    {
        [BarkSituation.Homecoming] =
        [
            "We came back this morning.",
            "Mind the paint, it is wet.",
            "The roof is mostly still there.",
            "Same door. New lock.",
            "I kept the key the whole time.",
            "Kids, not past the corner!",
            "Anyone seen a decent broom?",
            "First night in our own beds.",
            "The kettle still works. Imagine.",
            "Quiet. I keep stopping to hear it.",
            "We heard the beacon from the hills.",
            "Somebody boarded this up nicely.",
            "Morning. Just... morning.",
            "I planted something. We will see.",
            "Two more boards and it is a window.",
            "The street looks smaller than I left it.",
        ],
    };
}
