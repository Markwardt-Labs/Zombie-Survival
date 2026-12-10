namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, ForageNode> forageNodes = [];

    private readonly Dictionary<int, SnareNode> snareNodes = [];

    private Dictionary<int, List<ForageSite>> sitesByZone = [];

    private float forageTimer;

    private int forageZone = -1;

    private bool forageDirty;

    private float stormSeconds;

    private int castCount;

    private int hostCasts;

    private ForageSite? fishingSite;

    private FishingRig? fishingRig;

    private readonly Dictionary<int, FishingRig> peerRigs = [];

    private readonly HashSet<int> luredPeers = [];

    /// <summary>Gets what has changed at the foraging places: plants picked, wrecks stripped, water in the barrels and the snares out.</summary>
    public ForageState Forage { get; } = new();

    /// <summary>Gets every foraging place of the city.</summary>
    public IReadOnlyList<ForageSite> ForageSites { get; private set; } = [];

    private void InitForaging()
    {
        using (StartupTrace.Begin("ForagePlan"))
        {
            ForageSites = ForagePlan.Plan(City, Seed);
        }

        sitesByZone = ForageSites.GroupBy(s => s.Zone).ToDictionary(g => g.Key, g => g.ToList());
        using (StartupTrace.Begin("forage blocks"))
        {
            foreach ((int zone, List<ForageSite> sites) in sitesByZone)
            {
                SetWorldBlocks($"forage:{zone}", zone, sites.Select(ForageRules.Block).OfType<Rect2>().ToList());
            }
        }
    }

    /// <summary>Returns the foraging places of a zone.</summary>
    public IReadOnlyList<ForageSite> SitesIn(int zone)
        => sitesByZone.TryGetValue(zone, out List<ForageSite>? list) ? list : [];

    /// <summary>Returns the counters of the fish caught and the places gathered, which the achievements are measured against.</summary>
    public (int Fish, int Gathered, int Dogs) NatureStats()
        => (Forage.Fish, Forage.Gathered, Dogs.EverAdopted);

    private bool HasPryTool()
        => Local.Bag.Slots.Any(s => s != null && ForageRules.IsPryTool(s.Id));

    private bool HandsCovered()
        => Local.Bag.CountOf("workgloves") > 0 || Local.Bag.CountOf("cloth") > 0;

    private Interaction? NatureInteraction(ZoneInfo zone, Vector2 position)
        => StrayInteraction(zone, position) ?? SnareInteraction(zone, position) ?? PlanterInteraction(zone, position) ?? ForageInteraction(zone, position);

    private Interaction? ForageInteraction(ZoneInfo zone, Vector2 position)
    {
        foreach (ForageSite site in SitesIn(zone.Id))
        {
            if (!site.Reaches(position))
            {
                continue;
            }

            switch (site.Kind)
            {
                case ForageKind.Pond:
                    return Local.Bag.CountOf(ItemCatalogForage.Rod) > 0
                        ? new Interaction { Prompt = "E  Fish (hold, until something bites)", Primary = () => BeginFishing(site), Icon = ActionIcon.Take, Anchor = new ActionAnchor(site.Position, 6f) }
                        : new Interaction { Prompt = "Still water. A fishing rod would catch something", Primary = () => PlaySound("click", Local.Position, Local.Zone, 0.5f), Icon = ActionIcon.Take, Anchor = new ActionAnchor(site.Position, 6f), IsRefused = true };
                case ForageKind.Plant when Forage.PlantReady(site.Id, PlayedSeconds):
                    string verb = site.Plant switch
                    {
                        PlantKind.Berries => "Pick berries",
                        PlantKind.Herbs => "Gather herbs",
                        PlantKind.Onions => "Pull wild onions",
                        PlantKind.Apples => "Pick apples",
                        PlantKind.Pumpkins => "Cut a pumpkin",
                        PlantKind.Tomatoes => "Pick tomatoes",
                        PlantKind.Sweetcorn => "Cut sweetcorn",
                        PlantKind.Grapes => "Pick grapes",
                        PlantKind.Nettles => HandsCovered() ? "Cut nettles" : "Cut nettles (they sting bare hands)",
                        _ => "Gather mushrooms",
                    };
                    return new Interaction { Prompt = $"E  {verb}", Primary = () => BeginHold(() => FinishPlant(site), ForageRules.PickSeconds * SearchTimeFactor, FieldUseLook.Picking), Icon = ActionIcon.Take, Anchor = new ActionAnchor(site.Position, 20f) };
                case ForageKind.Barrel when Forage.Water(site.Id) > 0:
                    return new Interaction { Prompt = $"E  Collect rain water ({Forage.Water(site.Id)})", Primary = () => BeginHold(() => FinishBarrel(site), 1.2f, FieldUseLook.Drawing), Icon = ActionIcon.Take, Anchor = new ActionAnchor(site.Position, 30f) };
                case ForageKind.Wreck when !Forage.IsStripped(site.Id):
                    return WreckInteraction(zone, position, site);
            }
        }

        return null;
    }

    private Interaction WreckInteraction(ZoneInfo zone, Vector2 position, ForageSite site)
    {
        bool pry = HasPryTool();
        string verb = pry ? "Strip the wreck (crowbar, quick)" : "Strip the wreck for scrap (slow without a crowbar)";
        float seconds = ForageRules.StripTime(pry) * SearchTimeFactor;
        Action strip = () => BeginHold(() => FinishWreck(site), seconds, FieldUseLook.Prying(pry));
        Interaction? search = StreetSearchInteraction(zone, position);
        if (search != null)
        {
            return search with { SecondaryPrompt = $"R  {verb}", Secondary = strip, SecondaryIcon = ActionIcon.Smash };
        }

        return new Interaction { Prompt = $"E  {verb}", Primary = strip, Icon = ActionIcon.Smash, Anchor = new ActionAnchor(site.Position, 30f) };
    }

    private Interaction? SnareInteraction(ZoneInfo zone, Vector2 position)
    {
        foreach (Snare snare in Forage.Snares)
        {
            if (snare.Zone != zone.Id || snare.Owner != Local.DisplayName || Math.Abs(snare.Position.X - position.X) > ForageRules.SnareReach || Math.Abs(snare.Position.Y - position.Y) > 20f)
            {
                continue;
            }

            int id = snare.Id;
            return new Interaction { Prompt = "E  Check the snare", Primary = () => BeginHold(() => SendForage("snare_check", id, Vector2.Zero), 1.4f, CrewTool.Coil), SecondaryPrompt = "R  Take the snare back", Secondary = () => SendForage("snare_take", id, Vector2.Zero), Icon = ActionIcon.Search, SecondaryIcon = ActionIcon.Take, Anchor = new ActionAnchor(snare.Position, 10f) };
        }

        return null;
    }

    private void BeginFishing(ForageSite site)
    {
        bool lure = Local.Bag.CountOf(ItemCatalogHarvest.Lure) > 0;
        float wait = ForageRules.BiteWait(SeededRandom.From(Seed, 8100 + site.Id, castCount++), WorldEventPlan.Rains(eventKind), lure);
        fishingSite = site;
        float x = Math.Clamp(Local.Position.X + (Local.FacingRight ? 30f : -30f), site.Position.X - 30f, site.Position.X + 30f);
        fishingRig?.QueueFree();
        fishingRig = new FishingRig(new Vector2(x, site.Position.Y - 8f), lure);
        EntityParent(Local.Zone).AddChild(fishingRig);
        PlayOwn("splash", 0.5f);
        SendForage("cast", site.Id, new Vector2(lure ? 1f : 0f, 0f));
        Local.StartWork(CrewTool.Rod, wait + 0.3f, false);
        BeginHold(() => FinishFishing(site), wait);
    }

    private void FinishFishing(ForageSite site)
    {
        fishingSite = null;
        fishingRig?.QueueFree();
        fishingRig = null;
        Local.StopWork();
        PlayOwn("splash", 0.8f);
        GrantXp(SkillKind.Scavenging, 6);
        SendForage("fish", site.Id, new Vector2(Local.Bag.CountOf(ItemCatalogHarvest.Lure) > 0 ? 1f : 0f, 0f));
    }

    /// <summary>Gets how many other players' fishing lines lie in the water of the shown zone, for tests and automated runs.</summary>
    public int PeerFishingLines => peerRigs.Count;

    // The others see a fisher's line too: a player of this zone who holds out a rod beside a pond has a bobber on the water in front of them.
    private void TendPeerRigs()
    {
        List<int> fishing = [];
        foreach (PlayerActor player in Players.Values)
        {
            if (player.IsLocal || player.Zone != Local.Zone || player.Dead || player.WorkTool != CrewTool.Rod)
            {
                continue;
            }

            ForageSite? pond = SitesIn(player.Zone).FirstOrDefault(s => s.Kind == ForageKind.Pond && NearSite(s, player));
            if (pond == null)
            {
                continue;
            }

            fishing.Add(player.PeerId);
            if (!peerRigs.TryGetValue(player.PeerId, out FishingRig? rig) || !GodotObject.IsInstanceValid(rig))
            {
                float x = Math.Clamp(player.Position.X + (player.FacingRight ? 30f : -30f), pond.Position.X - 30f, pond.Position.X + 30f);
                rig = new FishingRig(new Vector2(x, pond.Position.Y - 8f)) { Name = $"FishingRig{player.PeerId}" };
                peerRigs[player.PeerId] = rig;
                EntityParent(player.Zone).AddChild(rig);
            }

            rig.RodTip = player.RodTip;
            rig.Lured = luredPeers.Contains(player.PeerId);
        }

        foreach (int peer in peerRigs.Keys.Except(fishing).ToList())
        {
            if (GodotObject.IsInstanceValid(peerRigs[peer]))
            {
                peerRigs[peer].QueueFree();
            }

            peerRigs.Remove(peer);
        }
    }

    private void FinishPlant(ForageSite site)
    {
        PlayOwn("rustle", 0.7f);
        if (site.Plant == PlantKind.Nettles && !HandsCovered() && Local.Health > ForageRules.NettleSting)
        {
            Local.Hurt(ForageRules.NettleSting, 0f);
        }

        GrantXp(SkillKind.Scavenging, 4);
        SendForage("plant", site.Id, Vector2.Zero);
    }

    private void FinishWreck(ForageSite site)
    {
        PlayOwn("hammer", 0.8f);
        GrantXp(SkillKind.Scavenging, 8);
        SendForage("scrap", site.Id, Vector2.Zero);
    }

    private void FinishBarrel(ForageSite site)
    {
        PlayOwn("splash", 0.5f);
        SendForage("barrel", site.Id, Vector2.Zero);
    }

    // Uses a snare from the bag: sets it at the player's feet if they stand at the edge of a street.
    private bool TryUseForageItem(ItemDef def, int slot)
    {
        if (def.Id != ItemCatalogForage.Snare)
        {
            return false;
        }

        if (Local.Busy || Local.IsHiding || searching)
        {
            return true;
        }

        ZoneInfo zone = City.Zones[Local.Zone];
        if (Forage.SnaresOf(Local.DisplayName) >= ForageRules.MaxSnares)
        {
            return true;
        }

        if (!ForageRules.CanSet(zone.Kind, Local.Position.Y, Forage.Snares.Where(s => s.Zone == zone.Id).Select(s => s.Position), Local.Position))
        {
            return true;
        }

        Local.Bag.TakeOne(slot);
        BagChanged();
        PlayOwn("twang", 0.7f);
        Local.StartWork(CrewTool.Coil, FieldUseLook.SetSeconds);
        SendForage("snare_set", 0, Local.Position);
        return true;
    }

    private void SendForage(string action, int id, Vector2 point)
    {
        if (IsHost)
        {
            HostForageAct(Local.PeerId, action, id, point);
        }
        else
        {
            RpcId(1, nameof(RpcForageAct), action, id, point);
        }
    }

    private bool NearSite(ForageSite site, PlayerActor player)
        => site.Zone == player.Zone && Math.Abs(player.Position.X - site.Position.X) <= site.HalfWidth + 40f && Math.Abs(player.Position.Y - site.Position.Y) <= 50f;

    private void HostForageAct(int peer, string action, int id, Vector2 point)
    {
        PlayerActor? player = GetPlayer(peer);
        if (player == null || player.Dead)
        {
            return;
        }

        double now = PlayedSeconds;
        int scavenging = SkillsOf(peer).Level(SkillKind.Scavenging);
        ForageSite? site = ForageSites.FirstOrDefault(s => s.Id == id);
        List<(string Id, int Count)>? loot = null;
        switch (action)
        {
            case "cast":
                BroadcastLure(peer, point.X > 0f);
                return;
            case "fish" when site is { Kind: ForageKind.Pond } && NearSite(site, player):
                FishCatch caught = ForageRules.RollCatch(SeededRandom.From(Seed, 8400 + site.Id, hostCasts++), site.District, scavenging, IsNightNow, WorldEventPlan.Rains(ActiveEvent), point.X > 0f);
                loot = [(caught.Item, caught.Count)];
                BroadcastCatch(site.Id, caught.Look, player.Position.X);
                if (caught.IsFish)
                {
                    Forage.Fish++;
                }

                break;
            case "plant" when site is { Kind: ForageKind.Plant } && NearSite(site, player) && Forage.Pick(site.Id, now):
                SeededRandom random = SeededRandom.From(Seed, 8450 + site.Id, Forage.Gathered);
                loot = Difficulty.Loot(ForageRules.RollPlant(random, site.Plant, scavenging), random);
                break;
            case "scrap" when site is { Kind: ForageKind.Wreck } && NearSite(site, player) && Forage.Strip(site.Id):
                SeededRandom scrapRandom = SeededRandom.From(Seed, 8470 + site.Id);
                loot = ForageRules.RollWreck(scrapRandom);
                break;
            case "barrel" when site is { Kind: ForageKind.Barrel } && NearSite(site, player):
                int units = Forage.Draw(site.Id);
                if (units > 0)
                {
                    loot = [(ForageRules.WaterItem(Campaign.HasProject(BaseProjects.Purifier)), units)];
                }

                break;
            case "snare_set":
                ZoneInfo zone = City.Zones[player.Zone];
                if (ForageRules.CanSet(zone.Kind, point.Y, Forage.Snares.Where(s => s.Zone == zone.Id).Select(s => s.Position), point) && point.DistanceTo(player.Position) < 60f && Forage.SetSnare(zone.Id, point, player.DisplayName, now) != null)
                {
                    BroadcastForage();
                }
                else
                {
                    SendGrant(peer, ItemCatalogForage.Snare, 1);
                }

                return;
            case "snare_check" or "snare_take" when Forage.FindSnare(id) is { } snare && snare.Owner == player.DisplayName && snare.Zone == player.Zone && player.Position.DistanceTo(snare.Position) < ForageRules.SnareReach + 50f:
                HostSnare(peer, snare, action == "snare_take", now);
                return;
            default:
                return;
        }

        if (loot != null)
        {
            SendLoot(peer, loot);
        }

        BroadcastForage();
    }

    private void HostSnare(int peer, Snare snare, bool take, double now)
    {
        if (take)
        {
            Forage.RemoveSnare(snare.Id);
            SendGrant(peer, ItemCatalogForage.Snare, 1);
            BroadcastForage();
            return;
        }

        (SnareGame Game, string Name, int Count)? catchResult = ForageRules.SnareCatch(SeededRandom.From(Seed, 8500 + snare.Id, snare.Checks), (float)(now - snare.SetAt));
        if (catchResult == null)
        {
            return;
        }

        snare.Checks++;
        snare.SetAt = now;
        Forage.Gathered++;
        SendLoot(peer, ForageRules.SnareLoot(SeededRandom.From(Seed, 8550 + snare.Id, snare.Checks), catchResult.Value.Game, catchResult.Value.Count));
        BroadcastForage();
    }

    // Tells everyone whether a fisher's line carries a lure, so their bobber shows it.
    private void BroadcastLure(int peer, bool lured)
    {
        SetLure(peer, lured);
        if (HasPeers)
        {
            Rpc(nameof(RpcForageLure), peer, lured);
        }
    }

    private void SetLure(int peer, bool lured)
    {
        if (lured)
        {
            luredPeers.Add(peer);
        }
        else
        {
            luredPeers.Remove(peer);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcForageLure(int peer, bool lured)
    {
        if (!IsHost)
        {
            SetLure(peer, lured);
        }
    }

    // Shows what came out of the water lying on the bank, on every machine.
    private void BroadcastCatch(int site, CatchLook look, float x)
    {
        ShowCatch(site, look, x);
        if (HasPeers)
        {
            Rpc(nameof(RpcForageCatch), site, (int)look, x);
        }
    }

    private void ShowCatch(int siteId, CatchLook look, float x)
    {
        ForageSite? site = ForageSites.FirstOrDefault(s => s.Id == siteId && s.Kind == ForageKind.Pond);
        if (site == null || site.Zone != Local.Zone || !Enum.IsDefined(look))
        {
            return;
        }

        float at = Math.Clamp(x, site.Position.X - 30f, site.Position.X + 30f);
        EntityParent(site.Zone).AddChild(new CatchNode(look, new Vector2(at, site.Position.Y + 5f)));
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcForageCatch(int site, int look, float x)
    {
        if (built && !IsHost)
        {
            ShowCatch(site, (CatchLook)look, x);
        }
    }

    private void BroadcastForage()
    {
        forageDirty = true;
        if (HasPeers)
        {
            Rpc(nameof(RpcForageState), JsonSerializer.Serialize(Forage.ToData()));
        }
    }

    /// <summary>Lets a storm fill the rain barrels and tells everyone when one gained water (host only).</summary>
    private void HostForageTick(float dt)
    {
        if (!WorldEventPlan.Rains(ActiveEvent))
        {
            stormSeconds = 0f;
            return;
        }

        stormSeconds += dt;
        bool purifier = Campaign.HasProject(BaseProjects.Purifier);
        if (stormSeconds >= (purifier ? ForageRules.PurifiedFillSeconds : ForageRules.BarrelFillSeconds))
        {
            stormSeconds = 0f;
            if (Forage.Rain(ForageSites.Where(s => s.Kind == ForageKind.Barrel).Select(s => s.Id), 1))
            {
                BroadcastForage();
            }
        }
    }

    /// <summary>Keeps the pictures of the foraging places of the local zone in step with their state, and ends a cast the player walked away from.</summary>
    private void UpdateForaging(float dt)
    {
        if (fishingSite != null && !searching)
        {
            fishingSite = null;
            fishingRig?.QueueFree();
            fishingRig = null;
            Local.StopWork();
        }

        if (fishingRig != null && GodotObject.IsInstanceValid(fishingRig))
        {
            fishingRig.Progress = searchProgress;
            fishingRig.RodTip = Local.RodTip;
        }

        TendPeerRigs();
        TendForageHands();
        forageTimer -= dt;
        if (forageTimer > 0f && forageZone == Local.Zone && !forageDirty)
        {
            return;
        }

        forageTimer = 1f;
        forageDirty = false;
        forageZone = Local.Zone;
        double now = PlayedSeconds;
        foreach (ForageSite site in SitesIn(Local.Zone).Where(s => s.Kind != ForageKind.Wreck || Forage.IsStripped(s.Id)))
        {
            if (!forageNodes.TryGetValue(site.Id, out ForageNode? node))
            {
                node = new ForageNode(site);
                forageNodes[site.Id] = node;
                EntityParent(site.Zone).AddChild(node);
            }

            node.Refresh(Forage, now);
        }

        foreach (int id in snareNodes.Keys.Where(id => Forage.FindSnare(id) == null).ToList())
        {
            snareNodes.Remove(id, out SnareNode? gone);
            gone?.QueueFree();
        }

        foreach (Snare snare in Forage.Snares.Where(s => s.Zone == Local.Zone))
        {
            if (!snareNodes.TryGetValue(snare.Id, out SnareNode? node))
            {
                node = new SnareNode(snare);
                snareNodes[snare.Id] = node;
                EntityParent(snare.Zone).AddChild(node);
            }

            node.Refresh(ForageRules.SnareCatch(SeededRandom.From(Seed, 8500 + snare.Id, snare.Checks), (float)(now - snare.SetAt))?.Game);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcForageAct(string action, int id, Vector2 point)
    {
        if (IsHost && built)
        {
            HostForageAct(Multiplayer.GetRemoteSenderId(), action, id, point);
        }
    }

    // Shakes the plant a player has a basket under and lowers the bucket of a barrel for the hands in it, whoever the player is, and lets the barrels drip in rain.
    private void TendForageHands()
    {
        bool rain = WorldEventPlan.Rains(eventKind);
        foreach (ForageNode node in forageNodes.Values)
        {
            if (node.Site.Kind is not (ForageKind.Plant or ForageKind.Barrel) || node.Site.Zone != Local.Zone)
            {
                continue;
            }

            bool hands = false;
            foreach (PlayerActor player in Players.Values)
            {
                if (player.Zone == node.Site.Zone && ForageLook.HandsOn(node.Site.Kind, player.WorkTool, node.Site.Position, player.Position))
                {
                    hands = true;
                    break;
                }
            }

            node.Tend(hands, rain && node.Site.Kind == ForageKind.Barrel);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcForageState(string json)
    {
        if (!built || IsHost)
        {
            return;
        }

        ForageData? data = JsonSerializer.Deserialize<ForageData>(json);
        if (data != null)
        {
            Forage.Load(data);
            forageDirty = true;
        }
    }
}
