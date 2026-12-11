namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly HashSet<string> achievements = [];

    private readonly Dictionary<int, (int Zone, Vector2 Position)> lastSeen = [];

    private readonly Dictionary<int, (int Zone, float X, bool Counted)> tunnelEntry = [];

    private readonly Dictionary<int, float> lastHealth = [];

    private double hintShownAt = -2.0;

    private double playSyncAt;

    private float hintTimer = 5f;

    private float markerTimer = 1f;

    private float progressSync;

    private float lastHour = -1f;

    private int countedHordes = -1;

    private bool hordeActive;

    private bool hordeHurt;

    /// <summary>Gets the multipliers of the difficulty this game was started with. Every machine has the same ones.</summary>
    public DifficultyRules Difficulty { get; private set; } = DifficultyRules.Normal;

    /// <summary>Gets the counters of the whole game that no other system keeps.</summary>
    public ProgressStats Progress { get; } = new();

    /// <summary>Gets the ids of the achievements unlocked in this game.</summary>
    public IReadOnlySet<string> Achievements => achievements;

    /// <summary>Gets the seconds played in this game, as the host counts them.</summary>
    public double PlayedSeconds => IsHost ? basePlayTime + playTime : Progress.PlaySeconds + (playTime - playSyncAt);

    /// <summary>Counts a zombie put down (host only).</summary>
    public void NoteKill(ZombieKind kind)
        => Progress.AddKill(kind);

    /// <summary>Counts something that happened: on the host at once, from a client by telling the host.</summary>
    public void NoteProgress(ProgressEvent kind)
    {
        if (IsHost)
        {
            ApplyProgress(kind);
        }
        else if (kind is ProgressEvent.Death or ProgressEvent.SafeDrink)
        {
            RpcId(1, nameof(RpcProgressEvent), (int)kind);
        }
    }

    /// <summary>Returns the hint context of the local player now.</summary>
    public HintContext HintNow()
    {
        float hour = lighting.Cycle.Hour;
        bool night = hour >= 20.3f || hour < 6f;
        return new HintContext(PlayedSeconds / 60.0, night, Local.Bag.Slots.Any(s => s != null && s.Def.IsWeapon), Campaign.Stats) { Needs = Survival.Signs, Weather = eventKind, Raid = HeardRaid, HasMet = Discoveries.HasSeen, SawHaul = Discoveries.Has(DiscoveryFlag.Haul), SawLiveCar = Discoveries.Has(DiscoveryFlag.LiveCar), SawFuelSpill = Discoveries.Has(DiscoveryFlag.FuelSpill), SawGlass = Discoveries.Has(DiscoveryFlag.BrokenGlass), SawFerals = Discoveries.Has(DiscoveryFlag.FeralDogs), SawRottenFloor = Discoveries.Has(DiscoveryFlag.RottenFloor), SawSaggingCeiling = Discoveries.Has(DiscoveryFlag.SaggingCeiling), SawDaily = Discoveries.Has(DiscoveryFlag.Daily), SawScene = Discoveries.Has(DiscoveryFlag.RoomScene), ErrandOpen = Requests.Active.Any(r => ErrandRules.IsErrand(r.Kind)) };
    }

    /// <summary>Returns the hints shown so far, in plan order.</summary>
    public List<Hint> ShownHints()
        => HintPlan.All.Where(h => Progress.HintsShown.Contains(h.Id)).ToList();

    /// <summary>Redraws the markers of the base and the outposts in every zone that has been seen.</summary>
    private void RefreshBaseMarkers()
    {
        RefreshMarkerBlocks();
        StowRoomScenes();
        RefreshBaseLayout();
        foreach (ZoneView view in views.Values)
        {
            view.RefreshBaseMarkers();
            view.RefreshBaseDressing();
            view.RefreshRouteMarks();
        }
    }

    private void ApplyProgress(ProgressEvent kind)
    {
        switch (kind)
        {
            case ProgressEvent.Death:
                Progress.Deaths++;
                break;
            case ProgressEvent.SafeDrink:
                Progress.SafeDrinks++;
                break;
            case ProgressEvent.HostileKill:
                Progress.HostileKills++;
                break;
            case ProgressEvent.RaidRepelled:
                Progress.Raids++;
                break;
            case ProgressEvent.Blockage:
                Progress.Blockages++;
                break;
            case ProgressEvent.Ambush:
                Progress.Ambushes++;
                break;
        }
    }

    /// <summary>Adds the counters of the progress systems to the ones counted in CurrentStats and unlocks achievements they now meet (host only).</summary>
    private void AddProgressStats(Dictionary<PlayStat, int> stats)
    {
        int best = 0;
        int bestTotal = 0;
        foreach (PlayerActor player in Players.Values)
        {
            SkillSet set = SkillsOf(player.PeerId);
            int total = 0;
            foreach (SkillKind kind in Enum.GetValues<SkillKind>())
            {
                int level = set.Level(kind);
                best = Math.Max(best, level);
                total += level;
            }

            bestTotal = Math.Max(bestTotal, total);
        }

        HashSet<int> notes = Journal.Read.Select(r => r.Note).ToHashSet();
        foreach (List<NoteRead> list in remoteNotes.Values)
        {
            notes.UnionWith(list.Select(r => r.Note));
        }

        stats[PlayStat.SkillMax] = best;
        stats[PlayStat.SkillTotal] = bestTotal;
        stats[PlayStat.Requests] = Requests.Completed;
        stats[PlayStat.Notes] = notes.Count;
        stats[PlayStat.PartySize] = Progress.BestParty;
        stats[PlayStat.KindsKilled] = Progress.KindsKilled;
        stats[PlayStat.HostilesKilled] = Progress.HostileKills;
        stats[PlayStat.ElitesKilled] = Elites.Killed.Count;
        stats[PlayStat.CampsFreed] = HostileCamps.Camps.Select(c => c.District).Distinct().Count(HostileCamps.IsFreed);
        stats[PlayStat.StationsHeld] = Campaign.Outposts.Count(CampaignState.IsRouteNode);
        stats[PlayStat.BlockagesCleared] = Progress.Blockages;
        stats[PlayStat.AmbushesMet] = Progress.Ambushes;
        stats[PlayStat.Districts] = Progress.Districts.Count;
        stats[PlayStat.Tunnels] = Progress.Tunnels;
        stats[PlayStat.RaidsRepelled] = Progress.Raids;
        stats[PlayStat.Nights] = Progress.Nights;
        stats[PlayStat.Distance] = ProgressRules.DistanceUnits(Progress.Distance);
        stats[PlayStat.SafeWater] = Progress.SafeDrinks;
        stats[PlayStat.NoHitHordes] = Progress.NoHitHordes;
        stats[PlayStat.Deaths] = Progress.Deaths;
        stats[PlayStat.PlayTime] = ProgressRules.PlayUnits(PlayedSeconds);
        stats[PlayStat.FinalRaid] = Campaign.Beacon == BeaconPhase.Won ? 1 : 0;
        stats[PlayStat.BaseSet] = Campaign.Base >= 0 ? 1 : 0;
        (int fish, int gathered, int dogs) = NatureStats();
        stats[PlayStat.FishCaught] = fish;
        stats[PlayStat.Gathered] = gathered;
        stats[PlayStat.DogsBefriended] = dogs;
        stats[PlayStat.PetsBefriended] = Pets.EverBefriended;
        stats[PlayStat.SpittersKilled] = Progress.KindKills.GetValueOrDefault(ZombieKind.Spitter);
        stats[PlayStat.SappersKilled] = Progress.KindKills.GetValueOrDefault(ZombieKind.Sapper);
        stats[PlayStat.ContractsDone] = Contracts.Completed;
        AddLivingStats(stats);
        foreach (Achievement achievement in AchievementCatalog.Unlockable(achievements, stats))
        {
            achievements.Add(achievement.Id);
            OnAchievement();
            if (HasPeers)
            {
                Rpc(nameof(RpcAchievement), achievement.Id);
            }
        }
    }

    private ulong nextAwardChime;

    private void OnAchievement()
    {
        Discover(DiscoveryFlag.Awards);
        // Several often unlock in one pass, and their chimes stacked would sound as one loud blare.
        if (Time.GetTicksMsec() >= nextAwardChime)
        {
            nextAwardChime = Time.GetTicksMsec() + 2000;
            PlayCue("objective", 0.8f);
        }

        Hud.RefreshJournal();
    }

    /// <summary>Counts what the players do each frame (host) and offers the next hint to the local player.</summary>
    private void UpdateProgress(float dt)
    {
        if (Local == null)
        {
            return;
        }

        if (IsHost)
        {
            HostProgressTick(dt);
        }

        UpdateBaseDressing(dt);
        UpdateManorHome(dt);
        markerTimer -= dt;
        if (markerTimer <= 0f)
        {
            markerTimer = 3f;
            RefreshBaseMarkers();
        }

        hintTimer -= dt;
        if (hintTimer > 0f)
        {
            return;
        }

        hintTimer = 5f;
        double seconds = PlayedSeconds;
        if (hintShownAt < -1.5)
        {
            hintShownAt = seconds > HintPlan.FirstDelay ? seconds : -1.0;
        }

        if (!Local.Dead && HintPlan.Due(seconds, hintShownAt))
        {
            OfferHint(seconds);
        }
    }

    /// <summary>Shows the next hint whose condition holds, if there is one, into the Hints tab of the journal.</summary>
    private bool OfferHint(double seconds)
    {
        if (HintPlan.Next(Progress.HintsShown, HintNow()) is not { } hint)
        {
            return false;
        }

        Progress.ShowHint(hint.Id);
        Discover(DiscoveryFlag.Hints);
        hintShownAt = seconds;
        Hud.RefreshJournal();
        // The survivor jots the thought in a notebook: the paper is lifted and held still until they move on.
        if (!Local.Busy)
        {
            Local.StartWork(CrewTool.Paper, FieldUseLook.HeldSeconds, false);
        }

        return true;
    }

    private void HostProgressTick(float dt)
    {
        bool inHorde = Phase is DirectorPhase.Warning or DirectorPhase.Horde;
        if (inHorde && !hordeActive)
        {
            hordeHurt = false;
        }

        hordeActive = inHorde;
        foreach (PlayerActor player in Players.Values)
        {
            int peer = player.PeerId;
            if (player.Dead)
            {
                lastSeen.Remove(peer);
                lastHealth.Remove(peer);
                continue;
            }

            ZoneInfo zone = City.Zones[player.Zone];
            Progress.Visit(zone.District);
            if (lastSeen.TryGetValue(peer, out (int Zone, Vector2 Position) seen) && seen.Zone == player.Zone)
            {
                Progress.Distance += ProgressRules.Walked(seen.Position, player.Position);
            }

            lastSeen[peer] = (player.Zone, player.Position);
            TrackTunnel(player, zone);
            if (inHorde && lastHealth.TryGetValue(peer, out float before) && player.Health < before - 0.01f)
            {
                hordeHurt = true;
            }

            lastHealth[peer] = player.Health;
        }

        if (countedHordes < 0)
        {
            countedHordes = director.HordesSurvived;
        }
        else if (director.HordesSurvived > countedHordes)
        {
            Progress.NoHitHordes += hordeHurt ? 0 : 1;
            countedHordes = director.HordesSurvived;
        }

        float hour = lighting.Cycle.Hour;
        if (lastHour >= 0f && ProgressRules.DawnPassed(lastHour, hour))
        {
            Progress.Nights++;

            // The new day changes what stands in the streets, so the others hear of it at once.
            progressSync = 10f;
        }

        lastHour = hour;
        Progress.BestParty = Math.Max(Progress.BestParty, partyActors.Values.GroupBy(a => a.Leader).Select(g => g.Count()).DefaultIfEmpty(0).Max());
        progressSync += dt;
        if (progressSync >= 10f && HasPeers)
        {
            progressSync = 0f;
            Progress.PlaySeconds = PlayedSeconds;
            Rpc(nameof(RpcProgress), JsonSerializer.Serialize(ProgressToSync()));
        }
    }

    private void TrackTunnel(PlayerActor player, ZoneInfo zone)
    {
        int peer = player.PeerId;
        if (zone.Kind != ZoneKind.Tunnel)
        {
            tunnelEntry.Remove(peer);
            return;
        }

        if (!tunnelEntry.TryGetValue(peer, out (int Zone, float X, bool Counted) entry) || entry.Zone != player.Zone)
        {
            tunnelEntry[peer] = (player.Zone, player.Position.X, false);
        }
        else if (!entry.Counted && ProgressRules.Crossed(entry.X, player.Position.X, zone.Width))
        {
            Progress.Tunnels++;
            tunnelEntry[peer] = (player.Zone, entry.X, true);
        }
    }

    private ProgressSync ProgressToSync()
    {
        Progress.PlaySeconds = PlayedSeconds;
        return new ProgressSync { Stats = Progress.ToData(), Achievements = achievements.Order().ToList() };
    }

    private void LoadProgressSync(ProgressSync? sync)
    {
        if (sync == null)
        {
            return;
        }

        Progress.Load(sync.Stats);
        playSyncAt = playTime;
        achievements.UnionWith(sync.Achievements.Where(id => AchievementCatalog.Find(id) != null));
    }

    private void LoadProgressSave(SaveData save)
    {
        Progress.Load(save.Progress);
        achievements.UnionWith(save.Achievements.Where(id => AchievementCatalog.Find(id) != null));
    }

    private ProgressData ProgressSave()
    {
        Progress.PlaySeconds = PlayedSeconds;
        return Progress.ToData();
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcProgressEvent(int kind)
    {
        if (IsHost && built && kind is (int)ProgressEvent.Death or (int)ProgressEvent.SafeDrink)
        {
            ApplyProgress((ProgressEvent)kind);
            if (kind == (int)ProgressEvent.Death && Players.TryGetValue(Multiplayer.GetRemoteSenderId(), out PlayerActor? fallen))
            {
                RememberFallen(fallen.Zone, fallen.Position, fallen.DisplayName);
            }
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcProgress(string json)
    {
        if (built)
        {
            LoadProgressSync(JsonSerializer.Deserialize<ProgressSync>(json));
            Hud.RefreshJournal();
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcAchievement(string id)
    {
        if (built && AchievementCatalog.Find(id) != null && achievements.Add(id))
        {
            OnAchievement();
        }
    }
}
