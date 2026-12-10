namespace Markwardt.ZombieSurvival;

/// <summary>Pure sizing rules of the conversation box.</summary>
public static class DialogueLayout
{
    /// <summary>Returns the width of the text column: as wide as the room allows once the portrait and borders (<paramref name="chrome"/>) are taken out, never above the widest or below the narrowest.</summary>
    public static float TextWidth(float room, float chrome, float widest, float narrowest)
        => MathF.Floor(Math.Clamp(room - chrome, narrowest, widest));

    /// <summary>Returns the height of the first rows that fit whole into the free height, at most <paramref name="most"/> of them and never less than the first, so the list does not end through the middle of a choice.</summary>
    public static float WholeRows(IReadOnlyList<float> rows, int most, float room)
    {
        float total = 0f;
        for (int i = 0; i < Math.Min(most, rows.Count); i++)
        {
            if (i > 0 && total + rows[i] > room)
            {
                break;
            }

            total += rows[i];
        }

        return total;
    }

    /// <summary>Returns the height of the list of choices: all of <paramref name="content"/> when it is short, otherwise no more than its first rows (<paramref name="leading"/>) or the free height (<paramref name="room"/>), but never under the least. What does not fit scrolls.</summary>
    public static float ListHeight(float content, float leading, float room, float least)
        => MathF.Ceiling(Math.Min(content, Math.Max(least, Math.Min(leading, room))));

    /// <summary>Returns the scale a conversation box is drawn at so it fits the interface: one when it fits, otherwise the smaller of what the width and two thirds of the height allow, never under half.</summary>
    public static float BoxScale(Vector2 screen, Vector2 size, float margin)
        => Math.Clamp(Math.Min((screen.X - (margin * 2f)) / Math.Max(1f, size.X), screen.Y * 0.66f / Math.Max(1f, size.Y)), 0.5f, 1f);

    /// <summary>Returns where the box of a scaled size sits: centred at the bottom of the interface, a margin above its edge, in whole pixels.</summary>
    public static Vector2 BoxPosition(Vector2 screen, Vector2 shown, float margin)
        => new(MathF.Round((screen.X - shown.X) / 2f), MathF.Round(screen.Y - shown.Y - margin));
}
