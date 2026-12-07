namespace Markwardt.ZombieSurvival;

/// <summary>The interface scale choices and the pure math that places scaled interface parts on the screen.</summary>
public static class UiScale
{
    /// <summary>The scales the player can pick, in percent.</summary>
    public static readonly int[] Steps = [100, 125, 150];

    /// <summary>Gets the scale to draw the interface at, as a factor such as 1.25.</summary>
    public static float Factor => Normalize(GameSettings.Current.UiScalePercent) / 100f;

    /// <summary>Returns the step closest to a percentage.</summary>
    public static int Normalize(int percent)
        => Steps.OrderBy(step => Math.Abs(step - percent)).First();

    /// <summary>Returns the point on the screen an interface part scales about: the nearest of the left, centre and right edges and of the top, middle and bottom edges to the middle of its rectangle, so the part grows away from the edge it hugs and stays on the screen.</summary>
    public static Vector2 Pivot(Rect2 rect, Vector2 screen)
    {
        Vector2 center = rect.Position + (rect.Size / 2f);
        return new Vector2(Third(center.X, screen.X), Third(center.Y, screen.Y));
    }

    /// <summary>Returns the scale a panel is drawn at: the wanted scale, lowered when the panel would not fit the screen with a margin around it.</summary>
    public static float PanelScale(Vector2 panel, Vector2 screen, float wanted, float margin)
        => panel.X <= 0f || panel.Y <= 0f ? wanted : Math.Min(wanted, Math.Min((screen.X - margin) / panel.X, (screen.Y - margin) / panel.Y));

    /// <summary>Returns how tall a scrolling area inside a panel can be so the panel, drawn at a scale, still fits the screen height; <paramref name="chrome"/> is the height of everything else in the panel.</summary>
    public static float ScrollHeight(float screenHeight, float factor, float chrome, float minimum)
        => Math.Max(minimum, ((screenHeight - 8f) / Math.Max(1f, factor)) - chrome);

    private static float Third(float value, float length)
        => value < length / 3f ? 0f : value > length * 2f / 3f ? length : length / 2f;
}
