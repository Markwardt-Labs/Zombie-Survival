namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly List<(DogSpot Spot, double Until)> packDogs = [];

    private int nextPackId = 1000;

    /// <summary>Gets how many strays of a dog pack are out in the streets and not yet befriended.</summary>
    public int PackDogCount => packDogs.Count(p => !Dogs.HasAdopted(p.Spot.Id));

    /// <summary>Hungry strays turn up together in a street, a few steps from each other, with a couple of the dead drawn by the barking (host only). Only one pack is out at a time.</summary>
    private bool LeaveDogPack(int street, Vector2 around)
    {
        if (PackDogCount > 0)
        {
            return false;
        }

        Vector2? lead = City.FindStreetPoint(spawnRandom, street, around, 240f, 480f);
        if (lead == null)
        {
            return false;
        }

        nextPackId = Math.Max(nextPackId, Math.Max(1000, Dogs.Members.Select(m => m.Id).DefaultIfEmpty(0).Max() + 1));
        List<DogSpot> spots = [];
        int count = spawnRandom.Int(2, WorldEventPlan.MaxPackDogs + 1);
        for (int i = 0; i < count; i++)
        {
            Vector2? point = i == 0 ? lead : null;
            for (int attempt = 0; i > 0 && attempt < 8 && point == null; attempt++)
            {
                // Each stray waits on ground of its own, so no two are drawn through each other.
                Vector2? tried = City.FindStreetPoint(spawnRandom, street, lead.Value, 40f, 110f);
                point = tried is { } at && !spots.Any(s => FeralRules.Crowds(s.Position, at)) ? tried : null;
            }

            if (point == null)
            {
                continue;
            }

            int id = nextPackId++;
            int dogSeed = SeededRandom.From(Seed, 8012, id).Int(1, int.MaxValue);
            spots.Add(new DogSpot { Id = id, District = City.Zones[street].District, Zone = street, Position = point.Value, Breed = DogRules.BreedFor(dogSeed), Name = DogRules.NameFor(dogSeed) });
        }

        if (spots.Count == 0)
        {
            return false;
        }

        AddPackSpots(spots, PlayedSeconds + WorldEventPlan.PackSeconds);
        if (HasPeers)
        {
            Rpc(nameof(RpcDogPack), EncodePack(spots));
        }

        District district = City.Zones[street].District;
        SpawnAround(street, lead.Value, Difficulty.Zombies(ZombieRoster.Scale(spawnRandom.Int(1, 3), ZombieGroup, 4, district, Players.Count)), 160f, 320f, false);
        BroadcastSound("bark", street, lead.Value);
        return true;
    }

    private void AddPackSpots(IEnumerable<DogSpot> spots, double until)
    {
        List<DogSpot> fresh = spots.Where(s => DogSpots.All(d => d.Id != s.Id)).ToList();
        DogSpots = [.. DogSpots, .. fresh];
        packDogs.AddRange(fresh.Select(s => (s, until)));
        dogClientTimer = 0f;
    }

    // Strays that stay unfed wander off after a while (host decides, clients are told).
    private void TickDogPack()
    {
        List<DogSpot> gone = packDogs.Where(p => p.Until <= PlayedSeconds && !Dogs.HasAdopted(p.Spot.Id)).Select(p => p.Spot).ToList();
        if (gone.Count == 0)
        {
            return;
        }

        RemovePackSpots(gone.Select(g => g.Id).ToList());
        if (HasPeers)
        {
            Rpc(nameof(RpcDogPackGone), gone.Select(g => g.Id).ToArray());
        }
    }

    private void RemovePackSpots(List<int> ids)
    {
        DogSpots = DogSpots.Where(d => !ids.Contains(d.Id)).ToList();
        packDogs.RemoveAll(p => ids.Contains(p.Spot.Id));
        dogClientTimer = 0f;
    }

    private static string EncodePack(IEnumerable<DogSpot> spots)
        => JsonSerializer.Serialize(spots.Select(s => new object[] { s.Id, (int)s.District, s.Zone, s.Position.X, s.Position.Y, (int)s.Breed, s.Name }).ToList());

    // The strays of a pack that are out now, for a client who joins.
    private string PackToSync()
        => EncodePack(packDogs.Where(p => !Dogs.HasAdopted(p.Spot.Id)).Select(p => p.Spot));

    private void LoadPack(string json)
    {
        List<DogSpot> spots = [];
        foreach (JsonElement row in JsonSerializer.Deserialize<List<JsonElement>>(json) ?? [])
        {
            int zone = row[2].GetInt32();
            if (zone < 0 || zone >= City.Zones.Count || !Enum.IsDefined((DogBreed)row[5].GetInt32()) || !Enum.IsDefined((District)row[1].GetInt32()))
            {
                continue;
            }

            spots.Add(new DogSpot { Id = row[0].GetInt32(), District = (District)row[1].GetInt32(), Zone = zone, Position = new Vector2(row[3].GetSingle(), row[4].GetSingle()), Breed = (DogBreed)row[5].GetInt32(), Name = row[6].GetString() ?? "Stray" });
        }

        AddPackSpots(spots, double.MaxValue);
    }

    /// <summary>A caravan of traders stops in the street near a player: the same trader as any visit, but staying half as long again, announced by its bell and the murmur of a crowd, with a few of the dead drawn to the noise (host only).</summary>
    private bool ParkCaravan(int street, Vector2 around, District district)
    {
        if (trader != null)
        {
            return false;
        }

        HostStartVisit(street, around.X, true);
        if (trader == null)
        {
            return false;
        }

        BroadcastSound("caravanbell", street, trader.Position);
        BroadcastSound("murmur", street, trader.Position);
        SpawnAround(street, trader.Position, Difficulty.Zombies(ZombieRoster.Scale(spawnRandom.Int(2, 4), ZombieGroup, 5, district, Players.Count)), 260f, 460f, false);
        return true;
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcDogPack(string json)
    {
        if (built && !IsHost)
        {
            LoadPack(json);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcDogPackGone(int[] ids)
    {
        if (built && !IsHost)
        {
            RemovePackSpots([.. ids]);
        }
    }
}
