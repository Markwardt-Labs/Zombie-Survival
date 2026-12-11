namespace Markwardt.ZombieSurvival;

/// <summary>
/// One animal inside a building (<see cref="IndoorLife"/>). The node stays at the floor point it sorts by and the picture moves above it, so a bird in the rafters still belongs to the room under it.
/// It bolts from people and the dead and comes back when the room is quiet. It is only a picture and a small sound: nothing on the host or in the save knows it.
/// </summary>
public sealed partial class IndoorCreature : Node2D
{
    private enum State
    {
        Quiet,
        Moving,
        Fleeing,
        Away,
        Rising,
        Perched,
        Landing,
    }

    private static readonly float webTop = 92f;

    private readonly RandomNumberGenerator random = new();

    private readonly Sprite2D body = new() { Centered = false };

    private readonly Vector2 home;

    private readonly ZoneInfo zone;

    private State state = State.Quiet;

    private float timer;

    private float clock;

    private float direction = 1f;

    private float height;

    private float thread = 8f;

    private float threadGoal = 8f;

    private Vector2 goal;

    private string? sound;

    private float soundVolume;

    private float voice;

    public IndoorCreature(IndoorSpot spot, ZoneInfo zone)
    {
        Spot = spot;
        this.zone = zone;
        random.Seed = (ulong)spot.Seed;
        home = spot.At;
        Position = home;
        direction = random.Randf() < 0.5f ? -1f : 1f;
        timer = random.RandfRange(0.3f, 3f);
        voice = random.RandfRange(4f, 20f);
        switch (spot.Kind)
        {
            case IndoorKind.Mouse:
                state = State.Away;
                break;
            case IndoorKind.Roach:
                CritterArt.Prepare(CritterKind.Roach, spot.Seed % 2);
                break;
            case IndoorKind.Rat:
                CritterArt.Prepare(CritterKind.Rat, spot.Seed % 2);
                break;
            case IndoorKind.Pigeon:
                CritterArt.Prepare(CritterKind.Pigeon, spot.Seed % 3);
                break;
            case IndoorKind.Spider:
                Texture2D web = IndoorArt.WebTexture(spot.Seed % 2);
                AddChild(new Sprite2D { Texture = web, Centered = false, FlipH = spot.Mirrored, Position = new Vector2(spot.Mirrored ? -web.GetWidth() : 0f, -webTop) });
                break;
        }

        AddChild(body);
        Pose();
    }

    /// <summary>Gets where it lives.</summary>
    public IndoorSpot Spot { get; }

    /// <summary>Gets whether it can be seen now (not down its hole or gone), for automated runs.</summary>
    public bool Out => Spot.Kind is IndoorKind.Spider or IndoorKind.Flies || state != State.Away;

    /// <summary>Gets whether a bird sits up out of reach.</summary>
    public bool Roosting => state == State.Perched;

    /// <summary>Returns the sound it made since the last ask, with how loud, or null.</summary>
    public (string Name, float Volume)? TakeSound()
    {
        if (sound is not { } name)
        {
            return null;
        }

        sound = null;
        return (name, soundVolume);
    }

    /// <summary>Frightens it with a bang that carries to it: a bird claps up, a mouse makes for its hole, rats and roaches run and a spider winds home.</summary>
    public void Hear(LoudSound bang)
    {
        if (!bang.Reaches(Position.X))
        {
            return;
        }

        switch (Spot.Kind)
        {
            case IndoorKind.Pigeon when state is State.Quiet or State.Moving or State.Landing:
                Rise(bang.At.X);
                break;
            case IndoorKind.Mouse when state is State.Quiet or State.Moving:
                state = State.Fleeing;
                Say("pet_squeak", 0.2f);
                break;
            case IndoorKind.Rat when state is State.Quiet or State.Moving:
                Bolt(bang.At.X, 135f, "ratsqueak", 0.28f);
                break;
            case IndoorKind.Roach when state is State.Quiet or State.Moving:
                Bolt(bang.At.X, 130f, "skitter", 0.22f);
                break;
            case IndoorKind.Spider:
                threadGoal = 2f;
                timer = random.RandfRange(6f, 12f);
                break;
        }
    }

    /// <summary>Gets whether it is making off, for automated runs and tests.</summary>
    public bool Fleeing => state is State.Fleeing or State.Rising;

