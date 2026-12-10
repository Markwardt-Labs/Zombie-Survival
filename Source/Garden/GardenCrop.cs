namespace Markwardt.ZombieSurvival;

/// <summary>What grows in a planter box. Saved and sent between machines, so new crops are only added at the end.</summary>
public enum GardenCrop
{
    /// <summary>Bare soil.</summary>
    None,
    Tomato,
    Sweetcorn,
    Pumpkin,
    Onion,
    Herbs,
}
