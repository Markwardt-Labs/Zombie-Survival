namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly List<LeavingFigure> departing = [];

    /// <summary>Gets the people on their way out of the local player's view, for tests and automated runs.</summary>
    public IReadOnlyList<LeavingFigure> Departing
    {
        get
        {
            ForgetDeparted();
            return departing;
        }
    }

    private void ForgetDeparted()
        => departing.RemoveAll(f => !IsInstanceValid(f) || f.IsQueuedForDeletion());

    // Whether the local player's screen can show a spot of a zone.
    internal bool InLocalSight(int zone, float x)
        => zone == Local.Zone && DailyPlanner.InSight(x, Local.Position.X, City.Zones[zone].Width, LocalViewWidth);

    // Shows someone who was seen to go walking off, away from the local player, with whatever they leave standing.
    private void Depart(int zone, SurvivorLook look, Vector2 from, params Node2D[] leftBehind)
    {
        if (!InLocalSight(zone, from.X))
        {
            foreach (Node2D thing in leftBehind)
            {
                thing.Free();
            }

            return;
        }

        ForgetDeparted();
        LeavingFigure figure = new(this, zone, look, from, DepartureRules.Away(from.X, Local.Position.X), leftBehind);
        departing.Add(figure);
        EntityParent(zone).AddChild(figure);
    }

    // Sends zombies that a raid or horde no longer holds out of the way (host only): the ones nobody sees are gone at once, the ones in view turn and shamble off, and the dead stay where they fell.
    private void Withdraw(IEnumerable<ZombieActor> zombies)
    {
        foreach (ZombieActor zombie in zombies.ToList())
        {
            if (!zombie.Alive)
            {
                continue;
            }

            if (!SeenByAnyone(zombie, null))
            {
                RemoveZombie(zombie);
                continue;
            }

            zombie.Horde = false;
            zombie.Aggro = false;
            zombie.Leaving = true;
            zombie.Withdrawn = true;
            zombie.LeaveDelay = spawnRandom.Range(0.5f, 4f);
        }
    }

    // The keeper of an outpost beats off the people at the door by shooting them down where they stand.
    private void KeeperVolley(int outpost, IReadOnlyList<HostileActor> targets)
    {
        if (MarkerGround.Of(City, outpost) is not { } ground)
        {
            return;
        }

        foreach (HostileActor target in targets)
        {
            float side = target.Position.X >= ground.KeeperSpot.X ? 1f : -1f;
            PlayKeeperShot(outpost, target.Zone, target.Position);
            if (HasPeers)
            {
                Rpc(nameof(RpcKeeperShot), outpost, target.Zone, target.Position);
            }

            BroadcastSound("shot_shotgun", target.Zone, ground.KeeperSpot);
            BroadcastFx(target.Zone, target.Position + new Vector2(0f, -16f), side > 0f ? FxKind.ShotRight : FxKind.ShotLeft);
            target.TakeHit(target.Health + 1f, new Vector2(side * 90f, 0f), -1);
        }
    }

    private void PlayKeeperShot(int outpost, int zone, Vector2 target)
    {
        if (zone != Local.Zone || MarkerGround.Of(City, outpost) is not { } ground)
        {
            return;
        }

        float side = target.X >= ground.KeeperSpot.X ? 1f : -1f;
        Vector2 muzzle = ground.KeeperSpot + DefenderPlan.Muzzle(side);
        Node2D parent = EntityParent(zone);
        parent.AddChild(new DefenderEffect(DefenderEffectKind.Flash, muzzle, muzzle));
        parent.AddChild(new DefenderEffect(DefenderEffectKind.Tracer, muzzle, target + new Vector2(0f, -2f)));
        if (Survivors.Keeper(outpost) is { } keeper && crewActors.TryGetValue(keeper.Id, out CrewActor? actor))
        {
            actor.LookAt(target.X, 2f);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcKeeperShot(int outpost, int zone, Vector2 target)
    {
        if (built && !IsHost && zone >= 0 && zone < City.Zones.Count)
        {
            PlayKeeperShot(outpost, zone, target);
        }
    }
}
