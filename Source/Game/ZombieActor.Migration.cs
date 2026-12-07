namespace Markwardt.ZombieSurvival;

public partial class ZombieActor
{
    /// <summary>Makes the zombie shamble steadily along its street in a direction, as the zombies of a migration do, until it spots someone.</summary>
    public void March(float sign)
    {
        if (State != ZombieState.Wander || Aggro)
        {
            return;
        }

        leaveSign = sign;
        Leaving = true;
        LeaveDelay = 0f;
    }
}
