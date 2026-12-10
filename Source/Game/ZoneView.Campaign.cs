namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private static readonly Color rustTint = new(0.84f, 0.68f, 0.54f);

    private static readonly Color weatheredTint = new(0.88f, 0.85f, 0.8f);

    private readonly List<HomeFront> careLights = [];

    private readonly List<Node2D> memorialNodes = [];

    private string memorialKey = string.Empty;

    /// <summary>Gets or sets whether the changes of the campaign are left off, so an automated run can measure what they cost.</summary>
    public static bool CampaignLookOff { get; set; }

    /// <summary>Gets how many memorials stand in the zone.</summary>
    public int MemorialCount
        => memorialNodes.Count(n => IsInstanceValid(n) && !n.IsQueuedForDeletion());

    /// <summary>Returns how many pieces of campaign dressing the front of a building carries, or zero when its chunk is not built.</summary>
    public int CarePiecesOf(int building)
        => facadeMarks.TryGetValue(building, out FacadeMarkSlot? slot) && IsInstanceValid(slot.Care) ? slot.Care.GetChildCount() : 0;

    /// <summary>Redraws what the days and the campaign changed in this zone: the fronts, the litter and weeds on the ground, the rust on the vehicles and the memorials. Only what changed is redone.</summary>
    public void RefreshCampaignLook()
    {
        if (world.Campaign == null || CampaignLookOff)
        {
            return;
        }

        RefreshMemorials();
        if (Zone.Kind != ZoneKind.Street)
        {
            return;
        }

        foreach (FacadeMarkSlot slot in facadeMarks.Values)
        {
            DressFront(slot);
        }

        RefreshHomecoming();
        foreach ((int index, StreetChunk chunk) in chunks)
        {
            DressGround(index, chunk);
            DressVehicles(chunk);
        }
    }

    private void DressChunkForCampaign(int index, StreetChunk chunk)
    {
        if (world.Campaign == null || CampaignLookOff)
        {
            return;
        }

        foreach (int building in chunk.Marked)
        {
            DressFront(facadeMarks[building]);
        }

        RefreshHomecoming();

        DressGround(index, chunk);
        DressVehicles(chunk);
    }

    private void DressFront(FacadeMarkSlot slot)
    {
        if (!IsInstanceValid(slot.Care))
        {
            return;
        }

        FrontCare care = world.CareOf(slot.Building);
        FrontDressing dressing = CampaignLookRules.Dressing(world.Seed, slot.Building.Id, world.DayNumber, care);
        if (world.HasFamily(slot.Building.Id))
        {
            // Whoever was looked for here is not looked for any more.
            dressing = dressing with { Missing = 0 };
        }
        if (dressing == slot.Dressed)
        {
            return;
        }

        slot.Dressed = dressing;
        foreach (Node child in slot.Care.GetChildren())
        {
            slot.Care.RemoveChild(child);
            child.QueueFree();
        }

        careLights.RemoveAll(l => !IsInstanceValid(l) || l.IsQueuedForDeletion());
        // Walls nobody looks after weather and darken; the tint is on the picture only, not on what hangs on it.
        if (slot.Care.GetParent() is CanvasItem picture)
        {
            bool looked = care == FrontCare.None || CampaignLookRules.Tended(care);
            picture.SelfModulate = looked ? Colors.White : Colors.White.Lerp(weatheredTint, CampaignLookRules.Grit(world.DayNumber));
        }

        PaintFront(slot.Care, slot.Building, slot.Facade, dressing);
    }

    private void PaintFront(Node2D holder, BuildingInfo building, FacadeInfo facade, FrontDressing look)
    {
        Rect2I door = facade.DoorOpening;
        int width = facade.Width;
        int height = facade.Height;
        int seed = Math.Abs(building.Seed);
        bool right = (building.Seed & 1) == 0;
        List<FacadeOpening> windows = [.. facade.Openings.Where(o => !o.Barred && o.Width >= 8 && o.Height >= 8)];
        List<FacadeOpening> upper = [.. windows.Where(o => o.Floor > 0)];
        FacadeOpening? boarded = PickWindow(facade, building.Seed + 5);
        FacadeOpening? cracked = PickWindow(facade, building.Seed);
        List<FacadeOpening> breakable = [.. windows.Where(o => o != boarded && o != cracked && !o.Broken)];
        void Add(string key, int x, int y, bool flip = false)
            => holder.AddChild(new Sprite2D { Texture = CampaignArt.Texture(key), Centered = false, Position = new Vector2(x, y), FlipH = flip });
        int Beside(int pieceWidth, bool preferRight, int gap)
            => WorldMarkRules.BesideDoor(door.Position.X, door.End.X, width, pieceWidth, preferRight, gap);
        void AtFoot(string key, bool preferRight, int gap)
        {
            Texture2D texture = CampaignArt.Texture(key);
            Add(key, Beside(texture.GetWidth(), preferRight, gap), height - texture.GetHeight());
        }

        for (int i = 0; i < look.Stains; i++)
        {
            int x = ((seed / 5) + (i * ((width / 3) + 17))) % Math.Max(1, width - 34);
            if (x + 34 > door.Position.X && x < door.End.X)
            {
                x = i % 2 == 0 ? Math.Max(0, door.Position.X - 36) : Math.Min(Math.Max(0, width - 34), door.End.X + 2);
            }

            Add(CampaignArt.Stain(seed + i), x, height - 22 - (i == 2 ? height / 4 : 0), i % 2 == 1);
        }

        // Rust runs from under a window, so it never hangs in the air above a low roof.
        for (int i = 0; i < Math.Min(look.Rust, windows.Count); i++)
        {
            FacadeOpening window = windows[((seed / 3) + (i * 3) + 2) % windows.Count];
            Add(CampaignArt.Rust(seed + i), Math.Clamp(window.CenterX + (window.Width / 2) - 5, 0, width - 7), Math.Min(height - 36, window.Top + window.Height - 2));
        }

        for (int i = 0; i < Math.Min(look.Grime, windows.Count); i++)
        {
            FacadeOpening window = windows[(seed + (i * 5)) % windows.Count];
            string key = CampaignArt.Grime(seed + i, window.Width);
            Add(key, window.CenterX - (CampaignArt.Texture(key).GetWidth() / 2), window.Top + window.Height);
        }

        for (int i = 0; i < Math.Min(look.Smashed, breakable.Count); i++)
        {
            FacadeOpening window = breakable[((seed / 7) + (i * 3)) % breakable.Count];
            string key = CampaignArt.Smashed(seed + i, window.Width, window.Height);
            Add(key, window.CenterX - (CampaignArt.Texture(key).GetWidth() / 2), window.Top);
        }

        for (int i = 0; i < Math.Min(look.Sprouts, windows.Count); i++)
        {
            FacadeOpening window = windows[((seed / 17) + (i * 7) + 1) % windows.Count];
            Rect2I sprout = new(window.CenterX - 8, window.Top + window.Height - 6, 16, 15);
            if (!sprout.Intersects(facade.SignArea))
            {
                Add(CampaignArt.Sprout(seed + i), sprout.Position.X, sprout.Position.Y);
            }
        }

        if (look.Vines > 0)
        {
            bool atRight = ((seed >> 1) & 1) == 0;
            int size = look.Vines;
            Texture2D vine = CampaignArt.Texture(CampaignArt.Vine(seed, size));
            // The vine stops below the top of the wall it climbs.
            int wall = height;
            for (int x = 4; x < vine.GetWidth() - 4 && facade.Roof is { } line; x++)
            {
                wall = Math.Min(wall, height - line.TopAt(atRight ? width - vine.GetWidth() + x : x));
            }

            while (size > 1 && vine.GetHeight() > wall)
            {
                vine = CampaignArt.Texture(CampaignArt.Vine(seed, --size));
            }

            if (vine.GetHeight() <= wall)
            {
                Add(CampaignArt.Vine(seed, size), atRight ? width - vine.GetWidth() : 0, height - vine.GetHeight(), atRight);
            }
        }

        for (int i = 0; i < look.Weeds; i++)
        {
            int x = ((seed / 3) + (i * (width / 3)) + (i * 11)) % Math.Max(1, width - 14);
            if (x + 14 > door.Position.X - 2 && x < door.End.X + 2)
            {
                x = i % 2 == 0 ? Math.Max(0, door.Position.X - 17) : Math.Min(width - 14, door.End.X + 3);
            }

            Add(CampaignArt.Weeds(seed + i), x, height - 10);
        }

        if (look.Missing > 0)
        {
            int x = Beside(11, !right, 4);
            int away = x < door.Position.X ? -1 : 1;
            for (int i = 0; i < look.Missing; i++)
            {
                int at = Math.Clamp(x + (away * i * 13), 1, width - 12);
                Add(CampaignArt.Missing(seed + i, look.Faded), at, door.Position.Y + 3 + ((i % 2) * 4));
            }
        }

        for (int i = 0; i < look.Gore; i++)
        {
            int x = (i % 2 == 0 ? door.Position.X - 13 - (i * 6) : door.End.X + 2 + (i * 5));
            Add(CampaignArt.Gore(seed + i), Math.Clamp(x, 0, width - 11), Math.Min(height - 16, door.Position.Y + 9 + ((i * 11) % 18)), i % 2 == 1);
        }

        for (int i = 0; i < look.Rags; i++)
        {
            if (upper.Count > 0)
            {
                FacadeOpening window = upper[((seed / 5) + (i * 2)) % upper.Count];
                Add(CampaignArt.Rags(seed + i), window.CenterX - 7, window.Top + window.Height - 3);
            }
            else
            {
                Add(CampaignArt.Rags(seed + i), Math.Clamp(door.Position.X + (i * (door.Size.X / 2)) - 4, 0, width - 14), Math.Max(0, door.Position.Y - 8));
            }
        }

        if (look.Nest)
        {
            FacadeOpening? at = upper.Count > 0 ? upper[(seed / 11) % upper.Count] : null;
            int x = at == null ? (right ? width - 34 : 4) : at.CenterX + (at.Width / 2) - 16;
            int y = at == null ? Math.Max(0, door.Position.Y - 30) : at.Top - 8;
            Add(CampaignArt.Nest(seed), Math.Clamp(x, 0, width - 30), Math.Max(0, y));
        }

        if (look.Barricade)
        {
            AtFoot(CampaignArt.Heap(seed), !right, 2);
        }

        if (look.Planter)
        {
            AtFoot(CampaignArt.Planter(seed), right, 4);
        }

        if (look.Broom)
        {
            AtFoot(CampaignArt.Broom(), right, 20);
        }

        if (look.WindowBox)
        {
            List<FacadeOpening> low = [.. windows.Where(o => o.Floor == 0 && !o.Shop)];
            low = low.Count > 0 ? low : upper;
            if (low.Count > 0)
            {
                FacadeOpening window = low[(seed / 13) % low.Count];
                string key = CampaignArt.WindowBox(seed, window.Width + 4);
                Add(key, window.CenterX - (CampaignArt.Texture(key).GetWidth() / 2), window.Top + window.Height - 5);
            }
        }

        if (look.Laundry)
        {
            string key = CampaignArt.Washing(seed, width - 20);
            int line = CampaignArt.Texture(key).GetWidth();
            int x = right ? Math.Max(0, width - line - 4) : 4;
            int wanted = upper.Count > 0 ? upper.Max(o => o.Top + o.Height) - 4 : door.Position.Y - 22;
            wanted = Math.Clamp(wanted, 2, Math.Max(2, door.Position.Y - 18));
            // Washing never hangs across the name of a shop: it goes under the sign, or over it, or stays indoors.
            Rect2I sign = facade.SignArea;
            foreach (int y in new[] { wanted, sign.End.Y + 1, sign.Position.Y - 19 })
            {
                if (y >= 2 && y <= door.Position.Y - 10 && !new Rect2I(x, y, line, 18).Intersects(sign))
                {
                    Add(key, x, y);
                    break;
                }
            }
        }

        if (look.Lantern)
        {
            Texture2D lamp = SocialArt.Texture(SocialArt.HomeLamp());
            int x = Beside(lamp.GetWidth(), !right, 6);
            HomeFront light = new();
            holder.AddChild(light);
            light.AddPiece(lamp, new Vector2(x, door.Position.Y + 2));
            light.AddLight(SocialArt.Texture(SocialArt.HomeHalo()), new Vector2(x + (lamp.GetWidth() / 2), door.Position.Y + 8), new Vector2(54f, 54f));
            careLights.Add(light);
        }
    }

    // Leaves, scraps, weeds and moss gather on the ground as the days pass, but not where somebody sweeps; dead inside a building leave drag marks at its door. The positions are drawn from one fixed sequence, so a later day only adds to an earlier one.
    private void DressGround(int index, StreetChunk chunk)
    {
        int stage = CampaignLookRules.DecayStage(world.DayNumber);
        (float x0, float x1) = StreetChunking.Span(index, Zone.Width);
        List<(float From, float To)> swept = [];
        List<(float X, int Look)> drags = [];
        foreach (BuildingInfo building in world.City.Buildings)
        {
            if (building.Street != Zone.Id || building.IsManor || building.CenterX + (building.Width / 2f) < x0 || building.CenterX - (building.Width / 2f) > x1)
            {
                continue;
            }

            FrontCare care = world.CareOf(building);
            if (CampaignLookRules.Tended(care))
            {
                swept.Add(care == FrontCare.Recovering ? (building.DoorX - 40f, building.DoorX + 40f) : (building.CenterX - (building.Width / 2f), building.CenterX + (building.Width / 2f)));
            }
            else if (stage >= 1 && care is FrontCare.Infested or FrontCare.Horde && StreetChunking.IndexOf(building.DoorX, Zone.Width) == index)
            {
                drags.Add((building.DoorX, building.Seed));
            }
        }

        string key = $"{stage}|{string.Join(';', swept)}|{drags.Count}";
        if (key == chunk.DecayKey)
        {
            return;
        }

        chunk.DecayKey = key;
        chunk.Swept = swept;
        chunk.Drags = drags;
        chunk.Stage = stage;
        if (chunk.Decay == null)
        {
            chunk.Decay = new DrawLayer(layer => PaintDecay(layer, index, chunk), 0);
            chunk.Ground.AddChild(chunk.Decay);
        }
        else
        {
            chunk.Decay.QueueRedraw();
        }
    }

    private void PaintDecay(DrawLayer layer, int index, StreetChunk chunk)
    {
        int stage = chunk.Stage;
        if (stage <= 0)
        {
            return;
        }

        (float x0, float x1) = StreetChunking.Span(index, Zone.Width);
        float width = x1 - x0;
        float baseY = CityMap.BaseY;
        void Scatter(int salt, float spacing, int fromStage, float low, float high, Func<int, string> art)
        {
            if (stage < fromStage)
            {
                return;
            }

            SeededRandom random = SeededRandom.From(Zone.Seed, 9100 + salt, index);
            int most = (int)(width / spacing);
            int count = most * (stage - fromStage + 1) / (5 - fromStage);
            for (int i = 0; i < count; i++)
            {
                float x = random.Range(x0 + 6f, x1 - 6f);
                float y = baseY + random.Range(low, high);
                int look = random.Int(0, 6);
                if (y < baseY + 56f && chunk.Swept.Any(s => x >= s.From && x <= s.To))
                {
                    continue;
                }

                Texture2D texture = CampaignArt.GroundTexture(art(look));
                layer.DrawTexture(texture, new Vector2(MathF.Round(x - (texture.GetWidth() / 2f)), MathF.Round(y - (texture.GetHeight() / 2f))));
            }
        }

        // Moss in the damp road, leaves drifted against the walls and curbs, tufts in the cracks and litter everywhere.
        Scatter(1, 110f, 3, 54f, 110f, CampaignArt.Moss);
        Scatter(2, 34f, 1, 6f, 14f, CampaignArt.Leaves);
        Scatter(3, 44f, 1, 48f, 58f, CampaignArt.Leaves);
        Scatter(4, 60f, 2, 106f, 124f, CampaignArt.Leaves);
        Scatter(5, 90f, 1, 4f, 10f, CampaignArt.Weeds);
        Scatter(6, 70f, 2, 38f, 46f, CampaignArt.Weeds);
        Scatter(7, 90f, 3, 62f, 108f, CampaignArt.Weeds);
        Scatter(8, 80f, 2, 128f, 146f, CampaignArt.Weeds);
        Scatter(9, 66f, 1, 14f, 140f, CampaignArt.Scrap);
        foreach ((float x, int look) in chunk.Drags)
        {
            Texture2D drag = CampaignArt.GroundTexture(CampaignArt.Drag(look));
            layer.DrawTexture(drag, new Vector2(MathF.Round(x - 6f), baseY + 5f));
        }
    }

    // Parked and wrecked vehicles rust and gather dust, and grass comes up round their wheels.
    private void DressVehicles(StreetChunk chunk)
    {
        int day = world.DayNumber;
        int stage = CampaignLookRules.DecayStage(day);
        if (stage == chunk.VehicleStage)
        {
            return;
        }

        chunk.VehicleStage = stage;
        Color tint = Colors.White.Lerp(rustTint, CampaignLookRules.Grit(day));
        foreach ((Sprite2D sprite, StreetProp prop) in chunk.Vehicles)
        {
            if (!IsInstanceValid(sprite))
            {
                continue;
            }

            sprite.SelfModulate = tint;
            Node holder = sprite.GetParent();
            foreach (Node old in holder.GetChildren().Where(c => c.HasMeta("overgrown")))
            {
                old.QueueFree();
            }

            if (stage < 2)
            {
                continue;
            }

            float half = StreetPropCatalog.Get(prop.Id).FootWidth / 2f;
            for (int i = 0; i < stage - 1; i++)
            {
                float x = (i % 2 == 0 ? -1f : 1f) * (half - 4f - (i / 2 * 11f));
                Sprite2D tuft = new() { Texture = CampaignArt.Texture(CampaignArt.Weeds(prop.Seed + i)), Position = new Vector2(MathF.Round(x), -4f) };
                tuft.SetMeta("overgrown", true);
                holder.AddChild(tuft);
            }
        }
    }

    // A board with the name stands where someone of the group died, with a candle that glows at night.
    private void RefreshMemorials()
    {
        if (world.Campaign == null)
        {
            return;
        }

        List<MemorialData> here = [.. world.Campaign.Memorials.Where(m => m.Zone == Zone.Id)];
        string key = string.Join(';', here.Select(m => $"{m.X:0}|{m.Y:0}|{m.Name}"));
        if (key == memorialKey)
        {
            return;
        }

        memorialKey = key;
        foreach (Node2D node in memorialNodes)
        {
            if (IsInstanceValid(node))
            {
                node.QueueFree();
            }
        }

        memorialNodes.Clear();
        careLights.RemoveAll(l => !IsInstanceValid(l) || l.IsQueuedForDeletion());
        List<(float From, float To)> covered = MemorialCover();
        float yardY = here.Count > 0 ? here[0].Y : 0f;
        foreach (MemorialSpot spot in CampaignLookRules.Spots(here.Select(m => (m.X, m.Name))))
        {
            float x = CampaignLookRules.ClearSpot(spot.X, 18f, covered, 24f, Math.Max(24f, Zone.Width - 24f));
            covered.Add((x - 18f, x + 18f));
            float y = Zone.Kind switch
            {
                ZoneKind.Street => CityMap.BaseY + 12f,
                ZoneKind.Yard => Math.Clamp(yardY, Zone.Floor.Position.Y + 8f, Zone.Floor.End.Y - 8f),
                _ => Zone.Floor.Position.Y + 8f,
            };
            Texture2D board = CampaignArt.Texture(CampaignArt.Memorial(spot.Name));
            Node2D holder = new() { Position = new Vector2(MathF.Round(x), MathF.Round(y)) };
            holder.AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(16), Position = new Vector2(0f, -1f), ZIndex = -1, Modulate = new Color(1f, 1f, 1f, 0.7f) });
            HomeFront candle = new();
            holder.AddChild(candle);
            candle.AddPiece(board, new Vector2(-(board.GetWidth() / 2), -board.GetHeight() + 1));
            candle.AddLight(SocialArt.Texture(SocialArt.HomeHalo()), new Vector2(-(board.GetWidth() / 2) + 3, -6f), new Vector2(26f, 26f));
            careLights.Add(candle);
            Entities.AddChild(holder);
            memorialNodes.Add(holder);
        }
    }

    // The stretches of a street a memorial at the wall would be hidden in or in the way of: doors, ladders and alleys of the wall side, and the props standing close in front.
    private List<(float From, float To)> MemorialCover()
    {
        List<(float From, float To)> covered = [];
        if (Zone.Kind != ZoneKind.Street)
        {
            return covered;
        }

        covered.AddRange(Zone.Gates.Where(g => g.Side != GateSide.South).Select(g => (g.Position - 20f, g.Position + 20f)));
        foreach (StreetProp prop in Zone.StreetProps)
        {
            if (prop.Position.Y > CityMap.LaneY - 12f)
            {
                continue;
            }

            // Bushes and canopies reach past their foot.
            float half = (Math.Max(18, StreetPropCatalog.Get(prop.Id).FootWidth) / 2f) + 6f;
            covered.Add((prop.Position.X - half, prop.Position.X + half));
        }

        // Foraging spots such as berry bushes stand in the way too.
        covered.AddRange(world.ForageSites.Where(s => s.Zone == Zone.Id && s.Position.Y <= CityMap.LaneY - 12f).Select(s => (s.Position.X - 18f, s.Position.X + 18f)));
        return covered;
    }
}
