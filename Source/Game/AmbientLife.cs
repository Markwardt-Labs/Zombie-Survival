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

    private readonly DrawLayer snow;

    private readonly Dictionary<int, AmbientCrow> crows = [];

    private readonly Dictionary<int, AmbientRat> rats = [];

    private readonly Dictionary<int, SignNode> signs = [];

    private readonly Dictionary<int, Sprite2D> halos = [];

    private readonly Node2D floor = new() { ZIndex = -3 };

    private readonly Dictionary<int, Sprite2D> lampPools = [];

    private readonly Dictionary<int, Sprite2D> signPools = [];

    private readonly List<AmbientBat> bats = [];

    private readonly Dictionary<int, BatColony> colonies = [];

    private IReadOnlyList<BatRoost>? roosts;

    private int noiseSeen;

    private readonly Dictionary<PlayerActor, Vector2> lastPositions = [];

    private readonly Dictionary<PlayerActor, float> speeds = [];

    private readonly Dictionary<int, IReadOnlyList<RainPuddle>> puddles = [];

    private readonly Vector2[] poolEdge = new Vector2[18];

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

    private Color lampCounter = Colors.White;

    private float wind;

    private float windTime;

    private float batFade;

    private bool arriving = true;

    public AmbientLife(GameWorld world, ZoneView view, ZoneInfo zone)
    {
        this.world = world;
        this.view = view;
        this.zone = zone;
        noiseSeen = world.LoudSoundStamp;
        TextureFilter = TextureFilterEnum.Nearest;
        AddChild(high);
        AddChild(floor);
        wet = new DrawLayer(PaintWet, -4);
        AddChild(wet);
        snow = new DrawLayer(PaintSnow, -3);
        AddChild(snow);
        if (zone.Kind == ZoneKind.Street)
        {
            high.AddChild(new DrawLayer(PaintWires, 1));
        }
    }

    /// <summary>Gets the dark of the night from zero to one, as the glowing things see it.</summary>
    public float Night => night;

    /// <summary>Gets how many lights (lamp halos and lit sign spills) are alive now; never more than <see cref="NightLights.MaxLights"/>.</summary>
    public int LightCount => halos.Count + signPools.Count;

    /// <summary>Gets how hard the wind blows here now, from zero to one; flags, banners and washing lines move faster with it.</summary>
    public float Wind => wind;

    /// <summary>Gets the wind clock, which runs faster in a stronger wind.</summary>
    public float WindTime => windTime;

    /// <summary>Gets how wet the ground is from zero to one: it rises quickly in rain and dries slowly.</summary>
    public float Wetness => wetness;

    /// <summary>Marks that the player has just come here, so the next frame shows the air, the ground and the night lights as they are now instead of bringing them on bit by bit.</summary>
    public void Arrive()
    {
        arriving = true;
        noiseSeen = world.LoudSoundStamp;
    }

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
        float windTarget = zone.Kind == ZoneKind.Street ? WeatherRules.WindStrength(eventKind) : 0f;
        if (arriving)
        {
            // Rain that is falling has already soaked the ground.
            rain = rainTarget;
            wind = windTarget;
            if (rainTarget > 0f)
            {
                world.SoakGround();
            }

            refresh = 0f;
        }

        rain = Mathf.MoveToward(rain, rainTarget, dt * 0.3f);
        wetness = zone.Kind == ZoneKind.Street ? world.GroundWetness : 0f;
        wind = Mathf.MoveToward(wind, windTarget, dt * 0.3f);
        windTime += dt * WeatherRules.WindSpeed(wind);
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

        arriving = false;

        Color ambient = world.Lighting.Ambient;
        Color counter = new(1f / Math.Max(0.05f, ambient.R), 1f / Math.Max(0.05f, ambient.G), 1f / Math.Max(0.05f, ambient.B));
        lampCounter = counter;
        IReadOnlyList<LoudSound> bangs = world.LoudSoundsSince(noiseSeen);
        noiseSeen = world.LoudSoundStamp;
        UpdateCrows(dt, cycle.Hour, bangs);
        UpdateRats(dt, bangs);
        UpdateCritters(dt, cycle.Hour, bangs);
        UpdateBats(dt, cycle.Hour, counter);
        UpdateRoosts(dt, cycle.Hour, counter, bangs);
        UpdateGlows(counter, power);
        UpdateLoops(counter, night, dt);
        if (wetness > 0.005f || rain > 0.005f)
        {
            wet.QueueRedraw();
        }

        UpdateGround();
    }

    // What lies on the road holds still, so it is painted again only when the stretch under the camera or the depth of a cover changes.
    private void UpdateGround()
    {
        if (zone.Kind != ZoneKind.Street)
        {
            return;
        }

        (int first, int last) = GroundCells();
        HashCode hash = new();
        int deepest = Shade(world.GroundSnow);
        hash.Add(deepest);
        for (int i = 0; i < WeatherMarkRules.Count; i++)
        {
            int shade = Shade(world.GroundMark((WeatherMark)i));
            hash.Add(shade);
            deepest = Math.Max(deepest, shade);
        }

        if (deepest > 0)
        {
            hash.Add(first);
            hash.Add(last);
        }

        int look = hash.ToHashCode();
        if (look != groundLook)
        {
            groundLook = look;
            snow.QueueRedraw();
        }
    }

    private static int Shade(float cover)
        => cover <= 0.005f ? 0 : (int)MathF.Ceiling(cover * 255f);

    private (int First, int Last) GroundCells()
        => ((int)MathF.Floor((cameraX - 340f) / 40f), (int)MathF.Floor((cameraX + 340f) / 40f));

    private int groundLook;

    private void TrackPlayers(float dt)
    {
        foreach (PlayerActor player in world.PlayersInZone(zone.Id))
        {
            if (lastPositions.TryGetValue(player, out Vector2 last) && dt > 0f)
            {
                float moved = player.Position.DistanceTo(last);

                // A jump is somebody arriving, not somebody running.
                speeds[player] = moved > 60f ? 0f : Mathf.Lerp(speeds.GetValueOrDefault(player), moved / dt, 0.3f);
            }

            lastPositions[player] = player.Position;
        }
    }

    private IEnumerable<(Vector2 Position, float Speed)> People()
        => world.PlayersInZone(zone.Id).Where(p => !p.Dead).Select(p => (p.Position, speeds.GetValueOrDefault(p)));

    private void Refresh(float hour)
    {
        float low = cameraX - window;
        float top = cameraX + window;
        int budget = 3;
        // Everything that gives light is there at once on arrival; the rest comes a few at a time.
        int unlimited = int.MaxValue;
        ref int lit = ref (arriving ? ref unlimited : ref budget);
        if (zone.Kind == ZoneKind.Street)
        {
            perches ??= AmbientPlan.Perches(world.City, zone);
            blades ??= AmbientPlan.Blades(world.City, zone);
            lamps ??= AmbientPlan.Lamps(zone);
            if (AmbientPlan.CrowsOut(hour) || crows.Count > 0)
            {
                Sync(perches, p => p.Position.X, crows, low, top, ref budget, (p, _) => new AmbientCrow(p, high));
            }

            Sync(blades, s => s.Position.X, signs, low, top, ref lit, (s, _) => new SignNode(s, high));
            SyncLights(low, top, ref lit);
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
        if (zone.Kind == ZoneKind.Tunnel)
        {
            roosts ??= TunnelLife.Roosts(zone, TunnelWall.Plan(zone));
            Sync(roosts, r => r.At.X, colonies, low, top, ref budget, (r, _) =>
            {
                BatColony colony = new(r, zone.Access, hour, floor, zone.Floor.Position.Y);
                high.AddChild(colony);
                return colony;
            });
        }

        ratSpots ??= AmbientPlan.Rats(world.City, zone);
        if (ratSpots.Count > 0)
        {
            Sync(ratSpots, r => r.Position.X, rats, low, top, ref budget, (r, _) => new AmbientRat(r, zone, view.Entities));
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

    /// <summary>Builds and frees the halos and ground pools of the lamps and the spill of the neon signs near the camera. Only at night, and never more than <see cref="NightLights.MaxLights"/> in all: the nearest ones win.</summary>
    private void SyncLights(float low, float top, ref int budget)
    {
        if (lamps == null || blades == null)
        {
            return;
        }

        bool dark = night > 0.02f;
        HashSet<int> lampWanted = dark ? NightLights.Nearest([.. lamps.Select(l => l.Position.X)], cameraX, window, NightLights.LampShare) : [];
        List<int> neon = [.. Enumerable.Range(0, blades.Count).Where(i => blades[i].Neon)];
        HashSet<int> signWanted = dark ? [.. NightLights.Nearest([.. neon.Select(i => blades[i].Position.X)], cameraX, window, NightLights.MaxLights - NightLights.LampShare).Select(i => neon[i])] : [];
        foreach (int index in halos.Keys.Where(i => !lampWanted.Contains(i)).ToList())
        {
            halos[index].QueueFree();
            halos.Remove(index);
            lampPools[index].QueueFree();
            lampPools.Remove(index);
        }

        foreach (int index in signPools.Keys.Where(i => !signWanted.Contains(i)).ToList())
        {
            signPools[index].QueueFree();
            signPools.Remove(index);
        }

        foreach (int index in lampWanted)
        {
            if (halos.ContainsKey(index) || budget <= 0)
            {
                continue;
            }

            budget--;
            LampGlow lamp = lamps[index];
            int radius = LampPlan.Radius(lamp.Kind);
            Sprite2D halo = Glow(AmbientArt.Texture(AmbientArt.Halo(lamp.Tone, LampPlan.Wide(lamp.Kind))), new Vector2(-radius, -radius) + view.LampHead(lamp));
            high.AddChild(halo);
            halos[index] = halo;
            bool wide = LampPlan.Wide(lamp.Kind);
            Vector2 foot = lamp.Position + new Vector2(0f, lamp.FootDrop);
            Vector2 half = new(wide ? LampPlan.WidePoolWidth : LampPlan.PoolWidth, wide ? LampPlan.WidePoolHeight : LampPlan.PoolHeight);
            Sprite2D pool = Glow(AmbientArt.Texture(AmbientArt.Pool(wide)), foot - half + new Vector2(0f, 4f));
            floor.AddChild(pool);
            lampPools[index] = pool;
        }

        foreach (int index in signWanted)
        {
            if (signPools.ContainsKey(index) || budget <= 0)
            {
                continue;
            }

            budget--;
            BladeSign sign = blades[index];
            Vector2 half = new(LampPlan.PoolWidth * 0.7f, LampPlan.PoolHeight);
            Vector2 at = new(sign.Position.X + (sign.RightEdge ? -9f : 9f), CityMap.BaseY + 22f);
            Sprite2D pool = Glow(AmbientArt.Texture(AmbientArt.Pool(false)), at - half);
            pool.Scale = new Vector2(0.7f, 1f);
            pool.Position = at - new Vector2(LampPlan.PoolWidth * 0.7f, LampPlan.PoolHeight);
            floor.AddChild(pool);
            signPools[index] = pool;
        }
    }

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

    private void UpdateCrows(float dt, float hour, IReadOnlyList<LoudSound> bangs)
    {
        bool sheltering = CritterRules.Sheltering(CritterKind.Crow, world.ActiveEvent);
        bool crowsOut = AmbientPlan.CrowsOut(hour);
        List<(Vector2 Position, float Speed)> people = [.. People(), .. Dead()];
        foreach (AmbientCrow crow in crows.Values)
        {
            foreach (LoudSound bang in bangs)
            {
                crow.Hear(bang);
            }

            crow.Step(dt, crowsOut, people, sheltering);
        }
    }

    private void UpdateRats(float dt, IReadOnlyList<LoudSound> bangs)
    {
        List<(Vector2 Position, float Speed)> people = [.. People(), .. Dead()];
        bool sheltering = CritterRules.Sheltering(CritterKind.Rat, world.ActiveEvent);
        foreach (AmbientRat rat in rats.Values)
        {
            foreach (LoudSound bang in bangs)
            {
                rat.Hear(bang);
            }

            rat.Step(dt, people, sheltering);
            if (rat.TakeDive())
            {
                world.PlaySound("splash", rat.Position, zone.Id, 0.18f);
            }
        }
    }

    // The bats of the tunnel ledges hear everybody under them, the dead too, and every bang.
    private void UpdateRoosts(float dt, float hour, Color counter, IReadOnlyList<LoudSound> bangs)
    {
        if (colonies.Count == 0)
        {
            return;
        }

        List<BatSense> senses = [.. world.PlayersInZone(zone.Id).Where(p => !p.Dead && !p.IsHiding).Select(p => new BatSense(p.Position, speeds.GetValueOrDefault(p), p.FlashlightOn ? p.BeamRadius : 0f, p.Crouched))];
        senses.AddRange(Dead().Select(z => new BatSense(z.Position, z.Speed, 0f, false)));
        foreach (BatColony colony in colonies.Values)
        {
            colony.Shade(counter);
            LoudSound? bang = bangs.Where(b => b.Reaches(colony.Position.X)).Cast<LoudSound?>().FirstOrDefault();
            colony.Step(dt, hour, senses, bang?.At, bang?.Reach);
            if (colony.TakeSound() is { } made)
            {
                world.PlaySound(made.Name, new Vector2(colony.Position.X, zone.Floor.Position.Y), zone.Id, made.Volume);
            }
        }
    }

    private void UpdateBats(float dt, float hour, Color counter)
    {
        bool batsOut = AmbientPlan.BatsOut(hour) && !CritterRules.BatsSheltering(world.ActiveEvent);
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

        bool calm = GameSettings.Current.ReduceFlashing;
        foreach ((int i, Sprite2D halo) in halos)
        {
            LampGlow lamp = lamps[i];
            float strength = night * (power || !LampPlan.NeedsPower(lamp) ? 1f : 0f) * LampPlan.Level(lamp.Kind, time, lamp.Seed, calm);
            halo.Modulate = new Color(counter.R, counter.G, counter.B, strength * 0.9f);
            Color tone = AmbientArt.ToneColor(lamp.Tone);
            lampPools[i].Modulate = new Color(counter.R * tone.R, counter.G * tone.G, counter.B * tone.B, NightLights.PoolStrength(night, strength));
        }

        foreach ((int i, Sprite2D pool) in signPools)
        {
            BladeSign sign = blades[i];
            Color tube = AmbientArt.NeonColors[sign.Color % AmbientArt.NeonColors.Length];
            float level = night * (power ? 1f : 0f) * AmbientPlan.NeonLevel(sign.Lit, time, sign.Seed);
            pool.Modulate = new Color(counter.R * tube.R, counter.G * tube.G, counter.B * tube.B, level * 0.75f);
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

    // A cold snap dusts the road: a pale bluish wash, a drift along the curb and scattered thin patches, laid from the camera cell so they hold still as the street scrolls. It melts away after the weather ends.
    private void PaintSnow(DrawLayer layer)
    {
        PaintWeatherMarks(layer);
        float cover = world.GroundSnow;
        if (zone.Kind != ZoneKind.Street || cover <= 0.005f)
        {
            return;
        }

        // Whole cells, so the wash stays good until the camera reaches the next one.
        (int first, int last) = GroundCells();
        float left = first * 40f;
        float right = (last + 1) * 40f;
        float top = CityMap.BaseY + 4;
        layer.DrawRect(new Rect2(left, top, right - left, CityMap.FloorBottom - CityMap.BaseY + 6), new Color(0.84f, 0.9f, 0.98f, 0.3f * cover));
        layer.DrawRect(new Rect2(left, top, right - left, 3f), new Color(0.95f, 0.97f, 1f, 0.55f * cover));
        for (int cell = first; cell <= last; cell++)
        {
            SeededRandom random = SeededRandom.From(zone.Seed, 7100 + cell);
            for (int i = 0; i < 3; i++)
            {
                float width = random.Range(8f, 30f);
                float x = (cell * 40f) + random.Range(0f, 40f);
                float y = random.Range(top + 3f, CityMap.FloorBottom + 2f);
                float height = random.Range(2f, 5f);
                if (random.Chance(0.6f))
                {
                    layer.DrawRect(new Rect2(x, y, width, height), new Color(0.94f, 0.97f, 1f, random.Range(0.25f, 0.5f) * cover));
                }
            }
        }
    }

    // Sand, leaves, ice and ash gather at the foot of the walls and along the curb first, then thinly over the road. Each patch has its own level at which it appears, so they build up one by one and go the same way.
    private void PaintWeatherMarks(DrawLayer layer)
    {
        if (zone.Kind != ZoneKind.Street)
        {
            return;
        }

        (int first, int last) = GroundCells();
        for (int kind = 0; kind < WeatherMarkRules.Count; kind++)
        {
            WeatherMark mark = (WeatherMark)kind;
            float cover = world.GroundMark(mark);
            if (cover <= 0.005f)
            {
                continue;
            }

            for (int cell = first; cell <= last; cell++)
            {
                SeededRandom random = SeededRandom.From(zone.Seed, 7600 + kind, cell);
                for (int i = 0; i < 4; i++)
                {
                    float x = (cell * 40f) + random.Range(0f, 40f);
                    float y = CityMap.BaseY + i switch { 0 => random.Range(5f, 11f), 1 => random.Range(46f, 56f), _ => random.Range(16f, 140f) };
                    int look = random.Int(0, WeatherMarkArt.Looks);
                    float from = random.Range(0f, 0.8f) + (i > 1 ? 0.15f : 0f);
                    if (cover > from)
                    {
                        ImageTexture texture = WeatherMarkArt.Of(mark, look);
                        float alpha = Math.Clamp((cover - from) * 5f, 0f, 1f);
                        layer.DrawTexture(texture, new Vector2(MathF.Round(x - (texture.GetWidth() / 2f)), MathF.Round(y - (texture.GetHeight() / 2f))), new Color(1f, 1f, 1f, alpha));
                    }
                }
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
                float fill = WeatherRules.PuddleFill(wetness, puddle.Phase);
                if (fill <= 0f)
                {
                    continue;
                }

                float radius = puddle.Width * 0.72f * fill;
                if (radius < 3f)
                {
                    continue;
                }

                layer.DrawSetTransform(puddle.Position, 0f, new Vector2(1f, 0.36f));
                DrawPool(layer, puddle.Phase, Vector2.Zero, radius + 1.2f, new Color(0.5f, 0.6f, 0.76f, 0.3f * fill));
                DrawPool(layer, puddle.Phase, Vector2.Zero, radius, new Color(0.04f, 0.07f, 0.15f, 0.72f * fill));
                DrawPool(layer, puddle.Phase + 0.37f, new Vector2(-radius * 0.18f, -radius * 0.25f), radius * 0.55f, new Color(0.55f, 0.68f, 0.86f, 0.3f * fill));
                if (night > 0.35f && lamps != null)
                {
                    PaintLampReflections(layer, puddle, radius, fill);
                }

                if (rain > 0.3f)
                {
                    // Single drops striking here and there, each spreading a small ripple before the next lands somewhere else.
                    for (int drop = 0; drop < 3; drop++)
                    {
                        float clock = (time * 1.6f) + puddle.Phase + (drop / 3f);
                        float t = clock % 1f;
                        int cycle = (int)clock;
                        Vector2 at = new((Noise(puddle.Phase + drop, cycle) - 0.5f) * radius, (Noise(puddle.Phase - drop, cycle + 7) - 0.5f) * radius);
                        layer.DrawArc(at, 1f + (t * Math.Min(4f, radius * 0.3f)), 0f, MathF.Tau, 10, new Color(0.8f, 0.88f, 1f, (1f - t) * 0.6f * rain), 1f);
                    }
                }

                layer.DrawSetTransform(Vector2.Zero);
            }
        }
    }

    private static float Noise(float seed, int step)
    {
        float value = MathF.Sin((seed * 78.233f) + (step * 12.9898f)) * 43758.547f;
        return value - MathF.Floor(value);
    }

    // Standing water finds the low spots, so its edge wanders instead of making a circle. The phase gives each puddle its own outline.
    private void DrawPool(DrawLayer layer, float phase, Vector2 center, float radius, Color color)
    {
        for (int i = 0; i < poolEdge.Length; i++)
        {
            float angle = i * MathF.Tau / poolEdge.Length;
            float reach = radius * (0.72f + (0.5f * Noise(phase, i / 2)) + (0.08f * Noise(phase, i + 31)));
            poolEdge[i] = center + new Vector2(MathF.Cos(angle) * reach, MathF.Sin(angle) * reach);
        }

        layer.DrawColoredPolygon(poolEdge, color);
    }

    // A lit street lamp near a puddle shows in it at night as a short warm streak, leaning toward the lamp: the light of the lamp on the water, not an effect.
    private void PaintLampReflections(DrawLayer layer, RainPuddle puddle, float radius, float fill)
    {
        bool power = world.ActiveEvent is not (WorldEventKind.Blackout or WorldEventKind.PowerOutage);
        foreach (LampGlow lamp in lamps!)
        {
            float gap = lamp.Position.X - puddle.Position.X;
            if (MathF.Abs(gap) > 90f || !(lamp.Warm || power))
            {
                continue;
            }

            float lean = Math.Clamp(gap * 0.3f, -radius * 0.6f, radius * 0.6f);
            float alpha = 0.95f * fill * Math.Clamp((night - 0.35f) * 2f, 0f, 1f) * (1f - (MathF.Abs(gap) / 120f));
            float glow = 0.4f;
            Color warm = new(Math.Min(2.2f, lampCounter.R * glow), Math.Min(2.2f, lampCounter.G * glow * 0.8f), Math.Min(2.2f, lampCounter.B * glow * 0.45f), alpha * 0.7f);
            layer.DrawRect(new Rect2(lean - 2f, -radius * 0.4f, 4f, radius * 0.8f), warm);
            layer.DrawRect(new Rect2(lean - 0.5f, -radius * 0.4f, 1f, radius * 0.8f), warm with { A = alpha * 0.9f });
            return;
        }
    }
}
