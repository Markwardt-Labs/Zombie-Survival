namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly List<SightItem> sightItems = [];

    private readonly Dictionary<int, SightItem> propItems = [];

    private readonly List<SightTracked> tracked = [];

    private RoomSight? sight;

    private bool[] seen = [];

    private bool[] next = [];

    private Func<int, bool>? passable;

    private DrawLayer? floorLayer;

    private Vector2 viewer;

    private bool hasViewer;

    private bool sightApplied;

    public override void _Ready()
        => WatchMovers();

    /// <summary>Returns whether the local player can see a point of this floor: it lies in their room or in one joined to it by an open door. Always true for zones without rooms to hide.</summary>
    public bool Sees(Vector2 point)
        => sight == null || seen[Math.Max(0, sight.SectionAt(point.X, point.Y))];

    /// <summary>Returns whether a room (by index) is seen now.</summary>
    public bool SectionSeen(int section)
        => sight == null || section < 0 || seen[section];

    /// <summary>Recomputes which rooms the local player sees from where they stand (their last place while they are dead) and the state of the doors, and shows or hides whatever stands in the other rooms. It only touches nodes when the set of rooms changes, apart from moving things, which are checked against it every frame.</summary>
    public void UpdateSight(Vector2 position, bool follow)
    {
        if (sight == null)
        {
            return;
        }

        if (follow || !hasViewer)
        {
            viewer = position;
            hasViewer = true;
        }

        passable ??= id => world.Door(id).Passable;
        sight.Compute(viewer, passable, next);
        bool changed = !sightApplied;
        for (int i = 0; i < next.Length; i++)
        {
            if (next[i] != seen[i])
            {
                changed = true;
                seen[i] = next[i];
            }
        }

        if (changed)
        {
            sightApplied = true;
            ApplySight();
        }

        SweepMovers();
    }

    private void InitSight()
    {
        if (Zone.Sections.Count < 2)
        {
            return;
        }

        sight = new RoomSight(Zone.Sections, Zone.Doorways);
        seen = new bool[sight.SectionCount];
        next = new bool[sight.SectionCount];
        Array.Fill(seen, true);
    }

    /// <summary>Starts tracking what is added to the y sorted node after the room is built, which is everything that moves: people, animals, effects and the like.</summary>
    private void WatchMovers()
    {
        if (sight == null)
        {
            return;
        }

        Entities.ChildEnteredTree += OnMoverEntered;
        Entities.ChildExitingTree += OnMoverExiting;
    }

    private void OnMoverEntered(Node child)
    {
        if (child is Node2D node)
        {
            SightTracked mover = new(node);
            tracked.Add(mover);
            if (sightApplied && !seen[Math.Max(0, sight!.SectionAt(node.Position.X, node.Position.Y))])
            {
                // Hidden the moment it enters, so a new figure in an unseen room never shows for the frame before the next sweep.
                mover.Hidden = true;
                SetMoverHidden(node, true);
            }
        }
    }

    private void OnMoverExiting(Node child)
    {
        for (int i = 0; i < tracked.Count; i++)
        {
            if (tracked[i].Node == child)
            {
                if (tracked[i].Hidden)
                {
                    SetMoverHidden(tracked[i].Node, false);
                }

                tracked.RemoveAt(i);
                return;
            }
        }
    }

    private void SweepMovers()
    {
        for (int i = 0; i < tracked.Count; i++)
        {
            SightTracked mover = tracked[i];
            Vector2 at = mover.Node.Position;
            bool hidden = !seen[Math.Max(0, sight!.SectionAt(at.X, at.Y))];
            if (hidden != mover.Hidden)
            {
                mover.Hidden = hidden;
                SetMoverHidden(mover.Node, hidden);
            }
        }
    }

    private static void SetMoverHidden(Node2D node, bool hidden)
    {
        if (node is ISightHideable hideable)
        {
            hideable.SetSightHidden(hidden);
        }
        else
        {
            node.Visible = !hidden;
        }
    }

    private void ApplySight()
    {
        foreach (SightItem item in sightItems)
        {
            item.Node.Visible = ItemShown(item);
        }

        floorLayer?.QueueRedraw();
    }

    private bool ItemShown(SightItem item)
    {
        bool alive = item.Prop == null || world.PropSpot(Zone.Id, item.Prop) != null;
        return alive && ItemSeen(item);
    }

    private bool ItemSeen(SightItem item)
    {
        if (item.First < 0 && item.Second < 0)
        {
            return true;
        }

        return (item.First >= 0 && seen[item.First]) || (item.Second >= 0 && seen[item.Second]);
    }

    private bool PropSeen(int propIndex)
        => !propItems.TryGetValue(propIndex, out SightItem? item) || ItemSeen(item);

    /// <summary>Ties a drawn thing to the room that holds a point, so it is only shown while that room is seen.</summary>
    private void Bind(Node2D node, float x, float y, PlacedProp? prop = null)
    {
        if (sight == null)
        {
            return;
        }

        SightItem item = new(node, sight.SectionAt(x, y), -1, prop);
        sightItems.Add(item);
        if (prop != null)
        {
            propItems[prop.Index] = item;
        }
    }

    /// <summary>Ties a piece of a partition wall or its door to the two rooms of its doorway, so it is shown while either one is seen.</summary>
    /// <summary>Binds the leaf of an open door to the room it swings into only, so it is not drawn floating over the black of a room that is out of sight.</summary>
    private void BindDoorLeaf(Node2D node, int doorway, int swing)
    {
        if (sight == null)
        {
            return;
        }

        int room = swing < 0 ? sight.FirstSide(doorway) : sight.SecondSide(doorway);
        sightItems.Add(room < 0 ? new SightItem(node, sight.FirstSide(doorway), sight.SecondSide(doorway), null) : new SightItem(node, room, room, null));
    }

    private void BindDoorway(Node2D node, int doorway)
    {
        if (sight != null)
        {
            sightItems.Add(new SightItem(node, sight.FirstSide(doorway), sight.SecondSide(doorway), null));
        }
    }

    private static Vector2 WindowPoint(ZoneInfo zone, WindowInfo window)
        => window.Side switch
        {
            GateSide.North => new Vector2(window.Position, ZoneInfo.FloorTop),
            GateSide.South => new Vector2(window.Position, zone.Height),
            GateSide.West => new Vector2(0f, window.Position),
            _ => new Vector2(zone.Width, window.Position),
        };

    private void PaintHiddenRooms(DrawLayer layer)
    {
        if (sight == null)
        {
            return;
        }

        float edge = Zone.Floor.End.Y - 0.5f;
        float stripTop = Zone.Height - ZoneInfo.FrontWall;
        for (int i = 0; i < Zone.Sections.Count; i++)
        {
            if (seen[i])
            {
                continue;
            }

            RoomSection section = Zone.Sections[i];
            float left = section.X0 <= 14.5f ? 0f : section.X0;
            float right = section.X1 >= Zone.Width - 14.5f ? Zone.Width : section.X1;
            float top = section.Row == 0 ? 0f : section.Y0;
            bool front = section.Y1 >= edge;
            float bottom = front ? stripTop : section.Y1;
            layer.DrawRect(new Rect2(left, top, right - left, bottom - top), Colors.Black);
            if (front)
            {
                // The strip under a wall column stays with the wall (see below), so each room blacks out only the strip between the columns.
                float stripLeft = left <= 0f ? 0f : left + WallSlice.HalfWidth;
                float stripRight = right >= Zone.Width ? Zone.Width : right - WallSlice.HalfWidth;
                layer.DrawRect(new Rect2(stripLeft, stripTop, stripRight - stripLeft, Zone.Height - stripTop), Colors.Black);
            }
        }

        // A wall column that reaches the front ends exactly on top of the strip, and the strip under it is hidden only when the rooms on both sides of the wall are.
        for (int i = 0; i < Zone.Doorways.Count; i++)
        {
            Doorway doorway = Zone.Doorways[i];
            if (!doorway.Horizontal && doorway.To >= edge && !SectionSeen(sight.FirstSide(i)) && !SectionSeen(sight.SecondSide(i)))
            {
                layer.DrawRect(new Rect2(doorway.X - WallSlice.HalfWidth, stripTop, WallSlice.HalfWidth * 2f, Zone.Height - stripTop), Colors.Black);
            }
        }
    }

    private sealed class SightItem(Node2D node, int first, int second, PlacedProp? prop)
    {
        public Node2D Node { get; } = node;

        public int First { get; } = first;

        public int Second { get; } = second;

        public PlacedProp? Prop { get; } = prop;
    }

    private sealed class SightTracked(Node2D node)
    {
        public Node2D Node { get; } = node;

        public bool Hidden { get; set; }
    }
}
