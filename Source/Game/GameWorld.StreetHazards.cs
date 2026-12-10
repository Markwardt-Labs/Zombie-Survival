namespace Markwardt.ZombieSurvival;

public sealed partial class GameWorld
{
    private readonly Dictionary<int, LiveCarNode> carNodes = [];

    private readonly Dictionary<int, FuelSpillNode> spillNodes = [];

    private readonly Dictionary<int, GlassNode> glassNodes = [];

    private readonly Dictionary<int, float> alarmCalls = [];

    // Who set a fire going, who is credited with what it kills.
    private readonly Dictionary<int, int> igniters = [];

    private readonly Dictionary<(bool Zombie, int Id), (Vector2 At, double Crunched)> footing = [];

    private readonly HashSet<(int Zombie, int Car)> brushed = [];

    private readonly Dictionary<int, double> glassHeard = [];

    private int alarmBeat;

    private float burnClock;

    private float stepClock;

    private int hazardZone = -1;

    /// <summary>Gets the live cars, fuel leaks and broken glass of the city, the same on every machine.</summary>
    public StreetHazardPlan HazardPlan => City.StreetHazards;

    /// <summary>Gets what has happened to them: alarms ringing or spent, fuel burning or burnt, cans drained.</summary>
    public StreetHazardState StreetHazards { get; } = new();

    private void UpdateStreetHazards(float dt)
    {
        int[] ringing = [.. StreetHazards.Ringing.Keys];
        int[] burning = [.. StreetHazards.Burning.Keys];
        StreetHazards.Advance(dt);
        if (IsHost)
        {
            foreach (int car in ringing.Where(c => StreetHazards.Spent(c)))
            {
                SendCarAlarm(car, 0f);
            }

            foreach (int spill in burning.Where(s => !StreetHazards.Burning.ContainsKey(s)))
            {
                SendSpillFire(spill, 0f);
            }

            TickAlarms(dt);
            TickBurningSpills(dt);
            TickHazardTouches(dt);
        }

        SyncStreetHazardNodes();
        NoticeStreetHazards();
    }

    private void TickAlarms(float dt)
    {
        foreach (int id in StreetHazards.Ringing.Keys)
        {
            float wait = alarmCalls.GetValueOrDefault(id) - dt;
            if (wait <= 0f && HazardPlan.Cars.FirstOrDefault(c => c.Id == id) is { } car)
            {
                wait = StreetHazardRules.AlarmPulse;
                BroadcastSound(alarmBeat++ % 4 == 3 ? "carhorn" : "caralarm", car.Zone, car.Prop.Position);
                LureZombies(car.Zone, car.Prop.Position, StreetHazardRules.AlarmRadius * WeatherRules.NoiseFactor(eventKind), car.Call, StreetHazardRules.AlarmPulse + 3f);
                ScareFerals(car.Zone, car.Prop.Position, StreetHazardRules.AlarmRadius);
            }

            alarmCalls[id] = wait;
        }
    }

    /// <summary>Sets off the alarm of a car whose battery is still good (host only) and returns whether it went off.</summary>
    public bool TripCar(LiveCar car)
    {
        if (!StreetHazards.Armed(car.Id))
        {
            return false;
        }

        StreetHazards.Ring(car.Id, StreetHazardRules.AlarmSeconds);
        alarmCalls[car.Id] = 0f;
        SendCarAlarm(car.Id, StreetHazardRules.AlarmSeconds);
        BroadcastFx(car.Zone, car.Prop.Position + new Vector2(0f, -22f), FxKind.Shards);
        return true;
    }

