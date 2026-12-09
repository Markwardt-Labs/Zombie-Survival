namespace Markwardt.ZombieSurvival;

public partial class ZombieActor
{
    private bool leaveCommitted;

    private Vector2? leaveGoal;

    /// <summary>Gets whether the crowd that lost a hidden player may send this zombie away: awake, in the open, not an elite, a boss or a horde zombie and not already leaving.</summary>
    public bool CanThinOut => Targetable && !InHiding && !Elite && !Horde && !Leaving && ThinOutRules.Thins(Kind);

    /// <summary>Gets whether the zombie is attacking or going after someone else: a blow in the air, a party member or survivor it hunts, or a player it has noticed who is not hiding.</summary>
    public bool BusyWithSomeone(int hiderPeer)
    {
        if (State == ZombieState.Attack || HuntingParty())
        {
            return true;
        }

        return Pursuing && TargetPeer != hiderPeer && world.GetPlayer(TargetPeer) is { Dead: false, IsHiding: false };
    }

    /// <summary>Makes the zombie give up and, after a short wait, walk to a point out of everyone's view by its pathing, for good: it does not turn back toward the player it lost. It stops hunting at once.</summary>
    public void SendAway(float sign, Vector2 goal)
    {
        leaveGoal = goal;
        Aggro = false;
        Leaving = true;
        LeaveDelay = random.Range(0.4f, 4f);
        leaveSign = sign;
        leaveCommitted = true;
        pendingBash = -1;
        path.Clear();
        if (State == ZombieState.Chase)
        {
            targetPeer = -1;
            SetState(ZombieState.Wander);
        }
    }

    /// <summary>Stops a zombie that was sent away from leaving, as when it notices someone and goes after them.</summary>
    public void StopLeaving()
    {
        Leaving = false;
        leaveCommitted = false;
        leaveGoal = null;
        leaveSign = 0f;
    }
}
