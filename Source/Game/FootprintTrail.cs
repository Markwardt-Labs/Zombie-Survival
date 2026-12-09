namespace Markwardt.ZombieSurvival;

/// <summary>The footprints of the local player in one zone: small flat prints on the floor under the figures, at most <see cref="FootprintRules.MaxPrints"/>, each fading by its surface. A child of the zone view, so it goes with it.</summary>
public sealed partial class FootprintTrail : Node2D
{
    private readonly List<Print> prints = [];

    public FootprintTrail()
        => ZIndex = -2;

    /// <summary>Gets how many prints lie on the floor now.</summary>
    public int Count => prints.Count;

    /// <summary>Gets the surface of the newest print, or none.</summary>
    public PrintSurface Newest => prints.Count == 0 ? PrintSurface.None : prints[^1].Surface;

    /// <summary>Lays a print at a floor point; the foot alternates by <paramref name="left"/> and the print points where the figure walks.</summary>
    public void Add(Vector2 foot, bool left, bool facingRight, PrintSurface surface, int bloodLeft)
    {
        if (surface == PrintSurface.None)
        {
            return;
        }

        Vector2 at = foot + new Vector2(0f, left ? -2f : 2f);
        prints.Add(new Print(at.Round(), facingRight, surface, bloodLeft, 0f));
        while (prints.Count > FootprintRules.MaxPrints)
        {
            prints.RemoveAt(0);
        }

        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        if (prints.Count == 0)
        {
            return;
        }

        float dt = (float)delta;
        for (int i = prints.Count - 1; i >= 0; i--)
        {
            Print print = prints[i] with { Age = prints[i].Age + dt };
            if (FootprintRules.Alpha(print.Surface, print.Age, print.BloodLeft) <= 0f)
            {
                prints.RemoveAt(i);
            }
            else
            {
                prints[i] = print;
            }
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        foreach (Print print in prints)
        {
            Color color = FootprintRules.ColorOf(print.Surface) with { A = FootprintRules.Alpha(print.Surface, print.Age, print.BloodLeft) };
            float dir = print.FacingRight ? 1f : -1f;
            DrawRect(new Rect2(print.Position.X - (dir > 0f ? 1f : 3f), print.Position.Y, 4f, 2f), color);
            DrawRect(new Rect2(print.Position.X + (dir * 2f) - 1f, print.Position.Y - 1f, 2f, 1f), color);
        }
    }

    private readonly record struct Print(Vector2 Position, bool FacingRight, PrintSurface Surface, int BloodLeft, float Age);
}
