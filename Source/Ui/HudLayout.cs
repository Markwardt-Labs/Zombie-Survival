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

    /// <summary>The height the compass and its label need under the blocks of the column.</summary>
    public static readonly float CompassFootprint = 56f;

    /// <summary>Returns the height the other players and the party may take together in a canvas of the given height in the units of the column, which keeps the compass on the screen.</summary>
    public static float ColumnBudget(float canvasHeight)
        => canvasHeight - Top - CompassFootprint - (2f * Gap);

    /// <summary>How a list of rows is shown: how many rows, how many are left out (shown by a plus line), and whether the rows are the thin ones.</summary>
    /// <param name="Shown">The rows drawn.</param>
    /// <param name="Hidden">The rows left out, counted by the plus line.</param>
    /// <param name="Compact">Whether the rows are the thin ones.</param>
    public readonly record struct RowPlan(int Shown, int Hidden, bool Compact);

    /// <summary>Plans the rows of a list that may take an available height: full rows when they fit, thin rows when those fit, otherwise as many thin rows as fit under a plus line for the rest.</summary>
    public static RowPlan PlanRows(int count, float available, float fullRow, float compactRow, float moreRow)
    {
        if (count <= 0)
        {
            return new RowPlan(0, 0, false);
        }

        if (count * fullRow <= available)
        {
            return new RowPlan(count, 0, false);
        }

        if (count * compactRow <= available)
        {
            return new RowPlan(count, 0, true);
        }

        int shown = Math.Clamp((int)MathF.Floor((available - moreRow) / compactRow), 1, count);
        return new RowPlan(shown, count - shown, true);
    }
}
