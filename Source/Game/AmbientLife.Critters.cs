namespace Markwardt.ZombieSurvival;

public sealed partial class AmbientLife
{
    private readonly Dictionary<int, AmbientCritter> critters = [];

    private IReadOnlyList<CritterSpot>? critterSpots;

    // Builds the animals near the camera, a few per refresh, and frees the ones far behind it.
    private void RefreshCritters(float low, float top, ref int budget)
    {
        if (zone.Kind != ZoneKind.Street)
        {
            return;
        }

        critterSpots ??= AmbientCritters.Plan(world.City, zone);
        if (critterSpots.Count > 0)
        {
            Sync(critterSpots, c => c.Position.X, critters, low, top, ref budget, (c, _) => new AmbientCritter(c, view.Entities));
        }
    }

    // The dead as the animals hear them: one that hunts crashes about, the rest shuffle.
    private IEnumerable<(Vector2 Position, float Speed)> Dead()
        => world.ZombiesInZone(zone.Id).Where(z => z.Alive && z.State != ZombieState.Dormant).Select(z => (z.Position, z.State is ZombieState.Chase or ZombieState.Attack ? StartleRules.HuntingSpeed : 0f));

    private void UpdateCritters(float dt, float hour, IReadOnlyList<LoudSound> bangs)
    {
        if (critters.Count == 0)
        {
            return;
        }

        List<(Vector2 Position, float Speed)> people = [.. People()];
        List<(Vector2 Position, float Speed)> dead = [.. Dead()];
        List<(Vector2 Position, float Reach)> lights = night > CritterRules.EyeNight ? [.. world.PlayersInZone(zone.Id).Where(p => p.FlashlightOn && !p.Dead && !p.IsHiding).Select(p => (p.Position, p.BeamRadius * CritterRules.EyeReach))] : [];
        float calm = CritterRules.Calm(world.Phase, world.Status.Day);
        foreach (AmbientCritter critter in critters.Values)
        {
            foreach (LoudSound bang in bangs)
            {
                critter.Hear(bang);
            }

            critter.Step(dt, hour, night, wetness, cameraX, people, calm, world.ActiveEvent, dead);
            critter.Shine(lights, world.Lighting.Ambient);
            if (critter.TakeCall() is { } call)
            {
                world.PlaySound(call.Sound, critter.Position, zone.Id, call.Volume);
            }
        }
    }
}

/// <summary>
/// One small street animal at its spot: it sits, looks about, strolls a few steps, pecks or naps, bolts when somebody comes close or runs by (birds fly off, the rest run or hop away and are gone), and comes back only when it is quiet again. It is only about at the hours of its kind
/// (<see cref="CritterRules.Active"/>), fades in and out, and hides while the camera is far away.
/// </summary>
internal sealed partial class AmbientCritter : Node2D
{
    private enum State
    {
        Idle,
        Walking,
        Resting,
        Fleeing,
        Away,
        Bristling,
    }

    private readonly CritterSpot spot;

    private readonly Sprite2D sprite = new() { Centered = false };

    private readonly RandomNumberGenerator random = new();

    private readonly Texture2D[] frames;

    private State state = State.Away;

    private float timer;

    private float awayTime;

    private float direction = 1f;

    private float fade;

    private float walkClock;

    private int shown = -1;

    private float callTimer;

    private DrawLayer? eyes;

    private CritterCall? call;

    private CritterCall? pending;

    public AmbientCritter(CritterSpot spot, Node2D parent)
    {
        this.spot = spot;
        random.Seed = (ulong)spot.Seed;
        Position = spot.Position;
        CritterArt.Prepare(spot.Kind, spot.Variant);
        frames = [.. Enumerable.Range(0, CritterRules.Frames(spot.Kind)).Select(f => CritterArt.Texture(CritterArt.Key(spot.Kind, spot.Variant, f)))];
        Texture2D first = frames[0];
        sprite.Offset = new Vector2(-first.GetWidth() / 2f, -first.GetHeight());
        AddChild(sprite);
        Visible = false;
        Modulate = new Color(1f, 1f, 1f, 0f);
        direction = random.Randf() < 0.5f ? -1f : 1f;
        timer = random.RandfRange(0.5f, 4f);
        call = CritterRules.Call(spot.Kind);
        callTimer = call == null ? 0f : random.RandfRange(call.MinGap * 0.3f, call.MaxGap);
        parent.AddChild(this);
    }

    /// <summary>Returns the call the animal made since the last ask (its voice, or the flurry of a bird breaking cover), or null.</summary>
    public CritterCall? TakeCall()
    {
        CritterCall? made = pending;
        pending = null;
        return made;
    }

    /// <summary>Sends a bird into the air at a gunshot nearby: it bolts away from the muzzle like a startled bird, whatever the hour of its calm, and the flurry of wings is heard.</summary>
    public void Flush(Vector2 from)
    {
        if (state is State.Away or State.Fleeing || !Visible || !CritterRules.Flushes(spot.Kind, Position.DistanceTo(from)))
        {
            return;
        }

        direction = Position.X >= from.X ? 1f : -1f;
        state = State.Fleeing;
        timer = random.RandfRange(1.6f, 2.6f);
        ZIndex = 2;
        pending = new CritterCall(CritterRules.FlushSound, 0.5f, 0f, 0f);
    }