    /// <summary>Moves it on; <paramref name="people"/> holds where everybody, living or dead, stands on this floor.</summary>
    public void Step(float dt, IReadOnlyList<Vector2> people)
    {
        clock += dt;
        timer -= dt;
        switch (Spot.Kind)
        {
            case IndoorKind.Mouse:
                StepMouse(dt, people);
                break;
            case IndoorKind.Roach:
                StepCrawler(dt, people, 44f, 32f, 22f, 130f, "skitter", 0.22f);
                break;
            case IndoorKind.Rat:
                StepCrawler(dt, people, 78f, 80f, 30f, 135f, "ratsqueak", 0.28f);
                break;
            case IndoorKind.Pigeon:
                StepPigeon(dt, people);
                break;
            case IndoorKind.Spider:
                StepSpider(dt, people);
                break;
            default:
                voice -= dt;
                if (voice <= 0f)
                {
                    voice = random.RandfRange(7f, 16f);
                    Say("flybuzz", 0.18f);
                }

                QueueRedraw();
                break;
        }

        Pose();
    }

    public override void _Draw()
    {
        if (Spot.Kind == IndoorKind.Spider)
        {
            float x = Spot.Mirrored ? -17f : 17f;
            DrawLine(new Vector2(x, -webTop + 8f), new Vector2(x, -webTop + 8f + thread), new Color(0.86f, 0.88f, 0.9f, 0.45f), 1f);
        }
        else if (Spot.Kind == IndoorKind.Flies)
        {
            for (int i = 0; i < 5; i++)
            {
                float phase = (Spot.Seed % 97) + (i * 1.9f);
                float x = MathF.Round((MathF.Sin((clock * (2.3f + (i * 0.35f))) + phase) * 11f) + (MathF.Sin((clock * 5.1f) + (phase * 2f)) * 3f));
                float y = MathF.Round(-26f + (MathF.Cos((clock * (3.1f + (i * 0.2f))) + phase) * 7f) + (MathF.Sin((clock * 6.7f) + phase) * 2f));
                DrawRect(new Rect2(x, y, 2f, 1f), new Color(0.08f, 0.07f, 0.09f));
                if (((int)(clock * 14f) + i) % 2 == 0)
                {
                    DrawRect(new Rect2(x, y - 1f, 1f, 1f), new Color(0.75f, 0.78f, 0.82f, 0.7f));
                }
            }
        }
    }

    private static float Nearest(IReadOnlyList<Vector2> people, Vector2 at)
    {
        float best = float.MaxValue;
        foreach (Vector2 person in people)
        {
            best = Math.Min(best, person.DistanceTo(at));
        }

        return best;
    }

    private static float ThreatX(IReadOnlyList<Vector2> people, Vector2 at)
        => people.Count == 0 ? at.X : people.MinBy(p => p.DistanceSquaredTo(at)).X;

    private void Say(string name, float volume)
    {
        sound = name;
        soundVolume = volume;
    }

    // Out of its hole, along the foot of the wall, a stop to sniff, and straight back at the first footfall.
    private void StepMouse(float dt, IReadOnlyList<Vector2> people)
    {
        float near = Nearest(people, Position);
        if (state is State.Quiet or State.Moving && near < 76f)
        {
            state = State.Fleeing;
            Say("pet_squeak", 0.2f);
        }

        switch (state)
        {
            case State.Away:
                if (timer <= 0f && Nearest(people, home) > 110f)
                {
                    state = State.Quiet;
                    Position = home;
                    timer = random.RandfRange(0.6f, 1.8f);
                }
                else if (timer <= 0f)
                {
                    timer = 1.5f;
                }

                break;
            case State.Quiet:
                if (timer <= 0f)
                {
                    if (random.Randf() < 0.16f)
                    {
                        goal = home;
                        state = State.Fleeing;
                    }
                    else if (Foray() is { } to)
                    {
                        goal = to;
                        state = State.Moving;
                    }
                    else
                    {
                        timer = 0.2f;
                    }
                }

                break;
            case State.Moving:
                if (MoveTo(goal, 62f, dt))
                {
                    state = State.Quiet;
                    timer = random.RandfRange(0.5f, 2.4f);
                }

                break;
            default:
                if (MoveTo(home, 150f, dt))
                {
                    state = State.Away;
                    timer = random.RandfRange(5f, 14f);
                }

                break;
        }
    }

