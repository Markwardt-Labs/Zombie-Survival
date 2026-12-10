namespace Markwardt.ZombieSurvival;

/// <summary>What the four specialists are called, what they do and how they look.</summary>
public static class SpecialistCatalog
{
    /// <summary>The first id of a specialist encounter. Regular encounters use the id of their building, which is always lower.</summary>
    public static readonly int IdBase = 1_000_000;

    /// <summary>Gets the source group that gates finding specialists: the group of the Communications source.</summary>
    public static int Group => SourceCatalog.Of(SourceKind.Communications).Group;

    /// <summary>The engineering level a working engineer specialist adds for recipes.</summary>
    public static readonly int EngineerLevel = 2;

    private static readonly Dictionary<Specialist, string[]> names = new()
    {
        [Specialist.Scientist] = ["Dr. Okafor", "Dr. Lindqvist", "Dr. Marchetti", "Dr. Adair"],
        [Specialist.Engineer] = ["Sparks", "Rivet", "Torque", "Dynamo"],
        [Specialist.Demolitions] = ["Fuse", "Boomer", "Dusty", "Kaboom"],
        [Specialist.Scout] = ["Wren", "Fox", "Lark", "Sable"],
    };

    private static readonly Dictionary<Specialist, string[]> personalities = new()
    {
        [Specialist.Scientist] = ["Labels every sample, even the ones that bite.", "Still takes notes on the dead between meals.", "Believes there is a cure and says so often."],
        [Specialist.Engineer] = ["Can fix anything and keeps a list of what cannot be.", "Talks to machines more kindly than to people.", "Always has a wrench within reach."],
        [Specialist.Demolitions] = ["Counts the seconds of every fuse out loud.", "Loves a good collapse and misses the old quarry.", "Steady hands and a very short temper."],
        [Specialist.Scout] = ["Moves without a sound and never takes the main road.", "Knows every alley, vent and cellar by heart.", "Leaves chalk marks only they can read."],
    };

    private static readonly (int Shirt, int Pant)[] outfits = [(5, 5), (7, 0), (6, 2), (2, 4)];

    // Worn over the outfit so each kind reads at a glance: a lab coat, coveralls and a tool bag, a hi-vis vest and a poncho with a satchel.
    private static readonly (int Vest, int Pack)[] gear = [(15, 0), (17, 4), (8, 0), (35, 2)];

    /// <summary>Returns the encounter id of a specialist.</summary>
    public static int IdOf(Specialist specialist)
        => IdBase + (int)specialist;

    /// <summary>Returns whether an encounter or member id belongs to a specialist.</summary>
    public static bool IsSpecialistId(int id)
        => id >= IdBase;

    /// <summary>Returns the lower case name of the kind, such as "demolitions expert".</summary>
    public static string Noun(Specialist specialist)
        => specialist switch
        {
            Specialist.Scientist => "scientist",
            Specialist.Engineer => "engineer",
            Specialist.Demolitions => "demolitions expert",
            _ => "scout",
        };

    /// <summary>Returns the text a project or research that needs a specialist shows when none is recruited, such as "Needs a scientist".</summary>
    public static string Needs(Specialist specialist)
        => $"Needs {(specialist == Specialist.Engineer ? "an" : "a")} {Noun(specialist)}";

    /// <summary>Returns what a specialist does for the base.</summary>
    public static string Job(Specialist specialist)
        => specialist switch
        {
            Specialist.Scientist => "Runs the labs: zombie power research",
            Specialist.Engineer => "Builds and keeps up advanced equipment, handcars and sewer boats. Counts as engineer level 2",
            Specialist.Demolitions => "Clears rubble from collapsed streets",
            _ => "Finds the hidden ways into the catacombs",
        };

    /// <summary>Returns the first names a kind is picked from.</summary>
    public static IReadOnlyList<string> Names(Specialist specialist)
        => names[specialist];

    /// <summary>Returns the personality lines a kind is picked from.</summary>
    public static IReadOnlyList<string> Personalities(Specialist specialist)
        => personalities[specialist];

    /// <summary>Returns the accessory drawn on the figure of a kind: goggles, hard hat, helmet or bandana.</summary>
    public static int Accessory(Specialist specialist)
        => (int)specialist + 1;

    /// <summary>Returns the trade shown beside a specialist; it has no effect on their job.</summary>
    public static SurvivorTrade Trade(Specialist specialist)
        => specialist switch
        {
            Specialist.Scientist => SurvivorTrade.Nurse,
            Specialist.Engineer => SurvivorTrade.Mechanic,
            Specialist.Demolitions => SurvivorTrade.Soldier,
            _ => SurvivorTrade.Scout,
        };

    /// <summary>Returns a look for a specialist: a fixed outfit and accessory with a random face.</summary>
    public static SurvivorLook Look(Specialist specialist, SeededRandom random)
    {
        SurvivorLook look = SurvivorLook.Random(random) with
        {
            Shirt = outfits[(int)specialist].Shirt,
            Pant = outfits[(int)specialist].Pant,
            Headwear = 0,
            Accessory = Accessory(specialist),
            Vest = gear[(int)specialist].Vest,
            Pack = gear[(int)specialist].Pack,
        };

        // The seventh round gives a specialist one of thirty outfits of the job on top, with the colors that make it known kept; the draw comes last.
        NpcRole role = specialist switch { Specialist.Scientist => NpcRole.Medic, Specialist.Engineer => NpcRole.Mechanic, Specialist.Demolitions => NpcRole.Guard, _ => NpcRole.Scavenger };
        int outfit = random.Int(0, NpcOutfits.Count);
        return random.Chance(0.5f) ? NpcOutfits.Dress(look, role, outfit, keepColors: true) with { Accessory = look.Accessory } : look;
    }
}
