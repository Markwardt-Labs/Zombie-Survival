namespace Markwardt.ZombieSurvival;

/// <summary>The marks on a wall readout of the base, drawn over its painted board: chalk tallies of days and kills on the slate, or papers held by pins on the cork board. It redraws only when the numbers change.</summary>
public sealed partial class BaseChalkNode(BaseProp prop, int seed) : Node2D
{
    private static readonly Color dayChalk = new(0.93f, 0.93f, 0.86f, 0.92f);

    private static readonly Color killChalk = new(0.88f, 0.7f, 0.5f, 0.92f);

    private static readonly Color[] papers = [new(0.9f, 0.86f, 0.7f), new(0.82f, 0.84f, 0.88f), new(0.92f, 0.9f, 0.82f), new(0.86f, 0.8f, 0.66f)];

    private int days = -1;

    private int kills = -1;

    private int pins = -1;

    /// <summary>Sets the numbers to show and redraws when any changed.</summary>
    public void Show(int dayMarks, int killMarks, int pinned)
    {
        if (dayMarks == days && killMarks == kills && pinned == pins)
        {
            return;
        }

        days = dayMarks;
        kills = killMarks;
        pins = pinned;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (prop == BaseProp.TallyWall)
        {
            DrawTally(BaseTally.Strokes(Math.Max(0, days), 4, 4), dayChalk);
            DrawTally(BaseTally.Strokes(Math.Max(0, kills), 4, 23), killChalk);
            return;
        }

        for (int i = 0; i < Math.Max(0, pins); i++)
        {
            (int x, int y, int tilt) = BaseTally.PinSlot(i, seed);
            Color paper = papers[(i + seed) % papers.Length];
            DrawRect(new Rect2(x, y + tilt, 7, 7 - tilt), paper);
            DrawRect(new Rect2(x, y + tilt, 7, 1), paper.Lightened(0.15f));
            DrawRect(new Rect2(x + 1, y + 3, 4 - (tilt % 2), 1), paper.Darkened(0.35f));
            DrawRect(new Rect2(x + 1, y + 5, 3, 1), paper.Darkened(0.35f));
            DrawRect(new Rect2(x + 3, y + tilt, 1, 1), i % 3 == 0 ? new Color(0.25f, 0.45f, 0.8f) : new Color(0.8f, 0.18f, 0.15f));
        }
    }

    private void DrawTally(IReadOnlyList<TallyStroke> strokes, Color color)
    {
        foreach (TallyStroke stroke in strokes)
        {
            if (stroke.X0 == stroke.X1)
            {
                DrawRect(new Rect2(stroke.X0, stroke.Y0, 1, (stroke.Y1 - stroke.Y0) + 1), color);
            }
            else
            {
                DrawLine(new Vector2(stroke.X0, stroke.Y0 + 0.5f), new Vector2(stroke.X1, stroke.Y1 + 0.5f), color, 1f);
            }
        }
    }
}
