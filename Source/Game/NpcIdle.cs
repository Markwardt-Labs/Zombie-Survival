namespace Markwardt.ZombieSurvival;

/// <summary>Gives a calm person of the world a changing idle: a pose from <see cref="NpcIdleRules"/> painted as a few frames, or a short pace. It never moves the person (only the figure, within <see cref="NpcIdleRules.PaceRange"/> or onto the bed beside the post) and drops everything the moment someone talks to them, a player comes up or a zombie is near. The slots run on the day clock every peer shares.</summary>
public sealed class NpcIdle
{
    private readonly GameWorld world;

    private readonly ActorSprite sprite;

    private readonly SurvivorLook look;

    private readonly int key;

    private readonly int zone;

    private readonly Vector2 post;

    private readonly NpcIdleContext context;

    private readonly (Vector2 Foot, string Id)? bed;

    private readonly (Vector2 Foot, string Id)? seat;

    private readonly int wall;

    private float checkTimer;

    private bool stirred;

    // Where the fire close to the post burns, or null.
    private Vector2? fire;

    private bool offsetHeld;

    // How far from the post a stroll has taken the figure, walked back from rather than jumped.
    private float strayed;

    private static readonly float strollGait = 0.6f;

    private PointLight2D? glow;

    // The pose of their trade that is done on something, so the piece stays at the post between the spells of work.
    private readonly NpcIdlePose trade;

    private readonly bool standRight;

    private WorkStand? stand;

    /// <summary>Creates the idle of one person; the bed and the wall beside the post are found in the room of the zone.</summary>
    public NpcIdle(GameWorld world, ActorSprite sprite, SurvivorLook look, int key, int zone, Vector2 post, NpcIdleContext context)
    {
        this.world = world;
        this.sprite = sprite;
        this.look = look;
        this.key = key;
        this.zone = zone;
        this.post = post;
        ZoneInfo info = world.City.Zones[zone];
        if (context.Indoors)
        {
            bed = BedIn(info, post);
            wall = NpcIdleRules.WallSide(post.X, info.Floor.Position.X, info.Floor.End.X);
            RoomSection? own = info.SectionAt(post.X, post.Y);
            seat = NpcIdleRules.FindSeat(info.Props.Where(p => info.SectionAt(p.X, p.FootY) == own).Select(p => (p.Def.Id, p.X, p.FootY)), post);
        }
        else
        {
            seat = NpcIdleRules.FindSeat(info.StreetProps.Where(p => Math.Abs(p.Position.X - post.X) <= NpcIdleRules.SeatReach).Select(p => (p.Id, p.Position.X, p.Position.Y)), post);
        }

        this.context = context with { Bed = context.Indoors && bed != null, Wall = context.Indoors && wall != 0, Seat = seat != null };
        trade = WorkStand.Needs(context.Habit) ? context.Habit : context.Craft ? NpcIdlePose.Hammer : context.Cook ? NpcIdlePose.Stir : NpcIdlePose.None;
        bool freeRight = info.CanStandBody(post + new Vector2(WorkStand.Offset(trade), 0f), true);
        bool freeLeft = info.CanStandBody(post - new Vector2(WorkStand.Offset(trade), 0f), true);
        standRight = freeRight == freeLeft ? key % 2 == 0 : freeRight;
    }

    /// <summary>Gets whether the figure faces the piece it works at, so nothing should turn it away.</summary>
    public bool AtWork => WorkStand.Needs(Current);

    /// <summary>Returns the bed a person at a post lies on: the nearest one of the same section of the room, so a sleeper never lies in a section behind a wall.</summary>
    public static (Vector2 Foot, string Id)? BedIn(ZoneInfo info, Vector2 post)
    {
        RoomSection? own = info.SectionAt(post.X, post.Y);
        return NpcIdleRules.FindBed(info.Props.Where(p => info.SectionAt(p.X, p.FootY) == own).Select(p => (p.Def.Id, p.X, p.FootY)), post);
    }

    /// <summary>Gets or sets a pose to hold whatever the rules say, for automated runs; null leaves the choice to the rules.</summary>
    public NpcIdlePose? Forced { get; set; }

