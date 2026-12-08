namespace Markwardt.ZombieSurvival;

/// <summary>The sign over a dog: a red warning with an arrow toward the zombies it sees, or a yellow exclamation mark for something its nose found, which only its owner sees.</summary>
public sealed partial class DogMarker : Node2D
{
    private static readonly Color alertColor = new(0.95f, 0.25f, 0.2f);

    private static readonly Color sniffColor = new(1f, 0.85f, 0.25f);

    private static readonly Color ink = new(0.1f, 0.06f, 0.06f, 0.9f);

    private float time;

    public DogMarker()
    {
        Position = new Vector2(0f, -38f);
        ZAsRelative = false;
        ZIndex = 2900;
        LightMask = 2;
        Name = "DogMarker";
        Visible = false;
    }

    /// <summary>Gets the direction of the zombies the dog warns about: minus one for left, one for right, zero for none.</summary>
    public int Alert { get; private set; }

    /// <summary>Gets whether the exclamation mark of the nose shows.</summary>
    public bool Sniff { get; private set; }

    /// <summary>Gets the command whose small mark shows while the dog has nothing to warn about: a pin for stay, a shield for guard and an arrow for fetch.</summary>
    public DogCommand Command { get; private set; }

    /// <summary>Sets what the marker shows.</summary>
    public void Set(int alert, bool sniff, DogCommand command = DogCommand.Follow)
    {
        if (alert == Alert && sniff == Sniff && command == Command)
        {
            return;
        }

        Alert = alert;
        Sniff = sniff;
        Command = command;
        Visible = alert != 0 || sniff || command != DogCommand.Follow;
        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        time += (float)delta;
        if (Visible)
        {
            Position = new Vector2(0f, -38f + MathF.Round(MathF.Sin(time * 7f) * 1.5f));
        }
    }

    public override void _Draw()
    {
        if (Alert != 0)
        {
            Bang(new Vector2(0f, 0f), alertColor);
            float dir = Alert;
            Vector2 tip = new(dir * 22f, 8f);
            Vector2[] arrow = [tip, tip + new Vector2(-dir * 8f, -5f), tip + new Vector2(-dir * 8f, 5f)];
            DrawColoredPolygon(arrow.Select(v => v + new Vector2(0f, 1f)).ToArray(), ink);
            DrawColoredPolygon(arrow, alertColor);
            DrawRect(new Rect2(tip.X - (dir * 14f) - (dir > 0 ? 0f : 4f), tip.Y - 1f, 4f, 2f), alertColor);
        }
        else if (Sniff)
        {
            Bang(Vector2.Zero, sniffColor);
        }
        else if (Command != DogCommand.Follow)
        {
            CommandMark();
        }
    }

    // A 7 pixel glyph on a dark plate, kept small and dim so a dog that waits does not shout.
    private void CommandMark()
    {
        (string[] rows, Color color) = Command switch
        {
            DogCommand.Stay => (new[] { "#######", ".#####.", "..###..", "...#..." }, new Color(0.7f, 0.82f, 0.95f)),
            DogCommand.Guard => (new[] { "#######", "#######", "#######", ".#####.", "..###..", "...#..." }, new Color(0.95f, 0.75f, 0.3f)),
            _ => (new[] { "...#...", "....#..", "#######", "....#..", "...#..." }, new Color(0.55f, 0.85f, 0.5f)),
        };
        DrawRect(new Rect2(-5f, -5f, 10f, rows.Length + 3f), ink);
        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < 7; x++)
            {
                if (rows[y][x] == '#')
                {
                    DrawRect(new Rect2(-3f + x, -3f + y, 1f, 1f), color);
                }
            }
        }
    }

    private void Bang(Vector2 at, Color color)
    {
        DrawRect(new Rect2(at.X - 3f, at.Y - 8f, 6f, 15f), ink);
        DrawRect(new Rect2(at.X - 2f, at.Y - 7f, 4f, 9f), color);
        DrawRect(new Rect2(at.X - 2f, at.Y + 4f, 4f, 2f), color);
        DrawRect(new Rect2(at.X - 1f, at.Y - 6f, 1f, 6f), color.Lightened(0.45f));
    }
}
