namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, ThinOutState> thinOuts = [];

    private float thinOutTimer;

    private float thinOutClock;

    /// <summary>Gets the thinning of the crowd that lost a player who hid, or null when none was ever noted for them, for automated runs.</summary>
    public ThinOutState? ThinOutOf(int peer)
        => thinOuts.GetValueOrDefault(peer);

    /// <summary>Runs one look at the crowds that lost a hidden player every <see cref="ThinOutRules.Interval"/> seconds (host only): notes who chases whom, starts a crowd when a player who was chased hides, sends the zombies away that the curve says should go and removes the ones nobody can see. Nothing here kills, so it counts no kill, drops no loot and leaves no body.</summary>
    private void TickThinOut(float dt)
    {
        thinOutTimer += dt;
        if (thinOutTimer < ThinOutRules.Interval)
        {
            return;
        }

        float seconds = thinOutTimer;
        thinOutTimer = 0f;
        thinOutClock += seconds;
        foreach (int peer in thinOuts.Keys.Where(p => !Players.ContainsKey(p)).ToList())
        {
            thinOuts.Remove(peer);
        }

        foreach (ZombieActor zombie in Zombies.Values)
        {
            if (zombie.Pursuing && Players.ContainsKey(zombie.TargetPeer))
            {
                ThinOutFor(zombie.TargetPeer).NoteChasing(zombie.Id, thinOutClock);
            }
        }

        foreach (PlayerActor player in Players.Values.ToList())
        {
            ThinOutLook(player, ThinOutFor(player.PeerId), seconds);
        }
    }

    private ThinOutState ThinOutFor(int peer)
    {
        if (!thinOuts.TryGetValue(peer, out ThinOutState? state))
        {
            state = new ThinOutState();
            thinOuts[peer] = state;
        }

        return state;
    }

    private void ThinOutLook(PlayerActor player, ThinOutState state, float seconds)
    {
        bool hidden = player.IsHiding && !player.Dead;
        if (state.Update(hidden, seconds) == ThinOutEdge.NeedsCrowd)
        {
            state.Begin(ThinOutCrowd(player, state), unchecked((player.PeerId * 7919) + (int)(thinOutClock * 10f)));
        }

        if (!state.Active)
        {
            return;
        }

        SweepThinOut(player, state);
        if (!hidden)
        {
            return;
        }

        List<ZombieActor> alive = [.. state.Members.Select(id => Zombies.GetValueOrDefault(id)).OfType<ZombieActor>().Where(z => z.Alive)];
        int planned = alive.Count - state.Leaving.Count(l => Zombies.ContainsKey(l.Key));
        int need = planned - ThinOutRules.Remaining(state.CrowdSize, state.HiddenSeconds);
        if (need > 0)
        {
            List<ThinCandidate> candidates = [.. alive.Where(z => !state.IsKept(z.Id) && !state.Leaving.ContainsKey(z.Id)).Select(z => ThinCandidateOf(z, player))];
            foreach (int id in ThinOutRules.Order(candidates, state.Seed, Math.Min(need, ThinOutRules.PerLook)))
            {
                ZombieActor zombie = Zombies[id];
                float sign = AwaySign(zombie, player);
                zombie.SendAway(sign, new Vector2(ExitX(zombie, sign) ?? zombie.Position.X, City.Zones[zombie.Zone].Kind == ZoneKind.Street ? CityMap.LaneY : zombie.Position.Y));
                state.Send(id, thinOutClock);
                planned--;
            }
        }

        if (state.Reach(planned) is int stage and > 0)
        {
            TellQuiet(player, stage);
        }
    }

    // The zombies that chased the player lately and are still awake, and, when there are any, the awake ones of the same street near the hiding place.
    private List<int> ThinOutCrowd(PlayerActor player, ThinOutState state)
    {
        List<int> ids = [.. state.Chasers(thinOutClock).Where(id => Zombies.TryGetValue(id, out ZombieActor? z) && z.CanThinOut)];
        if (ids.Count == 0)
        {
            return ids;
        }

        foreach (ZombieActor zombie in ZombiesInZone(player.Zone))
        {
            if (zombie.CanThinOut && !ids.Contains(zombie.Id) && zombie.Position.DistanceTo(player.Position) < ThinOutRules.NearRadius)
            {
                ids.Add(zombie.Id);
            }
        }

        return ids;
    }

    // Removes the zombies of the crowd that walked out of view and releases the ones that went after someone else or never got away.
    private void SweepThinOut(PlayerActor player, ThinOutState state)
    {
        foreach ((int id, float since) in state.Leaving.ToList())
        {
            if (!Zombies.TryGetValue(id, out ZombieActor? zombie) || !zombie.Alive)
            {
                state.Drop(id);
                continue;
            }

            if (zombie.Pursuing || zombie.State == ZombieState.Attack)
            {
                zombie.StopLeaving();
                state.Keep(id);
            }
            else if (!SeenByAnyone(zombie, null))
            {
                RemoveZombie(zombie);
                state.Finish(id);
            }
            else if (thinOutClock - since > ThinOutRules.StuckAfter)
            {
                zombie.StopLeaving();
                state.Keep(id);
            }
        }
    }

    private ThinCandidate ThinCandidateOf(ZombieActor zombie, PlayerActor hider)
    {
        float sign = AwaySign(zombie, hider);
        return new ThinCandidate(zombie.Id, zombie.Zone == hider.Zone ? zombie.Position.DistanceTo(hider.Position) : 100000f, zombie.BusyWithSomeone(hider.PeerId), SeenByAnyone(zombie, hider), !zombie.CanThinOut, ExitX(zombie, sign) != null);
    }

    // Away from the hiding place along the street.
    private float AwaySign(ZombieActor zombie, PlayerActor hider)
        => zombie.Zone == hider.Zone && zombie.Position.X < hider.Position.X ? -1f : 1f;

    // Whether a player in the zombie's zone can see it, by the camera the host works out for them. With a player given, that one and everyone else who is hiding are left out, so that only people in the open count; with null, everyone counts, since a hiding player still looks out.
    private bool SeenByAnyone(ZombieActor zombie, PlayerActor? except)
    {
        foreach (PlayerActor player in PlayersInZone(zombie.Zone))
        {
            if (player.Dead || (except != null && (player == except || player.IsHiding)))
            {
                continue;
            }

            if (!ThinOutRules.OutOfView(zombie.Position, CameraTarget(City.Zones[zombie.Zone], player.Position)))
            {
                return true;
            }
        }

        return false;
    }

    // Where a zombie can walk along a street in a direction to be out of every player's view, with a little room to spare before the end of the street, or null when it cannot. A zombie nobody sees already is where it stands; in a room there is no way out.
    private float? ExitX(ZombieActor zombie, float sign)
    {
        ZoneInfo zone = City.Zones[zombie.Zone];
        float need = zombie.Position.X;
        bool seen = false;
        foreach (PlayerActor player in PlayersInZone(zombie.Zone).Where(p => !p.Dead))
        {
            Vector2 camera = CameraTarget(zone, player.Position);
            float edge = camera.X + (sign * (ThinOutRules.ViewHalfWidth + ThinOutRules.ViewMargin + 30f));
            need = sign > 0f ? Math.Max(need, edge) : Math.Min(need, edge);
            seen |= !ThinOutRules.OutOfView(zombie.Position, camera);
        }

        if (!seen)
        {
            return zombie.Position.X;
        }

        return zone.IsStreetLike && need > 12f && need < zone.Width - 12f ? need : null;
    }

    private void TellQuiet(PlayerActor player, int stage)
    {
        if (player.IsLocal)
        {
            Hud.AnnounceNote(ThinOutRules.Note(stage));
            return;
        }

        RpcId(player.PeerId, nameof(RpcQuiet), stage);
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcQuiet(int stage)
    {
        if (built && !IsHost && stage is 1 or 2)
        {
            Hud.AnnounceNote(ThinOutRules.Note(stage));
        }
    }
}
