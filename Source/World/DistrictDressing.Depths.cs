namespace Markwardt.ZombieSurvival;

public static partial class DistrictDressing
{
    /// <summary>
    /// Adds the floor pieces of each kind of tunnel from a random of its own after every older pass: carved coffins, candle shrines and bone carts in the catacombs, pumps and drifting rubbish in the sewers and abandoned luggage in the subway.
    /// Blocking pieces go through the same checks as the other tunnel props, so none stands in the walking lane, at a gate or on a container's use point.
    /// </summary>
    public static void TunnelDepths(ZoneInfo tunnel, SeededRandom random)
    {
        float top = tunnel.Floor.Position.Y;
        float bottom = tunnel.Floor.End.Y;
        float front = bottom - 8f;
        switch (tunnel.Access)
        {
            case AccessType.Catacomb:
                for (int i = random.Int(2, 3); i > 0; i--)
                {
                    PutAnywhere(tunnel, "tomb_sarcophagus", random.Chance(0.6f) ? top + 20f : front, random);
                }

                for (int i = random.Int(2, 4); i > 0; i--)
                {
                    PutAnywhere(tunnel, "candle_shrine", random.Chance(0.6f) ? top + 18f : front, random);
                }

                for (int i = random.Int(1, 2); i > 0; i--)
                {
                    // A cart that finds no room at the front is left by the back wall.
                    if (!PutAnywhere(tunnel, "bone_cart", front, random))
                    {
                        PutAnywhere(tunnel, "bone_cart", top + 20f, random);
                    }
                }

                break;
            case AccessType.Sewer or AccessType.LargeSewer:
                for (int i = random.Int(1, 2); i > 0; i--)
                {
                    PutAnywhere(tunnel, "sluice_pump", random.Chance(0.5f) ? top + 26f : front, random);
                }

                for (int i = random.Int(4, 6); i > 0; i--)
                {
                    PutKeep(tunnel, "drift_junk", random.Range(220f, tunnel.Width - 220f), random.Range(top + 48f, top + 74f), random);
                }

                break;
            case AccessType.Subway:
                for (int i = random.Int(2, 3); i > 0; i--)
                {
                    // The platform behind the rails is crowded; a heap that finds no room there lies on the near platform.
                    if (!PutAnywhere(tunnel, "platform_luggage", top + 27f, random))
                    {
                        PutAnywhere(tunnel, "platform_luggage", front, random);
                    }
                }

                break;
        }
    }
}
