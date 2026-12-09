namespace Markwardt.ZombieSurvival;

/// <summary>A painted picture used behind the main menu, on the loading screen and at the end of the game. The menu shows the first five (a street, the base at night, a rooftop, the harbour and the rain, of which the street and the rain are the live street of <see cref="MenuBackdrop"/>); the ending shows the next four, one for how the game ended; the loading screen shows the rooftop, the harbour and the last two.</summary>
public enum SceneKind
{
    /// <summary>The shambling street under the sky of the hour.</summary>
    Street,

    /// <summary>The fortified base after dark: lit windows, a fire and a watchtower.</summary>
    BaseNight,

    /// <summary>The view over a skyline from a rooftop, with a lone figure watching.</summary>
    Rooftop,

    /// <summary>A harbour with cranes, a ship, a lighthouse and gulls.</summary>
    Harbour,

    /// <summary>The street again with rain falling over it.</summary>
    Rain,

    /// <summary>The ending of a crowded base: the base at dawn with its people on the roof.</summary>
    DawnBase,

    /// <summary>The ending of the broadcast: the beacon alight over the dark city.</summary>
    BeaconLit,

    /// <summary>The ending of a lone survivor: an empty street and one figure walking away.</summary>
    EmptyStreet,

    /// <summary>The ending after many deaths: a hill of small candles at dawn.</summary>
    Candles,

    /// <summary>A loading picture: a broken highway overpass with abandoned cars at dusk.</summary>
    Overpass,

    /// <summary>A loading picture: a lamp lit room at night with rain on its window.</summary>
    LitWindow,
}

/// <summary>The moving parts of a painted picture, drawn over it every frame: smoke columns, warm lights that flicker, birds, and rain.</summary>
/// <param name="Smoke">Where a column of smoke rises from, in picture pixels.</param>
/// <param name="Lights">Where a warm light flickers, in picture pixels, with its radius and color.</param>
/// <param name="Birds">How many birds cross the sky.</param>
/// <param name="Rain">Whether rain falls.</param>
public sealed record SceneLife(IReadOnlyList<Vector2> Smoke, IReadOnlyList<(Vector2 Position, float Radius, Color Color)> Lights, int Birds, bool Rain);
