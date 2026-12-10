namespace Markwardt.ZombieSurvival;

/// <summary>How a gate is shown in its zone.</summary>
public enum GateStyle
{
    Facade,
    WallDoor,

    /// <summary>A door of the front wall of a room, drawn only as a different patch of the wall.</summary>
    WallPatch,

    /// <summary>A door on the ground of a street's sidewalk, drawn only as a different patch of paving.</summary>
    Flush,

    /// <summary>The door in the opening of a staircase: a full leaf when shut, swung aside to show the stairs when open, splinters when broken.</summary>
    Stairwell,
}

/// <summary>Draws one side of a door: its leaf in the right open or shut art, planks nailed over it and the splintered hole once it is broken.</summary>
public sealed partial class GateVisual : Node2D
{
    private static readonly Color plankEdge = new(0.15f, 0.09f, 0.06f);

    private static readonly Color plankWood = new(0.55f, 0.38f, 0.2f);

    private static readonly Color plankWoodDark = new(0.48f, 0.32f, 0.17f);

    private readonly GateStyle style;

    private readonly DoorState door;

    private readonly Rect2 hole;

    private readonly Sprite2D? leaf;

    private bool lastOpen;

    private int lastBarricade = -1;

    private bool lastBroken;

    public GateVisual(GateStyle style, DoorState door, Rect2 hole, Vector2 spriteOffset, bool flip)
    {
        this.style = style;
        this.door = door;
        this.hole = hole;
        if (style is GateStyle.WallDoor)
        {
            leaf = new Sprite2D { Centered = false, Position = spriteOffset, FlipH = flip };
            AddChild(leaf);
        }

        int armSeed = (int)(hole.Position.X * 3f) & 0xFFF;
        if (style is GateStyle.WallPatch or GateStyle.Flush)
        {
            AddChild(new BarricadeArms(door, count => BarricadeArmRules.PatchBoards(hole, count), false, armSeed, style == GateStyle.Flush, hole, lip: i => PlankLook(i, 3f)));
        }
        else
        {
            AddChild(new BarricadeArms(door, count => BarricadeArmRules.FacadeBoards(hole, count), false, armSeed, false, hole, lip: i => PlankLook(i, 6f)));
        }

        Refresh();
    }

    private static (Color Edge, Color Wood, float Width) PlankLook(int index, float width)
        => (plankEdge, index % 2 == 0 ? plankWood : plankWoodDark, width);

    public override void _Process(double delta)
    {
        if (door.Open != lastOpen || door.Barricade != lastBarricade || door.Broken != lastBroken)
        {
            Refresh();
        }
    }

    public override void _Draw()
    {
        if (style is GateStyle.WallPatch or GateStyle.Flush)
        {
            DrawPatch();
            return;
        }

        if (style is GateStyle.Stairwell)
        {
            DrawStairwell();
            return;
        }

        if (door.Broken)
        {
            DrawBroken();
            return;
        }

        if (door.Open && style is GateStyle.Facade)
        {
            DrawRect(hole, new Color(0.03f, 0.03f, 0.05f));
            DrawRect(new Rect2(hole.Position.X, hole.Position.Y, hole.Size.X, 2), new Color(0.2f, 0.12f, 0.08f));
            DrawRect(new Rect2(hole.Position.X + 2, hole.End.Y - 4, hole.Size.X - 4, 3), new Color(0.55f, 0.4f, 0.2f, 0.55f));
        }

        if (door.Open)
        {
            return;
        }

        DrawBoards();
    }

