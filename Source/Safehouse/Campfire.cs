namespace Markwardt.ZombieSurvival;

/// <summary>A campfire a player lit in a street. The host owns the list, counts the burn time down and sends the list to everyone; the fires are kept in the save with the time they have left.</summary>
public sealed class Campfire
{
    /// <summary>Gets or sets the id, unique while the game runs.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the street zone.</summary>
    public int Zone { get; set; }

    /// <summary>Gets or sets the x of the fire.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets the y of the fire.</summary>
    public float Y { get; set; }

    /// <summary>Gets or sets the seconds of burning left.</summary>
    public float Left { get; set; }

    /// <summary>Gets or sets the dishes on the fire.</summary>
    public List<CookPiece> Food { get; set; } = [];

    /// <summary>Gets where the fire burns.</summary>
    [JsonIgnore]
    public Vector2 Position => new(X, Y);

    /// <summary>Writes fires as JSON.</summary>
    public static string ToJson(IEnumerable<Campfire> fires)
        => JsonSerializer.Serialize(fires.ToList());

    /// <summary>Reads fires from JSON, or returns an empty list for a bad text.</summary>
    public static List<Campfire> FromJson(string json)
    {
        try
        {
            List<Campfire> fires = JsonSerializer.Deserialize<List<Campfire>>(json) ?? [];
            foreach (Campfire fire in fires)
            {
                fire.Food = CookRules.Sanitized(fire.Food);
            }

            return fires;
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
