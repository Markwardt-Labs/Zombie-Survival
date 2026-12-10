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
        prints.Add(new Print(at.Round(), facingRight, surface, bloodLeft, 0f, false));
        while (prints.Count > FootprintRules.MaxPrints)
        {
            prints.RemoveAt(0);
        }

        QueueRedraw();
    }

    /// <summary>Lays one length of a car's twin tracks at a floor point: two parallel dashes along the way the car drives, in the surface it rolled over.</summary>
    public void AddTire(Vector2 at, bool facingRight, PrintSurface surface)
    {
        if (surface == PrintSurface.None)
        {
            return;
        }

        foreach (float side in new[] { -4f, 3f })
        {
            prints.Add(new Print((at + new Vector2(0f, side)).Round(), facingRight, surface, 0, 0f, true));
        }

        while (prints.Count > FootprintRules.MaxPrints)
        {
            prints.RemoveAt(0);
        }

        QueueRedraw();
    }

    /// <summary>Returns the prints as a save keeps them, oldest first.</summary>
    public IEnumerable<PrintSave> ToSave(int zone)
        => prints.Select(p => new PrintSave { Zone = zone, X = p.Position.X, Y = p.Position.Y, Right = p.FacingRight, Surface = (int)p.Surface, Blood = p.BloodLeft, Age = p.Age, Tire = p.Tire });

    /// <summary>Lays a print of a save as it was, unless it has faded away.</summary>
    public void Restore(PrintSave save)
    {
        PrintSurface surface = (PrintSurface)(byte)save.Surface;
        if (FootprintRules.Alpha(surface, save.Age, save.Blood) <= 0f)
        {
            return;
        }

        prints.Add(new Print(new Vector2(save.X, save.Y), save.Right, surface, save.Blood, save.Age, save.Tire));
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
            float alpha = FootprintRules.Alpha(print.Surface, print.Age, print.BloodLeft);
            Color color = FootprintRules.ColorOf(print.Surface) with { A = alpha };
            Color rim = FootprintRules.RimOf(print.Surface) with { A = FootprintRules.RimOf(print.Surface).A * alpha };
            float dir = print.FacingRight ? 1f : -1f;
            float x = print.Position.X;
            float y = print.Position.Y;
            if (print.Tire)
            {
                // A tyre track is a long thin dash with a darker core, not a boot.
                if (rim.A > 0f)
                {
                    DrawRect(new Rect2(x - 5f, y - 1f, 11f, 3f), rim with { A = rim.A * 0.5f });
                }

                DrawRect(new Rect2(x - 5f, y, 10f, 1f), color);
                continue;
            }

            Rect2 sole = new(dir > 0f ? x : x - 4f, y - 1f, 4f, 3f);
            Rect2 heel = new(dir > 0f ? x - 3f : x, y - 0.5f, 3f, 2f);
            if (print.Surface == PrintSurface.Snow)
            {
                // Pressed snow: a soft dent with a pale lip, the corners left out so it reads as a boot and not a block.
                DrawRect(new Rect2(sole.Position.X - 1f, y - 1f, 6f, 3f), rim with { A = rim.A * 0.6f });
                DrawRect(new Rect2(sole.Position.X, y - 2f, 4f, 5f), rim with { A = rim.A * 0.6f });
                DrawRect(new Rect2(heel.Position.X - 1f, y - 1f, 5f, 3f), rim with { A = rim.A * 0.5f });
                DrawRect(new Rect2(sole.Position.X, y, 4f, 1f), color);
                DrawRect(new Rect2(sole.Position.X + 1f, y - 1f, 2f, 3f), color);
                DrawRect(new Rect2(heel.Position.X, y, 3f, 1f), color with { A = alpha * 0.8f });
                continue;
            }

            if (rim.A > 0f)
            {
                DrawRect(sole.Grow(1f), rim);
                DrawRect(heel.Grow(1f), rim);
            }

            DrawRect(sole, color);
            DrawRect(heel, color);
        }
    }

    private readonly record struct Print(Vector2 Position, bool FacingRight, PrintSurface Surface, int BloodLeft, float Age, bool Tire);
}
