namespace Markwardt.ZombieSurvival;

/// <summary>A north south street linking two street rows.</summary>
public sealed record Avenue
{
    public required int Row { get; init; }

    public required float X0 { get; init; }

    public required float X1 { get; init; }

    public float CenterX => (X0 + X1) / 2f;
}
