namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, OutpostWorkNode> outpostWorkNodes = [];

    private readonly Dictionary<int, (int Zone, Vector2 Foot)?> outpostWorkSites = [];

    private readonly Dictionary<int, int> outpostWorkBlockZones = [];

    private float outpostWorkClock;

    private float outpostWorkViewTimer;

    private int outpostWorkViewZone = -1;

    private bool outpostWorksDirty;

    /// <summary>Gets the works standing at the outposts.</summary>
    public OutpostWorkState OutpostWorks { get; } = new();

    /// <summary>Gets the pictures of the sites and works in the zone of the local player, for automated runs.</summary>
    public IReadOnlyDictionary<int, OutpostWorkNode> OutpostWorkNodes => outpostWorkNodes;

    /// <summary>Returns the zone and foot of the work of an outpost, or null when it has no place for one.</summary>
    public (int Zone, Vector2 Foot)? OutpostWorkSpot(int outpost)
    {
        if (!outpostWorkSites.TryGetValue(outpost, out (int Zone, Vector2 Foot)? site))
        {
            site = OutpostWorkSite.Of(City, outpost);
            outpostWorkSites[outpost] = site;
        }

        return site;
    }

    // The ground each claimed outpost keeps for its work, built or not.
    private IEnumerable<(int Zone, Vector2 Position)> OutpostWorkGround()
        => Campaign.Outposts.Select(OutpostWorkSpot).Where(s => s != null).Select(s => (s!.Value.Zone, s.Value.Foot));

    private bool CotHolds(int marker)
    {
        int outpost = OutpostWorkRules.RespawnOutpost(marker);
        return Campaign.Outposts.Contains(outpost) && OutpostWorks.At(outpost) is { Kind: OutpostWorkKind.Cot };
    }

    private Interaction? OutpostWorkInteraction(ZoneInfo zone, Vector2 position)
    {
        foreach (int outpost in Campaign.Outposts)
        {
            if (OutpostWorkSpot(outpost) is not { } site || site.Zone != zone.Id || Math.Abs(position.X - site.Foot.X) > 28f || Math.Abs(position.Y - site.Foot.Y) > 20f)
            {
                continue;
            }

            int id = outpost;
            ActionAnchor anchor = new(site.Foot, 38f);
            if (OutpostWorks.At(id) is not { } work)
            {
                return new Interaction { Prompt = "E  Put something up at this outpost", Primary = () => Hud.OpenOutpostWorks(id), Icon = ActionIcon.Craft, Anchor = anchor };
            }

            Action pull = () => BeginHold(() => SendOutpostWork("remove", id, 0), OutpostWorkRules.BuildSeconds, CrewTool.Hammer);
            string name = OutpostWorkRules.Name(work.Kind);
            Interaction With(string prompt, Action primary, ActionIcon icon)
                => new() { Prompt = prompt, Primary = primary, Icon = icon, Anchor = anchor, SecondaryPrompt = $"R  Pull down the {name}", Secondary = pull, SecondaryIcon = ActionIcon.Smash };
            Interaction Not(string reason, ActionIcon icon)
                => new() { Prompt = reason, Primary = static () => { }, Icon = icon, Anchor = anchor, IsRefused = true, SecondaryPrompt = $"R  Pull down the {name}", Secondary = pull, SecondaryIcon = ActionIcon.Smash };
            return work.Kind switch
            {
                OutpostWorkKind.Cistern => work.Stock > 0 ? With("E  Draw off the water", () => TakeFromOutpost(id), ActionIcon.Take) : Not("The cistern is dry. It fills with time, faster in rain", ActionIcon.Take),
                OutpostWorkKind.Bench => work.Stock > 0 ? With("E  Clear the bench", () => TakeFromOutpost(id), ActionIcon.Take) : Not("Nothing worth keeping has turned up yet", ActionIcon.Take),
                OutpostWorkKind.Cot => With("E  Rest on the cot (set respawn)", () => RestAtCot(id), ActionIcon.Rest),
                _ when work.Fuel + (OutpostWorkRules.PlankSeconds / 2f) > OutpostWorkRules.FireHolds => Not("The fire is stoked high", ActionIcon.Use),
                _ when Local.Bag.CountOf("planks") < 1 => Not("The watch fire wants a plank", ActionIcon.Use),
                _ => With("E  Feed the watch fire a plank", () => FeedWatchFire(id), ActionIcon.Use),
            };
        }

        return null;
    }

    /// <summary>Returns why the local player cannot build a kind of work, or null when their bag holds the materials.</summary>
    public string? OutpostWorkBlocker(OutpostWorkKind kind)
    {
        string[] missing = OutpostWorkRules.Cost(kind).Where(c => Local.Bag.CountOf(c.Id) < c.Count).Select(c => $"{c.Count - Local.Bag.CountOf(c.Id)} {ItemCatalog.Get(c.Id).Name.ToLowerInvariant()}").ToArray();
        return missing.Length == 0 ? null : $"Short of {string.Join(", ", missing)}";
    }

    /// <summary>Hammers up a work at an outpost out of the bag, standing still until it is done.</summary>
    public void BuildOutpostWork(int outpost, OutpostWorkKind kind)
    {
        if (Local.Dead || Local.Busy || searching || OutpostWorkBlocker(kind) != null || OutpostWorks.At(outpost) != null)
        {
            return;
        }

        BeginHold(
            () =>
            {
                if (OutpostWorkBlocker(kind) != null || OutpostWorks.At(outpost) != null)
                {
                    return;
                }

                foreach ((string item, int count) in OutpostWorkRules.Cost(kind))
                {
                    Local.Bag.Remove(item, count);
                }

                BagChanged();
                GrantXp(SkillKind.Crafting, 10);
                SendOutpostWork("build", outpost, (int)kind);
            },
            OutpostWorkRules.BuildSeconds,
            CrewTool.Hammer,
            "hammer");
    }

    private void TakeFromOutpost(int outpost)
    {
        PlayOwn(OutpostWorks.At(outpost)?.Kind == OutpostWorkKind.Cistern ? "pour" : "rustle", 0.8f);
        Local.StartWork(CrewTool.None, FieldUseLook.SetSeconds);
        SendOutpostWork("take", outpost, 0);
    }

    private void FeedWatchFire(int outpost)
    {
        if (Local.Busy || !Local.Bag.Remove("planks", 1))
        {
            return;
        }

        BagChanged();
        Local.StartWork(CrewTool.Coil, FieldUseLook.SetSeconds);
        SendOutpostWork("feed", outpost, 0);
    }

    private void RestAtCot(int outpost)
    {
        if (Zombies.Values.Any(z => z.Alive && z.Zone == Local.Zone && z.Position.DistanceTo(Local.Position) < Shelters.SafeDistance))
        {
            LocalSay("Not with them this close.");
            return;
        }

        Local.Health = MaxHealthNow;
        Local.Stamina = PlayerActor.MaxStamina;
        Survival.Sleep();
        localRespawn = OutpostWorkRules.RespawnMarker(outpost);
        Local.StartWork(CrewTool.None, restBendSeconds);
        PlayOwn("pickup");
        outpostWorksDirty = true;
        if (IsHost)
        {
            respawnPoints[Local.DisplayName] = localRespawn;
            SaveGame();
        }
        else
        {
            RpcId(1, nameof(RpcRespawnSet), localRespawn);
        }
    }

    private void SendOutpostWork(string action, int outpost, int kind)
    {
        if (IsHost)
        {
            HostOutpostWork(Local.PeerId, action, outpost, kind);
        }
        else
        {
            RpcId(1, nameof(RpcOutpostWork), action, outpost, kind);
        }
    }

    // The sender has already paid for what they build or burn, so a refusal gives it back.
    private void HostOutpostWork(int peer, string action, int outpost, int kind)
    {
        PlayerActor? player = GetPlayer(peer);
        List<(string Id, int Count)> paid = action switch
        {
            "build" when Enum.IsDefined((OutpostWorkKind)kind) => [.. OutpostWorkRules.Cost((OutpostWorkKind)kind)],
            "feed" => [("planks", 1)],
            _ => [],
        };
        if (player == null)
        {
            return;
        }

        bool near = !player.Dead && Campaign.Outposts.Contains(outpost) && OutpostWorkSpot(outpost) is { } site && site.Zone == player.Zone && site.Foot.DistanceTo(player.Position) < 90f;
        bool done = false;
        string sound = "hammer";
        if (near)
        {
            switch (action)
            {
                case "build" when paid.Count > 0:
                    done = OutpostWorks.Build(outpost, (OutpostWorkKind)kind);
                    break;
                case "feed":
                    done = OutpostWorks.Feed(outpost);
                    sound = "thud";
                    break;
                case "take" when OutpostWorks.At(outpost) is { Stock: > 0 } work:
                    List<(string Id, int Count)> loot = OutpostWorkRules.Take(SeededRandom.From(Seed, 8700, outpost, work.Takes), work.Kind, work.Stock);
                    sound = work.Kind == OutpostWorkKind.Cistern ? "splash" : "rustle";
                    OutpostWorks.Empty(outpost);
                    SendLoot(peer, loot);
                    done = true;
                    break;
                case "remove" when OutpostWorks.At(outpost) is { } work:
                    List<(string Id, int Count)> back = OutpostWorkRules.Refund(work.Kind);
                    // What it held is not thrown away with it.
                    back.AddRange(OutpostWorkRules.Take(SeededRandom.From(Seed, 8700, outpost, work.Takes), work.Kind, work.Stock));
                    done = OutpostWorks.Remove(outpost);
                    SendLoot(peer, back);
                    break;
            }
        }

        if (done)
        {
            BroadcastSound(sound, player.Zone, player.Position);
            BroadcastOutpostWorks();
        }
        else if (paid.Count > 0)
        {
            SendLoot(peer, paid);
        }
    }

    private void BroadcastOutpostWorks()
    {
        outpostWorksDirty = true;
        Hud.RefreshBasePanel();
        if (HasPeers)
        {
            Rpc(nameof(RpcOutpostWorks), JsonSerializer.Serialize(OutpostWorks.ToData()));
        }
    }

    private void HostOutpostWorkTick(float dt)
    {
        outpostWorkClock += dt;
        if (outpostWorkClock < 1f)
        {
            return;
        }

        float passed = outpostWorkClock;
        outpostWorkClock = 0f;
        if (OutpostWorks.Tick(passed, WorldEventPlan.Rains(ActiveEvent), Campaign.Outposts.Contains, Campaign.Lost.Contains, Survivors.IsManned))
        {
            BroadcastOutpostWorks();
        }
    }

    // Keeps the sites and works of the local zone drawn, and every one solid so the same ground is blocked on every machine.
    private void UpdateOutpostWorks(float dt)
    {
        outpostWorkViewTimer -= dt;
        if (outpostWorkViewTimer > 0f && outpostWorkViewZone == Local.Zone && !outpostWorksDirty)
        {
            return;
        }

        outpostWorkViewTimer = 0.5f;
        outpostWorkViewZone = Local.Zone;
        outpostWorksDirty = false;

        // A site takes no ground until something stands on it.
        Dictionary<int, (int Zone, Vector2 Foot)> built = [];
        foreach (OutpostWork work in OutpostWorks.Works)
        {
            if (Campaign.Outposts.Contains(work.Outpost) && OutpostWorkSpot(work.Outpost) is { } site)
            {
                built[work.Outpost] = site;
            }
        }

        foreach (int id in outpostWorkBlockZones.Keys.Where(id => !built.ContainsKey(id)).ToList())
        {
            SetWorldBlocks($"work:{id}", outpostWorkBlockZones[id], []);
            outpostWorkBlockZones.Remove(id);
        }

        foreach ((int id, (int zone, Vector2 foot)) in built)
        {
            // Nobody is shut inside it: the ground is taken once the spot is clear of the local player.
            Rect2 rect = Colliders.Foot(foot.X, foot.Y, OutpostWorkSite.Width, OutpostWorkSite.Depth);
            if (!outpostWorkBlockZones.ContainsKey(id) && (Local.Zone != zone || !rect.Grow(7f).HasPoint(Local.Position)))
            {
                outpostWorkBlockZones[id] = zone;
                SetWorldBlocks($"work:{id}", zone, [rect]);
            }
        }

        foreach (int id in outpostWorkNodes.Keys.ToList())
        {
            if (!GodotObject.IsInstanceValid(outpostWorkNodes[id]) || !Campaign.Outposts.Contains(id) || OutpostWorkSpot(id)?.Zone != Local.Zone)
            {
                outpostWorkNodes.Remove(id, out OutpostWorkNode? gone);
                if (GodotObject.IsInstanceValid(gone))
                {
                    gone!.QueueFree();
                }
            }
        }

        foreach (int id in Campaign.Outposts)
        {
            if (OutpostWorkSpot(id) is not { } site || site.Zone != Local.Zone)
            {
                continue;
            }

            if (!outpostWorkNodes.TryGetValue(id, out OutpostWorkNode? node))
            {
                node = new OutpostWorkNode(this, id, site.Foot);
                outpostWorkNodes[id] = node;
                EntityParent(site.Zone).AddChild(node);
            }

            node.Refresh(OutpostWorks.At(id), localRespawn == OutpostWorkRules.RespawnMarker(id));
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcOutpostWork(string action, int outpost, int kind)
    {
        if (IsHost && built)
        {
            HostOutpostWork(Multiplayer.GetRemoteSenderId(), action, outpost, kind);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcOutpostWorks(string json)
    {
        OutpostWorks.Load(JsonSerializer.Deserialize<OutpostWorkData>(json));
        outpostWorksDirty = true;
        Hud.RefreshBasePanel();
    }
}
