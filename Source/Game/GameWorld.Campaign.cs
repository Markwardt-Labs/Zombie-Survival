namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly Color campaignColor = new(0.7f, 0.9f, 1f);

    /// <summary>Gets the shared campaign state: sources, base, outposts and connections.</summary>
    public CampaignState Campaign { get; private set; } = null!;

    /// <summary>Gets or sets the source the compass points at, if any. Each player tracks their own.</summary>
    public SourceKind? Tracked { get; private set; }

    /// <summary>Gets the building the local player is inside, or minus one in the street and the yard.</summary>
    public int CurrentBuilding
    {
        get
        {
            ZoneInfo zone = City.Zones[Local.Zone];
            return zone.IsRoom ? zone.BuildingId : -1;
        }
    }

    /// <summary>Starts tracking a known source with the compass, or stops with null.</summary>
    public void Track(SourceKind? kind)
    {
        Tracked = kind != null && Campaign.Known().Any(d => d.Kind == kind) ? kind : null;
        UpdateCompass();
    }

    /// <summary>Returns why the building the local player is in cannot become an outpost, or null when it can.</summary>
    public string? OutpostBlocker(int building)
    {
        BuildingInfo info = City.Buildings[building];
        if (info.IsManor)
        {
            return "The manor can only be the base";
        }

        if (Campaign.Base < 0)
        {
            return "Pick a base first";
        }

        if (Zombies.Values.Any(z => z.HomeBuilding == building && z.Alive))
        {
            return "Zombies still hold this building";
        }

        return info.FrontGate >= 0 && Door(info.FrontGate).Barricade > 0 ? null : "Barricade the front door from inside first";
    }

    /// <summary>Asks the host to make the building the local player stands in the base, claim it as an outpost or give it up.</summary>
    public void CampaignAction(string action)
    {
        if (Local.Dead)
        {
            return;
        }

        if (IsHost)
        {
            HostCampaignAction(Local.PeerId, action);
        }
        else
        {
            RpcId(1, nameof(RpcCampaignAction), action);
        }
    }

    /// <summary>Returns the number of engineers working at the base.</summary>
    public int EngineersWorking => Survivors.EngineerLevel;

    /// <summary>Returns why the recipe cannot be made now, or null.</summary>
    public string? CraftBlocker(Recipe recipe)
        => CurrentBuilding < 0 || CurrentBuilding != Campaign.Base ? "Only at the base" : Recipes.Blocker(recipe, Campaign, EngineersWorking, Local.Bag.CountOf);

    /// <summary>Makes a recipe from the local bag; anything that does not fit goes to the base storage.</summary>
    public void Craft(string recipeId)
    {
        Recipe? recipe = Recipes.Find(recipeId);
        if (recipe == null || Local.Dead || CraftBlocker(recipe) != null)
        {
            return;
        }

        bool saved = GD.Randf() < Math.Min(0.6f, Survivors.CraftSpeed * 0.2f);
        foreach (KeyValuePair<string, int> input in recipe.Inputs)
        {
            Local.Bag.Remove(input.Key, saved ? input.Value - 1 : input.Value);
        }

        int left = Local.Bag.Add(recipe.Output, recipe.Count);
        if (left > 0)
        {
            SendManorAction("deposit", recipe.Output, left);
        }

        CampaignAction("crafted");
        BagChanged();
        PlaySound("hammer", Local.Position, Local.Zone);
        Hud.Banner2(saved ? $"Made {ItemCatalog.Get(recipe.Output).Name}, a crafter saved some materials" : $"Made {ItemCatalog.Get(recipe.Output).Name}", 2f);
        Hud.RefreshSurvey();
    }

    /// <summary>Repairs the held weapon at the base, once the advanced workbench is built.</summary>
    public void RepairAtBase()
    {
        if (CurrentBuilding >= 0 && CurrentBuilding == Campaign.Base && Campaign.HasProject(BaseProjects.Workbench))
        {
            RepairWeapon();
        }
    }

    /// <summary>Opens the base storage, only inside the base.</summary>
    public void OpenBaseStorage()
    {
        if (CurrentBuilding >= 0 && CurrentBuilding == Campaign.Base)
        {
            Hud.OpenStash();
        }
    }

    /// <summary>Rests and saves, only inside the base.</summary>
    public void RestAtBase()
    {
        if (CurrentBuilding >= 0 && CurrentBuilding == Campaign.Base)
        {
            Rest();
        }
    }

    private float objectiveTimer;

    private int countedKills;

    private string lastStats = string.Empty;

    /// <summary>Returns the number of survivors recruited, for the objectives.</summary>
    private int SurvivorCount => Survivors.Count;

    private Dictionary<ObjectiveStat, int> CurrentStats()
        => new()
        {
            [ObjectiveStat.Kills] = Campaign.Kills,
            [ObjectiveStat.Cleared] = clearedBuildings.Count,
            [ObjectiveStat.Searched] = searchedSet.Count,
            [ObjectiveStat.Outposts] = Campaign.Outposts.Count,
            [ObjectiveStat.Projects] = Campaign.Projects.Count,
            [ObjectiveStat.Connected] = Campaign.Sites.Keys.Count(Campaign.IsConnected),
            [ObjectiveStat.Groups] = Campaign.RevealedGroups(),
            [ObjectiveStat.Crafted] = Campaign.Crafted,
            [ObjectiveStat.Survivors] = SurvivorCount,
            [ObjectiveStat.Hordes] = director.HordesSurvived,
        };

    /// <summary>Counts kills, finishes objectives that were met and pays their rewards into the base storage (host only).</summary>
    private void HostCampaignTick(float dt)
    {
        HostRaidTick(dt);
        objectiveTimer -= dt;
        if (objectiveTimer > 0f)
        {
            return;
        }

        objectiveTimer = 2f;
        Campaign.Kills += Math.Max(0, kills - countedKills);
        countedKills = kills;
        Dictionary<ObjectiveStat, int> stats = CurrentStats();
        Campaign.SetStats(stats);
        List<Objective> met = Objectives.Met(Campaign.Done, stats);
        foreach (Objective objective in met)
        {
            if (!Campaign.Finish(objective.Id))
            {
                continue;
            }

            foreach (KeyValuePair<string, int> reward in objective.Reward)
            {
                Manor.Deposit(reward.Key, reward.Value);
            }

            BroadcastManor();
            BroadcastBanner($"Objective done: {objective.Name}", campaignColor, 3f);
            BroadcastNotice($"Reward in the base storage: {string.Join(", ", objective.Reward.Select(r => $"{r.Value} {ItemCatalog.Get(r.Key).Name.ToLowerInvariant()}"))}");
        }

        string key = string.Join(',', stats.Select(s => $"{s.Key}{s.Value}"));
        if (met.Count > 0 || key != lastStats)
        {
            lastStats = key;
            BroadcastCampaign();
        }
    }

    private void InitCampaign()
        => Campaign = new CampaignState(City.Sources, City.BuildingPoint);

    private void UpdateCompass()
    {
        if (Tracked is { } kind && Local != null && Campaign.Bearing(City.ZonePoint(Local.Zone, Local.Position.X), kind) is { } angle)
        {
            Hud.SetCompass(angle, SourceCatalog.Of(kind).Name);
        }
        else
        {
            Hud.SetCompass(null, null);
        }
    }

    private void HostCampaignAction(int peer, string action)
    {
        if (!Players.TryGetValue(peer, out PlayerActor? player) || player.Dead)
        {
            return;
        }

        ZoneInfo zone = City.Zones[player.Zone];
        if (!zone.IsRoom)
        {
            return;
        }

        int building = zone.BuildingId;
        string? refusal = null;
        switch (action)
        {
            case "base" when Campaign.Base != building:
                ChangeCampaign(() => Campaign.SetBase(building), $"{City.Buildings[building].Name} is now the base");
                return;
            case "outpost":
                refusal = OutpostBlocker(building);
                if (refusal == null && !Campaign.IsNode(building))
                {
                    ChangeCampaign(() => Campaign.AddOutpost(building), $"{City.Buildings[building].Name} claimed as an outpost");
                    return;
                }

                break;
            case string text when text.StartsWith("project:", StringComparison.Ordinal) && building == Campaign.Base:
                BaseProject? project = BaseProjects.Find(text["project:".Length..]);
                if (project != null)
                {
                    refusal = Campaign.ProjectBlocker(project, Manor.Stash);
                    if (refusal == null)
                    {
                        foreach (KeyValuePair<string, int> cost in project.Cost)
                        {
                            Manor.Take(cost.Key, cost.Value);
                        }

                        BroadcastManor();
                        BroadcastSound("hammer", player.Zone, player.Position);
                        ChangeCampaign(() => Campaign.AddProject(project.Id), $"{project.Name} built");
                        return;
                    }
                }

                break;
            case "crafted":
                Campaign.Crafted++;
                return;
            case "release" when Campaign.Outposts.Contains(building):
                ChangeCampaign(() => Campaign.RemoveOutpost(building), $"{City.Buildings[building].Name} given up");
                return;
        }

        if (refusal != null)
        {
            if (peer == Local.PeerId)
            {
                Hud.Banner2(refusal, 3f);
            }
            else
            {
                RpcId(peer, nameof(RpcNotice), refusal);
            }
        }
    }

    /// <summary>Applies a campaign change on the host, tells everyone and announces sources that just connected and groups just revealed.</summary>
    private void ChangeCampaign(Action change, string message)
    {
        HashSet<SourceKind> before = Campaign.Sites.Keys.Where(Campaign.IsConnected).ToHashSet();
        int groups = Campaign.RevealedGroups();
        change();
        BroadcastCampaign();
        BroadcastBanner(message, campaignColor, 3f);
        foreach (SourceKind kind in Campaign.Sites.Keys.Where(k => Campaign.IsConnected(k) && !before.Contains(k)))
        {
            BroadcastNotice($"{SourceCatalog.Of(kind).Name} connected: {SourceCatalog.Of(kind).Unlocks}");
        }

        if (Campaign.RevealedGroups() > groups)
        {
            BroadcastNotice($"Group {groups} is connected. New sources are marked on the compass.");
        }
    }

    private void BroadcastNotice(string text)
    {
        Hud.Banner2(text, 6f);
        if (HasPeers)
        {
            Rpc(nameof(RpcNotice), text);
        }
    }

    private void BroadcastCampaign()
    {
        OnCampaignChanged();
        if (HasPeers)
        {
            Rpc(nameof(RpcCampaign), JsonSerializer.Serialize(Campaign.ToData()));
        }
    }

    private void OnCampaignChanged()
    {
        if (Tracked != null && !Campaign.Known().Any(d => d.Kind == Tracked))
        {
            Tracked = null;
        }

        Hud.RefreshSurvey();
        Hud.RefreshBasePanel();
        UpdateCompass();
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcCampaignAction(string action)
    {
        if (IsHost && built)
        {
            HostCampaignAction(Multiplayer.GetRemoteSenderId(), action);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcCampaign(string json)
    {
        CampaignData? data = JsonSerializer.Deserialize<CampaignData>(json);
        if (data != null && built)
        {
            Campaign.Load(data, City.Buildings.Count);
            OnCampaignChanged();
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcNotice(string text)
        => Hud.Banner2(text, 6f);
}
