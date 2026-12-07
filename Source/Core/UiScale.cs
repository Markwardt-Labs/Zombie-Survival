namespace Markwardt.ZombieSurvival;

/// <summary>The interface scale choices and the pure math that fits panels into the interface.</summary>
public static class UiScale
{
    /// <summary>The scales the player can pick, in percent.</summary>
    public static readonly int[] Steps = [100, 125, 150];

    /// <summary>Gets the interface size setting as a factor such as 1.25; <see cref="UiMetrics"/> turns it into window pixels.</summary>
    public static float Factor => Normalize(GameSettings.Current.UiScalePercent) / 100f;

    /// <summary>Returns the step closest to a percentage.</summary>
    public static int Normalize(int percent)
        => Steps.OrderBy(step => Math.Abs(step - percent)).First();

    /// <summary>Returns the scale a panel is drawn at: the wanted scale, lowered when the panel would not fit the interface with a margin around it.</summary>
    public static float PanelScale(Vector2 panel, Vector2 screen, float wanted, float margin)
        => panel.X <= 0f || panel.Y <= 0f ? wanted : Math.Min(wanted, Math.Min((screen.X - margin) / panel.X, (screen.Y - margin) / panel.Y));

    /// <summary>Returns how tall a scrolling area inside a panel can be so the panel still fits the interface height; <paramref name="chrome"/> is the height of everything else in the panel.</summary>
    public static float ScrollHeight(float interfaceHeight, float chrome, float minimum)
        => Math.Max(minimum, interfaceHeight - 8f - chrome);
}
