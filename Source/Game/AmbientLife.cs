namespace Markwardt.ZombieSurvival;

/// <summary>
/// The ambient life of one street or tunnel, owned by its <see cref="ZoneView"/>: crows on roofs, poles and wires that flutter off when somebody runs by, bats at dusk, rats scurrying out of alleys, dumpsters and sewers,
/// vertical blade signs with neon that glows at night, halos around the lamps that still burn, wires between the poles and rain puddles with ripples. It is cosmetic only (no colliders, no saved state), built from the pure
/// <see cref="AmbientPlan"/> and created lazily for the stretch around the camera, so nothing is painted or built while the city is generated.
/// </summary>
public sealed partial class AmbientLife : Node2D
{
    private static readonly float window = 520f;

    private readonly GameWorld world;

    private readonly ZoneView view;

    private readonly ZoneInfo zone;

    private readonly Node2D high = new() { ZIndex = 2 };

    private readonly DrawLayer wet;

    private readonly Dictionary<int, AmbientCrow> crows = [];

    private readonly Dictionary<int, AmbientRat> rats = [];

    private readonly Dictionary<int, SignNode> signs = [];

    private readonly Dictionary<int, Sprite2D> halos = [];

    private readonly List<AmbientBat> bats = [];

    private readonly Dictionary<PlayerActor, Vector2> lastPositions = [];

    private readonly Dictionary<PlayerActor, float> speeds = [];

    private readonly Dictionary<int, IReadOnlyList<RainPuddle>> puddles = [];

    private IReadOnlyList<Perch>? perches;

    private IReadOnlyList<BladeSign>? blades;

    private IReadOnlyList<LampGlow>? lamps;

    private IReadOnlyList<RatSpot>? ratSpots;

    private float time;

    private float refresh;

    private float cameraX;

    private float night;

    private float rain;

    private float wetness;

    private float batFade;

    public AmbientLife(GameWorld world, ZoneView view, ZoneInfo zone)
    {
        this.world = world;
        this.view = view;
        this.zone = zone;
        TextureFilter = TextureFilterEnum.Nearest;
        AddChild(high);
        wet = new DrawLayer(PaintWet, -4);
        AddChild(wet);
        if (zone.Kind == ZoneKind.Street)
        {
            high.AddChild(new DrawLayer(PaintWires, 1));
        }
    }

    /// <summary>Gets the dark of the night from zero to one, as the glowing things see it.</summary>
    public float Night => night;

    /// <summary>Gets how wet the ground is from zero to one: it rises quickly in rain and dries slowly.</summary>
    public float Wetness => wetness;

    public override void _Process(double delta)
    {
        if (!IsVisibleInTree() || world.Lighting == null)
        {
            return;
        }

        float dt = (float)delta;
        time += dt;
        DayCycle cycle = world.Lighting.Cycle;
        night = AmbientPlan.Night(cycle.Daylight);
        WorldEventKind eventKind = world.ActiveEvent;
        float rainTarget = zone.Kind == ZoneKind.Street && WorldEventPlan.Rains(eventKind) ? 1f : 0f;
        rain = Mathf.MoveToward(rain, rainTarget, dt * 0.3f);
        wetness = Mathf.MoveToward(wetness, rainTarget, dt * (rainTarget > wetness ? 0.3f : 0.03f));
        bool power = eventKind is not (WorldEventKind.Blackout or WorldEventKind.PowerOutage);
        Camera2D? camera = GetViewport().GetCamera2D();
        cameraX = camera?.GetScreenCenterPosition().X ?? world.Local.Position.X;
        TrackPlayers(dt);
        refresh -= dt;
        if (refresh <= 0f)
        {
            refresh = 0.25f;
            Refresh(cycle.Hour);
        }

        Color ambient = world.Lighting.Ambient;
        Color counter = new(1f / Math.Max(0.05f, ambient.R), 1f / Math.Max(0.05f, ambient.G), 1f / Math.Max(0.05f, ambient.B));
        UpdateCrows(dt, cycle.Hour);
        UpdateRats(dt);
        UpdateCritters(dt, cycle.Hour);
        UpdateBats(dt, cycle.Hour, counter);
        UpdateGlows(counter, power);
        UpdateLoops(counter, night);
        if (wetness > 0.005f || rain > 0.005f)
        {
            wet.QueueRedraw();
        }
    }

