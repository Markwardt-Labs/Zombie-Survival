namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of which buildings have a roof you can walk on and how it is reached: tall and large buildings have a stair hut from the top floor, a minority of low ones only a ladder up the facade.</summary>
public static class RoofPlan
{
    /// <summary>The chances of a kind of building: the stairs to the roof, and a ladder as the only way up. The rest of the roll means no roof.</summary>
    public readonly record struct Rule(float Stairs, float Ladder);

    /// <summary>The share of stair roofs that also have a ladder down to the street.</summary>
    public static readonly float ExtraLadderChance = 0.125f;

    /// <summary>The narrowest wall a ladder can be set on.</summary>
    public static readonly int MinLadderWall = 140;

    /// <summary>The kinds of building that are tall enough for stairs to the roof as soon as they have two floors.</summary>
    private static readonly BuildingType[] tall =
    [
        BuildingType.Apartments, BuildingType.Tenement, BuildingType.Office, BuildingType.Highrise, BuildingType.Hotel,
        BuildingType.Clinic, BuildingType.School, BuildingType.PoliceStation, BuildingType.Bank, BuildingType.Library,
    ];

    /// <summary>Returns the roof chances of a building kind with a number of floors. Landmarks follow the ordinary kind their inside follows.</summary>
    public static Rule RuleOf(BuildingType type, int floors)
        => BuildingTypes.InteriorOf(type) switch
        {
            BuildingType t when tall.Contains(t) => floors >= 2 ? new Rule(1f, 0f) : new Rule(0.7f, 0.1f),
            BuildingType.Warehouse or BuildingType.Supermarket or BuildingType.Theater => new Rule(0.75f, 0.1f),
            BuildingType.Brownstone => floors >= 3 ? new Rule(0.5f, 0.1f) : new Rule(0.3f, 0.12f),
            BuildingType.Garage => new Rule(0f, 0.22f),
            BuildingType.Diner => new Rule(0f, 0.2f),
            BuildingType.Bar => new Rule(0f, 0.18f),
            BuildingType.Hardware => new Rule(0f, 0.16f),
            BuildingType.CornerShop => new Rule(0f, 0.14f),
            BuildingType.Bakery or BuildingType.Pharmacy => new Rule(0f, 0.12f),
            BuildingType.Laundromat => new Rule(0f, 0.1f),
            BuildingType.House => new Rule(0f, 0.1f),
            BuildingType.Cottage => new Rule(0f, 0.08f),
            _ => new Rule(0f, 0f),
        };

    /// <summary>Returns whether a kind of building is low: its roof is only ever reached by a ladder.</summary>
    public static bool IsLow(BuildingType type)
        => RuleOf(type, 1).Stairs <= 0f && RuleOf(type, 1).Ladder > 0f;

    /// <summary>Picks the roof access of a building from a roll between 0 and 1.</summary>
    public static RoofAccess Choose(BuildingType type, int floors, float roll)
    {
        Rule rule = RuleOf(type, floors);
        return roll < rule.Stairs ? RoofAccess.Stairs : roll < rule.Stairs + rule.Ladder ? RoofAccess.Ladder : RoofAccess.None;
    }

    /// <summary>Returns whether a stair roof also has a ladder down to the street, from a roll between 0 and 1.</summary>
    public static bool HasExtraLadder(float roll)
        => roll < ExtraLadderChance;

    /// <summary>Returns how many zombies wander a roof when someone first comes up: none on more than half, at most three.</summary>
    public static int ZombieCount(float roll)
        => roll < 0.55f ? 0 : roll < 0.78f ? 1 : roll < 0.92f ? 2 : 3;

    /// <summary>Returns how many zombies wander a roof for a number of players: <see cref="ZombieCount(float)"/> scaled by the co-op factor.</summary>
    public static int ZombieCount(float roll, int players)
        => CoopRules.Scale(ZombieCount(roll), players);

    /// <summary>Returns the depth of the walkable roof of a kind of building from a roll between 0 and 1: about one row of rooms for most, two for the large kinds.</summary>
    public static int Depth(BuildingType type, float roll)
        => InteriorGenerator.IsLarge(type)
            ? 280 + (int)MathF.Round(roll * 100f)
            : 220 + (int)MathF.Round(roll * 80f);
}
