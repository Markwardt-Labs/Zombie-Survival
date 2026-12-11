namespace Markwardt.ZombieSurvival;

/// <summary>Where one colony of bats hangs: the middle of the underside of its ledge, how many belong to it and the seed of their ways.</summary>
public readonly record struct BatRoost(Vector2 At, int Count, int Seed);

/// <summary>One person or one of the dead as a roost notices them.</summary>
/// <param name="Position">Where their feet are.</param>
/// <param name="Speed">How fast they move, in pixels a second.</param>
/// <param name="Light">How far the light they carry reaches; zero with none lit.</param>
/// <param name="Crouched">Whether they creep.</param>
public readonly record struct BatSense(Vector2 Position, float Speed, float Light, bool Crouched);

/// <summary>What a roost makes of what is around it.</summary>
public enum BatMood
{
    /// <summary>Nothing to wake for.</summary>
    Calm,

    /// <summary>Somebody walks beneath: they shift and look.</summary>
    Stir,

    /// <summary>A light is on them: they shift, and go if it stays.</summary>
    Lit,

    /// <summary>All of them take off.</summary>
    Burst,
}

/// <summary>
/// The pure, seeded plan of the bats of the tunnels and how they take what happens under them. They are only a picture and a sound: nothing on the host or in the save knows them,
/// and the plan comes from the seed of the tunnel alone, so every peer hangs them in the same places.
/// </summary>
public static class TunnelLife
{
    /// <summary>How high the underside of a ledge is.</summary>
    public static readonly float RoostY = 72f;

    /// <summary>Half the length of a ledge.</summary>
    public static readonly float HalfLedge = 27f;

    /// <summary>How far to the side a pistol shot is heard by a roost; louder bangs carry as far as <see cref="LoudSounds"/> says.</summary>
    public static readonly float ShotRange = 420f;

    /// <summary>How fast somebody has to move to send them up: more than a walk, so a sprint or one of the dead on the hunt.</summary>
    public static readonly float RunSpeed = 100f;

    /// <summary>How close to the side a runner has to pass.</summary>
    public static readonly float RunRange = 96f;

    /// <summary>How close to the side a walker makes them shift.</summary>
    public static readonly float StirRange = 56f;

    /// <summary>How many seconds of light they stand before they go.</summary>
    public static readonly float LightPatience = 1.3f;

    // The first hanging bat and the last, with the widest ledge, stay this far inside the ends of a tunnel.
    private static readonly float edge = 260f;

    /// <summary>Returns the roosts of a tunnel, left to right; empty for any other zone. The wall pieces are given so no ledge is fixed across one.</summary>
    public static IReadOnlyList<BatRoost> Roosts(ZoneInfo tunnel, IReadOnlyList<TunnelWallPiece> wall)
    {
        List<BatRoost> roosts = [];
        if (tunnel.Kind != ZoneKind.Tunnel)
        {
            return roosts;
        }

        (float gap, int low, int high) = tunnel.Access switch
        {
            AccessType.Catacomb => (520f, 6, 10),
            AccessType.Sewer => (640f, 4, 8),
            AccessType.LargeSewer => (700f, 5, 9),
            _ => (900f, 3, 6),
        };
        SeededRandom random = SeededRandom.From(tunnel.Seed, 9690);
        for (float slot = edge; slot < tunnel.Width - edge; slot += gap)
        {
            float planned = MathF.Round(slot + random.Range(0f, gap * 0.4f));
            int count = random.Int(low, high + 1);
            int seed = random.Int(1, 1000000);
            foreach (float shift in new[] { 0f, 40f, -40f, 80f, -80f, 120f, -120f })
            {
                float x = planned + shift;
                if (x > edge * 0.5f && x < tunnel.Width - (edge * 0.5f) && Free(tunnel, wall, x))
                {
                    roosts.Add(new BatRoost(new Vector2(x, RoostY), count, seed));
                    break;
                }
            }
        }

        return roosts;
    }

    /// <summary>Returns how many of a colony hang at home at an hour: all of them by day, and from dusk to dawn only the third that has not gone out to feed.</summary>
    public static int Home(int count, float hour)
        => hour is >= 6f and < 17.4f ? count : (count + 2) / 3;

    /// <summary>Returns what a roost makes of everybody near it and of a shot or another bang, if there was one, which carries as far as its reach (a pistol shot unless given).</summary>
    public static BatMood React(Vector2 roost, IReadOnlyList<BatSense> senses, Vector2? shotAt, float? reach = null)
    {
        if (shotAt is { } shot && Math.Abs(shot.X - roost.X) <= (reach ?? ShotRange))
        {
            return BatMood.Burst;
        }

        BatMood mood = BatMood.Calm;
        foreach (BatSense sense in senses)
        {
            float side = Math.Abs(sense.Position.X - roost.X);
            if (sense.Speed > RunSpeed && side <= RunRange)
            {
                return BatMood.Burst;
            }

            // The light is held at the chest, well above the feet.
            if (sense.Light > 0f && (sense.Position - new Vector2(0f, 26f)).DistanceTo(roost + new Vector2(0f, 10f)) <= sense.Light)
            {
                mood = BatMood.Lit;
            }
            else if (mood == BatMood.Calm && !sense.Crouched && sense.Speed > 8f && side <= StirRange)
            {
                mood = BatMood.Stir;
            }
        }

        return mood;
    }

    private static bool Free(ZoneInfo tunnel, IReadOnlyList<TunnelWallPiece> wall, float x)
    {
        Rect2 hang = new(x - HalfLedge - 2f, RoostY - 8f, (HalfLedge * 2f) + 4f, 26f);
        return !wall.Any(p => p.Rect.Intersects(hang))
            && !tunnel.Gates.Any(g => g.Side == GateSide.North && Math.Abs(g.Position - x) < TunnelWall.GateKeep + HalfLedge)
            && !TunnelDecor.Columns(tunnel).Any(c => c.From < hang.End.X && c.To > hang.Position.X)
            && !tunnel.StreetProps.Any(p => p.Id == "drip_pipe" && Math.Abs(p.Position.X - x) < HalfLedge + 8f);
    }
}