    private void TrackPlayers(float dt)
    {
        foreach (PlayerActor player in world.PlayersInZone(zone.Id))
        {
            if (lastPositions.TryGetValue(player, out Vector2 last) && dt > 0f)
            {
                speeds[player] = Mathf.Lerp(speeds.GetValueOrDefault(player), player.Position.DistanceTo(last) / dt, 0.3f);
            }

            lastPositions[player] = player.Position;
        }
    }

    private IEnumerable<(Vector2 Position, float Speed)> People()
        => world.PlayersInZone(zone.Id).Where(p => !p.Dead).Select(p => (p.Position, speeds.GetValueOrDefault(p)));

    private float NearestPlayer(Vector2 point)
    {
        float best = float.MaxValue;
        foreach ((Vector2 position, float _) in People())
        {
            best = Math.Min(best, position.DistanceTo(point));
        }

        return best;
    }

    private void Refresh(float hour)
    {
        float low = cameraX - window;
        float top = cameraX + window;
        int budget = 3;
        if (zone.Kind == ZoneKind.Street)
        {
            perches ??= AmbientPlan.Perches(world.City, zone);
            blades ??= AmbientPlan.Blades(world.City, zone);
            lamps ??= AmbientPlan.Lamps(zone);
            if (AmbientPlan.CrowsOut(hour) || crows.Count > 0)
            {
                Sync(perches, p => p.Position.X, crows, low, top, ref budget, (p, _) => new AmbientCrow(p, high));
            }

            Sync(blades, s => s.Position.X, signs, low, top, ref budget, (s, _) => new SignNode(s, high));
            Sync(lamps, l => l.Position.X, halos, low, top, ref budget, (l, _) =>
            {
                int radius = LampPlan.Radius(l.Kind);
                Sprite2D halo = Glow(AmbientArt.Texture(AmbientArt.Halo(l.Tone, LampPlan.Wide(l.Kind))), new Vector2(-radius, -radius) + l.Position);
                high.AddChild(halo);
                return halo;
            });
            if (AmbientPlan.BatsOut(hour) && bats.Count == 0)
            {
                for (int i = 0; i < 3; i++)
                {
                    AmbientBat bat = new(i, high);
                    bats.Add(bat);
                }
            }
        }

        RefreshLoops(low, top);
        ratSpots ??= AmbientPlan.Rats(world.City, zone);
        if (ratSpots.Count > 0)
        {
            Sync(ratSpots, r => r.Position.X, rats, low, top, ref budget, (r, _) => new AmbientRat(r, view.Entities));
        }

        RefreshCritters(low, top, ref budget);
    }

