namespace Markwardt.ZombieSurvival;

/// <summary>What the keeper of each special place is mostly seen doing when nobody needs them: the cooks stir, the smiths hammer, the clerks write. It makes the places read apart at a glance.</summary>
public static class PlaceHabits
{
    private static readonly Dictionary<NpcIdlePose, string> habits = new()
    {
        [NpcIdlePose.Hammer] = "arms cutlery salvage armorer farrier tinsmith rider cobbler locksmith butcher",
        [NpcIdlePose.Stir] = "kitchen teahouse cookhouse smokehouse cidery bitterleaf healer mill apothecary",
        [NpcIdlePose.Write] = "charts sparks backroom post surplus clinic greengrocer seeds",
        [NpcIdlePose.Read] = "reading sanctuary hollow",
        [NpcIdlePose.Mend] = "seams weaver netloft chandlery fletcher outfitter apiary",
        [NpcIdlePose.Lean] = "round",
        [NpcIdlePose.Warm] = "lamps",
        [NpcIdlePose.Sit] = "paws",
        [NpcIdlePose.Stretch] = "hall",
        [NpcIdlePose.LookOut] = "ferry",
    };

    private static readonly Dictionary<string, NpcIdlePose> byKey = habits.SelectMany(h => h.Value.Split(' ').Select(key => (key, h.Key))).ToDictionary(p => p.key, p => p.Key);

    /// <summary>Returns the habit of the keeper of a place, or <see cref="NpcIdlePose.None"/> when it has none.</summary>
    public static NpcIdlePose Of(string key)
        => byKey.GetValueOrDefault(key);
}
