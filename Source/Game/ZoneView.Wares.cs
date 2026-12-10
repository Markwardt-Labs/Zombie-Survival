namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly List<Sprite2D> stationSprites = [];

    private readonly List<(Sprite2D Sprite, SpecialPlan Plan)> stationWares = [];

    private readonly Dictionary<int, int> stationSoldOut = [];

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
        }
    }

    // The counter of every place in the room carries the tool of its trade and the goods it sells; where the keeper stands by no counter, a small trestle beside them carries it.
    private void AddPlaceStations()
    {
        foreach (SpecialPlan plan in world.Places.Where(p => p.Zone == Zone.Id))
        {
            Texture2D station = PlaceStationArt.Station(plan.Location.Service);
            if (SpecialPlanner.CounterOf(Zone, plan.Position) is { } counter && propHolders.TryGetValue(counter.Index, out Node2D? holder) && OpenSpot(counter, station) is { } shift)
            {
                Texture2D art = ArtLibrary.Prop(counter.Def, counter.Seed);
                float top = -art.GetHeight() + SpecialPlanner.SurfaceOf(art.GetImage());
                Sprite2D onTop = new() { Texture = station, Centered = false, Position = new Vector2(shift - (station.GetWidth() / 2), top - station.GetHeight() + 2f) };
                holder.AddChild(onTop);
                stationSprites.Add(onTop);
                stationWares.Add((onTop, plan));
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
        }

        RefreshStations();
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