    /// <summary>Frightens the animal with a bang that carries to it: a bird takes off and the rest run. An owl sits out anything short of the very loudest.</summary>
    public void Hear(LoudSound bang)
    {
        if (state is State.Away or State.Fleeing || !Visible || !bang.Reaches(Position.X) || (spot.Kind == CritterKind.Owl && bang.Reach < CritterRules.FlushRange * 2f))
        {
            return;
        }

        if (CritterRules.Flushes(spot.Kind, 0f))
        {
            Flush(Position + new Vector2(bang.At.X >= Position.X ? 1f : -1f, 0f));
        }
        else
        {
            Startle([(bang.At, 0f)]);
        }
    }

    /// <summary>Gets the planned spot this animal lives at.</summary>
    public CritterSpot Spot => spot;

    /// <summary>Gets whether the animal is on screen and not gone.</summary>
    public bool Present => state != State.Away;

    /// <summary>Gets whether the animal stands with its back up at the dead.</summary>
    public bool IsBristling => state == State.Bristling;

    /// <summary>Gets whether its eyes shine back at a light right now.</summary>
    public bool EyesLit => eyes is { Visible: true };

    /// <summary>Shows the eyes shining back at a flashlight that reaches the animal, which turns its head to it when it has nothing else to do.</summary>
    public void Shine(IReadOnlyList<(Vector2 Position, float Reach)> lights, Color ambient)
    {
        Vector2? from = null;
        if (state is State.Idle or State.Walking or State.Bristling && CritterRules.EyesShine(spot.Kind) && shown != CritterRules.Sleeping(spot.Kind))
        {
            foreach ((Vector2 position, float reach) in lights)
            {
                if (position.DistanceTo(Position) < reach)
                {
                    from = position;
                    break;
                }
            }
        }

        if (from is not { } light)
        {
            if (eyes != null)
            {
                eyes.Visible = false;
            }

            return;
        }

        if (state == State.Idle)
        {
            direction = light.X >= Position.X ? 1f : -1f;
            sprite.FlipH = direction < 0f;
        }

        if (eyes == null)
        {
            eyes = new DrawLayer(PaintEyes, 1) { Material = new CanvasItemMaterial { LightMode = CanvasItemMaterial.LightModeEnum.Unshaded } };
            AddChild(eyes);
        }

        float lift = 1f / Math.Max(0.2f, ambient.Luminance);
        eyes.Modulate = new Color(lift, lift, lift);
        eyes.Visible = true;
        eyes.QueueRedraw();
    }

    private void PaintEyes(DrawLayer layer)
    {
        (Vector2I at, int pair) = CritterArt.EyesOf(spot.Kind, Math.Max(0, shown));
        Vector2 size = frames[0].GetSize();
        Color shine = new(0.8f, 1f, 0.52f);
        for (int i = 0; i < (pair > 0 ? 2 : 1); i++)
        {
            int x = at.X - (i * pair);
            float left = -size.X / 2f;
            layer.DrawRect(new Rect2(left + (direction < 0f ? size.X - 1 - x : x), -size.Y + at.Y, 1f, 1f), shine);
        }
    }

    public void Step(float dt, float hour, float night, float wetness, float cameraX, IReadOnlyList<(Vector2 Position, float Speed)> people, float calm = 0f, WorldEventKind weather = WorldEventKind.None, IReadOnlyList<(Vector2 Position, float Speed)>? dead = null)
    {
        bool about = CritterRules.Active(spot.Kind, hour, night, wetness) && !CritterRules.Sheltering(spot.Kind, weather) && Math.Abs(spot.Position.X - cameraX) < 520f;
        (float close, float run) = CritterRules.Soothed(CritterRules.Alarm(spot.Kind).Item1, CritterRules.Alarm(spot.Kind).Item2, calm);
        if (state == State.Away)
        {
            awayTime += dt;
            fade = Math.Max(0f, fade - (dt * 2f));
            Modulate = new Color(1f, 1f, 1f, fade);
            if (fade <= 0f && Visible)
            {
                Visible = false;
            }

            bool quiet = people.All(p => p.Position.DistanceTo(spot.Position) > 120f) && (dead == null || dead.All(z => z.Position.DistanceTo(spot.Position) > 120f));
            if (about && quiet && awayTime > (4f + (spot.Seed % 7)) * (1f - (0.5f * calm)))
            {
                Appear();
            }

            return;
        }

        if (!about)
        {
            // The hour of the animal is over or the weather turned: it slips away unseen and may come back at its next hour.
            state = State.Away;
            awayTime = 0f;
            return;
        }

        fade = Math.Min(1f, fade + (dt * 2f));
        Modulate = new Color(1f, 1f, 1f, fade);
        if (state != State.Fleeing && people.Any(p => StartleRules.Bolts(p.Position.DistanceTo(Position), p.Speed, close, run)))
        {
            Startle(people);
        }
        else if (state is not (State.Fleeing or State.Bristling) && dead != null && dead.Any(z => StartleRules.Bolts(z.Position.DistanceTo(Position), z.Speed, close, run)))
        {
            // A quiet spell does not calm anything about the dead, but the alarm distances already hold.
            if (CritterRules.Bristling(spot.Kind) is var arch and >= 0)
            {
                Vector2 from = dead.MinBy(z => z.Position.DistanceTo(Position)).Position;
                direction = from.X >= Position.X ? 1f : -1f;
                state = State.Bristling;
                timer = random.RandfRange(0.7f, 1.2f);
                Show(arch);
                pending = new CritterCall(CritterRules.HissSound, 0.35f, 0f, 0f);
            }
            else
            {
                Startle(dead);
            }
        }

        timer -= dt;
        if (call != null && state is State.Idle or State.Walking)
        {
            callTimer -= dt;
            if (callTimer <= 0f)
            {
                pending = call;
                callTimer = random.RandfRange(call.MinGap, call.MaxGap);
            }
        }

        switch (state)
        {
            case State.Fleeing:
                Flee(dt);
                break;
            case State.Walking:
                Stroll(dt);
                break;
            case State.Bristling:
                if (timer <= 0f)
                {
                    Startle(dead is { Count: > 0 } ? dead : people);
                }

                break;
            default:
                Rest();
                break;
        }

        sprite.FlipH = direction < 0f;
    }

