namespace Markwardt.ZombieSurvival;

public partial class ZombieActor
{
    private Vector2 lurePoint;

    private float lureLeft;

    private float rootLeft;

    private float lureTurn;

    private bool pricked;

    private bool sunk;

    private bool nailed;

    /// <summary>Gets whether the zombie is walking toward a noise or a light.</summary>
    public bool Lured => lureLeft > 0f;

    /// <summary>Gets whether a trap holds the zombie in place.</summary>
    public bool Rooted => rootLeft > 0f;

    /// <summary>Gets whether the grip is the spikes of caltrops: the zombie limps and hops instead of struggling against a rope.</summary>
    public bool Pricked => rootLeft > 0f && pricked;

    /// <summary>Gets whether the grip is broken boards or fallen plaster: the zombie is down in it by the legs.</summary>
    public bool Sunk => rootLeft > 0f && sunk;

    /// <summary>Gets whether the grip is nails driven through the feet.</summary>
    public bool Nailed => rootLeft > 0f && nailed;

    /// <summary>Nails the zombie's feet to the ground for some seconds, unless something already holds it longer; returns whether it was not nailed before.</summary>
    public bool Pin(float seconds)
    {
        if (!Alive || State is ZombieState.Dormant or ZombieState.Rising || rootLeft >= seconds)
        {
            return false;
        }

        bool free = !Nailed;
        Root(seconds);
        nailed = true;
        return free;
    }

    /// <summary>Draws a wandering zombie to a point: it walks there, waits a moment and then goes back to wandering. A zombie that is chasing someone, an elite or a corpse ignores it.</summary>
    public void Lure(Vector2 point, float seconds)
    {
        if (!Alive || Elite || State != ZombieState.Wander)
        {
            return;
        }

        if (lureLeft <= 0f)
        {
            lureTurn = FigureTellRules.LureTurnSeconds;
            Face(point.X - Position.X);
            sprite.Kick(-0.14f, new Vector2(1f, 0f));
        }

        lurePoint = point;
        lureLeft = Math.Max(lureLeft, seconds);
        Leaving = false;
        path.Clear();
        pathTimer = 0f;
    }

    /// <summary>Makes the zombie forget who it was after and go back to wandering, as a flare's glare does.</summary>
    public void LoseTrack()
    {
        if (Elite || State is not (ZombieState.Chase or ZombieState.Wander))
        {
            return;
        }

        targetPeer = -1;
        Aggro = false;
        if (State == ZombieState.Chase)
        {
            SetState(ZombieState.Wander);
        }
    }

    /// <summary>Holds the zombie to the ground for some seconds, as a bear trap does.</summary>
    public void Root(float seconds, bool spikes = false)
    {
        rootLeft = Math.Max(rootLeft, seconds);
        pricked = spikes;
        sunk = false;
        nailed = false;
    }

    /// <summary>Drops the zombie into something on the spot where it is, where it is held for some seconds.</summary>
    public void Sink(float seconds)
    {
        Root(seconds);
        sunk = true;
    }

    private void TickGadgetState(float dt)
    {
        if (rootLeft > 0f)
        {
            rootLeft = Math.Max(0f, rootLeft - dt);
        }

        if (targetPeer >= 0 && lureLeft > 0f)
        {
            lureLeft = 0f;
        }
    }

    private bool FollowLure(float dt)
    {
        if (lureLeft <= 0f)
        {
            return false;
        }

        lureLeft -= dt;
        if (lureTurn > 0f)
        {
            lureTurn -= dt;
            sprite.Play(AnimClip.Idle);
            return true;
        }

        if (Position.DistanceTo(lurePoint) < 16f)
        {
            sprite.Play(AnimClip.Idle);
            lureLeft = Math.Min(lureLeft, 1.5f) - dt;
            return true;
        }

        WalkTo(lurePoint, dt, 0.75f);
        return true;
    }
}