    /// <summary>Gets the pose shown now, <see cref="NpcIdlePose.None"/> for the plain idle.</summary>
    public NpcIdlePose Current { get; private set; }

    /// <summary>Gets whether the figure is away from its post on a stroll, so nothing that is done at the post should begin or turn them yet.</summary>
    public bool Strolling => strayed != 0f;

    /// <summary>Runs one frame; busy means the person does something of their own (a work clip, a fight, a talk) and idles by no pose.</summary>
    public void Update(float dt, bool busy)
    {
        KeepStand();
        if (busy)
        {
            // Whatever has the figure now places it itself.
            Rest();
            Stop();
            checkTimer = 0.2f;
            return;
        }

        if (world.Talking)
        {
            Stop();
            Stroll(0f, dt);
            checkTimer = 0.2f;
            return;
        }

        checkTimer -= dt;
        if (checkTimer <= 0f)
        {
            checkTimer = 0.3f;
            bool local = world.Local.Zone == zone;
            float player = local ? world.Local.Position.DistanceTo(post) : float.MaxValue;
            float zombie = world.ZombieNearPost(zone, post, NpcIdleRules.ZombieDistance) ? 0f : float.MaxValue;
            stirred = NpcIdleRules.Interrupted(false, false, player, zombie, stirred);
            if (stirred)
            {
                Stop();
                Stroll(0f, dt);
                return;
            }

            fire = world.HeatSpot(zone, post);
            Apply(Forced ?? NpcIdleRules.Pick(key, NpcIdleRules.ClockSeconds(world.BaseHour), world.BaseHour, context with { Fire = fire != null }));
        }

        if (stirred)
        {
            Stroll(0f, dt);
        }
        else if (Current == NpcIdlePose.Pace)
        {
            (float offset, bool walking, bool right) = NpcIdleRules.Pace(key, NpcIdleRules.ClockSeconds(world.BaseHour));
            Stroll(offset, dt);
            if (!walking && Math.Abs(strayed - offset) < 0.5f)
            {
                sprite.Face(right);
            }
        }
        else
        {
            Stroll(0f, dt);
            if (Current == NpcIdlePose.Lean && wall != 0)
            {
                sprite.Face(wall < 0);
            }
            else if (AtWork)
            {
                sprite.Face(standRight);
            }
            else if (Current == NpcIdlePose.Warm && fire is { } at && Math.Abs(at.X - post.X) > 4f)
            {
                sprite.Face(at.X > post.X);
            }
        }
    }

    // The anvil or pot of the trade stands at the post, or whatever the pose held now is done on.
    private void KeepStand()
    {
        NpcIdlePose wanted = WorkStand.Needs(Current) ? Current : trade;
        if (stand?.Pose == wanted || (stand == null && wanted == NpcIdlePose.None))
        {
            return;
        }

        stand?.QueueFree();
        stand = null;
        if (wanted != NpcIdlePose.None && sprite.GetParent() is { } holder)
        {
            stand = new WorkStand(wanted, standRight);
            holder.AddChild(stand);
        }
    }

    // Walks the figure toward a spot beside its post at a stroll, standing once it is there.
    private void Stroll(float goal, float dt)
    {
        if (offsetHeld || (strayed == 0f && goal == 0f))
        {
            return;
        }

        float next = Mathf.MoveToward(strayed, goal, (NpcIdleRules.PaceSpeed + 8f) * dt);
        float step = next - strayed;
        strayed = next;
        sprite.Position = new Vector2(strayed, 0f);
        // Back on the post the walk ends at once: nothing moves the figure there again.
        if (Math.Abs(step) > 0.001f && (strayed != 0f || goal != 0f))
        {
            sprite.Gait = strollGait;
            sprite.Face(step > 0f);
            sprite.Play(AnimClip.Walk);
        }
        else
        {
            sprite.Gait = 1f;
            sprite.Play(AnimClip.Idle);
        }
    }

