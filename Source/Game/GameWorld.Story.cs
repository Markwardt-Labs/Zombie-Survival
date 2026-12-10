namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly float bubbleHeight = 58f;

    private readonly HashSet<string> storyDone = [];

    private readonly Dictionary<int, CrewActor> crewActors = [];

    private readonly List<SpeechBubble> bubbles = [];

    private readonly List<string> recentBarks = [];

    private readonly Dictionary<int, double> barkReady = [];

    private readonly Dictionary<int, float> barkHealth = [];

    private double storyLastAt = double.NegativeInfinity;

    private double endingDueAt = -1.0;

    private double raidBarkUntil;

    private BarkSituation raidBarkSituation = BarkSituation.Raid;

    private RaidType heardRaid;

    /// <summary>Gets the type of the raid this machine last heard coming from its warning sound.</summary>
    public RaidType HeardRaid => heardRaid;

    private float storyTimer = 3f;

    private float barkTimer = 1f;

    private float crewTimer;

    private int crewZone = -1;

    private int crewSignature;

    private int barkCount;

    private bool storySynced;

    private bool endingSeen;

    private bool hostilesSeen;

    private bool barkNight;

    private bool barkStorm;

    private bool barkReadyToWatch;

    private bool nightFell;

    private bool stormStarted;

    private bool fogStarted;

    private bool heatStarted;

    private bool outageStarted;

    private bool barkOutage;

    private bool barkFog;

    private bool barkHeat;

    /// <summary>Gets the ids of the radio broadcasts that have gone out.</summary>
    public IReadOnlySet<string> StoryDone => storyDone;

    /// <summary>Gets whether the ending was already shown in this game.</summary>
    public bool EndingSeen => endingSeen;

    /// <summary>Gets whether the final raid is won, which is when the ending can be replayed.</summary>
    public bool CanReplayEnding => Campaign.Beacon == BeaconPhase.Won;

    /// <summary>Plays a broadcast that already went out again on this machine only: the tuning sound and the subtitles.</summary>
    public void ReplayStory(string id)
    {
        if (storyDone.Contains(id) && StoryCatalog.Find(id) is { } beat)
        {
            PlayBroadcast(beat);
        }
    }

    /// <summary>Shows the epilogue again on this machine, from the Journal.</summary>
    public void ReplayEnding()
    {
        if (CanReplayEnding)
        {
            OpenEnding();
        }
    }

    /// <summary>Returns the epilogue the ending shows now, written from how the game went.</summary>
    public Epilogue EpilogueNow()
    {
        IReadOnlyDictionary<PlayStat, int> stats = Campaign.Stats;
        return EpilogueBuilder.Build(new EpilogueInput
        {
            Players = Players.OrderBy(p => p.Key).Select(p => p.Value.DisplayName).ToList(),
            Survivors = Survivors.Members.Where(m => m.Specialist == null).Select(m => m.Name).ToList(),
            Specialists = Survivors.Specialists.Select(m => m.Name).ToList(),
            Days = Progress.Nights,
            Deaths = Progress.Deaths,
            CampsFreed = HostileCamps.Camps.Select(c => c.District).Distinct().Count(HostileCamps.IsFreed),
            CampsTotal = Math.Max(1, HostileCamps.Camps.Select(c => c.District).Distinct().Count()),
            DistrictsVisited = Progress.Districts.Count,
            DistrictsTotal = Enum.GetValues<District>().Length,
            Kills = stats.GetValueOrDefault(PlayStat.Kills),
            Outposts = Campaign.Outposts.Count,
            Hordes = stats.GetValueOrDefault(PlayStat.Hordes),
            Raids = Progress.Raids,
            Achievements = achievements.Count,
            AchievementsTotal = AchievementCatalog.All.Count,
            Difficulty = Difficulty.Name,
            PlaySeconds = PlayedSeconds,
            Seed = Seed,
        });
    }

    /// <summary>Starts the ending when the final raid was won and it was not shown yet. Called whenever the campaign changes, on every machine.</summary>
    private void WatchEnding()
    {
        if (Campaign.Beacon == BeaconPhase.Won && !endingSeen && endingDueAt < 0.0)
        {
            endingDueAt = playTime + 4.0;
        }
        else if (Campaign.Beacon != BeaconPhase.Won)
        {
            endingDueAt = -1.0;
        }
    }

    private void OpenEnding()
    {
        PlayCue("tune", 0.7f);
        Hud.ShowEnding(EpilogueNow(), () => Hud.CloseEnding(), () => LeaveToMenu());
    }

    private void LoadStorySave(SaveData save)
    {
        storyDone.UnionWith(save.StoryDone.Where(id => StoryCatalog.Find(id) != null));
        endingSeen = save.EndingSeen;
        if (storyDone.Count > 0)
        {
            storyLastAt = playTime - StoryPlan.MinGap + StoryPlan.LoadDelay;
        }
    }

    private StorySnapshot StorySnapshotNow()
    {
        HashSet<SourceKind> sources = ConnectedSources();
        hostilesSeen |= Hostiles.Values.Any(h => h.Alive && Players.Values.Any(p => p.Zone == h.Zone));
        return new StorySnapshot
        {
            BaseSet = Campaign.Base >= 0,
            Groups = Campaign.RevealedGroups(),
            Connected = sources.Count,
            Sources = sources,
            Nights = Progress.Nights,
            Hordes = director.HordesSurvived,
            Outposts = Campaign.Outposts.Count,
            Survivors = Survivors.RegularCount,
            Specialists = Survivors.SpecialistCount,
            Districts = Progress.Districts.Select(d => (District)d).ToHashSet(),
            HostilesSeen = hostilesSeen,
            CampsFreed = HostileCamps.Camps.Select(c => c.District).Distinct().Count(HostileCamps.IsFreed),
            BeaconParts = BaseProjects.BeaconCount(Campaign.Projects),
            Raids = Progress.Raids,
            FinalStarted = Campaign.Beacon is BeaconPhase.Raid or BeaconPhase.Won,
            FinalWon = Campaign.Beacon == BeaconPhase.Won,
            DaysSinceWin = DaysSinceWin,
        };
    }

    private void HostStoryTick(float dt)
    {
        storyTimer -= dt;
        if (storyTimer > 0f)
        {
            return;
        }

        storyTimer = 3f;
        HostNoteWinDay();
        if (Hud.EndingOpen || StoryPlan.Next(storyDone, StorySnapshotNow(), playTime, storyLastAt) is not { } beat)
        {
            return;
        }

        storyDone.Add(beat.Id);
        storyLastAt = playTime;
        PlayBroadcast(beat);
        if (HasPeers)
        {
            Rpc(nameof(RpcStoryBeat), beat.Id);
        }
    }

    private void PlayBroadcast(StoryBeat beat)
    {
        PlayCue("tune", 0.6f);
        Hud.ShowBroadcast(beat);
        Hud.RefreshJournal();
        float end = StoryPlan.TotalSeconds(beat) - StoryPlan.Linger;
        OpenContact(end);
        GetTree().CreateTimer(end).Timeout += () =>
        {
            if (GodotObject.IsInstanceValid(this) && built)
            {
                PlayCue("static", 0.35f);
            }
        };
    }

    private void HostSendStoryState(int peer)
        => RpcId(peer, nameof(RpcStoryState), string.Join(',', storyDone.Order()), endingSeen);

    /// <summary>Runs the story and the cosmetic life of the survivors every frame: the next broadcast (host), the ending, the crew in the base and the speech bubbles.</summary>
    private void UpdateStory(float dt)
    {
        if (Local == null)
        {
            return;
        }

        if (IsHost)
        {
            storySynced = true;
            HostStoryTick(dt);
        }

        WatchEnding();
        if (storySynced && Campaign.Beacon == BeaconPhase.Won && !endingSeen && endingDueAt >= 0.0 && playTime >= endingDueAt && !Hud.EndingOpen && !Hud.AnyPanelOpen)
        {
            endingSeen = true;
            OpenEnding();
        }

        UpdateCrew(dt);
        UpdateBarks(dt);
    }

    /// <summary>Shows the recruited survivors who are not in a party at work in the rooms of the base while the local player is inside it.</summary>
    private void UpdateCrew(float dt)
    {
        crewTimer -= dt;
        if (crewTimer > 0f)
        {
            return;
        }

        crewTimer = 0.8f;
        ZoneInfo zone = City.Zones[Local.Zone];
        List<SurvivorMember> wanted = CrewWanted(zone);
        float routineHour = lighting.Cycle.Hour;
        int signature = HashCode.Combine(zone.Id, wanted.Count, string.Join(',', wanted.Select(m => $"{m.Id}{m.Role}{m.Outpost}{m.Missed}{m.Sick}{RoutineOf(m, routineHour)}{(Requests.Bonus(m.Id) > 0f ? "+" : string.Empty)}")), BaseSpotsIn(zone.Id).Count());
        if (signature == crewSignature && crewZone == zone.Id)
        {
            return;
        }

        crewSignature = signature;
        int previousZone = crewZone;
        crewZone = zone.Id;
        foreach (CrewActor actor in crewActors.Values)
        {
            // A survivor who left the roster while the player watched (too many missed meals, or sent off) walks out of the base.
            if (previousZone == zone.Id && Survivors.Find(actor.MemberId) == null && !actor.IsDead)
            {
                actor.Depart(WayOut(zone, actor.Position));
                continue;
            }

            actor.GetParent()?.RemoveChild(actor);
            actor.QueueFree();
        }

        crewActors.Clear();
        Dictionary<int, Vector2> spots = CrewSpots(zone, wanted, routineHour);
        foreach (SurvivorMember member in wanted)
        {
            // A keeper stands watch at the outpost whatever the hour, so there is always someone to be seen and talked to there.
            bool keeper = KeepsOutpost(member);
            RoutineActivity activity = keeper ? RoutineActivity.Guarding : RoutineOf(member, routineHour);
            BaseSpot? station = keeper ? null : CrewStation(zone, member, activity);
            bool reaches = station is { } bench && BaseCrewRules.Reaches(spots[member.Id], bench.Foot, bench.Info.Width);
            CrewActor actor = new(this, member, zone.Id, spots[member.Id], activity, keeper, reaches);
            crewActors[member.Id] = actor;
            EntityParent(zone.Id).AddChild(actor);
            if (station is { } home)
            {
                actor.SetStation(home.Foot.X);
            }
        }

        SettleCrew(zone, wanted);
        StartScuffle(crewActors);
    }

    // The nearest door, doorway or gate of a zone: where a leaver walks to.
    private static Vector2 WayOut(ZoneInfo zone, Vector2 from)
    {
        IEnumerable<Vector2> exits = zone.Gates.Select(g => zone.Arrival(g)).Concat(zone.Doorways.Select(d => new Vector2(d.X, d.Y)));
        Vector2? best = exits.OrderBy(e => e.DistanceTo(from)).Cast<Vector2?>().FirstOrDefault();
        return best ?? new Vector2(from.X < zone.Width / 2f ? 0f : zone.Width, from.Y);
    }

    /// <summary>Gets whether a survivor is away keeping a claimed outpost, so they are shown there and nowhere else.</summary>
    internal bool KeepsOutpost(SurvivorMember member)
        => member.Role == SurvivorRole.Outpost && Campaign.Outposts.Contains(member.Outpost);

    // Whether a survivor is part of the life of the base: not out in a party and not away at an outpost.
    private bool LivesAtBase(SurvivorMember member)
        => member.Role != SurvivorRole.Party && !KeepsOutpost(member);

    /// <summary>Returns the recruited survivors who are shown in a zone at the hour of the day: those at work in the rooms of the base building, the yard or the roof, and the keepers of the outposts that stand here.</summary>
    private List<SurvivorMember> CrewWanted(ZoneInfo zone)
    {
        if (!zone.IsRoom)
        {
            // The garden and the watch are worked in the open of the base: the yard of the manor or the roof of a building.
            float outdoorHour = lighting.Cycle.Hour;
            return [.. Survivors.Members.Where(m => KeepsOutpost(m)
                ? MarkerGround.Of(City, m.Outpost)?.Zone == zone.Id
                : Campaign.Base >= 0 && LivesAtBase(m) && OutdoorStationZone(m, RoutineOf(m, outdoorHour)) == zone.Id)];
        }

        if (Campaign.Base >= 0 && zone.IsRoom && zone.BuildingId == Campaign.Base)
        {
            List<int> rooms = City.Buildings[Campaign.Base].Rooms.OrderBy(r => r).ToList();
            float hour = lighting.Cycle.Hour;
            return Survivors.Members.Where(m => LivesAtBase(m) && rooms.Count > 0 && RoutineRoom(m, rooms, hour) == zone.Id).ToList();
        }

        return [];
    }

    // Friends of the base stand together in the idle hours and face each other, rivals keep clear and face away, loners keep to themselves.
    private void SettleCrew(ZoneInfo zone, List<SurvivorMember> wanted)
    {
        if (wanted.Count == 0)
        {
            return;
        }

        Dictionary<int, (CrewMood Mood, float Other)> stances = [];
        for (int i = 0; i < wanted.Count; i++)
        {
            for (int j = i + 1; j < wanted.Count; j++)
            {
                CrewActor first = crewActors[wanted[i].Id];
                CrewActor second = crewActors[wanted[j].Id];
                if (KeepsOutpost(wanted[i]) || KeepsOutpost(wanted[j]))
                {
                    continue;
                }

                Bond bond = BondBetween(wanted[i].Id, wanted[j].Id);
                if (bond == Bond.Friends && SocialStanceRules.MayGather(first.Activity) && SocialStanceRules.MayGather(second.Activity))
                {
                    Vector2 spot = SocialStanceRules.FriendSpot(first.Position, second.MemberId);
                    if (!stances.ContainsKey(second.MemberId) && zone.NearestStandable(spot, 20f) is { } stand)
                    {
                        MoveCrew(zone, second, stand);
                    }

                    stances[first.MemberId] = (CrewMood.Friendly, second.Position.X);
                    stances[second.MemberId] = (CrewMood.Friendly, first.Position.X);
                }
                else if (bond == Bond.Rivals && !stances.ContainsKey(second.MemberId))
                {
                    Vector2 spot = SocialStanceRules.RivalSpot(second.Position, first.Position);
                    // One at their work stays at it and only turns away.
                    if (second.Pose == CrewPose.Stand && spot != second.Position && zone.NearestStandable(spot, 20f) is { } stand && Math.Abs(stand.X - first.Position.X) >= SocialStanceRules.RivalGap * 0.8f)
                    {
                        MoveCrew(zone, second, stand);
                    }

                    stances.TryAdd(first.MemberId, (CrewMood.Cold, second.Position.X));
                    stances[second.MemberId] = (CrewMood.Cold, first.Position.X);
                }
            }
        }

        foreach (SurvivorMember member in wanted)
        {
            CrewActor actor = crewActors[member.Id];
            actor.ZIndex = ActorLayer(zone.Id, actor.Position);
            if (stances.TryGetValue(member.Id, out (CrewMood Mood, float Other) stance))
            {
                actor.SetStance(stance.Mood, stance.Other);
            }
            else if (TemperamentRules.Of(member.Personality) == Temperament.Loner)
            {
                float nearest = wanted.Where(m => m.Id != member.Id).Select(m => crewActors[m.Id].Position.X).OrderBy(x => Math.Abs(x - actor.Position.X)).DefaultIfEmpty(zone.Width / 2f).First();
                actor.SetStance(CrewMood.Apart, nearest);
            }
            else
            {
                actor.SetStance(CrewMood.Plain, actor.Position.X);
            }
        }
    }

    // Friends and rivals shift where they stand, but never into somebody else.
    private void MoveCrew(ZoneInfo zone, CrewActor actor, Vector2 to)
    {
        List<Vector2> others = [.. crewActors.Values.Where(c => c != actor).Select(c => c.Position)];
        Vector2 spot = BaseCrewRules.Apart(new Vector2(MathF.Round(to.X), MathF.Round(to.Y)), others, at => CrewMayStand(zone, at));
        actor.Position = spot;
    }

    // A whole body fits, clear of the furniture and out of the ways through. Doors count as open, so every machine agrees.
    private static bool CrewMayStand(ZoneInfo zone, Vector2 at)
        => zone.CanStandBody(at, true) && zone.Gates.All(g => zone.Arrival(g).DistanceTo(at) > 24f) && zone.Doorways.All(d => Math.Abs(d.X - at.X) > d.HalfWidth + 4f || Math.Abs(d.Y - at.Y) > 14f);

    // The room a survivor is in at an hour: nobody while they sleep, otherwise the room of what they are doing, shifted by who they are so the base does not crowd one room.
    private int RoutineRoom(SurvivorMember member, List<int> rooms, float hour)
    {
        RoutineActivity activity = RoutineOf(member, hour);
        if (OutdoorStationZone(member, activity) >= 0)
        {
            return -1;
        }

        if (ScuffleHolds(member.Id, hour))
        {
            return rooms[0];
        }

        if ((member.Specialist != null || BaseCrewRules.NeedsStation(BaseCrewRules.PoseOf(activity, hour, member.Specialist)) || activity == RoutineActivity.Eating) && BaseStages.StationsFor(activity, member.Role, member.Trade, member.Specialist) is { Count: > 0 } stations && BaseSpots.Where(s => stations.Contains(s.Prop) && rooms.Contains(s.Zone) && s.Info.Stand == BaseStand.Floor).OrderBy(s => stations.ToList().IndexOf(s.Prop)).Cast<BaseSpot?>().FirstOrDefault() is { } post)
        {
            return post.Zone;
        }

        return RoutinePlan.Visible(activity) ? rooms[(RoutinePlan.RoomSlot(activity, rooms.Count) + (Math.Abs(member.Id) % 2 == 0 || activity == RoutineActivity.Guarding ? 0 : 1)) % rooms.Count] : -1;
    }

    // The prop a survivor works at in a zone: the first station of their activity, or nothing when the base has none there.
    private BaseSpot? CrewStation(ZoneInfo zone, SurvivorMember member, RoutineActivity activity)
    {
        IReadOnlyList<BaseProp> stations = BaseStages.StationsFor(activity, member.Role, member.Trade, member.Specialist);
        return BaseSpotsIn(zone.Id).Where(s => stations.Contains(s.Prop) && s.Info.Stand == BaseStand.Floor).OrderBy(s => stations.ToList().IndexOf(s.Prop)).ThenBy(s => s.Foot.X).Cast<BaseSpot?>().FirstOrDefault();
    }

    // The zone in the open of the base where a survivor works their activity at a station (the garden, the watch), or -1 when they work indoors or have no station out there.
    private int OutdoorStationZone(SurvivorMember member, RoutineActivity activity)
    {
        if (!BaseCrewRules.WorksOutdoors(activity) || !RoutinePlan.Visible(activity))
        {
            return -1;
        }

        IReadOnlyList<BaseProp> stations = BaseStages.StationsFor(activity, member.Role, member.Trade, member.Specialist);
        BaseSpot? spot = BaseSpots.Where(s => stations.Contains(s.Prop) && s.Info.Stand == BaseStand.Floor && !City.Zones[s.Zone].IsRoom).OrderBy(s => stations.ToList().IndexOf(s.Prop)).Cast<BaseSpot?>().FirstOrDefault();
        return spot?.Zone ?? -1;
    }

    // Where each of the crew of a zone stands, none on top of another. Every machine has the same roster, so all agree.
    private Dictionary<int, Vector2> CrewSpots(ZoneInfo zone, IReadOnlyList<SurvivorMember> wanted, float hour)
    {
        Dictionary<int, Vector2> spots = [];
        List<Vector2> taken = [];
        foreach (SurvivorMember member in wanted)
        {
            bool keeper = KeepsOutpost(member);
            RoutineActivity activity = keeper ? RoutineActivity.Guarding : RoutineOf(member, hour);
            CrewPose pose = keeper ? CrewPose.Watch : BaseCrewRules.PoseOf(activity, hour, member.Specialist);
            Vector2 spot = BaseCrewRules.Apart(CrewSpot(zone, member, activity), taken, at => CrewMayStand(zone, at), BaseCrewRules.RoomOf(pose));
            spots[member.Id] = spot;
            taken.Add(spot);
        }

        return spots;
    }

    private Vector2 CrewSpot(ZoneInfo zone, SurvivorMember member, RoutineActivity activity)
    {
        if (KeepsOutpost(member) && MarkerGround.Of(City, member.Outpost) is { } ground)
        {
            Vector2 post = ground.KeeperSpot;
            return zone.NearestStandable(post, 24f) is { } clear ? new Vector2(MathF.Round(clear.X), MathF.Round(clear.Y)) : post;
        }

        // At their station when the base has one: a cook at the stove, a crafter at the bench, a medic at the dressing table.
        if (CrewStation(zone, member, activity) is { } station)
        {
            Vector2 wanted = new(station.Foot.X + (((Math.Abs(member.Id) % 5) - 2) * 18f), station.Foot.Y + 14f);
            if (zone.NearestStandable(wanted, 24f) is { } stand)
            {
                return new Vector2(MathF.Round(stand.X), MathF.Round(stand.Y));
            }
        }

        SeededRandom random = SeededRandom.From(Seed, 131, member.Id);
        Vector2? fallback = null;
        for (int attempt = 0; attempt < 60; attempt++)
        {
            Vector2? point = zone.FreePoint(random, 40f, zone.Width - 40f);
            if (point == null)
            {
                continue;
            }

            Vector2 spot = new(MathF.Round(point.Value.X), MathF.Round(point.Value.Y));
            fallback ??= spot;
            if (zone.Gates.All(g => zone.Arrival(g).DistanceTo(spot) > 90f) && zone.Doorways.All(d => new Vector2(d.X, d.Y).DistanceTo(spot) > 40f))
            {
                return spot;
            }
        }

        return fallback ?? zone.Floor.GetCenter();
    }

    /// <summary>Notes a cue heard on this machine, so guards in the base can react to a raid horn or the beacon siren.</summary>
    private void OnCueHeard(string name)
    {
        NoteBaseEvent(name);
        if (name is "raidhorn" or "siren" or "wavehorn" or "howlswell" or "warhorn" or "sirenwail" or "rumble" or "scream" or "hiss")
        {
            raidBarkUntil = playTime + 12.0;
            raidBarkSituation = name switch
            {
                "howlswell" => CampfireRules.IsNight(lighting.Cycle.Hour) ? BarkSituation.RaidNight : BarkSituation.RaidCrawlers,
                "warhorn" => BarkSituation.RaidArmor,
                "sirenwail" => BarkSituation.RaidSwarm,
                "rumble" => BarkSituation.RaidSiege,
                "scream" => BarkSituation.RaidCaller,
                "hiss" => BarkSituation.RaidSpit,
                _ => BarkSituation.Raid,
            };
            heardRaid = raidBarkSituation switch
            {
                BarkSituation.RaidCrawlers => RaidType.CrawlerTide,
                BarkSituation.RaidArmor => RaidType.ArmoredPush,
                BarkSituation.RaidSwarm => RaidType.RunnerSwarm,
                BarkSituation.RaidSiege => RaidType.TunnelSiege,
                BarkSituation.RaidNight => RaidType.NightRaid,
                BarkSituation.RaidCaller => RaidType.ScreamerHorde,
                BarkSituation.RaidSpit => RaidType.SpitterVolley,
                _ => heardRaid,
            };
        }
    }

    private void UpdateBarks(float dt)
    {
        barkTimer -= dt;
        if (barkTimer > 0f)
        {
            return;
        }

        barkTimer = 0.5f;
        bubbles.RemoveAll(b => !GodotObject.IsInstanceValid(b) || b.Done);
        bool night = CampfireRules.IsNight(lighting.Cycle.Hour);
        bool storm = WorldEventPlan.Rains(eventKind);
        nightFell = barkReadyToWatch && night && !barkNight;
        stormStarted = barkReadyToWatch && storm && !barkStorm;
        bool fog = eventKind == WorldEventKind.Fog;
        bool heat = eventKind == WorldEventKind.Heatwave;
        fogStarted = barkReadyToWatch && fog && !barkFog;
        heatStarted = barkReadyToWatch && heat && !barkHeat;
        bool outage = eventKind == WorldEventKind.PowerOutage;
        outageStarted = barkReadyToWatch && outage && !barkOutage;
        barkFog = fog;
        barkHeat = heat;
        barkOutage = outage;
        barkNight = night;
        barkStorm = storm;
        barkReadyToWatch = true;
        if (!GameSettings.Current.Barks || Local.Dead)
        {
            return;
        }

        int zone = Local.Zone;
        foreach (PartyActor member in partyActors.Values)
        {
            if (member.Zone == zone)
            {
                BarkParty(member);
            }
        }

        foreach (SurvivorActor waiting in survivorActors.Values)
        {
            if (waiting.Encounter.Zone == zone)
            {
                BarkWaiting(waiting);
            }
        }

        foreach (CrewActor crew in crewActors.Values)
        {
            BarkCrew(crew);
        }

        foreach (HostileActor hostile in Hostiles.Values)
        {
            if (hostile.Alive && hostile.Zone == zone && hostile.Position.DistanceTo(Local.Position) < 260f && Chance(0.12f))
            {
                Speak(20_000_000 + hostile.Id, hostile, BarkSituation.Taunt, null, null, City.Zones[zone].District);
            }
        }

        BarkReturnees(zone);
        if (traderActor != null && traderActor.Visit.Zone == zone && traderActor.Position.DistanceTo(Local.Position) < 200f && Chance(0.35f))
        {
            Speak(30_000_000, traderActor, BarkSituation.Greeting, null, null, City.Zones[zone].District);
        }
    }

    private void BarkParty(PartyActor member)
    {
        if (member.Down || Math.Abs(member.Position.X - Local.Position.X) > 340f)
        {
            return;
        }

        SurvivorMember? roster = Survivors.Find(member.Id);
        Specialist? specialist = roster?.Specialist;
        float before = barkHealth.GetValueOrDefault(member.Id, member.Health);
        barkHealth[member.Id] = member.Health;
        BarkSituation? situation = null;
        if (member.Health < before - 0.5f)
        {
            situation = BarkSituation.Hurt;
        }
        else if (member.Health < PartyRules.MaxHealth * 0.35f && Chance(0.5f))
        {
            situation = BarkSituation.LowHealth;
        }
        else if (ZombieNear(member.Zone, member.Position, 280f) && Chance(0.7f))
        {
            situation = BarkSituation.Zombie;
        }
        else if (nightFell && Chance(0.6f))
        {
            situation = BarkSituation.Night;
        }
        else if (stormStarted && Chance(0.6f))
        {
            situation = BarkSituation.Rain;
        }
        else if (fogStarted && Chance(0.6f))
        {
            situation = BarkSituation.Fog;
        }
        else if (heatStarted && Chance(0.6f))
        {
            situation = BarkSituation.Heat;
        }
        else if (outageStarted && Chance(0.6f))
        {
            situation = BarkSituation.Outage;
        }
        else if (LootNear(member.Zone, member.Position) && Chance(0.12f))
        {
            situation = BarkSituation.Loot;
        }
        else if (specialist != null && Chance(0.05f))
        {
            situation = BarkSituation.Job;
        }
        else if (Chance(0.05f))
        {
            situation = BarkSituation.Idle;
        }

        if (situation is { } chosen)
        {
            Speak(member.Id, member, chosen, member.Trade, specialist, City.Zones[member.Zone].District);
        }
    }

    private void BarkWaiting(SurvivorActor waiting)
    {
        SurvivorEncounter encounter = waiting.Encounter;
        if (Math.Abs(waiting.Position.X - Local.Position.X) > 240f || Survivors.IsGone(encounter.Id) || waiting.Down || waiting.Stance != SurvivorStance.Calm)
        {
            return;
        }

        if (BuildingHeld(encounter.Home))
        {
            if (Chance(0.2f))
            {
                Speak(encounter.Id, waiting, BarkSituation.Cower, encounter.Trade, encounter.Specialist);
            }
        }
        else if (Chance(0.06f) && (Chance(0.5f) || !BarkStory(waiting)))
        {
            Speak(encounter.Id, waiting, encounter.Specialist != null && Chance(0.5f) ? BarkSituation.Job : BarkSituation.Idle, encounter.Trade, encounter.Specialist, City.Zones[encounter.Zone].District);
        }
    }

    private void BarkCrew(CrewActor crew)
    {
        SurvivorMember? member = Survivors.Find(crew.MemberId);
        if (member == null || Math.Abs(crew.Position.X - Local.Position.X) > 340f)
        {
            return;
        }

        BarkSituation? situation = null;
        if (playTime < raidBarkUntil && (crew.Role == SurvivorRole.Guard || Chance(0.35f)))
        {
            situation = raidBarkSituation;
        }
        // A keeper is away from the beds, the table and the others, so only what happens around them is on their mind.
        else if (!crew.Keeper && RoutinePlan.Bark(RoutineOf(member, lighting.Cycle.Hour), lighting.Cycle.Hour) is { } routine && Chance(0.18f * TemperamentRules.BarkFactor(TemperamentRules.Of(member.Personality))))
        {
            situation = routine;
        }
        else if (!crew.Keeper && playTime < baseEventBarkUntil && Chance(0.5f))
        {
            situation = baseEventBark;
        }
        else if (!crew.Keeper && (BondsOf(member).Friend || BondsOf(member).Rival) && Chance(0.04f))
        {
            situation = BondsOf(member).Friend ? BarkSituation.Friends : BarkSituation.Rivals;
        }
        else if (CurrentStanding.Tier >= StandingTier.Known && Chance(0.05f))
        {
            situation = BarkSituation.Deeds;
        }
        else if (nightFell && Chance(0.5f))
        {
            situation = BarkSituation.Night;
        }
        else if (stormStarted && Chance(0.5f))
        {
            situation = BarkSituation.Rain;
        }
        else if (fogStarted && Chance(0.5f))
        {
            situation = BarkSituation.Fog;
        }
        else if (heatStarted && Chance(0.5f))
        {
            situation = BarkSituation.Heat;
        }
        else if (outageStarted && Chance(0.5f))
        {
            situation = BarkSituation.Outage;
        }
        else if (ZombieNear(crew.Zone, crew.Position, 300f) && Chance(0.5f))
        {
            situation = BarkSituation.Zombie;
        }
        else if (!crew.Keeper && Chance(0.1f) && RemarkOn(crew))
        {
            return;
        }
        else if (HomecomingStage > 0 && Chance(0.04f))
        {
            situation = BarkSituation.Homecoming;
        }
        else if (member.Specialist != null && Chance(0.07f))
        {
            situation = BarkSituation.Job;
        }
        else if (Chance(0.06f))
        {
            situation = BarkSituation.Idle;
        }

        if (situation is { } chosen)
        {
            Speak(member.Id, crew, chosen, member.Trade, member.Specialist);
        }
    }

    private bool ZombieNear(int zone, Vector2 position, float range)
        => Zombies.Values.Any(z => z.Zone == zone && z.State is not (ZombieState.Dead or ZombieState.Dormant or ZombieState.Rising) && z.Position.DistanceTo(position) < range);

    private bool LootNear(int zone, Vector2 position)
        => City.Zones[zone].IsRoom && City.Zones[zone].Containers.Any(c => c.UsePoint.DistanceTo(position) < 120f && !searchedSet.Contains(ContainerKey(zone, c.Id)));

    private static bool Chance(float probability)
        => GD.Randf() < probability;

    private bool Speak(int speakerId, Node2D speaker, BarkSituation situation, SurvivorTrade? trade, Specialist? specialist, District? district = null)
    {
        if (!BarkPlan.MayShow(GameSettings.Current.Barks, bubbles.Count(b => GodotObject.IsInstanceValid(b) && !b.Done), playTime, barkReady.GetValueOrDefault(speakerId)))
        {
            return false;
        }

        barkCount++;
        IReadOnlyList<string> lines = BarkPlan.Lines(situation, trade, specialist);
        if (district is { } where)
        {
            lines = [.. lines, .. BarkPlan.Around(situation, where, CampfireRules.IsNight(lighting.Cycle.Hour), WorldEventPlan.Rains(eventKind))];
        }

        // A gang member mostly speaks as one of its gang.
        if (situation == BarkSituation.Taunt && speaker is HostileActor hostile && BarkPlan.GangTaunts(hostile.Gang) is { Count: > 0 } own && Chance(0.7f))
        {
            lines = own;
        }

        if (BarkPlan.PickFresh(lines, (speakerId * 7919) + barkCount, recentBarks) is not { } text)
        {
            return false;
        }

        return Say(speakerId, speaker, text);
    }

    /// <summary>Makes a figure say a line in a speech bubble, unless barks are off, too many bubbles are up or the speaker spoke a moment ago. Returns whether the bubble was shown.</summary>
    public bool Say(int speakerId, Node2D speaker, string text)
    {
        if (!BarkPlan.MayShow(GameSettings.Current.Barks, bubbles.Count(b => GodotObject.IsInstanceValid(b) && !b.Done), playTime, barkReady.GetValueOrDefault(speakerId)))
        {
            return false;
        }

        barkCount++;
        barkReady[speakerId] = playTime + BarkPlan.Cooldown((speakerId * 104729) + barkCount);
        SpeechBubble bubble = new(text, bubbleHeight);
        speaker.AddChild(bubble);
        bubbles.Add(bubble);
        recentBarks.Add(text);
        if (recentBarks.Count > BarkPlan.Remembered)
        {
            recentBarks.RemoveAt(0);
        }

        return true;
    }

    /// <summary>Makes a figure call out something that cannot wait, such as that they are down: whatever they were saying is dropped and the pause between their lines does not count. Returns whether a bubble was shown.</summary>
    public bool CallOut(int speakerId, Node2D speaker, string text)
    {
        barkReady.Remove(speakerId);
        foreach (SpeechBubble old in bubbles.Where(b => GodotObject.IsInstanceValid(b) && b.GetParent() == speaker))
        {
            speaker.RemoveChild(old);
            old.QueueFree();
        }

        bubbles.RemoveAll(b => !GodotObject.IsInstanceValid(b) || b.IsQueuedForDeletion());
        return Say(speakerId, speaker, text);
    }

    /// <summary>Makes a figure say a line of a situation at once, for automated runs. Returns whether a bubble was shown.</summary>
    public bool DebugBark(Node2D speaker, BarkSituation situation, SurvivorTrade? trade = null, Specialist? specialist = null)
    {
        barkReady.Clear();
        return Speak(40_000_000 + barkCount, speaker, situation, trade, specialist);
    }

    /// <summary>Marks broadcasts as heard without playing them, for automated runs.</summary>
    public void DebugMarkStory(IEnumerable<string> ids)
    {
        storyDone.UnionWith(ids.Where(id => StoryCatalog.Find(id) != null));
        Hud.RefreshJournal();
    }

    /// <summary>Gets the figures of the survivors at work in the base room the local player is in, for automated runs.</summary>
    public IReadOnlyCollection<CrewActor> DebugCrew => crewActors.Values;

    /// <summary>Gets how many speech bubbles are up, for automated runs.</summary>
    public int DebugBubbleCount => bubbles.Count(b => GodotObject.IsInstanceValid(b) && !b.Done);

    /// <summary>Gives the recruited survivors roles in turn and makes the crew figures appear at once, for automated runs.</summary>
    public void DebugCrewRoles(params SurvivorRole[] roles)
    {
        int index = 0;
        foreach (SurvivorMember member in Survivors.Members.ToList())
        {
            Survivors.TrySetRole(member.Id, roles[index++ % roles.Length], -1, Local.DisplayName);
        }

        BroadcastSurvivors();
        crewTimer = 0f;
    }

    /// <summary>Makes the guards of the base react to a raid horn, for automated runs.</summary>
    public void DebugRaidWarning()
    {
        raidBarkUntil = playTime + 12.0;
        raidBarkSituation = BarkSituation.Raid;
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcStoryBeat(string id)
    {
        if (built && StoryCatalog.Find(id) is { } beat)
        {
            storyDone.Add(id);
            PlayBroadcast(beat);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcStoryState(string done, bool ending)
    {
        if (!built)
        {
            return;
        }

        storyDone.UnionWith(done.Split(',', StringSplitOptions.RemoveEmptyEntries).Where(id => StoryCatalog.Find(id) != null));
        endingSeen |= ending;
        storySynced = true;
        Hud.RefreshJournal();
        WatchEnding();
    }
}
