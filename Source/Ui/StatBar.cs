namespace Markwardt.ZombieSurvival;

/// <summary>A flat bar that shows a value out of a maximum.</summary>
public sealed partial class StatBar : Control
{
    private readonly Color fill;

    private readonly Color back = new(0.05f, 0.04f, 0.05f, 0.85f);

    private float fraction = 1f;

    public StatBar(Color fill, Vector2 size)
    {
        this.fill = fill;
        CustomMinimumSize = size;
        Size = size;
        MouseFilter = MouseFilterEnum.Ignore;
    }

    /// <summary>Sets how full the bar is, from 0 to 1.</summary>
    public void SetFraction(float value)
    {
        value = Math.Clamp(value, 0f, 1f);
        if (Math.Abs(value - fraction) > 0.001f)
        {
            fraction = value;
            QueueRedraw();
        }
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(Vector2.Zero, Size), new Color(0.3f, 0.2f, 0.12f));
        DrawRect(new Rect2(1, 1, Size.X - 2, Size.Y - 2), back);
        float width = (Size.X - 2) * fraction;
        DrawRect(new Rect2(1, 1, width, Size.Y - 2), fill);
        DrawRect(new Rect2(1, 1, width, 2), fill.Lightened(0.3f));
    }
}
