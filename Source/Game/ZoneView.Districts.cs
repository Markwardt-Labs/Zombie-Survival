namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly Dictionary<int, Node2D> rubbleNodes = [];

    private readonly List<(Node2D Node, GateInfo Gate)> hiddenGates = [];

    /// <summary>Removes the picture of a cleared heap of rubble.</summary>
    public void RemoveRubble(int id)
    {
        if (rubbleNodes.Remove(id, out Node2D? node))
        {
            node.QueueFree();
        }
    }

    private void UpdateAccess()
    {
        hiddenGates.RemoveAll(h => !IsInstanceValid(h.Node));
        foreach ((Node2D node, GateInfo gate) in hiddenGates)
        {
            node.Visible = !world.GateHidden(gate);
        }
    }

    private void AddAccessGate(GateInfo gate, Node2D items)
    {
        int seed = (world.City.Seed * 31) + (gate.Id / 2);
        bool tunnel = Zone.Kind == ZoneKind.Tunnel;
        if (gate.Kind == GateKind.RubbleEdge)
        {
            AddRubbleEdge(gate, items, seed);
            return;
        }

        AccessPlacement placement = tunnel
            ? gate.Side == GateSide.North ? AccessPlacement.TunnelBack : AccessPlacement.TunnelFront
            : gate.Side == GateSide.North ? AccessPlacement.StreetNorth : AccessPlacement.StreetSouth;
        float y = placement switch
        {
            AccessPlacement.StreetNorth => CityMap.BaseY + 21f,
            AccessPlacement.StreetSouth => CityMap.FloorBottom - 10f,
            AccessPlacement.TunnelBack => Zone.Floor.Position.Y + 2f,
            _ => Zone.Floor.End.Y,
        };
        AccessGateVisual ground = new(gate.Kind, placement, false) { Position = new Vector2(gate.Position, y), OnQuay = !tunnel && Zone.District == District.Waterfront };
        items.AddChild(ground);
        AccessGateVisual stand = new(gate.Kind, placement, true) { Position = new Vector2(gate.Position, y + 20f) };
        items.AddChild(stand);
        if (gate.Kind == GateKind.Catacomb && !tunnel)
        {
            hiddenGates.Add((ground, gate));
            hiddenGates.Add((stand, gate));
            ground.Visible = !world.GateHidden(gate);
            stand.Visible = ground.Visible;
        }
    }

    private void AddRubbleEdge(GateInfo gate, Node2D items, int seed)
    {
        if (gate.Side == GateSide.North)
        {
            AddSprite(ArtLibrary.AlleyNorth(seed), new Vector2(gate.Position, CityMap.BaseY), false, items);
        }
        else
        {
            AddSprite(ArtLibrary.FenceGapAlley(seed, BarrierAt(Zone, gate.Position)), new Vector2(gate.Position, fenceFoot), false, items);
        }
    }

    /// <summary>Hangs the sign board of a building over a ladder that crosses it, so the name stays readable: the part of the facade picture that holds the sign is drawn again just above the ladder.</summary>
    private void AddSignOverLadder(BuildingInfo building, float ladderX, Node2D items)
    {
        FacadeInfo facade = ArtLibrary.Facade(building);
        Rect2I sign = facade.SignArea;
        float left = building.CenterX - (facade.Width / 2f) + sign.Position.X;
        if (sign.Size.X <= 0 || ladderX + InteriorGenerator.LadderHalfWidth < left || ladderX - InteriorGenerator.LadderHalfWidth > left + sign.Size.X)
        {
            return;
        }

        AtlasTexture patch = new() { Atlas = facade.Texture, Region = new Rect2(sign.Position, sign.Size) };
        Sprite2D cover = AddSprite(patch, new Vector2(left + (sign.Size.X / 2f), CityMap.BaseY + 1), false, items);
        cover.Position = new Vector2(-(sign.Size.X / 2f), sign.Position.Y - facade.Height - 1);
    }

    private void AddRubble(Node2D items, Func<float, bool> inside)
    {
        foreach (RubbleSite site in world.City.Rubble.Where(r => r.Zone == Zone.Id && inside(r.X) && !world.RubbleCleared(r.Id)))
        {
            if (rubbleNodes.ContainsKey(site.Id))
            {
                continue;
            }

            Node2D holder = new() { Position = new Vector2(site.X, CityMap.FloorBottom - 2) };
            holder.AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(130), Position = new Vector2(0, -2), ZIndex = -1, Modulate = new Color(1, 1, 1, 0.8f) });
            Texture2D texture = ArtLibrary.StreetProp("rubble_heap", site.Id);
            holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-(texture.GetWidth() / 2), -texture.GetHeight()), FlipH = site.Id % 2 == 1 });
            items.AddChild(holder);
            rubbleNodes[site.Id] = holder;
        }
    }

    private void PaintDistrictGround(DrawLayer layer, int index, float x0, float x1)
    {
        float baseY = CityMap.BaseY;
        float width = x1 - x0;
        SeededRandom random = SeededRandom.From(Zone.Seed, 12, index);
        switch (Zone.District)
        {
            case District.Downtown:
                layer.DrawRect(new Rect2(x0, baseY + 36, width, 130), new Color(0.04f, 0.05f, 0.08f, 0.18f));
                for (int i = 0; i < 26; i++)
                {
                    float x = random.Range(x0, x1);
                    float y = random.Range(baseY + 52f, baseY + 140f);
                    layer.DrawRect(new Rect2(x, y, random.Range(4f, 12f), random.Range(1f, 2f)), new Color(0.05f, 0.05f, 0.06f, 0.5f));
                }

                break;
            case District.Medical:
                layer.DrawRect(new Rect2(x0, baseY + 30, width, 130), new Color(0.3f, 0.26f, 0.22f, 0.14f));
                for (int i = 0; i < 70; i++)
                {
                    float x = random.Range(x0, x1);
                    float y = random.Range(baseY + 6f, baseY + 148f);
                    float shade = random.Range(0.25f, 0.6f);
                    layer.DrawRect(new Rect2(x, y, random.Range(2f, 7f), random.Range(1f, 4f)), new Color(shade, shade * 0.95f, shade * 0.9f));
                }

                for (int i = 0; i < 9; i++)
                {
                    Vector2 from = new(random.Range(x0, x1), random.Range(baseY + 52f, baseY + 110f));
                    Vector2 to = from;
                    for (int s = 0; s < 4; s++)
                    {
                        Vector2 next = to + new Vector2(random.Range(-10f, 22f), random.Range(-6f, 8f));
                        layer.DrawLine(to, next, new Color(0.05f, 0.04f, 0.05f, 0.85f), 1f);
                        to = next;
                    }
                }

                break;
            case District.Military:
                layer.DrawRect(new Rect2(x0, baseY + 40, width, 120), new Color(0.2f, 0.26f, 0.12f, 0.12f));
                for (float x = x0 - (x0 % 96f); x < x1; x += 96f)
                {
                    layer.DrawRect(new Rect2(x, baseY + 56, 40, 3), new Color(0.78f, 0.64f, 0.16f, 0.7f));
                    layer.DrawRect(new Rect2(x + 48, baseY + 56, 40, 3), new Color(0.12f, 0.12f, 0.14f, 0.8f));
                }

                break;
            case District.Industrial:
                layer.DrawRect(new Rect2(x0, baseY + 36, width, 130), new Color(0.25f, 0.18f, 0.1f, 0.14f));
                for (int i = 0; i < 12; i++)
                {
                    float x = random.Range(x0, x1);
                    float y = random.Range(baseY + 60f, baseY + 140f);
                    float w = random.Range(14f, 40f);
                    layer.DrawRect(new Rect2(x, y, w, random.Range(2f, 5f)), new Color(0.03f, 0.03f, 0.04f, 0.55f));
                }

                Fade(layer, x0, 100, width, 60, 0.35f, 0f);
                break;
            case District.Waterfront:
                PaintFlood(layer, x0, x1);
                break;
            case District.OldTown:
                PaintCobbles(layer, x0, x1);
                break;
        }
    }

    private void PaintFlood(DrawLayer layer, float x0, float x1)
    {
        float baseY = CityMap.BaseY;
        float top = baseY + 100f;
        for (float x = x0; x < x1; x += 4f)
        {
            float wave = top + (MathF.Sin(x * 0.05f) * 3f) + (MathF.Sin(x * 0.013f + Zone.Seed) * 5f);
            layer.DrawRect(new Rect2(x, wave, 4, baseY + 150f - wave), new Color(0.08f, 0.15f, 0.22f, 0.86f));
            layer.DrawRect(new Rect2(x, wave, 4, 1), new Color(0.5f, 0.64f, 0.74f, 0.7f));
            if (((int)(x / 4f) + Zone.Seed) % 7 == 0)
            {
                layer.DrawRect(new Rect2(x, wave + 6f + (((int)x / 4) % 4 * 5f), 9, 1), new Color(0.5f, 0.64f, 0.74f, 0.4f));
            }
        }
    }

    private void PaintCobbles(DrawLayer layer, float x0, float x1)
    {
        float baseY = CityMap.BaseY;
        for (float y = baseY + 49f; y < baseY + 111f; y += 6f)
        {
            int row = (int)((y - baseY) / 6f);
            for (float x = x0 - (x0 % 8f) + ((row % 2) * 4f); x < x1; x += 8f)
            {
                int hash = ((int)(x / 8f) * 73856093) ^ (row * 19349663) ^ Zone.Seed;
                float shade = 0.3f + (((hash >> 3) & 15) / 15f * 0.14f);
                layer.DrawRect(new Rect2(x, y, 7f, 5f), new Color(shade, shade * 0.97f, shade * 0.9f));
                layer.DrawRect(new Rect2(x, y, 7f, 1f), new Color(shade + 0.1f, shade + 0.09f, shade + 0.07f, 0.8f));
            }
        }
    }
}