    // A short way along the foot of the wall and a little out from it, never into the room next door.
    private Vector2? Foray()
    {
        RoomSection? room = zone.SectionAt(home.X, home.Y);
        for (int attempt = 0; attempt < 6; attempt++)
        {
            Vector2 to = home + new Vector2(random.RandfRange(-60f, 60f), random.RandfRange(6f, 20f));
            if (zone.CanStand(to) && room == zone.SectionAt(to.X, to.Y))
            {
                return to;
            }
        }

        return null;
    }

    // Roaches and rats: short dashes about their patch, a fast run into the dark when somebody comes, and back later.
    private void StepCrawler(float dt, IReadOnlyList<Vector2> people, float alarm, float reach, float stroll, float flee, string cry, float volume)
    {
        if (state is State.Quiet or State.Moving && Nearest(people, Position) < alarm)
        {
            Bolt(ThreatX(people, Position), flee, cry, volume);
        }

        switch (state)
        {
            case State.Away:
                if (timer <= 0f && Nearest(people, home) > alarm + 60f)
                {
                    state = State.Quiet;
                    Position = home;
                    timer = random.RandfRange(0.4f, 2f);
                }
                else if (timer <= 0f)
                {
                    timer = 2f;
                }

                break;
            case State.Quiet:
                if (timer <= 0f)
                {
                    goal = home + new Vector2(random.RandfRange(-reach, reach), random.RandfRange(-8f, 8f));
                    state = zone.CanStandBody(goal) ? State.Moving : State.Quiet;
                    timer = 0.6f;
                }

                break;
            case State.Moving:
                if (MoveTo(goal, stroll, dt))
                {
                    state = State.Quiet;
                    timer = random.RandfRange(0.6f, 3f);
                }

                break;
            default:
                Vector2 next = Position + ((goal - Position).Normalized() * flee * dt);
                if (zone.CanStand(next))
                {
                    Position = next;
                }

                if (timer <= 0f)
                {
                    state = State.Away;
                    timer = random.RandfRange(8f, 18f);
                }

                break;
        }
    }

    private void Bolt(float threatX, float flee, string cry, float volume)
    {
        state = State.Fleeing;
        direction = Position.X >= threatX ? 1f : -1f;
        timer = random.RandfRange(0.5f, 0.9f);
        goal = Position + new Vector2(direction * flee, -flee * 0.25f);
        Say(cry, volume);
    }

    // A pigeon pecks about until somebody comes, then claps up to a beam on the back wall (or out through the roof from a room with no back wall) and waits.
    private void StepPigeon(float dt, IReadOnlyList<Vector2> people)
    {
        if (state is State.Quiet or State.Moving or State.Landing && Nearest(people, Position) < 66f)
        {
            Rise(ThreatX(people, Position));
        }

        bool rafters = zone.SectionAt(home.X, home.Y)?.Row == 0;
        float perch = 58f + (Spot.Seed % 22);
        switch (state)
        {
            case State.Quiet:
                voice -= dt;
                if (voice <= 0f)
                {
                    voice = random.RandfRange(10f, 28f);
                    Say("pet_coo", 0.2f);
                }

                if (timer <= 0f)
                {
                    if (random.Randf() < 0.35f)
                    {
                        goal = home + new Vector2(random.RandfRange(-34f, 34f), random.RandfRange(-7f, 7f));
                        state = zone.CanStandBody(goal) ? State.Moving : State.Quiet;
                    }

                    timer = random.RandfRange(0.4f, 1.8f);
                }

                break;
            case State.Moving:
                if (MoveTo(goal, 14f, dt))
                {
                    state = State.Quiet;
                    timer = random.RandfRange(0.6f, 2f);
                }

                break;
            case State.Rising:
                height += 95f * dt;
                Position += new Vector2(direction * 46f * dt, rafters ? (ZoneInfo.FloorTop + 2f - Position.Y) * Math.Min(1f, dt * 3.5f) : 0f);
                Position = new Vector2(Math.Clamp(Position.X, Spot.At.X - 90f, Spot.At.X + 90f), Position.Y);
                if (rafters && height >= perch)
                {
                    height = perch;
                    state = State.Perched;
                    timer = random.RandfRange(9f, 18f);
                }
                else if (!rafters && height >= 130f)
                {
                    state = State.Away;
                    timer = random.RandfRange(14f, 26f);
                }

                break;
            case State.Perched:
                if (timer <= 0f && Nearest(people, home) > 120f)
                {
                    state = State.Landing;
                }
                else if (timer <= 0f)
                {
                    timer = 3f;
                }

                break;
            case State.Away:
                if (timer <= 0f && Nearest(people, home) > 120f)
                {
                    height = 100f;
                    Position = home;
                    state = State.Landing;
                }
                else if (timer <= 0f)
                {
                    timer = 3f;
                }

                break;
            default:
                bool there = MoveTo(home, 60f, dt);
                height = Math.Max(0f, height - (80f * dt));
                if (there && height <= 0f)
                {
                    state = State.Quiet;
                    timer = 1f;
                }

                break;
        }
    }

