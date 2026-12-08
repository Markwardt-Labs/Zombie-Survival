namespace Markwardt.ZombieSurvival;

/// <summary>Pure placement of the right column of the HUD.</summary>
public static class HudLayout
{
    /// <summary>The space between two blocks of the column.</summary>
    public static readonly float Gap = 6f;

    /// <summary>The top of the column.</summary>
    public static readonly float Top = 6f;

    /// <summary>The least distance of the compass from the top, which keeps it clear of the toolbar.</summary>
    public static readonly float CompassTop = 28f;

    /// <summary>Returns where the party block and the compass start when the other players and the party take the given heights (zero for a block that is not shown): each block sits under the one above, so nothing covers anything else.</summary>
    public static (float PartyY, float CompassY) RightColumn(float rosterHeight, float partyHeight)
    {
        float y = Top;
        if (rosterHeight > 0f)
        {
            y += rosterHeight + Gap;
        }

        float partyY = y;
        if (partyHeight > 0f)
        {
            y += partyHeight + Gap;
        }

        return (partyY, Math.Max(CompassTop, y));
    }
}
