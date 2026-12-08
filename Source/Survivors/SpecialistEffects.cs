namespace Markwardt.ZombieSurvival;

/// <summary>The pure effects that the recruited specialists have on the base beyond their own work: the scientist makes medicine go further, the demolitions expert drills the guards on the breaches and the scout lengthens the visits of strangers.</summary>
public static class SpecialistEffects
{
    /// <summary>The factor on the health that medicine gives with a scientist at the base.</summary>
    public static readonly float ScientistHeal = 1.08f;

    /// <summary>The factor on how long strangers stay with a scout at the base.</summary>
    public static readonly float ScoutStay = 1.25f;

    /// <summary>The defense the demolitions expert adds to the base.</summary>
    public static readonly int DemolitionsDefense = 1;

    /// <summary>The factor on the drowsy crash after a stimulant with a scientist at the base.</summary>
    public static readonly float ScientistCrash = 0.75f;

    /// <summary>The defense an inspection asks for less with an engineer at the base.</summary>
    public static readonly int EngineerEase = 1;

    /// <summary>The factor on the size of a raid with a demolitions expert at the base.</summary>
    public static readonly float DemolitionsRaid = 0.96f;

    /// <summary>The share a scout adds to the chance of a visitor at the gate.</summary>
    public static readonly float ScoutVisitors = 0.04f;

    /// <summary>The factor on the daily spoilage of stored food with a scientist at the base, who labels and rotates the stock.</summary>
    public static readonly float ScientistKeeping = 0.85f;

    /// <summary>The factor on the chance of a fight with a demolitions expert at the base, who has seen worse.</summary>
    public static readonly float DemolitionsCalm = 0.7f;

    /// <summary>The share a scout adds to the chance that a trader brings a regional special.</summary>
    public static readonly float ScoutSpecials = 0.15f;

    /// <summary>Returns whether an engineer at the base rigs a cold box for the food, even with no generator.</summary>
    public static bool RigsColdBox(bool engineer)
        => engineer;

    /// <summary>Returns the factor on how fast stored food spoils.</summary>
    public static float KeepingFactor(bool scientist)
        => scientist ? ScientistKeeping : 1f;

    /// <summary>Returns the factor on the chance of a fight.</summary>
    public static float FightFactor(bool demolitions)
        => demolitions ? DemolitionsCalm : 1f;

    /// <summary>Returns the share added to the chance that a trader brings a regional special.</summary>
    public static float SpecialsBonus(bool scout)
        => scout ? ScoutSpecials : 0f;

    /// <summary>Returns the factor on the drowsy crash that follows a stimulant.</summary>
    public static float CrashFactor(bool scientist)
        => scientist ? ScientistCrash : 1f;

    /// <summary>Returns the defense an inspection asks for less.</summary>
    public static int InspectionEase(bool engineer)
        => engineer ? EngineerEase : 0;

    /// <summary>Returns the factor on the size of a raid.</summary>
    public static float RaidFactor(bool demolitions)
        => demolitions ? DemolitionsRaid : 1f;

    /// <summary>Returns the share added to the chance of a visitor.</summary>
    public static float VisitorBonus(bool scout)
        => scout ? ScoutVisitors : 0f;

    /// <summary>Returns the factor on the health of a medicine used.</summary>
    public static float MedicineHeal(bool scientist, bool medicine)
        => scientist && medicine ? ScientistHeal : 1f;

    /// <summary>Returns the factor on how long strangers stay.</summary>
    public static float StayFactor(bool scout)
        => scout ? ScoutStay : 1f;

    /// <summary>Returns the defense a specialist adds to the base.</summary>
    public static int Defense(bool demolitions)
        => demolitions ? DemolitionsDefense : 0;
}
