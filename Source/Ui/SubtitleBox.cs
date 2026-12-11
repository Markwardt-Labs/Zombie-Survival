namespace Markwardt.ZombieSurvival;

/// <summary>The subtitles of a radio broadcast: a small dim box under the toolbar, clear of the people who walk the lower half of the screen, with the speaker in the accent color and the lines showing one by one.</summary>
public sealed partial class SubtitleBox : PanelContainer
{
    /// <summary>The top of the box in design units: under the toolbar.</summary>
    public static readonly float Top = 34f;

    private static readonly float lineWidth = 430f;

    private static readonly float fadeSeconds = 0.8f;

    private static readonly float edgeGap = 8f;

    // The box's own padding and border around a line.
    private static readonly float frame = 14f;

    // The party rows and the compass stand in this much of the right edge.
    private static readonly float rightColumn = 84f;

    private static readonly float noteGap = 4f;

    private readonly Label speaker = UiKit.Label(string.Empty, 11, UiKit.Accent, true);

    private readonly VBoxContainer lines = new() { MouseFilter = MouseFilterEnum.Ignore };

    private StoryBeat? beat;

    private float time;

    private int shown;

    public SubtitleBox()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;
        AddThemeStyleboxOverride("panel", UiKit.Box(new Color(0.04f, 0.035f, 0.05f, 0.8f), new Color(0.38f, 0.27f, 0.18f, 0.85f), 1, 6, 3));
        VBoxContainer box = new() { MouseFilter = MouseFilterEnum.Ignore };
        box.AddThemeConstantOverride("separation", 2);
        box.AddChild(speaker);
        lines.AddThemeConstantOverride("separation", 1);
        box.AddChild(lines);
        AddChild(box);
    }

    /// <summary>Gets or sets where the corner note is drawn, in the HUD's global units, or an empty rectangle when none shows.</summary>
    public Rect2 Note { get; set; }

    /// <summary>Gets whether a broadcast is showing.</summary>
    public bool Playing => beat != null;

    /// <summary>Gets how many lines are showing.</summary>
    public int ShownLines => shown;

    /// <summary>Returns the width of a subtitle line on an interface of a width: narrower than usual where a large interface size leaves less room beside the right column.</summary>
    public static float LineWidthFor(float interfaceWidth)
        => Math.Min(lineWidth, interfaceWidth - rightColumn - (edgeGap * 2f) - frame);

    /// <summary>Returns the left of a box of a width in design units: centered, or moved left far enough to clear the party and the compass.</summary>
    public static float LeftFor(float boxWidth, float interfaceWidth)
    {
        float center = 320f;
        float beside = center + (interfaceWidth / 2f) - rightColumn - boxWidth;
        float edge = center - (interfaceWidth / 2f) + edgeGap;
        return MathF.Round(Math.Max(edge, Math.Min(center - (boxWidth / 2f), beside)));
    }

    /// <summary>Returns the top of a box that wants to sit at a place: under the corner note when the two would cross, so neither garbles the other.</summary>
    public static float TopFor(Rect2 box, Rect2 note)
        => note.HasArea() && box.Intersects(note) ? note.End.Y + noteGap : box.Position.Y;

    /// <summary>Starts showing a broadcast, replacing the one that was showing.</summary>
    public void Play(StoryBeat next)
    {
        foreach (Node child in lines.GetChildren())
        {
            lines.RemoveChild(child);
            child.QueueFree();
        }

        beat = next;
        time = 0f;
        shown = 0;
        speaker.Text = next.Speaker;
        Modulate = Colors.White;
        Visible = true;
        Size = Vector2.Zero;
    }

    /// <summary>Jumps to a moment of the broadcast, for automated runs.</summary>
    public void Seek(float seconds)
    {
        time = seconds;
        _Process(0.0);
    }

    public override void _Process(double delta)
    {
        if (beat == null)
        {
            return;
        }

        time += (float)delta;
        while (shown < beat.Lines.Count && time >= StoryPlan.LineStart(beat, shown))
        {
            AddLine(beat.Lines[shown], shown == 0);
            shown++;
        }

        float total = StoryPlan.TotalSeconds(beat);
        if (time >= total)
        {
            beat = null;
            Visible = false;
            return;
        }

        Modulate = new Color(1, 1, 1, Math.Clamp((total - time) / fadeSeconds, 0f, 1f));
        Size = GetCombinedMinimumSize();
        Vector2 at = new(LeftFor(Size.X, InterfaceLayer.LogicalOf(GetWindow()).X), Top);
        if (Note.HasArea() && GetParent() is Control dock)
        {
            at.Y = TopFor(new Rect2(at, Size), dock.GetGlobalTransform().AffineInverse() * Note);
        }

        Position = at;
    }

    private void AddLine(string text, bool first)
    {
        foreach (Node child in lines.GetChildren())
        {
            ((Control)child).Modulate = new Color(0.75f, 0.75f, 0.75f, 1f);
        }

        Label label = UiKit.Label(text, 11, UiKit.Text);
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.CustomMinimumSize = new Vector2(LineWidthFor(InterfaceLayer.LogicalOf(GetWindow()).X), 0);
        label.Modulate = new Color(1, 1, 1, 0);
        lines.AddChild(label);
        Tween tween = label.CreateTween();
        tween.TweenProperty(label, "modulate:a", 1f, first ? 0.2 : 0.4);
    }
}
