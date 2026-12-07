namespace Markwardt.ZombieSurvival;

/// <summary>The kinds of small scripted vignette that can stand in a street.</summary>
public enum EncounterKind : byte
{
    Traveler = 0,
    Roadblock = 1,
    Dog = 2,
    Looters = 3,
    Radio = 4,
    Shrine = 5,
    Soldier = 6,
    GasLeak = 7,
    PowerLine = 8,
    Shutter = 9,
}
