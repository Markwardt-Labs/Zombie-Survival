namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Gets the seconds until the local player can get the health of a rest on a bedroll again.</summary>
    public float BedrollCooldownLeft => bedrollLeft;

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

        if (bedrollLeft <= 0f && (Local.Health < MaxHealthNow || Local.Stamina < PlayerActor.MaxStamina))
        {
            bedrollLeft = FieldRules.BedrollCooldown;
            Local.Heal(MaxHealthNow * FieldRules.BedrollHealth * Campaign.HealMultiplier * ProjectGoods.RestHeal(Campaign.HasProject(BaseProjects.RestCots)));
            Local.Stamina = PlayerActor.MaxStamina;
            if (Campaign.HasProject(BaseProjects.RestCots))
            {
                ShowStation(BaseProjects.RestCots);
            }
        }

        localRespawn = BedrollRules.RespawnMarker;
        SpawnFxLocal(Local.Zone, bedroll.Position, FxKind.RestGlow);
        PlaySound("rustle", Local.Position, Local.Zone, 0.7f);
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

    // Puts the bedroll a player had rolled out when they last played back where it was (host only, for the host's own player and for each joiner).
    private void RestoreBedroll(int peer, PlayerSave? saved)
    {
        if (saved?.Bedroll is not { } spot || spot.Zone < 0 || spot.Zone >= City.Zones.Count || traps.BedrollOf(peer) != null)
        {
            return;
        }

        TrapState? bedroll = traps.Place(TrapKind.Bedroll, spot.Zone, new Vector2(spot.X, spot.Y), peer);
        if (bedroll != null && HasPeers)
        {
            Rpc(nameof(RpcTrapPlaced), bedroll.Id, (int)TrapKind.Bedroll, bedroll.Zone, bedroll.Position, peer, 0f);
        }
    }
}
