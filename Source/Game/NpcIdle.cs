namespace Markwardt.ZombieSurvival;

/// <summary>Gives a calm person of the world a changing idle: a pose from <see cref="NpcIdleRules"/> painted as a few frames, or a short pace. It never moves the person (only the figure, within <see cref="NpcIdleRules.PaceRange"/>) and drops everything the moment someone talks to them, a player comes up or a zombie is near.</summary>
public sealed class NpcIdle(GameWorld world, ActorSprite sprite, SurvivorLook look, int key, int zone, Vector2 post, NpcIdleContext context)
{
    private float checkTimer;

    private bool stirred;

    private bool paceHeld;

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

            Apply(NpcIdleRules.Pick(key, Time.GetTicksMsec() / 1000.0, world.BaseHour, context));
        }

        if (Current == NpcIdlePose.Pace)
        {
            (float offset, bool right) = NpcIdleRules.Pace(key, Time.GetTicksMsec() / 1000.0);
            sprite.Position = new Vector2(offset, 0f);
            sprite.Face(right);
            paceHeld = true;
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
    }

    private void Stop()
    {
        if (Current == NpcIdlePose.None && !paceHeld && !sprite.Posing)
        {
            return;
        }

        if (paceHeld)
        {
            sprite.Position = Vector2.Zero;
            paceHeld = false;
        }

        if (Current == NpcIdlePose.Pace)
        {
            sprite.Play(AnimClip.Idle);
        }

        sprite.SetPose(null);
        Current = NpcIdlePose.None;
    }
}
