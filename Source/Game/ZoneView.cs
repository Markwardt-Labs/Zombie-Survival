namespace Markwardt.ZombieSurvival;

/// <summary>Everything drawn for one zone: its back layers, the y sorted node that actors live in, and the gates' doors. Only the local player's zone is shown.</summary>
public sealed partial class ZoneView : Node2D
{
    private readonly GameWorld world;

    private readonly Dictionary<int, Node2D> propHolders = [];

    private readonly List<RoomWindow> roomWindows = [];

    private readonly List<FireLight> fires = [];

    private SkyView? sky;

    private SkylineView? skyline;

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
            case ZoneKind.Tunnel:
                BuildTunnel();
                break;
            case ZoneKind.Roof:
                BuildRoof();
                break;
            default:
                BuildRoom();
                break;
        }

        RefreshBaseMarkers();
        RefreshBaseDressing();
        RefreshManorHome();
        RefreshRouteMarks();
        RefreshCampaignLook();
        RememberBuilt();
    }

    public ZoneInfo Zone { get; }

    /// <summary>Gets the node whose children are drawn back to front.</summary>
    public Node2D Entities { get; }

    private Sprite2D AddSprite(Texture2D texture, Vector2 foot, bool flip = false, Node2D? parent = null)
    {
        Node2D holder = new() { Position = foot };
        Sprite2D sprite = new() { Texture = texture, Centered = false, Position = new Vector2(-(texture.GetWidth() / 2), -texture.GetHeight()), FlipH = flip };
        holder.AddChild(sprite);
        (parent ?? Entities).AddChild(holder);
        return sprite;
    }

    // A flat thing casts no shadow and never hides feet, however the depth sort would place it.
    private Sprite2D AddDecal(Texture2D texture, Vector2 foot, bool flip, Node2D? parent = null)
    {
        Sprite2D sprite = AddSprite(texture, foot, flip, parent);
        sprite.GetParent<Node2D>().ZIndex = -1;
        return sprite;
    }

    private GateVisual AddGateVisual(GateInfo gate, GateStyle style, Vector2 foot, Rect2 hole, Vector2 spriteOffset, bool flip = false, Node2D? parent = null)
    {
        GateVisual visual = new(style, world.Door(gate.DoorId), hole, spriteOffset, flip) { Position = foot };
        (parent ?? Entities).AddChild(visual);
        return visual;
    }

    private Sprite2D AddShadowed(Texture2D texture, Vector2 foot, int footWidth, bool flip, Node2D? parent = null)
    {
        Node2D holder = new() { Position = foot };
        holder.AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(Math.Max(10, footWidth)), Position = new Vector2(0, -2), ZIndex = -1, Modulate = new Color(1, 1, 1, 0.8f) });
        Sprite2D sprite = new() { Texture = texture, Centered = false, Position = new Vector2(-(texture.GetWidth() / 2), -texture.GetHeight()), FlipH = flip };
        holder.AddChild(sprite);
        (parent ?? Entities).AddChild(holder);
        return sprite;
    }
}