    private void DrawBoards()
    {
        bool horizontal = true;
        for (int i = 0; i < door.Barricade; i++)
        {
            Color wood = PlankLook(i, 6f).Wood;
            float width = hole.Size.X + 8;
            float y = hole.End.Y - 10 - (i * Math.Max(7f, hole.Size.Y / 4f)) - ((i % 2) * 2);
            float x = hole.Position.X - 4;
            if (!horizontal)
            {
                width = hole.Size.X + 4;
                x = hole.Position.X - 2;
            }

            DrawRect(new Rect2(x, y, width, 6), plankEdge);
            DrawRect(new Rect2(x + 1, y + 1, width - 2, 4), wood);
            DrawRect(new Rect2(x + 1, y + 1, width - 2, 1), wood.Lightened(0.2f));
            DrawRect(new Rect2(x + 3, y + 2, 2, 2), new Color(0.75f, 0.75f, 0.78f));
            DrawRect(new Rect2(x + width - 5, y + 2, 2, 2), new Color(0.75f, 0.75f, 0.78f));
        }
    }

    private void Refresh()
    {
        lastOpen = door.Open;
        lastBarricade = door.Barricade;
        lastBroken = door.Broken;
        if (leaf != null)
        {
            bool open = door.Open || door.Broken;
            leaf.Texture = style switch
            {
                _ => ArtLibrary.Door(0, open),
            };
            leaf.Visible = !door.Broken;
        }

        QueueRedraw();
    }

    private void DrawStairwell()
    {
        Rect2 h = hole;
        Color body = new(0.5f, 0.35f, 0.2f);
        Color edge = new(0.16f, 0.1f, 0.07f);
        if (door.Broken)
        {
            for (int i = 0; i < 5; i++)
            {
                float x = h.Position.X + 1 + (i * (h.Size.X - 6) / 5f);
                DrawRect(new Rect2(x, h.Position.Y + ((i * 7) % 5), 3, 5 + (i % 3 * 4)), new Color(0.45f, 0.3f, 0.16f));
            }

            DrawRect(new Rect2(h.Position.X, h.Position.Y, 5, 22), new Color(0.38f, 0.25f, 0.13f));
            DrawRect(new Rect2(h.End.X - 14, h.End.Y - 3, 12, 3), new Color(0.5f, 0.34f, 0.18f));
            DrawRect(new Rect2(h.Position.X + 6, h.End.Y - 2, 8, 2), new Color(0.35f, 0.22f, 0.12f));
            return;
        }

        if (door.Open)
        {
            float x0 = h.Position.X;
            Vector2[] leafShape = [new Vector2(x0, h.Position.Y), new Vector2(x0 + 8, h.Position.Y + 5), new Vector2(x0 + 8, h.End.Y - 2), new Vector2(x0, h.End.Y)];
            DrawColoredPolygon(leafShape, body.Darkened(0.15f));
            DrawPolyline([leafShape[0], leafShape[1], leafShape[2], leafShape[3]], edge, 1f);
            DrawRect(new Rect2(x0 + 2, h.Position.Y + 14, 4, 12), body.Darkened(0.35f));
            DrawRect(new Rect2(x0 + 5, h.Position.Y + 30, 2, 2), new Color(0.75f, 0.6f, 0.25f));
            return;
        }

        DrawRect(h, edge);
        Rect2 leafRect = h.Grow(-1f);
        DrawRect(leafRect, body);
        DrawRect(new Rect2(leafRect.Position.X, leafRect.Position.Y, leafRect.Size.X, 1), body.Lightened(0.25f));
        DrawRect(new Rect2(leafRect.Position.X, leafRect.End.Y - 1, leafRect.Size.X, 1), body.Darkened(0.3f));
        float half = leafRect.Size.X / 2f;
        for (int panel = 0; panel < 2; panel++)
        {
            float px = leafRect.Position.X + 4 + (panel * half);
            DrawRect(new Rect2(px, leafRect.Position.Y + 5, half - 8, 22), body.Darkened(0.22f));
            DrawRect(new Rect2(px, leafRect.Position.Y + 32, half - 8, leafRect.Size.Y - 38), body.Darkened(0.22f));
            DrawRect(new Rect2(px, leafRect.Position.Y + 5, half - 8, 1), edge);
            DrawRect(new Rect2(px, leafRect.Position.Y + 32, half - 8, 1), edge);
        }

        DrawRect(new Rect2(h.Position.X, h.Position.Y + 10, 3, 5), edge);
        DrawRect(new Rect2(h.Position.X, h.End.Y - 16, 3, 5), edge);
        DrawRect(new Rect2(h.End.X - 9, h.Position.Y + 33, 5, 5), edge);
        DrawRect(new Rect2(h.End.X - 8, h.Position.Y + 34, 3, 3), new Color(0.75f, 0.6f, 0.25f));
        DrawBoards();
    }

