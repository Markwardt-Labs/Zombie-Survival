namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly List<Sprite2D> stationSprites = [];

    private readonly List<(Sprite2D Sprite, SpecialPlan Plan)> stationWares = [];

    private readonly Dictionary<int, int> stationSoldOut = [];

    private readonly Dictionary<int, Sprite2D> stationCovers = [];

    private readonly Dictionary<int, (Sprite2D Sprite, string Key)> stationRegards = [];

    /// <summary>Gets what a keeper has set out beside them, for checks: an empty text for nothing.</summary>
    public string RegardShown(int speaker)
        => stationRegards.TryGetValue(speaker, out (Sprite2D Sprite, string Key) shown) && shown.Sprite.Visible ? shown.Key : string.Empty;

    /// <summary>Gets how many places show their work station in this room, for checks.</summary>
    public int StationCount => stationSprites.Count;

    /// <summary>Gets the sold out bits of the counter of a place, for checks.</summary>
    public int SoldOutShown(int speaker)
        => stationSoldOut.GetValueOrDefault(speaker);

    /// <summary>Takes goods whose deals are used up for the day off the counters, and puts them back with the new day. Cheap to call every second.</summary>
    public void RefreshStations()
    {
        foreach ((Sprite2D sprite, SpecialPlan plan) in stationWares)
        {
            int mask = PlaceWares.SoldOut(plan.Location.Service, key => world.Dialogue.Used(PlaceRules.UseKey(plan.Speaker, key), world.DayNumber));
            if (mask != stationSoldOut.GetValueOrDefault(plan.Speaker))
            {
                stationSoldOut[plan.Speaker] = mask;
                sprite.Texture = PlaceStationArt.Station(plan.Location.Service, mask);
            }

            RefreshRegard(plan, sprite);
        }
    }

    // The cloth over a closed service and the stool of what the keeper holds for the players.
    private void RefreshRegard(SpecialPlan plan, Sprite2D station)
    {
        bool lives = !world.NpcDead(NpcKeys.Of(NpcKind.Resident, plan.Location.Id));
        PlaceRegard regard = PlaceRegard.Of(
            plan.Location,
            world.DayNumber,
            world.Contracts.Level,
            world.Dialogue.Trust(plan.Speaker),
            world.Dialogue.Flags.Contains($"welcome.{plan.Speaker}"),
            world.Dialogue.Flags.Contains($"named.{plan.Speaker}"));
        if (stationCovers.TryGetValue(plan.Speaker, out Sprite2D? cover))
        {
            cover.Visible = regard.Closed;
        }

        if (stationRegards.TryGetValue(plan.Speaker, out (Sprite2D Sprite, string Key) shown))
        {
            shown.Sprite.Visible = lives && regard.SetsOut;
            if (shown.Sprite.Visible && shown.Key != regard.Key)
            {
                shown.Sprite.Texture = PlaceStationArt.Regard(regard);
                stationRegards[plan.Speaker] = (shown.Sprite, regard.Key);
            }
        }
    }

    // Puts the cloth on the station and a place for the stool beside the keeper, on the side away from any trestle, both hidden until wanted.
    private void AddRegard(SpecialPlan plan, Sprite2D station)
    {
        Sprite2D cover = new() { Texture = PlaceStationArt.Cover(station.Texture.GetWidth()), Centered = false, Position = station.Position, Visible = false, ZIndex = station.ZIndex };
        station.GetParent().AddChild(cover);
        stationCovers[plan.Speaker] = cover;

        float side = Zone.CanStandBody(plan.Position + new Vector2(34f, -6f)) ? -1f : 1f;
        Vector2 at = plan.Position + new Vector2(side * 36f, 4f);
        foreach (float step in new[] { 36f, 52f, -36f, -52f, 68f })
        {
            Vector2 candidate = plan.Position + new Vector2(side * step, 4f);
            if (Zone.CanStandBody(candidate))
            {
                at = candidate;
                break;
            }
        }

        Node2D holder = new() { Position = at };
        Sprite2D stool = new() { Centered = false, Position = new Vector2(-32f, -30f), Visible = false };
        holder.AddChild(stool);
        Entities.AddChild(holder);
        Bind(holder, at.X, at.Y);
        stationRegards[plan.Speaker] = (stool, string.Empty);
    }

    // The counter of every place in the room carries the tool of its trade and the goods it sells; where the keeper stands by no counter, a small trestle beside them carries it.
    private void AddPlaceStations()
    {
        foreach (SpecialPlan plan in world.Places.Where(p => p.Zone == Zone.Id))
        {
            AddTradeDisplay(plan);
            Texture2D station = PlaceStationArt.Station(plan.Location.Service);
            if (SpecialPlanner.CounterOf(Zone, plan.Position) is { } counter && propHolders.TryGetValue(counter.Index, out Node2D? holder) && OpenSpot(counter, station) is { } shift)
            {
                Texture2D art = ArtLibrary.Prop(counter.Def, RoomLooks.Of(Zone, counter));
                float top = -art.GetHeight() + SpecialPlanner.SurfaceOf(art.GetImage());
                Sprite2D onTop = new() { Texture = station, Centered = false, Position = new Vector2(shift - (station.GetWidth() / 2), top - station.GetHeight() + 2f) };
                holder.AddChild(onTop);
                stationSprites.Add(onTop);
                stationWares.Add((onTop, plan));
                AddRegard(plan, onTop);
                continue;
            }

            float side = Zone.CanStandBody(plan.Position + new Vector2(34f, -6f)) ? 1f : -1f;
            Vector2 at = new(plan.Position.X + (side * 34f), plan.Position.Y - 6f);
            Texture2D trestle = PlaceStationArt.Stand();
            Node2D stand = new() { Position = at };
            stand.AddChild(new Sprite2D { Texture = trestle, Centered = false, Position = new Vector2(-(trestle.GetWidth() / 2), -trestle.GetHeight()) });
            Sprite2D goods = new() { Texture = station, Centered = false, Position = new Vector2(-(station.GetWidth() / 2), -trestle.GetHeight() - station.GetHeight() + 2f) };
            stand.AddChild(goods);
            Entities.AddChild(stand);
            Bind(stand, at.X, at.Y);
            stationSprites.Add(goods);
            stationWares.Add((goods, plan));
            AddRegard(plan, goods);
        }

        RefreshStations();
    }

    // The same goods that stand outside the door stand inside, against the back wall or on bare floor, so a room tells its trade from across it.
    private void AddTradeDisplay(SpecialPlan plan)
    {
        if (!SocialArt.HasHomeGoods(plan.Location.Key))
        {
            return;
        }

        Texture2D goods = SocialArt.Texture(SocialArt.HomeGoods(plan.Location.Key));
        // Cracks and stains may go behind it; what is hung up to be seen may not.
        List<Rect2> fixtures = [.. roomFittings.Where(f => !RoomFittings.IsDamage(f.Kind)).Select(f => f.Area)];
        if (PlaceDisplay.Spot(Zone, plan, goods.GetWidth(), goods.GetHeight(), fixtures) is not { } spot)
        {
            return;
        }

        Node2D display = new() { Name = "TradeDisplay", Position = spot };
        display.AddChild(new Sprite2D { Texture = goods, Centered = false, Position = new Vector2(-(goods.GetWidth() / 2), -goods.GetHeight()) });
        Entities.AddChild(display);
        Bind(display, spot.X, spot.Y);
    }

    // Finds where along a counter the station is not hidden behind a piece standing in front of it, or null when the whole top is covered.
    private float? OpenSpot(PlacedProp counter, Texture2D station)
    {
        float step = station.GetWidth() / 3f;
        foreach (float shift in new[] { 0f, -step, step, -step * 2f, step * 2f })
        {
            float x = counter.X + shift;
            if (!Zone.Props.Any(p => p.Index != counter.Index && p.Def.Placement == PropPlacement.Back && p.FootY >= counter.FootY && p.Def.Height >= counter.Def.Height - 6 && Math.Abs(p.X - x) < ((p.Def.Width + station.GetWidth()) / 2f) - 8f))
            {
                return shift;
            }
        }

        return null;
    }
}
