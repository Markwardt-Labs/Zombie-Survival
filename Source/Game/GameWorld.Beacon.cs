namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly HashSet<int> finalRaiders = [];

    private int finalSpawned;

    private int finalWave;

    private float finalWaveTimer;

    private float finalClock;

    private float finalTick;

    private bool finalFought;

    /// <summary>Gets whether the alarm beacon is sounding and the final raid is under way.</summary>
    public bool FinalRaidActive => Campaign.Beacon == BeaconPhase.Raid;

    /// <summary>Returns why the beacon cannot be activated now, or null.</summary>
    public string? BeaconBlocker()
        => CurrentBuilding < 0 || CurrentBuilding != Campaign.Base ? "Only at the base" : BeaconPlan.Blocker(Campaign.Projects, Campaign.Beacon);

    /// <summary>Asks the host to sound the beacon.</summary>
    public void ActivateBeacon()
    {
        if (BeaconBlocker() == null)
        {
            CampaignAction("beacon");
        }
    }

    private int FinalDefense()
        => BeaconPlan.Defense(Campaign.Defense(), Survivors.GuardStrength, Campaign.Sites.Keys.Count(Campaign.IsConnected), Campaign.Outposts.Count(Survivors.IsManned));

    private void HostStartBeacon()
    {
        if (BeaconPlan.Blocker(Campaign.Projects, Campaign.Beacon) != null || Campaign.Base < 0)
        {
            return;
        }

        finalRaiders.Clear();
        finalSpawned = 0;
        finalWave = 0;
        finalWaveTimer = 0f;
        finalClock = 0f;
        finalTick = 0f;
        finalFought = false;
        raiders.Clear();
        raidSize = 0;
        raidWarned = false;
        ChangeCampaign(() => Campaign.Beacon = BeaconPhase.Raid, "THE BEACON SOUNDS");
        BroadcastNotice("The whole city is coming. Hold the base until every zombie is down.");
        BroadcastCue("siren");
    }

    /// <summary>Runs the final raid: waves of every zombie kind, the defenders' work and the outcome (host only).</summary>
    private void HostBeaconTick(float dt)
    {
        if (Campaign.Beacon != BeaconPhase.Raid || Campaign.Base < 0)
        {
            return;
        }

        int total = BeaconPlan.Count(Campaign.Threat());
        finalClock += dt;
        finalWaveTimer -= dt;
        if (finalWave < BeaconPlan.Waves && finalWaveTimer <= 0f)
        {
            finalWaveTimer = BeaconPlan.WaveInterval;
            SpawnFinalWave(BeaconPlan.WaveSize(total, finalWave));
            finalWave++;
            BroadcastBanner($"WAVE {finalWave} OF {BeaconPlan.Waves}", raidColor, 3f);
            BroadcastCue("wavehorn", finalWave >= BeaconPlan.Waves ? 1f : 0.7f);
        }

        finalRaiders.RemoveWhere(id => !Zombies.TryGetValue(id, out ZombieActor? z) || !z.Alive);
        finalTick += dt;
        if (finalTick >= BeaconPlan.DefenseTick && finalRaiders.Count > 0)
        {
            finalTick = 0f;
            bool present = PlayersAtBase();
            finalFought |= present;
            foreach (int id in finalRaiders.Take(BeaconPlan.Kills(FinalDefense(), present)).ToList())
            {
                if (Zombies.TryGetValue(id, out ZombieActor? zombie))
                {
                    BroadcastSound("die", zombie.Zone, zombie.Position);
                    RemoveZombie(zombie);
                }

                finalRaiders.Remove(id);
            }
        }

        if (finalWave >= BeaconPlan.Waves && finalRaiders.Count == 0)
        {
            ChangeCampaign(() => Campaign.Beacon = BeaconPhase.Won, "THE CITY IS SAFE");
            BroadcastNotice("The last of the horde is down. A few zombies still roam the city, but the hordes are over.");
            BroadcastCue("repelled");
            DespawnAllHordes();
        }
        else if (finalClock >= BeaconPlan.TimeLimit)
        {
            HostOverrun();
        }
    }

    private void SpawnFinalWave(int count)
    {
        BuildingInfo building = City.Buildings[Campaign.Base];
        for (int i = 0; i < count; i++)
        {
            float around = building.DoorX + (spawnRandom.Chance(0.5f) ? -1f : 1f) * spawnRandom.Range(500f, 1400f);
            Vector2? point = City.FindStreetPoint(spawnRandom, building.Street, new Vector2(around, CityMap.LaneY), 0f, 260f);
            if (point == null)
            {
                continue;
            }

            ZombieActor zombie = SpawnZombie(BeaconPlan.Roll(spawnRandom.Float()), building.Street, point.Value);
            zombie.Aggro = true;
            finalRaiders.Add(zombie.Id);
            finalSpawned++;
        }
    }

    private void HostOverrun()
    {
        foreach (int id in finalRaiders.ToList())
        {
            if (Zombies.TryGetValue(id, out ZombieActor? zombie))
            {
                RemoveZombie(zombie);
            }
        }

        finalRaiders.Clear();
        int lost = 0;
        foreach (string id in Manor.Stash.Where(s => s.Value > 0).Select(s => s.Key).ToList())
        {
            lost += Manor.Take(id, (int)MathF.Floor(Manor.Stash[id] * BeaconPlan.OverrunLoss));
        }

        BroadcastManor();
        ChangeCampaign(() => Campaign.Beacon = BeaconPhase.Idle, "THE BASE WAS OVERRUN");
        BroadcastNotice($"The horde carried off {lost} items before it scattered. Strengthen the defenses and sound the beacon again.");
        BroadcastCue("overrun");
    }

    private void DespawnAllHordes()
    {
        foreach (ZombieActor zombie in Zombies.Values.Where(z => z.Horde).ToList())
        {
            RemoveZombie(zombie);
        }

        hordeQueue = 0;
    }

    /// <summary>Gets how many raiders of the final raid are alive, for automated runs.</summary>
    public int DebugFinalRaiders => finalRaiders.Count;

    /// <summary>Skips ahead to the end of the final raid, for automated runs.</summary>
    public void DebugFinishFinalRaid()
    {
        finalWave = BeaconPlan.Waves;
        foreach (int id in finalRaiders.ToList())
        {
            if (Zombies.TryGetValue(id, out ZombieActor? zombie))
            {
                RemoveZombie(zombie);
            }
        }

        finalRaiders.Clear();
    }
}