    /// <summary>Sets the fuel of a spill alight (host only): it roars, draws the dead, sets off the cars beside it and burns whatever stands in it.</summary>
    public bool IgniteSpill(FuelSpill spill, int attacker)
    {
        if (!StreetHazards.Wet(spill.Id))
        {
            return false;
        }

        float seconds = StreetHazardRules.BurnSeconds * WeatherRules.FireFactor(eventKind);
        StreetHazards.Burn(spill.Id, seconds);
        igniters[spill.Id] = attacker;
        SendSpillFire(spill.Id, seconds);
        ShowIgnition(spill);
        BroadcastSound("fuelwhoosh", spill.Zone, spill.Position);
        BroadcastFx(spill.Zone, spill.Position + new Vector2(0f, -8f), FxKind.Spark);
        BroadcastFx(spill.Zone, spill.Position, FxKind.Dust);
        LureZombies(spill.Zone, spill.Position, StreetHazardRules.IgniteRadius * WeatherRules.NoiseFactor(eventKind), spill.Position, 8f);
        ScareFerals(spill.Zone, spill.Position, StreetHazardRules.IgniteRadius);
        foreach (LiveCar car in HazardPlan.Cars.Where(c => c.Zone == spill.Zone && c.Box.Grow(70f).Intersects(StreetHazardRules.SpillBox(spill.Position, spill.Radius))))
        {
            TripCar(car);
        }

        return true;
    }

    // The middles of the leaks on fire, which the wandering dead shy from like any other flames.
    private IEnumerable<Vector2> BurningFuel(int zone)
        => StreetHazards.Burning.Count == 0 ? [] : HazardPlan.Spills.Where(s => s.Zone == zone && StreetHazards.Burning.ContainsKey(s.Id)).Select(s => s.Position);

    private void ShowIgnition(FuelSpill spill)
    {
        if (Local != null && Local.Zone == spill.Zone && Local.Position.DistanceTo(spill.Position) < 420f)
        {
            Shake(3f, 0.35f);
        }
    }

    private void TickBurningSpills(float dt)
    {
        // Open flame lying in a leak lights it, whoever made the flame.
        foreach (FuelSpill spill in HazardPlan.Spills)
        {
            if (StreetHazards.Wet(spill.Id) && FlameIn(spill))
            {
                IgniteSpill(spill, -1);
            }
        }

        burnClock -= dt;
        if (burnClock > 0f || StreetHazards.Burning.Count == 0)
        {
            return;
        }

        burnClock = StreetHazardRules.BurnTick;
        foreach (FuelSpill spill in HazardPlan.Spills)
        {
            if (!StreetHazards.Burning.ContainsKey(spill.Id))
            {
                continue;
            }

            foreach (PlayerActor player in Players.Values)
            {
                if (!player.Dead && player.Zone == spill.Zone && StreetHazardRules.InSpill(spill.Position, spill.Radius, player.Position, 3f))
                {
                    HurtOverTime(player, StreetHazardRules.BurnPlayerDamage, HazardKind.Fire);
                }
            }

            BurnFerals(spill.Zone, p => StreetHazardRules.InSpill(spill.Position, spill.Radius, p, 5f), StreetHazardRules.BurnZombieDamage, igniters.GetValueOrDefault(spill.Id, -1));
            foreach (ZombieActor zombie in ZombiesInZone(spill.Zone).ToList())
            {
                if (zombie.State is not (ZombieState.Dead or ZombieState.Dormant or ZombieState.Rising) && StreetHazardRules.InSpill(spill.Position, spill.Radius, zombie.Position, 5f)
                    && zombie.TakeHit(StreetHazardRules.BurnZombieDamage, Vector2.Zero, igniters.GetValueOrDefault(spill.Id, -1)))
                {
                    OnZombieKilled(zombie);
                }
            }

            ScorchLiving(spill);
        }
    }

    private bool FlameIn(FuelSpill spill)
        => patches.Any(p => p.Zone == spill.Zone && p.Kind == GadgetRules.ThrowMolotov && p.Left > 0f && StreetHazardRules.InSpill(spill.Position, spill.Radius, p.Position, 22f))
            || hazards.Any(h => IsInstanceValid(h) && h.Active && h.Kind == HazardKind.Fire && h.Zone == spill.Zone && StreetHazardRules.InSpill(spill.Position, spill.Radius, h.Position, 14f))
            || campfires.Any(f => f.Zone == spill.Zone && StreetHazardRules.InSpill(spill.Position, spill.Radius, f.Position, 8f));

