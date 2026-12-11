namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] coreNames = ["swing", "hit", "die", "bash", "crash", "door", "hurt", "scare", "roar", "groan", "pickup", "search", "hammer", "equip", "break", "click", "calm"];

    private static HashSet<string>? everyName;

    private static HashSet<string> EveryName()
        => everyName ??=
        [
            .. coreNames, .. cueNames, .. bedNames, .. gadgetNames, .. combatNames, .. varietyNames, .. fieldNames, .. lifeNames, .. fourthNames, .. fifthNames, .. sixthNames, .. seventhNames, .. ninthNames,
            .. tenthNames, .. eleventhNames, .. twelfthNames, .. encounters17Names, .. sixteenthNames, .. bossNames, .. animalNames, .. petNames, .. storyNames, .. polishNames, .. interiorNames, .. placeNames, .. skyNames, .. ailmentNames, .. hazardNames, .. feralNames, .. deathNames, .. dailyNames, .. tellNames, .. cookingNames,
        ];

    /// <summary>Gets the name of every sound the bank makes, so a check can compare the names the code plays with the names that exist: a name the bank does not know would play a plain beep.</summary>
    public static IReadOnlyCollection<string> AllNames => EveryName();

    /// <summary>Returns whether a name is a sound the bank makes.</summary>
    public static bool Has(string name)
        => EveryName().Contains(name);
}
