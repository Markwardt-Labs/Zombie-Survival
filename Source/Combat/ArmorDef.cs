namespace Markwardt.ZombieSurvival;

/// <summary>Which part of the body a piece of armor covers.</summary>
public enum ArmorSlot
{
    Head,
    Body,
}

/// <summary>One wearable piece of armor.</summary>
/// <param name="Id">The item id.</param>
/// <param name="Slot">Where it is worn.</param>
/// <param name="Reduction">The share of damage it stops while worn.</param>
/// <param name="Durability">How much damage it can absorb before it breaks.</param>
/// <param name="Look">The number of its shape on the figure, from 1.</param>
public sealed record ArmorDef(string Id, ArmorSlot Slot, float Reduction, int Durability, int Look);
