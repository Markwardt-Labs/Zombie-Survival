namespace Markwardt.ZombieSurvival;

/// <summary>A bar made of separate segments that light up from the left, for health, stamina and skill progress.</summary>
public sealed partial class SegmentBar : Control
{
    private readonly Color color;

    private readonly int segments;

    private int lit;

    /// <summary>Creates a bar of a number of segments.</summary>
    public SegmentBar(Color color, int segments, Vector2 size, float fraction)
    {
        this.color = color;
        this.segments = Math.Max(1, segments);
        CustomMinimumSize = size;
        MouseFilter = MouseFilterEnum.Ignore;
        SetFraction(fraction);
    }

    /// <summary>Gets how many segments are lit.</summary>
    public int Lit => lit;

    /// <summary>Lights the segments for a share of the whole.</summary>
    public void SetFraction(float fraction)
    {
        int next = CharacterModel.Segments(fraction, segments);
        if (next != lit)
        {
            lit = next;
            QueueRedraw();
        }
    }

    public override void _Draw()
    {
        float gap = 1f;
        float width = (Size.X - (gap * (segments - 1))) / segments;
        for (int i = 0; i < segments; i++)
        {
            float x = Mathf.Floor(i * (width + gap));
            Rect2 cell = new(x, 0, Mathf.Max(1f, Mathf.Floor(width)), Size.Y);
            bool on = i < lit;
            DrawRect(cell, on ? color : new Color(0.045f, 0.04f, 0.038f));
            if (on)
            {
                DrawRect(new Rect2(cell.Position, new Vector2(cell.Size.X, 1f)), color.Lightened(0.35f));
                DrawRect(new Rect2(cell.Position.X, cell.End.Y - 1f, cell.Size.X, 1f), color.Darkened(0.35f));
            }
            else
            {
                DrawRect(new Rect2(cell.Position.X, cell.End.Y - 1f, cell.Size.X, 1f), new Color(0.16f, 0.13f, 0.1f));
            }
        }
    }
}
