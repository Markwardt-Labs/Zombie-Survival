namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    // When the bedroll of each player rests them again, by name, in seconds of play; kept by the host for the save.
    private readonly Dictionary<string, double> bedrollReady = [];

    /// <summary>Returns the bedroll the local player has rolled out, or null.</summary>
    public TrapState? LocalBedroll => Local == null ? null : traps.BedrollOf(Local.PeerId);

    private float NearestAwakeZombie()
        => Zombies.Values.Where(z => z.Zone == Local.Zone && z.Targetable).Select(z => z.Position.DistanceTo(Local.Position)).DefaultIfEmpty(float.MaxValue).Min();

    private Interaction BedrollInteraction(TrapState bedroll)
    {
        int id = bedroll.Id;
        ActionAnchor anchor = new(bedroll.Position, 10f);
        if (!BedrollRules.Quiet(NearestAwakeZombie()))
        {
            return new Interaction { Prompt = "Too close to the dead to rest    R  Roll up the bedroll", Primary = static () => { }, Icon = ActionIcon.Rest, Anchor = anchor, IsRefused = true, SecondaryPrompt = "R  Roll up the bedroll", Secondary = () => PickUpTrap(id), SecondaryIcon = ActionIcon.Take };
        }

        return new Interaction { Prompt = "E  Rest on the bedroll (set respawn)", Primary = () => RestOnBedroll(id), Icon = ActionIcon.Rest, Anchor = anchor, SecondaryPrompt = "R  Roll up the bedroll", Secondary = () => PickUpTrap(id), SecondaryIcon = ActionIcon.Take };
    }

    private void RestOnBedroll(int id)
    {
        TrapState? bedroll = traps.Find(id);
        if (bedroll == null || Local.Busy || Local.IsHiding || !BedrollRules.Quiet(NearestAwakeZombie()))
        {
            return;
        }

        if (bedrollLeft <= 0f && (Local.Health < MaxHealthNow || Local.Stamina < PlayerActor.MaxStamina || Survival.Rest < 90f || Survival.Wetness > 0f))
        {
            bedrollLeft = FieldRules.BedrollCooldown;
            Survival.Nap();
            Local.Heal(MaxHealthNow * FieldRules.BedrollHealth * Campaign.HealMultiplier * ProjectGoods.RestHeal(Campaign.HasProject(BaseProjects.RestCots)));
            Local.Stamina = PlayerActor.MaxStamina;
        }

        localRespawn = BedrollRules.RespawnMarker;
        Local.StartWork(CrewTool.None, restBendSeconds);
        PlayOwn("rustle", 0.7f);
        if (IsHost)
        {
            CountLiving("rests");
            respawnPoints[Local.DisplayName] = BedrollRules.RespawnMarker;
            SaveGame();
        }
        else
        {
            RpcId(1, nameof(RpcRespawnSet), BedrollRules.RespawnMarker);
        }
    }

    // Only the owner counts the wait before their bedroll rests them again, so they tell the host, which keeps it on the bedroll for everyone (also after it is rolled up and laid again).
    private void ReportBedrollRest()
    {
        if (bedrollLeft <= 1f || LocalBedroll is not { Timer: <= 0f } roll)
        {
            return;
        }

        if (IsHost)
        {
            HostBedrollSlept(Local.PeerId, bedrollLeft);
        }
        else
        {
            roll.Timer = bedrollLeft;
            RpcId(1, nameof(RpcBedrollSlept), bedrollLeft);
        }
    }

    private float SavedBedrollWait(PlayerActor player)
        => player.IsLocal ? bedrollLeft : (float)Math.Max(0d, bedrollReady.GetValueOrDefault(player.DisplayName) - PlayedSeconds);

    private void HostBedrollSlept(int peer, float seconds)
    {
        if (Players.TryGetValue(peer, out PlayerActor? sleeper))
        {
            bedrollReady[sleeper.DisplayName] = PlayedSeconds + Math.Clamp(seconds, 0f, FieldRules.BedrollCooldown);
        }

        if (traps.BedrollOf(peer) is not { } roll)
        {
            return;
        }

        roll.Timer = Math.Clamp(seconds, 0f, FieldRules.BedrollCooldown);
        if (HasPeers)
        {
            Rpc(nameof(RpcBedrollRest), roll.Id, roll.Timer);
        }
    }

    // Puts the bedroll a player had rolled out when they last played back where it was, with what is left of the wait before it rests them again (host only, for the host's own player and for each joiner; a joiner reads their own wait from the welcome).
    private void RestoreBedroll(int peer, PlayerSave? saved)
    {
        float wait = Math.Clamp(saved?.BedrollWait ?? 0f, 0f, FieldRules.BedrollCooldown);
        if (wait > 0f && peerNames.GetValueOrDefault(peer) is { } sleeper)
        {
            bedrollReady[sleeper] = PlayedSeconds + wait;
        }

        if (peer == Multiplayer.GetUniqueId())
        {
            bedrollLeft = wait;
        }

        if (saved?.Bedroll is not { } spot || spot.Zone < 0 || spot.Zone >= City.Zones.Count || traps.BedrollOf(peer) != null)
        {
            return;
        }

        TrapState? bedroll = traps.Place(TrapKind.Bedroll, spot.Zone, new Vector2(spot.X, spot.Y), peer);
        if (bedroll != null)
        {
            bedroll.OwnerName = peerNames.GetValueOrDefault(peer, string.Empty);
            bedroll.Timer = wait;
        }

        if (bedroll != null && HasPeers)
        {
            Rpc(nameof(RpcTrapPlaced), bedroll.Id, (int)TrapKind.Bedroll, bedroll.Zone, bedroll.Position, peer, bedroll.Timer);
        }
    }
}