    private static Sprite2D Glow(Texture2D texture, Vector2 position)
        => new()
        {
            Texture = texture,
            Centered = false,
            Position = position,
            LightMask = 2,
            Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add },
            Modulate = new Color(1f, 1f, 1f, 0f),
        };

    private static void Sync<TPlan, TNode>(IReadOnlyList<TPlan> plan, Func<TPlan, float> xOf, Dictionary<int, TNode> live, float low, float high, ref int budget, Func<TPlan, int, TNode> make)
        where TNode : Node
    {
        for (int i = 0; i < plan.Count; i++)
        {
            float x = xOf(plan[i]);
            bool inside = x >= low && x <= high;
            if (inside && !live.ContainsKey(i) && budget > 0)
            {
                budget--;
                live[i] = make(plan[i], i);
            }
            else if (!inside && live.TryGetValue(i, out TNode? node) && (x < low - 400f || x > high + 400f) && node is not AmbientCrow { Flying: true })
            {
                node.QueueFree();
                live.Remove(i);
            }
        }
    }

    private void UpdateCrows(float dt, float hour)
    {
        bool crowsOut = AmbientPlan.CrowsOut(hour);
        List<(Vector2 Position, float Speed)> people = [.. People()];
        foreach (AmbientCrow crow in crows.Values)
        {
            crow.Step(dt, crowsOut, people);
        }
    }

    private void UpdateRats(float dt)
    {
        List<(Vector2 Position, float Speed)> people = [.. People()];
        foreach (AmbientRat rat in rats.Values)
        {
            rat.Step(dt, people);
        }
    }

    private void UpdateBats(float dt, float hour, Color counter)
    {
        bool batsOut = AmbientPlan.BatsOut(hour);
        batFade = Mathf.MoveToward(batFade, batsOut ? 1f : 0f, dt * 0.4f);
        foreach (AmbientBat bat in bats)
        {
            bat.Step(dt, cameraX, batFade, counter);
        }

        if (!batsOut && batFade <= 0f && bats.Count > 0)
        {
            foreach (AmbientBat bat in bats)
            {
                bat.QueueFree();
            }

            bats.Clear();
        }
    }

    private void UpdateGlows(Color counter, bool power)
    {
        foreach (SignNode sign in signs.Values)
        {
            sign.Apply(night * (power ? 1f : 0f), time, counter);
        }

        if (blades == null || lamps == null)
        {
            return;
        }

        foreach ((int i, Sprite2D halo) in halos)
        {
            LampGlow lamp = lamps[i];
            float strength = night * (lamp.Warm || power ? 1f : 0f) * LampPlan.Level(lamp.Kind, time, lamp.Seed);
            halo.Modulate = new Color(counter.R, counter.G, counter.B, strength * 0.9f);
        }
    }

    private void PaintWires(DrawLayer layer)
    {
        Color color = new(0.09f, 0.09f, 0.13f, 0.95f);
        foreach (Wire wire in AmbientPlan.Wires(zone))
        {
            Vector2 previous = wire.From;
            for (int step = 1; step <= 16; step++)
            {
                float t = step / 16f;
                Vector2 next = new(Mathf.Lerp(wire.From.X, wire.To.X, t), AmbientPlan.WireY(wire, t));
                layer.DrawLine(previous.Round(), next.Round(), color, 1f);
                previous = next;
            }
        }
    }

    private void PaintWet(DrawLayer layer)
    {
        if (zone.Kind != ZoneKind.Street || wetness <= 0.005f)
        {
            return;
        }

        float left = cameraX - 340f;
        float right = cameraX + 340f;
        layer.DrawRect(new Rect2(left, CityMap.BaseY + 4, right - left, CityMap.FloorBottom - CityMap.BaseY + 6), new Color(0.05f, 0.09f, 0.2f, 0.2f * wetness));
        (int first, int last) = StreetChunking.Visible(cameraX, zone.Width);
        for (int index = first; index <= last; index++)
        {
            if (!puddles.TryGetValue(index, out IReadOnlyList<RainPuddle>? list))
            {
                (float x0, float x1) = StreetChunking.Span(index, zone.Width);
                list = AmbientPlan.Puddles(world.City.Seed, zone, index, x0, x1);
                puddles[index] = list;
            }

            foreach (RainPuddle puddle in list)
            {
                if (puddle.Position.X < left - 40f || puddle.Position.X > right + 40f)
                {
                    continue;
                }

                // A puddle fills with the rain: the later its phase, the later it forms.
                float fill = Math.Clamp((wetness * 1.4f) - puddle.Phase * 0.6f, 0f, 1f);
                if (fill <= 0f)
                {
                    continue;
                }

                float radius = puddle.Width / 2f * fill;
                layer.DrawSetTransform(puddle.Position, 0f, new Vector2(1f, 0.32f));
                layer.DrawCircle(Vector2.Zero, radius, new Color(0.08f, 0.12f, 0.22f, 0.5f * fill));
                layer.DrawCircle(new Vector2(-radius * 0.15f, -radius * 0.2f), radius * 0.72f, new Color(0.52f, 0.64f, 0.8f, 0.22f * fill));
                if (rain > 0.3f)
                {
                    for (int ring = 0; ring < 2; ring++)
                    {
                        float t = ((time * 0.9f) + puddle.Phase + (ring * 0.5f)) % 1f;
                        layer.DrawArc(Vector2.Zero, Math.Max(1f, radius * 0.85f * t), 0f, MathF.Tau, 18, new Color(0.8f, 0.88f, 1f, (1f - t) * 0.55f * rain), 1f);
                    }
                }

                layer.DrawSetTransform(Vector2.Zero);
            }
        }
    }
}
