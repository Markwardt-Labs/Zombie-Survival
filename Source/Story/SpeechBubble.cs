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

    private Vector2 offset;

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
        AddToGroup(GroupName);
    }

    /// <summary>The group every bubble is in, so a new bubble can keep clear of the older ones.</summary>
    public static readonly string GroupName = "speech_bubbles";

    /// <summary>Gets the seconds the bubble has been up.</summary>
    public float Age => age;

    /// <summary>Gets whether the bubble has run its course and should be removed.</summary>
    public bool Done => age >= BarkPlan.BubbleSeconds;

    public override void _Process(double delta)
    {
        age += (float)delta;
        Follow();
        Avoid();
        float alpha = Math.Min(Math.Min(1f, age / fadeSeconds), Math.Clamp((BarkPlan.BubbleSeconds - age) / fadeSeconds, 0f, 1f));
        // The ambient tint of the scene is undone, so words stay readable at night as the name plates and the action marker do.
        Color ambient = GetTree()?.GetFirstNodeInGroup(LightRig.GroupName) is LightRig rig ? rig.Ambient : Colors.White;
        Modulate = ActionMarkerLayout.Counter(ambient) with { A = alpha };
        if (Done)
        {
            QueueFree();
        }
    }

    // A speaker with a post can be drawn away from it, and their words go with them.
    private void Follow()
    {
        Vector2 next = GetParent() is IPostedFigure figure ? figure.FigureOffset : Vector2.Zero;
        if (next != offset)
        {
            offset = next;
            Position = offset + new Vector2(0, -height - lift);
        }
    }

    public override void _Draw()
    {
        Vector2 size = textSize + new Vector2(8, 6);
        Rect2 rect = new(new Vector2((-size.X / 2f) + shift, -size.Y), size);
        DrawStyleBox(box, rect);
        if (Math.Abs(shift) > size.X / 2f)
        {
            // The speaker is past the side of the view: the tail points the way the voice comes from.
            float side = shift < 0f ? 1f : -1f;
            float edge = side > 0f ? rect.End.X : rect.Position.X;
            float middle = rect.GetCenter().Y;
            DrawColoredPolygon([new Vector2(edge, middle - 3f), new Vector2(edge, middle + 3f), new Vector2(edge + (side * 5f), middle)], new Color(0.05f, 0.045f, 0.06f, 0.82f));
        }
        else if (lift <= 0f)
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

    // Keeps the bubble above the action marker, name plates and any older bubble it would cover, and inside the view; the pose is a function of the unshifted spot, so it cannot flicker.
    private void Avoid()
    {
        float nextShift = 0f;
        Rect2 spot = Footprint;
        List<Rect2> obstacles = [];
        if (GetTree()?.GetFirstNodeInGroup(ActionMarker.GroupName) is ActionMarker { Visible: true } marker)
        {
            obstacles.Add(marker.Bounds);
        }

        foreach (Node node in GetTree()?.GetNodesInGroup(GroupName) ?? [])
        {
            if (node is SpeechBubble other && other != this && other.IsVisibleInTree() && (other.Age > age || (other.Age == age && other.GetInstanceId() < GetInstanceId())))
            {
                obstacles.Add(other.Bounds);
            }
        }

        foreach (Node node in GetTree()?.GetNodesInGroup(NameTagRules.GroupName) ?? [])
        {
            if (node is Sprite2D { Texture: { } texture } tag && tag.IsVisibleInTree())
            {
                obstacles.Add(new Rect2(tag.GlobalPosition - (texture.GetSize() / 2f), texture.GetSize()));
            }
        }

        float nextLift = OverheadStack.Stack(spot, obstacles);
        if (GetViewport()?.GetCamera2D() is { } camera)
        {
            Rect2 view = ActionMarkerLayout.ViewOf(camera.GetScreenCenterPosition(), CameraRules.ViewSize, camera.Zoom);
            Visible = OverheadStack.Heard(GlobalPosition.X, view);
            nextShift = OverheadStack.Shift(GlobalPosition.X, spot.Size.X, view);
            // A tall pile of talk stops under the toolbar instead of climbing behind it.
            nextLift = Math.Min(nextLift, Math.Max(0f, spot.Position.Y - (view.Position.Y + ActionMarkerLayout.TopMargin)));
        }

        if (nextLift != lift || nextShift != shift)
        {
            lift = nextLift;
            shift = nextShift;
            Position = offset + new Vector2(0, -height - lift);
            QueueRedraw();
        }
    }
}
