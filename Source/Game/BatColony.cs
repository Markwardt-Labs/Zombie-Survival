namespace Markwardt.ZombieSurvival;

/// <summary>
/// The bats of one ledge of a tunnel (<see cref="TunnelLife"/>). They hang still, shift and show their eyes when somebody walks under them, and drop off and scatter at a bang, a runner or a light held on them,
/// coming back one at a time once it has been quiet. From dusk to dawn most of them are out. It is only a picture and a sound: nothing on the host or in the save knows it.
/// </summary>
public sealed partial class BatColony : Node2D
{
    private enum State
    {
        Hanging,
        Waiting,
        Flying,
        Away,
        Returning,
    }

    private sealed class Bat
    {
        public Vector2 Perch;

        public Vector2 At;

        public Vector2 Velocity;

        public State State;

        public float Timer;

        public float Age;

        public float Life;

        public float Phase;

        public bool Startled;
    }

    private static readonly Color eye = new(1f, 0.72f, 0.28f);

    private readonly BatRoost roost;

    private readonly AccessType access;

    private readonly Sprite2D? droppings;

    private readonly RandomNumberGenerator random = new();

    private readonly Bat[] bats;

    private Color tint = Colors.White;

    private Color glint = eye;

    private float clock;

    private float stir;

    private float lit;

    private float shy;

    private float traffic;

    private float voice;

    private string? sound;

    private float volume;

    public BatColony(BatRoost roost, AccessType access, float hour, Node2D? floor = null, float floorY = 0f)
    {
        this.roost = roost;
        this.access = access;
        random.Seed = (ulong)roost.Seed;
        Position = roost.At;
        int home = TunnelLife.Home(roost.Count, hour);
        bats = new Bat[roost.Count];
        float spacing = ((TunnelLife.HalfLedge * 2f) - 8f) / roost.Count;
        for (int i = 0; i < bats.Length; i++)
        {
            Vector2 perch = new(MathF.Round(-TunnelLife.HalfLedge + 4f + (spacing * (i + 0.5f)) + random.RandfRange(-1.5f, 1.5f)), (i % 3 == 1 ? 1f : 0f) - 1f);
            bats[i] = new Bat { Perch = perch, At = perch, Phase = random.RandfRange(0f, 10f), State = i < home ? State.Hanging : State.Away };
        }

        // The order they hang in is not the order they leave and come in.
        for (int i = bats.Length - 1; i > 0; i--)
        {
            int other = random.RandiRange(0, i);
            (bats[i], bats[other]) = (bats[other], bats[i]);
        }

        if (floor != null)
        {
            droppings = new Sprite2D { Texture = TunnelLifeArt.Droppings(roost.Seed % 3), Position = new Vector2(roost.At.X, floorY + 8f) };
            floor.AddChild(droppings);
        }
    }

    /// <summary>Gets how many hang on the ledge now.</summary>
    public int Hanging => bats.Count(b => b.State is State.Hanging or State.Waiting);

    /// <summary>Gets how many are in the air now.</summary>
    public int Flying => bats.Count(b => b.State is State.Flying or State.Returning);

    /// <summary>Gets whether they are shifting on their ledge.</summary>
    public bool Stirring => stir > 0f;

    /// <summary>Returns the sound they made since the last ask, with how loud, or null.</summary>
    public (string Name, float Volume)? TakeSound()
    {
        if (sound is not { } name)
        {
            return null;
        }

        sound = null;
        return (name, volume);
    }

    /// <summary>Keeps the eyes bright against the dark of the tunnel and the bodies from sinking into it.</summary>
    public void Shade(Color counter)
    {
        tint = Colors.White.Lerp(counter, 0.3f);
        glint = new Color(eye.R * counter.R, eye.G * counter.G, eye.B * counter.B);
    }

