namespace Markwardt.ZombieSurvival;

/// <summary>A small speech bubble above a figure: dim rounded box, 9 pixel text, gone after a few seconds.</summary>
public sealed partial class SpeechBubble : Node2D
{
    private static readonly int fontSize = 9;

    private static readonly float wrapWidth = 120f;

    private static readonly float fadeSeconds = 0.35f;

    private readonly string text;

    private readonly StyleBoxFlat box = UiKit.Box(new Color(0.05f, 0.045f, 0.06f, 0.82f), new Color(0.5f, 0.34f, 0.2f, 0.75f), 1, 3, 4);

    private readonly Vector2 textSize;

    private readonly float height;

    private float age;

    private float lift;

    private float shift;

    public SpeechBubble(string text, float height)
    {
        this.text = text;
        this.height = height;
        textSize = UiKit.BodyFont.GetMultilineStringSize(text, HorizontalAlignment.Left, wrapWidth, fontSize);
        Position = new Vector2(0, -height);
        ZAsRelative = false;
        LightMask = 2;
        ZIndex = 3000;
        Name = "Bubble";
    }

    /// <summary>Gets the seconds the bubble has been up.</summary>
    public float Age => age;

    /// <summary>Gets whether the bubble has run its course and should be removed.</summary>
    public bool Done => age >= BarkPlan.BubbleSeconds;

    public override void _Process(double delta)
    {
        age += (float)delta;
        Avoid();
        float alpha = Math.Min(Math.Min(1f, age / fadeSeconds), Math.Clamp((BarkPlan.BubbleSeconds - age) / fadeSeconds, 0f, 1f));
        Modulate = new Color(1, 1, 1, alpha);
        if (Done)
        {
            QueueFree();
        }
    }

    public override void _Draw()
    {
        Vector2 size = textSize + new Vector2(8, 6);
        Rect2 rect = new(new Vector2((-size.X / 2f) + shift, -size.Y), size);
        DrawStyleBox(box, rect);
        if (lift <= 0f)
        {
            Vector2 tip = new(0, 5);
            DrawColoredPolygon([new Vector2(-3, 0), new Vector2(3, 0), tip], new Color(0.05f, 0.045f, 0.06f, 0.82f));
        }

        DrawMultilineString(UiKit.BodyFont, new Vector2(rect.Position.X + 4, rect.Position.Y + 3 + UiKit.BodyFont.GetAscent(fontSize)), text, HorizontalAlignment.Left, wrapWidth, fontSize, -1, UiKit.Text);
    }

    /// <summary>Gets the area the bubble covers now, in global coordinates, tail included.</summary>
    public Rect2 Bounds
    {
        get
        {
            Vector2 size = textSize + new Vector2(8, 6);
            return new Rect2(GlobalPosition + new Vector2((-size.X / 2f) + shift, -size.Y), size + new Vector2(0, lift > 0f ? 0f : 5f));
        }
    }

    private Rect2 Footprint
    {
        get
        {
            Vector2 size = textSize + new Vector2(8, 6);
            return new Rect2(GlobalPosition + new Vector2(-size.X / 2f, -size.Y + lift), size + new Vector2(0, 5));
        }
    }

    // Keeps the bubble above the action marker of the same figure and inside the view; the pose is a function of the unshifted spot, so it cannot flicker.
    private void Avoid()
    {
        float nextLift = 0f;
        float nextShift = 0f;
        Rect2 spot = Footprint;
        if (GetTree()?.GetFirstNodeInGroup(ActionMarker.GroupName) is ActionMarker { Visible: true } marker)
        {
            nextLift = OverheadStack.Lift(spot, marker.Bounds);
        }

        if (GetViewport()?.GetCamera2D() is { } camera)
        {
            nextShift = OverheadStack.Shift(GlobalPosition.X, spot.Size.X, ActionMarkerLayout.ViewOf(camera.GetScreenCenterPosition(), CameraRules.ViewSize, camera.Zoom));
        }

        if (nextLift != lift || nextShift != shift)
        {
            lift = nextLift;
            shift = nextShift;
            Position = new Vector2(0, -height - lift);
            QueueRedraw();
        }
    }
}
