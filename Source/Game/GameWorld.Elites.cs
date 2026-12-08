namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Gets the elite guardians of the sources and which of them are dead.</summary>
    public EliteRoster Elites { get; private set; } = null!;

    private void InitElites()
    {
        Elites = new EliteRoster(ElitePlan.Plan(City.Sources, Seed));
        Campaign.GuardedByElite = Elites.Guarded;
    }

    /// <summary>Puts the elite of a source building in the middle of its ground floor when someone goes in, unless it is dead or already there (host only).</summary>
    private void HostEnsureElite(BuildingInfo building)
    {
        EliteSpawn? plan = Elites.In(building.Id);
        if (plan == null || Elites.IsKilled(plan.Source) || building.Rooms.Count == 0 || Zombies.Values.Any(z => z.EliteSource == plan.Source))
        {
            return;
        }

        ZoneInfo room = City.Zones[building.Rooms[0]];
        ZombieActor elite = SpawnZombie(plan.Kind, room.Id, EliteSpot(room));
        elite.HomeBuilding = building.Id;
        elite.MakeElite(plan.Source, ZombieGroup);
    }

    /// <summary>Returns the spot of a ground floor closest to its middle that can be stood on and is clear of the doors, the same on every run.</summary>
    public static Vector2 EliteSpot(ZoneInfo room)
    {
        Vector2 middle = new(room.Width / 2f, (room.Floor.Position.Y + room.Floor.End.Y) / 2f);
        Vector2 best = middle;
        float bestScore = float.MaxValue;
        for (int dx = -12; dx <= 12; dx++)
        {
            for (int dy = -3; dy <= 3; dy++)
            {
                Vector2 point = middle + new Vector2(dx * 24f, dy * 14f);
                if (!room.CanStand(point) || room.Gates.Any(g => room.Arrival(g).DistanceTo(point) < 110f))
                {
                    continue;
                }

                float score = Math.Abs(dx * 24f) + (Math.Abs(dy) * 10f);
                if (score < bestScore)
                {
                    bestScore = score;
                    best = point;
                }
            }
        }

        return best;
    }

    private void HostEliteKilled(ZombieActor zombie)
    {
        if (zombie.EliteSource is not { } source || !Elites.Kill(source))
        {
            return;
        }

        if (Players.ContainsKey(zombie.LastAttacker))
        {
            BroadcastScene(WorldSceneKind.LootBag, zombie.Zone, zombie.Position, Players[zombie.LastAttacker].Position);
            List<(string Id, int Count)> drops = ElitePlan.Loot(zombie.Kind, Seed);
            if (ClaimLegend(LegendaryRules.EliteDrop(zombie.Kind)) is { } legend)
            {
                drops.Add(legend);
            }

            string json = JsonSerializer.Serialize(drops.Select(d => new[] { d.Id, d.Count.ToString(System.Globalization.CultureInfo.InvariantCulture) }).ToList());
            if (zombie.LastAttacker == Multiplayer.GetUniqueId())
            {
                GrantLoot(json);
            }
            else
            {
                RpcId(zombie.LastAttacker, nameof(RpcLoot), json);
            }
        }

        BroadcastEliteData();
    }

    private void BroadcastEliteData()
    {
        OnCampaignChanged();
        if (HasPeers)
        {
            Rpc(nameof(RpcEliteData), JsonSerializer.Serialize(Elites.ToData()));
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcEliteData(string json)
    {
        EliteData? data = JsonSerializer.Deserialize<EliteData>(json);
        if (data != null && built)
        {
            Elites.Load(data);
            OnCampaignChanged();
        }
    }
}
