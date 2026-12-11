namespace Markwardt.ZombieSurvival;

public sealed partial class GameWorld
{
    private float corpseTimer;

    /// <summary>Clears the bodies past what <see cref="CorpseRules.Surplus"/> allows and returns how many went. Only the host does this: a joined machine drops whatever the next snapshot no longer lists.</summary>
    public int ClearSurplusCorpses()
    {
        List<ZombieActor> zombies = [.. Zombies.Values.Where(z => !z.Alive)];
        List<HostileActor> hostiles = [.. Hostiles.Values.Where(h => !h.Alive)];
        if (zombies.Count + hostiles.Count <= CorpseRules.LyingCorpses)
        {
            return 0;
        }

        List<(float, bool)> bodies = [.. zombies.Select(z => (z.DeadAge, InAnyView(z.Zone, z.Position))), .. hostiles.Select(h => (h.DeadAge, InAnyView(h.Zone, h.Position)))];
        List<int> gone = CorpseRules.Surplus(bodies);
        foreach (int index in gone)
        {
            if (index < zombies.Count)
            {
                RemoveZombie(zombies[index]);
            }
            else
            {
                RemoveHostile(hostiles[index - zombies.Count]);
            }
        }

        return gone.Count;
    }

    // A body lies for five minutes, so a long fight piles up hundreds of them and every one costs frame time.
    private void TickCorpseLimit(float dt)
    {
        corpseTimer -= dt;
        if (corpseTimer <= 0f)
        {
            corpseTimer = 1f;
            ClearSurplusCorpses();
        }
    }

    private bool InAnyView(int zone, Vector2 position)
        => PlayersInZone(zone).Any(p => !ThinOutRules.OutOfView(position, CameraTarget(City.Zones[zone], p.Position)));
}
