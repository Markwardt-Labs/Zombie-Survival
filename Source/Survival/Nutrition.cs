namespace Markwardt.ZombieSurvival;

/// <summary>What eating, drinking or taking one item gives back to the needs of a survivor.</summary>
/// <param name="Food">Points of food.</param>
/// <param name="Water">Points of water.</param>
/// <param name="Rest">Points of rest, from a stimulant.</param>
public readonly record struct Nutrition(float Food = 0f, float Water = 0f, float Rest = 0f)
{
    /// <summary>Gets whether the item gives nothing to any need.</summary>
    public bool Empty => Food <= 0f && Water <= 0f && Rest <= 0f;
}
