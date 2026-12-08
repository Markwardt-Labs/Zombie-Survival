namespace Markwardt.ZombieSurvival;

/// <summary>The fixed sizes of a row of the Locations page. The name and the place clip to whatever room is left, so a row fits the narrowest page, and the status moves under the name in the compact layout.</summary>
public static class LocationsLayout
{
    /// <summary>The width of the kind icon.</summary>
    public static readonly float IconWidth = 16f;

    /// <summary>The space between the parts of a row.</summary>
    public static readonly float Gap = 6f;

    /// <summary>The narrowest the name and place column may get before its text clips.</summary>
    public static readonly float TextMinimum = 40f;

    /// <summary>The width of the Track and Untrack button.</summary>
    public static readonly float ButtonWidth = 64f;

    /// <summary>Gets the least width a row needs, with the status under the name.</summary>
    public static float RowMinimum => IconWidth + Gap + TextMinimum + Gap + ButtonWidth;

    /// <summary>Returns whether the status of a row sits beside the name: only when the page is not compact.</summary>
    public static bool StatusBeside(bool compact)
        => !compact;
}
