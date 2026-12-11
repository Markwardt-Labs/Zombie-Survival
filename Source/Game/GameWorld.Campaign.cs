namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Gets the shared campaign state: sources, base, outposts and connections.</summary>
    public CampaignState Campaign { get; private set; } = null!;

    /// <summary>Gets the building the local player is inside, or minus one in the street and the yard.</summary>
    public int CurrentBuilding
    {
        get
        {
            ZoneInfo zone = City.Zones[Local.Zone];
            return zone.IsRoom ? zone.BuildingId : -1;
        }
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

        if (Campaign.Lost.Contains(building))
        {
            return null;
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

        // Putting up an outpost or a project is work the others can watch.
        if ((action == "outpost" && CurrentBuilding >= 0 && OutpostBlocker(CurrentBuilding) == null) || action.StartsWith("claimnode:", StringComparison.Ordinal) || action.StartsWith("project:", StringComparison.Ordinal))
        {
            Local.StartWork(CrewTool.Hammer, BenchWorkSeconds);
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

    /// <summary>Returns whether the base has recruited a specialist of a kind.</summary>
    public bool HasSpecialist(Specialist specialist)
        => Survivors != null && Survivors.HasSpecialist(specialist);

    /// <summary>Gets the maximum health of a player, raised by the Thick Skin power and a blessing.</summary>
    public float MaxHealthNow => PlayerActor.MaxHealth * (Campaign?.HealthMultiplier ?? 1f) * Buffs.Health;

    /// <summary>Gets how much brighter the inside is while a generator runs in the base building the local player is in, or a little for the lamp the keeper of a special place keeps lit, so the keeper and the residents can be seen at night.</summary>
    public float InteriorBoost
        => Campaign.Base >= 0 && Campaign.HasProject(BaseProjects.Generator) && eventKind != WorldEventKind.Thunderstorm && CurrentBuilding == Campaign.Base ? 0.22f : CurrentBuilding >= 0 && PlaceLives(CurrentBuilding) ? PlaceLampBoost : 0f;

    /// <summary>Gets the share of warm lamp light a special place keeps indoors.</summary>
    public static float PlaceLampBoost { get; } = 0.2f;

    /// <summary>Returns the share of damage the local player's armor stops.</summary>
    public float ArmorReduction()
        => WornReduction();

    /// <summary>Returns whether the laboratory is at work: built, with a scientist and the Labs source connected.</summary>
    public bool LabRunning => Campaign.HasProject(BaseProjects.Laboratory) && HasSpecialist(Specialist.Scientist) && Campaign.IsConnected(SourceKind.Labs);

    /// <summary>Takes an outpost away from the player on the host: it stops being an outpost, its keeper goes home and the network is cut where it ran through it. It can be retaken.</summary>
    public void LoseOutpost(int buildingId)
    {
        if (!IsHost || !Campaign.Outposts.Contains(buildingId))
        {
            return;
        }

        ChangeCampaign(() => Campaign.LoseOutpost(buildingId));
        if (Survivors.Validate())
        {
            BroadcastSurvivors();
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
        BagChanged();
        if (left > 0)
        {
            SendManorAction("deposit", recipe.Output, left);
        }

        CampaignAction("crafted");
        PlayOwn(recipe.Station == BaseProjects.Kitchen ? "sizzle" : "hammer");
        ShowCrafted(recipe);
        Hud.RefreshLocations();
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

    private float statsTimer;

    private int countedKills;

    private string lastStats = string.Empty;

    /// <summary>Returns the number of regular survivors recruited, for the stats. Specialists are counted apart.</summary>
    private int SurvivorCount => Survivors.RegularCount;

    private Dictionary<PlayStat, int> CurrentStats()
        => new()
        {
            [PlayStat.Kills] = Campaign.Kills,
            [PlayStat.Cleared] = clearedBuildings.Count,
            [PlayStat.Searched] = searchedSet.Count(k => !EncounterKeys.IsEncounter(k) && !SceneStories.IsKey(k)),
            [PlayStat.Outposts] = Campaign.Outposts.Count,
            [PlayStat.Projects] = Campaign.Projects.Count,
            [PlayStat.Connected] = Campaign.Sites.Keys.Count(Campaign.IsConnected),
            [PlayStat.Crafted] = Campaign.Crafted,
            [PlayStat.Survivors] = SurvivorCount,
            [PlayStat.Hordes] = director.HordesSurvived,
            [PlayStat.Specialists] = Survivors.Specialists.Count(),
            [PlayStat.Powers] = Campaign.Powers.Count,
            [PlayStat.BeaconParts] = BaseProjects.BeaconCount(Campaign.Projects),
        };

    /// <summary>Runs the raids, routes, beacon and research, and every two seconds counts kills and the play counters and broadcasts them when they change (host only).</summary>
    private void HostCampaignTick(float dt)
    {
        HostRaidTick(dt);
        HostBaseDayTick();
        HostStatusTick(dt);
        HostRouteTick(dt);
        HostBeaconTick(dt);
        HostResearchTick(dt);
        statsTimer -= dt;
        if (statsTimer > 0f)
        {
            return;
        }

        statsTimer = 2f;
        Campaign.Kills += Math.Max(0, kills - countedKills);
        countedKills = kills;
        Dictionary<PlayStat, int> stats = CurrentStats();
        AddProgressStats(stats);
        Campaign.SetStats(stats);
        string key = string.Join(',', stats.Select(s => $"{s.Key}{s.Value}"));
        if (key != lastStats)
        {
            lastStats = key;
            BroadcastCampaign();
        }
    }

    private void InitCampaign()
        => Campaign = new CampaignState(City.Sources, City.OutpostPoint) { NodeCount = City.Nodes.Count };

    private float researchSync;

    private int deathBuilding = -1;

    /// <summary>Remembers in which building the local player died, for the infirmary.</summary>
    internal void NoteDeath(PlayerActor player)
    {
        ZoneInfo zone = City.Zones[player.Zone];
        deathBuilding = zone.IsRoom ? zone.BuildingId : -1;
        RememberFallen(player.Zone, player.Position, player.DisplayName);
    }

    /// <summary>Returns whether the local player who just died in the base respawns there because of the infirmary.</summary>
    internal bool InfirmaryRespawn()
        => Campaign.Base >= 0 && Campaign.HasProject(BaseProjects.Infirmary) && deathBuilding == Campaign.Base;

    private void HostResearchTick(float dt)
    {
        if (Campaign.Researching is not { } power || !LabRunning)
        {
            return;
        }

        Campaign.ResearchProgress += dt;
        ZombiePowerDef def = ZombiePowers.Of(power);
        if (Campaign.ResearchProgress >= def.Seconds)
        {
            Campaign.FinishResearch();
            researchSync = 0f;
            BroadcastCampaign();
            BroadcastCue("research");
            return;
        }

        researchSync += dt;
        if (researchSync >= 5f)
        {
            researchSync = 0f;
            BroadcastCampaign();
        }
    }

    private HashSet<SourceKind> ConnectedSources()
        => Campaign.Sites.Keys.Where(Campaign.IsConnected).ToHashSet();

    private void UpdateCompass()
    {
        if (TrackedErrandSpot() is { } errand)
        {
            Vector2 to = City.ZonePoint(errand.Spot.Zone, errand.Spot.X);
            Hud.SetCompass(CampaignState.Bearing(City.ZonePoint(Local.Zone, Local.Position.X), to), ErrandRules.CompassName(errand.Request.Kind, errand.Request.Subject), null, true);
        }
        else if (Tracked is { } id && Local != null && Discoveries.Has(DiscoveryFlag.Locations) && KnownInfo(id) is { } info)
        {
            Hud.SetCompass(CampaignState.Bearing(City.ZonePoint(Local.Zone, Local.Position.X), info.Point), info.Name, info.Id.Kind);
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

        if (HostNodeAction(player, action))
        {
            return;
        }

        ZoneInfo zone = City.Zones[player.Zone];
        if (!zone.IsRoom)
        {
            return;
        }

        int building = zone.BuildingId;
        switch (action)
        {
            case "base" when Campaign.Base != building:
                ChangeCampaign(() => Campaign.SetBase(building));
                return;
            case "outpost":
                if (OutpostBlocker(building) == null && !Campaign.IsNode(building))
                {
                    if (Campaign.Lost.Contains(building))
                    {
                        ChangeCampaign(() => Campaign.RetakeOutpost(building));
                        BroadcastCue("claimed");
                    }
                    else
                    {
                        ChangeCampaign(() => Campaign.AddOutpost(building));
                        BroadcastCue("claimed");
                    }

                    return;
                }

                break;
            case string text when text.StartsWith("project:", StringComparison.Ordinal) && building == Campaign.Base:
                BaseProject? project = BaseProjects.Find(text["project:".Length..]);
                if (project != null)
                {
                    if (Campaign.ProjectBlocker(project, Manor.Stash, HasSpecialist) == null)
                    {
                        foreach (KeyValuePair<string, int> cost in project.Cost)
                        {
                            Manor.Take(cost.Key, cost.Value);
                        }

                        BroadcastManor();
                        BroadcastSound("hammer", player.Zone, player.Position);
                        ChangeCampaign(() => Campaign.AddProject(project.Id));
                        return;
                    }
                }

                break;
            case string research when research.StartsWith("research:", StringComparison.Ordinal) && building == Campaign.Base:
                if (Enum.TryParse(research["research:".Length..], out ZombiePower power))
                {
                    if (Campaign.ResearchBlocker(power, Manor.Stash, HasSpecialist) == null)
                    {
                        foreach (KeyValuePair<string, int> cost in ZombiePowers.Of(power).Cost)
                        {
                            Manor.Take(cost.Key, cost.Value);
                        }

                        BroadcastManor();
                        ChangeCampaign(() => Campaign.StartResearch(power));
                        return;
                    }
                }

                break;
            case "beacon" when building == Campaign.Base:
                HostStartBeacon();
                return;
            case "crafted":
                Campaign.Crafted++;
                return;
            case "release" when Campaign.Outposts.Contains(building):
                ChangeCampaign(() => Campaign.RemoveOutpost(building));
                return;
        }
    }

    /// <summary>Applies a campaign change on the host and tells everyone.</summary>
    private void ChangeCampaign(Action change)
    {
        change();
        BroadcastCampaign();
    }

    private void BroadcastCampaign()
    {
        OnCampaignChanged();
        if (HasPeers)
        {
            Rpc(nameof(RpcCampaign), JsonSerializer.Serialize(Campaign.ToData()));
        }
    }

    private int groupsSeen = -1;

    // A finished group of sources sounds the objective chime on every machine, since all of them see the campaign change.
    private void NoteGroups()
    {
        int groups = Campaign.RevealedGroups();
        if (groupsSeen >= 0 && groups > groupsSeen && Local != null && City.Zones[Local.Zone].IsStreetLike)
        {
            PlayCue("objective", 0.6f);
        }

        groupsSeen = groups;
    }

    private void OnCampaignChanged()
    {
        NoteGroups();
        if (Tracked is { } id && KnownInfo(id) == null)
        {
            Locations.Track(null);
        }

        Hud.RefreshLocations();
        Hud.RefreshBasePanel();
        UpdateCompass();
        RefreshBaseMarkers();
        WatchEnding();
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
}
