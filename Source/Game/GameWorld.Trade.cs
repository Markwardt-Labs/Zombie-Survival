namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private TradeVisit? trader;

    private TraderActor? traderActor;

    private TradeVisit? lastTrader;

    private float traderTimer = -1f;

    private int traderVisits;

    private int traderStampDay;

    /// <summary>Gets the trader who is in a street now, or null. The host owns it and sends it to every machine.</summary>
    public TradeVisit? Trader => trader;

    /// <summary>Returns the reason the trader refuses to trade because of zombies near the stall, or null.</summary>
    public string? TradeZombieBlocker()
        => trader == null ? null : TradeRules.ZombieBlocker(trader.Position, Zombies.Values.Where(z => z.Targetable && z.Zone == trader.Zone).Select(z => z.Position));

    /// <summary>Returns why the local player cannot buy an offer now, or null when they can.</summary>
    public string? TradeBlocker(TradeOffer offer)
    {
        if (trader == null || Local.Dead)
        {
            return "The trader is gone";
        }

        if (Local.Zone != trader.Zone || Local.Position.DistanceTo(trader.Position) > 150f)
        {
            return "Too far away";
        }

        return TradeRules.Blocker(offer, Local.Bag, TradeZombieBlocker());
    }

    /// <summary>Buys an offer of the trader: the payment leaves the local bag first, then the host checks it and hands over the goods or gives the payment back.</summary>
    public void BuyOffer(int index)
    {
        if (trader == null || index < 0 || index >= trader.Offers.Count)
        {
            return;
        }

        TradeOffer offer = trader.Offers[index];
        string? blocker = TradeBlocker(offer);
        if (blocker != null)
        {
            return;
        }

        foreach (TradeStack stack in offer.Ask)
        {
            Local.Bag.Remove(stack.Item, stack.Count);
        }

        BagChanged();
        Barter.Add(new BarterEntry(DayNumber, trader.Name, offer.Give.Item, offer.Give.Count, offer.Ask.ToList()));
        PlaySound("coins", Local.Position, Local.Zone, 0.7f);
        Local.FaceRight((traderActor?.FigureSpot ?? trader.Position).X >= Local.Position.X);
        if (offer.Ask.Count > 0)
        {
            Local.HandOver(offer.Ask[0].Item);
        }

        Local.HandOver(offer.Give.Item, true);
        if (IsHost)
        {
            HostBuy(Local.PeerId, trader.Id, index);
        }
        else
        {
            RpcId(1, nameof(RpcTradeBuy), trader.Id, index);
        }
    }

    /// <summary>Starts a trader at a place of a street at once, for automated runs.</summary>
    public void DebugTrader(int zone, float x)
    {
        trader = null;
        HostStartVisit(zone, x);
    }

    private Interaction? TraderInteraction(ZoneInfo zone, Vector2 position)
    {
        // The trader is where their figure is: away from the stall while they fight or run.
        Vector2 spot = trader == null ? Vector2.Zero : traderActor != null && traderActor.Visit.Id == trader.Id ? traderActor.FigureSpot : trader.Position;
        if (trader == null || trader.Zone != zone.Id || !TradeRules.InReach(position, spot) || NpcDead(NpcKeys.Of(NpcKind.Trader, trader.Id)))
        {
            return null;
        }

        string? zombies = TradeZombieBlocker();
        if (zombies != null)
        {
            return Interaction.Refused(zombies, ActionIcon.Trade, new ActionAnchor(spot, 46f));
        }

        TradeVisit visit = trader;
        return new Interaction { Prompt = $"E  Talk to {trader.Name}", Primary = () => StartTalk(SpeakerOf(visit), spot, traderActor), Icon = ActionIcon.Trade, Anchor = new ActionAnchor(spot, 46f) };
    }

    // Runs the trader, the campfires and the supply caches of the safehouses every frame: the host owns their clocks, every machine draws them.
    private void UpdateTradeSystems(float dt)
    {
        if (IsHost)
        {
            HostTraderTick(dt);
            HostCampfireTick(dt);
            HostCacheTick(dt);
        }

        ShowTrader();
        UpdateCampfires(dt);
    }

    // The things the local player can do beside a trader, a safe bed or a campfire, or null.
    private Interaction? TradeSystemsInteraction(ZoneInfo zone, Vector2 position)
        => sitting ? CampfireInteraction(zone, position) : TraderInteraction(zone, position) ?? SafehouseInteraction(zone, position) ?? CampfireInteraction(zone, position);

    private void ShowTrader()
    {
        int wanted = trader != null && trader.Zone == Local.Zone ? trader.Id : -1;
        if (traderActor != null && traderActor.Visit.Id != wanted)
        {
            // A visit that ended in front of the player: the trader walks off from a bare stall.
            if (traderActor.Visit.Zone == Local.Zone && !traderActor.Dead)
            {
                Depart(traderActor.Visit.Zone, traderActor.Visit.Look, traderActor.FigureSpot, traderActor.BareStall(traderActor.FigureSpot));
            }

            traderActor.GetParent()?.RemoveChild(traderActor);
            traderActor.QueueFree();
            traderActor = null;
        }

        if (traderActor == null && trader != null && wanted >= 0)
        {
            traderActor = new TraderActor(this, trader);
            EntityParent(trader.Zone).AddChild(traderActor);
        }
    }

    private void HostTraderTick(float dt)
    {
        if (trader == null)
        {
            if (traderTimer < 0f)
            {
                traderTimer = TradeRules.NextWait(SeededRandom.From(Seed, 723, traderVisits));
            }

            traderTimer -= dt;
            if (traderTimer <= 0f)
            {
                HostStartVisit(-1, 0f);
            }

            return;
        }

        trader.Left -= dt;
        if (trader.Left <= 0f)
        {
            HostEndVisit();
        }
        else if (!trader.Closing && trader.Left <= TradeRules.ClosingSeconds)
        {
            trader.Closing = true;
            BroadcastTrader();
        }
        else if (traderStampDay != DayNumber)
        {
            // Shortages ease overnight, so the other machines need the stall again.
            BroadcastTrader();
        }
    }

    // Starts a visit in the street of a random player standing in one, or in the given zone at the given x. Without a street occupied the host looks again soon.
    private void HostStartVisit(int forcedZone, float forcedX, bool caravan = false)
    {
        ZoneInfo? zone = null;
        float playerX = forcedX;
        int visit = traderVisits + 1;
        SeededRandom random = SeededRandom.From(Seed, 724, visit);
        if (forcedZone >= 0)
        {
            zone = City.Zones[forcedZone];
        }
        else
        {
            List<PlayerActor> inStreets = Players.Values.Where(p => !p.Dead && City.Zones[p.Zone].Kind == ZoneKind.Street).OrderBy(p => p.PeerId).ToList();
            if (inStreets.Count == 0)
            {
                traderTimer = TradeRules.RetrySeconds;
                return;
            }

            PlayerActor near = random.Pick(inStreets);
            zone = City.Zones[near.Zone];
            playerX = near.Position.X;
        }

        traderVisits = visit;
        List<(float Center, float Half)> avoid = zone.Gates.Where(g => g.Side is GateSide.North or GateSide.South).Select(g => (g.Position, 90f)).ToList();
        if (zone.Id == City.Manor.StreetZone)
        {
            avoid.Add(((City.Manor.SpanX0 + City.Manor.SpanX1) / 2f, ((City.Manor.SpanX1 - City.Manor.SpanX0) / 2f) + 140f));
        }

        float x = forcedZone >= 0 && !caravan ? forcedX : TradeRules.PickSpot(random, playerX, zone.Width, avoid);
        Vector2 stall = new(x, CityMap.LaneY - 2f);
        if (forcedZone < 0 || caravan)
        {
            // The cart is wide, so it is moved along to where no wreck or heap stands in or before it.
            stall = StandingRoom.Stall(zone, stall, TraderArt.StallWidth / 2f, TraderArt.CounterWidth / 2f, at => at >= 260f && at <= zone.Width - 260f && avoid.All(a => Math.Abs(a.Center - at) > a.Half)
                && strangers.All(s => s.Spot.Zone != zone.Id || Math.Abs(s.Spot.Position.X - at) > (TraderArt.StallWidth / 2f) + 10f));
        }
        SurvivorLook look = TradeRules.LookOf(Seed, visit);
        trader = new TradeVisit
        {
            Id = visit,
            Zone = zone.Id,
            X = stall.X,
            Y = stall.Y,
            District = zone.District,
            Name = TradeRules.NameOf(Seed, visit, look.Female),
            LookCode = (look with { Accessory = 0 }).Encode(),
            Left = WorldEventPlan.TraderStay(caravan) * ProjectGoods.StayFactor(Campaign.HasProject(BaseProjects.MarketStall)),
            Offers = PricedOffers(visit, zone.District),
        };
        BroadcastTrader();
    }

    private void HostEndVisit()
    {
        lastTrader = trader;
        trader = null;
        traderTimer = TradeRules.NextWait(SeededRandom.From(Seed, 723, traderVisits));
        BroadcastTrader();
    }

    // The stall of every machine shows the same shortage or glut: the host stamps it on the visit before sending it.
    private string TraderJson()
    {
        if (trader == null)
        {
            return string.Empty;
        }

        trader.Pressure = SocialVisualRules.PressureOf(DayNumber, trader.Offers, market);
        return trader.ToJson();
    }

    private void BroadcastTrader()
    {
        traderStampDay = DayNumber;
        OnTraderChanged();
        if (HasPeers)
        {
            Rpc(nameof(RpcTrader), TraderJson());
        }
    }

    private void OnTraderChanged()
    {
        Hud.RefreshTrade();
    }

    // Checks a purchase for the buyer, who has already paid out of their bag: sells it, or gives the payment back with the reason. A deal made as the trader left is still refunded from the visit that just ended.
    private void HostBuy(int peer, int visit, int index)
    {
        TradeVisit? source = trader?.Id == visit ? trader : lastTrader?.Id == visit ? lastTrader : null;
        TradeOffer? offer = source != null && index >= 0 && index < source.Offers.Count ? source.Offers[index] : null;
        string? refusal = null;
        if (offer == null || source != trader)
        {
            refusal = "The trader is gone";
        }
        else if (!Players.TryGetValue(peer, out PlayerActor? player) || player.Dead || player.Zone != source!.Zone || player.Position.DistanceTo(source.Position) > 200f)
        {
            refusal = "Too far away";
        }
        else if (offer.Stock <= 0)
        {
            refusal = "Sold out";
        }
        else
        {
            refusal = TradeZombieBlocker();
        }

        if (refusal == null && offer != null)
        {
            offer.Stock--;
            source!.LastOffer = index;
            source.Deals++;
            NoteDeal(offer);
            SendGrant(peer, offer.Give.Item, offer.Give.Count);
            BroadcastTrader();
            return;
        }

        foreach (TradeStack stack in offer?.Ask ?? [])
        {
            SendGrant(peer, stack.Item, stack.Count);
        }
    }

    // Sends a joining client the trader and the campfires, right behind the welcome message.
    private void SendTradeState(int peer)
    {
        RpcId(peer, nameof(RpcTrader), TraderJson());
        RpcId(peer, nameof(RpcCampfires), Campfire.ToJson(campfires));
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcTradeBuy(int visit, int index)
    {
        if (IsHost && built)
        {
            HostBuy(Multiplayer.GetRemoteSenderId(), visit, index);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcTrader(string json)
    {
        if (built && !IsHost)
        {
            trader = TradeVisit.FromJson(json);
            OnTraderChanged();
        }
    }
}
