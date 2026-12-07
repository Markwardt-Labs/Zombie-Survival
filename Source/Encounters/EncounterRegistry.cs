namespace Markwardt.ZombieSurvival;

/// <summary>The catalog of encounter rules: one instance of every kind.</summary>
public static class EncounterRegistry
{
    private static readonly Dictionary<EncounterKind, IEncounter> all = new IEncounter[]
    {
        new TravelerEncounter(),
        new RoadblockEncounter(),
        new DogEncounter(),
        new LootersEncounter(),
        new RadioEncounter(),
        new ShrineEncounter(),
        new SoldierEncounter(),
        new GasLeakEncounter(),
        new PowerLineEncounter(),
        new ShutterEncounter(),
    }.ToDictionary(e => e.Kind);

    /// <summary>Gets every kind of encounter.</summary>
    public static IReadOnlyCollection<IEncounter> All => all.Values;

    /// <summary>Returns the rules of a kind.</summary>
    public static IEncounter Of(EncounterKind kind)
        => all[kind];
}