    // Who steps on glass and who runs into a car, looked at ten times a second.
    private void TickHazardTouches(float dt)
    {
        stepClock -= dt;
        if (stepClock > 0f)
        {
            return;
        }

        stepClock = 0.1f;
        if (footing.Count > Zombies.Count + 96)
        {
            footing.Clear();
            brushed.Clear();
        }

        foreach (PlayerActor player in Players.Values)
        {
            if (!player.Dead && !player.IsHiding)
            {
                Touch((false, player.PeerId), player.Zone, player.Position, player);
            }
        }

        foreach (ZombieActor zombie in Zombies.Values)
        {
            if (zombie.State is ZombieState.Wander or ZombieState.Chase)
            {
                Touch((true, zombie.Id), zombie.Zone, zombie.Position, null, zombie);
            }
        }
    }

    private void Touch((bool Zombie, int Id) key, int zone, Vector2 position, PlayerActor? player, ZombieActor? zombie = null)
    {
        if (City.Zones[zone].Kind != ZoneKind.Street)
        {
            return;
        }

        (Vector2 At, double Crunched) was = footing.GetValueOrDefault(key, (position, -10.0));
        bool moved = was.At.DistanceSquaredTo(position) is > 0.6f and < 3600f;
        double crunched = was.Crunched;
        if (moved && playTime - crunched >= StreetHazardRules.GlassStep && HazardPlan.Glass.FirstOrDefault(g => g.Zone == zone && StreetHazardRules.OnGlass(g.Position, g.HalfWidth, position)) is { } patch)
        {
            crunched = playTime;
            if (player != null)
            {
                CrunchGlass(player);
            }
            else if (playTime - glassHeard.GetValueOrDefault(patch.Id, -10.0) >= 0.3)
            {
                // The dead give themselves away on it, which a careful player hears coming; a crowd is one grinding, not twenty.
                glassHeard[patch.Id] = playTime;
                BroadcastSound("glasscrunch", zone, position);
            }
        }

        footing[key] = (position, crunched);
        if (!moved)
        {
            return;
        }

        foreach (LiveCar car in HazardPlan.Cars)
        {
            if (car.Zone != zone || !StreetHazards.Armed(car.Id))
            {
                continue;
            }

            if (!StreetHazardRules.Bumps(car.Box, was.At, position))
            {
                continue;
            }

            if (player != null && player.Clip == AnimClip.Run)
            {
                TripCar(car);
            }
            else if (zombie != null && zombie.State == ZombieState.Chase && brushed.Add((zombie.Id, car.Id)) && spawnRandom.Chance(0.2f))
            {
                TripCar(car);
            }
        }
    }

    private void CrunchGlass(PlayerActor player)
    {
        float radius = StreetHazardRules.StepNoise(player.Crouched, player.Clip == AnimClip.Run);
        if (radius <= 0f)
        {
            return;
        }

        BroadcastSound("glasscrunch", player.Zone, player.Position);
        BroadcastFx(player.Zone, player.Position + new Vector2(0f, -2f), FxKind.Shards);
        LureZombies(player.Zone, player.Position, radius * WeatherRules.NoiseFactor(eventKind), player.Position, 7f);
    }

    // A blow that reaches a live car sets it off.
    private void StrikeHazards(int zone, Vector2 position, bool right, float reach)
    {
        foreach (LiveCar car in HazardPlan.Cars.Where(c => c.Zone == zone && StreetHazardRules.SwingHits(c.Box, position, right, reach)))
        {
            if (TripCar(car))
            {
                BroadcastSound("clank", zone, car.Prop.Position);
            }
        }
    }

    // A shot goes as far as the last body that stopped it: cars on the way are struck and a gun's spark lights spilled fuel.
    private void ShootHazards(int attacker, int zone, Vector2 position, bool right, RangedSpec spec, float stop)
    {
        foreach (LiveCar car in HazardPlan.Cars.Where(c => c.Zone == zone && StreetHazardRules.ShotMeets(position, right, stop, c.Box) != null))
        {
            TripCar(car);
        }

        if (!StreetHazardRules.Sparks(spec))
        {
            return;
        }

        foreach (FuelSpill spill in HazardPlan.Spills.Where(s => s.Zone == zone && StreetHazardRules.ShotMeets(position, right, stop, StreetHazardRules.SpillBox(s.Position, s.Radius)) != null))
        {
            IgniteSpill(spill, attacker);
        }
    }

