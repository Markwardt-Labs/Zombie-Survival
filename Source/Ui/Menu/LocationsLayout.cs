namespace Markwardt.ZombieSurvival;

/// <summary>The fixed sizes of a row of the Locations page. The name and the place clip to whatever room is left, so a row fits the narrowest page, and the place moves under the name in the compact layout.</summary>
public static class LocationsLayout
{
    /// <summary>The width of the arrow that marks the tracked location.</summary>
    public static readonly float MarkWidth = 5f;

    /// <summary>The width of the kind icon.</summary>
    public static readonly float IconWidth = 12f;

    /// <summary>The space between the parts of a row.</summary>
    public static readonly float Gap = 4f;

    /// <summary>The narrowest the name and place column may get before its text clips.</summary>
    public static readonly float TextMinimum = 40f;

    /// <summary>The design width of the Track and Untrack button.</summary>
    public static readonly float ButtonWidth = 56f;

    /// <summary>The design width of the Archive and Restore button.</summary>
    public static readonly float ArchiveWidth = 56f;

    /// <summary>The height of the heading of a section, with the gap under it.</summary>
    public static readonly float HeadingHeight = 20f;

    /// <summary>The height of the archive heading button, with its separator.</summary>
    public static readonly float ArchiveHeadingHeight = 26f;

    /// <summary>The space a row's frame and the list gap add around it.</summary>
    public static readonly float RowPadding = 3f;

    /// <summary>The height of the list rows before the archive and the compact one line layout: two lines of text and a 20 high button.</summary>
    public static readonly float OldRowHeight = 34f;

    /// <summary>Returns the height of one row: a single line, or two lines in the compact layout where the place sits under the name.</summary>
    public static float RowHeight(bool compact)
        => compact ? UiText.ListRow + 9f : UiText.ListRow;

    /// <summary>Returns the height of the list: <paramref name="sections"/> headings and <paramref name="rows"/> rows, plus the archive heading and its <paramref name="archivedRows"/> rows when the archive holds any and is open.</summary>
    public static float ListHeight(int sections, int rows, int archivedRows, bool archiveOpen, bool compact)
        => (sections * HeadingHeight) + (rows * (RowHeight(compact) + RowPadding)) + (archivedRows > 0 ? ArchiveHeadingHeight + (archiveOpen ? archivedRows * (RowHeight(compact) + RowPadding) : 0f) : 0f);

    /// <summary>Returns how many rows show at once in a page of a height.</summary>
    public static int VisibleRows(float pageHeight, bool compact)
        => (int)MathF.Floor(Math.Max(0f, pageHeight) / (RowHeight(compact) + RowPadding));

    /// <summary>Gets the least width a row needs, with the place under the name: mark, icon, text, Track and Archive.</summary>
    public static float RowMinimum => MarkWidth + Gap + IconWidth + Gap + TextMinimum + Gap + ButtonWidth + Gap + ArchiveWidth;

    /// <summary>Returns whether the place and status of a row sit beside the name on one line: only when the page is not compact.</summary>
    public static bool StatusBeside(bool compact)
        => !compact;
}
