namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly HashSet<string> searchedSet = [];

    private Interaction? current;

    private float searchProgress;

    private BuildingInfo? searchBuilding;

    private ContainerInfo? searchContainer;

    private bool searching;

    private Vector2 searchStart;

    private static string ContainerKey(int building, int container)
        => $"{building}:{container}";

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

    private void CheckManorReached()
    {
        if (!Manor.Reached && Local.Zone == 0 && InYard(Local.Position))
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
        if (Local.Zone == 0)
        {
            foreach (BuildingInfo building in City.Buildings)
            {
                if (Math.Abs(building.CenterX - position.X) > 220 || Math.Abs(building.BaseY - position.Y) > 60)
                {
                    continue;
                }

                EnsureFacade(building);
                if (Math.Abs(building.DoorX - position.X) < 20 && position.Y < building.BaseY + 34)
                {
                    BuildingInfo target = building;
                    string name = target.Name.Length > 0 ? target.Name : target.Type.ToString();
                    return new Interaction { Prompt = $"E  Enter {name}", Primary = () => EnterBuilding(target) };
                }
            }

            ManorGrounds manor = City.Manor;
            if (Manor.GateBroken && Math.Abs(position.X - manor.GateX) < 70 && Math.Abs(position.Y - manor.FenceY) < 40 && Local.Bag.CountOf("planks") >= 4)
            {
                return new Interaction { Prompt = "R  Repair gate (4 planks)", Primary = RepairGate, SecondaryPrompt = null, Secondary = RepairGate };
            }

            return null;
        }

        BuildingInfo inside = City.Buildings[Local.Zone - 1];
        InteriorLayout layout = Interior(inside);
        if (Math.Abs(layout.DoorX - position.X) < 22 && position.Y < InteriorLayout.FloorTop + 30)
        {
            DoorState door = Door(inside.Id);
            string? second = null;
            Action? secondAction = null;
            if (door.Broken && Local.Bag.CountOf("planks") >= 3)
            {
                second = "R  Repair door (3 planks)";
                secondAction = () => Barricade(inside, true);
            }
            else if (!door.Broken && door.Barricade < DoorState.MaxBarricade && Local.Bag.CountOf("planks") >= 2)
            {
                second = $"R  Barricade door (2 planks) [{door.Barricade}/{DoorState.MaxBarricade}]";
                secondAction = () => Barricade(inside, false);
            }

            return new Interaction { Prompt = "E  Exit", Primary = () => ExitBuilding(inside), SecondaryPrompt = second, Secondary = secondAction };
        }

        foreach (PlacedProp prop in layout.Props)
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
        foreach (ContainerInfo container in layout.Containers)
        {
            if (searchedSet.Contains(ContainerKey(inside.Id, container.Id)))
            {
                continue;
            }

            PlacedProp prop = layout.Props[container.PropIndex];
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
            return new Interaction { Prompt = $"E  Search {chosen.Name}", Primary = () => BeginSearch(inside, chosen) };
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

    private void EnterBuilding(BuildingInfo building)
        => FadeThrough(() =>
        {
            InteriorLayout layout = Interior(building);
            EnsureView(building);
            MoveActor(Local, building.Zone, layout.DoorSpawn);
            PlaySound("door", Local.Position, Local.Zone);
            if (IsHost)
            {
                HostEnsureSpawned(building);
            }
            else
            {
                RpcId(1, nameof(RpcEntered), building.Id);
            }

            Hud.SetLocation(building.Name.Length > 0 ? building.Name : building.Type.ToString());
        });

    private void ExitBuilding(BuildingInfo building)
        => FadeThrough(() =>
        {
            MoveActor(Local, 0, building.DoorPosition + new Vector2(0, 14));
            PlaySound("door", Local.Position, 0);
            Hud.SetLocation(string.Empty);
        });

    private void Barricade(BuildingInfo building, bool repair)
    {
        int cost = repair ? 3 : 2;
        if (!Local.Bag.Remove("planks", cost))
        {
            return;
        }

        BagChanged();
        PlaySound("hammer", Local.Position, Local.Zone);
        if (IsHost)
        {
            HostBarricade(building.Id, repair);
        }
        else
        {
            RpcId(1, nameof(RpcBarricade), building.Id, repair);
        }
    }

    private void HostBarricade(int buildingId, bool repair)
    {
        DoorState door = Door(buildingId);
        if (repair)
        {
            door.Repair();
        }
        else
        {
            door.AddBarricade();
        }

        BroadcastDoor(buildingId);
    }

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

    private void BeginSearch(BuildingInfo building, ContainerInfo container)
    {
        searching = true;
        searchProgress = 0;
        searchBuilding = building;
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
        BuildingInfo building = searchBuilding!;
        ContainerInfo container = searchContainer!;
        string key = ContainerKey(building.Id, container.Id);
        if (searchedSet.Contains(key))
        {
            return;
        }

        if (IsHost)
        {
            HostSearch(Local.PeerId, building.Id, container.Id);
        }
        else
        {
            RpcId(1, nameof(RpcSearch), building.Id, container.Id);
        }
    }

    private void HostSearch(int peer, int buildingId, int containerId)
    {
        string key = ContainerKey(buildingId, containerId);
        if (!searchedSet.Add(key))
        {
            return;
        }

        BuildingInfo building = City.Buildings[buildingId];
        InteriorLayout layout = Interior(building);
        if (containerId < 0 || containerId >= layout.Containers.Count)
        {
            return;
        }

        ContainerInfo container = layout.Containers[containerId];
        SeededRandom random = SeededRandom.From(Seed, 500 + buildingId, containerId);
        List<(string Id, int Count)> loot = LootTable.Roll(random, container.Kind, building.Type);
        BroadcastSearched(buildingId, containerId);
        HostSearchTriggers(building, container, peer);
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

    private void MarkSearched(int buildingId, int containerId)
    {
        searchedSet.Add(ContainerKey(buildingId, containerId));
        if (interiors.TryGetValue(buildingId, out (InteriorLayout Layout, InteriorView? View) entry))
        {
            entry.View?.MarkSearched(containerId);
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
                    BroadcastSound("hammer", 0, City.Manor.HouseX == 0 ? Vector2.Zero : new Vector2(City.Manor.GateX, City.Manor.FenceY));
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
        Hud.SetPhase(Phase, HordeAlive);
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

    private void UpdateGuides()
    {
        if (Local.Zone != 0)
        {
            Hud.SetGuide(null, string.Empty);
            return;
        }

        if (Phase is DirectorPhase.Warning or DirectorPhase.Horde)
        {
            BuildingInfo? nearest = City.Buildings
                .Where(b => !b.IsManor || Manor.Reached)
                .OrderBy(b => new Vector2(b.CenterX, b.BaseY).DistanceTo(Local.Position))
                .FirstOrDefault();
            if (nearest != null)
            {
                Vector2 spot = Manor.Reached && InYard(Local.Position) ? new Vector2(City.Manor.HouseX, City.Manor.HouseBaseY + 20) : new Vector2(nearest.DoorX == 0 ? nearest.CenterX : nearest.DoorX, nearest.BaseY + 14);
                Hud.SetGuide(spot - Local.Position, "SHELTER");
                return;
            }
        }

        if (!Manor.Reached)
        {
            Vector2 spot = new(City.Manor.GateX, City.Manor.FenceY + 30);
            Hud.SetGuide(spot - Local.Position, "MANOR");
            return;
        }

        Hud.SetGuide(null, string.Empty);
    }
}
