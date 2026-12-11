namespace Markwardt.ZombieSurvival;

/// <summary>What can be built at a claimed outpost, one to each. The numbers are saved and sent, so only append.</summary>
public enum OutpostWorkKind
{
    /// <summary>A barrel under a tarp that catches water to draw off.</summary>
    Cistern,

    /// <summary>A sorting bench where useful odds and ends pile up.</summary>
    Bench,

    /// <summary>A brazier fed with planks that keeps the road to the outpost watched while it burns.</summary>
    WatchFire,

    /// <summary>A cot under a lean-to to rest on and come back to.</summary>
    Cot,
}
