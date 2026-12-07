namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly Color raidColor = new(1f, 0.55f, 0.35f);

    private readonly HashSet<int> raiders = [];

    private float raidTimer = 360f;

    private float raidClock;

    private float raidTick;

    private int raidSize;

    private bool raidWarned;

    private bool raidFought;

    /// <summary>Gets whether a raid is on, from the warning to its end.</summary>
    public bool RaidActive => raidWarned || raiders.Count > 0 || raidSize > 0;

    private int Defense => Campaign.Defense() + Survivors.GuardStrength;

    /// <summary>Runs the raid timer, the raid itself and its outcome (host only).</summary>
    private void HostRaidTick(float dt)
    {
        if (Campaign.Base < 0 || Campaign.Threat() <= 0 || Campaign.Beacon != BeaconPhase.Idle)
        {
            return;
        }

        if (!RaidActive)
        {
            raidTimer -= dt;
            if (raidTimer <= RaidPlan.Warning)
            {
                raidWarned = true;
                raidClock = RaidPlan.Warning;
                BroadcastBanner("RAIDERS ARE COMING FOR THE BASE", raidColor, 5f);
                BroadcastCue("raidhorn");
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
        raidTick += dt;
        if (raidTick >= RaidPlan.DefenseTick && raiders.Count > 0)
        {
            raidTick = 0f;
            Defend();
        }

        if (raiders.Count == 0 || raidClock <= -RaidPlan.Duration)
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
            if (zone.IsRoom ? zone.BuildingId == building.Id : zone.Id == building.Street && Math.Abs(player.Position.X - building.DoorX) < 700f)
            {
                return true;
            }
        }

        return false;
    }

    private void StartRaid()
    {
        raidWarned = false;
        BuildingInfo building = City.Buildings[Campaign.Base];
        int count = Difficulty.Raiders(RaidPlan.Count(Campaign.Threat(), ZombieGroup));
        raiders.Clear();
        raidFought = PlayersAtBase();
        for (int i = 0; i < count; i++)
        {
            Vector2? point = City.FindStreetPoint(spawnRandom, building.Street, new Vector2(building.DoorX, CityMap.LaneY), 420f, 800f);
            if (point == null)
            {
                continue;
            }

            ZombieActor zombie = SpawnZombie(RollKind(ZombieSetting.Horde, building.Street), building.Street, point.Value);
            zombie.Aggro = true;
            raiders.Add(zombie.Id);
        }

        raidSize = raiders.Count;
        raidClock = 0f;
        raidTick = 0f;
        if (raidSize == 0)
        {
            EndRaid();
        }
    }

    private void Defend()
    {
        bool present = PlayersAtBase();
        raidFought |= present;
        int kills = Math.Min(raiders.Count, RaidPlan.Kills(Defense, present));
        foreach (int id in raiders.Take(kills).ToList())
        {
            if (Zombies.TryGetValue(id, out ZombieActor? zombie))
            {
                BroadcastSound("die", zombie.Zone, zombie.Position);
                RemoveZombie(zombie);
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
        int total = raidSize;
        raidSize = 0;
        raidWarned = false;
        raidFought |= PlayersAtBase();
        raidTimer = Difficulty.RaidInterval(RaidPlan.Interval(Campaign.Threat()));
        if (total == 0)
        {
            return;
        }

        if (remaining == 0)
        {
            Manor.Deposit("scrap", Math.Max(1, total / 3));
            BroadcastManor();
            BroadcastBanner("RAID REPELLED", new Color(0.7f, 1f, 0.7f), 4f);
            BroadcastCue("repelled");
            NoteProgress(ProgressEvent.RaidRepelled);
            HostRaidHeld();
            return;
        }

        float share = raidFought ? 0f : RaidPlan.LossShare(remaining, total);
        if (share <= 0f)
        {
            BroadcastBanner("RAIDERS DRIVEN OFF", new Color(0.7f, 1f, 0.7f), 4f);
            BroadcastCue("repelled", 0.7f);
            NoteProgress(ProgressEvent.RaidRepelled);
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
        BroadcastBanner("THE BASE WAS RAIDED", raidColor, 5f);
        BroadcastCue("overrun");
        BroadcastNotice(lost > 0 ? $"Raiders carried off {lost} items. More guards and defenses would hold them." : "Raiders got in but found little. More guards and defenses would hold them.");
    }
}
