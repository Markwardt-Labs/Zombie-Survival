namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, CartNode> cartNodes = [];

    private readonly Dictionary<int, PileNode> pileNodes = [];

    // Where each held cart is drawn, so it swings round to the other side instead of jumping there.
    private readonly Dictionary<int, float> cartSwing = [];

    private readonly Dictionary<int, (Vector2 At, float Rolled)> cartRumble = [];

    private readonly Dictionary<int, Vector2> cartHeard = [];

    private float haulClock;

    private float haulLureClock;

    private bool haulFound;

    /// <summary>Gets the handcarts and salvage piles of the city.</summary>
    public HaulState Haul { get; } = new();

    /// <summary>Returns the factor a held handcart puts on a player's walk, or one.</summary>
    public float PushSpeed(PlayerActor player)
        => Haul.HeldBy(player.PeerId) is { } cart ? HaulRules.Speed(cart.Loads.Count, PushHelped(player)) : 1f;

    /// <summary>Returns whether a player holds the handles of a cart.</summary>
    public bool Pushing(PlayerActor player)
        => Haul.HeldBy(player.PeerId) != null;

    private bool PushHelped(PlayerActor pusher)
        => Players.Values.Any(p => p != pusher && !p.Dead && !p.IsHiding && p.Zone == pusher.Zone && p.Position.DistanceTo(pusher.Position) <= HaulRules.HelpRange)
            || partyActors.Values.Any(m => !m.Down && m.Zone == pusher.Zone && m.Position.DistanceTo(pusher.Position) <= HaulRules.HelpRange);

    private static Vector2 CartPlace(Vector2 pusher, bool facingRight)
        => pusher + new Vector2((facingRight ? 1f : -1f) * HaulRules.CartAhead, 0.5f);

    /// <summary>Returns whether the cart a player holds can follow a step: it may not be run into a wall or a prop it was not already against.</summary>
    public bool CartCanFollow(PlayerActor player, Vector2 from, Vector2 to)
    {
        if (!Pushing(player))
        {
            return true;
        }

        ZoneInfo zone = City.Zones[player.Zone];
        bool Free(Vector2 at)
        {
            Vector2 cart = CartPlace(at, player.FacingRight);
            cart.X = Math.Clamp(cart.X, zone.Floor.Position.X, zone.Floor.End.X - 1f);
            return zone.CanStand(cart);
        }

        return Free(to) || !Free(from);
    }

    // The host sets the carts and piles out once for a game, clear of what encounters and foraging hold.
    private void HostPlanHaul()
    {
        if (Haul.Planned)
        {
            return;
        }

        bool Free(ZoneInfo zone, Vector2 point, float half)
            => SitesIn(zone.Id).All(s => Math.Abs(s.Position.X - point.X) >= s.HalfWidth + half || Math.Abs(s.Position.Y - point.Y) >= 24f)
                && StreetEncounters.InZone(zone.Id).All(e => Math.Abs(e.Anchor.X - point.X) >= half + 50f && e.Points.Values.All(p => Math.Abs(p.X - point.X) >= half + 24f));

        (List<(int Zone, Vector2 Position)> carts, List<(int Zone, Vector2 Position, SalvageKind Kind)> piles) = HaulPlanner.Plan(City, Free);
        Haul.SetOut(carts, piles);
    }

    private bool DeliveryAt(int zone, Vector2 position)
    {
        if (zone == City.Manor.YardZone)
        {
            return Manor.Reached;
        }

        IEnumerable<int> homes = Campaign.Base >= 0 ? Campaign.Outposts.Prepend(Campaign.Base) : Campaign.Outposts;
        foreach (int building in homes)
        {
            // Stations and junctions are outposts too, with numbers of their own and no front door.
            if (building < 0 || building >= City.Buildings.Count || City.Buildings[building].IsManor)
            {
                continue;
            }

            GateInfo front = City.Gates[City.Buildings[building].FrontGate];
            if (front.ZoneId == zone && Math.Abs(front.Position - position.X) <= HaulRules.DoorRange)
            {
                return true;
            }
        }

        return false;
    }

    private Cart? CartInReach(int zone, Vector2 position)
        => Haul.Carts.Where(c => c.Pusher == 0 && c.Zone == zone && c.Reaches(position)).MinBy(c => c.Position.DistanceSquaredTo(position));

    private Cart? CartByPile(SalvagePile pile)
        => Haul.Carts.Where(c => c.Pusher == 0 && c.Zone == pile.Zone && c.Position.DistanceTo(pile.Position) <= HaulRules.LoadRange)
            .OrderByDescending(c => c.Room).ThenBy(c => c.Position.DistanceSquaredTo(pile.Position)).FirstOrDefault();

    private Interaction? CartInteraction(ZoneInfo zone, Vector2 position)
    {
        if (CartInReach(zone.Id, position) is not { } cart)
        {
            return null;
        }

        int id = cart.Id;
        ActionAnchor anchor = new(cart.Position, 30f);
        Action grab = () => GrabCart(id);
        if (cart.Loads.Count == 0)
        {
            return new Interaction { Prompt = "E  Take the handles", Primary = grab, Icon = ActionIcon.Brace, Anchor = anchor };
        }

        if (DeliveryAt(zone.Id, position))
        {
            return new Interaction { Prompt = "E  Carry the loads in to the stores", Primary = () => UnloadCart(id), Icon = ActionIcon.Take, Anchor = anchor, SecondaryPrompt = "R  Take the handles", Secondary = grab, SecondaryIcon = ActionIcon.Brace };
        }

        return new Interaction { Prompt = "E  Take the handles", Primary = grab, Icon = ActionIcon.Brace, Anchor = anchor, SecondaryPrompt = $"R  Prise open the {HaulRules.Name(cart.Loads[^1])} here and take half", Secondary = () => PriseLoad(id), SecondaryIcon = ActionIcon.Smash };
    }

    private Interaction? PileInteraction(ZoneInfo zone, Vector2 position)
    {
        SalvagePile? pile = Haul.Piles.FirstOrDefault(p => p.Zone == zone.Id && p.Present && p.Reaches(position));
        if (pile == null)
        {
            return null;
        }

        ActionAnchor anchor = new(pile.Position, 30f);
        string name = HaulRules.Name(pile.Kind);
        Cart? cart = CartByPile(pile);
        if (cart is not { Room: true })
        {
            string why = cart == null ? $"Too heavy for any bag: bring a handcart for the {name}" : "The cart is full: wheel it home";
            return new Interaction { Prompt = why, Primary = static () => { }, Icon = ActionIcon.Take, Anchor = anchor, IsRefused = true };
        }

        int cartId = cart.Id;
        int pileId = pile.Id;
        return new Interaction { Prompt = $"E  Heave the {name} onto the cart", Primary = () => HeaveLoad(cartId, pileId), Icon = ActionIcon.Take, Anchor = anchor };
    }

    // What E and R do with both hands on a cart; a door or alley underfoot still answers.
    private Interaction PushInteraction(ZoneInfo zone, Vector2 position, Cart cart, Interaction? found)
    {
        int id = cart.Id;
        // Held over the top of a full bed, so the marker does not hide the load.
        ActionAnchor anchor = new(CartPlace(position, Local.FacingRight), 46f);
        if (cart.Loads.Count > 0 && DeliveryAt(zone.Id, position))
        {
            return new Interaction { Prompt = "E  Carry the loads in to the stores", Primary = () => UnloadCart(id), Icon = ActionIcon.Take, Anchor = anchor, SecondaryPrompt = "R  Let go of the cart", Secondary = ReleaseCart, SecondaryIcon = ActionIcon.Use };
        }

        Vector2 at = CartPlace(position, Local.FacingRight);
        SalvagePile? pile = Haul.Piles.Where(p => p.Zone == zone.Id && p.Present && (p.Reaches(position) || p.Position.DistanceTo(at) <= HaulRules.LoadRange * 0.7f)).MinBy(p => p.Position.DistanceSquaredTo(at));
        if (pile != null && cart.Room && at.DistanceTo(pile.Position) <= HaulRules.LoadRange)
        {
            int pileId = pile.Id;
            return new Interaction { Prompt = $"E  Heave the {HaulRules.Name(pile.Kind)} onto the cart", Primary = () => HeaveLoad(id, pileId), Icon = ActionIcon.Take, Anchor = new(pile.Position, 30f), SecondaryPrompt = "R  Let go of the cart", Secondary = ReleaseCart, SecondaryIcon = ActionIcon.Use };
        }

        if (found != null && zone.Gates.Any(g => zone.NearGate(g, position)))
        {
            return found;
        }

        return new Interaction { Prompt = "E  Let go of the cart", Primary = ReleaseCart, Icon = ActionIcon.Use, Anchor = anchor };
    }

    private void GrabCart(int id)
    {
        if (Local.Busy || searching || Local.IsHiding || Local.Dead || !Haul.Grab(id, Local.PeerId))
        {
            return;
        }

        Local.SetSitting(false);
        PlayOwn("cartroll", 0.6f);
        SendHaul("grab", id, 0, Local.Position, Local.Zone);
    }

    /// <summary>Sets down the cart the local player holds, where it is.</summary>
    public void ReleaseCart()
    {
        if (Haul.HeldBy(Local.PeerId) is not { } cart)
        {
            return;
        }

        ZoneInfo zone = City.Zones[Local.Zone];
        Vector2 spot = CartPlace(Local.Position, Local.FacingRight);
        spot.X = Math.Clamp(spot.X, zone.Floor.Position.X + 20f, zone.Floor.End.X - 20f);
        if (!zone.CanStand(spot))
        {
            spot = Local.Position;
        }

        int id = cart.Id;
        Haul.Release(Local.PeerId, Local.Zone, spot, Local.FacingRight);
        PlayOwn("thud", 0.35f);
        SendHaul("release", id, Local.FacingRight ? 1 : 0, spot, Local.Zone);
    }

    private void HeaveLoad(int cartId, int pileId)
    {
        if (Local.Busy || searching || Haul.Pile(pileId) is not { Present: true } pile)
        {
            return;
        }

        ReleaseCart();
        // A second pair of hands makes short work of it.
        float seconds = HaulRules.HeaveSeconds / (PushHelped(Local) ? 1.6f : 1f);
        Local.FaceRight(pile.Position.X >= Local.Position.X);
        BeginHold(() => SendHaul("heave", cartId, pileId, Local.Position, Local.Zone), seconds, CrewTool.None, "cartload");
    }

    private void UnloadCart(int id)
    {
        if (Local.Busy || searching || Haul.Cart(id) is not { Loads.Count: > 0 })
        {
            return;
        }

        ReleaseCart();
        BeginHold(
            () =>
            {
                GrantXp(SkillKind.Scavenging, 10);
                SendHaul("unload", id, 0, Local.Position, Local.Zone);
                LocalSay("That will see us through a while.");
            },
            HaulRules.UnloadSeconds,
            CrewTool.None,
            "cartload");
    }

    private void PriseLoad(int id)
    {
        if (!Local.Busy && !searching)
        {
            BeginHold(() => SendHaul("prise", id, 0, Local.Position, Local.Zone), HaulRules.PriseSeconds, CrewTool.Crowbar);
        }
    }

    private void SendHaul(string action, int id, int other, Vector2 point, int zone)
    {
        if (IsHost)
        {
            HostHaulAct(Local.PeerId, action, id, other, point, zone);
        }
        else
        {
            RpcId(1, nameof(RpcHaulAct), action, id, other, point, zone);
        }
    }

    // The host's own grab and release have already happened on its state, which these only confirm and tell on.
    private void HostHaulAct(int peer, string action, int id, int other, Vector2 point, int zone)
    {
        PlayerActor? player = GetPlayer(peer);
        if (player == null || zone < 0 || zone >= City.Zones.Count || !HaulRules.CanStandIn(City.Zones[zone].Kind))
        {
            return;
        }

        Cart? cart = Haul.Cart(id);
        bool free = cart is { Pusher: 0 } && cart.Zone == player.Zone && cart.Position.DistanceTo(player.Position) < HaulRules.LoadRange + 60f;
        switch (action)
        {
            case "grab" when !player.Dead && cart != null && (cart.Pusher == peer || (free && Haul.Grab(id, peer))):
                break;
            case "release" when cart != null && (cart.Pusher == peer || (peer == Local.PeerId && cart.Pusher == 0)):
                if (cart.Pusher == peer)
                {
                    Haul.Release(peer, zone, point, other != 0);
                }

                break;
            case "heave" when !player.Dead && free && Haul.Pile(other) is { } pile && pile.Position.DistanceTo(player.Position) < HaulRules.LoadRange + 30f:
                if (!Haul.Heave(id, other, PlayedSeconds))
                {
                    break;
                }

                BroadcastSound("cartload", pile.Zone, pile.Position);
                break;
            case "unload" when !player.Dead && free && DeliveryAt(player.Zone, player.Position):
                foreach (SalvageKind kind in Haul.Unload(id))
                {
                    foreach ((string item, int count) in HaulRules.Yield(kind))
                    {
                        Manor.Deposit(item, count);
                    }

                    CountLiving("hauls");
                }

                BroadcastManor();
                BroadcastSound("cartload", player.Zone, player.Position);
                break;
            case "prise" when !player.Dead && free && Haul.TakeTop(id) is { } load:
                SendLoot(peer, HaulRules.Prised(load));
                BroadcastSound("crash", cart!.Zone, cart.Position);
                break;
        }

        // A refused ask is answered too, so the asker's picture is put right.
        BroadcastHaul();
    }

    private void BroadcastHaul()
    {
        if (HasPeers)
        {
            Rpc(nameof(RpcHaulState), JsonSerializer.Serialize(Haul.ToData()));
        }
    }

    // A player who leaves lets their cart go where they stood.
    private void HostDropCart(PlayerActor player)
    {
        if (Haul.Release(player.PeerId, player.Zone, player.Position, player.FacingRight))
        {
            BroadcastHaul();
        }
    }

    private void HostHaulTick(float dt)
    {
        foreach (Cart cart in Haul.Carts)
        {
            if (cart.Pusher != 0 && Players.TryGetValue(cart.Pusher, out PlayerActor? pusher) && HaulRules.CanStandIn(City.Zones[pusher.Zone].Kind))
            {
                // A held cart is where its holder takes it, so a save or a late joiner finds it there.
                cart.Zone = pusher.Zone;
                cart.Position = CartPlace(pusher.Position, pusher.FacingRight);
                cart.FacingRight = pusher.FacingRight;
            }
        }

        haulLureClock += dt;
        if (haulLureClock >= 2.5f)
        {
            haulLureClock = 0f;
            foreach (Cart cart in Haul.Carts.Where(c => c.Pusher != 0))
            {
                if (cartHeard.TryGetValue(cart.Id, out Vector2 last) && last.DistanceTo(cart.Position) > 12f)
                {
                    LureZombies(cart.Zone, cart.Position, HaulRules.LureRadius(cart.Loads.Count), cart.Position, 6f);
                }

                cartHeard[cart.Id] = cart.Position;
            }
        }

        haulClock += dt;
        if (haulClock < 5f)
        {
            return;
        }

        haulClock = 0f;
        if (Haul.Refill(PlayedSeconds, pile => HaulRules.Roll(City.Zones[pile.Zone].District, SeededRandom.From(Seed, 9901, pile.Id, pile.Taken))))
        {
            BroadcastHaul();
        }
    }

    // The local hands come off the handles for anything else, and the carts and piles of the local zone are drawn.
    private void UpdateHaul(float dt)
    {
        if (Haul.HeldBy(Local.PeerId) != null && (Local.Dead || Local.IsHiding || Local.Busy || searching || Local.Sitting || Local.Staggered || Local.Throwing || Local.WorkTool != CrewTool.None || !HaulRules.CanStandIn(City.Zones[Local.Zone].Kind)))
        {
            ReleaseCart();
        }

        UpdatePileNodes();
        UpdateCartNodes(dt);
        if (!haulFound && (Haul.Carts.Any(c => c.Zone == Local.Zone && c.Position.DistanceTo(Local.Position) < 130f) || Haul.Piles.Any(p => p.Zone == Local.Zone && p.Position.DistanceTo(Local.Position) < 130f)))
        {
            haulFound = true;
            Discover(DiscoveryFlag.Haul);
        }
    }

    private void UpdatePileNodes()
    {
        foreach (int id in pileNodes.Keys.ToList())
        {
            if (Haul.Pile(id) is not { } pile || pile.Zone != Local.Zone || !GodotObject.IsInstanceValid(pileNodes[id]))
            {
                pileNodes.Remove(id, out PileNode? gone);
                if (GodotObject.IsInstanceValid(gone))
                {
                    gone!.QueueFree();
                }
            }
        }

        foreach (SalvagePile pile in Haul.Piles.Where(p => p.Zone == Local.Zone))
        {
            if (!pileNodes.TryGetValue(pile.Id, out PileNode? node))
            {
                node = new PileNode(pile);
                pileNodes[pile.Id] = node;
                EntityParent(pile.Zone).AddChild(node);
            }

            node.Refresh(pile);
        }
    }

    private void UpdateCartNodes(float dt)
    {
        HashSet<int> shown = [];
        foreach (Cart cart in Haul.Carts)
        {
            PlayerActor? pusher = cart.Pusher != 0 && Players.TryGetValue(cart.Pusher, out PlayerActor? holder) ? holder : null;
            if ((pusher?.Zone ?? cart.Zone) != Local.Zone)
            {
                cartRumble.Remove(cart.Id);
                continue;
            }

            Vector2 position = cart.Position;
            bool right = cart.FacingRight;
            if (pusher != null)
            {
                float side = (pusher.FacingRight ? 1f : -1f) * HaulRules.CartAhead;
                float offset = Mathf.MoveToward(cartSwing.GetValueOrDefault(cart.Id, side), side, 420f * dt);
                cartSwing[cart.Id] = offset;
                position = pusher.Position + new Vector2(offset, 0.5f);
                right = offset >= 0f;
                Rumble(cart.Id, position, dt);
            }
            else
            {
                cartSwing.Remove(cart.Id);
                cartRumble.Remove(cart.Id);
            }

            if (!cartNodes.TryGetValue(cart.Id, out CartNode? node) || !GodotObject.IsInstanceValid(node))
            {
                node = new CartNode(cart.Id) { Position = position };
                cartNodes[cart.Id] = node;
                EntityParent(Local.Zone).AddChild(node);
            }
            else if (node.GetParent() != EntityParent(Local.Zone))
            {
                node.GetParent()?.RemoveChild(node);
                EntityParent(Local.Zone).AddChild(node);
            }

            node.Show(cart.Loads, position, right, pusher != null);
            shown.Add(cart.Id);
        }

        foreach (int id in cartNodes.Keys.Where(id => !shown.Contains(id)).ToList())
        {
            cartNodes.Remove(id, out CartNode? gone);
            if (GodotObject.IsInstanceValid(gone))
            {
                gone!.QueueFree();
            }
        }
    }

    // A rolling cart rattles and groans, on every machine that sees it move.
    private void Rumble(int id, Vector2 position, float dt)
    {
        (Vector2 at, float rolled) = cartRumble.GetValueOrDefault(id, (position, 0f));
        rolled = at.DistanceTo(position) > 0.2f ? rolled + dt : 0f;
        if (rolled >= HaulRules.RumbleSeconds)
        {
            rolled = 0f;
            PlaySound("cartroll", position, Local.Zone, 0.8f);
        }

        cartRumble[id] = (position, rolled);
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcHaulAct(string action, int id, int other, Vector2 point, int zone)
    {
        if (IsHost && built)
        {
            HostHaulAct(Multiplayer.GetRemoteSenderId(), action, id, other, point, zone);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcHaulState(string json)
    {
        if (!built || IsHost)
        {
            return;
        }

        HaulData? data = JsonSerializer.Deserialize<HaulData>(json);
        if (data != null)
        {
            Haul.Load(data, City.Zones.Count, true);
        }
    }
}