    private void Appear()
    {
        state = State.Idle;
        Position = spot.Position;
        Visible = true;
        ZIndex = 0;
        fade = 0.01f;
        timer = random.RandfRange(1f, 4f);
        Show(CritterRules.Idle(spot.Kind).Still);
    }

    private void Startle(IReadOnlyList<(Vector2 Position, float Speed)> from)
    {
        if (from.Count > 0)
        {
            direction = Position.X >= from.MinBy(p => p.Position.DistanceTo(Position)).Position.X ? 1f : -1f;
        }

        state = State.Fleeing;
        timer = random.RandfRange(0.9f, 1.8f);
        ZIndex = CritterRules.Flies(spot.Kind) ? 2 : 0;
        if (CritterRules.Flies(spot.Kind) && spot.Kind != CritterKind.Butterfly)
        {
            pending = new CritterCall(CritterRules.FlushSound, 0.3f, 0f, 0f);
        }
    }

    private void Flee(float dt)
    {
        (_, float flee) = CritterRules.Speeds(spot.Kind);
        walkClock += dt;
        if (CritterRules.Flies(spot.Kind))
        {
            Position += new Vector2(direction * flee * dt, -flee * 0.8f * dt);
            Show(3 + ((int)(walkClock * 9f) % 2));
        }
        else
        {
            Position += new Vector2(direction * flee * dt, 0f);
            (int a, int b) = CritterRules.Walk(spot.Kind);
            Show(((int)(walkClock * 12f) % 2) == 0 ? a : b);
        }

        if (timer <= 0f)
        {
            state = State.Away;
            awayTime = 0f;
        }
    }

    private void Stroll(float dt)
    {
        (float stroll, _) = CritterRules.Speeds(spot.Kind);
        walkClock += dt;
        float toHome = spot.Position.X - Position.X;
        if (Math.Abs(toHome) > spot.Reach)
        {
            direction = Math.Sign(toHome);
        }

        Position += new Vector2(direction * stroll * dt, 0f);
        (int a, int b) = CritterRules.Walk(spot.Kind);
        Show(((int)(walkClock * 6f) % 2) == 0 ? a : b);
        if (timer <= 0f)
        {
            state = State.Idle;
            timer = random.RandfRange(1.5f, 5f);
        }
    }

    // Sitting still: the head or a paw moves now and then (at most once every half second), and now and then the animal gets up for a stroll or, for a cat, curls up to sleep.
    private void Rest()
    {
        (int still, int move) = CritterRules.Idle(spot.Kind);
        int sleeping = CritterRules.Sleeping(spot.Kind);
        if (state == State.Resting)
        {
            Show(sleeping);
            if (timer <= 0f)
            {
                state = State.Idle;
                timer = random.RandfRange(1f, 3f);
            }

            return;
        }

        if (timer > 0f)
        {
            return;
        }

        float roll = random.Randf();
        if (roll < 0.3f)
        {
            state = State.Walking;
            direction = random.Randf() < 0.5f ? -1f : 1f;
            timer = random.RandfRange(0.8f, 2.6f);
        }
        else if (roll < 0.4f && sleeping >= 0)
        {
            state = State.Resting;
            timer = random.RandfRange(8f, 18f);
        }
        else
        {
            Show(shown == still ? move : still);
            timer = random.RandfRange(0.6f, 2.6f);
        }
    }

    private void Show(int frame)
    {
        if (frame == shown || frame < 0 || frame >= frames.Length)
        {
            return;
        }

        shown = frame;
        sprite.Texture = frames[frame];
    }
}
