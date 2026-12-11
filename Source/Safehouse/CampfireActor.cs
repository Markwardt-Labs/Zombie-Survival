namespace Markwardt.ZombieSurvival;

/// <summary>The picture of a burning campfire: the pit with its log seats and a flickering fire that lights the street. As the wood runs out the flame sinks, the logs char and at last only embers glow.</summary>
public sealed partial class CampfireActor : Node2D
{
    /// <summary>How far above the fire's place the foot of the flame stands: in among the logs of the pit.</summary>
    public static readonly float FlameBase = -8f;

    private readonly GameWorld world;

    private readonly FireLight fire = new(CampfireRules.LightRadius, 1f, false, 7, 1.15f);

    private readonly Sprite2D pit = new() { Centered = false, Position = new Vector2(-CampfireArt.Width / 2f, -CampfireArt.Height + 5f) };

    private int stage = -1;

    private readonly Sprite2D food = new() { Centered = false, Position = new Vector2(-CookArt.Width / 2f, -CookArt.Height + 5f) };

    private readonly Node2D vapor;

    // What is painted now, by place, so only a change repaints and only a food that moved on is heard.
    private readonly Dictionary<int, (string Dish, CookStage Stage)> shown = [];

    private bool settled;

    private float time;

    public CampfireActor(GameWorld world, Campfire campfire)
    {
        this.world = world;
        Campfire = campfire;
        Name = $"Campfire{campfire.Id}";
        Position = campfire.Position;
        AddChild(pit);
        fire.Position = new Vector2(0f, FlameBase + FireLight.FlameRise);
        AddChild(fire);
        AddChild(food);
        vapor = new VaporNode(this) { LightMask = 2 };
        AddChild(vapor);
        Refresh();
    }

    /// <summary>Gets or sets the fire this picture shows; a new list from the host hands the picture its new entry.</summary>
    public Campfire Campfire { get; set; }

    /// <summary>Gets how far the shown fire has burned down, as <see cref="CampfireRules.Stage"/>.</summary>
    public int Stage => stage;

    /// <summary>Gets what the picture shows on the fire, by place.</summary>
    public IReadOnlyDictionary<int, (string Dish, CookStage Stage)> Shown => shown;

    public override void _Process(double delta)
    {
        time += (float)delta;
        Refresh();
        fire.Apply(world.Lighting);
        Color ambient = world.Lighting.Ambient;
        vapor.Modulate = new Color(1f / Math.Max(0.05f, ambient.R), 1f / Math.Max(0.05f, ambient.G), 1f / Math.Max(0.05f, ambient.B));
        if (shown.Count > 0)
        {
            vapor.QueueRedraw();
        }
    }

    private void Refresh()
    {
        RefreshFood();
        int now = CampfireRules.Stage(Campfire.Left);
        if (now == stage)
        {
            return;
        }

        stage = now;
        pit.Texture = CampfireArt.Pit(stage);
        (fire.Strength, fire.Height) = CampfireRules.Burn(stage);
    }

    private void RefreshFood()
    {
        List<(string Dish, int Place, CookStage Stage)> now = Campfire.Food.Select(p => (p.Dish, p.Place, CookRules.StageOf(p))).ToList();
        bool changed = !settled || now.Count != shown.Count || now.Any(f => !shown.TryGetValue(f.Place, out (string Dish, CookStage Stage) was) || was != (f.Dish, f.Stage));
        if (!changed)
        {
            return;
        }

        // A fire come upon already cooking makes no sound for what is on it.
        if (settled)
        {
            foreach ((string dish, int place, CookStage at) in now)
            {
                bool fresh = !shown.TryGetValue(place, out (string Dish, CookStage Stage) was) || was.Dish != dish;
                if (fresh || (was.Stage != at && at is CookStage.Done or CookStage.Catching))
                {
                    string sound = at == CookStage.Catching ? "charhiss" : CookRules.Find(dish) is { Style: CookStyle.Pot } ? "potsimmer" : "sizzle";
                    world.PlaySound(sound, Position, Campfire.Zone);
                }
            }
        }

        settled = true;
        shown.Clear();
        foreach ((string dish, int place, CookStage at) in now)
        {
            shown[place] = (dish, at);
        }

        food.Visible = now.Count > 0;
        food.Texture = now.Count > 0 ? CookArt.Paint(now).ToTexture() : null;
        vapor.QueueRedraw();
    }

    // Steam off what is done and smoke off what is catching or burnt, kept bright against the night like the flame.
    private void PaintVapor(Node2D layer)
    {
        if (shown.Values.Any(f => CookRules.Find(f.Dish) is { Style: CookStyle.Pot }))
        {
            PaintLicks(layer);
        }

        foreach (KeyValuePair<int, (string Dish, CookStage Stage)> piece in shown)
        {
            if (CookRules.Find(piece.Value.Dish) is not { } dish)
            {
                continue;
            }

            CookStage at = piece.Value.Stage;
            bool simmering = dish.Style == CookStyle.Pot && at is CookStage.Raw or CookStage.Browning;
            if (!simmering && at < CookStage.Done)
            {
                continue;
            }

            (Color color, int puffs, float rise, float size) = at switch
            {
                CookStage.Catching => (new Color(0.55f, 0.52f, 0.52f, 0.7f), 4, 24f, 3f),
                CookStage.Burnt => (new Color(0.16f, 0.14f, 0.15f, 0.85f), 5, 34f, 4f),
                CookStage.Done => (new Color(0.92f, 0.94f, 0.96f, 0.65f), 3, 16f, 2f),
                _ => (new Color(0.92f, 0.94f, 0.96f, 0.35f), 2, 10f, 2f),
            };
            Vector2I spot = CookArt.Spot(dish.Style, piece.Key);
            Vector2 from = food.Position + new Vector2(spot.X, spot.Y - 4);
            for (int i = 0; i < puffs; i++)
            {
                float share = ((time * 0.6f) + (i / (float)puffs) + (piece.Key * 0.31f)) % 1f;
                float sway = MathF.Round(MathF.Sin((time * 2f) + (i * 2f) + piece.Key) * (1f + (share * 2f)));
                float wide = MathF.Round(size * (0.6f + share));
                layer.DrawRect(new Rect2(MathF.Round(from.X + sway - (wide / 2f)), MathF.Round(from.Y - (share * rise)), wide, wide), color with { A = color.A * (1f - share) });
            }
        }
    }

    // A pot hangs in the thick of the fire and hides it, so tongues of flame are drawn licking up round its sides.
    private void PaintLicks(Node2D layer)
    {
        float tall = fire.Height;
        bool calm = GameSettings.Current.ReduceFlashing;
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 2; i++)
            {
                float flicker = calm ? 0f : MathF.Sin((time * (11f + (i * 5f))) + side + i);
                float x = (side * (9f - (i * 3f)));
                float y = food.Position.Y + 32f;
                float high = MathF.Round(((i == 0 ? 11f : 6f) + (flicker * 2f)) * tall);
                layer.DrawPolygon([new Vector2(x - 2.5f, y), new Vector2(x + (side * 1.5f), y - high), new Vector2(x + 2.5f, y)], [new Color(1f, 0.55f, 0.12f), new Color(1f, 0.55f, 0.12f), new Color(0.95f, 0.35f, 0.08f)]);
                layer.DrawRect(new Rect2(x - 1f, y - MathF.Round(high * 0.4f), 2f, MathF.Round(high * 0.4f)), new Color(1f, 0.85f, 0.35f));
            }
        }
    }

    private sealed partial class VaporNode(CampfireActor actor) : Node2D
    {
        public override void _Draw()
            => actor.PaintVapor(this);
    }
}
