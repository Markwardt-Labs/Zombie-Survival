namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly List<FlareState> flares = [];

    private readonly Dictionary<int, FlareLight> flareNodes = [];

    private readonly List<PendingThrow> pendingThrows = [];

    private bool prewarmStarted;

    private float whistleCooldown;

    private float glareTimer;

    private int nextFlareId = 1;

    /// <summary>Gets the flares burning now.</summary>
    public IReadOnlyList<FlareState> Flares => flares;

    /// <summary>Runs once per physics frame on every machine: counts the gadget timers down, keeps the lights and sprites of the local zone, and on the host makes thrown things land, flares dazzle and traps go off.</summary>
    private void TickGadgets(float dt)
    {
        if (!prewarmStarted && load.IsDone)
        {
            StartPrewarm();
        }

        if (prewarmStarted)
        {
            UpdateZoneWarm(dt);
        }

        whistleCooldown = Math.Max(0f, whistleCooldown - dt);
        foreach (FlareState flare in flares)
        {
            flare.Left -= dt;
        }

        flares.RemoveAll(f => f.Left <= 0f);
        SyncGadgetVisuals();
        TickPatches(dt);
        SyncHazardVisuals();
        if (!IsHost)
        {
            return;
        }

        TickThrows(dt);
        TickFlyingWeapons(dt);
        TickWounds(dt);
        TickGlare(dt);
        TickTraps(dt);
    }

    /// <summary>Starts building the lazily painted art in the first seconds, unless a run asked for none with --noprewarm to measure the difference.</summary>
    private void StartPrewarm()
    {
        prewarmStarted = true;
        if (OS.GetCmdlineUserArgs().Contains("--noprewarm"))
        {
            return;
        }

        ZoneInfo here = City.Zones[Local.Zone];
        List<(int Zone, float X)> neighbors = [];
        foreach (GateInfo gate in here.Gates)
        {
            GateInfo other = City.Other(gate);
            if (other.ZoneId != Local.Zone && neighbors.All(n => n.Zone != other.ZoneId))
            {
                neighbors.Add((other.ZoneId, City.Zones[other.ZoneId].Arrival(other).X));
            }
        }

        AddChild(new ArtPrewarm(this, Local.Look, neighbors.OrderBy(n => City.Zones[n.Zone].IsRoom ? 1 : 0)));
    }

    private void SyncGadgetVisuals()
    {
        foreach (int id in flareNodes.Keys.ToList())
        {
            FlareState? flare = flares.FirstOrDefault(f => f.Id == id);
            if (!IsInstanceValid(flareNodes[id]))
            {
                flareNodes.Remove(id);
            }
            else if (flare == null || flare.Zone != Local.Zone)
            {
                flareNodes[id].QueueFree();
                flareNodes.Remove(id);
            }
        }

        foreach (FlareState flare in flares.Where(f => f.Zone == Local.Zone && !flareNodes.ContainsKey(f.Id)))
        {
            FlareLight node = new(flare.Id, flare.Left) { Position = flare.Position };
            EntityParent(flare.Zone).AddChild(node);
            flareNodes[flare.Id] = node;
        }

        foreach (FlareLight node in flareNodes.Values)
        {
            node.Apply(lighting);
        }

        SyncTrapVisuals();
    }

    /// <summary>Uses a gadget from the bag: blows the whistle, throws a firecracker or a flare, reads a map fragment or sets a trap. Armor and the other gadgets do nothing when used.</summary>
    private void UseGadget(int slot, ItemDef def)
    {
        if (Local.Busy || Local.IsHiding || searching)
        {
            return;
        }

        if (TrapRules.KindOf(def.Id) is { } trap)
        {
            PlaceTrapFromBag(slot, trap);
            return;
        }

        switch (def.Id)
        {
            case "whistle":
                BlowWhistle();
                break;
            case "firecracker":
            case "flare":
            case "molotov":
            case "smokebomb":
            case "flashbang":
            case "pipebomb":
                ThrowGadget(slot, GadgetRules.ThrowKindOf(def.Id));
                break;
            case "mapfragment":
                ReadMap(slot, false);
                break;
            case "parchmentmap":
                ReadMap(slot, true);
                break;
        }
    }

    private void BlowWhistle()
    {
        if (whistleCooldown > 0f)
        {
            return;
        }

        whistleCooldown = GadgetRules.WhistleCooldown;
        Local.StartWork(FieldUseLook.Gadget("whistle"), FieldUseLook.BriefSeconds, false);
        if (IsHost)
        {
            HostWhistle(Local.PeerId);
        }
        else
        {
            RpcId(1, nameof(RpcWhistle));
        }
    }

    private void HostWhistle(int peer)
    {
        PlayerActor? player = GetPlayer(peer);
        if (player == null || player.Dead || player.IsHiding)
        {
            return;
        }

        BroadcastSound("whistle", player.Zone, player.Position);
        LureZombies(player.Zone, player.Position, GadgetRules.WhistleRadius, player.Position, GadgetRules.WhistleSeconds);
        LoudNoise(player.Zone, player.Position, GadgetRules.WhistleRadius);
    }

    /// <summary>Draws every wandering zombie of a zone within a radius of a noise to a point (host only) and returns how many came.</summary>
    public int LureZombies(int zone, Vector2 source, float radius, Vector2 point, float seconds)
    {
        List<ZombieActor> zombies = ZombiesInZone(zone).ToList();
        List<LureCandidate> candidates = zombies.Select(Candidate).ToList();
        List<int> picked = GadgetRules.Lured(candidates, source, radius);
        List<int> followers = ZombieBehaviorRules.PackFollowers(candidates, picked, spawnRandom.Float);
        picked.AddRange(followers);
        if (followers.Count > 0)
        {
            BroadcastSound("packmoan", zone, zombies[followers[0]].Position);
        }

        foreach (int index in picked)
        {
            zombies[index].Lure(point, seconds);
        }

        return picked.Count;
    }

    private static LureCandidate Candidate(ZombieActor zombie)
        => new(zombie.Position, zombie.State, zombie.Elite, zombie.Kind);

    private void ThrowGadget(int slot, int kind)
    {
        Local.Bag.TakeOne(slot);
        BagChanged();
        Local.Throw();
        PlayOwn("swing", 0.5f);
        if (IsHost)
        {
            HostThrow(Local.PeerId, kind);
        }
        else
        {
            RpcId(1, nameof(RpcThrowGadget), kind);
        }
    }

    private void HostThrow(int peer, int kind)
    {
        PlayerActor? player = GetPlayer(peer);
        if (player == null)
        {
            return;
        }

        if (player.Dead)
        {
            // They fell before the word of the throw arrived, so the thing goes back to them.
            SendGrant(peer, GadgetRules.ItemOfThrow(kind), 1);
            return;
        }

        ZoneInfo zone = City.Zones[player.Zone];
        Vector2 landing = GadgetRules.Landing(player.Position, player.FacingRight, GadgetRules.ThrowDistance, point => zone.CanStand(point));
        pendingThrows.Add(new PendingThrow { Zone = player.Zone, Landing = landing, Kind = kind, Peer = peer, Left = ThrowRules.ReleaseSeconds + GadgetRules.FlightSeconds });
        ShowThrow(player.Zone, player.Position, landing, kind);
        if (HasPeers)
        {
            Rpc(nameof(RpcThrown), player.Zone, player.Position, landing, kind);
        }
    }

    private void ShowThrow(int zone, Vector2 from, Vector2 to, int kind)
    {
        if (zone == Local.Zone)
        {
            EntityParent(zone).AddChild(new ThrownVisual(from, to, kind));
        }
    }

    private void TickThrows(float dt)
    {
        for (int i = pendingThrows.Count - 1; i >= 0; i--)
        {
            PendingThrow thrown = pendingThrows[i];
            thrown.Left -= dt;
            if (thrown.Left > 0f)
            {
                continue;
            }

            pendingThrows.RemoveAt(i);
            LandOnHazards(thrown.Zone, thrown.Landing, thrown.Kind);
            if (thrown.Kind == GadgetRules.ThrowFlare)
            {
                HostLightFlare(thrown.Zone, thrown.Landing);
            }
            else if (thrown.Kind == GadgetRules.ThrowFirecracker)
            {
                HostBang(thrown.Zone, thrown.Landing);
            }
            else if (thrown.Kind == GadgetRules.ThrowFlashbang)
            {
                HostFlashbang(thrown.Zone, thrown.Landing);
            }
            else if (thrown.Kind == GadgetRules.ThrowPipeBomb)
            {
                HostDropBomb(thrown.Zone, thrown.Landing, thrown.Peer);
            }
            else
            {
                HostStartPatch(thrown.Zone, thrown.Landing, thrown.Kind);
            }
        }
    }

    // A save does not keep what is in the air or sputtering on the ground: it lies there unlit, to be picked up, so nothing thrown is lost.
    private void SaveThrown(SpillState lying)
    {
        foreach (PendingThrow thrown in pendingThrows)
        {
            lying.Drop(thrown.Zone, thrown.Landing, [new ItemStack { Id = GadgetRules.ItemOfThrow(thrown.Kind) }]);
        }

        foreach (GroundPatch bomb in patches.Where(p => p.Kind == GadgetRules.ThrowPipeBomb && p.Left > 0f))
        {
            lying.Drop(bomb.Zone, bomb.Position, [new ItemStack { Id = GadgetRules.ItemOfThrow(bomb.Kind) }]);
        }
    }

    /// <summary>A firecracker goes off at a point: everyone in the zone sees and hears it and the host draws the wandering zombies near it to the spot (host only).</summary>
    private void HostBang(int zone, Vector2 point)
    {
        ShowBang(zone, point);
        if (HasPeers)
        {
            Rpc(nameof(RpcBang), zone, point);
        }

        BroadcastSound("bang", zone, point);
        LureZombies(zone, point, GadgetRules.FirecrackerRadius, point, GadgetRules.FirecrackerSeconds);
        LoudNoise(zone, point, GadgetRules.FirecrackerRadius);
    }

    private void ShowBang(int zone, Vector2 point)
    {
        if (zone == Local.Zone)
        {
            EntityParent(zone).AddChild(new BangFlash(point));
            SpawnFxLocal(zone, point + new Vector2(0f, -4f), FxKind.Spark);
            SpawnFxLocal(zone, point, FxKind.Dust);
        }
    }

    private void HostLightFlare(int zone, Vector2 point)
    {
        if (flares.Count >= GadgetRules.MaxFlares)
        {
            return;
        }

        int id = nextFlareId++;
        AddFlare(id, zone, point, GadgetRules.FlareSeconds);
        BroadcastSound("flare", zone, point);
        if (HasPeers)
        {
            Rpc(nameof(RpcFlareLit), id, zone, point, GadgetRules.FlareSeconds);
        }
    }

    private void AddFlare(int id, int zone, Vector2 point, float seconds)
    {
        if (flares.All(f => f.Id != id))
        {
            flares.Add(new FlareState { Id = id, Zone = zone, Position = point, Left = seconds });
            nextFlareId = Math.Max(nextFlareId, id + 1);
        }
    }

    /// <summary>Returns whether a flare's glare covers a zombie, so it cannot make out players well and chasers lose them.</summary>
    private bool InFlareGlare(ZombieActor zombie)
        => flares.Count > 0 && flares.Any(f => f.Zone == zombie.Zone && GadgetRules.Dazzled(Candidate(zombie), f.Position));

    private void TickGlare(float dt)
    {
        glareTimer -= dt;
        if (glareTimer > 0f || flares.Count == 0)
        {
            return;
        }

        glareTimer = 0.4f;
        foreach (FlareState flare in flares)
        {
            foreach (ZombieActor zombie in ZombiesInZone(flare.Zone).ToList())
            {
                LureCandidate candidate = Candidate(zombie);
                if (GadgetRules.Dazzled(candidate, flare.Position) && zombie.TargetPeer >= 0)
                {
                    zombie.LoseTrack();
                }
                else if (GadgetRules.StalkerComes(candidate, flare.Position))
                {
                    zombie.Wake();
                    zombie.Lure(flare.Position, 8f);
                }
            }
        }
    }

    /// <summary>Tells a player who has just joined about the flares and traps that are out (host only).</summary>
    private void HostSendGadgetState(int peer)
    {
        string json = JsonSerializer.Serialize(new GadgetState
        {
            Traps = traps.Serialize(),
            Flares = flares.Select(f => new[] { f.Id, f.Zone, (int)MathF.Round(f.Position.X), (int)MathF.Round(f.Position.Y), (int)MathF.Round(f.Left * 10f) }).ToList(),
        });
        RpcId(peer, nameof(RpcGadgetState), json);
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcWhistle()
    {
        if (IsHost && built)
        {
            HostWhistle(Multiplayer.GetRemoteSenderId());
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcThrowGadget(int kind)
    {
        if (IsHost && built)
        {
            HostThrow(Multiplayer.GetRemoteSenderId(), Math.Clamp(kind, 0, GadgetRules.ThrowPipeBomb));
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcThrown(int zone, Vector2 from, Vector2 to, int kind)
    {
        if (built)
        {
            ShowThrow(zone, from, to, kind);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcBang(int zone, Vector2 point)
    {
        if (built && zone >= 0 && zone < City.Zones.Count)
        {
            ShowBang(zone, point);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcFlareLit(int id, int zone, Vector2 point, float seconds)
    {
        if (built && zone >= 0 && zone < City.Zones.Count)
        {
            AddFlare(id, zone, point, seconds);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcGadgetState(string json)
    {
        GadgetState? state = built ? JsonSerializer.Deserialize<GadgetState>(json) : null;
        if (state == null)
        {
            return;
        }

        traps.Load(state.Traps);
        foreach (int[] flare in state.Flares.Where(f => f.Length >= 5 && f[1] >= 0 && f[1] < City.Zones.Count))
        {
            AddFlare(flare[0], flare[1], new Vector2(flare[2], flare[3]), flare[4] / 10f);
        }
    }

    private sealed class GadgetState
    {
        public string Traps { get; init; } = string.Empty;

        public List<int[]> Flares { get; init; } = [];
    }
}
