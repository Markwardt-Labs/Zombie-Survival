namespace Markwardt.ZombieSurvival;

/// <summary>Everything drawn for one zone: its back layers, the y sorted node that actors live in, and the gates' doors. Only the local player's zone is shown.</summary>
public sealed partial class ZoneView : Node2D
{
    private readonly GameWorld world;

    private readonly HashSet<int> searched = [];

    private readonly Dictionary<int, PeekWindow> peeks = [];

    private readonly Color baseModulate = Colors.White;

    private readonly List<RoomWindow> roomWindows = [];

    private readonly List<FireLight> fires = [];

    private SkyView? sky;

    public ZoneView(GameWorld world, ZoneInfo zone)
    {
        this.world = world;
        Zone = zone;
        TextureFilter = TextureFilterEnum.Nearest;
        Entities = new Node2D { YSortEnabled = true };
        switch (zone.Kind)
        {
            case ZoneKind.Street:
                BuildStreet();
                break;
            case ZoneKind.Yard:
                BuildYard();
                break;
            default:
                BuildRoom();
                break;
        }
    }

    public ZoneInfo Zone { get; }

    /// <summary>Gets the node whose children are drawn back to front.</summary>
    public Node2D Entities { get; }

    /// <summary>Shows or hides the room behind a door through the doorway.</summary>
    public void SetPeek(int gateId, bool show)
    {
        if (!peeks.TryGetValue(gateId, out PeekWindow? window))
        {
            return;
        }

        if (show && window.Attached == null)
        {
            ZoneView neighbor = world.EnsureView(window.NeighborZone);
            neighbor.GetParent()?.RemoveChild(neighbor);
            window.AddChild(neighbor);
            neighbor.Position = window.NeighborOffset;
            neighbor.Visible = true;
            neighbor.Modulate = new Color(0.8f, 0.78f, 0.88f);
            neighbor.SetLightsEnabled(false);
            window.Attached = neighbor;
        }
        else if (!show && window.Attached != null)
        {
            Release(window);
        }
    }

    /// <summary>Puts every room shown through a doorway back where it belongs.</summary>
    public void ReleasePeeks()
    {
        foreach (PeekWindow window in peeks.Values)
        {
            if (window.Attached != null)
            {
                Release(window);
            }
        }
    }

    /// <summary>Marks a container as searched so it no longer shows a marker.</summary>
    public void MarkSearched(int containerId)
    {
        searched.Add(containerId);
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (!Zone.IsRoom)
        {
            return;
        }

        float pulse = 0.55f + (0.45f * MathF.Sin((float)Time.GetTicksMsec() / 260f));
        foreach (ContainerInfo container in Zone.Containers)
        {
            if (searched.Contains(container.Id))
            {
                continue;
            }

            PlacedProp prop = Zone.Props[container.PropIndex];
            Vector2 at = new(prop.X, prop.FootY - prop.Def.Height - (prop.Def.Placement == PropPlacement.Wall ? prop.Def.WallHeight - 2 : 0) - 4);
            DrawRect(new Rect2(at.X - 1, at.Y - 2, 3, 3), new Color(1f, 0.85f, 0.4f, pulse));
            DrawRect(new Rect2(at.X, at.Y - 3, 1, 5), new Color(1f, 0.95f, 0.7f, pulse * 0.7f));
            DrawRect(new Rect2(at.X - 2, at.Y - 1, 5, 1), new Color(1f, 0.95f, 0.7f, pulse * 0.7f));
        }
    }

    public override void _Process(double delta)
    {
        if (Visible && Zone.IsRoom)
        {
            QueueRedraw();
        }
    }

    private void Release(PeekWindow window)
    {
        ZoneView neighbor = window.Attached!;
        window.RemoveChild(neighbor);
        world.AddChild(neighbor);
        neighbor.Position = Vector2.Zero;
        neighbor.Visible = false;
        neighbor.Modulate = neighbor.baseModulate;
        neighbor.SetLightsEnabled(true);
        window.Attached = null;
    }

    private Sprite2D AddSprite(Texture2D texture, Vector2 foot, bool flip = false, Node2D? parent = null)
    {
        Node2D holder = new() { Position = foot };
        Sprite2D sprite = new() { Texture = texture, Centered = false, Position = new Vector2(-texture.GetWidth() / 2f, -texture.GetHeight()), FlipH = flip };
        holder.AddChild(sprite);
        (parent ?? Entities).AddChild(holder);
        return sprite;
    }

    private void AddGateVisual(GateInfo gate, GateStyle style, Vector2 foot, Rect2 hole, Vector2 spriteOffset, bool flip = false, Node2D? parent = null)
    {
        GateVisual visual = new(style, world.Door(gate.DoorId), hole, spriteOffset, flip) { Position = foot };
        (parent ?? Entities).AddChild(visual);
    }

    private void AddShadowed(Texture2D texture, Vector2 foot, int footWidth, bool flip, Node2D? parent = null)
    {
        Node2D holder = new() { Position = foot };
        holder.AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(Math.Max(10, footWidth)), Position = new Vector2(0, -2), ZIndex = -1, Modulate = new Color(1, 1, 1, 0.8f) });
        holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-texture.GetWidth() / 2f, -texture.GetHeight()), FlipH = flip });
        (parent ?? Entities).AddChild(holder);
    }
}
