namespace Markwardt.ZombieSurvival;

/// <summary>The subtitles of a radio broadcast: a small dim box under the toolbar, clear of the people who walk the lower half of the screen, with the speaker in the accent color and the lines showing one by one.</summary>
public sealed partial class SubtitleBox : PanelContainer
{
    /// <summary>The top of the box in design units: under the toolbar.</summary>
    public static readonly float Top = 34f;

    private static readonly float lineWidth = 430f;

    private static readonly float fadeSeconds = 0.8f;

    private static readonly float screenMargin = 28f;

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

    /// <summary>Gets whether a broadcast is showing.</summary>
    public bool Playing => beat != null;

    /// <summary>Gets how many lines are showing.</summary>
    public int ShownLines => shown;

    /// <summary>Returns the width of a subtitle line on an interface of a width: narrower than usual where a large interface size leaves less room.</summary>
    public static float LineWidthFor(float interfaceWidth)
        => Math.Min(lineWidth, interfaceWidth - screenMargin);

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
        Position = new Vector2(MathF.Round((640f - Size.X) / 2f), Top);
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
