namespace Markwardt.ZombieSurvival;

/// <summary>A painted picture used behind the main menu, on the loading screen and at the end of the game. The menu shows the street and the rain (both the live street of <see cref="MenuBackdrop"/>), the base at night and the painted views (see <see cref="MenuScenes.Menu"/>); the ending shows one of four for how the game ended; the loading screen shows the views of <see cref="MenuScenes.Loading"/>.</summary>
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

    /// <summary>A broken highway overpass with abandoned cars at dusk.</summary>
    Overpass,

    /// <summary>A lamp lit room at night with rain on its window.</summary>
    LitWindow,

    /// <summary>An underground station with a stopped train and a lantern on the platform.</summary>
    Subway,

    /// <summary>A neighbourhood playground at first light.</summary>
    Park,
}

/// <summary>The moving parts of a painted picture, drawn over it every frame: smoke columns, warm lights that flicker, birds, and rain.</summary>
/// <param name="Smoke">Where a column of smoke rises from, in picture pixels.</param>
/// <param name="Lights">Where a warm light flickers, in picture pixels, with its radius and color.</param>
/// <param name="Birds">How many birds cross the sky.</param>
/// <param name="Rain">Whether rain falls.</param>
public sealed record SceneLife(IReadOnlyList<Vector2> Smoke, IReadOnlyList<(Vector2 Position, float Radius, Color Color)> Lights, int Birds, bool Rain);
