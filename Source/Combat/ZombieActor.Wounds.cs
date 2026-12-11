namespace Markwardt.ZombieSurvival;

public partial class ZombieActor
{
    private float howlLeft = ZombieRules.HowlInterval;

    private bool flashed;

    /// <summary>Gets whether a flash is why the zombie reels: it shields its eyes until it is over it.</summary>
    public bool Flashed => flashed && State == ZombieState.Hurt;

    /// <summary>Rocks the zombie back on its heels for some seconds, as a heavy blow does. Zombies that lie in wait, are rising or are dead are not moved.</summary>
    public void Stagger(float seconds)
    {
        if (!Alive || State is ZombieState.Dormant or ZombieState.Rising || seconds <= 0f)
        {
            return;
        }

        stunTimer = Math.Max(State == ZombieState.Hurt ? stunTimer : 0f, seconds);
        SetState(ZombieState.Hurt);
    }

    /// <summary>Leaves the zombie reeling and, unless it is an elite, makes it forget whoever it was after, whatever it was doing, as a flashbang does.</summary>
    public void Daze(float seconds)
    {
        if (!Alive || State is ZombieState.Dormant or ZombieState.Rising || seconds <= 0f)
        {
            return;
        }

        Stagger(seconds);
        flashed = true;
        if (!Elite)
        {
            targetPeer = -1;
            partyTarget = null;
            Aggro = false;
        }
    }

    // A howler that is hunting someone cries out again every few seconds, calling the dead from far away.
    private void TickHowl(float dt)
    {
        if (!ZombieRules.Howls(Kind) || State != ZombieState.Chase || targetPeer < 0)
        {
            return;
        }

        howlLeft -= dt;
        if (howlLeft <= 0f)
        {
            howlLeft = ZombieRules.HowlInterval;
            BeginScream();
        }
    }
}