    // A thrown thing that bangs or burns coming down by a car or on a leak.
    private void LandOnHazards(int zone, Vector2 point, int kind)
    {
        if (kind != GadgetRules.ThrowMolotov && kind != GadgetRules.ThrowFirecracker && kind != GadgetRules.ThrowFlare)
        {
            return;
        }

        foreach (FuelSpill spill in HazardPlan.Spills.Where(s => s.Zone == zone && StreetHazardRules.InSpill(s.Position, s.Radius, point, 22f)))
        {
            IgniteSpill(spill, -1);
        }

        if (kind != GadgetRules.ThrowFlare)
        {
            foreach (LiveCar car in HazardPlan.Cars.Where(c => c.Zone == zone && c.Box.Grow(34f).HasPoint(point)))
            {
                TripCar(car);
            }
        }
    }

    private Interaction? StreetHazardInteraction(ZoneInfo zone, Vector2 position)
    {
        if (zone.Kind != ZoneKind.Street)
        {
            return null;
        }

        foreach (LiveCar car in HazardPlan.Cars.Where(c => c.Zone == zone.Id && StreetHazards.Ringing.ContainsKey(c.Id) && c.Box.Grow(16f).HasPoint(position)))
        {
            int id = car.Id;
            return new Interaction { Prompt = "E  Rip out the horn wire", Primary = () => SilenceCar(id), Icon = ActionIcon.Smash, Anchor = new ActionAnchor(car.Prop.Position, 30f) };
        }

        foreach (FuelSpill spill in HazardPlan.Spills.Where(s => s.Zone == zone.Id && StreetHazards.Wet(s.Id) && !StreetHazards.Drained(s.Id) && s.Can.DistanceTo(position) < 24f))
        {
            int id = spill.Id;
            return new Interaction { Prompt = "E  Drain what is left in the can", Primary = () => DrainCan(id), Icon = ActionIcon.Take, Anchor = new ActionAnchor(spill.Can, 18f) };
        }

        return null;
    }

    private void SilenceCar(int id)
    {
        Local.StartWork(FieldUseLook.Gadget("lockpick"), FieldUseLook.BriefSeconds, false);
        if (IsHost)
        {
            HostSilenceCar(Local.PeerId, id);
        }
        else
        {
            RpcId(1, nameof(RpcSilenceCar), id);
        }
    }

    private void HostSilenceCar(int peer, int id)
    {
        if (GetPlayer(peer) is not { Dead: false } player || !StreetHazards.Ringing.ContainsKey(id)
            || HazardPlan.Cars.FirstOrDefault(c => c.Id == id) is not { } car || car.Zone != player.Zone || !car.Box.Grow(24f).HasPoint(player.Position))
        {
            return;
        }

        StreetHazards.Ring(id, 0f);
        SendCarAlarm(id, 0f);
        BroadcastSound("wirecut", car.Zone, car.Prop.Position);
    }

    private void DrainCan(int id)
    {
        Local.StartWork(FieldUseLook.Gadget("lockpick"), FieldUseLook.BriefSeconds, false);
        if (IsHost)
        {
            HostDrainCan(Local.PeerId, id);
        }
        else
        {
            RpcId(1, nameof(RpcDrainCan), id);
        }
    }

    private void HostDrainCan(int peer, int id)
    {
        if (GetPlayer(peer) is not { Dead: false } player || !StreetHazards.Wet(id) || StreetHazards.Drained(id)
            || HazardPlan.Spills.FirstOrDefault(s => s.Id == id) is not { } spill || spill.Zone != player.Zone || spill.Can.DistanceTo(player.Position) > 32f)
        {
            return;
        }

        StreetHazards.Drain(id);
        SendGrant(peer, "fuel", StreetHazardRules.CanFuel);
        BroadcastSound("tapdrip", spill.Zone, spill.Can);
        if (HasPeers)
        {
            Rpc(nameof(RpcSpillDrained), id);
        }
    }

