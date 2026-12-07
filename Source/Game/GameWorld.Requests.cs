namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly Color requestColor = new(0.9f, 0.85f, 0.6f);

    private float requestCheck;

    /// <summary>Gets the open requests of the survivors and their loyalty, shared by every player.</summary>
    public RequestState Requests { get; } = new();

    /// <summary>Returns the world facts the goals of the requests are read from.</summary>
    public RequestFacts RequestFactsNow()
        => new()
        {
            Stash = id => Manor.Stash.GetValueOrDefault(id),
            Cleared = building => clearedBuildings.Contains(building),
            Inside = building => Players.Values.Any(p => !p.Dead && City.Zones[p.Zone].IsRoom && City.Zones[p.Zone].BuildingId == building),
        };

    /// <summary>Returns the line of the People panel on how loyal the survivors have become, or null when none has finished a request.</summary>
    public string? LoyaltyText()
    {
        List<string> loyal = Survivors.Members.Where(m => Requests.Loyalty(m.Id) > 0).Select(m => $"{m.Name} {Requests.Loyalty(m.Id)}{(Requests.Bonus(m.Id) > 0f ? " (+25% work)" : string.Empty)}").ToList();
        return loyal.Count == 0 ? null : $"Requests finished: {string.Join(", ", loyal)}";
    }

    private void InitRequests()
        => Survivors.LoyaltyBonus = member => Requests.Bonus(member.Id);

    private void UpdateRequests(float dt)
    {
        Requests.Tick(dt);
        if (!IsHost)
        {
            return;
        }

        if (Survivors.Count > 0 && !Requests.Full)
        {
            Requests.Next -= dt;
        }

        requestCheck -= dt;
        if (requestCheck <= 0f)
        {
            requestCheck = 2f;
            HostRequestCheck();
        }
    }

    private void HostRequestCheck()
    {
        bool changed = false;
        RequestFacts facts = RequestFactsNow();
        foreach (SurvivorRequest request in Requests.Active.ToList())
        {
            if (Survivors.Find(request.Member) == null)
            {
                Requests.Drop(request);
                changed = true;
            }
            else if (request.Kind == RequestKind.Scout && !request.Met && facts.Inside(request.Building))
            {
                request.Met = true;
                changed = true;
            }

            if (!Requests.Active.Contains(request))
            {
                continue;
            }

            if (RequestRules.IsMet(request, facts))
            {
                HostCompleteRequest(request);
                changed = true;
            }
            else if (request.Left <= 0f)
            {
                Requests.Fail(request);
                BroadcastNotice($"{request.Name} is upset that nobody came through in time.");
                changed = true;
            }
        }

        if (Requests.Next <= 0f && !Requests.Full && Survivors.Count > 0)
        {
            changed |= HostCreateRequest();
        }

        if (changed)
        {
            BroadcastRequests();
        }
    }

    private bool HostCreateRequest()
    {
        SeededRandom random = SeededRandom.From(Seed, 9100, (int)playTime, Requests.NextId);
        Requests.Next = RequestPlan.NextDelay(random);
        List<SurvivorMember> askers = Survivors.Members.Where(m => Requests.Active.All(r => r.Member != m.Id)).ToList();
        if (askers.Count == 0)
        {
            return false;
        }

        SurvivorMember member = random.Pick(askers);
        SurvivorRequest request = RequestPlan.Create(random, Requests.TakeId(), member.Id, member.Name, RequestContextNow(random));
        Requests.Add(request);
        BroadcastBanner($"{member.Name} asks for help", requestColor, 3f);
        BroadcastCue("ping");
        BroadcastNotice($"{member.Name}: {RequestRules.Text(request, PlaceName(request.Building))} It is in your journal.");
        return true;
    }

    private RequestContext RequestContextNow(SeededRandom random)
    {
        HashSet<int> busy = Requests.Active.Select(r => r.Building).Where(b => b >= 0).ToHashSet();
        List<BuildingInfo> open = City.Buildings.Where(b => !b.IsManor && b.Id != Campaign.Base && !busy.Contains(b.Id) && b.Rooms.Count > 0 && City.Zones[b.Rooms[0]].IsRoom).ToList();
        List<BuildingInfo> hide = [.. open];
        random.Shuffle(hide);
        List<RecoverSpot> spots = [];
        foreach (BuildingInfo building in hide.Take(10))
        {
            foreach (int room in building.Rooms)
            {
                spots.AddRange(City.Zones[room].Containers.Where(c => !searchedSet.Contains(ContainerKey(room, c.Id))).Select(c => new RecoverSpot(building.Id, room, c.Id)));
            }
        }

        return new RequestContext
        {
            Group = Campaign.RevealedGroups(),
            Clear = open.Where(b => b.Infestation != Infestation.Empty && !clearedBuildings.Contains(b.Id)).Select(b => b.Id).ToList(),
            Scout = open.Select(b => b.Id).ToList(),
            Recover = spots,
            CanDefend = Campaign.Base >= 0 && Campaign.Threat() > 0,
        };
    }

    private void HostCompleteRequest(SurvivorRequest request)
    {
        if (RequestRules.Delivery(request) is { } delivery)
        {
            Manor.Take(delivery.Item, delivery.Count);
        }

        foreach (KeyValuePair<string, int> pay in request.Reward)
        {
            Manor.Deposit(pay.Key, pay.Value);
        }

        BroadcastManor();
        int done = Requests.Complete(request);
        BroadcastBanner($"{request.Name}'s request is done", requestColor, 3f);
        BroadcastCue("objective", 0.7f);
        BroadcastNotice($"Reward in the base storage: {RequestRules.RewardText(request)}.{(done == RequestRules.LoyalAfter + 1 ? $" {request.Name} works harder for you now." : string.Empty)}");
    }

    /// <summary>Tells the requests that a raid ended without the base being breached (host only).</summary>
    private void HostRaidHeld()
    {
        HostContractRaidHeld();
        bool any = false;
        foreach (SurvivorRequest request in Requests.Active.Where(r => r.Kind == RequestKind.Defend && !r.Met))
        {
            request.Met = true;
            any = true;
        }

        if (any)
        {
            BroadcastRequests();
            requestCheck = 0f;
        }
    }

    private void BroadcastRequests()
    {
        OnRequestsChanged();
        if (HasPeers)
        {
            Rpc(nameof(RpcRequests), JsonSerializer.Serialize(Requests.ToData()));
        }
    }

    private void OnRequestsChanged()
    {
        Hud.RefreshJournal();
        Hud.RefreshPeople();
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcRequests(string json)
    {
        RequestData? data = JsonSerializer.Deserialize<RequestData>(json);
        if (data != null && built)
        {
            Requests.Load(data);
            OnRequestsChanged();
        }
    }
}
