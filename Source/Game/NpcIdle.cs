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

    private bool offsetHeld;

    private PointLight2D? glow;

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
    }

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

    /// <summary>Runs one frame; busy means the person does something of their own (a work clip, a fight, a talk) and idles by no pose.</summary>
    public void Update(float dt, bool busy)
    {
        if (busy || world.Talking)
        {
            Stop();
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
                return;
            }

            Apply(Forced ?? NpcIdleRules.Pick(key, NpcIdleRules.ClockSeconds(world.BaseHour), world.BaseHour, context));
        }

        if (Current == NpcIdlePose.Pace)
        {
            (float offset, bool right) = NpcIdleRules.Pace(key, NpcIdleRules.ClockSeconds(world.BaseHour));
            sprite.Position = new Vector2(offset, 0f);
            sprite.Face(right);
            offsetHeld = true;
        }
        else if (Current == NpcIdlePose.Lean && wall != 0)
        {
            sprite.Face(wall < 0);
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

        if (pose == NpcIdlePose.Sit && seat == null)
        {
            return;
        }

        if (pose == NpcIdlePose.Pace)
        {
            Current = pose;
            sprite.SetPose(null);
            sprite.Play(AnimClip.Walk);
            return;
        }

        Texture2D[]? frames = pose == NpcIdlePose.None ? null : IdleArt.Frames(look, pose);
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
        else if (offsetHeld && Current != NpcIdlePose.Pace)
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

        if (Current == NpcIdlePose.Pace)
        {
            sprite.Play(AnimClip.Idle);
        }

        sprite.SetPose(null);
        Current = NpcIdlePose.None;
        if (glow != null)
        {
            glow.Enabled = false;
        }
    }
}
