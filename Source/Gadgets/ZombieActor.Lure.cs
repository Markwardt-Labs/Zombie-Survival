namespace Markwardt.ZombieSurvival;

public partial class ZombieActor
{
    private Vector2 lurePoint;

    private float lureLeft;

    private float rootLeft;

    /// <summary>Gets whether the zombie is walking toward a noise or a light.</summary>
    public bool Lured => lureLeft > 0f;

    /// <summary>Gets whether a trap holds the zombie in place.</summary>
    public bool Rooted => rootLeft > 0f;

    /// <summary>Gets the spot the zombie is being drawn to.</summary>
    public Vector2 LurePoint => lurePoint;

    /// <summary>Draws a wandering zombie to a point: it walks there, waits a moment and then goes back to wandering. A zombie that is chasing someone, an elite or a corpse ignores it.</summary>
    public void Lure(Vector2 point, float seconds)
    {
        if (!Alive || Elite || State != ZombieState.Wander)
        {
            return;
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
    public void Root(float seconds)
        => rootLeft = Math.Max(rootLeft, seconds);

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
