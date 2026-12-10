namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<string, EncounterView> encounterViews = [];

    private EncounterServices? encounterServices;

    private int encounterZone = -1;

    private float encounterHazardTimer;

    /// <summary>Gets every street encounter of the city and what has happened at each. The state lives in the searched set, so saves and late joiners carry it.</summary>
    public EncounterBook StreetEncounters { get; private set; } = null!;

    /// <summary>Gets the clock the moving parts of encounters follow; it is the time played, so every machine is close to the same.</summary>
    public double EncounterClock => PlayedSeconds;

    private void InitEncounters()
    {
        StreetEncounters = new EncounterBook(readyPlans ?? EncounterPlanner.Plan(City), searchedSet);
        readyPlans = null;
        encounterServices = new EncounterServices(this);
    }

    /// <summary>Runs the host rules of the encounters in the streets players stand in, keeps the drawings of the local street up to date and hurts the local player in a live hazard.</summary>
    private void TickEncounters(float dt)
    {
        if (StreetEncounters == null || !built)
        {
            return;
        }

        SyncDay();
        RefreshEncounterBlocks();
        if (IsHost && encounterServices != null)
        {
            ReleaseHappenings();
            foreach (int zone in Players.Values.Where(p => !p.Dead).Select(p => p.Zone).Distinct().ToList())
            {
                foreach (EncounterPlan plan in StreetEncounters.LiveIn(zone))
                {
                    if (heldHappenings.Contains(plan.Key) || CoveredByThings(plan))
                    {
                        continue;
                    }

                    EncounterRegistry.Of(plan.Kind).Tick(encounterServices, plan, StreetEncounters.State(plan), dt);
                }
            }
        }

        SyncEncounterViews();
        encounterHazardTimer -= dt;
        if (encounterHazardTimer > 0f || Local.Dead || City.Zones[Local.Zone].Kind != ZoneKind.Street)
        {
            return;
        }

        encounterHazardTimer = 0.6f;
        EncounterWho who = EncounterWhoOf(Local.Position);
        foreach (EncounterPlan plan in StreetEncounters.LiveIn(Local.Zone))
        {
            // A happening that has not appeared yet cannot hurt.
            if (DailyPlanner.IsDaily(plan) && !encounterViews.ContainsKey(plan.Key))
            {
                continue;
            }

            float damage = EncounterRegistry.Of(plan.Kind).Hazard(plan, StreetEncounters.State(plan), EncounterClock, who);
            if (damage > 0f)
            {
                ApplyLocalPoison(damage, (int)(plan.Kind == EncounterKind.GasLeak ? HazardKind.Gas : HazardKind.Fire));
            }
        }
    }

    private EncounterWho EncounterWhoOf(Vector2 position)
        => new(position, Local.Bag.CountOf, Local.Bag.Equipped?.Id, CampfireRules.IsNight(lighting.Cycle.Hour));

    private void SyncEncounterViews()
    {
        bool entered = Local.Zone != encounterZone;
        if (entered)
        {
            foreach (EncounterView view in encounterViews.Values)
            {
                view.Free();
            }

            encounterViews.Clear();
            encounterZone = Local.Zone;
        }

        if (City.Zones[encounterZone].Kind != ZoneKind.Street)
        {
            return;
        }

        foreach (EncounterPlan plan in StreetEncounters.LiveIn(encounterZone))
        {
            EncounterState state = StreetEncounters.State(plan);
            if (!encounterViews.TryGetValue(plan.Key, out EncounterView? view))
            {
                // A new day's happening does not pop up in front of anyone: it is there once the spot is out of sight.
                if ((!entered && DailyPlanner.IsDaily(plan) && InSight(plan)) || CoveredByThings(plan))
                {
                    continue;
                }

                encounterViews[plan.Key] = new EncounterView(this, plan, state);
            }
            else if (view.Version != state.Version)
            {
                view.Rebuild();
            }
        }

        DropPastHappenings();
    }

    private Interaction? EncounterInteraction(ZoneInfo zone, Vector2 position)
    {
        if (StreetEncounters == null || zone.Kind != ZoneKind.Street)
        {
            return null;
        }

        EncounterWho who = EncounterWhoOf(position);
        foreach (EncounterPlan plan in StreetEncounters.LiveIn(zone.Id))
        {
            if (Math.Abs(plan.Anchor.X - position.X) > 460f || EncounterHasFallen(plan) || (DailyPlanner.IsDaily(plan) && !encounterViews.ContainsKey(plan.Key)))
            {
                continue;
            }

            EncounterAction? action = EncounterRegistry.Of(plan.Kind).Interact(plan, StreetEncounters.State(plan), who);
            if (action != null)
            {
                return new Interaction { Prompt = action.Prompt, Primary = () => UseEncounter(plan, action), Icon = action.Icon, IsRefused = action.Step.Length == 0, Anchor = EncounterAnchor(plan, position) };
            }
        }

        return null;
    }

    private static ActionAnchor EncounterAnchor(EncounterPlan plan, Vector2 position)
    {
        EncounterSpot? spot = plan.Spots.OrderBy(s => s.Point.DistanceSquaredTo(position)).FirstOrDefault();
        return new ActionAnchor(spot?.Point ?? plan.Anchor, 26f);
    }

    private void UseEncounter(EncounterPlan plan, EncounterAction action)
    {
        if (action.Step.Length == 0)
        {
            return;
        }

        BeginHold(() => FinishEncounter(plan, action), action.Seconds, FieldUseLook.ForIcon(action.Icon));
    }

    private void FinishEncounter(EncounterPlan plan, EncounterAction action)
    {
        if (action.PayCount > 0)
        {
            if (Local.Bag.CountOf(action.PayItem) < action.PayCount)
            {
                return;
            }

            Local.Bag.Remove(action.PayItem, action.PayCount);
            BagChanged();
            Local.HandOver(action.PayItem);
        }

        if (IsHost)
        {
            HostEncounterAct(Local.PeerId, plan.Key, action.Step, action.PayItem, action.PayCount);
        }
        else
        {
            RpcId(1, nameof(RpcEncounterAct), plan.Key, action.Step, action.PayItem, action.PayCount);
        }
    }

    private void HostEncounterAct(int peer, string key, string step, string payItem, int payCount)
    {
        SyncDay();
        EncounterState? state = StreetEncounters.Find(key);
        if (encounterServices == null)
        {
            return;
        }

        if (state == null)
        {
            // A happening whose day ended while the step was on its way: what was paid for it comes back.
            if (EncounterKeys.TryParse(key, out _, out _) && payCount is > 0 and <= 12 && ItemCatalog.Exists(payItem))
            {
                SendLoot(peer, [(payItem, payCount)]);
            }

            return;
        }

        bool accepted = EncounterRegistry.Of(state.Plan.Kind).Act(encounterServices, state.Plan, state, peer, step);
        if (accepted && state.Plan.Kind >= EncounterKind.EggBasket && state.Plan.Kind < EncounterKind.QuarantineFamily)
        {
            if (state.Plan.Kind >= EncounterKind.MovingBoxes)
            {
                CountLiving("tenthfinds");
            }
            else
            {
                CountLiving("ninthfinds");
            }
        }

        if (!accepted && payCount > 0 && payCount <= 12 && ItemCatalog.Exists(payItem))
        {
            SendLoot(peer, [(payItem, payCount)]);
        }
    }

    private void MarkEncounterFlag(string key)
    {
        searchedSet.Add(key);
        if (EncounterKeys.TryParse(key, out string encounter, out string flag) && StreetEncounters.Find(encounter) is { } state)
        {
            state.Stamp(flag, EncounterClock);
            state.Touch();
        }
    }

    private void ShowEncounterBark(int zone, Vector2 position, string text)
    {
        if (zone != Local.Zone)
        {
            return;
        }

        Node2D holder = new() { Position = position, Name = "EncounterBark" };
        holder.AddChild(new SpeechBubble(text, 44f));
        EntityParent(zone).AddChild(holder);
        GetTree().CreateTimer(BarkPlan.BubbleSeconds + 0.5f).Timeout += () =>
        {
            if (IsInstanceValid(holder))
            {
                holder.QueueFree();
            }
        };
    }

    private void ApplyReveal(string kind)
    {
        if (!Enum.TryParse(kind, out SourceKind source) || !City.Sources.ContainsKey(source))
        {
            return;
        }

        LocationId id = LocationId.Of(source);
        Learn(id);
        if (!Locations.Has(id))
        {
            return;
        }

        Track(id);
        PlaySound("click", Local.Position, Local.Zone, 0.8f);
    }

    /// <summary>Returns the source the radio of an encounter points at: the nearest known source the base is not connected to, by streets and then distance along the street. Null when every known source is connected.</summary>
    public SourceKind? NearestUnconnectedSource(int zone, Vector2 from)
    {
        SourceKind? best = null;
        float bestScore = float.MaxValue;
        foreach (SourceDef def in Campaign.Revealed().Where(d => !Campaign.IsConnected(d.Kind)))
        {
            if (!City.Sources.TryGetValue(def.Kind, out int id))
            {
                continue;
            }

            BuildingInfo building = City.Buildings[id];
            int hops = City.Distance(zone, building.Street);
            float score = ((hops < 0 ? 99 : hops) * 10000f) + (building.Street == zone ? Math.Abs(building.CenterX - from.X) : 0f);
            if (score < bestScore)
            {
                bestScore = score;
                best = def.Kind;
            }
        }

        return best;
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcEncounterAct(string key, string step, string payItem, int payCount)
    {
        if (IsHost && built)
        {
            HostEncounterAct(Multiplayer.GetRemoteSenderId(), key, step, payItem, payCount);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcEncounterFlag(string key)
    {
        if (built)
        {
            MarkEncounterFlag(key);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcEncounterBark(int zone, float x, float y, string text)
    {
        if (built)
        {
            ShowEncounterBark(zone, new Vector2(x, y), text);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcEncounterReveal(string kind)
    {
        if (built)
        {
            ApplyReveal(kind);
        }
    }

    // What the encounter rules may ask of the world, on the host.
    private sealed class EncounterServices(GameWorld world) : IEncounterHost
    {
        public int Group => world.ZombieGroup;

        public bool Night => CampfireRules.IsNight(world.lighting.Cycle.Hour);

        public float Hour => world.lighting.Cycle.Hour;

        public double Clock => world.EncounterClock;

        public void Lure(int zone, Vector2 position, float radius)
        {
            Vector2 toward = new(position.X, CityMap.LaneY);
            world.LureZombies(zone, toward, radius * WeatherRules.NoiseFactor(world.eventKind), toward, 8f);
        }

        public void Give(int peer, IReadOnlyList<(string Id, int Count)> loot)
            => world.SendLoot(peer, loot.ToList());

        public void Bark(int zone, Vector2 position, string text)
        {
            world.ShowEncounterBark(zone, position, text);
            if (world.HasPeers)
            {
                world.Rpc(nameof(RpcEncounterBark), zone, position.X, position.Y, text);
            }
        }

        public void Sound(string name, int zone, Vector2 position)
            => world.BroadcastSound(name, zone, position);

        public void Flag(EncounterPlan plan, string flag)
        {
            string key = EncounterKeys.Flag(plan.Key, flag);
            world.MarkEncounterFlag(key);
            if (world.HasPeers)
            {
                world.Rpc(nameof(RpcEncounterFlag), key);
            }
        }

        public void SpawnZombies(int zone, Vector2 around, int count, float min, float max)
            => world.SpawnAround(zone, around, world.Difficulty.Zombies(CoopRules.Scale(count, world.Players.Count)), min, max, true);

        public void SpawnRaiders(int zone, IReadOnlyList<Vector2> at)
        {
            ZoneInfo street = world.City.Zones[zone];
            PlayerActor? target = world.Players.Values.Where(p => !p.Dead && p.Zone == zone).OrderBy(p => p.Position.DistanceTo(at.Count > 0 ? at[0] : p.Position)).FirstOrDefault();
            HostileBand band = new(world.nextBandId++, HostileBandKind.Caravan);
            for (int i = 0; i < at.Count; i++)
            {
                Vector2 point = street.CanStand(at[i]) ? at[i] : new Vector2(at[i].X, CityMap.LaneY);
                HostileActor hostile = world.SpawnHostile(i == 0 && world.ZombieGroup >= 3 ? HostileKind.Leader : i < 2 ? HostileKind.Raider : HostileKind.Scout, zone, point, band);
                if (target != null)
                {
                    hostile.AssignTarget(target.PeerId);
                }

                world.hostileGuards[hostile.Id] = ([], ambushCache);
            }

            world.bands.Add(band);
        }

        public void PlaceStash(int zone, Vector2 around, int seed)
        {
            SeededRandom random = SeededRandom.From(world.Seed, 963, seed);
            Vector2 point = world.City.FindStreetPoint(random, zone, around, 220f, 420f) ?? around + new Vector2(240f, 0f);
            world.AddSite(EventSiteKind.Crate, zone, point, "supply_crate");
        }

        public void Reveal(int peer, int zone, Vector2 from)
        {
            string kind = world.NearestUnconnectedSource(zone, from)?.ToString() ?? string.Empty;
            if (peer == world.Multiplayer.GetUniqueId())
            {
                world.ApplyReveal(kind);
            }
            else
            {
                world.RpcId(peer, nameof(RpcEncounterReveal), kind);
            }
        }

        public void Morale()
        {
            bool any = false;
            foreach (SurvivorMember member in world.Survivors.Members.Where(m => m.Missed > 0))
            {
                member.Missed = Math.Max(0, member.Missed - TemperamentRules.MoraleRelief(TemperamentRules.Of(member.Personality)));
                any = true;
            }

            if (any)
            {
                world.BroadcastSurvivors();
            }
        }

        public bool PlayerNear(int zone, Vector2 position, float radius)
            => world.Players.Values.Any(p => !p.Dead && p.Zone == zone && p.Position.DistanceTo(position) <= radius);
    }
}
