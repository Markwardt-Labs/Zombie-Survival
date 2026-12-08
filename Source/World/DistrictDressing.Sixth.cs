namespace Markwardt.ZombieSurvival;

public static partial class DistrictDressing
{
    /// <summary>
    /// Adds the fifth round to a tunnel from a random of its own, after everything else: dead signals along the subway, valve manifolds in the sewers, and scattered rubble, glass, papers, burn marks and acid on the floor.
    /// Blocking pieces are checked against the blockers already there.
    /// </summary>
    public static void TunnelSixth(ZoneInfo tunnel, SeededRandom random)
    {
        float top = tunnel.Floor.Position.Y;
        float bottom = tunnel.Floor.End.Y;
        float width = tunnel.Width;
        if (tunnel.Access == AccessType.Subway)
        {
            for (int i = 0; i < 3; i++)
            {
                TryPut(tunnel, "rail_signal_dead", random.Range(240f, width - 240f), top + 40f, random);
            }
        }
        else if (tunnel.Access is AccessType.Sewer or AccessType.LargeSewer)
        {
            for (int i = random.Int(2, 4); i > 0; i--)
            {
                TryPut(tunnel, "valve_manifold", random.Range(220f, width - 220f), top + 10f, random);
            }
        }

        string[] floor = tunnel.Access == AccessType.Catacomb ? ["rubble_scatter", "glass_shards", "burn_mark"] : ["rubble_scatter", "glass_shards", "paper_litter", "burn_mark", "acid_pool"];
        for (int i = random.Int(4, 8); i > 0; i--)
        {
            TryPut(tunnel, floor[random.Int(0, floor.Length - 1)], random.Range(160f, width - 160f), random.Range(top + 14f, bottom - 6f), random);
        }
    }
}
