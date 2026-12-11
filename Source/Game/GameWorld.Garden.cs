namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, PlanterNode> planterNodes = [];

    private float gardenClock;

    private float gardenViewTimer;

    private int gardenViewZone = -1;

    private bool gardenDirty;

    private float trampleClock;

    // When a box that was stood upright can be kicked over again, by box number (host only).
    private readonly Dictionary<int, double> steadyUntil = [];

    /// <summary>Gets the planter boxes of the city and what grows in them.</summary>
    public GardenState Garden { get; } = new();

    private Interaction? PlanterInteraction(ZoneInfo zone, Vector2 position)
    {
        Planter? planter = NearestPlanter(zone.Id, position);
        if (planter == null)
        {
            return null;
        }

        int id = planter.Id;
        ActionAnchor anchor = new(planter.Position, 22f);
        if (planter.Knocked)
        {
            string take = planter.Crop == GardenCrop.None ? "R  Pick up the box" : "R  Pick up the box and leave the crop";
            return new Interaction { Prompt = "E  Stand the box upright", Primary = () => RightPlanter(id), Icon = ActionIcon.Use, Anchor = anchor, SecondaryPrompt = take, Secondary = () => TakePlanter(id), SecondaryIcon = ActionIcon.Take };
        }

        if (planter.Crop == GardenCrop.None)
        {
            Interaction take = new() { Prompt = "E  Pick up the planter box", Primary = () => TakePlanter(id), Icon = ActionIcon.Take, Anchor = anchor };
            return SeedSlot() is { } slot
                ? new Interaction { Prompt = $"E  Sow {GardenRules.Name(GardenRules.CropOf(Local.Bag.Slots[slot]!.Id))}", Primary = () => SowPlanter(id, slot), Icon = ActionIcon.Use, Anchor = anchor, SecondaryPrompt = "R  Pick up the box", Secondary = () => TakePlanter(id), SecondaryIcon = ActionIcon.Take }
                : take;
        }

        string name = GardenRules.Name(planter.Crop);
        if (planter.Ripe)
        {
            return new Interaction { Prompt = $"E  Harvest the {name}", Primary = () => HarvestPlanter(id), Icon = ActionIcon.Take, Anchor = anchor };
        }

        Action clear = () => BeginHold(() => SendGarden("clear", id, string.Empty, Vector2.Zero), 1.6f, CrewTool.Shovel);
        if (planter.Thirsty && WaterSlot() != null)
        {
            return new Interaction { Prompt = $"E  Water the {name}", Primary = () => WaterPlanter(id), Icon = ActionIcon.Use, Anchor = anchor, SecondaryPrompt = "R  Dig it up", Secondary = clear, SecondaryIcon = ActionIcon.Smash };
        }

        if (!planter.Wet)
        {
            return new Interaction { Prompt = "Dry soil. It wants a bottle of water, or rain", Primary = static () => { }, Icon = ActionIcon.Use, Anchor = anchor, IsRefused = true, SecondaryPrompt = "R  Dig it up", Secondary = clear, SecondaryIcon = ActionIcon.Smash };
        }

        return new Interaction { Prompt = $"E  Look over the {name}", Primary = () => LocalSay(GardenRules.Remark(planter.Crop, planter.Stage)), Icon = ActionIcon.Read, Anchor = anchor, SecondaryPrompt = "R  Dig it up", Secondary = clear, SecondaryIcon = ActionIcon.Smash };
    }

    private Planter? NearestPlanter(int zone, Vector2 position)
        => Garden.Planters.Where(p => p.Zone == zone && p.Reaches(position)).MinBy(p => p.Position.DistanceSquaredTo(position));

    private int? SeedSlot()
    {
        int slot = Array.FindIndex(Local.Bag.Slots, s => s != null && GardenRules.CropOf(s.Id) != GardenCrop.None);
        return slot < 0 ? null : slot;
    }

    private string? WaterSlot()
        => GardenRules.Waters.FirstOrDefault(w => Local.Bag.CountOf(w) > 0);

    // The number key of a box sets it down; of a seed packet, sows the box in reach.
    private bool TryUseGardenItem(ItemDef def, int slot)
    {
        GardenCrop crop = GardenRules.CropOf(def.Id);
        if (def.Id != ItemCatalogGarden.Box && crop == GardenCrop.None)
        {
            return false;
        }

        if (Local.Busy || Local.IsHiding || searching)
        {
            return true;
        }

        if (crop != GardenCrop.None)
        {
            // The nearest box that can take seed: a sown one beside it must not stand in the way.
            if (Garden.Planters.Where(p => p.Zone == Local.Zone && p.Crop == GardenCrop.None && !p.Knocked && p.Reaches(Local.Position)).MinBy(p => p.Position.DistanceSquaredTo(Local.Position)) is { } planter)
            {
                SowPlanter(planter.Id, slot);
            }
            else
            {
                LocalSay("Seed wants soil: an empty planter box under the sky.");
            }

            return true;
        }

        ZoneInfo zone = City.Zones[Local.Zone];
        if (!GardenRules.CanSetIn(zone.Kind))
        {
            LocalSay("Nothing would grow in here. It needs the sky.");
        }
        else if (Garden.CountOf(Local.DisplayName) >= GardenRules.MaxPerPlayer)
        {
            LocalSay($"{GardenRules.MaxPerPlayer} boxes are as many as I can look after.");
        }
        else if (PlanterSpot(zone, Local.Position, Local.FacingRight) is not { } spot)
        {
            LocalSay("No room for it here.");
        }
        else
        {
            Local.Bag.TakeOne(slot);
            BagChanged();
            PlayOwn("thud", 0.6f);
            Local.StartWork(CrewTool.Coil, FieldUseLook.SetSeconds);
            SendGarden("place", 0, ItemCatalogGarden.Box, spot);
        }

        return true;
    }

    // Where a box set down by someone at a point would stand: ahead of them, or at their feet, clear of doors, scenery and other boxes.
    private Vector2? PlanterSpot(ZoneInfo zone, Vector2 position, bool facingRight)
    {
        float side = facingRight ? 1f : -1f;
        foreach (float ahead in new[] { GardenRules.SetAhead, -GardenRules.SetAhead, 0f })
        {
            Vector2 spot = new(MathF.Round(position.X + (side * ahead)), MathF.Round(position.Y));
            if (PlanterFits(zone, spot))
            {
                return spot;
            }
        }

        return null;
    }

    private bool PlanterFits(ZoneInfo zone, Vector2 spot)
        => Garden.Apart(zone.Id, spot)
            && zone.CanStand(spot) && zone.CanStand(spot + new Vector2(-16f, 0f)) && zone.CanStand(spot + new Vector2(16f, 0f))
            && !zone.Gates.Any(g => zone.NearGate(g, spot, 8f))
            && !eventSites.Any(s => s.Zone == zone.Id && s.Position.DistanceTo(spot) < GardenRules.Spacing)
            && !SitesIn(zone.Id).Any(s => Math.Abs(s.Position.X - spot.X) < s.HalfWidth + 20f && Math.Abs(s.Position.Y - spot.Y) < 20f)
            && !Requests.Works.Any(w => w.Zone == zone.Id && w.Point.DistanceTo(spot) < GardenRules.Spacing)
            && !OutpostWorkGround().Any(s => s.Zone == zone.Id && s.Position.DistanceTo(spot) < GardenRules.Spacing)
            && !Requests.Active.SelectMany(r => r.Spots).Any(s => !s.Done && s.Zone == zone.Id && s.Point.DistanceTo(spot) < GardenRules.Spacing);

    private void SowPlanter(int id, int slot)
    {
        if (Local.Busy || Local.Bag.Slots[slot] is not { } stack || GardenRules.CropOf(stack.Id) == GardenCrop.None || Garden.Find(id) is not { Crop: GardenCrop.None, Knocked: false })
        {
            return;
        }

        string seed = stack.Id;
        BeginHold(() => FinishSow(id, seed), GardenRules.SowSeconds, CrewTool.SeedPacket);
        PlayOwn("rustle", 0.6f);
    }

    private void FinishSow(int id, string seed)
    {
        if (Garden.Find(id) is not { Crop: GardenCrop.None, Knocked: false } || !Local.Bag.Remove(seed, 1))
        {
            return;
        }

        BagChanged();
        SendGarden("sow", id, seed, Vector2.Zero);
    }

    private void WaterPlanter(int id)
    {
        if (Local.Busy || WaterSlot() == null)
        {
            return;
        }

        PlayOwn("pour", 0.7f);
        BeginHold(() => FinishWater(id), GardenRules.WaterPourSeconds, CrewTool.WateringCan);
    }

    private void FinishWater(int id)
    {
        if (Garden.Find(id) is not { Thirsty: true } || WaterSlot() is not { } water || !Local.Bag.Remove(water, 1))
        {
            return;
        }

        BagChanged();
        SendGarden("water", id, water, Vector2.Zero);
    }

    private void HarvestPlanter(int id)
        => BeginHold(
            () =>
            {
                PlayOwn("rustle", 0.8f);
                GrantXp(SkillKind.Scavenging, 6);
                SendGarden("harvest", id, string.Empty, Vector2.Zero);
            },
            GardenRules.HarvestSeconds * SearchTimeFactor,
            FieldUseLook.Picking);

    private void RightPlanter(int id)
    {
        if (!Local.Busy)
        {
            BeginHold(() => SendGarden("right", id, string.Empty, Vector2.Zero), GardenRules.UprightSeconds, CrewTool.Shovel, "rustle");
        }
    }

    private void TakePlanter(int id)
    {
        if (!Local.Busy)
        {
            Local.StartWork(CrewTool.Coil, FieldUseLook.SetSeconds);
            SendGarden("take", id, string.Empty, Vector2.Zero);
        }
    }

    private void SendGarden(string action, int id, string item, Vector2 point)
    {
        if (IsHost)
        {
            HostGardenAct(Local.PeerId, action, id, item, point);
        }
        else
        {
            RpcId(1, nameof(RpcGardenAct), action, id, item, point);
        }
    }

    // The sender has already paid for what they put into a box, so a refusal gives it back.
    private void HostGardenAct(int peer, string action, int id, string item, Vector2 point)
    {
        PlayerActor? player = GetPlayer(peer);
        bool paid = (action == "place" && item == ItemCatalogGarden.Box) || (action == "sow" && GardenRules.CropOf(item) != GardenCrop.None) || (action == "water" && GardenRules.Waters.Contains(item));
        if (player == null)
        {
            return;
        }

        if (player.Dead)
        {
            // They fell before the word of it arrived, so what they paid with goes back to them.
            if (paid)
            {
                SendGrant(peer, item, 1);
            }

            return;
        }

        ZoneInfo zone = City.Zones[player.Zone];
        Planter? planter = Garden.Find(id);
        bool near = planter != null && planter.Zone == player.Zone && planter.Position.DistanceTo(player.Position) < GardenRules.ReachX + 50f;
        bool done = false;
        switch (action)
        {
            case "place" when paid && GardenRules.CanSetIn(zone.Kind) && point.DistanceTo(player.Position) < 60f && PlanterFits(zone, point):
                done = Garden.Place(zone.Id, point, player.DisplayName) != null;
                break;
            case "sow" when paid && near:
                done = Garden.Sow(id, GardenRules.CropOf(item));
                break;
            case "water" when paid && near:
                done = Garden.Water(id);
                break;
            case "harvest" when near && planter!.Ripe:
                int harvests = planter.Harvests;
                GardenCrop crop = Garden.Reap(id);
                SendLoot(peer, GardenRules.Harvest(SeededRandom.From(Seed, 8600 + id, harvests), crop, SkillsOf(peer).Level(SkillKind.Scavenging)));
                Forage.Gathered++;
                CountLiving("harvests");
                done = true;
                break;
            case "clear" when near && planter!.Crop != GardenCrop.None && !planter.Ripe && !planter.Knocked:
                planter.Crop = GardenCrop.None;
                planter.Grown = 0f;
                done = true;
                break;
            case "right" when near && planter!.Knocked:
                done = Garden.Right(id);
                steadyUntil[id] = playTime + GardenRules.SteadySeconds;
                break;
            case "take" when near && (planter!.Crop == GardenCrop.None || planter.Knocked):
                done = Garden.Remove(id);
                if (done)
                {
                    SendGrant(peer, ItemCatalogGarden.Box, 1);
                }

                break;
        }

        if (done)
        {
            if (action is "place" or "sow" or "water" or "right")
            {
                BroadcastSound(action == "water" ? "splash" : "rustle", player.Zone, planter?.Position ?? point);
            }

            BroadcastGarden();
        }
        else if (paid)
        {
            SendGrant(peer, item, 1);
        }
    }

    private void BroadcastGarden()
    {
        gardenDirty = true;
        if (HasPeers)
        {
            Rpc(nameof(RpcGardenState), JsonSerializer.Serialize(Garden.ToData()));
        }
    }

    // The dead after somebody go straight through a box in their way and kick it over (host only).
    private void HostTrampleTick(float dt)
    {
        trampleClock += dt;
        if (trampleClock < 0.2f)
        {
            return;
        }

        trampleClock = 0f;
        bool changed = false;
        foreach (Planter planter in Garden.Planters)
        {
            if (!planter.Knocked
                && !(steadyUntil.TryGetValue(planter.Id, out double until) && playTime < until)
                && ZombiesInZone(planter.Zone).Any(z => GardenRules.Tramples(planter.Position, z.Position, z.State, z.Horde)))
            {
                changed |= Garden.Knock(planter.Id);
                BroadcastSound("thud", planter.Zone, planter.Position);
            }
        }

        if (changed)
        {
            BroadcastGarden();
        }
    }

    // The soil dries and the crops grow once a second; everyone is told only when a box looks or reads differently.
    private void HostGardenTick(float dt)
    {
        HostTrampleTick(dt);
        gardenClock += dt;
        if (gardenClock < 1f)
        {
            return;
        }

        float passed = gardenClock;
        gardenClock = 0f;
        if (Garden.Tick(passed, WorldEventPlan.Rains(ActiveEvent)))
        {
            BroadcastGarden();
        }
    }

    // Keeps the boxes of the local zone drawn and shows what anyone's hands are doing at them.
    private void UpdateGarden(float dt)
    {
        TendPlanterNodes();
        gardenViewTimer -= dt;
        if (gardenViewTimer > 0f && gardenViewZone == Local.Zone && !gardenDirty)
        {
            return;
        }

        gardenViewTimer = 1f;
        gardenViewZone = Local.Zone;
        gardenDirty = false;
        foreach (int id in planterNodes.Keys.ToList())
        {
            if (Garden.Find(id) == null || !GodotObject.IsInstanceValid(planterNodes[id]))
            {
                planterNodes.Remove(id, out PlanterNode? gone);
                if (GodotObject.IsInstanceValid(gone))
                {
                    gone!.QueueFree();
                }
            }
        }

        foreach (Planter planter in Garden.Planters.Where(p => p.Zone == Local.Zone))
        {
            if (!planterNodes.TryGetValue(planter.Id, out PlanterNode? node))
            {
                node = new PlanterNode(planter);
                planterNodes[planter.Id] = node;
                EntityParent(planter.Zone).AddChild(node);
            }

            node.Refresh(planter);
        }
    }

    private void TendPlanterNodes()
    {
        foreach (PlanterNode node in planterNodes.Values.Where(GodotObject.IsInstanceValid))
        {
            if (Garden.Find(node.Id) is not { } planter || planter.Zone != Local.Zone)
            {
                continue;
            }

            bool pouring = false;
            bool sowing = false;
            bool picking = false;
            foreach (PlayerActor player in Players.Values)
            {
                if (player.Zone == planter.Zone && planter.Reaches(player.Position))
                {
                    pouring |= player.WorkTool == CrewTool.WateringCan;
                    sowing |= player.WorkTool == CrewTool.SeedPacket;
                    picking |= player.WorkTool == CrewTool.Basket;
                }
            }

            node.Tend(pouring, sowing, picking);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcGardenAct(string action, int id, string item, Vector2 point)
    {
        if (IsHost && built)
        {
            HostGardenAct(Multiplayer.GetRemoteSenderId(), action, id, item, point);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcGardenState(string json)
    {
        if (!built || IsHost)
        {
            return;
        }

        GardenData? data = JsonSerializer.Deserialize<GardenData>(json);
        if (data != null)
        {
            Garden.Load(data, City.Zones.Count);
            gardenDirty = true;
        }
    }
}
