namespace Markwardt.ZombieSurvival;

/// <summary>Points at an objective along the edge of the screen.</summary>
public partial class GuideArrow : Control
{
    private Vector2? direction;

    private string label = string.Empty;

    public GuideArrow()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsPreset(LayoutPreset.FullRect);
    }

    /// <summary>Sets the direction from the player to the target, or null to hide.</summary>
    public void SetGuide(Vector2? toward, string text)
    {
        direction = toward;
        label = text;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (direction == null)
        {
            return;
        }

        Vector2 delta = direction.Value;
        if (Math.Abs(delta.X) < 230 && Math.Abs(delta.Y) < 120)
        {
            return;
        }

        Vector2 normal = delta.Normalized();
        Vector2 center = Size / 2f;
        float scale = Math.Min((Size.X / 2f - 34f) / Math.Max(0.01f, Math.Abs(normal.X)), (Size.Y / 2f - 40f) / Math.Max(0.01f, Math.Abs(normal.Y)));
        Vector2 at = center + (normal * scale);
        Vector2 side = new(-normal.Y, normal.X);
        Color color = label == "SHELTER" ? new Color(1f, 0.4f, 0.3f) : UiKit.Accent;
        Vector2[] points = [at + (normal * 10), at - (normal * 6) + (side * 8), at - (normal * 2), at - (normal * 6) - (side * 8)];
        DrawColoredPolygon(points, color);
        DrawPolyline([points[0], points[1], points[2], points[3], points[0]], new Color(0.1f, 0.05f, 0.05f), 1f);
        Font font = UiKit.BodyFont;
        Vector2 size = font.GetStringSize(label, HorizontalAlignment.Left, -1, 12);
        Vector2 text = at - (normal * 22) - (size / 2f) + new Vector2(0, 4);
        DrawString(font, text + new Vector2(1, 1), label, HorizontalAlignment.Left, -1, 12, new Color(0, 0, 0, 0.8f));
        DrawString(font, text, label, HorizontalAlignment.Left, -1, 12, color);
    }
}
