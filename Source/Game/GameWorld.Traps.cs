namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly TrapRoster traps = new();

    private readonly Dictionary<int, TrapVisual> trapNodes = [];

    /// <summary>Gets the traps lying in the world; every machine has the full list, the host decides when they go off.</summary>
    public TrapRoster Traps => traps;

    private void PlaceTrapFromBag(int slot, TrapKind kind)
    {
        ZoneInfo zone = City.Zones[Local.Zone];
        if (!TrapRules.CanPlaceIn(zone.Kind))
        {
            return;
        }

        if (kind == TrapKind.Bedroll ? !BedrollRules.CanLayIn(zone.Kind) || traps.BedrollOf(Local.PeerId) != null || !BedrollRules.Quiet(NearestAwakeZombie()) : !TrapRules.CanPlace(traps.CountOf(Local.PeerId), Campaign.HasProject(BaseProjects.TrapShed), SkillRules.TrapAllowance(Skills.Level(SkillKind.Mechanics))))
        {
            return;
        }

        Local.Bag.TakeOne(slot);
        BagChanged();
        PlayOwn("equip", 0.7f);
        Local.StartWork(CrewTool.Coil, FieldUseLook.SetSeconds);
        if (IsHost)
        {
            HostPlaceTrap(Local.PeerId, kind);
        }
        else
        {
            RpcId(1, nameof(RpcPlaceTrap), (int)kind);
        }
    }

    private void HostPlaceTrap(int peer, TrapKind kind)
    {
        PlayerActor? player = GetPlayer(peer);
        if (player == null || player.Dead)
        {
            return;
        }

        TrapState? trap = TrapRules.CanPlaceIn(City.Zones[player.Zone].Kind) ? traps.Place(kind, player.Zone, player.Position + new Vector2(0f, 2f), peer, Campaign.HasProject(BaseProjects.TrapShed), SkillRules.TrapAllowance(SkillsOf(peer).Level(SkillKind.Mechanics))) : null;
        if (trap == null)
        {
            SendGrant(peer, TrapRules.ItemOf(kind), 1);
            return;
        }

        trap.OwnerName = player.DisplayName;
        if (kind == TrapKind.Lantern)
        {
            CountLiving("lanterns");
        }

        if (HasPeers)
        {
            Rpc(nameof(RpcTrapPlaced), trap.Id, (int)kind, trap.Zone, trap.Position, peer, trap.Timer);
        }

        if (kind is not (TrapKind.Bedroll or TrapKind.Lantern))
        {
            HostGrantXp(peer, SkillKind.Mechanics, SkillRules.TrapSetXp);
        }

        if (kind == TrapKind.Noise)
        {
            RingAlarm(trap);
        }
    }

    private void RingAlarm(TrapState trap)
    {
        BroadcastSound("alarm", trap.Zone, trap.Position);
        BroadcastFx(trap.Zone, trap.Position, FxKind.AlarmLamp);
        LureZombies(trap.Zone, trap.Position, TrapRules.NoiseRadius, trap.Position, TrapRules.NoisePulse + 4f);
        LoudNoise(trap.Zone, trap.Position, TrapRules.NoiseRadius);
    }

    private void TickTraps(float dt)
    {
        foreach (TrapState trap in traps.All.ToList())
        {
            float before = trap.Timer;
            trap.Timer = Math.Max(0f, trap.Timer - dt);
            if (trap.Kind == TrapKind.Noise)
            {
                if (trap.Timer <= 0f)
                {
                    RemoveTrap(trap);
                }
                else if ((int)(before / TrapRules.NoisePulse) != (int)(trap.Timer / TrapRules.NoisePulse))
                {
                    RingAlarm(trap);
                }

                continue;
            }

            if (trap.Kind == TrapKind.Lantern)
            {
                if (trap.Timer <= 0f)
                {
                    trap.Timer = TrapRules.LanternPulse;
                    LureZombies(trap.Zone, trap.Position, TrapRules.LanternRadius, trap.Position, TrapRules.LanternPulse + 1f);
                }

                continue;
            }

            if (trap.Kind == TrapKind.Bedroll)
            {
                if (before > 0f && trap.Timer <= 0f && HasPeers)
                {
                    Rpc(nameof(RpcBedrollRest), trap.Id, 0f);
                }

                if (ZombiesInZone(trap.Zone).Any(z => BedrollRules.Finds(trap.Position, z.Position, z.State)))
                {
                    BroadcastSound("rustle", trap.Zone, trap.Position);
                    RemoveTrap(trap);
                }

                continue;
            }

            if (trap.Sprung)
            {
                if (trap.Timer <= 0f)
                {
                    RemoveTrap(trap);
                }

                continue;
            }

            if (trap.Timer > 0f)
            {
                continue;
            }

            ZombieActor? stepped = ZombiesInZone(trap.Zone).FirstOrDefault(z => TrapRules.Triggers(trap.Kind, trap.Position, z.Position, z.Kind, z.State));
            if (stepped != null)
            {
                SpringTrap(trap, stepped);
            }
            else if (LivingFerals(trap.Zone).FirstOrDefault(d => d.HoldLeft <= 0f && TrapRules.UnderFoot(trap.Kind, trap.Position, d.Position)) is { } dog)
            {
                SpringTrap(trap, dog);
            }
        }
    }

    private void SpringTrap(TrapState trap, ZombieActor zombie)
    {
        if (!SnapTrap(trap, zombie.Position))
        {
            return;
        }

        TrapEffect effect = TrapRules.EffectOf(trap.Kind);
        int mechanics = SkillsOf(trap.Owner).Level(SkillKind.Mechanics);
        if (effect.RootSeconds > 0f)
        {
            zombie.Root(effect.RootSeconds * SkillRules.TrapHold(mechanics), trap.Kind == TrapKind.Caltrops);
        }

        if (zombie.TakeHit(effect.Damage * SkillRules.TrapDamage(mechanics), Vector2.Zero, -1))
        {
            OnZombieKilled(zombie);
            return;
        }

        if (trap.Kind == TrapKind.Glass)
        {
            AddZombieBleed(zombie, TrapRules.GlassBleedRate, TrapRules.GlassBleedSeconds, GetPlayer(trap.Owner) != null ? trap.Owner : -1);
        }
        else if (trap.Kind == TrapKind.Fire)
        {
            HostStartPatch(trap.Zone, trap.Position, GadgetRules.ThrowMolotov);
        }
    }

    private void SpringTrap(TrapState trap, FeralActor dog)
    {
        if (!SnapTrap(trap, dog.Position))
        {
            return;
        }

        int mechanics = SkillsOf(trap.Owner).Level(SkillKind.Mechanics);
        TrapFeral(dog, trap, TrapRules.EffectOf(trap.Kind).Damage * SkillRules.TrapDamage(mechanics), SkillRules.TrapHold(mechanics));
        if (trap.Kind == TrapKind.Fire)
        {
            HostStartPatch(trap.Zone, trap.Position, GadgetRules.ThrowMolotov);
        }
    }

    // What the trap itself does when something walks into it; false for a tripwire, which only clatters.
    private bool SnapTrap(TrapState trap, Vector2 victim)
    {
        TrapEffect effect = TrapRules.EffectOf(trap.Kind);
        if (trap.Kind == TrapKind.Tripwire)
        {
            trap.Timer = TrapRules.TripwireRearm;
            trap.Rattles++;
            if (HasPeers)
            {
                Rpc(nameof(RpcTrapRattled), trap.Id);
            }

            BroadcastSound("clatter", trap.Zone, trap.Position);
            return false;
        }

        CountLiving("trapssprung");
        trap.Sprung = effect.Breaks;
        trap.Timer = trap.Kind == TrapKind.Bear ? effect.RootSeconds : 1.2f;
        if (HasPeers)
        {
            Rpc(nameof(RpcTrapSprung), trap.Id);
        }

        BroadcastSound(trap.Kind switch { TrapKind.Caltrops => "caltrops", TrapKind.Glass => "shatter", TrapKind.Fire => "whoomp", _ => "snap" }, trap.Zone, trap.Position);
        BroadcastFx(trap.Zone, victim + new Vector2(0f, -8f), FxKind.Blood);
        if (trap.Kind == TrapKind.Glass)
        {
            BroadcastFx(trap.Zone, trap.Position + new Vector2(0f, -20f), FxKind.Shards);
        }

        int mechanics = SkillsOf(trap.Owner).Level(SkillKind.Mechanics);
        HostGrantXp(trap.Owner, SkillKind.Mechanics, SkillRules.TrapCatchXp);
        if (effect.Breaks && GetPlayer(trap.Owner) != null && spawnRandom.Chance(SkillRules.TrapSalvage(mechanics)))
        {
            SendGrant(trap.Owner, "scrap", 1);
            BroadcastSound("wirecut", trap.Zone, trap.Position);
        }

        return true;
    }

    // A player who is back, or whose traps came out of the save, gets them again under their new number (host only).
    private void HostClaimTraps(int peer, string name)
    {
        foreach (TrapState trap in traps.Claim(name, peer))
        {
            if (HasPeers)
            {
                Rpc(nameof(RpcTrapOwner), trap.Id, peer);
            }
        }
    }

    private void RemoveTrap(TrapState trap)
    {
        // A bedroll torn up while its owner is away must not come back with them.
        if (trap.Kind == TrapKind.Bedroll && GetPlayer(trap.Owner) == null && savedPlayers.TryGetValue(trap.OwnerName, out PlayerSave? absent))
        {
            savedPlayers[trap.OwnerName] = absent with { Bedroll = null };
        }

        traps.Remove(trap.Id);
        if (HasPeers)
        {
            Rpc(nameof(RpcTrapRemoved), trap.Id);
        }
    }

    private void HostPickupTrap(int peer, int id)
    {
        PlayerActor? player = GetPlayer(peer);
        TrapState? trap = traps.Find(id);
        if (player == null || player.Dead || trap == null || trap.Owner != peer || trap.Sprung || trap.Zone != player.Zone || trap.Position.DistanceTo(player.Position) > TrapRules.PickupReach + 12f)
        {
            return;
        }

        RemoveTrap(trap);
        SendGrant(peer, TrapRules.ItemOf(trap.Kind), 1);
    }

    private Interaction? TrapInteraction(ZoneInfo zone, Vector2 position)
    {
        if (traps.All.Count == 0 || (zone.IsRoom && UnsearchedContainerAt(zone, position) != null))
        {
            return null;
        }

        TrapState? trap = traps.PickableNear(Local.PeerId, zone.Id, position);
        if (trap == null)
        {
            return null;
        }

        int id = trap.Id;
        if (trap.Kind == TrapKind.Bedroll)
        {
            return BedrollInteraction(trap);
        }

        string name = ItemCatalog.Get(TrapRules.ItemOf(trap.Kind)).Name.ToLowerInvariant();
        return new Interaction
        {
            Prompt = $"E  Pick up the {name}",
            Icon = ActionIcon.Take,
            Anchor = new ActionAnchor(trap.Position, 10f),
            Primary = () => PickUpTrap(id),
        };
    }

    private void PickUpTrap(int id)
    {
        Local.StartWork(CrewTool.Coil, 0.6f);
        if (IsHost)
        {
            HostPickupTrap(Local.PeerId, id);
        }
        else
        {
            RpcId(1, nameof(RpcPickupTrap), id);
        }
    }

    private void SyncTrapVisuals()
    {
        foreach (int id in trapNodes.Keys.ToList())
        {
            TrapState? trap = traps.Find(id);
            if (!IsInstanceValid(trapNodes[id]))
            {
                trapNodes.Remove(id);
            }
            else if (trap == null || trap.Zone != Local.Zone)
            {
                trapNodes[id].QueueFree();
                trapNodes.Remove(id);
            }
        }

        foreach (TrapState trap in traps.InZone(Local.Zone).Where(t => !trapNodes.ContainsKey(t.Id)))
        {
            TrapVisual node = new(trap);
            EntityParent(trap.Zone).AddChild(node);
            trapNodes[trap.Id] = node;
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcPlaceTrap(int kind)
    {
        if (IsHost && built && Enum.IsDefined((TrapKind)(byte)kind))
        {
            HostPlaceTrap(Multiplayer.GetRemoteSenderId(), (TrapKind)(byte)kind);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcPickupTrap(int id)
    {
        if (IsHost && built)
        {
            HostPickupTrap(Multiplayer.GetRemoteSenderId(), id);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcTrapPlaced(int id, int kind, int zone, Vector2 position, int owner, float timer)
    {
        if (built && Enum.IsDefined((TrapKind)(byte)kind) && zone >= 0 && zone < City.Zones.Count)
        {
            traps.Mirror(new TrapState { Id = id, Kind = (TrapKind)(byte)kind, Zone = zone, Position = position, Owner = owner, Timer = timer });
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcTrapOwner(int id, int owner)
    {
        if (built)
        {
            traps.Reassign(id, owner);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcTrapSprung(int id)
    {
        if (built && traps.Find(id) is { } trap)
        {
            trap.Sprung = true;
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcTrapRattled(int id)
    {
        if (built && traps.Find(id) is { } trap)
        {
            trap.Rattles++;
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcBedrollSlept(float seconds)
    {
        if (IsHost && built)
        {
            HostBedrollSlept(Multiplayer.GetRemoteSenderId(), seconds);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcBedrollRest(int id, float seconds)
    {
        if (built && traps.Find(id) is { } trap)
        {
            trap.Timer = seconds;
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcTrapRemoved(int id)
    {
        if (built)
        {
            traps.Remove(id);
        }
    }
}
