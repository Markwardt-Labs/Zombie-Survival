namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly HashSet<string> searchedSet = [];

    private Interaction? current;

    /// <summary>The door within reach of the local player when something else is the current interaction, so its open, brace and remove keys still work.</summary>
    private Interaction? nearbyDoor;

    private float searchProgress;

    private ZoneInfo? searchZone;

    private ContainerInfo? searchContainer;

    private bool searching;

    private Vector2 searchStart;

    /// <summary>Gets the words of what the local player can do right now, or null. They are drawn as an icon marker, and as text only with the action labels option.</summary>
    public string? PromptText => current?.Prompt;

    private static string ContainerKey(int zone, int container)
        => $"{zone}:{container}";

    private void UpdateInteraction(float dt)
    {
        if (UpdateAngling(dt))
        {
            return;
        }

        if (searching)
        {
            UpdateSearch(dt);
            return;
        }

        if (Local.Dead || Hud.AnyPanelOpen || transitioning)
        {
            current = null;
            return;
        }

        CheckManorReached();
        current = FindInteraction();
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
        else if (Input.IsActionJustPressed(GameInput.OpenDoor) && (current.Toggle ?? nearbyDoor?.Toggle) is { } toggle)
        {
            toggle();
        }
        else if (Input.IsActionJustPressed(GameInput.Brace) && (current.Brace ?? nearbyDoor?.Brace) is { } brace)
        {
            brace();
        }
        else if (Input.IsActionJustPressed(GameInput.Unbarricade) && (current.Remove ?? nearbyDoor?.Remove) is { } remove)
        {
            remove();
        }
    }

    private bool InManorZone(int zone)
    {
        ZoneInfo info = City.Zones[zone];
        return zone == City.Manor.YardZone || (info.IsRoom && City.Buildings[info.BuildingId].IsManor);
    }

    private ulong nextManorAsk;

    private void CheckManorReached()
    {
        if (!Manor.Reached && InManorZone(Local.Zone))
        {
            if (IsHost)
            {
                HostManorReached();
            }
            else if (Time.GetTicksMsec() >= nextManorAsk)
            {
                nextManorAsk = Time.GetTicksMsec() + 1000;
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
    }

    private Interaction? FindInteraction()
    {
        if (Local.IsHiding)
        {
            return new Interaction { Prompt = "E  Come out", Primary = LeaveShelter, Icon = ActionIcon.Hide, Anchor = SelfAnchor };
        }

        nearbyDoor = null;
        Vector2 position = Local.Position;
        ZoneInfo zone = City.Zones[Local.Zone];
        Interaction? found = FindInteractionAt(zone, position, out bool isDoor);
        if (Haul.HeldBy(Local.PeerId) is { } cart)
        {
            nearbyDoor = isDoor ? found : GateDoorInReach(zone, position);
            return PushInteraction(zone, position, cart, found);
        }

        if (isDoor)
        {
            return found;
        }

        Interaction? reachGate = GateDoorInReach(zone, position);
        if (found == null)
        {
            return reachGate ?? FullSpillInteraction(zone, position) ?? DryWaterInteraction(zone, position);
        }

        nearbyDoor ??= reachGate;
        return found;
    }

    /// <summary>Returns the interaction of a gate door that is within the generous door reach but not close enough to take priority over everything else, or null.</summary>
    private Interaction? GateDoorInReach(ZoneInfo zone, Vector2 position)
    {
        foreach (GateInfo gate in zone.Gates)
        {
            if (gate.HasDoor && !(gate.IsStairs && ContainerBlocksStairs(zone, position)) && DoorReach.InReach(zone, gate, position, Door(gate.DoorId).Braced) && GateInteraction(gate) is { } interaction)
            {
                return interaction;
            }
        }

        return null;
    }

    private Interaction? FindInteractionAt(ZoneInfo zone, Vector2 position, out bool isDoor)
    {
        Interaction? found = FindTargetAt(zone, position, out isDoor);
        Interaction? companion = InteractionPriority.CompanionWins(found != null) ? CompanionInteraction(zone, position) : null;
        return found ?? companion ?? (InteractionPriority.PetWins(found != null, companion != null) ? PetInteraction(zone, position) : null);
    }

    private Interaction? FindTargetAt(ZoneInfo zone, Vector2 position, out bool isDoor)
    {
        isDoor = false;
        foreach (GateInfo gate in zone.Gates)
        {
            if (!zone.NearGate(gate, position, gate.HasDoor && Door(gate.DoorId).Braced ? 36f : 0f))
            {
                continue;
            }

            if (gate.IsStairs && ContainerBlocksStairs(zone, position))
            {
                continue;
            }

            Interaction? interaction = GateInteraction(gate);
            if (interaction != null)
            {
                if (SpillUnderfoot(zone, position) is { } underfoot)
                {
                    return underfoot;
                }

                isDoor = gate.HasDoor;
                return CartAtGate(zone, gate, position, interaction, ref isDoor);
            }
        }

        if (OpenGroundInteraction(zone, position) is { } ground)
        {
            return ground;
        }

        if (!zone.IsRoom)
        {
            return null;
        }

        if (MemberInteraction(zone, position) is { } member)
        {
            return member;
        }

        if (SurvivorInteraction(zone, position) is { } survivor)
        {
            return survivor;
        }

        if (PlaceInteraction(zone, position) is { } place)
        {
            return place;
        }

        (Doorway? doorway, Interaction? door) = NearestDoorway(zone, position);
        foreach (PlacedProp prop in zone.Props)
        {
            if (prop.Special != 0)
            {
                Vector2 use = prop.UsePoint;
                if (Math.Abs(use.X - position.X) <= (prop.Def.Width / 2f) + 8 && Math.Abs(use.Y - position.Y) <= 16 && PointSeen(zone.Id, use))
                {
                    return PreferNearest(ManorInteraction((ManorSpecial)prop.Special, PropAnchor(prop)), doorway, door, position, out isDoor);
                }
            }
        }

        return PreferNearest(WithWater(ContainerInteraction(zone, position) ?? SecretInteraction(zone, position) ?? SceneInteraction(zone, position), zone, position), doorway, door, position, out isDoor);
    }

    /// <summary>Returns the target that owns the marker among the people, sites, finds and traps in reach: the nearest, and the more important action when they are about as near.</summary>
    private Interaction? OpenGroundInteraction(ZoneInfo zone, Vector2 position)
    {
        List<Interaction> found = [];
        List<InteractionCandidate> candidates = [];
        void Offer(Interaction? interaction, InteractionImportance importance)
        {
            if (interaction != null)
            {
                found.Add(interaction);
                candidates.Add(new InteractionCandidate(position.DistanceTo(interaction.Anchor.Foot), importance, interaction is { IsRefused: true, Secondary: null }));
            }
        }

        Offer(OpenCrewInteraction(zone, position), InteractionImportance.Stranger);
        Offer(StrangerInteraction(zone, position), InteractionImportance.Stranger);
        Offer(EventInteraction(zone, position), InteractionImportance.Event);
        Offer(EncounterInteraction(zone, position), InteractionImportance.Encounter);
        Offer(ContractInteraction(zone, position), InteractionImportance.Contract);
        Offer(ErrandInteraction(zone, position), InteractionImportance.Contract);
        Offer(NatureInteraction(zone, position), InteractionImportance.Nature);
        Offer(zone.IsRoom ? null : WaterInteraction(zone, position), InteractionImportance.Nature);
        Offer(CatchBoardInteraction(zone, position), InteractionImportance.Nature);
        Offer(TrashCanInteraction(zone, position), InteractionImportance.StreetSearch);
        Offer(StreetSearchInteraction(zone, position), InteractionImportance.StreetSearch);
        Offer(ShelterInteraction(zone), InteractionImportance.Shelter);
        Offer(RubbleInteraction(zone, position), InteractionImportance.Rubble);
        Offer(RouteInteraction(zone, position), InteractionImportance.Route);
        Offer(OutpostWorkInteraction(zone, position), InteractionImportance.Route);
        Offer(TradeSystemsInteraction(zone, position), InteractionImportance.TradeSystem);
        Offer(TrapInteraction(zone, position), InteractionImportance.Trap);
        Offer(CartInteraction(zone, position), InteractionImportance.Haul);
        Offer(PileInteraction(zone, position), InteractionImportance.Haul);
        Offer(StreetHazardInteraction(zone, position), InteractionImportance.Hazard);
        Offer(FeralInteraction(zone, position), InteractionImportance.Hazard);
        Offer(SpillInteraction(zone, position), InteractionImportance.Spill);
        Offer(PetStrayInteraction(zone, position), InteractionImportance.Pet);
        int index = InteractionPriority.Pick(candidates);
        return index < 0 ? null : found[index];
    }

    /// <summary>Returns the doorway of a room nearest to a point that is within reach and has something to offer, with its interaction.</summary>
    private (Doorway? Doorway, Interaction? Interaction) NearestDoorway(ZoneInfo zone, Vector2 position)
    {
        Doorway? best = null;
        Interaction? bestInteraction = null;
        float bestDistance = float.MaxValue;
        foreach (Doorway doorway in zone.Doorways)
        {
            if (!DoorReach.InReach(doorway, position, Door(doorway.DoorId).Braced))
            {
                continue;
            }

            float distance = DoorReach.Distance(doorway, position);
            if (distance < bestDistance && DoorwayInteraction(doorway) is { } interaction)
            {
                best = doorway;
                bestInteraction = interaction;
                bestDistance = distance;
            }
        }

        return (best, bestInteraction);
    }

    /// <summary>Chooses between another interaction and a door in reach: the nearer wins and a tie goes to the door. A door that loses stays reachable through <see cref="nearbyDoor"/>.</summary>
    private Interaction? PreferNearest(Interaction? other, Doorway? doorway, Interaction? door, Vector2 position, out bool isDoor)
    {
        isDoor = door != null && (other == null || DoorReach.Distance(doorway!, position) <= position.DistanceTo(other.Anchor.Foot));
        if (isDoor)
        {
            return door;
        }

        nearbyDoor = door;
        return other;
    }

    private Interaction ManorInteraction(ManorSpecial special, ActionAnchor anchor)
        => special switch
        {
            ManorSpecial.Stash => new Interaction { Prompt = "E  Open storage", Primary = Hud.OpenStash, Icon = ActionIcons.ForSpecial(special), Anchor = anchor },
            ManorSpecial.Ledger => new Interaction { Prompt = "E  Plan upgrades", Primary = Hud.OpenLedger, Icon = ActionIcons.ForSpecial(special), Anchor = anchor },
            ManorSpecial.Bed => new Interaction { Prompt = "E  Rest and save", Primary = Rest, Icon = ActionIcons.ForSpecial(special), Anchor = anchor },
            ManorSpecial.Workbench => new Interaction { Prompt = "E  Repair weapon (2 scrap)", Primary = RepairWeapon, Icon = ActionIcons.ForSpecial(special), Anchor = anchor },
            _ => new Interaction { Prompt = "E  Eat at the table (food and water from storage)", Primary = EatMeal, Icon = ActionIcons.ForSpecial(ManorSpecial.Kitchen), Anchor = anchor },
        };

    private void RepairGate()
    {
        if (!Local.Bag.Remove("planks", 4))
        {
            return;
        }

        BagChanged();
        PlayOwn("hammer");
        Local.StartWork(CrewTool.Hammer, BenchWorkSeconds);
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
        PlayOwn(SoundPicks.Open(container.Kind), 0.7f);
        (searchStance, float at) = SearchStanceRules.Of(zone, container);
        if (Math.Abs(at - Local.Position.X) > 4f)
        {
            Local.FaceRight(at > Local.Position.X);
        }
    }

    private SearchStance searchStance;

    /// <summary>Gets how the local player stands to what they are going through: the crouch for anything but a search of a container.</summary>
    public SearchStance SearchingStance => searching && searchContainer != null ? searchStance : SearchStance.Kneel;

    private void UpdateSearch(float dt)
    {
        bool cancel = Local.Dead || Local.Protected || Hud.AnyPanelOpen || Input.GetVector(GameInput.Left, GameInput.Right, GameInput.Up, GameInput.Down).LengthSquared() > 0.04f || Local.Position.DistanceTo(searchStart) > 3f;
        if (cancel)
        {
            if (holdAction != null)
            {
                Local.StopWork();
            }

            holdAction = null;
            searching = false;
            Local.Busy = false;
            Hud.SetSearch(null);
            return;
        }

        searchProgress += dt / (holdAction != null ? holdSeconds : 0.95f * Campaign.SearchMultiplier * SearchTimeFactor);
        Hud.SetSearch(searchProgress);
        if (searchProgress < 1f)
        {
            return;
        }

        searching = false;
        Local.Busy = false;
        Hud.SetSearch(null);
        if (holdAction != null)
        {
            Action done = holdAction;
            holdAction = null;
            done();
            return;
        }

        ZoneInfo zone = searchZone!;
        ContainerInfo container = searchContainer!;
        string key = ContainerKey(zone.Id, container.Id);
        if (searchedSet.Contains(key))
        {
            return;
        }

        GrantXp(SkillKind.Scavenging, SkillRules.SearchXp);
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
        if (!zone.IsRoom)
        {
            HostStreetSearch(peer, zone, containerId);
            return;
        }

        if (containerId < 0 || containerId >= zone.Containers.Count)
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
        List<(string Id, int Count)> loot = EventCacheLoot(zoneId, containerId, random, LootTable.Roll(random, VendingRules.LootKind(zone, container), building.Type, zone.District));
        loot = LockLoot(zone, container, building, random, loot);
        loot = HostSearchExtras(peer, zone, container, building, random, loot);
        loot = SafehouseCacheLoot(zoneId, containerId, loot);
        loot = Difficulty.Loot(loot, random);
        BroadcastSearched(zoneId, containerId);
        HostBreakMachine(zone, container);
        HostInformationRoll(peer, zone, container, building.Type);
        HostSearchTriggers(zone, container, peer);
        SendLoot(peer, loot);
    }

    private void MarkSearched(int zoneId, int containerId)
    {
        searchedSet.Add(ContainerKey(zoneId, containerId));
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
        if (!PutRodAwayFor(def))
        {
            return;
        }

        if (TryUseTradeItem(def, slot) || TryUseCookItem(def) || TryUseCombatItem(def, slot) || TryUseForageItem(def, slot) || TryUseGardenItem(def, slot) || TryUseSignalItem(def) || TryUseFieldItem(def, slot) || TryUseFourthItem(def, slot))
        {
            return;
        }

        if (def.IsWeapon)
        {
            Local.Bag.Equip(slot);
            PlayOwn("equip", 0.6f);
        }
        else if (def.IsTool)
        {
            ToggleFlashlight();
            return;
        }
        else if (def.IsUsable)
        {
            if (QuickHealRules.Wasted(def, Local.Health >= MaxHealthNow, Vitals.Bleeding, BodyWants(def.Id)))
            {
                return;
            }

            Local.Bag.TakeOne(slot);
            ApplyUseEffects(def.Id);
            int medicine = Skills.Level(SkillKind.Medicine);
            Local.Heal(def.Heal * Campaign.HealMultiplier * Illness.HealFactor * SkillRules.Heal(medicine) * GearRules.FoodHeal(def.Id, Local.Bag.CountOf, Campaign.HasProject(BaseProjects.ApothecaryShelf)) * (GearRules.IsHot(def.Id) ? SkillRules.HomeCook(Skills.Level(SkillKind.Crafting)) : 1f) * SpecialistEffects.MedicineHeal(HasSpecialist(Specialist.Scientist), def.Kind == ItemKind.Medicine));
            Local.Stamina = Math.Min(PlayerActor.MaxStamina, Local.Stamina + (def.Stamina * WeatherRules.StaminaUse(eventKind, def.Id)) + (def.Kind == ItemKind.Medicine ? SkillRules.MedicineStamina(medicine) : 0f));
            PlayOwn(UseSound(def), 0.6f);
            if (FieldUseLook.Using(def.Id, def.Kind) is var handled && handled != CrewTool.None)
            {
                Local.StartWork(handled, FieldUseLook.Seconds(handled), false);
            }

            if (ItemCatalogTenth.Ids.Contains(def.Id))
            {
                NoteFeat(FeatShareRules.TenthUsed);
            }

            if (def.Kind == ItemKind.Medicine)
            {
                GrantXp(SkillKind.Medicine, SkillRules.MedicineXp);
            }
        }
        else if (NoteCatalog.IsNote(def.Id))
        {
            ReadNote(slot);
            return;
        }
        else if (def.Kind == ItemKind.Gadget)
        {
            UseGadget(slot, def);
            return;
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
            PlayOwn("thud", 0.35f);
            BagChanged();
        }
    }

    /// <summary>Uses the best medicine in the bag.</summary>
    public void QuickHeal()
    {
        if (Local.Dead || Local.Health >= MaxHealthNow)
        {
            return;
        }

        int slot = QuickHealRules.Pick(Local.Bag.Slots);
        if (slot >= 0)
        {
            UseSlot(slot);
        }
    }

    // What the base table serves first, cooked food before tins.
    private static readonly string[] tableFood = ["stew", "meal", "venisonstew", "mushroomstew", "porridge", "potatosoup", "soup", "beans", "harborbeans", "bread", "crackers"];

    private static readonly string[] tableDrink = ["purified", "cleanwater", "treatedwater", "springwater", "water", "tea"];

    private void Rest()
    {
        Local.Health = MaxHealthNow;
        Local.Stamina = PlayerActor.MaxStamina;
        Survival.Sleep();
        Local.Pulse(TellPulse.Nap);
        PlayOwn("pickup");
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
            return;
        }

        if (!Manor.Upgrades.Contains(ManorUpgrade.Workshop) && !Campaign.HasProject(BaseProjects.Workbench))
        {
            return;
        }

        if (weapon.Durability >= ModRules.MaxDurability(weapon))
        {
            return;
        }

        if (!Local.Bag.Remove("scrap", FieldRules.BenchScrap(HasRepairRack)))
        {
            return;
        }

        Local.Bag.RepairHeld();
        PlayOwn("hammer");
        Local.StartWork(CrewTool.Hammer, BenchWorkSeconds);
        BagChanged();
    }

    private void EatMeal()
    {
        int wants = TableRules.Wants(Local.Health < MaxHealthNow, Survival.Food, Survival.Water);
        if (wants == 0)
        {
            return;
        }

        PlayOwn("ladlestir", 0.6f);
        SendManorAction("eat", string.Empty, wants);
    }

    /// <summary>Moves items from the local bag into the manor stash.</summary>
    public void ManorDeposit(string id, int count)
    {
        int moved = Math.Min(Local.Bag.CountStorable(id), count);
        if (moved <= 0 || !Local.Bag.RemoveStorable(id, moved))
        {
            return;
        }

        BagChanged();
        Local.StartWork(CrewTool.None, 0.7f);
        SendManorAction("deposit", id, moved);
    }

    /// <summary>Asks for items from the manor stash.</summary>
    public void ManorTake(string id, int count)
    {
        int fits = ItemCatalog.Exists(id) ? Math.Min(count, Local.Bag.RoomFor(id)) : 0;
        if (fits <= 0)
        {
            NoteBagFull("It stays in storage");
            return;
        }

        SendManorAction("take", id, fits);
    }

    /// <summary>Asks to build an upgrade.</summary>
    public void ManorBuy(ManorUpgrade upgrade)
    {
        Local.StartWork(CrewTool.Hammer, BenchWorkSeconds);
        SendManorAction("buy", upgrade.ToString(), 0);
    }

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
                    BroadcastSound("hammer", City.Manor.YardZone, new Vector2(City.Manor.YardGateX, City.Manor.FenceY));
                }

                break;
            case "repair_gate":
                Manor.GateHealth = Manor.MaxGateHealth * 0.6f;
                BroadcastManor();
                break;
            case "eat":
                HostTableMeal(peer, count);
                break;
            case "rest":
                SaveGame();
                break;
        }
    }

    // Takes out of storage only what the eater wants, a dish, a drink or both, and gives them what is on the table.
    private void HostTableMeal(int peer, int wants)
    {
        string? food = (wants & TableRules.Dish) != 0 ? tableFood.FirstOrDefault(id => Manor.Take(id, 1) > 0) : null;
        string? drink = (wants & TableRules.Drink) != 0 ? tableDrink.FirstOrDefault(id => Manor.Take(id, 1) > 0) : null;
        if (food != null)
        {
            SendGrantHeal(peer, 45f);
        }

        if (peer == Multiplayer.GetUniqueId())
        {
            ServeTable(food, drink);
        }
        else
        {
            RpcId(peer, nameof(RpcServeTable), food ?? string.Empty, drink ?? string.Empty);
        }

        BroadcastManor();
    }

    private void ServeTable(string? food, string? drink)
    {
        // The hands hold only what the storage could give: a plate, or just a cup.
        if (!string.IsNullOrEmpty(food))
        {
            Local.StartWork(CrewTool.Plate, FieldUseLook.EatSeconds * 2f, false);
        }
        else if (!string.IsNullOrEmpty(drink))
        {
            Local.StartWork(CrewTool.Bottle, FieldUseLook.EatSeconds * 2f, false);
        }
        else
        {
            LocalSay("Nothing on the table.");
        }

        foreach (string id in new[] { food, drink }.OfType<string>().Where(ItemCatalog.Exists))
        {
            Survival.Consume(NutritionRules.Of(id), GearRules.IsHot(id));
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcServeTable(string food, string drink)
    {
        if (built && !IsHost)
        {
            ServeTable(food, drink);
        }
    }

    private void SendGrant(int peer, string id, int count)
        => SendLoot(peer, [(id, count)]);

    private void SendGrantHeal(int peer, float amount)
    {
        if (peer == Multiplayer.GetUniqueId())
        {
            Local.Heal(amount);
        }
        else
        {
            RpcId(peer, nameof(RpcHeal), amount);
        }
    }

    private void UpdateHud()
    {
        Hud.SetHealth(Local.Health);
        UpdateCompass();
        UpdateSkills((float)GetProcessDeltaTime());
        UpdateProgress((float)GetProcessDeltaTime());
        UpdateActionMarker((float)GetProcessDeltaTime());
        UpdateDiscovery((float)GetProcessDeltaTime());
        UpdateRequests((float)GetProcessDeltaTime());
        UpdateStory((float)GetProcessDeltaTime());
        if (IsHost)
        {
            HostCampaignTick((float)GetProcessDeltaTime());
        }
        Hud.SetRoster(Players.Values.Where(p => !p.IsLocal).Select(p => (p.DisplayName, p.Health, p.Dead)).ToList());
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
