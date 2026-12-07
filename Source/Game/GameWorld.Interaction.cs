namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly HashSet<string> searchedSet = [];

    private Interaction? current;

    private float searchProgress;

    private ZoneInfo? searchZone;

    private ContainerInfo? searchContainer;

    private bool searching;

    private Vector2 searchStart;

    /// <summary>Gets the prompt of what the local player can do right now, or null.</summary>
    public string? PromptText => current?.Prompt;

    private static string ContainerKey(int zone, int container)
        => $"{zone}:{container}";

    /// <summary>Returns the objective line for the HUD.</summary>
    public string ObjectiveText()
        => Manor.Reached ? "Fortify the manor and survive the hordes" : "Reach the manor";

    private void UpdateInteraction(float dt)
    {
        if (searching)
        {
            UpdateSearch(dt);
            return;
        }

        if (Local.Dead || Hud.AnyPanelOpen || transitioning)
        {
            current = null;
            Hud.SetPrompt(null, null);
            return;
        }

        CheckManorReached();
        current = FindInteraction();
        Hud.SetPrompt(current?.Prompt, current?.SecondaryPrompt);
        if (current == null)
        {
            return;
        }

        if (Input.IsActionJustPressed(GameInput.Interact))
        {
            current.Primary();
        }
        else if (Input.IsActionJustPressed(GameInput.Secondary) && current.Secondary != null)
        {
            current.Secondary();
        }
    }

    private bool InManorZone(int zone)
    {
        ZoneInfo info = City.Zones[zone];
        return zone == City.Manor.YardZone || (info.IsRoom && City.Buildings[info.BuildingId].IsManor);
    }

    private void CheckManorReached()
    {
        if (!Manor.Reached && InManorZone(Local.Zone))
        {
            if (IsHost)
            {
                HostManorReached();
            }
            else
            {
                RpcId(1, nameof(RpcManorReached));
            }
        }
    }

    private void HostManorReached()
    {
        if (Manor.Reached)
        {
            return;
        }

        Manor.Reached = true;
        BroadcastManor();
        BroadcastBanner("YOU HAVE REACHED THE MANOR", new Color(1f, 0.85f, 0.5f), 5f);
    }

    private Interaction? FindInteraction()
    {
        Vector2 position = Local.Position;
        ZoneInfo zone = City.Zones[Local.Zone];
        foreach (GateInfo gate in zone.Gates)
        {
            if (!zone.NearGate(gate, position))
            {
                continue;
            }

            Interaction? interaction = GateInteraction(gate);
            if (interaction != null)
            {
                return interaction;
            }
        }

        if (!zone.IsRoom)
        {
            return null;
        }

        foreach (PlacedProp prop in zone.Props)
        {
            if (prop.Special != 0)
            {
                Vector2 use = prop.UsePoint;
                if (Math.Abs(use.X - position.X) <= (prop.Def.Width / 2f) + 8 && Math.Abs(use.Y - position.Y) <= 16)
                {
                    return ManorInteraction((ManorSpecial)prop.Special);
                }
            }
        }

        ContainerInfo? best = null;
        float bestDistance = float.MaxValue;
        foreach (ContainerInfo container in zone.Containers)
        {
            if (searchedSet.Contains(ContainerKey(zone.Id, container.Id)))
            {
                continue;
            }

            PlacedProp prop = zone.Props[container.PropIndex];
            float dx = Math.Abs(container.UsePoint.X - position.X);
            float dy = Math.Abs(container.UsePoint.Y - position.Y);
            if (dx <= (prop.Def.Width / 2f) + 10 && dy <= 15 && dx + dy < bestDistance)
            {
                best = container;
                bestDistance = dx + dy;
            }
        }

        if (best != null)
        {
            ContainerInfo chosen = best;
            return new Interaction { Prompt = $"E  Search {chosen.Name}", Primary = () => BeginSearch(zone, chosen) };
        }

        return null;
    }

    private Interaction ManorInteraction(ManorSpecial special)
        => special switch
        {
            ManorSpecial.Stash => new Interaction { Prompt = "E  Open stash", Primary = Hud.OpenStash },
            ManorSpecial.Ledger => new Interaction { Prompt = "E  Plan upgrades", Primary = Hud.OpenLedger },
            ManorSpecial.Bed => new Interaction { Prompt = "E  Rest and save", Primary = Rest },
            ManorSpecial.Workbench => new Interaction { Prompt = "E  Repair weapon (2 scrap)", Primary = RepairWeapon },
            _ => new Interaction { Prompt = "E  Eat a meal (1 beans from stash)", Primary = EatMeal },
        };

    private void RepairGate()
    {
        if (!Local.Bag.Remove("planks", 4))
        {
            return;
        }

        BagChanged();
        PlaySound("hammer", Local.Position, 0);
        SendManorAction("repair_gate", string.Empty, 0);
    }

    private void BeginSearch(ZoneInfo zone, ContainerInfo container)
    {
        searching = true;
        searchProgress = 0;
        searchZone = zone;
        searchContainer = container;
        searchStart = Local.Position;
        Local.Busy = true;
        PlaySound("search", Local.Position, Local.Zone, 0.7f);
    }

    private void UpdateSearch(float dt)
    {
        bool cancel = Local.Dead || Local.Protected || Hud.AnyPanelOpen || Input.GetVector(GameInput.Left, GameInput.Right, GameInput.Up, GameInput.Down).LengthSquared() > 0.04f || Local.Position.DistanceTo(searchStart) > 3f;
        if (cancel)
        {
            searching = false;
            Local.Busy = false;
            Hud.SetSearch(null);
            return;
        }

        searchProgress += dt / 0.95f;
        Hud.SetSearch(searchProgress);
        if (searchProgress < 1f)
        {
            return;
        }

        searching = false;
        Local.Busy = false;
        Hud.SetSearch(null);
        ZoneInfo zone = searchZone!;
        ContainerInfo container = searchContainer!;
        string key = ContainerKey(zone.Id, container.Id);
        if (searchedSet.Contains(key))
        {
            return;
        }

        if (IsHost)
        {
            HostSearch(Local.PeerId, zone.Id, container.Id);
        }
        else
        {
            RpcId(1, nameof(RpcSearch), zone.Id, container.Id);
        }
    }

    private void HostSearch(int peer, int zoneId, int containerId)
    {
        ZoneInfo zone = City.Zones[zoneId];
        if (!zone.IsRoom || containerId < 0 || containerId >= zone.Containers.Count)
        {
            return;
        }

        string key = ContainerKey(zoneId, containerId);
        if (!searchedSet.Add(key))
        {
            return;
        }

        BuildingInfo building = City.Buildings[zone.BuildingId];
        ContainerInfo container = zone.Containers[containerId];
        SeededRandom random = SeededRandom.From(Seed, 500 + zoneId, containerId);
        List<(string Id, int Count)> loot = LootTable.Roll(random, container.Kind, building.Type);
        BroadcastSearched(zoneId, containerId);
        HostSearchTriggers(zone, container, peer);
        string json = JsonSerializer.Serialize(loot.Select(l => new[] { l.Id, l.Count.ToString(System.Globalization.CultureInfo.InvariantCulture) }).ToList());
        if (peer == Multiplayer.GetUniqueId())
        {
            GrantLoot(json);
        }
        else
        {
            RpcId(peer, nameof(RpcLoot), json);
        }
    }

    private void GrantLoot(string json)
    {
        List<string[]>? items = JsonSerializer.Deserialize<List<string[]>>(json);
        if (items == null || items.Count == 0)
        {
            Notice("Nothing useful");
            return;
        }

        List<string> found = [];
        foreach (string[] entry in items)
        {
            if (!ItemCatalog.Exists(entry[0]) || !int.TryParse(entry[1], out int count))
            {
                continue;
            }

            int left = Local.Bag.Add(entry[0], count);
            if (left < count)
            {
                found.Add($"{ItemCatalog.Get(entry[0]).Name}{(count - left > 1 ? $" x{count - left}" : string.Empty)}");
            }

            if (left > 0)
            {
                Notice("Bag full");
            }
        }

        if (found.Count > 0)
        {
            Notice("Found " + string.Join(", ", found));
            PlaySound("pickup", Local.Position, Local.Zone);
        }

        BagChanged();
    }

    private void MarkSearched(int zoneId, int containerId)
    {
        searchedSet.Add(ContainerKey(zoneId, containerId));
        if (views.TryGetValue(zoneId, out ZoneView? view))
        {
            view.MarkSearched(containerId);
        }
    }

    /// <summary>Uses or equips the item in a bag slot.</summary>
    public void UseSlot(int slot)
    {
        if (Local.Dead || slot < 0 || slot >= Inventory.SlotCount)
        {
            return;
        }

        ItemStack? stack = Local.Bag.Slots[slot];
        if (stack == null)
        {
            return;
        }

        ItemDef def = stack.Def;
        if (def.IsWeapon)
        {
            Local.Bag.Equip(slot);
            PlaySound("equip", Local.Position, Local.Zone, 0.6f);
        }
        else if (def.IsTool)
        {
            ToggleFlashlight();
            return;
        }
        else if (def.IsUsable)
        {
            if (def.Heal > 0 && Local.Health >= PlayerActor.MaxHealth && def.Stamina <= 0)
            {
                Notice("Health is full");
                return;
            }

            Local.Bag.TakeOne(slot);
            Local.Heal(def.Heal);
            Local.Stamina = Math.Min(PlayerActor.MaxStamina, Local.Stamina + def.Stamina);
            PlaySound("pickup", Local.Position, Local.Zone, 0.6f);
            Notice(def.Heal > 0 ? $"+{def.Heal:0} health" : $"+{def.Stamina:0} stamina");
        }
        else
        {
            return;
        }

        BagChanged();
    }

    /// <summary>Throws away one item from a bag slot.</summary>
    public void DiscardSlot(int slot)
    {
        if (Local.Bag.Slots[slot] != null)
        {
            Local.Bag.Slots[slot] = null;
            BagChanged();
        }
    }

    /// <summary>Unequips the held weapon into the bag.</summary>
    public void Unequip()
    {
        Local.Bag.Unequip();
        BagChanged();
    }

    /// <summary>Uses the best medicine in the bag.</summary>
    public void QuickHeal()
    {
        if (Local.Dead || Local.Health >= PlayerActor.MaxHealth)
        {
            return;
        }

        string[] order = ["bandage", "painkillers", "beans", "bar", "medkit"];
        foreach (string id in order)
        {
            int slot = Array.FindIndex(Local.Bag.Slots, s => s != null && s.Id == id);
            if (slot >= 0)
            {
                UseSlot(slot);
                return;
            }
        }

        Notice("Nothing to heal with");
    }

    private void Rest()
    {
        Local.Health = PlayerActor.MaxHealth;
        Local.Stamina = PlayerActor.MaxStamina;
        PlaySound("pickup", Local.Position, Local.Zone);
        Notice("Rested. Game saved");
        if (IsHost)
        {
            SaveGame();
        }
        else
        {
            SendManorAction("rest", string.Empty, 0);
        }
    }

    private void RepairWeapon()
    {
        ItemStack? weapon = Local.Bag.Equipped;
        if (weapon == null)
        {
            Notice("No weapon equipped");
            return;
        }

        if (!Manor.Upgrades.Contains(ManorUpgrade.Workshop))
        {
            Notice("The workshop is not built");
            return;
        }

        if (weapon.Durability >= weapon.Def.Durability)
        {
            Notice("Already in good shape");
            return;
        }

        if (!Local.Bag.Remove("scrap", 2))
        {
            Notice("Needs 2 scrap");
            return;
        }

        Local.Bag.Equipped = weapon with { Durability = weapon.Def.Durability };
        PlaySound("hammer", Local.Position, Local.Zone);
        Notice($"{weapon.Def.Name} repaired");
        BagChanged();
    }

    private void EatMeal()
    {
        if (Local.Health >= PlayerActor.MaxHealth)
        {
            Notice("Health is full");
            return;
        }

        SendManorAction("eat", string.Empty, 0);
    }

    /// <summary>Moves items from the local bag into the manor stash.</summary>
    public void ManorDeposit(string id, int count)
    {
        int have = Local.Bag.CountOf(id);
        int moved = Math.Min(have, count);
        if (moved <= 0 || !Local.Bag.Remove(id, moved))
        {
            return;
        }

        BagChanged();
        SendManorAction("deposit", id, moved);
    }

    /// <summary>Asks for items from the manor stash.</summary>
    public void ManorTake(string id, int count)
        => SendManorAction("take", id, count);

    /// <summary>Asks to build an upgrade.</summary>
    public void ManorBuy(ManorUpgrade upgrade)
        => SendManorAction("buy", upgrade.ToString(), 0);

    private void SendManorAction(string action, string argument, int count)
    {
        if (IsHost)
        {
            HostManorAction(Local.PeerId, action, argument, count);
        }
        else
        {
            RpcId(1, nameof(RpcManorAction), action, argument, count);
        }
    }

    private void HostManorAction(int peer, string action, string argument, int count)
    {
        switch (action)
        {
            case "deposit" when ItemCatalog.Exists(argument) && count > 0:
                Manor.Deposit(argument, count);
                BroadcastManor();
                break;
            case "take" when ItemCatalog.Exists(argument):
                int taken = Manor.Take(argument, count);
                if (taken > 0)
                {
                    SendGrant(peer, argument, taken);
                    BroadcastManor();
                }

                break;
            case "buy" when Enum.TryParse(argument, out ManorUpgrade upgrade):
                ManorUpgradeInfo? info = ManorState.Catalog.FirstOrDefault(i => i.Upgrade == upgrade);
                if (info != null && Manor.Buy(info))
                {
                    BroadcastManor();
                    BroadcastBanner($"{info.Name} built", new Color(0.7f, 1f, 0.7f), 4f);
                    BroadcastSound("hammer", City.Manor.YardZone, new Vector2(City.Manor.YardGateX, City.Manor.FenceY));
                }

                break;
            case "repair_gate":
                Manor.GateHealth = Manor.MaxGateHealth * 0.6f;
                BroadcastManor();
                break;
            case "eat":
                if (Manor.Take("beans", 1) > 0)
                {
                    SendGrantHeal(peer, 45f);
                    BroadcastManor();
                }
                else
                {
                    SendNotice(peer, "No beans in the stash");
                }

                break;
            case "rest":
                SaveGame();
                break;
        }
    }

    private void SendGrant(int peer, string id, int count)
    {
        string json = JsonSerializer.Serialize(new List<string[]> { new[] { id, count.ToString(System.Globalization.CultureInfo.InvariantCulture) } });
        if (peer == Multiplayer.GetUniqueId())
        {
            GrantLoot(json);
        }
        else
        {
            RpcId(peer, nameof(RpcLoot), json);
        }
    }

    private void SendGrantHeal(int peer, float amount)
    {
        if (peer == Multiplayer.GetUniqueId())
        {
            Local.Heal(amount);
            Notice($"+{amount:0} health");
        }
        else
        {
            RpcId(peer, nameof(RpcHeal), amount);
        }
    }

    private void SendNotice(int peer, string text)
    {
        if (peer == Multiplayer.GetUniqueId())
        {
            Notice(text);
        }
        else
        {
            RpcId(peer, nameof(RpcNotice), text);
        }
    }

    private void UpdateHud()
    {
        Hud.SetStats(Local.Health, Local.Stamina);
        Hud.SetObjective(ObjectiveText());
        Hud.SetRoster(Players.Values.Where(p => !p.IsLocal).Select(p => (p.DisplayName, p.Health, p.Dead)).ToList());
        UpdateGuides();
        if (gateDirty)
        {
            gateDirty = false;
            if (HasPeers)
            {
                BroadcastManor();
            }
        }
    }
}
