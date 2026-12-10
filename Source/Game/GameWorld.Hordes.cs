namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly List<HordeEntry> hordeEntries = [];

    private HordeSpec? hordeSpec;

    private HordeSpec? resumedHorde;

    private HordeProfile hordeProfile = HordeScaling.For(0, 1);

    private HordeAnchor[] waveAnchors = [];

    private float hordeProfileTimer;

    private float hordeClock;

    private int hordeWave = -1;

    private bool hordeLureOver = true;

    private bool hordeAnnounced;

    private (int Street, float X)? hordeLure;

    /// <summary>Gets the profile of hordes for the deepest district the players are in and the campaign group, with the difficulty on top.</summary>
    public HordeProfile HordeProfileNow()
        => HordeScaling.For(HordeScaling.TierOf(DeepestDistrict()), ZombieGroup).Frequent(Difficulty.HordeFrequency);

    /// <summary>Rolls a horde from the world seed, the number of the horde and the time, for the district the players have come to.</summary>
    private HordeSpec RollHorde()
    {
        bool storm = eventKind is WorldEventKind.Storm or WorldEventKind.Thunderstorm;
        hordeSpec = HordeSpecs.Roll(Seed, director.HordesSurvived, (int)PlayedSeconds, HordeProfileNow(), DeepestDistrict(), Players.Count, IsNightNow, storm, Difficulty);
        return hordeSpec;
    }

    /// <summary>How long after loading a horde that was under way is called again.</summary>
    private static readonly float hordeResumeSeconds = 15f;

    // What is left of the horde that was called or is under way, for the save: the dead still hunting with it and those yet to come (host only).
    private HordeSpec? HordeUnderWay()
    {
        if (resumedHorde != null)
        {
            return resumedHorde;
        }

        if (hordeSpec == null || !hordeAnnounced)
        {
            return null;
        }

        if (director.Phase == DirectorPhase.Warning)
        {
            return hordeSpec;
        }

        if (director.Phase != DirectorPhase.Horde)
        {
            return null;
        }

        List<(ZombieKind Kind, bool Active, bool Leader)> left =
        [
            .. Zombies.Values.Where(z => z.Horde && z.Alive).Select(z => (z.Kind, true, z.HordeLeader)),
            .. hordeEntries.Select(e => (e.Kind, e.Active, e.Leader)),
        ];
        int active = left.Count(z => z.Active);

        // The director calls a horde over with this few left.
        if (active <= 3)
        {
            return null;
        }

        left = [.. left.OrderByDescending(z => z.Leader).ThenByDescending(z => z.Active)];
        return hordeSpec with
        {
            Kinds = left.Select(z => z.Kind).ToList(),
            Active = active,
            HasLeader = left[0].Leader,
            Waves = Math.Max(1, hordeEntries.Select(e => e.Wave).Distinct().Count()),
            Lure = !hordeLureOver,
            Duration = Math.Max(45f, director.TimeLeft),
        };
    }

    // Takes up the horde a save was made in: the director calls it again after a short breath.
    private void ResumeHorde(HordeSpec? saved)
    {
        if (saved == null || saved.Kinds.Count == 0 || !saved.Kinds.All(Enum.IsDefined) || Campaign.Beacon == BeaconPhase.Won)
        {
            return;
        }

        resumedHorde = saved;
        director.Resume(hordeResumeSeconds);
    }

    // The horde to warn of: the one from the save, if one waits.
    private HordeSpec NextHorde()
    {
        if (resumedHorde is not { } saved)
        {
            return RollHorde();
        }

        resumedHorde = null;
        hordeSpec = saved;
        return saved;
    }

    /// <summary>Starts a rolled horde on the host: plans when each zombie comes and which are active, and sets how long the phase lasts.</summary>
    public void StartHorde(HordeSpec spec)
    {
        hordeSpec = spec;
        hordeEntries.Clear();
        hordeClock = 0f;
        hordeWave = -1;
        hordeLure = null;
        hordeLureOver = !spec.Lure;
        int[] waves = HordeSpawn.Waves(spec.Count, spec.Waves);
        SeededRandom random = SeededRandom.From(Seed, spec.Index, 0x41637469);
        List<int> order = [.. Enumerable.Range(spec.HasLeader ? 1 : 0, spec.Count - (spec.HasLeader ? 1 : 0))];
        random.Shuffle(order);
        HashSet<int> active = [.. order.Take(Math.Max(0, spec.Active - (spec.HasLeader ? 1 : 0)))];
        if (spec.HasLeader)
        {
            active.Add(0);
        }

        Dictionary<int, int> inWave = [];
        for (int i = 0; i < spec.Count; i++)
        {
            int index = inWave.GetValueOrDefault(waves[i]);
            inWave[waves[i]] = index + 1;
            hordeEntries.Add(new HordeEntry(i, spec.Kinds[i], active.Contains(i), spec.HasLeader && i == 0, waves[i], HordeSpawn.At(waves[i], index, spec.WaveGap)));
        }

        if (spec.Lure)
        {
            PlayerActor? loudest = Players.Values.Where(p => !p.Dead).OrderByDescending(NoiseOf).FirstOrDefault();
            if (loudest != null)
            {
                (int street, Vector2 point) = SpawnAnchor(loudest);
                hordeLure = (street, point.X);
            }
        }

        director.SetHordeLength(spec.Duration);
    }

    private void TickHorde(float dt)
    {
        hordeProfileTimer -= dt;
        if (hordeProfileTimer <= 0f)
        {
            hordeProfileTimer = 2f;
            hordeProfile = HordeProfileNow();
        }

        if (hordeSpec == null || (hordeEntries.Count == 0 && hordeLureOver))
        {
            return;
        }

        hordeClock += dt;
        if (!hordeLureOver && hordeClock >= hordeSpec.LureSeconds)
        {
            hordeLureOver = true;
            foreach (ZombieActor zombie in Zombies.Values)
            {
                if (zombie.Horde && zombie.Alive)
                {
                    zombie.Aggro = true;
                }
            }
        }

        int spawned = 0;
        while (hordeEntries.Count > 0 && hordeEntries[0].At <= hordeClock && spawned < 6)
        {
            HordeEntry entry = hordeEntries[0];
            hordeEntries.RemoveAt(0);
            if (entry.Wave != hordeWave)
            {
                hordeWave = entry.Wave;
                PrepareWave(entry.Wave);
            }

            if (waveAnchors.Length == 0)
            {
                hordeEntries.Clear();
                break;
            }

            SpawnHordeMember(entry, hordeSpec);
            spawned++;
        }
    }

    // Works out, when a wave begins, where the players are and how many of the wave go to each place: one anchor on a street for the players near each other in it.
    private void PrepareWave(int wave)
    {
        List<HordeAnchor> anchors = [];
        foreach (PlayerActor player in Players.Values.Where(p => !p.Dead))
        {
            (int street, Vector2 point) = SpawnAnchor(player);
            int found = anchors.FindIndex(a => a.Street == street && Math.Abs(a.X - point.X) < 500f);
            if (found >= 0)
            {
                anchors[found] = anchors[found] with { Weight = anchors[found].Weight + 1 };
            }
            else
            {
                anchors.Add(new HordeAnchor(street, point.X, 1));
            }
        }

        int members = hordeEntries.Count(e => e.Wave == wave) + 1;
        int[] shares = HordeSpawn.Split(members, [.. anchors.Select(a => a.Weight)]);
        for (int i = 0; i < anchors.Count; i++)
        {
            anchors[i] = anchors[i] with { Share = shares[i] };
        }

        waveAnchors = [.. anchors];
    }

    private void SpawnHordeMember(HordeEntry entry, HordeSpec spec)
    {
        int slot = Array.FindIndex(waveAnchors, a => a.Share > 0);
        if (slot < 0)
        {
            slot = 0;
        }

        HordeAnchor anchor = waveAnchors[slot];
        waveAnchors[slot] = anchor with { Share = anchor.Share - 1 };
        int side = HordeSpawn.Side(spec.Arrival, entry.Order, spawnRandom);
        Vector2? point = FindHordePoint(anchor, side, spec.Cohesion);
        if (point == null)
        {
            return;
        }

        ZombieActor zombie = SpawnZombie(entry.Kind, anchor.Street, point.Value);
        zombie.Horde = entry.Active;
        zombie.Aggression = spec.Aggression;
        zombie.Aggro = entry.Active && hordeLureOver;
        zombie.HordeLeader = entry.Leader;
        if (hordeLure is { } lure && !hordeLureOver && lure.Street == anchor.Street)
        {
            zombie.Lure(new Vector2(lure.X, CityMap.LaneY), Math.Max(5f, spec.LureSeconds - hordeClock));
        }
    }

    // A walkable point on the street out of the view of every player in it, on the side the arrival asks for and spread as the cohesion asks, or null when none is found.
    private Vector2? FindHordePoint(HordeAnchor anchor, int side, HordeCohesion cohesion)
    {
        ZoneInfo zone = City.Zones[anchor.Street];
        float[] watchers = [.. Players.Values.Where(p => !p.Dead && p.Zone == anchor.Street).Select(p => p.Position.X)];
        for (int attempt = 0; attempt < 40; attempt++)
        {
            int use = attempt >= 20 && side != 0 ? -side : side;
            float x = use == 0
                ? (spawnRandom.Chance(0.5f) ? zone.Floor.Position.X + spawnRandom.Range(10f, 160f) : zone.Floor.End.X - spawnRandom.Range(10f, 160f))
                : anchor.X + (use * HordeSpawn.Distance(cohesion, spawnRandom));
            x = Math.Clamp(x, zone.Floor.Position.X + 10f, zone.Floor.End.X - 10f);
            Vector2 point = new(x, spawnRandom.Range(zone.Floor.Position.Y + 14f, zone.Floor.End.Y - 10f));
            if (zone.CanStand(point) && HordeSpawn.IsOutOfView(x, watchers))
            {
                return point;
            }
        }

        return null;
    }

    /// <summary>Breaks the horde up when its leader dies: the zombies that were hunting stop and roam the street as ordinary zombies, and the ones still to come are not sent hunting either.</summary>
    private void BreakHorde()
    {
        foreach (ZombieActor zombie in Zombies.Values)
        {
            if (zombie.Horde)
            {
                zombie.Horde = false;
                zombie.HordeLeader = false;
                zombie.Aggro = false;
            }
        }

        foreach (HordeEntry entry in hordeEntries)
        {
            entry.Active = false;
        }
    }

    /// <summary>Forgets what is left to put down of a horde that has ended or was cleared.</summary>
    private void ClearHordePlan()
    {
        hordeEntries.Clear();
        hordeLureOver = true;
    }

    /// <summary>Where the zombies of a wave are put down: a street, the x of the players there and how many of the wave go there.</summary>
    private sealed record HordeAnchor(int Street, float X, int Weight)
    {
        public int Share { get; init; }
    }

    /// <summary>One zombie of a horde that is yet to be put down.</summary>
    private sealed class HordeEntry(int order, ZombieKind kind, bool active, bool leader, int wave, float at)
    {
        public int Order { get; } = order;

        public ZombieKind Kind { get; } = kind;

        public bool Active { get; set; } = active;

        public bool Leader { get; } = leader;

        public int Wave { get; } = wave;

        public float At { get; } = at;
    }
}
