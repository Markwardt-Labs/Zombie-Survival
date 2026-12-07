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
                    holder.Position = new Vector2(prop.X, prop.FootY);
                    sprite.Position = new Vector2(-texture.GetWidth() / 2f, -texture.GetHeight());
                    Sprite2D shadow = new() { Texture = ArtLibrary.Shadow(Math.Max(10, (int)(texture.GetWidth() * 0.9f))), ZIndex = -1, Position = new Vector2(0, -2) };
                    holder.AddChild(shadow);
                    break;
            }

            holder.AddChild(sprite);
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
            if (gate.Kind is GateKind.RoomDoor)
            {
                AddPeek(gate);
            }
        }
    }

    private void AddPeek(GateInfo gate)
    {
        GateInfo other = world.City.Other(gate);
        ZoneInfo neighbor = world.City.Zones[other.ZoneId];
        float p = gate.Position;
        float q = other.Position;
        float width = Zone.Width;
        float height = Zone.Height;
        Vector2 origin;
        Rect2 rect;
        switch (gate.Side)
        {
            case GateSide.East:
                origin = new Vector2(width - 12, p - q);
                rect = new Rect2(width - 2, p + 10 - 80, 200, 104);
                break;
            case GateSide.West:
                origin = new Vector2(12 - neighbor.Width, p - q);
                rect = new Rect2(2 - 200, p + 10 - 80, 200, 104);
                break;
            case GateSide.North:
                origin = new Vector2(p - q, 110 - neighbor.Height);
                rect = new Rect2(p - 12, 54, 24, 42);
                break;
            default:
                origin = new Vector2(p - q, height - 14 - ZoneInfo.FloorTop);
                rect = new Rect2(p - 8, height - 18, 16, 16);
                break;
        }

        PeekWindow window = new(neighbor.Id, rect, origin);
        peeks[gate.Id] = window;
        Entities.AddChild(window);
    }

    private void AddRoomGate(GateInfo gate)
    {
        float bottom = Zone.Height;
        switch (gate.Side)
        {
            case GateSide.North when gate.IsStairs:
                Entities.AddChild(new StairsVisual(gate.Kind == GateKind.StairsUp) { Position = new Vector2(gate.Position, ZoneInfo.FloorTop + 2) });
                break;
            case GateSide.North:
                AddGateVisual(gate, GateStyle.WallDoor, new Vector2(gate.Position, ZoneInfo.FloorTop + 2), new Rect2(-14, -46, 28, 46), new Vector2(-18, -56));
                break;
            case GateSide.South:
                AddGateVisual(gate, GateStyle.FrontDoor, new Vector2(gate.Position, bottom), new Rect2(-20, -24, 40, 24), new Vector2(-24, -28));
                break;
            case GateSide.West:
                AddGateVisual(gate, GateStyle.SideDoor, new Vector2(0, gate.Position + 10), new Rect2(2, -56, 14, 56), new Vector2(0, -76));
                break;
            default:
                AddGateVisual(gate, GateStyle.SideDoor, new Vector2(Zone.Width, gate.Position + 10), new Rect2(-16, -56, 14, 56), new Vector2(-22, -76), true);
                break;
        }
    }

    private void PaintRoom(DrawLayer layer)
    {
        float width = Zone.Width;
        float depth = Zone.Floor.End.Y + 4 - ZoneInfo.FloorTop;
        layer.DrawTextureRect(ArtLibrary.Wall(Zone.RoomType, Zone.Seed), new Rect2(0, 0, width, ZoneInfo.WallHeight), true);
        layer.DrawTextureRect(ArtLibrary.Floor(Zone.RoomType, Zone.Seed), new Rect2(0, ZoneInfo.FloorTop, width, depth), true);
        layer.DrawRect(new Rect2(0, ZoneInfo.FloorTop, width, 10), new Color(0, 0, 0, 0.28f));
        layer.DrawRect(new Rect2(0, ZoneInfo.FloorTop, width, 14), new Color(0, 0, 0, 0.12f));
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
