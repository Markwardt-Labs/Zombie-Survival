namespace Markwardt.ZombieSurvival;

public static partial class DistrictDressing
{
    /// <summary>
    /// Adds the fourth round to a tunnel from a random of its own, after everything else: whole subway cars standing at the platforms, graffiti and pipe bundles along the wall, dripping puddles and fallen cables,
    /// so the tunnels differ from each other and along their length. Everything blocking is checked against the blockers already there.
    /// </summary>
    public static void TunnelMore(ZoneInfo tunnel, SeededRandom random)
    {
        float top = tunnel.Floor.Position.Y;
        float bottom = tunnel.Floor.End.Y;
        float width = tunnel.Width;
        if (tunnel.Access == AccessType.Subway)
        {
            for (int i = 0; i < 4; i++)
            {
                TryPut(tunnel, i % 2 == 0 ? "subway_car" : "subway_car_open", random.Range(260f, width - 260f), top + 52f, random);
            }

            for (int i = 0; i < 2; i++)
            {
                TryPut(tunnel, "fallen_cables", random.Range(260f, width - 260f), bottom - 12f, random);
            }
        }

        bool catacomb = tunnel.Access == AccessType.Catacomb;
        int wallDecor = catacomb ? 0 : random.Int(4, 7);
        for (int i = 0; i < wallDecor; i++)
        {
            TryPut(tunnel, random.Chance(0.5f) ? "tunnel_graffiti" : "pipe_bundle", random.Range(200f, width - 200f), top + 6f, random);
        }

        int drips = random.Int(8, 14);
        for (int i = 0; i < drips; i++)
        {
            TryPut(tunnel, "drip_decal", random.Range(180f, width - 180f), random.Range(top + 10f, bottom - 4f), random);
        }

        if (tunnel.Access is AccessType.Sewer or AccessType.LargeSewer)
        {
            TryPut(tunnel, "underpass_flood", random.Range(300f, width - 300f), bottom - 6f, random);
        }
    }
}