    /// <summary>Moves them on, given everybody near and where a shot or another bang was, with how far it carries, if there was one.</summary>
    public void Step(float dt, float hour, IReadOnlyList<BatSense> senses, Vector2? shotAt, float? reach = null)
    {
        clock += dt;
        stir = Math.Max(0f, stir - dt);
        shy = Math.Max(0f, shy - dt);
        traffic -= dt;
        voice -= dt;
        BatMood mood = TunnelLife.React(roost.At, senses, shotAt, reach);
        lit = mood == BatMood.Lit ? lit + dt : Math.Max(0f, lit - dt);
        if (mood == BatMood.Burst || lit > TunnelLife.LightPatience)
        {
            Vector2 cause = shotAt ?? (senses.Count == 0 ? roost.At : senses.MinBy(s => Math.Abs(s.Position.X - roost.At.X)).Position);
            Scare(cause.X);
        }
        else if (mood is BatMood.Stir or BatMood.Lit)
        {
            if (stir <= 0f && voice <= 0f && Hanging > 0)
            {
                Say("batchitter", 0.16f);
                voice = random.RandfRange(4f, 9f);
            }

            stir = 1.4f;
        }
        else if (traffic <= 0f && shy <= 0f)
        {
            Settle(TunnelLife.Home(roost.Count, hour), senses);
        }

        foreach (Bat bat in bats)
        {
            Move(bat, dt);
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        DrawTexture(TunnelLifeArt.Streaks(roost.Seed % 3), new Vector2(-TunnelLife.HalfLedge, 0f));
        DrawTexture(TunnelLifeArt.Ledge(access), new Vector2(-29f, -42f));
        foreach (Bat bat in bats)
        {
            if (bat.State is State.Hanging or State.Waiting)
            {
                DrawHanging(bat);
            }
            else if (bat.State != State.Away)
            {
                DrawFlying(bat);
            }
        }
    }

    public override void _Notification(int what)
    {
        if (what == NotificationPredelete && droppings != null && IsInstanceValid(droppings))
        {
            droppings.QueueFree();
        }
    }

    private void DrawHanging(Bat bat)
    {
        // Now and then one turns its head or half opens a wing; when they are woken most of them do.
        float beat = (clock + bat.Phase) % (stir > 0f ? 2.2f : 9f);
        int frame = 0;
        if (bat.Timer > 0f && bat.State == State.Hanging)
        {
            frame = bat.Timer > 0.35f ? 3 : 2;
        }
        else if (bat.State == State.Waiting)
        {
            frame = bat.Timer > 0.12f ? 2 : 3;
        }
        else if (stir > 0f && beat < 0.45f)
        {
            frame = 2;
        }
        else if (beat < (stir > 0f ? 1.4f : 0.9f))
        {
            frame = 1;
        }

        Texture2D texture = TunnelLifeArt.Hang(frame);
        Vector2 corner = (bat.Perch - new Vector2(texture.GetWidth() / 2f, 0f)).Round();
        DrawTexture(texture, corner, tint);
        if (stir > 0f && frame <= 1)
        {
            Vector2 look = corner + new Vector2(frame, 0f);
            DrawRect(new Rect2(look + TunnelLifeArt.EyeLeft, Vector2.One), glint);
            DrawRect(new Rect2(look + TunnelLifeArt.EyeRight, Vector2.One), glint);
        }
    }

    private void DrawFlying(Bat bat)
    {
        Texture2D texture = TunnelLifeArt.Fly((int)((clock * (bat.Startled ? 17f : 12f)) + bat.Phase) % TunnelLifeArt.FlyFrames);
        float fade = bat.State == State.Flying ? Math.Clamp((bat.Life - bat.Age) / 0.5f, 0f, 1f) : Math.Clamp(bat.Age / 0.5f, 0f, 1f);
        Vector2 flutter = new(0f, MathF.Sin((clock * 13f) + bat.Phase) * 2.5f);
        DrawTexture(texture, (bat.At + flutter - (texture.GetSize() / 2f)).Round(), tint with { A = fade });
    }

    // Away from whatever it was, each a moment after the other, dropping first and then clawing up into the dark; a few go the wrong way.
    private void Scare(float causeX)
    {
        bool any = false;
        float away = roost.At.X >= causeX ? 1f : -1f;
        foreach (Bat bat in bats)
        {
            if (bat.State is State.Away or State.Flying or State.Waiting)
            {
                continue;
            }

            any = true;
            bool low = random.Randf() < 0.4f;
            float side = random.Randf() < 0.25f ? -away : away;
            bat.Startled = true;
            bat.Velocity = new Vector2(side * random.RandfRange(45f, 135f), low ? random.RandfRange(150f, 235f) : random.RandfRange(40f, 110f));
            bat.Life = random.RandfRange(2f, 3.2f);
            bat.Age = 0f;
            if (bat.State == State.Hanging)
            {
                bat.State = State.Waiting;
                bat.Timer = random.RandfRange(0.04f, 0.5f);
            }
            else
            {
                bat.State = State.Flying;
            }
        }

        if (any)
        {
            Say("batchitter", 0.55f);
        }

        shy = random.RandfRange(18f, 32f);
        lit = 0f;
        stir = 0f;
    }

    // One at a time toward the number that should be home: out into the night at dusk, back in at dawn or after a fright.
    private void Settle(int home, IReadOnlyList<BatSense> senses)
    {
        int here = bats.Count(b => b.State is State.Hanging or State.Waiting or State.Returning);
        if (here > home && bats.FirstOrDefault(b => b.State == State.Hanging) is { } leaver)
        {
            leaver.State = State.Waiting;
            leaver.Timer = 0.25f;
            leaver.Startled = false;
            leaver.Velocity = new Vector2((random.Randf() < 0.5f ? -1f : 1f) * random.RandfRange(55f, 80f), random.RandfRange(30f, 60f));
            leaver.Life = random.RandfRange(2.4f, 3.4f);
            leaver.Age = 0f;
            traffic = random.RandfRange(1f, 3.5f);
        }
        else if (here < home && !senses.Any(s => Math.Abs(s.Position.X - roost.At.X) < 150f) && bats.FirstOrDefault(b => b.State == State.Away) is { } comer)
        {
            comer.State = State.Returning;
            comer.Startled = false;
            comer.Age = 0f;
            comer.At = new Vector2((random.Randf() < 0.5f ? -1f : 1f) * random.RandfRange(130f, 210f), random.RandfRange(-12f, 60f));
            comer.Velocity = Vector2.Zero;
            traffic = random.RandfRange(0.35f, 1.2f);
        }
    }

    private void Move(Bat bat, float dt)
    {
        bat.Timer = Math.Max(0f, bat.Timer - dt);
        switch (bat.State)
        {
            case State.Waiting when bat.Timer <= 0f:
                bat.State = State.Flying;
                bat.At = bat.Perch + new Vector2(0f, 6f);
                if (bat.Startled && voice <= 0f && sound == null)
                {
                    Say("wingflap", 0.4f);
                    voice = 0.5f;
                }

                break;
            case State.Flying:
                bat.Age += dt;
                bat.Velocity += new Vector2(0f, (bat.Startled ? -170f : -55f) * dt);
                bat.At += bat.Velocity * dt;
                if (bat.Age >= bat.Life)
                {
                    bat.State = State.Away;
                }

                break;
            case State.Returning:
                bat.Age += dt;
                Vector2 under = bat.Perch + new Vector2(0f, 7f);
                Vector2 pull = under - bat.At;
                bat.Velocity = bat.Velocity.Lerp(pull.Normalized() * Math.Min(120f, 30f + (pull.Length() * 2f)), Math.Min(1f, dt * 4f));
                bat.At += bat.Velocity * dt;
                if (bat.At.DistanceTo(under) < 4f || bat.Age > 6f)
                {
                    // It swings up under the ledge and folds.
                    bat.State = State.Hanging;
                    bat.At = bat.Perch;
                    bat.Timer = 0.6f;
                }

                break;
        }
    }

    private void Say(string name, float loudness)
    {
        sound = name;
        volume = loudness;
    }
}
