namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>A plane passes and drops one crate of one kind of supply a little way from the anchor, with a few wanderers drawn to the noise (host only).</summary>
    private bool DropAirdrop(int street, Vector2 around, District district)
    {
        Vector2? point = City.FindStreetPoint(spawnRandom, street, around, 260f, 520f);
        if (point == null)
        {
            return false;
        }

        int variant = spawnRandom.Int(0, 4);
        AddSite(EventSiteKind.Crate, street, point.Value, "supply_crate", EventSite.AirdropSeed + variant);
        SpawnAround(street, point.Value, Difficulty.Zombies(ZombieRoster.Scale(spawnRandom.Int(2, 5), ZombieGroup, 7, district, Players.Count)), 70f, 220f, false);
        BroadcastSound("plane", street, around);
        BroadcastSound("flare", street, point.Value);
        return true;
    }

    /// <summary>Refugees ran through here: three dropped bags in a row on the road and the dead that chased them close behind (host only).</summary>
    private bool LeaveRefugeeTrail(int street, Vector2 around, District district)
    {
        Vector2? start = City.FindStreetPoint(spawnRandom, street, around, 320f, 620f);
        if (start == null)
        {
            return false;
        }

        ZoneInfo zone = City.Zones[street];
        float dir = start.Value.X > around.X ? 1f : -1f;
        float x = Math.Clamp(start.Value.X, zone.Floor.Position.X + 300f, zone.Floor.End.X - 300f);
        string[] props = ["duffel_st", "suitcase_st", "duffel_st"];
        for (int i = 0; i < props.Length; i++)
        {
            AddSite(EventSiteKind.Crate, street, new Vector2(x + (dir * 90f * i), zone.Floor.End.Y - 8f - (i % 2 * 10f)), props[i], EventSite.BagSeed + i);
        }

        Vector2 behind = new(x - (dir * 230f), zone.Floor.End.Y - 14f);
        SpawnAround(street, behind, Difficulty.Zombies(ZombieRoster.Scale(spawnRandom.Int(3, 6), ZombieGroup, 8, district, Players.Count)), 20f, 140f, false);
        BroadcastSound("groan", street, behind);
        return true;
    }
}
