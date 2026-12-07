namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private void BuildRoom()
    {
        AddChild(new DrawLayer(PaintRoom, -2));
        AddChild(Entities);
        foreach (PlacedProp prop in Zone.Props)
        {
            Texture2D texture = ArtLibrary.Prop(prop.Def, prop.Seed);
            Sprite2D sprite = new() { Texture = texture, Centered = false, FlipH = prop.Flip && prop.Def.Placement != PropPlacement.Wall };
            Node2D holder = new();
            switch (prop.Def.Placement)
            {
                case PropPlacement.Wall:
                    holder.Position = new Vector2(prop.X, ZoneInfo.FloorTop - 1);
                    sprite.Position = new Vector2(-texture.GetWidth() / 2f, -texture.GetHeight() - (prop.Def.WallHeight - 1));
                    break;
                case PropPlacement.Flat:
                    holder.Position = new Vector2(prop.X, prop.FootY);
                    holder.ZIndex = -1;
                    sprite.Position = new Vector2(-texture.GetWidth() / 2f, -texture.GetHeight() / 2f);
                    break;
                default:
                    (float X, float FootY)? spot = world.PropSpot(Zone.Id, prop);
                    holder.Position = new Vector2(spot?.X ?? prop.X, spot?.FootY ?? prop.FootY);
                    holder.Visible = spot != null;
                    propHolders[prop.Index] = holder;
                    sprite.Position = new Vector2(-texture.GetWidth() / 2f, -texture.GetHeight());
                    Sprite2D shadow = new() { Texture = ArtLibrary.Shadow(Math.Max(10, (int)(texture.GetWidth() * 0.9f))), ZIndex = -1, Position = new Vector2(0, -2) };
                    holder.AddChild(shadow);
                    break;
            }

            holder.AddChild(sprite);
            AddSecretOverlay(prop, holder, sprite);
            Entities.AddChild(holder);
            if (prop.Def.Id == "manor_fireplace")
            {
                AddFire(Entities, new Vector2(prop.X, prop.FootY + 3f), 150f, 1.4f, false, 3).Position += new Vector2(0f, 20f);
            }
        }

        foreach (WindowInfo info in Zone.Windows)
        {
            RoomWindow window = new(Zone, info);
            roomWindows.Add(window);
            AddChild(window);
        }

        foreach (GateInfo gate in Zone.Gates)
        {
            AddRoomGate(gate);
        }

        AddPartitions();
    }

    private void AddRoomGate(GateInfo gate)
    {
        float bottom = Zone.Height;
        switch (gate.Side)
        {
            case GateSide.North when gate.IsStairs:
                Entities.AddChild(new StairsVisual(gate.Kind == GateKind.StairsUp, world.Door(gate.DoorId)) { Position = new Vector2(gate.Position, ZoneInfo.FloorTop + 2) });
                break;
            case GateSide.North:
                AddGateVisual(gate, GateStyle.WallDoor, new Vector2(gate.Position, ZoneInfo.FloorTop + 2), new Rect2(-14, -46, 28, 46), new Vector2(-18, -56));
                break;
            case GateSide.South:
                AddGateVisual(gate, GateStyle.WallPatch, new Vector2(gate.Position, bottom), new Rect2(-20, -12, 40, 8), Vector2.Zero);
                break;
        }
    }

    private void AddPartitions()
    {
        foreach (Doorway doorway in Zone.Doorways)
        {
            if (doorway.Horizontal)
            {
                AddCrossWall(doorway);
                continue;
            }

            float top = doorway.From;
            float bottom = doorway.To;
            float gapTop = doorway.Y - doorway.HalfWidth;
            float gapBottom = doorway.Y + doorway.HalfWidth;
            for (float y = top + WallSlice.Step; y <= gapTop + 0.5f; y += WallSlice.Step)
            {
                Entities.AddChild(new WallSlice(false) { Position = new Vector2(doorway.X, y) });
            }

            Entities.AddChild(new WallSlice(true) { Position = new Vector2(doorway.X, gapTop) });
            Entities.AddChild(new WallSlice(true) { Position = new Vector2(doorway.X, gapBottom) });
            AddDoorFace(doorway);
            for (float y = gapBottom + WallSlice.Step; y < bottom + WallSlice.Step; y += WallSlice.Step)
            {
                Entities.AddChild(new WallSlice(false) { Position = new Vector2(doorway.X, Math.Min(y, bottom)) });
            }
        }
    }

    /// <summary>Moves a prop to where the world says it stands now, sliding it slowly when the room is on screen, or hides it once it is smashed.</summary>
    public void RefreshProp(PlacedProp prop, bool animate)
    {
        if (!propHolders.TryGetValue(prop.Index, out Node2D? holder))
        {
            return;
        }

        (float X, float FootY)? spot = world.PropSpot(Zone.Id, prop);
        holder.Visible = spot != null;
        if (spot == null)
        {
            return;
        }

        Vector2 target = new(spot.Value.X, spot.Value.FootY);
        if (!animate)
        {
            holder.Position = target;
            return;
        }

        Tween tween = CreateTween();
        tween.TweenProperty(holder, "position", target, 1.6).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
    }

    private void AddDoorFace(Doorway doorway)
    {
        DoorState door = world.Door(doorway.DoorId);
        float back = doorway.Y - doorway.HalfWidth;
        Entities.AddChild(new DoorFace(door, doorway.HalfWidth * 2f, doorway.DoorId) { Position = new Vector2(doorway.X, doorway.Y + doorway.HalfWidth) });
        Entities.AddChild(new DoorLeaf(door, doorway.Swing, doorway.DoorId) { Position = new Vector2(doorway.X, back + DoorFace.FootOffset) });
    }

    private void AddCrossWall(Doorway doorway)
    {
        float y = doorway.Y + 5f;
        float gapLeft = doorway.X - doorway.HalfWidth;
        float gapRight = doorway.X + doorway.HalfWidth;
        if (gapLeft > doorway.From)
        {
            Entities.AddChild(new CrossWall(gapLeft - doorway.From, false) { Position = new Vector2(doorway.From, y) });
        }

        if (doorway.To > gapRight)
        {
            Entities.AddChild(new CrossWall(doorway.To - gapRight, false) { Position = new Vector2(gapRight, y) });
        }

        Entities.AddChild(new CrossWall(8f, true) { Position = new Vector2(gapLeft - 8f, y) });
        Entities.AddChild(new CrossWall(8f, true) { Position = new Vector2(gapRight, y) });
        DoorState door = world.Door(doorway.DoorId);
        Entities.AddChild(new CrossDoorLeaf(door, doorway.HalfWidth * 2f, doorway.Swing, doorway.DoorId) { Position = new Vector2(gapLeft, y - 1f) });
        Entities.AddChild(new CrossDoor(door, doorway.HalfWidth * 2f, doorway.Swing) { Position = new Vector2(gapLeft, y) });
    }

    private void PaintRoom(DrawLayer layer)
    {
        float width = Zone.Width;
        foreach (RoomSection section in Zone.Sections)
        {
            bool front = section.Y1 >= Zone.Floor.End.Y - 0.5f;
            if (section.Row == 0)
            {
                layer.DrawTextureRect(ArtLibrary.Wall(section.Type, section.Seed), new Rect2(section.X0, 0, section.Width, ZoneInfo.WallHeight), true);
            }

            layer.DrawTextureRect(ArtLibrary.Floor(section.Type, section.Seed), new Rect2(section.X0, section.Y0, section.Width, section.Y1 - section.Y0 + (front ? 4f : 0f)), true);
        }

        // Depth: the ceiling darkens the top of the back wall, the wall shades the floor along its foot and the floor darkens toward the viewer.
        Fade(layer, 0, 0, width, 26, 0.42f, 0f);
        Fade(layer, 0, ZoneInfo.FloorTop, width, 18, 0.36f, 0f);
        float nearEdge = Zone.Floor.End.Y;
        Fade(layer, 0, nearEdge - 46, width, 46, 0f, 0.2f);
        foreach (Doorway doorway in Zone.Doorways)
        {
            Rect2 threshold = doorway.Horizontal
                ? new Rect2(doorway.X - doorway.HalfWidth, doorway.Y - 9, doorway.HalfWidth * 2f, 18)
                : new Rect2(doorway.X - 9, doorway.Y - doorway.HalfWidth, 18, doorway.HalfWidth * 2f);
            layer.DrawRect(threshold, new Color(0.42f, 0.3f, 0.18f, 0.55f));
            layer.DrawRect(new Rect2(threshold.Position.X, threshold.Position.Y, 18, 1), new Color(0.2f, 0.13f, 0.08f, 0.7f));
            layer.DrawRect(new Rect2(threshold.Position.X, threshold.End.Y - 1, 18, 1), new Color(0.2f, 0.13f, 0.08f, 0.7f));
        }

        Texture2D strip = ArtLibrary.FrontWallStrip(Zone.Seed);
        float stripTop = Zone.Height - strip.GetHeight();
        layer.DrawTextureRect(strip, new Rect2(0, stripTop, width, strip.GetHeight()), true);
        Color side = new(0.1f, 0.08f, 0.11f);
        layer.DrawRect(new Rect2(0, 0, 12, Zone.Height), side);
        layer.DrawRect(new Rect2(width - 12, 0, 12, Zone.Height), side);
        layer.DrawRect(new Rect2(12, 0, 2, Zone.Height - strip.GetHeight()), new Color(0.3f, 0.26f, 0.3f));
        layer.DrawRect(new Rect2(width - 14, 0, 2, Zone.Height - strip.GetHeight()), new Color(0.3f, 0.26f, 0.3f));
    }
}