    private void DrawPatch()
    {
        bool wall = style == GateStyle.WallPatch;
        Rect2 h = hole;
        if (door.Broken)
        {
            DrawRect(h, new Color(0.04f, 0.03f, 0.04f));
            for (int i = 0; i < 5; i++)
            {
                float x = h.Position.X + 2 + (i * (h.Size.X - 6) / 5f);
                DrawRect(new Rect2(x, h.Position.Y + ((i * 5) % 4), 3, h.Size.Y * 0.6f), new Color(0.45f, 0.3f, 0.16f));
            }

            return;
        }

        if (door.Open)
        {
            DrawRect(h, new Color(0.03f, 0.03f, 0.05f));
            DrawRect(new Rect2(h.Position.X, h.Position.Y, h.Size.X, 1), wall ? new Color(0.2f, 0.12f, 0.08f) : new Color(0.3f, 0.3f, 0.32f));
            return;
        }

        Color body = wall ? new Color(0.42f, 0.29f, 0.17f) : new Color(0.33f, 0.33f, 0.36f);
        Color edge = wall ? new Color(0.16f, 0.1f, 0.07f) : new Color(0.15f, 0.15f, 0.17f);
        DrawRect(h.Grow(1f), edge);
        DrawRect(h, body);
        DrawRect(new Rect2(h.Position.X, h.Position.Y, h.Size.X, 1), body.Lightened(0.25f));
        DrawRect(new Rect2(h.Position.X, h.End.Y - 1, h.Size.X, 1), body.Darkened(0.3f));
        for (float x = h.Position.X + 5; x < h.End.X - 2; x += 6)
        {
            DrawRect(new Rect2(x, h.Position.Y + 1, 1, h.Size.Y - 2), body.Darkened(0.2f));
        }

        for (int i = 0; i < door.Barricade; i++)
        {
            float y = h.Position.Y + 1 + (i * Math.Max(3f, h.Size.Y / 3f));
            DrawRect(new Rect2(h.Position.X - 2, y, h.Size.X + 4, 3), plankEdge);
            DrawRect(new Rect2(h.Position.X - 2, y, h.Size.X + 4, 2), PlankLook(i, 3f).Wood);
        }
    }

    private void DrawBroken()
    {
        float x0 = hole.Position.X;
        float width = hole.Size.X;
        DrawRect(new Rect2(x0 + 1, hole.Position.Y, width - 2, hole.Size.Y), new Color(0.04f, 0.03f, 0.04f));
        DrawRect(new Rect2(x0 + 1, hole.Position.Y, width - 2, 3), new Color(0.2f, 0.12f, 0.08f));
        for (int i = 0; i < 6; i++)
        {
            float x = x0 + 2 + (i * (width - 6) / 6f);
            DrawRect(new Rect2(x, hole.Position.Y + ((i * 7) % 11), 2, 6 + (i % 3 * 3)), new Color(0.45f, 0.3f, 0.16f));
            DrawRect(new Rect2(x + 3, hole.End.Y - 8 - ((i * 5) % 9), 3, 5), new Color(0.38f, 0.25f, 0.13f));
        }

        DrawRect(new Rect2(x0 - 3, hole.Position.Y + 5, width + 6, 4), new Color(0.5f, 0.34f, 0.18f));
        DrawRect(new Rect2(x0 + 4, hole.End.Y - 4, 9, 3), new Color(0.35f, 0.22f, 0.12f));
    }
}