    // Puts the figure back on its post at once.
    private void Rest()
    {
        if (strayed == 0f)
        {
            return;
        }

        // Someone else may have moved the figure or given it a clip of its own already; only what the stroll set is undone.
        if (sprite.Position == new Vector2(strayed, 0f))
        {
            sprite.Position = Vector2.Zero;
        }

        strayed = 0f;
        sprite.Gait = 1f;
        if (sprite.Clip == AnimClip.Walk)
        {
            sprite.Play(AnimClip.Idle);
        }
    }

    private void Apply(NpcIdlePose pose)
    {
        if (pose == Current && (pose is NpcIdlePose.None or NpcIdlePose.Pace || sprite.Posing))
        {
            return;
        }

        if (Current == NpcIdlePose.Pace)
        {
            Stop();
        }

        // A stroller comes back to the post before taking any other pose.
        if (strayed != 0f && pose is not NpcIdlePose.Pace)
        {
            return;
        }

        if (pose == NpcIdlePose.Sit && seat == null)
        {
            return;
        }

        if (pose == NpcIdlePose.Pace)
        {
            Current = pose;
            sprite.SetPose(null);

            // Up off a seat or a bed first.
            if (offsetHeld)
            {
                sprite.Position = Vector2.Zero;
                offsetHeld = false;
            }

            if (glow != null)
            {
                glow.Enabled = false;
            }

            return;
        }

        Texture2D[]? frames = pose == NpcIdlePose.None ? null : IdleArt.Frames(sprite.Worn(look), pose);
        if (pose != NpcIdlePose.None && frames == null)
        {
            return;
        }

        Current = pose;
        sprite.SetPose(frames, NpcIdleRules.Rate(pose));
        SetBed(pose == NpcIdlePose.Sleep);
        SetSeat(pose == NpcIdlePose.Sit);
        if (pose != NpcIdlePose.Sleep)
        {
            SetCandle(NpcIdleRules.NeedsLight(pose, world.BaseHour));
        }
    }

    // A seated figure moves onto the seat beside the post; the seat stands behind the post, so the figure is drawn over it.
    private void SetSeat(bool sitting)
    {
        if (sitting && seat is { } at)
        {
            sprite.Position = at.Foot - post - new Vector2(0f, NpcIdleRules.SeatLift(at.Id));
            offsetHeld = true;
        }
    }

    // A sleeper lies on the bed beside the post and keeps a faint night light, so the figure shows in a dark room.
    private void SetBed(bool sleeping)
    {
        if (sleeping && bed is { } at)
        {
            sprite.Position = new Vector2(at.Foot.X - post.X, at.Foot.Y - post.Y - NpcIdleRules.BedLift(at.Id));
            offsetHeld = true;
        }
        else if (offsetHeld)
        {
            sprite.Position = Vector2.Zero;
            offsetHeld = false;
        }

        if (sleeping && glow == null)
        {
            glow = new PointLight2D { Texture = LightTextures.Radial, TextureScale = 0.55f, Color = new Color(1f, 0.74f, 0.45f), Energy = 0.45f, Position = new Vector2(0f, -8f) };
            sprite.AddChild(glow);
        }

        if (glow != null)
        {
            glow.Enabled = sleeping;
        }
    }

    // A person reading, mending or writing after dark works by the light of a candle: a small warm light at the hands.
    private void SetCandle(bool lit)
    {
        if (lit && glow == null)
        {
            glow = new PointLight2D { Texture = LightTextures.Radial, TextureScale = 0.45f, Color = new Color(1f, 0.74f, 0.45f), Energy = 0.45f, Position = new Vector2(0f, -8f) };
            sprite.AddChild(glow);
        }

        if (glow != null)
        {
            glow.Enabled = lit;
        }
    }

    private void Stop()
    {
        if (Current == NpcIdlePose.None && !offsetHeld && !sprite.Posing)
        {
            return;
        }

        if (offsetHeld)
        {
            sprite.Position = Vector2.Zero;
            offsetHeld = false;
        }

        sprite.SetPose(null);
        Current = NpcIdlePose.None;
        if (glow != null)
        {
            glow.Enabled = false;
        }
    }
}
