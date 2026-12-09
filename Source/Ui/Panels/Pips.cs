namespace Markwardt.ZombieSurvival;

/// <summary>A row of small squares, some filled: the uses left of a day or the trust of a person.</summary>
public sealed partial class Pips : Control
{
    private static readonly float cell = 7f;

    private readonly int total;

    private readonly int filled;

    private readonly Color color;

    /// <summary>Creates a row of <paramref name="total"/> pips of which the first <paramref name="filled"/> are lit.</summary>
    public Pips(int total, int filled, Color color)
    {
        this.total = Math.Max(0, total);
        this.filled = Math.Clamp(filled, 0, this.total);
        this.color = color;
        MouseFilter = MouseFilterEnum.Ignore;
        CustomMinimumSize = new Vector2((this.total * cell) + Math.Max(0, this.total - 1) * 2f, cell);
    }

    /// <summary>Gets how many pips are lit.</summary>
    public int Filled => filled;

    public override void _Draw()
    {
        for (int i = 0; i < total; i++)
        {
            Rect2 area = new(i * (cell + 2f), 0f, cell, cell);
            DrawRect(area, MenuTheme.Ink);
            DrawRect(area, color.Darkened(0.45f), false, 1f);
            if (i < filled)
            {
                DrawRect(area.Grow(-1.5f), color);
            }
        }
    }
}
