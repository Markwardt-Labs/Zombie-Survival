namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly List<Node2D> baseDressNodes = [];

    private readonly List<BaseDressed> baseDressed = [];

    private string baseDressKey = "\u0001";

    /// <summary>Draws the props of the built base projects that stand in this zone (the stash, stations, shelves, pens, masts and beds) and keeps their stage, work and lamps in step with the world. Only rebuilt when the project list or the day dressing changes.</summary>
    public void RefreshBaseDressing()
    {
        if (world.Campaign == null || !world.IsReady)
        {
            return;
        }

        string key = world.BaseDressKey;
        if (key != baseDressKey)
        {
            // The props are painted on workers; the zone waits a few frames for them instead of painting on the main thread.
            IReadOnlyList<BaseSpot> spots = world.BaseSpotsIn(Zone.Id);
            bool ready = true;
            foreach (BaseSpot spot in spots)
            {
                int stage = world.BaseStageOf(spot);
                if (!BasePropArt.Ready(spot.Prop, spot.Variant, stage))
                {
                    BasePropArt.Prepare(spot.Prop, spot.Variant);
                    ready = false;
                }
            }

            if (!ready)
            {
                return;
            }

            baseDressKey = key;
            ClearBaseDressing();
            foreach (BaseSpot spot in spots)
            {
                AddBaseSpot(spot);
            }

            AddMoorings();
        }

        UpdateBaseDressing();
    }

    private void ClearBaseDressing()
    {
        foreach (BaseDressed item in baseDressed)
        {
            foreach (MarkerGlow glow in item.Glows)
            {
                glows.Remove(glow);
            }

            foreach (FireLight fire in item.Fires)
            {
                fires.Remove(fire);
            }
        }

        sightItems.RemoveAll(i => baseDressNodes.Contains(i.Node));
        foreach (Node2D node in baseDressNodes)
        {
            node.QueueFree();
        }

        baseDressNodes.Clear();
        baseDressed.Clear();
    }

    private void AddBaseSpot(BaseSpot spot)
    {
        BasePropInfo info = spot.Info;
        int stage = world.BaseStageOf(spot);
        Texture2D texture = BasePropArt.Get(spot.Prop, spot.Variant, stage);
        Node2D holder = new();
        Sprite2D sprite = new() { Texture = texture, Centered = false, FlipH = spot.Flip && info.Fx == BaseFx.None && info.Stand == BaseStand.Floor };
        switch (info.Stand)
        {
            case BaseStand.Wall:
                holder.Position = new Vector2(spot.Foot.X, ZoneInfo.FloorTop - 1);
                sprite.Position = new Vector2(-info.Width / 2f, -info.Height - info.Hang + 1);
                break;
            case BaseStand.Flat:
                holder.Position = spot.Foot;
                holder.ZIndex = -1;
                sprite.Position = new Vector2(-info.Width / 2f, -info.Height / 2f);
                break;
            default:
                holder.Position = new Vector2(spot.Foot.X, spot.SortY);
                sprite.Position = new Vector2(-info.Width / 2f, -info.Height - (spot.SortY - spot.Foot.Y));
                if (!spot.Ridge && info.Width >= 20)
                {
                    holder.AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(Math.Max(10, (int)(info.Width * 0.9f))), ZIndex = -1, Position = new Vector2(0, -2) });
                }

                break;
        }

        if (spot.Standing && BaseCatalog.Info(spot.Prop).Stand == BaseStand.Wall)
        {
            // The two posts that hold up what has no wall to hang on.
            holder.AddChild(new Sprite2D { Texture = BasePropArt.Posts(info.Width, info.Height), Centered = false, Position = new Vector2(-info.Width / 2f, -info.Height) });
        }

        holder.AddChild(sprite);
        BaseDressed item = new(spot, sprite, stage);
        AddBaseFx(item, holder);
        AddBaseExtras(item, holder);
        if (spot.Prop == BaseProp.LabBench)
        {
            holder.AddChild(new ResearchStill(world) { Position = new Vector2(18f, 4f) });
        }

        Entities.AddChild(holder);
        baseDressNodes.Add(holder);
        baseDressed.Add(item);
        if (Zone.IsRoom)
        {
            Bind(holder, spot.Foot.X, info.Stand == BaseStand.Wall ? ZoneInfo.FloorTop + 2 : spot.Foot.Y);
        }
    }

    private void AddBaseFx(BaseDressed item, Node2D holder)
    {
        BaseSpot spot = item.Spot;
        BasePropInfo info = spot.Info;
        Vector2 at = new(info.FxX, -info.FxY);
        int seed = (int)(spot.Foot.X + (spot.Foot.Y * 7f)) + (int)spot.Prop;
        bool room = Zone.IsRoom;
        switch (info.Fx)
        {
            case BaseFx.Flame:
                FireLight fire = AddFire(holder, at, 150f, 1.2f, false, seed, 1f);
                item.Fires.Add(fire);
                break;
            case BaseFx.Smoke:
                item.Fx = new BasePropFx(BaseFx.Smoke, seed) { Position = at };
                holder.AddChild(item.Fx);
                if (spot.Prop != BaseProp.Smokehouse)
                {
                    AddBaseGlow(item, holder, new Vector2(info.FxX, -info.FxY * 0.5f), 4, new Color(1f, 0.62f, 0.25f), 120f, 0.9f, room);
                }

                break;
            case BaseFx.Steam:
            case BaseFx.Sparks:
            case BaseFx.Bubbles:
            case BaseFx.Drip:
            case BaseFx.Crackle:
                item.Fx = new BasePropFx(info.Fx, seed) { Position = at };
                holder.AddChild(item.Fx);
                if (spot.Prop == BaseProp.Whetstone)
                {
                    AddBaseGlow(item, holder, at, 3, new Color(1f, 0.6f, 0.25f), 70f, 0.6f, room);
                }

                if (spot.Prop == BaseProp.LabBench)
                {
                    AddBaseGlow(item, holder, new Vector2(24f, -info.FxY - 4f), 3, new Color(0.35f, 0.95f, 0.5f), 80f, 0.7f, room);
                }

                break;
            case BaseFx.Blink:
                Sprite2D blink = new() { Texture = BaseMarkerArt.Bulb(3, new Color(1f, 0.2f, 0.15f)), Position = at, LightMask = 2 };
                holder.AddChild(blink);
                Tween tween = blink.CreateTween().SetLoops();
                tween.TweenProperty(blink, "modulate:a", 0.15f, 0.7);
                tween.TweenProperty(blink, "modulate:a", 1f, 0.7);
                break;
            case BaseFx.Lamp:
                AddBaseGlow(item, holder, at, spot.Prop is BaseProp.Watchtower or BaseProp.BeaconMast or BaseProp.FloodPole ? 5 : 4, spot.Prop == BaseProp.BeaconMast ? new Color(1f, 0.7f, 0.2f) : new Color(1f, 0.85f, 0.5f), spot.Prop is BaseProp.FloodPole ? 220f : spot.Prop == BaseProp.BeaconMast ? 260f : 130f, 1f, room, true);
                break;
            case BaseFx.Candle:
                AddBaseGlow(item, holder, at, 2, new Color(1f, 0.85f, 0.45f), 60f, 0.6f, room);
                break;
        }

        // A night light on the post of a bunk bed, lit only while somebody sleeps in it, so the sleepers can be seen in a dark room.
        if (spot.Prop == BaseProp.Bunk)
        {
            AddBaseGlow(item, holder, new Vector2((-info.Width / 2f) + 3f, -34f), 3, new Color(1f, 0.78f, 0.4f), 70f, 0.8f, true);
        }
    }

    private void AddBaseGlow(BaseDressed item, Node2D holder, Vector2 at, int size, Color color, float radius, float energy, bool always, bool lamp = false)
    {
        MarkerGlow glow = new(BaseMarkerArt.Bulb(size, color), color, radius, energy, always) { Position = at };
        holder.AddChild(glow);
        glows.Add(glow);
        item.Glows.Add(glow);
        item.Lamp |= lamp;
    }

    private void UpdateBaseDressing()
    {
        bool lamps = world.BaseLampsLit;
        foreach (BaseDressed item in baseDressed)
        {
            int stage = world.BaseStageOf(item.Spot);
            if (stage != item.Stage && BasePropArt.Ready(item.Spot.Prop, item.Spot.Variant, stage))
            {
                item.Previous = item.Stage;
                item.Stage = stage;
                item.Sprite.Texture = BasePropArt.Get(item.Spot.Prop, item.Spot.Variant, stage);
            }

            UpdateBaseExtras(item, stage);
            bool active = world.BaseActive(item.Spot.Prop);
            if (item.Fx != null)
            {
                item.Fx.Active = active && (item.Spot.Prop != BaseProp.ElectricFence || world.BaseFencePowered) && (item.Spot.Prop != BaseProp.BeaconCable || stage == 1);
            }

            foreach (MarkerGlow glow in item.Glows)
            {
                glow.Visible = item.Spot.Prop == BaseProp.Bunk ? stage > 0 : item.Lamp ? lamps || Zone.IsRoom : active;
            }

            foreach (FireLight fire in item.Fires)
            {
                fire.Strength = active ? 1f : 0.35f;
            }
        }
    }

    private sealed class BaseDressed(BaseSpot spot, Sprite2D sprite, int stage)
    {
        public BaseSpot Spot { get; } = spot;

        public Sprite2D Sprite { get; } = sprite;

        public int Stage { get; set; } = stage;

        public int Previous { get; set; } = stage;

        public BasePropFx? Fx { get; set; }

        public BasePropFx? Flies { get; set; }

        public List<Sprite2D> Goods { get; } = [];

        public Sprite2D? Crate { get; set; }

        public Sprite2D? Lid { get; set; }

        public BaseChalkNode? Chalk { get; set; }

        public MedalCaseNode? Medals { get; set; }

        public int Total { get; set; } = -1;

        public int Fill { get; set; } = -1;

        public bool Lamp { get; set; }

        public List<MarkerGlow> Glows { get; } = [];

        public List<FireLight> Fires { get; } = [];
    }
}
