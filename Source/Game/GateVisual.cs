namespace Markwardt.ZombieSurvival;

/// <summary>How a gate is shown in its zone.</summary>
public enum GateStyle
{
    Facade,
    WallDoor,
    FrontDoor,
    SideDoor,
    FenceDoor,
}

/// <summary>Draws one side of a door: its leaf in the right open or shut art, planks nailed over it and the splintered hole once it is broken.</summary>
public sealed partial class GateVisual : Node2D
{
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
        if (style is GateStyle.WallDoor or GateStyle.FrontDoor or GateStyle.SideDoor)
        {
            leaf = new Sprite2D { Centered = false, Position = spriteOffset, FlipH = flip };
            AddChild(leaf);
        }

        Refresh();
    }

    public override void _Process(double delta)
    {
        if (door.Open != lastOpen || door.Barricade != lastBarricade || door.Broken != lastBroken)
        {
            Refresh();
        }
    }

    public override void _Draw()
    {
        if (door.Broken)
        {
            DrawBroken();
            return;
        }

        if (door.Open && style is GateStyle.Facade or GateStyle.FenceDoor)
        {
            DrawRect(hole, new Color(0.03f, 0.03f, 0.05f));
            DrawRect(new Rect2(hole.Position.X, hole.Position.Y, hole.Size.X, 2), new Color(0.2f, 0.12f, 0.08f));
            DrawRect(new Rect2(hole.Position.X + 2, hole.End.Y - 4, hole.Size.X - 4, 3), new Color(0.55f, 0.4f, 0.2f, 0.55f));
        }

        if (door.Open)
        {
            return;
        }

        bool horizontal = style != GateStyle.SideDoor;
        for (int i = 0; i < door.Barricade; i++)
        {
            Color wood = i % 2 == 0 ? new Color(0.55f, 0.38f, 0.2f) : new Color(0.48f, 0.32f, 0.17f);
            float width = hole.Size.X + 8;
            float y = hole.End.Y - 10 - (i * Math.Max(7f, hole.Size.Y / 4f)) - ((i % 2) * 2);
            float x = hole.Position.X - 4;
            if (!horizontal)
            {
                width = hole.Size.X + 4;
                x = hole.Position.X - 2;
            }

            DrawRect(new Rect2(x, y, width, 6), new Color(0.15f, 0.09f, 0.06f));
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
                GateStyle.WallDoor => ArtLibrary.Door(0, open),
                GateStyle.FrontDoor => ArtLibrary.FrontDoor(open),
                _ => ArtLibrary.SideDoor(open),
            };
            leaf.Visible = !door.Broken;
        }

        QueueRedraw();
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
