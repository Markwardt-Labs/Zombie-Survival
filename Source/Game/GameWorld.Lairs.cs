namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly HashSet<int> lairZones = [];

    private float lairTimer;

    /// <summary>Looks every second for players in a street or tunnel whose ambushers are not yet in place (host only).</summary>
    private void TickLairs(float dt)
    {
        lairTimer -= dt;
        if (lairTimer > 0f)
        {
            return;
        }

        lairTimer = 1f;
        foreach (PlayerActor player in Players.Values.Where(p => !p.Dead).ToList())
        {
            ZoneInfo zone = City.Zones[player.Zone];
            if (zone.IsStreetLike && lairZones.Add(zone.Id))
            {
                HostEnsureLairs(zone);
            }
        }
    }

    /// <summary>Lays the ambushers of a street or tunnel to rest, out of sight: stalkers in the dark of the subway and the station exits, crawlers under the rubble of the medical district and swimmers in the water of the large sewer. They rise when a player comes close.</summary>
    public void HostEnsureLairs(ZoneInfo zone)
    {
        SeededRandom random = SeededRandom.From(Seed, 311, zone.Id);
        int group = ZombieGroup;
        List<(ZombieKind Kind, float X)> sites = [];
        if (zone.Kind == ZoneKind.Tunnel && zone.Access == AccessType.Subway)
        {
            for (float x = 420f; x < zone.Width - 300f; x += 520f)
            {
                sites.Add((ZombieKind.Stalker, x + random.Range(-90f, 90f)));
            }
        }
        else if (zone.Kind == ZoneKind.Street && zone.District == District.Downtown)
        {
            foreach (GateInfo gate in zone.Gates.Where(g => g.Kind == GateKind.StationStairs))
            {
                sites.Add((ZombieKind.Stalker, gate.Position + random.Range(120f, 240f) * (random.Chance(0.5f) ? 1f : -1f)));
            }
        }
        else if (zone.Kind == ZoneKind.Street && zone.District == District.Medical)
        {
            foreach (RubbleSite heap in City.Rubble.Where(r => r.Zone == zone.Id))
            {
                sites.Add((ZombieKind.Crawler, heap.X - 70f));
                sites.Add((ZombieKind.Crawler, heap.X + 70f));
            }
        }
        else if (zone.Kind == ZoneKind.Tunnel && zone.Access == AccessType.LargeSewer)
        {
            float last = -1000f;
            foreach (StreetProp water in zone.StreetProps.Where(p => p.Id == "flood_water").OrderBy(p => p.Position.X))
            {
                if (water.Position.X - last >= 450f && sites.Count < 6)
                {
                    sites.Add((ZombieKind.Swimmer, water.Position.X));
                    last = water.Position.X;
                }
            }

            for (float x = 500f; x < zone.Width - 300f && sites.Count < 8; x += 900f)
            {
                sites.Add((ZombieKind.Swimmer, x + random.Range(-80f, 80f)));
            }
        }

        int total = Difficulty.Zombies(ZombieRoster.Scale(sites.Count, group, sites.Count + 4, zone.District, Players.Count));
        for (int i = sites.Count; i < total; i++)
        {
            sites.Add((sites[i % sites.Count].Kind, random.Range(200f, zone.Width - 200f)));
        }

        foreach ((ZombieKind kind, float x) in sites)
        {
            Vector2? point = zone.FreePoint(random, Math.Clamp(x - 30f, 30f, zone.Width - 30f), Math.Clamp(x + 30f, 30f, zone.Width - 30f));
            if (point == null)
            {
                continue;
            }

            ZombieActor zombie = SpawnZombie(kind, zone.Id, point.Value);
            zombie.MakeDormant(true);
        }
    }

    /// <summary>Lets a hive mother birth a walker or a crawler beside itself while a player is near and fewer than the cap of its brood live (host only).</summary>
    public void HostHiveBirth(ZombieActor mother)
    {
        if (!mother.Alive || !ZombieRules.HiveMayBirth(Zombies.Values.Count(z => z.Parent == mother.Id && z.Alive)))
        {
            return;
        }

        if (!PlayersInZone(mother.Zone).Any(p => !p.Dead && p.Position.DistanceTo(mother.Position) < ZombieRules.HiveRange))
        {
            return;
        }

        ZoneInfo zone = City.Zones[mother.Zone];
        for (int attempt = 0; attempt < 12; attempt++)
        {
            Vector2 point = mother.Position + new Vector2(spawnRandom.Range(-60f, 60f), spawnRandom.Range(-14f, 14f));
            if (!zone.CanStand(point) || point.DistanceTo(mother.Position) < 22f)
            {
                continue;
            }

            ZombieActor child = SpawnZombie(ZombieRules.HiveKind(spawnRandom.Float()), mother.Zone, point);
            child.Parent = mother.Id;
            child.Aggro = true;
            child.HomeBuilding = mother.HomeBuilding;
            BroadcastSound("pulse", mother.Zone, mother.Position);
            BroadcastFx(mother.Zone, mother.Position + new Vector2(0f, -10f), FxKind.Blood);
            return;
        }
    }

    /// <summary>Hits every player near a point with the shock wave of a dying grinder and slows them (host only).</summary>
    private void ShockWave(int zone, Vector2 center)
    {
        BroadcastSound("boom", zone, center);
        BroadcastFx(zone, center + new Vector2(0f, -8f), FxKind.Dust);
        BroadcastFx(zone, center + new Vector2(-20f, -8f), FxKind.Dust);
        BroadcastFx(zone, center + new Vector2(20f, -8f), FxKind.Dust);
        BroadcastFx(zone, center, FxKind.Scare);
        BroadcastFx(zone, center, FxKind.Shock);
        foreach (PlayerActor player in PlayersInZone(zone).Where(p => !p.Dead).ToList())
        {
            Vector2 delta = player.Position - center;
            float distance = MathF.Sqrt((delta.X * delta.X) + (delta.Y * delta.Y * 4f));
            float damage = ZombieRules.BlastAt(distance);
            if (damage > 0f)
            {
                hurtCooldowns[player.PeerId] = 0f;
                HurtPlayer(player, damage, delta.X >= 0f ? 1f : -1f);
                SlowPlayer(player, ZombieRules.BlastSlow);
            }
        }
    }
}
