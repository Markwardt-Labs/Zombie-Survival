namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private static readonly StringName homecomingName = "Homecoming";

    private static readonly StringName homeWindowsName = "HomeWindows";

    private readonly Dictionary<int, ReturneeActor> returnees = [];

    /// <summary>Gets the people who came home and work outside their building in this zone.</summary>
    public IReadOnlyCollection<ReturneeActor> Returnees => returnees.Values;

    /// <summary>Returns how many things of a returned family the front of a building carries, or zero when its chunk is not built.</summary>
    public int HomecomingPiecesOf(int building)
        => facadeMarks.TryGetValue(building, out FacadeMarkSlot? slot) && IsInstanceValid(slot.Holder) && slot.Holder.GetNodeOrNull(homecomingName.ToString()) is { } node && !node.IsQueuedForDeletion() ? node.GetChildCount() : 0;

    /// <summary>Returns how many mended windows a family has hung with curtains on a building, or zero when its chunk is not built.</summary>
    public int HomeWindowsOf(int building)
        => facadeMarks.TryGetValue(building, out FacadeMarkSlot? slot) && IsInstanceValid(slot.Holder) && slot.Holder.GetParent().GetNodeOrNull(homeWindowsName.ToString()) is { } node && !node.IsQueuedForDeletion() ? node.GetChildCount() : 0;

    // Bunting, painted sheets, flowers and loaded carts on the fronts people have come back to, and somebody at work before some of them.
    private void RefreshHomecoming()
    {
        int stage = world.HomecomingStage;
        foreach (FacadeMarkSlot slot in facadeMarks.Values)
        {
            if (!IsInstanceValid(slot.Holder))
            {
                continue;
            }

            int shownStage = world.HomecomingStageOf(slot.Building, stage);
            Node? existing = slot.Holder.GetNodeOrNull(homecomingName.ToString());
            if (shownStage == slot.Homecoming && (existing != null) == (shownStage > 0))
            {
                continue;
            }

            slot.Homecoming = shownStage;
            if (existing != null)
            {
                // Taken out at once, so the new things can have the same name.
                slot.Holder.RemoveChild(existing);
                existing.QueueFree();
            }

            Node facadeNode = slot.Holder.GetParent();
            if (facadeNode.GetNodeOrNull(homeWindowsName.ToString()) is { } panes)
            {
                facadeNode.RemoveChild(panes);
                panes.QueueFree();
            }

            if (returnees.Remove(slot.Building.Id, out ReturneeActor? old))
            {
                old.QueueFree();
            }

            if (shownStage <= 0)
            {
                continue;
            }

            Node2D holder = new() { Name = homecomingName };
            slot.Holder.AddChild(holder);
            AddHomecomingPieces(holder, slot.Building, slot.Facade, shownStage);
            AddHomeWindows(facadeNode, slot.Building, slot.Facade, shownStage);
            if (HomecomingRules.Outdoors(world.Seed, slot.Building.Id, shownStage) && ReturneeSpot(slot.Building) is { } spot)
            {
                ReturneeActor actor = new(world, Zone.Id, slot.Building.Id, spot);
                returnees[slot.Building.Id] = actor;
                Entities.AddChild(actor);
            }
        }
    }

    private void AddHomecomingPieces(Node2D holder, BuildingInfo building, FacadeInfo facade, int stage)
    {
        int seed = world.Seed;
        Rect2I door = facade.DoorOpening;
        Rect2I sign = facade.SignArea;
        int width = facade.Width;
        int height = facade.Height;
        bool left = (building.Seed & 1) == 0;
        int look = Math.Abs(building.Seed);
        List<Rect2I> used = [];
        void Add(Texture2D texture, int x, int y)
        {
            used.Add(new Rect2I(x, y, texture.GetWidth(), texture.GetHeight()));
            holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(x, y) });
        }

        bool Free(Rect2I area)
            => area.Position.X >= 0 && area.End.X <= width && area.Position.Y >= 0 && !area.Intersects(sign) && !used.Any(u => u.Intersects(area));

        // Standing things go along the foot of the wall, outward from the door: first on the side the broom and the pot of greens leave free.
        void AtFoot(Texture2D texture)
        {
            foreach ((bool toLeft, int start) in new[] { (left, 5), (!left, 42) })
            {
                for (int gap = start; gap < width; gap += 6)
                {
                    int x = toLeft ? door.Position.X - gap - texture.GetWidth() : door.End.X + gap;
                    Rect2I area = new(x, height - texture.GetHeight(), texture.GetWidth(), texture.GetHeight());
                    if (Free(area))
                    {
                        Add(texture, area.Position.X, area.Position.Y);
                        return;
                    }
                }
            }
        }

        if (HomecomingRules.Bunting(seed, building.Id, stage))
        {
            Texture2D bunting = HomecomingArt.Bunting(look, width - 8);
            int x = (width - bunting.GetWidth()) / 2;
            int y = Math.Max(2, door.Position.Y - 24);
            if (new Rect2I(x, y, bunting.GetWidth(), bunting.GetHeight()).Intersects(sign))
            {
                y = Math.Min(door.Position.Y - 6, sign.End.Y + 1);
            }

            Add(bunting, x, y);
            used.Clear();
        }

        foreach (HomecomingPiece piece in HomecomingRules.Pieces(seed, building.Id, stage))
        {
            Texture2D texture = HomecomingArt.Texture(piece, look);
            switch (piece)
            {
                case HomecomingPiece.Wreath:
                    Add(texture, door.GetCenter().X - (texture.GetWidth() / 2), Math.Max(0, door.Position.Y - 5));
                    break;
                case HomecomingPiece.Banner:
                    HangBanner(texture);
                    break;
                case HomecomingPiece.Drawings:
                    int beside = WorldMarkRules.BesideDoor(door.Position.X, door.End.X, width, texture.GetWidth(), !left, 5);
                    Add(texture, beside, height - texture.GetHeight() - 4);
                    break;
                default:
                    AtFoot(texture);
                    break;
            }
        }

        // The sheet hangs from the sill of an upper window, or from the wall above the door where there is none.
        void HangBanner(Texture2D texture)
        {
            List<FacadeOpening> upper = [.. facade.Openings.Where(o => o.Floor > 0 && !o.Barred && o.Width >= 8)];
            for (int i = 0; i < upper.Count; i++)
            {
                FacadeOpening window = upper[(look + i) % upper.Count];
                Rect2I area = new(window.CenterX - (texture.GetWidth() / 2), window.Top + window.Height - 2, texture.GetWidth(), texture.GetHeight());
                if (area.End.Y <= door.Position.Y + 4 && Free(area))
                {
                    Add(texture, area.Position.X, area.Position.Y);
                    return;
                }
            }

            int x = WorldMarkRules.BesideDoor(door.Position.X, door.End.X, width, texture.GetWidth(), left, 8);
            Rect2I wall = new(x, door.Position.Y - 6, texture.GetWidth(), texture.GetHeight());
            if (Free(wall))
            {
                Add(texture, wall.Position.X, wall.Position.Y);
            }
        }
    }

    // Boards come down and panes go back in. They sit under every other child of the front, so the light of a lit window falls over them.
    private void AddHomeWindows(Node facadeNode, BuildingInfo building, FacadeInfo facade, int stage)
    {
        int count = HomecomingRules.Windows(world.Seed, building.Id, stage);
        List<FacadeOpening> windows = [.. facade.Openings.Where(o => !o.Shop && !o.Barred && o.Width is >= 8 and <= 44 && o.Height is >= 8 and <= 44)];
        if (count <= 0 || windows.Count == 0)
        {
            return;
        }

        Node2D holder = new() { Name = homeWindowsName };
        facadeNode.AddChild(holder);
        facadeNode.MoveChild(holder, 0);
        int look = Math.Abs(building.Seed);
        // A step that shares no factor with a small count spreads the mended ones over the front.
        int step = windows.Count % 5 == 0 ? 3 : 5;
        HashSet<int> done = [];
        for (int i = 0; i < windows.Count && done.Count < count; i++)
        {
            int index = (look + (i * step)) % windows.Count;
            if (!done.Add(index))
            {
                index = i;
                if (!done.Add(index))
                {
                    continue;
                }
            }

            FacadeOpening window = windows[index];
            Rect2I area = new(window.CenterX - (window.Width / 2), window.Top, window.Width, window.Height);
            if (area.Intersects(facade.SignArea))
            {
                continue;
            }

            bool flowers = (look + index) % 3 == 0 && window.Floor > 0;
            Texture2D texture = HomecomingArt.Window(look, window.Width, window.Height, flowers);
            holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(window.CenterX - (texture.GetWidth() / 2), window.Top) });
        }
    }

    // A clear stretch of pavement beside the door, close to the wall, or null where street furniture takes it all.
    private Vector2? ReturneeSpot(BuildingInfo building)
    {
        bool left = (building.Seed & 1) == 0;
        float y = CityMap.BaseY + 9f;
        foreach (float reach in new[] { 34f, 52f, 70f })
        {
            foreach (bool toLeft in new[] { !left, left })
            {
                float x = MathF.Round(building.DoorX + ((toLeft ? -1f : 1f) * ((building.DoorWidth / 2f) + reach)));
                if (x > 20f && x < Zone.Width - 20f && !Zone.StreetProps.Any(p => (Math.Abs(p.Position.X - x) < 26f && Math.Abs(p.Position.Y - y) < 22f) || HidesAt(p, x, y)) && !Zone.Gates.Any(g => g.Side == GateSide.North && Math.Abs(g.Position - x) < 30f))
                {
                    return new Vector2(x, y);
                }
            }
        }

        return null;
    }

    // A tall thing standing nearer the road, such as a tree or a van, would be drawn over the person.
    private static bool HidesAt(StreetProp prop, float x, float y)
    {
        StreetPropDef def = StreetPropCatalog.Get(prop.Id);
        return prop.Position.Y > y && prop.Position.Y - def.Height < y - 12f && Math.Abs(prop.Position.X - x) < (def.Width / 2f) + 8f;
    }
}
