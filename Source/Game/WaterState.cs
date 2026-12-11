namespace Markwardt.ZombieSurvival;

/// <summary>How a water source stands now.</summary>
/// <param name="Capacity">The drinks it holds, or -1 when it never runs out.</param>
/// <param name="Left">The drinks left, or -1 when it never runs out.</param>
/// <param name="Foul">Whether the water is brown or green.</param>
/// <param name="Used">Whether somebody has drawn from it.</param>
public readonly record struct WaterState(int Capacity, int Left, bool Foul, bool Used)
{
    /// <summary>Gets whether there is nothing to drink.</summary>
    public bool Dry => Left == 0;
}