    // The nodes of the zone in view, made when it is entered and dropped when it is left.
    private void SyncStreetHazardNodes()
    {
        int zone = Local.Zone;
        if (zone == hazardZone && carNodes.Values.All(IsInstanceValid) && spillNodes.Values.All(IsInstanceValid) && glassNodes.Values.All(IsInstanceValid))
        {
            foreach (LiveCarNode node in carNodes.Values)
            {
                node.Hold(views.GetValueOrDefault(zone)?.VehicleSprite(node.Car.Prop));
            }

            return;
        }

        foreach (Node node in carNodes.Values.Cast<Node>().Concat(spillNodes.Values).Concat(glassNodes.Values).Where(IsInstanceValid).ToList())
        {
            node.GetParent()?.RemoveChild(node);
            node.QueueFree();
        }

        carNodes.Clear();
        spillNodes.Clear();
        glassNodes.Clear();
        hazardZone = zone;
        if (City.Zones[zone].Kind != ZoneKind.Street)
        {
            return;
        }

        Node2D parent = EntityParent(zone);
        foreach (LiveCar car in HazardPlan.Cars.Where(c => c.Zone == zone))
        {
            parent.AddChild(carNodes[car.Id] = new LiveCarNode(this, car));
        }

        foreach (FuelSpill spill in HazardPlan.Spills.Where(s => s.Zone == zone))
        {
            parent.AddChild(spillNodes[spill.Id] = new FuelSpillNode(this, spill));
        }

        foreach (GlassPatch patch in HazardPlan.Glass.Where(g => g.Zone == zone))
        {
            parent.AddChild(glassNodes[patch.Id] = new GlassNode(patch));
        }
    }

    // The first good look at each kind of hazard is spoken aloud, and unlocks its hint.
    private void NoticeStreetHazards()
    {
        if (Local.Dead || Local.IsHiding || !load.IsDone)
        {
            return;
        }

        int zone = Local.Zone;
        Vector2 at = Local.Position;
        float range = StreetHazardRules.SightRange;
        if (!Discoveries.Has(DiscoveryFlag.LiveCar) && HazardPlan.Cars.Any(c => c.Zone == zone && StreetHazards.Armed(c.Id) && c.Prop.Position.DistanceTo(at) < range))
        {
            Remark(DiscoveryFlag.LiveCar, "That red light. Alarm's still live.");
        }
        else if (!Discoveries.Has(DiscoveryFlag.FuelSpill) && HazardPlan.Spills.Any(s => s.Zone == zone && StreetHazards.Wet(s.Id) && s.Position.DistanceTo(at) < range))
        {
            Remark(DiscoveryFlag.FuelSpill, "Smells like gas. One spark would do it.");
        }
        else if (!Discoveries.Has(DiscoveryFlag.BrokenGlass) && HazardPlan.Glass.Any(g => g.Zone == zone && g.Position.DistanceTo(at) < range * 0.7f))
        {
            Remark(DiscoveryFlag.BrokenGlass, "Glass. Step soft or step around.");
        }
    }

    private void Remark(DiscoveryFlag flag, string line)
    {
        Discover(flag);
        LocalSay(line);
    }

    private void SendCarAlarm(int id, float left)
    {
        if (HasPeers)
        {
            Rpc(nameof(RpcCarAlarm), id, left);
        }
    }

    private void SendSpillFire(int id, float left)
    {
        if (HasPeers)
        {
            Rpc(nameof(RpcSpillFire), id, left);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcCarAlarm(int id, float left)
    {
        if (built)
        {
            StreetHazards.Ring(id, left);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSpillFire(int id, float left)
    {
        if (!built)
        {
            return;
        }

        bool caught = StreetHazards.Wet(id);
        StreetHazards.Burn(id, left);
        if (caught && HazardPlan.Spills.FirstOrDefault(s => s.Id == id) is { } spill)
        {
            ShowIgnition(spill);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSpillDrained(int id)
        => StreetHazards.Drain(id);

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcStreetHazards(string json)
    {
        if (built && JsonSerializer.Deserialize<StreetHazardData>(json) is { } data)
        {
            StreetHazards.Load(data);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSilenceCar(int id)
    {
        if (IsHost && built)
        {
            HostSilenceCar(Multiplayer.GetRemoteSenderId(), id);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcDrainCan(int id)
    {
        if (IsHost && built)
        {
            HostDrainCan(Multiplayer.GetRemoteSenderId(), id);
        }
    }
}
