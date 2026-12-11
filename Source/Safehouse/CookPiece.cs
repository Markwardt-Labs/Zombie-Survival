namespace Markwardt.ZombieSurvival;

/// <summary>One dish on a campfire, kept with the fire in the save and sent with it to the other players.</summary>
public sealed class CookPiece
{
    /// <summary>Gets or sets the place on the fire: 0 left, 1 middle, 2 right.</summary>
    public int Place { get; set; }

    /// <summary>Gets or sets the item the dish gives.</summary>
    public string Dish { get; set; } = string.Empty;

    /// <summary>Gets or sets how long it has cooked, in seconds over a fire that burns well.</summary>
    public float Cooked { get; set; }
}