    private void Rise(float threatX)
    {
        state = State.Rising;
        direction = Position.X >= threatX ? 1f : -1f;
        Say(CritterRules.FlushSound, 0.45f);
    }

    // The spider lets itself down a way, hangs, and winds back up; anyone under it sends it home at once.
    private void StepSpider(float dt, IReadOnlyList<Vector2> people)
    {
        bool alarmed = Nearest(people, home + new Vector2(Spot.Mirrored ? -17f : 17f, 24f)) < 84f;
        if (alarmed)
        {
            threadGoal = 2f;
        }
        else if (timer <= 0f)
        {
            threadGoal = random.Randf() < 0.4f ? 4f : random.RandfRange(16f, 40f);
            timer = random.RandfRange(4f, 10f);
        }

        float before = thread;
        thread = Mathf.MoveToward(thread, threadGoal, (alarmed ? 46f : 7f) * dt);
        state = Math.Abs(before - thread) > 0.001f ? State.Moving : State.Quiet;
        QueueRedraw();
    }

    private bool MoveTo(Vector2 to, float speed, float dt)
    {
        Vector2 step = to - Position;
        if (Math.Abs(step.X) > 0.5f)
        {
            direction = Math.Sign(step.X);
        }

        Position = Position.MoveToward(to, speed * dt);
        return Position.DistanceTo(to) < 0.5f;
    }

    private void Pose()
    {
        Texture2D? texture = null;
        float lift = 0f;
        float shift = 0f;
        bool running = state is State.Moving or State.Fleeing;
        switch (Spot.Kind)
        {
            case IndoorKind.Mouse:
                int frame = running ? 2 + ((int)(clock * 14f) % 2) : (int)(clock * 2.2f) % 4 == 0 ? 1 : 0;
                texture = IndoorArt.MouseTexture(Spot.Seed % 2, frame);
                break;
            case IndoorKind.Roach:
                texture = CritterFrame(CritterKind.Roach, Spot.Seed % 2, running ? 2 + ((int)(clock * 14f) % 2) : (int)(clock * 1.7f) % 3 == 0 ? 1 : 0);
                break;
            case IndoorKind.Rat:
                texture = CritterFrame(CritterKind.Rat, Spot.Seed % 2, running ? 2 + ((int)(clock * 12f) % 2) : (int)(clock * 1.4f) % 4 == 0 ? 1 : 0);
                break;
            case IndoorKind.Pigeon:
                bool flying = state is State.Rising or State.Landing;
                int pose = flying ? 3 + ((int)(clock * 10f) % 2) : state == State.Moving ? ((int)(clock * 6f) % 2) * 2 : state == State.Quiet && (int)(clock * 1.9f) % 3 == 0 ? 1 : 0;
                texture = CritterFrame(CritterKind.Pigeon, Spot.Seed % 3, pose);
                lift = height;
                break;
            case IndoorKind.Spider:
                texture = IndoorArt.SpiderTexture(state == State.Moving ? (int)(clock * 7f) % 2 : 0);
                shift = Spot.Mirrored ? -17f : 17f;
                lift = webTop - 14f - thread;
                break;
        }

        body.Visible = texture != null && state != State.Away;
        if (texture != null)
        {
            body.Texture = texture;
            body.FlipH = direction < 0f && Spot.Kind != IndoorKind.Spider;
            body.Position = new Vector2(MathF.Round(shift - (texture.GetWidth() / 2f)), MathF.Round(-texture.GetHeight() - lift));
        }
    }

    private static Texture2D CritterFrame(CritterKind kind, int variant, int frame)
        => CritterArt.Texture(CritterArt.Key(kind, variant % CritterRules.Variants(kind), Math.Min(frame, CritterRules.Frames(kind) - 1)));
}
