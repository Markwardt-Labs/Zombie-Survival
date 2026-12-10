namespace Markwardt.ZombieSurvival;

/// <summary>The hazards of the streets of one city. Every machine plans the same from the city, so none of it is sent or saved.</summary>
public sealed record StreetHazardPlan
{
    public static StreetHazardPlan Empty { get; } = new() { Cars = [], Spills = [], Glass = [] };

    public required IReadOnlyList<LiveCar> Cars { get; init; }

    public required IReadOnlyList<FuelSpill> Spills { get; init; }

    public required IReadOnlyList<GlassPatch> Glass { get; init; }
}
