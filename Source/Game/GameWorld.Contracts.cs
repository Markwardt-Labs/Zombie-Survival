namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, float> boardSpots = [];

    private readonly Dictionary<int, int> hunted = [];

    private readonly Dictionary<int, float> holdTime = [];

    private Dictionary<District, IReadOnlyList<ContractSpot>> contractSites = [];

    private float? baseBoardX;

    private ContractBoardView? boardView;

    private readonly List<Node2D> contractNodes = [];

    private string contractNodeStamp = string.Empty;

    private float contractCheck;

    private float contractTrack;

    private bool contractsDirty;

    private int boardZone = -1;

    /// <summary>Gets the board of the day, the jobs taken and the reputation of the players. The host decides and every machine mirrors it.</summary>
    public ContractState Contracts { get; } = new();

    /// <summary>Gets whether the base has a contract board: it needs a Radio Room or a Watch Post.</summary>
    public bool BaseBoardUnlocked => Campaign.Base >= 0 && (Campaign.HasProject(BaseProjects.RadioRoom) || Campaign.HasProject(BaseProjects.WatchPost));

    /// <summary>Gets the seconds until the board is written again.</summary>
    public float BoardRefreshSeconds => (float)(DayCycle.DayLength - (PlayedSeconds % DayCycle.DayLength));

    /// <summary>Returns the name of a building for a job.</summary>
    public string ContractPlace(int building)
        => building < 0 || building >= City.Buildings.Count ? "an unknown place" : City.Buildings[building].CustomName ?? City.Buildings[building].Name;

    /// <summary>Returns the x of the contract board of a room, or null when it has none.</summary>
    public float? BoardX(ZoneInfo zone)
    {
        if (!zone.IsRoom)
        {
            return null;
        }

        if (boardSpots.TryGetValue(zone.Id, out float spot))
        {
            return spot;
        }

        if (BaseBoardUnlocked && City.Buildings[Campaign.Base].Rooms.Count > 0 && City.Buildings[Campaign.Base].Rooms[0] == zone.Id)
        {
            baseBoardX ??= ContractBoards.FindX(zone, zone.Width * 0.62f);
            return baseBoardX;
        }

        return null;
    }

    /// <summary>Asks the host to take, give up or hand in a job. A fetch hands its items in from the bag of the player, which leave the bag first and come back if the host refuses.</summary>
    public void ContractAction(string action, int id)
    {
        Contract? job = Contracts.Find(id);
        string item = string.Empty;
        int count = 0;
        if (action == "turnin" && job != null && ContractRules.CarriesItems(job.Kind))
        {
            if (Local.Bag.CountOf(job.Item) < job.Count)
            {
                return;
            }

            item = job.Item;
            count = job.Count;
            Local.Bag.Remove(item, count);
            BagChanged();
            Local.HandOver(item);
        }

        SendContractAction(action, id, item, count);
    }

    private void SendContractAction(string action, int id, string item, int count)
    {
        if (IsHost)
        {
            HostContractAction(Local.PeerId, action, id, item, count);
        }
        else
        {
            RpcId(1, nameof(RpcContractAction), action, id, item, count);
        }
    }

    private void InitContracts()
    {
        contractSites = ContractSites.Plan(City, StreetEncounters.Plans);
        foreach (SafehousePlan plan in Safehouses)
        {
            if (SeededRandom.From(Seed, 972, plan.Building).Chance(0.5f) && ContractBoards.FindX(City.Zones[plan.Zone], plan.Bed.X + 90f) is { } x)
            {
                boardSpots[plan.Zone] = x;
            }
        }
    }

    private ContractContext ContractContextNow(int day)
    {
        List<int> outposts = Campaign.Outposts.Where(o => !CampaignState.IsRouteNode(o) && o >= 0 && o < City.Buildings.Count && City.Buildings[o].Rooms.Count > 0).Order().ToList();
        List<int> destinations = Campaign.Revealed().Select(d => City.Sources.GetValueOrDefault(d.Kind, -1)).Where(b => b >= 0 && b != Campaign.Base && City.Buildings[b].Rooms.Count > 0).Distinct().Order().ToList();
        return new ContractContext
        {
            Seed = Seed,
            Day = day,
            Group = ZombieGroup,
            Difficulty = Difficulty.Level,
            Districts = City.Zones.Where(z => z.Kind == ZoneKind.Street).Select(z => z.District).Distinct().Order().ToList(),
            Sites = contractSites,
            Outposts = outposts,
            Destinations = destinations,
            CanDefend = Campaign.Base >= 0 && Campaign.Threat() > 0,
            ExtraDays = ProjectGoods.CourierDays(Campaign.HasProject(BaseProjects.CourierPost)),
        };
    }

    private void TickContracts(float dt)
    {
        if (!built || contractSites == null)
        {
            return;
        }

        Contracts.Tick(dt);
        if (IsHost)
        {
            int day = (int)(PlayedSeconds / DayCycle.DayLength);
            if (day != Contracts.Day)
            {
                Contracts.NewBoard(day, ContractPlan.Board(ContractContextNow(day)));
                BroadcastContracts();
            }

            TickEscort(dt);
            contractCheck -= dt;
            if (contractCheck <= 0f)
            {
                contractCheck = 0.5f;
                HostContractCheck();
            }
        }

        SyncBoardView();
        SyncContactRadio(dt);
        SyncContractNodes();
        SyncEscortNode();
        contractTrack -= dt;
        if (contractTrack <= 0f)
        {
            contractTrack = 0.4f;
            Hud.SetContractTracker(TrackerText());
        }
    }

    private string TrackerText()
    {
        Contract? job = Contracts.Active.OrderBy(c => c.Ready ? 1 : 0).ThenBy(c => c.Left).FirstOrDefault();
        return job == null ? string.Empty : ContractText.Tracker(job, ContractPlace, Local.Bag.CountOf);
    }

    private void HostContractCheck()
    {
        bool changed = contractsDirty;
        contractsDirty = false;
        foreach (Contract job in Contracts.Active.ToList())
        {
            if (job.Left <= 0f)
            {
                HostReclaimParcels(job);
                Contracts.Fail(job);
                changed = true;
                continue;
            }

            if (job.Ready)
            {
                continue;
            }

            changed |= job.Mechanic switch
            {
                ContractKind.Survey => CheckSurvey(job),
                ContractKind.Hunt => CheckHunt(job),
                ContractKind.Hold => CheckHold(job),
                ContractKind.Escort => CheckEscort(job),
                _ => false,
            };
        }

        if (changed)
        {
            BroadcastContracts();
        }
    }

    private bool CheckSurvey(Contract job)
    {
        bool changed = false;
        foreach (ContractSpot spot in job.Spots.Where(s => !s.Done))
        {
            if (Players.Values.Any(p => !p.Dead && p.Zone == spot.Zone && Math.Abs(p.Position.X - spot.X) < 56f && Math.Abs(p.Position.Y - spot.Y) < 44f))
            {
                spot.Done = true;
                job.Progress = job.Spots.Count(s => s.Done);
                BroadcastSound("pickup", spot.Zone, spot.Point);
                changed = true;
            }
        }

        return changed;
    }

    private bool CheckHold(Contract job)
    {
        ContractSpot spot = job.Spots[0];
        PlayerActor? holder = Players.Values.FirstOrDefault(p => !p.Dead && p.Zone == spot.Zone && Math.Abs(p.Position.X - spot.X) < 90f && Math.Abs(p.Position.Y - spot.Y) < 60f);
        if (holder == null)
        {
            return false;
        }

        float before = holdTime.GetValueOrDefault(job.Id, job.Progress);
        float after = before + 0.5f;
        holdTime[job.Id] = after;
        if ((int)(after / 12f) > (int)(before / 12f))
        {
            LureZombies(spot.Zone, spot.Point, 520f, spot.Point, 4f);
        }

        if ((int)after == job.Progress)
        {
            return false;
        }

        job.Progress = Math.Min(job.Goal, (int)after);
        return true;
    }

    private bool CheckHunt(Contract job)
    {
        if (hunted.TryGetValue(job.Id, out int id) && Zombies.TryGetValue(id, out ZombieActor? alive) && alive.Alive)
        {
            return false;
        }

        PlayerActor? target = Players.Values.FirstOrDefault(p => !p.Dead && City.Zones[p.Zone].Kind == ZoneKind.Street && City.Zones[p.Zone].District == job.District);
        if (target == null)
        {
            return false;
        }

        SeededRandom random = SeededRandom.From(job.Seed, (int)PlayedSeconds);
        Vector2? point = City.FindStreetPoint(random, target.Zone, target.Position, 420f, 760f);
        if (point == null)
        {
            return false;
        }

        ZombieActor brute = SpawnZombie(ContractPlan.HuntKind(job), target.Zone, point.Value);
        brute.MakeHunted(ZombieGroup);
        hunted[job.Id] = brute.Id;
        if (job.Kind == ContractKind.SwarmBounty)
        {
            SpawnPack(brute, false);
        }

        BroadcastSound("groan", target.Zone, point.Value);
        return false;
    }

    private bool CheckEscort(Contract job)
    {
        if (escortJob != job.Id)
        {
            PlayerActor? leader = Players.Values.Where(p => !p.Dead).OrderBy(p => p.Position.DistanceTo(escortPos)).FirstOrDefault();
            if (leader != null)
            {
                StartEscort(job, leader);
            }

            return false;
        }

        BuildingInfo destination = City.Buildings[job.Building];
        if (escortZone == destination.Street && Math.Abs(escortPos.X - destination.DoorX) < 90f)
        {
            job.Progress = 1;
            escortJob = -1;
            BroadcastCue("objective", 0.6f);
            return true;
        }

        return false;
    }

    /// <summary>Counts a zombie put down toward the clear and hunt jobs (host only).</summary>
    private void HostContractKill(ZombieActor zombie)
    {
        District district = City.Zones[zombie.Zone].District;
        foreach (Contract job in Contracts.Active)
        {
            if (job.Ready)
            {
                continue;
            }

            if (job.Mechanic == ContractKind.Clear && job.District == district)
            {
                job.Progress++;
                contractsDirty = true;
            }
            else if (job.Mechanic == ContractKind.Sweep && job.District == district && City.Zones[zombie.Zone].IsRoom)
            {
                job.Progress++;
                contractsDirty = true;
            }
            else if (job.Mechanic == ContractKind.Hunt && hunted.TryGetValue(job.Id, out int id) && id == zombie.Id)
            {
                job.Progress = 1;
                contractsDirty = true;
            }
        }
    }

    /// <summary>Tells the contracts that a raid ended without the base being breached (host only).</summary>
    private void HostContractRaidHeld()
    {
        foreach (Contract job in Contracts.Active.Where(c => c.Mechanic == ContractKind.Defend && !c.Ready))
        {
            job.Progress = 1;
            contractsDirty = true;
        }
    }

    private void HostContractAction(int peer, string action, int id, string payItem, int payCount)
    {
        Contracts.Slots = ProjectGoods.JobSlots(Campaign.HasProject(BaseProjects.CourierPost));
        Contract? job = action == "accept" ? Contracts.Find(id) : Contracts.FindActive(id);
        bool done = false;
        switch (action)
        {
            case "accept" when job != null && Contracts.Offers.Contains(job) && !Contracts.Full:
                done = AcceptContract(peer, id);
                break;
            case "abandon" when job != null:
                HostReclaimParcels(job);
                Contracts.Abandon(id);
                holdTime.Remove(id);
                if (escortJob == id)
                {
                    escortJob = -1;
                }

                done = true;
                break;
            case "turnin" when job != null && (ContractRules.CarriesItems(job.Kind) ? payItem == job.Item && payCount >= job.Count : job.Ready):
                done = TurnInContract(peer, job);
                break;
            case "deliver" when job is { Mechanic: ContractKind.Deliver, Ready: false } && payItem == job.Item && payCount >= job.Count:
                job.Progress = 1;
                done = true;
                break;
            case "recover" when job is { Mechanic: ContractKind.Recover, Ready: false }:
                job.Spots[0].Done = true;
                job.Progress = 1;
                SendLoot(peer, [(ZombieGroup >= 2 ? "bandage" : "cloth", 2)]);
                done = true;
                break;
            case "salvage" when job is { Mechanic: ContractKind.Salvage, Ready: false }:
                job.Spots[0].Done = true;
                job.Progress = 1;
                SendLoot(peer, [("scrap", 3), (ZombieGroup >= 2 ? "gears" : "nails", 2)]);
                done = true;
                break;
        }

        if (!done && payCount > 0 && payCount <= 40 && ItemCatalog.Exists(payItem))
        {
            SendLoot(peer, [(payItem, payCount)]);
        }

        if (done)
        {
            BroadcastContracts();
        }
    }

    // The parcels were lent for the delivery, so what is left of them goes back when the job is given up or runs out of time, from whoever took it (host only).
    private void HostReclaimParcels(Contract job)
    {
        if (job is not { Mechanic: ContractKind.Deliver, Ready: false })
        {
            return;
        }

        // A job from a save before holders were kept can only be the lone player's.
        PlayerActor? holder = job.Holder.Length > 0 ? Players.Values.FirstOrDefault(p => p.DisplayName == job.Holder) : HasPeers ? null : Local;
        if (holder == Local)
        {
            ReturnParcels(job.Item, job.Count);
        }
        else if (holder != null)
        {
            if (remoteBags.TryGetValue(holder.PeerId, out InventoryData? bag))
            {
                remoteBags[holder.PeerId] = ContractRules.WithoutParcels(bag, job.Item, job.Count);
            }

            RpcId(holder.PeerId, nameof(RpcParcelsBack), job.Item, job.Count);
        }
        else if (job.Holder.Length > 0 && savedPlayers.TryGetValue(job.Holder, out PlayerSave? saved))
        {
            savedPlayers[job.Holder] = saved with { Inventory = ContractRules.WithoutParcels(saved.Inventory, job.Item, job.Count) };
        }
    }

    private void ReturnParcels(string item, int count)
    {
        int back = Math.Min(Local.Bag.CountOf(item), count);
        if (back > 0 && Local.Bag.Remove(item, back))
        {
            BagChanged();
            Local.HandOver(item);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcParcelsBack(string item, int count)
    {
        if (built && !IsHost)
        {
            ReturnParcels(item, count);
        }
    }

    private bool AcceptContract(int peer, int id)
    {
        Contract? job = Contracts.Accept(id);
        if (job == null)
        {
            return false;
        }

        job.Left = job.Total;
        job.Holder = GetPlayer(peer)?.DisplayName ?? string.Empty;
        if (job.Mechanic == ContractKind.Deliver)
        {
            SendLoot(peer, [(job.Item, job.Count)]);
        }
        else if (job.Mechanic == ContractKind.Escort && GetPlayer(peer) is { } leader)
        {
            StartEscort(job, leader);
        }

        BroadcastCue("ping", 0.6f);
        return true;
    }

    private bool TurnInContract(int peer, Contract job)
    {
        int before = Contracts.Level;
        Dictionary<string, int> paid = ContractPlan.PaidReward(job, before);
        Contracts.Complete(job);
        if (job.Kind is ContractKind.Scout or ContractKind.Nest or ContractKind.Strip or ContractKind.Medevac or ContractKind.Chaperone or ContractKind.Patrol or ContractKind.Bounty or ContractKind.Resupply or ContractKind.Stakeout or ContractKind.Cache)
        {
            CountLiving("newjobs");
        }

        if (job.Kind is ContractKind.Canvass or ContractKind.Cull or ContractKind.Haul or ContractKind.Vigil or ContractKind.Courier or ContractKind.Reclaim)
        {
            CountLiving("seventhjobs");
        }

        if (job.Kind >= ContractKind.RationRun)
        {
            CountLiving("ninthjobs");
        }

        SendLoot(peer, paid.Select(p => (p.Key, p.Value)).ToList());
        BroadcastCue("objective", 0.7f);
        hunted.Remove(job.Id);
        holdTime.Remove(job.Id);
        return true;
    }

    private void BroadcastContracts()
    {
        OnContractsChanged();
        if (HasPeers)
        {
            Rpc(nameof(RpcContracts), JsonSerializer.Serialize(Contracts.ToData()));
        }
    }

    private void OnContractsChanged()
    {
        Hud.RefreshContracts();
        Hud.RefreshJournal();
        Hud.SetContractTracker(TrackerText());
    }

    private Interaction? ContractInteraction(ZoneInfo zone, Vector2 position)
    {
        if (zone.IsRoom)
        {
            if (BoardX(zone) is { } x && Math.Abs(position.X - x) <= 30f && position.Y - zone.Floor.Position.Y <= 46f)
            {
                return new Interaction { Prompt = "E  Read the contract board", Primary = Hud.OpenContracts, Icon = ActionIcon.Read, Anchor = new ActionAnchor(new Vector2(x, zone.Floor.Position.Y + 4f), 56f) };
            }

            return DeliveryInteraction(zone, position);
        }

        if (zone.Kind != ZoneKind.Street)
        {
            return null;
        }

        foreach (Contract job in Contracts.Active.Where(c => c.Mechanic == ContractKind.Recover && !c.Ready))
        {
            ContractSpot spot = job.Spots[0];
            if (spot.Zone == zone.Id && Math.Abs(position.X - spot.X) <= 50f && Math.Abs(position.Y - (spot.Y + 9f)) <= 24f)
            {
                int id = job.Id;
                return new Interaction { Prompt = ContractMarkers.RecoverPrompt(job.Kind), Primary = () => BeginHold(() => SendContractAction("recover", id, string.Empty, 0), 2f, CrewTool.Hand), Icon = ActionIcon.Take, Anchor = new ActionAnchor(ContractSitePoint(zone, spot), 24f) };
            }
        }

        foreach (Contract job in Contracts.Active.Where(c => c.Mechanic == ContractKind.Salvage && !c.Ready))
        {
            ContractSpot spot = job.Spots[0];
            if (spot.Zone == zone.Id && Math.Abs(position.X - spot.X) <= 50f && Math.Abs(position.Y - (spot.Y + 9f)) <= 24f)
            {
                int id = job.Id;
                float seconds = Local.Bag.CountOf("wrench") + Local.Bag.CountOf("crowbar") + Local.Bag.CountOf("tireiron") > 0 ? 4f : 7f;
                return new Interaction { Prompt = "E  Hold to strip the wreck for parts", Primary = () => BeginHold(() => SendContractAction("salvage", id, string.Empty, 0), seconds, seconds < 5f ? CrewTool.Crowbar : CrewTool.Hand), Icon = ActionIcon.Smash, Anchor = new ActionAnchor(new Vector2(spot.X, spot.Y), 36f) };
            }
        }

        return null;
    }

    private Interaction? DeliveryInteraction(ZoneInfo zone, Vector2 position)
    {
        foreach (Contract job in Contracts.Active.Where(c => c.Mechanic == ContractKind.Deliver && !c.Ready))
        {
            if (City.Zones[zone.Id].BuildingId != job.Building || !DeliverySpot(zone).Reaches(position))
            {
                continue;
            }

            int id = job.Id;
            string item = job.Item;
            int count = job.Count;
            if (Local.Bag.CountOf(item) < count)
            {
                return Interaction.Refused($"The outpost waits for {count} {SocialVisualRules.Counted(ItemCatalog.Get(item).Name, count)}: bring the parcel you took with the job", ActionIcon.Trade, new ActionAnchor(DeliverySpot(zone).Point, ActionAnchor.PersonHeight));
            }

            return new Interaction
            {
                Prompt = "E  Hand over the parcel",
                Icon = ActionIcon.Trade,
                Anchor = new ActionAnchor(DeliverySpot(zone).Point, ActionAnchor.PersonHeight),
                Primary = () => BeginHold(
                    () =>
                    {
                        if (Local.Bag.CountOf(item) >= count)
                        {
                            Local.Bag.Remove(item, count);
                            BagChanged();
                            Local.FaceRight(DeliverySpot(zone).Point.X >= Local.Position.X);
                            Local.HandOver(item);
                            SendContractAction("deliver", id, item, count);
                        }
                    },
                    1.5f),
            };
        }

        return null;
    }

    private static EncounterSpot DeliverySpot(ZoneInfo room)
    {
        GateInfo? door = room.Gates.FirstOrDefault(g => g.Kind == GateKind.FrontDoor) ?? room.Gates.FirstOrDefault();
        Vector2 from = door == null ? new Vector2(room.Width / 2f, room.Floor.Position.Y + 30f) : room.Arrival(door);
        float toward = from.X < room.Width / 2f ? 1f : -1f;
        Vector2 point = new(Math.Clamp(from.X + (toward * 110f), 40f, room.Width - 40f), from.Y);
        return new EncounterSpot("delivery", point, 40f, 40f);
    }

    private void SyncBoardView()
    {
        float? x = BoardX(City.Zones[Local.Zone]);
        if (x == null || Local.Zone != boardZone || boardView == null || !IsInstanceValid(boardView) || Math.Abs(boardView.Position.X - x.Value) > 1f)
        {
            if (boardView != null && IsInstanceValid(boardView))
            {
                boardView.GetParent()?.RemoveChild(boardView);
                boardView.QueueFree();
            }

            boardView = null;
            boardZone = Local.Zone;
            if (x != null)
            {
                boardView = new ContractBoardView { Position = new Vector2(x.Value, City.Zones[Local.Zone].Floor.Position.Y + 3f) };
                EntityParent(Local.Zone).AddChild(boardView);
            }
        }

        boardView?.ShowPayouts(Contracts.Completed);
        boardView?.ShowRank(Contracts.Level);
        boardView?.ShowOpen(Contracts.Offers.Count);
        boardView?.ShowTally([.. Contracts.Active.Where(c => !ContractRules.CarriesItems(c.Kind) && c.Goal > 1).OrderBy(c => c.Id).Take(2).Select(c => AmountShowRules.Strokes(c.Progress, c.Goal))]);
        boardView?.ShowDeadlines([.. Contracts.Active.Where(c => ContractRules.TimeOnlyOnBoard(c)).OrderBy(c => c.Left / c.Total).Take(ContractRules.MaxActive).Select(c => AmountShowRules.CandleStage(c.Left / c.Total))], boardView.Position.X > City.Zones[Local.Zone].Width / 2f);
        boardView?.ShowWanted([.. Contracts.Active.Where(c => ContractRules.CarriesItems(c.Kind)).OrderBy(c => c.Id).Take(2).Select(c => (c.Item, c.Count))]);
    }

    private void SyncContractNodes()
    {
        ZoneInfo zone = City.Zones[Local.Zone];
        string stamp = string.Empty;
        List<(Contract Job, ContractSpot Spot)> wanted = [];
        if (zone.Kind == ZoneKind.Street)
        {
            foreach (Contract job in Contracts.Active.Where(c => c.Mechanic is ContractKind.Survey or ContractKind.Salvage or ContractKind.Recover or ContractKind.Hold))
            {
                bool finished = job.Mechanic != ContractKind.Salvage && job.Ready;
                wanted.AddRange(job.Spots.Where(s => s.Zone == zone.Id && (!s.Done || job.Mechanic == ContractKind.Salvage || finished)).Select(s => (job, s)));
            }

            stamp = $"{zone.Id}|{string.Join(",", wanted.Select(w => $"{w.Job.Id}:{w.Spot.X}:{w.Spot.Done}:{ContractMarkers.StateOf(w.Job.Ready, w.Job.Left, w.Job.Total)}:{WatchPileOf(w.Job)}"))}";
        }

        if (stamp == contractNodeStamp)
        {
            return;
        }

        contractNodeStamp = stamp;
        SetWorldBlocks("contract", zone.Id, wanted.Where(w => w.Job.Mechanic == ContractKind.Salvage).Select(w => Colliders.Of(StreetPropCatalog.Get(WreckProp(w.Job.District, w.Job.Seed)), w.Spot.Point)).ToList());
        foreach (Node2D node in contractNodes.Where(IsInstanceValid))
        {
            node.GetParent()?.RemoveChild(node);
            node.QueueFree();
        }

        contractNodes.Clear();
        foreach ((Contract job, ContractSpot spot) in wanted)
        {
            // A wreck stands exactly where its collider does.
            float shift = job.Mechanic == ContractKind.Salvage ? 0f : ContractMarkers.ClearShift(spot.Point, StandingProps(zone));
            Node2D holder = new() { Position = spot.Point + new Vector2(shift, 0f), Name = $"Contract{job.Id}" };
            ContractMarkState markState = ContractMarkers.StateOf(job.Ready, job.Left, job.Total);
            if (markState == ContractMarkState.Late)
            {
                holder.Modulate = new Color(1f, 0.62f, 0.58f);
            }

            if (markState == ContractMarkState.Done && job.Mechanic != ContractKind.Salvage)
            {
                Texture2D done = CueArt.Texture("done");
                holder.AddChild(new Sprite2D { Texture = done, Centered = false, Position = new Vector2(-(done.GetWidth() / 2), -done.GetHeight()), TextureFilter = CanvasItem.TextureFilterEnum.Nearest });
            }
            else
            {
                AddSite(holder, job);
            }

            if (job.Kind == ContractKind.Hold && WatchPileOf(job) is int pile and > 0 && markState != ContractMarkState.Done)
            {
                Texture2D bags = AmountArt.Sandbags(pile);
                holder.AddChild(new Sprite2D { Texture = bags, Name = "Sandbags", Centered = false, Position = new Vector2(34f, 2f - bags.GetHeight()), TextureFilter = CanvasItem.TextureFilterEnum.Nearest });
            }

            EntityParent(zone.Id).AddChild(holder);
            contractNodes.Add(holder);
        }
    }

    // The thing that stands at the site: a street prop for a bag, a nest and a wreck, and the job's own picture for the rest.
    private void AddSite(Node2D holder, Contract job)
    {
        ContractSiteLook look = ContractMarkers.LookOf(job.Kind);
        string? prop = look == ContractSiteLook.Wreck ? WreckProp(job.District, job.Seed) : ContractMarkers.PropFor(job.Kind);
        if (prop != null)
        {
            holder.AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(look == ContractSiteLook.Wreck ? 70 : 60), Position = new Vector2(0, -2), ZIndex = -1, Modulate = new Color(1, 1, 1, 0.8f) });
            Texture2D picture = ArtLibrary.StreetProp(prop, job.Seed);
            holder.AddChild(new Sprite2D { Texture = picture, Centered = false, Position = new Vector2(-(picture.GetWidth() / 2), -picture.GetHeight()) });
            return;
        }

        PixelCanvas canvas = ContractSiteArt.Paint(look, WatchPileOf(job));
        Texture2D texture = canvas.ToTexture();
        holder.AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(texture.GetWidth() + 8), Position = new Vector2(0, -2), ZIndex = -1, Modulate = new Color(1, 1, 1, 0.7f) });
        holder.AddChild(new Sprite2D { Texture = texture, Name = $"Site{look}", Centered = false, Position = new Vector2(-(texture.GetWidth() / 2), -texture.GetHeight()), TextureFilter = CanvasItem.TextureFilterEnum.Nearest });
        if (ContractSiteArt.LightOf(look) is { } light)
        {
            holder.AddChild(new PointLight2D { Texture = LightTextures.Radial, TextureScale = light.Radius / 64f, Color = new Color(1f, 0.74f, 0.36f), Energy = 1f, Position = new Vector2(light.At.X - (texture.GetWidth() / 2), light.At.Y - texture.GetHeight()) });
        }
    }

    // Where the picture of a site stands, which the action marker points at.
    private Vector2 ContractSitePoint(ZoneInfo zone, ContractSpot spot)
        => spot.Point + new Vector2(ContractMarkers.ClearShift(spot.Point, StandingProps(zone)), 0f);

    // The street props and the plants and barrels that stand there: anything that could be drawn over the picture of a site.
    private IReadOnlyList<(float Width, float Height, Vector2 Foot)> StandingProps(ZoneInfo zone)
    {
        List<(float Width, float Height, Vector2 Foot)> standing = [.. zone.StreetProps.Select(p => (Def: StreetPropCatalog.Get(p.Id), p.Position)).Select(p => ((float)p.Def.Width, (float)p.Def.Height, p.Position))];
        foreach (ForageSite site in SitesIn(zone.Id).Where(s => s.Kind is ForageKind.Plant or ForageKind.Barrel))
        {
            Texture2D picture = site.Kind == ForageKind.Plant ? ForageArt.Plant(site.Plant, site.Id) : ForageArt.Barrel();
            standing.Add((picture.GetWidth(), picture.GetHeight(), site.Position));
        }

        return standing;
    }

    private static int WatchPileOf(Contract job)
        => job.Mechanic == ContractKind.Hold ? AmountShowRules.WatchPile(job.Progress, job.Goal) : 0;

    private static string WreckProp(District district, int seed)
        => district switch
        {
            District.Military => seed % 2 == 0 ? "army_jeep" : "army_truck",
            District.Medical => "ambulance_wreck",
            District.Industrial or District.Waterfront => seed % 2 == 0 ? "truck" : "car_van",
            _ => seed % 2 == 0 ? "burned_car" : "car_wreck",
        };

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcContractAction(string action, int id, string payItem, int payCount)
    {
        if (IsHost && built)
        {
            HostContractAction(Multiplayer.GetRemoteSenderId(), action, id, payItem, payCount);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcContracts(string json)
    {
        ContractData? data = JsonSerializer.Deserialize<ContractData>(json);
        if (data != null && built)
        {
            Contracts.Load(data);
            OnContractsChanged();
        }
    }
}
