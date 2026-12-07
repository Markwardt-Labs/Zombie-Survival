namespace Markwardt.ZombieSurvival;

/// <summary>Draws the inside of one building: walls, floor, furniture and the exit door.</summary>
public partial class InteriorView : Node2D
{
    private readonly InteriorLayout layout;

    private readonly BuildingInfo building;

    private readonly Dictionary<int, Sprite2D> containerSprites = [];

    private readonly HashSet<int> searched = [];

    private readonly List<Vector2> markers = [];

    public InteriorView(BuildingInfo building, InteriorLayout layout)
    {
        this.building = building;
        this.layout = layout;
        TextureFilter = TextureFilterEnum.Nearest;
        Entities = new Node2D { YSortEnabled = true };
        AddChild(new FloorLayer(layout));
        AddChild(Entities);
        Build();
        Modulate = new Color(0.82f, 0.8f, 0.9f);
    }

    /// <summary>Gets the node whose children are drawn back to front.</summary>
    public Node2D Entities { get; }

    /// <summary>Marks a container as searched so it no longer shows a marker.</summary>
    public void MarkSearched(int containerId)
    {
        searched.Add(containerId);
        QueueRedraw();
    }

    public override void _Draw()
    {
        float pulse = 0.55f + (0.45f * MathF.Sin((float)Time.GetTicksMsec() / 260f));
        foreach (ContainerInfo container in layout.Containers)
        {
            if (searched.Contains(container.Id))
            {
                continue;
            }

            PlacedProp prop = layout.Props[container.PropIndex];
            Vector2 at = new(prop.X, prop.FootY - prop.Def.Height - (prop.Def.Placement == PropPlacement.Wall ? prop.Def.WallHeight - 2 : 0) - 4);
            DrawRect(new Rect2(at.X - 1, at.Y - 2, 3, 3), new Color(1f, 0.85f, 0.4f, pulse));
            DrawRect(new Rect2(at.X, at.Y - 3, 1, 5), new Color(1f, 0.95f, 0.7f, pulse * 0.7f));
            DrawRect(new Rect2(at.X - 2, at.Y - 1, 5, 1), new Color(1f, 0.95f, 0.7f, pulse * 0.7f));
        }
    }

    public override void _Process(double delta)
        => QueueRedraw();

    private void Build()
    {
        Node2D doorNode = new() { Position = new Vector2(layout.DoorX, InteriorLayout.FloorTop + 2) };
        doorNode.AddChild(new Sprite2D { Texture = ArtLibrary.Door(building.Seed, false), Centered = false, Position = new Vector2(-18, -56) });
        Entities.AddChild(doorNode);
        foreach (PlacedProp prop in layout.Props)
        {
            Texture2D texture = ArtLibrary.Prop(prop.Def, prop.Seed);
            Sprite2D sprite = new() { Texture = texture, Centered = false, FlipH = prop.Flip && prop.Def.Placement != PropPlacement.Wall };
            Node2D holder = new();
            switch (prop.Def.Placement)
            {
                case PropPlacement.Wall:
                    holder.Position = new Vector2(prop.X, InteriorLayout.FloorTop - 1);
                    sprite.Position = new Vector2(-texture.GetWidth() / 2f, -texture.GetHeight() - (prop.Def.WallHeight - 1));
                    break;
                case PropPlacement.Flat:
                    holder.Position = new Vector2(prop.X, prop.FootY);
                    holder.ZIndex = -1;
                    sprite.Position = new Vector2(-texture.GetWidth() / 2f, -texture.GetHeight() / 2f);
                    break;
                default:
                    holder.Position = new Vector2(prop.X, prop.FootY);
                    sprite.Position = new Vector2(-texture.GetWidth() / 2f, -texture.GetHeight());
                    Sprite2D shadow = new() { Texture = ArtLibrary.Shadow(Math.Max(10, (int)(texture.GetWidth() * 0.9f))), ZIndex = -1 };
                    shadow.Position = new Vector2(0, -2);
                    holder.AddChild(shadow);
                    break;
            }

            holder.AddChild(sprite);
            Entities.AddChild(holder);
        }

        for (int i = 0; i < layout.Partitions.Count; i++)
        {
            PartitionInfo partition = layout.Partitions[i];
            AddPartition(partition.X, partition.GapStart, partition.Seed(i));
            AddPartition(partition.X, InteriorLayout.FloorDepth - partition.GapEnd, partition.Seed(i), true);
        }
    }

    private void AddPartition(float x, float length, int seed, bool lower = false)
    {
        int len = Math.Max(4, (int)length);
        Texture2D texture = ArtLibrary.Partition(len, seed);
        float footY = lower ? InteriorLayout.FloorTop + InteriorLayout.FloorDepth : InteriorLayout.FloorTop + length;
        Node2D holder = new() { Position = new Vector2(x, footY) };
        holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-4, -texture.GetHeight()) });
        Entities.AddChild(holder);
    }

    private sealed partial class FloorLayer : Node2D
    {
        private readonly InteriorLayout layout;

        public FloorLayer(InteriorLayout layout)
        {
            this.layout = layout;
            ZIndex = -2;
        }

        public override void _Draw()
        {
            foreach (RoomInfo room in layout.Rooms)
            {
                float width = room.X1 - room.X0;
                DrawTextureRect(ArtLibrary.Wall(room.Type, room.Seed), new Rect2(room.X0, 0, width, InteriorLayout.WallHeight), true);
                DrawTextureRect(ArtLibrary.Floor(room.Type, room.Seed), new Rect2(room.X0, InteriorLayout.FloorTop, width, InteriorLayout.FloorDepth), true);
            }

            DrawRect(new Rect2(0, InteriorLayout.FloorTop, layout.Width, 10), new Color(0, 0, 0, 0.28f));
            DrawRect(new Rect2(0, InteriorLayout.FloorTop, layout.Width, 14), new Color(0, 0, 0, 0.12f));
            DrawRect(new Rect2(0, InteriorLayout.FloorTop + InteriorLayout.FloorDepth, layout.Width, 6), new Color(0.04f, 0.03f, 0.05f));
            DrawRect(new Rect2(-8, 0, 8, InteriorLayout.FloorTop + InteriorLayout.FloorDepth + 6), new Color(0.04f, 0.03f, 0.05f));
            DrawRect(new Rect2(layout.Width, 0, 8, InteriorLayout.FloorTop + InteriorLayout.FloorDepth + 6), new Color(0.04f, 0.03f, 0.05f));
        }
    }
}
