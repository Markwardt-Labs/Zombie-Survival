namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly HashSet<int> raiders = [];

    private float raidTimer = 360f;

    private float raidClock;

    private float raidTick;

    private int raidSize;

    private bool raidWarned;

    private bool raidFought;

    private RaidType raidType;

    private RaidType lastRaidType;

    private int raidNumber;

    private float raidElapsed;

    private readonly List<(float At, List<ZombieKind?> Kinds)> raidWaves = [];

    private readonly HashSet<int> raidCallers = [];

    private RaidStage raidOutcome;

    private double raidOutcomeAt;

    /// <summary>Gets where the raid stands for the world status: the warning, the raid, or the flag or smoke of one that just ended (cosmetic, from state the host already has).</summary>
    private RaidStage CurrentRaidStage => RaidLook.StageOf(raidWarned, raiders.Count > 0 || raidSize > 0, raidOutcome, (float)(playTime - raidOutcomeAt));

    /// <summary>Gets the type of the raid that is on or was last, for the journal and for debugging.</summary>
    public RaidType CurrentRaidType => raidType;

    /// <summary>Gets whether a raid is on, from the warning to its end.</summary>
    public bool RaidActive => raidWarned || raiders.Count > 0 || raidSize > 0;

    /// <summary>Gets the whole defense of the base against raids: projects, guards, dogs, a demolitions expert and the garrison.</summary>
    public int BaseDefense => Defense;

    private int Defense => Campaign.Defense() + Survivors.GuardStrength + DogDefense + SpecialistEffects.Defense(HasSpecialist(Specialist.Demolitions)) + GarrisonRules.Defense(Campaign.HasProject(BaseProjects.Garrison), Progress.Raids);

    /// <summary>Runs the raid timer, the raid itself and its outcome (host only).</summary>
    private void HostRaidTick(float dt)
    {
        if (Campaign.Base < 0 || Campaign.Threat() <= 0 || !AftermathRules.RaidsComeIn(Campaign.Beacon))
        {
            return;
        }

        if (!RaidActive)
        {
            raidTimer -= dt;
            bool bell = Campaign.HasProject(BaseProjects.SentryBell);
            float warning = RaidPlan.WarningFor(bell, Campaign.HasProject(BaseProjects.Lookout));
            if (raidTimer <= warning)
            {
                raidWarned = true;
                raidClock = warning;
                raidType = ChooseRaidType();
                if (bell)
                {
                    BroadcastCue("alarmbell", 0.8f);
                }

                if (Campaign.HasProject(BaseProjects.Garrison))
                {
                    BroadcastCue("garrisonhorn", 0.6f);
                }

                foreach ((string sound, float volume) in RaidTypeRules.Telegraph(raidType))
                {
                    BroadcastCue(sound, volume);
                }
            }

            return;
        }

        raidClock -= dt;
        if (raidWarned && raidClock <= 0f)
        {
            StartRaid();
            return;
        }

        if (raidSize == 0)
        {
            return;
        }

        raiders.RemoveWhere(id => !Zombies.TryGetValue(id, out ZombieActor? z) || !z.Alive);
        raidElapsed += dt;
        CallRaidWaves();
        raidTick += dt;
        if (raidTick >= RaidPlan.DefenseTick && raiders.Count > 0)
        {
            raidTick = 0f;
            Defend();
        }

        if ((raiders.Count == 0 && raidWaves.Count == 0) || raidClock <= -RaidPlan.Duration)
        {
            EndRaid();
        }
    }

    private bool PlayersAtBase()
    {
        BuildingInfo building = City.Buildings[Campaign.Base];
        foreach (PlayerActor player in Players.Values)
        {
            if (player.Dead)
            {
                continue;
            }

            ZoneInfo zone = City.Zones[player.Zone];
            if (zone.IsRoom || zone.IsRoof ? zone.BuildingId == building.Id : zone.Id == building.Street && Math.Abs(player.Position.X - building.DoorX) < 700f)
            {
                return true;
            }
        }

        return false;
    }

    private RaidType ChooseRaidType()
    {
        BuildingInfo building = City.Buildings[Campaign.Base];
        bool tunnels = TunnelGates(building.Street).Count > 0;
        RaidType type = RaidTypeRules.Choose(ZombieGroup, lighting.Cycle.Hour, eventKind, tunnels, lastRaidType, SeededRandom.From(Seed, 5151, raidNumber).Float());
        raidNumber++;
        return type;
    }

    private List<GateInfo> TunnelGates(int street)
        => City.Zones[street].Gates.Where(g => g.Kind is GateKind.SubwayEntrance or GateKind.StationStairs or GateKind.Manhole or GateKind.LargeSewer or GateKind.Catacomb).ToList();

    private void StartRaid()
    {
        raidWarned = false;
        BuildingInfo building = City.Buildings[Campaign.Base];
        RaidType type = raidType;
        int count = (int)MathF.Max(1f, MathF.Round(FactionRules.RaidFactor(WardenRank) * SpecialistEffects.RaidFactor(HasSpecialist(Specialist.Demolitions)) * NightRules.Raiders(AftermathRules.Raiders(RaidTypeRules.Count(type, Difficulty.Raiders(EscalationRules.Raiders(RaidPlan.Count(Campaign.Threat(), ZombieGroup, Players.Count), DayNumber))), Campaign.Beacon), CampfireRules.IsNight(lighting.Cycle.Hour), Defense, Campaign.HasProject(BaseProjects.Floodlights))));
        raiders.Clear();
        raidCallers.Clear();
        raidWaves.Clear();
        raidElapsed = 0f;
        raidFought = PlayersAtBase();
        List<ZombieKind?> kinds = [];
        List<ZombieKind?> rest = [];
        foreach ((ZombieKind? kind, int amount) in RaidTypeRules.Compose(type, count, ZombieGroup))
        {
            bool leader = kind != null && RaidTypeRules.Leaders(type, count).Contains(kind.Value);
            for (int i = 0; i < amount; i++)
            {
                (leader ? kinds : rest).Add(kind);
            }
        }

        spawnRandom.Shuffle(rest);
        kinds.AddRange(rest);
        int taken = 0;
        IReadOnlyList<RaidWave> waves = RaidTypeRules.Waves(type);
        for (int w = 0; w < waves.Count; w++)
        {
            int size = w == waves.Count - 1 ? kinds.Count - taken : (int)MathF.Round(kinds.Count * waves[w].Share);
            List<ZombieKind?> part = kinds.Skip(taken).Take(size).ToList();
            taken += part.Count;
            raidWaves.Add((waves[w].Delay, part));
        }

        raidSize = 0;
        CallRaidWaves();
        raidClock = 0f;
        raidTick = 0f;
        lastRaidType = type;
        if (raidSize == 0)
        {
            EndRaid();
        }
    }

    // Spawns the waves whose time has come; a screamer that has been put down calls no more.
    private void CallRaidWaves()
    {
        while (raidWaves.Count > 0 && raidWaves[0].At <= raidElapsed)
        {
            if (raidWaves[0].At > 0f && raidCallers.Count > 0 && raidCallers.All(id => !Zombies.TryGetValue(id, out ZombieActor? caller) || !caller.Alive))
            {
                raidWaves.Clear();
                return;
            }

            List<ZombieKind?> kinds = raidWaves[0].Kinds;
            raidWaves.RemoveAt(0);
            for (int i = 0; i < kinds.Count; i++)
            {
                ZombieActor? zombie = SpawnRaider(kinds[i], i);
                if (zombie == null)
                {
                    continue;
                }

                zombie.Aggro = true;
                raiders.Add(zombie.Id);
                raidSize++;
                if (zombie.Kind == ZombieKind.Screamer && raidType == RaidType.ScreamerHorde)
                {
                    raidCallers.Add(zombie.Id);
                }
            }
        }
    }

    private ZombieActor? SpawnRaider(ZombieKind? kind, int index)
    {
        BuildingInfo building = City.Buildings[Campaign.Base];
        Vector2? point = RaiderPoint(building, index);
        if (point == null)
        {
            return null;
        }

        return SpawnZombie(kind ?? RollKind(ZombieSetting.Horde, building.Street), building.Street, point.Value);
    }

    private Vector2? RaiderPoint(BuildingInfo building, int index)
    {
        ZoneInfo zone = City.Zones[building.Street];
        Vector2? point = null;
        switch (RaidTypeRules.Approach(raidType))
        {
            case RaidApproach.BothEnds:
                float edge = index % 2 == 0 ? zone.Floor.Position.X + 20f : zone.Floor.End.X - 20f;
                point = City.FindStreetPoint(spawnRandom, building.Street, new Vector2(edge, CityMap.LaneY), 0f, 140f);
                break;
            case RaidApproach.Gates:
                List<GateInfo> gates = TunnelGates(building.Street);
                if (gates.Count > 0)
                {
                    GateInfo gate = gates[index % gates.Count];
                    float x = gate.Side is GateSide.West ? zone.Floor.Position.X + 20f : gate.Side is GateSide.East ? zone.Floor.End.X - 20f : gate.Position;
                    point = City.FindStreetPoint(spawnRandom, building.Street, new Vector2(x, CityMap.LaneY), 0f, 90f);
                }

                break;
        }

        return point ?? City.FindStreetPoint(spawnRandom, building.Street, new Vector2(building.DoorX, CityMap.LaneY), 420f, 800f);
    }

    private void Defend()
    {
        bool present = PlayersAtBase();
        raidFought |= present;
        int kills = Math.Min(raiders.Count, RaidPlan.Kills(Defense, present, raidType));
        foreach (int id in raiders.OrderBy(RaiderDistance).Take(kills).ToList())
        {
            if (Zombies.TryGetValue(id, out ZombieActor? zombie))
            {
                DefenderKill(zombie);
            }

            raiders.Remove(id);
        }
    }

    private void EndRaid()
    {
        int remaining = raiders.Count;
        foreach (int id in raiders.ToList())
        {
            if (Zombies.TryGetValue(id, out ZombieActor? zombie))
            {
                RemoveZombie(zombie);
            }
        }

        raiders.Clear();
        raidWaves.Clear();
        int total = raidSize;
        raidSize = 0;
        raidWarned = false;
        raidFought |= PlayersAtBase();
        raidTimer = AftermathRules.RaidInterval(Difficulty.RaidInterval(RaidPlan.Interval(Campaign.Threat())) * EscalationRules.IntervalFactor(DayNumber), Campaign.Beacon);
        lastRaidDay = DayNumber;
        if (total == 0)
        {
            return;
        }

        if (remaining == 0)
        {
            Manor.Deposit("scrap", Math.Max(1, total / 3));
            BroadcastManor();
            BroadcastCue("repelled");
            MarkRaidOutcome(RaidStage.Held);
            NoteProgress(ProgressEvent.RaidRepelled);
            NoteRaidRepelled(raidType);
            if (Campaign.Beacon == BeaconPhase.Won)
            {
                CountLiving("aftermathraids");
            }

            HostRaidHeld();
            return;
        }

        float share = raidFought ? 0f : RaidPlan.LossShare(remaining, total);
        if (share <= 0f)
        {
            BroadcastCue("repelled", 0.7f);
            MarkRaidOutcome(RaidStage.Held);
            NoteProgress(ProgressEvent.RaidRepelled);
            NoteRaidRepelled(raidType);
            HostRaidHeld();
            return;
        }

        int lost = 0;
        foreach (string id in Manor.Stash.Where(s => s.Value > 0).Select(s => s.Key).ToList())
        {
            int take = (int)MathF.Floor(Manor.Stash[id] * share);
            lost += Manor.Take(id, take);
        }

        BroadcastManor();
        BroadcastCue("overrun");
        MarkRaidOutcome(RaidStage.Overrun);
    }

    private void MarkRaidOutcome(RaidStage outcome)
    {
        raidOutcome = outcome;
        raidOutcomeAt = playTime;
    }
}
