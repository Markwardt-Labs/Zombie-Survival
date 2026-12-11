namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private void BuildRoom()
    {
        InitSight();
        floorLayer = new DrawLayer(PaintRoom, -2);
        AddChild(floorLayer);
        AddChild(Entities);
        PlanRoomLights();
        IReadOnlyDictionary<int, Vector2> hung = WallDecorRules.Offsets(Zone);
        PlanRoomDressing(hung);
        PlanRoomSurfaces(hung);
        foreach (PlacedProp prop in Zone.Props)
        {
            int look = RoomLooks.Of(Zone, prop);
            Texture2D texture = ArtLibrary.Prop(prop.Def, look);
            Sprite2D sprite = new() { Texture = texture, Centered = false, FlipH = prop.Flip && prop.Def.Placement != PropPlacement.Wall };
            Node2D holder = new();
            switch (prop.Def.Placement)
            {
                case PropPlacement.Wall:
                    holder.Position = new Vector2(prop.X, ZoneInfo.FloorTop - 1);
                    sprite.Position = new Vector2(-texture.GetWidth() / 2f, -texture.GetHeight() - (prop.Def.WallHeight - 1));
                    sprite.Position += hung.GetValueOrDefault(prop.Index);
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
            AddWater(prop.Index, sprite);
            if (PropCatalog.IsScene(prop.Def.Id))
            {
                if (world.SceneTaken(Zone.Id, prop.Index))
                {
                    sprite.Texture = ArtLibrary.EmptiedScene(prop.Def, look);
                }
                else
                {
                    sceneSprites.Add((prop, sprite, look));
                }
            }

            if (prop.Def.Pushable)
            {
                holder.AddChild(new BraceStrain(() => world.BracedDoor(Zone.Id, prop.Index), sprite, prop.Seed));
            }

            AttachRoomLight(prop, holder, sprite);
            AddSecretOverlay(prop, holder, sprite);
            RegisterContainer(prop.Index, sprite, $"{prop.Def.Id}:{look}");
            Entities.AddChild(holder);
            Bind(holder, holder.Position.X, holder.Position.Y, prop.Def.Placement is PropPlacement.Wall or PropPlacement.Flat ? null : prop);
            if (prop.Def.Id == "manor_fireplace")
            {
                FireLight fire = AddFire(Entities, new Vector2(prop.X, prop.FootY + 3f), 150f, 1.4f, false, 3);
                fire.Position += new Vector2(0f, 20f);
                Bind(fire, prop.X, prop.FootY);
            }
        }

        MarkTucked();
        BuildRoomFixtures();
        AddIndoorHazards();
        AddPlaceStations();
        foreach (WindowInfo info in Zone.Windows)
        {
            RoomWindow window = RoomBuilding() is { } building ? new(Zone, info, building.Type, building.Ruin) : new(Zone, info);
            window.Portion = RoomWindow.Share(Zone.Windows, info);
            roomWindows.Add(window);
            AddChild(window);
            Vector2 at = WindowPoint(Zone, info);
            Bind(window, at.X, at.Y);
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
                StairsVisual stairs = new(gate.Kind == GateKind.StairsUp, world.Door(gate.DoorId)) { Position = new Vector2(gate.Position, ZoneInfo.FloorTop + 2) };
                Entities.AddChild(stairs);
                Bind(stairs, gate.Position, ZoneInfo.FloorTop + 2);
                break;
            case GateSide.North:
                Bind(AddGateVisual(gate, GateStyle.WallDoor, new Vector2(gate.Position, ZoneInfo.FloorTop + 2), new Rect2(-14, -46, 28, 46), new Vector2(-18, -56)), gate.Position, ZoneInfo.FloorTop + 2);
                break;
            case GateSide.South:
                Bind(AddGateVisual(gate, GateStyle.WallPatch, new Vector2(gate.Position, bottom), new Rect2(-20, -12, 40, 8), Vector2.Zero), gate.Position, bottom);
                break;
        }
    }

    private void AddPartitions()
    {
        for (int index = 0; index < Zone.Doorways.Count; index++)
        {
            Doorway doorway = Zone.Doorways[index];
            if (doorway.Horizontal)
            {
                AddCrossWall(doorway, index);
                continue;
            }

            float top = doorway.From;

            // A wall that reaches the front of the floor runs down to the top of the front wall strip, so it meets the strip with no floor showing between.
            float bottom = doorway.To >= Zone.Floor.End.Y - 0.5f ? Zone.Height - ZoneInfo.FrontWall : doorway.To;
            float gapTop = doorway.Y - doorway.HalfWidth;
            float gapBottom = doorway.Y + doorway.HalfWidth;
            for (float y = top + WallSlice.Step; y <= gapTop + 0.5f; y += WallSlice.Step)
            {
                AddPiece(new WallSlice(false) { Position = new Vector2(doorway.X, y) }, index);
            }

            AddPiece(new WallSlice(true) { Position = new Vector2(doorway.X, gapTop) }, index);
            AddPiece(new WallSlice(true) { Position = new Vector2(doorway.X, gapBottom) }, index);
            AddDoorFace(doorway, index);
            for (float y = gapBottom + WallSlice.Step; y < bottom + WallSlice.Step; y += WallSlice.Step)
            {
                AddPiece(new WallSlice(false) { Position = new Vector2(doorway.X, Math.Min(y, bottom)) }, index);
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
        holder.Visible = spot != null && PropSeen(prop.Index);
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

    /// <summary>Adds a piece of a partition wall or its door, which is seen while either room beside the doorway is.</summary>
    private void AddPiece(Node2D piece, int doorway)
    {
        Entities.AddChild(piece);
        BindDoorway(piece, doorway);
    }

    private void AddDoorFace(Doorway doorway, int index)
    {
        DoorState door = world.Door(doorway.DoorId);
        float back = doorway.Y - doorway.HalfWidth;
        AddPiece(new DoorFace(door, doorway.HalfWidth * 2f, doorway.DoorId) { Position = new Vector2(doorway.X, doorway.Y + doorway.HalfWidth) }, index);
        DoorLeaf leaf = new(door, doorway.Swing, doorway.DoorId) { Position = new Vector2(doorway.X, back + DoorFace.FootOffset) };
        Entities.AddChild(leaf);
        BindDoorLeaf(leaf, index, doorway.Swing);
    }

    private void AddCrossWall(Doorway doorway, int index)
    {
        float y = doorway.Y + 5f;
        float gapLeft = doorway.X - doorway.HalfWidth;
        float gapRight = doorway.X + doorway.HalfWidth;

        // Where the wall ends against a wall running front to back (not an outer wall) it runs on to that wall's far face, so the two meet with no notch.
        float start = doorway.From > ZoneInfo.SideWall + 0.5f ? doorway.From - WallSlice.HalfWidth : doorway.From;
        float end = doorway.To < Zone.Width - ZoneInfo.SideWall - 0.5f ? doorway.To + WallSlice.HalfWidth : doorway.To;
        if (gapLeft > doorway.From)
        {
            AddPiece(new CrossWall(gapLeft - start, false) { Position = new Vector2(start, y) }, index);
        }

        if (doorway.To > gapRight)
        {
            AddPiece(new CrossWall(end - gapRight, false) { Position = new Vector2(gapRight, y) }, index);
        }

        AddPiece(new CrossWall(8f, true) { Position = new Vector2(gapLeft - 8f, y) }, index);
        AddPiece(new CrossWall(8f, true) { Position = new Vector2(gapRight, y) }, index);
        DoorState door = world.Door(doorway.DoorId);
        AddPiece(new CrossDoorLeaf(door, doorway.HalfWidth * 2f, doorway.Swing, doorway.DoorId) { Position = new Vector2(gapLeft, y - 1f) }, index);
        AddPiece(new CrossDoor(door, doorway.HalfWidth * 2f, doorway.Swing) { Position = new Vector2(gapLeft, y) }, index);
    }

    private SurfaceLook[]? surfaces;

    private void PaintRoom(DrawLayer layer)
    {
        float width = Zone.Width;
        surfaces ??= InteriorSurfaces.ForZone(Zone, world.City);
        for (int i = 0; i < Zone.Sections.Count; i++)
        {
            RoomSection section = Zone.Sections[i];
            bool front = section.Y1 >= Zone.Floor.End.Y - 0.5f;
            if (section.Row == 0)
            {
                layer.DrawTextureRect(ArtLibrary.Wall(section.Type, surfaces[i]), new Rect2(section.X0, 0, section.Width, ZoneInfo.WallHeight), true);
            }

            layer.DrawTextureRect(ArtLibrary.Floor(section.Type, surfaces[i]), new Rect2(section.X0, section.Y0, section.Width, section.Y1 - section.Y0 + (front ? 4f : 0f)), true);
        }

        PaintRoomSurfaces(layer);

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

        PaintRoomDressing(layer);
        foreach (RoomTrace trace in roomTraces)
        {
            (Texture2D texture, Vector2 corner) = RoomTraceArt.Get(trace);
            layer.DrawTexture(texture, corner);
        }

        Texture2D strip = ArtLibrary.FrontWallStrip(Zone.Seed);
        float stripTop = Zone.Height - strip.GetHeight();
        layer.DrawTextureRect(strip, new Rect2(0, stripTop, width, strip.GetHeight()), true);
        Color side = new(0.1f, 0.08f, 0.11f);
        layer.DrawRect(new Rect2(0, 0, 12, Zone.Height), side);
        layer.DrawRect(new Rect2(width - 12, 0, 12, Zone.Height), side);
        layer.DrawRect(new Rect2(12, 0, 2, Zone.Height - strip.GetHeight()), new Color(0.3f, 0.26f, 0.3f));
        layer.DrawRect(new Rect2(width - 14, 0, 2, Zone.Height - strip.GetHeight()), new Color(0.3f, 0.26f, 0.3f));
        PaintHiddenRooms(layer);
    }
}
