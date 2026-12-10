namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules for which picture the main menu shows and which picture ends the game.</summary>
public static class MenuScenes
{
    /// <summary>The pictures the main menu picks from.</summary>
    public static readonly SceneKind[] Menu = [SceneKind.Street, SceneKind.BaseNight, SceneKind.Rooftop, SceneKind.Harbour, SceneKind.Rain, SceneKind.Overpass, SceneKind.LitWindow, SceneKind.Subway, SceneKind.Park];

    /// <summary>The pictures an ending picks from.</summary>
    public static readonly SceneKind[] Endings = [SceneKind.DawnBase, SceneKind.BeaconLit, SceneKind.EmptyStreet, SceneKind.Candles];

    /// <summary>The pictures the loading screen picks from: views of the city that tell nothing of what waits in it.</summary>
    public static readonly SceneKind[] Loading = [SceneKind.Rooftop, SceneKind.Harbour, SceneKind.Overpass, SceneKind.LitWindow, SceneKind.Subway, SceneKind.Park];

    /// <summary>Picks the picture of a loading screen from a seed.</summary>
    public static SceneKind PickLoading(int seed)
        => Loading[SeededRandom.From(seed, 7703).Int(0, Loading.Length)];

    /// <summary>Picks the picture behind the menu from the hour of the clock and a seed: the base and the lit window are seen after dark, the overpass at dusk, the playground by morning and day, the rooftop and the harbour mostly at the turn of the day and the street, the rain and the station at any hour.</summary>
    public static SceneKind Pick(float hour, int seed)
    {
        float h = ((hour % 24f) + 24f) % 24f;
        float[] weights = h switch
        {
            >= 5f and < 8f => [2f, 0f, 3f, 3f, 1f, 1f, 0f, 1f, 3f],
            >= 8f and < 17f => [3f, 0f, 2f, 2f, 2f, 1f, 0f, 1f, 2f],
            >= 17f and < 20f => [2f, 2f, 3f, 2f, 1f, 3f, 1f, 1f, 0f],
            _ => [2f, 3f, 2f, 1f, 2f, 0f, 3f, 2f, 0f],
        };
        return Menu[SeededRandom.From(seed, 7701).Weighted(weights)];
    }

    /// <summary>Picks the picture that ends the game from how it went: nobody beside the player is an empty street, many deaths are candles, a full crew is the base at dawn and anything else is the beacon.</summary>
    public static SceneKind Ending(EpilogueInput input)
    {
        int crew = input.Survivors.Count + input.Specialists.Count;
        if (crew == 0 && input.Players.Count <= 1)
        {
            return SceneKind.EmptyStreet;
        }

        if (input.Deaths >= 4)
        {
            return SceneKind.Candles;
        }

        return crew >= 4 ? SceneKind.DawnBase : SceneKind.BeaconLit;
    }

    /// <summary>Returns whether a picture is the live street of the backdrop rather than a painted one.</summary>
    public static bool IsStreet(SceneKind kind)
        => kind is SceneKind.Street or SceneKind.Rain;
}
