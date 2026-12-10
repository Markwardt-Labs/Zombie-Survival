namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly float bagFullNoteSeconds = 4f;

    private static readonly float underfootDistance = 12f;

    private readonly SpillState spills = new();

    private readonly OwedLoot owed = new();

    private ZoneView? spillView;

    private int spillShown;

    private double bagFullNoted = double.MinValue;

    /// <summary>Gets the bundles lying in the world.</summary>
    public IReadOnlyList<SpillBundle> Spills => spills.Bundles;

    /// <summary>Puts the stack in a bag slot down on the ground in a bundle at the feet.</summary>
    public void DropSlot(int slot)
    {
        if (Local.Dead || slot < 0 || slot >= Inventory.SlotCount || Local.Bag.Slots[slot] is not { } stack)
        {
            return;
        }

        Local.Bag.Slots[slot] = null;
        BagChanged(false);
        SettleLoot(0, [stack]);
    }

    // Gives items to a player (host only). What their bag cannot take is left lying at their feet.
    private void SendLoot(int peer, List<(string Id, int Count)> loot)
        => SendStacks(peer, SpillState.Stacks(loot));

    // New loot may turn a note the taker has read into one they have not; what is picked up from a bundle stays what it is.
    private void SendStacks(int peer, List<ItemStack> stacks, bool fresh = true)
    {
        if (peer == Multiplayer.GetUniqueId())
        {
            GrantLoot(stacks, 0, fresh);
        }
        else if (Players.ContainsKey(peer))
        {
            int grant = owed.Add(peer, stacks);
            RpcId(peer, nameof(RpcLoot), grant, JsonSerializer.Serialize(stacks), fresh);
        }
    }

    private void GrantLoot(List<ItemStack> items, int grant, bool fresh)
    {
        List<(string Id, ItemKind Kind)> taken = [];
        List<ItemStack> left = [];
        foreach (ItemStack granted in items)
        {
            ItemStack stack = fresh && NoteCatalog.IsNote(granted.Id) ? granted with { Id = NoteCatalog.IdOf(NoteCatalog.Fresh(NoteCatalog.IndexOf(granted.Id), Journal)) } : granted;
            int rest = Local.Bag.Put(stack);
            if (rest < stack.Count)
            {
                taken.Add((stack.Id, stack.Def.Kind));
            }

            if (rest > 0)
            {
                left.Add(stack with { Count = rest });
            }
        }

        if (taken.Count > 0)
        {
            PlayOwn(SoundPicks.PickupOf(taken));
        }

        // What came out is seen in the hand before it goes in the bag.
        foreach (string id in FoundShow.Pick(taken))
        {
            Local.HandOver(id, true);
        }

        BagChanged(false);
        if (left.Count > 0)
        {
            NoteBagFull("The rest lies at your feet");
        }

        SettleLoot(grant, left);
    }

    // Puts leftovers at the local player's feet and tells the host what the bag holds now. For a client both go in one message, so the host never has the one without the other.
    private void SettleLoot(int grant, List<ItemStack> left)
    {
        Vector2 spot = SpillState.Spot(City.Zones[Local.Zone], Local.Position, Local.FacingRight);
        if (IsHost)
        {
            HostSpill(Local.Zone, spot, left);
            return;
        }

        inventoryDirty = false;
        RpcId(1, nameof(RpcLootDone), grant, JsonSerializer.Serialize(Local.Bag.ToData()), Local.Zone, spot, JsonSerializer.Serialize(left));
    }

    private void HostSpill(int zone, Vector2 spot, IReadOnlyList<ItemStack> items)
    {
        if (items.Count == 0)
        {
            return;
        }

        spills.Drop(zone, spot, items);
        BroadcastSpills();
        BroadcastSound("thud", zone, spot);
    }

    private void BroadcastSpills()
    {
        if (HasPeers)
        {
            Rpc(nameof(RpcSpills), JsonSerializer.Serialize(spills.ToData()));
        }
    }

    private (InventoryData Bag, List<ItemStack> Over) HostBag(int peer)
        => owed.Applied(peer, remoteBags.GetValueOrDefault(peer));

    // A client is leaving: what is still on its way to them becomes theirs, or lies where they stood.
    private InventoryData HostSettleOwed(PlayerActor player)
    {
        (InventoryData bag, List<ItemStack> over) = HostBag(player.PeerId);
        owed.Forget(player.PeerId);
        HostSpill(player.Zone, player.Position, over);
        return bag;
    }

    private void TakeSpill(int id)
    {
        SpillBundle? bundle = spills.Find(id);
        if (bundle == null)
        {
            return;
        }

        if (!SpillState.TakesAll(bundle, Local.Bag))
        {
            NoteBagFull("The rest stays in the bundle");
        }

        Local.FaceRight(bundle.X >= Local.Position.X);
        Local.StartWork(CrewTool.None, restBendSeconds);
        if (IsHost)
        {
            HostTakeSpill(Local.PeerId, id);
        }
        else
        {
            // The host works out what fits from the bag it knows, so it must know it as it is now.
            SendInventoryNow();
            RpcId(1, nameof(RpcSpillTake), id);
        }
    }

    private void HostTakeSpill(int peer, int id)
    {
        SpillBundle? bundle = spills.Find(id);
        PlayerActor? player = GetPlayer(peer);
        if (bundle == null || player == null || player.Dead || player.Zone != bundle.Zone || player.Position.DistanceTo(bundle.Position) > SpillState.HostReach)
        {
            return;
        }

        Inventory bag = new();
        bag.Load(peer == Local.PeerId ? Local.Bag.ToData() : HostBag(peer).Bag);
        List<ItemStack> taken = spills.Take(id, bag);
        if (taken.Count > 0)
        {
            BroadcastSpills();
            SendStacks(peer, taken, false);
        }
    }

    private void NoteBagFull(string text)
    {
        if (playTime - bagFullNoted >= bagFullNoteSeconds)
        {
            bagFullNoted = playTime;
            Hud.AnnounceNote(new HudNote("inventory", "Bag full", text));
        }
    }

    // The nearest bundle of the zone within reach that passes the test, or null.
    private SpillBundle? SpillInReach(ZoneInfo zone, Vector2 position, bool takeable)
        => spills.Bundles.Where(b => b.Zone == zone.Id && SpillState.Reaches(b, position) && SpillState.CanTake(b, Local.Bag) == takeable && PointSeen(zone.Id, b.Position)).MinBy(b => b.Position.DistanceSquaredTo(position));

    private Interaction? SpillInteraction(ZoneInfo zone, Vector2 position)
    {
        if (SpillInReach(zone, position, true) is not { } bundle)
        {
            return null;
        }

        int id = bundle.Id;
        string named = string.Join(", ", bundle.Items.Take(2).Select(s => s.Count > 1 ? $"{s.Def.Name} x{s.Count}" : s.Def.Name));
        string more = bundle.Items.Count > 2 ? $" and {bundle.Items.Count - 2} more" : string.Empty;
        return new Interaction { Prompt = $"E  Pick up {named}{more}", Primary = () => TakeSpill(id), Icon = ActionIcon.Take, Anchor = new ActionAnchor(bundle.Position, 16f) };
    }

    // A bundle right underfoot goes before the door or stairs beside it, which are still there a step away.
    private Interaction? SpillUnderfoot(ZoneInfo zone, Vector2 position)
        => SpillInReach(zone, position, true) is { } bundle && bundle.Position.DistanceTo(position) <= underfootDistance ? SpillInteraction(zone, position) : null;

    // Only offered when nothing else is: a bundle that cannot be taken must not stand in the way of what can be done.
    private Interaction? FullSpillInteraction(ZoneInfo zone, Vector2 position)
        => SpillInReach(zone, position, false) is { } bundle ? Interaction.Refused("Your bag is full", ActionIcon.Take, new ActionAnchor(bundle.Position, 16f)) : null;

    private void UpdateSpills()
    {
        if (views.TryGetValue(Local.Zone, out ZoneView? view) && (view != spillView || spillShown != spills.Version))
        {
            spillView = view;
            spillShown = spills.Version;
            view.ShowSpills(spills.Bundles);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcLoot(int grant, string json, bool fresh)
    {
        if (built && !IsHost)
        {
            GrantLoot(SpillState.Valid(JsonSerializer.Deserialize<List<ItemStack?>>(json)), grant, fresh);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcLootDone(int grant, string bag, int zone, Vector2 spot, string left)
    {
        int peer = Multiplayer.GetRemoteSenderId();
        // A player who already left had everything owed to them settled then.
        if (!IsHost || !built || !Players.TryGetValue(peer, out PlayerActor? player))
        {
            return;
        }

        if (JsonSerializer.Deserialize<InventoryData>(bag) is { } data)
        {
            remoteBags[peer] = data;
        }

        // Grant zero is the client's own doing: something put down, or a refund that did not fit.
        if (grant != 0 && !owed.Settle(grant, peer))
        {
            return;
        }

        bool there = zone >= 0 && zone < City.Zones.Count && City.Zones[zone].CanStand(spot);
        HostSpill(there ? zone : player.Zone, there ? spot : player.Position, SpillState.Valid(JsonSerializer.Deserialize<List<ItemStack?>>(left)));
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSpillTake(int id)
    {
        if (IsHost && built)
        {
            HostTakeSpill(Multiplayer.GetRemoteSenderId(), id);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSpills(string json)
    {
        if (built && !IsHost)
        {
            spills.Load(JsonSerializer.Deserialize<List<SpillBundle>>(json), City.Zones.Count);
        }
    }
}
