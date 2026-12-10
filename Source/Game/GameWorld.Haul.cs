namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, CartNode> cartNodes = [];

    private readonly Dictionary<int, PileNode> pileNodes = [];

    // Where each held cart is drawn, so it swings round to the other side instead of jumping there.
    private readonly Dictionary<int, float> cartSwing = [];

    private readonly Dictionary<int, (Vector2 At, float Rolled)> cartRumble = [];

    private readonly Dictionary<int, Vector2> cartHeard = [];

    private readonly HaulBodies haulBodies = new();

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

    /// <summary>Returns whether a player or party member at a spot shows themselves helping with a cart somebody else is pushing.</summary>
    public bool HelpsPush(int zone, Vector2 position, bool facingRight)
        => Players.Values.Any(p => !p.Dead && !p.IsHiding && p.Zone == zone && p.Position != position && Pushing(p) && HaulRules.LendsShoulder(p.Position, p.FacingRight, position, facingRight));

    private bool PushHelped(PlayerActor pusher)
        => Players.Values.Any(p => p != pusher && !p.Dead && !p.IsHiding && p.Zone == pusher.Zone && p.Position.DistanceTo(pusher.Position) <= HaulRules.HelpRange)
            || partyActors.Values.Any(m => !m.Down && m.Zone == pusher.Zone && m.Position.DistanceTo(pusher.Position) <= HaulRules.HelpRange);

    private Vector2 CartPlace(Vector2 pusher, bool facingRight)
        => HaulRules.CartPlace(City.Zones[Local.Zone].Floor, pusher, facingRight);

    /// <summary>Returns whether the cart a player holds can follow a step: it may not be run into a wall or a prop it was not already against.</summary>
    public bool CartCanFollow(PlayerActor player, Vector2 from, Vector2 to)
    {
        ZoneInfo zone = City.Zones[player.Zone];
        return !Pushing(player) || HaulRules.CartFits(zone, to, player.FacingRight) || !HaulRules.CartFits(zone, from, player.FacingRight);
    }

    /// <summary>Returns whether a player may turn round: a held cart does not swing through into a wall.</summary>
    public bool CartCanTurn(PlayerActor player, bool facingRight)
    {
        ZoneInfo zone = City.Zones[player.Zone];
        return !Pushing(player) || facingRight == player.FacingRight || HaulRules.CartFits(zone, player.Position, facingRight) || !HaulRules.CartFits(zone, player.Position, player.FacingRight);
    }

    private void SyncHaulBodies()
        => haulBodies.Apply(City.Zones, Haul, City.ResetNavigation);

    // The host sets the carts and piles out once for a game, clear of what encounters and foraging hold.
    private void HostPlanHaul()
    {
        if (Haul.Planned)
        {
            return;
        }

        bool Free(ZoneInfo zone, Vector2 point, float half)
            => HazardPlan.Spills.All(s => s.Zone != zone.Id || Math.Abs(s.Position.X - point.X) >= s.Radius + half + 8f)
                && SitesIn(zone.Id).All(s => Math.Abs(s.Position.X - point.X) >= s.HalfWidth + half || Math.Abs(s.Position.Y - point.Y) >= 44f)
                && StreetEncounters.InZone(zone.Id).All(e => Math.Abs(e.Anchor.X - point.X) >= half + 50f && e.Points.Values.All(p => Math.Abs(p.X - point.X) >= half + 24f))
                && dailySites.GetValueOrDefault(zone.Id, []).All(s => Math.Abs(s.X - point.X) >= half + 40f)
                && Garden.Planters.All(p => p.Zone != zone.Id || p.Position.DistanceTo(point) >= half + 24f)
                && HaulPlanner.ClearOfFixed(City, zone, point, half, [.. DogSpots.Where(d => d.Zone == zone.Id).Select(d => d.Position), .. contractSites.Values.SelectMany(v => v).Where(s => s.Zone == zone.Id).Select(s => new Vector2(s.X, s.Y))]);

        (List<(int Zone, Vector2 Position)> carts, List<(int Zone, Vector2 Position, SalvageKind Kind)> piles) = HaulPlanner.Plan(City, Free);
        Haul.SetOut(carts, piles);
        SyncHaulBodies();
    }

    private bool DeliveryAt(int zone, Vector2 position)
        => DoorDeliveryAt(zone, position) || PassDownAt(zone, position);

    // Where no cart can be wheeled home the loads are handed down the way back, once there is a home to take them to.
    private bool PassDownAt(int zone, Vector2 position)
        => (Manor.Reached || Campaign.Base >= 0) && HaulRules.WayHome(City, City.Zones[zone], position.X);

    private bool DoorDeliveryAt(int zone, Vector2 position)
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

    private string DeliverPrompt(int zone, Vector2 position)
        => DoorDeliveryAt(zone, position) ? "E  Carry the loads in to the stores" : "E  Pass the loads down to be carried home";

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
            return new Interaction { Prompt = DeliverPrompt(zone.Id, position), Primary = () => UnloadCart(id), Icon = ActionIcon.Take, Anchor = anchor, SecondaryPrompt = "R  Take the handles", Secondary = grab, SecondaryIcon = ActionIcon.Brace };
        }

        return new Interaction { Prompt = "E  Take the handles", Primary = grab, Icon = ActionIcon.Brace, Anchor = anchor, SecondaryPrompt = $"R  Prise open the {HaulRules.Name(cart.Loads[^1])} here and take half", Secondary = () => PriseLoad(id), SecondaryIcon = ActionIcon.Smash };
    }

    // A cart standing at a way through can still be taken: on the second key where the way has none, or else when it is the nearer of the two.
    private Interaction CartAtGate(ZoneInfo zone, GateInfo gate, Vector2 position, Interaction through, ref bool isDoor)
    {
        if (Haul.HeldBy(Local.PeerId) != null || CartInteraction(zone, position) is not { } cart)
        {
            return through;
        }

        if (through.Secondary == null)
        {
            return through with { SecondaryPrompt = $"R{cart.Prompt[1..]}", Secondary = cart.Primary, SecondaryIcon = cart.Icon };
        }

        if (position.DistanceTo(cart.Anchor.Foot) >= position.DistanceTo(zone.Standing(gate)))
        {
            return through;
        }

        nearbyDoor = isDoor ? through : null;
        isDoor = false;
        return cart;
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
            return new Interaction { Prompt = DeliverPrompt(zone.Id, position), Primary = () => UnloadCart(id), Icon = ActionIcon.Take, Anchor = anchor, SecondaryPrompt = "R  Let go of the cart", Secondary = ReleaseCart, SecondaryIcon = ActionIcon.Use };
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
            return found.Secondary != null ? found : found with { SecondaryPrompt = "R  Let go of the cart", Secondary = ReleaseCart, SecondaryIcon = ActionIcon.Use };
        }

        return new Interaction { Prompt = "E  Let go of the cart", Primary = ReleaseCart, Icon = ActionIcon.Use, Anchor = anchor };
    }

    private void GrabCart(int id)
    {
        if (Local.Busy || searching || Local.IsHiding || Local.Dead || !Haul.Grab(id, Local.PeerId))
        {
            return;
        }

        SyncHaulBodies();
        Local.SetSitting(false);
        // Round to the side the cart stands on, or the other when there is no room for it there.
        ZoneInfo zone = City.Zones[Local.Zone];
        bool right = Haul.Cart(id)!.Position.X >= Local.Position.X;
        Local.FaceRight(HaulRules.CartFits(zone, Local.Position, right) || !HaulRules.CartFits(zone, Local.Position, !right) ? right : !right);
        NoteHaulHints();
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
        int at = Local.Zone;
        Vector2 spot = CartPlace(Local.Position, Local.FacingRight);
        spot.X = Math.Clamp(spot.X, zone.Floor.Position.X + 20f, zone.Floor.End.X - 20f);
        if (!HaulRules.CanStandIn(zone.Kind))
        {
            // Carried off indoors somehow: the cart stays where it was last.
            (at, spot) = (cart.Zone, cart.Position);
        }
        else if (!zone.CanStand(spot))
        {
            spot = Local.Position;
        }

        int id = cart.Id;
        Haul.Release(Local.PeerId, at, spot, Local.FacingRight);
        SyncHaulBodies();
        PlayOwn("thud", 0.35f);
        SendHaul("release", id, Local.FacingRight ? 1 : 0, spot, at);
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
        bool passed = !DoorDeliveryAt(Local.Zone, Local.Position);
        BeginHold(
            () =>
            {
                // Someone else may have carried them in meanwhile.
                if (Haul.Cart(id) is not { Loads.Count: > 0, Pusher: 0 })
                {
                    return;
                }

                GrantXp(SkillKind.Scavenging, 10);
                SendHaul("unload", id, 0, Local.Position, Local.Zone);
                LocalSay(passed ? "That is on its way home." : "That will see us through a while.");
            },
            passed ? HaulRules.PassDownSeconds * Haul.Cart(id)!.Loads.Count : HaulRules.UnloadSeconds,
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
        if (player == null)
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
                    // A peer's word on where it was set down is taken only near where they or the cart are known to be.
                    bool sound = zone >= 0 && zone < City.Zones.Count && HaulRules.CanStandIn(City.Zones[zone].Kind) && City.Zones[zone].Floor.HasPoint(point)
                        && ((zone == player.Zone && point.DistanceTo(player.Position) < 160f) || (zone == cart.Zone && point.DistanceTo(cart.Position) < 160f));
                    Haul.Release(peer, sound ? zone : cart.Zone, sound ? point : cart.Position, other != 0);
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
        SyncHaulBodies();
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
        if (Haul.HeldBy(player.PeerId) is { } cart && Haul.Release(player.PeerId, cart.Zone, cart.Position, cart.FacingRight))
        {
            SyncHaulBodies();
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
                cart.Position = HaulRules.CartPlace(City.Zones[pusher.Zone].Floor, pusher.Position, pusher.FacingRight);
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

        SyncHaulBodies();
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

    // Taking hold of a first cart puts both pages on hauling in the journal at once, ahead of the other hints.
    private void NoteHaulHints()
    {
        bool added = Progress.ShowHint("haul");
        added |= Progress.ShowHint("haulhome");
        if (added)
        {
            Discover(DiscoveryFlag.Haul);
            Discover(DiscoveryFlag.Hints);
            Hud.RefreshJournal();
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
            SyncHaulBodies();
        }
    }
}
