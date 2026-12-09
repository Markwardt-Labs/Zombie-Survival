namespace Markwardt.ZombieSurvival;

public sealed partial class ZombieActor
{
    /// <summary>Makes the zombie give up the player it hunts when the way leads into a place where people live and it may not follow (<see cref="PlaceRules.MayEnter"/>): it stops hunting them for a while and, out in the street, walks away.</summary>
    public void GiveUpAtPlace()
    {
        giveUpPeer = targetPeer;
        giveUpTimer = 40f;
        targetPeer = -1;
        Aggro = false;
        pendingBash = -1;
        path.Clear();
        ZoneInfo zone = world.City.Zones[Zone];
        if (zone.IsOutdoors && !zone.IsRoof)
        {
            Leaving = true;
            LeaveDelay = random.Range(0.5f, 3f);
        }
        else
        {
            retreat = random.Range(20f, 30f);
            leaveSign = 0f;
        }

        SetState(ZombieState.Wander);
    }
}
