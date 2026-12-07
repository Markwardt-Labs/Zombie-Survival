namespace Markwardt.ZombieSurvival;

/// <summary>The kinds of world event that break up a quiet stretch of play.</summary>
public enum WorldEventKind : byte
{
    None = 0,
    SupplyDrop = 1,
    Distress = 2,
    Convoy = 3,
    Migration = 4,
    Storm = 5,
    Blackout = 6,
    ColdSnap = 7,
}
