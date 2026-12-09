namespace Markwardt.ZombieSurvival;

/// <summary>What somebody left behind in a room.</summary>
public enum RoomTraceKind : byte
{
    /// <summary>A bedroll laid out on the floor.</summary>
    Bedroll,

    /// <summary>A cooking pot on a ring of stones with tins beside it.</summary>
    CookPot,

    /// <summary>A blood trail dragged from a doorway into the room.</summary>
    BloodTrail,
}

/// <summary>A trace painted on the floor of a room.</summary>
/// <param name="Section">The room.</param>
/// <param name="Kind">What it is.</param>
/// <param name="At">Where it lies; a trail starts here, at the doorway.</param>
/// <param name="To">Where a trail ends; the same as <paramref name="At"/> for the rest.</param>
/// <param name="Seed">The seed of its colours and shape.</param>
public readonly record struct RoomTrace(int Section, RoomTraceKind Kind, Vector2 At, Vector2 To, int Seed);

/// <summary>
/// The pure, seeded plan of the signs of people in the rooms of a floor: bedrolls and cooking pots where somebody has been living (always in a fortified home or the base) and, in places nobody holds, a trail of blood from a doorway into a room.
/// It draws from its own stream of each room's seed, so nothing in the generation of the city depends on it, and it is only paint on the floor: nothing to search, take or walk into.
/// </summary>
public static class RoomTraces
{
    /// <summary>The share of rooms of a building nobody holds that still have a bedroll or a pot in them.</summary>
    public static readonly float CampChance = 0.1f;

    /// <summary>The share of rooms of a building nobody holds that a blood trail leads into.</summary>
    public static readonly float TrailChance = 0.12f;

    /// <summary>Returns the traces of a floor.</summary>
    public static IReadOnlyList<RoomTrace> Plan(ZoneInfo floor, bool occupied)
    {
        List<RoomTrace> traces = [];
        if (!floor.IsRoom)
        {
            return traces;
        }

        bool camped = false;
        for (int index = 0; index < floor.Sections.Count; index++)
        {
            RoomSection section = floor.Sections[index];
            if (section.Type == RoomType.Manor)
            {
                continue;
            }

            SeededRandom random = SeededRandom.From(section.Seed, 9729);
            float roll = random.Float();
            bool camp = occupied ? !camped || roll < 0.3f : roll < CampChance;
            if (camp)
            {
                RoomTraceKind kind = random.Chance(0.6f) ? RoomTraceKind.Bedroll : RoomTraceKind.CookPot;
                if (Spot(floor, section, 22f, random) is Vector2 at)
                {
                    traces.Add(new RoomTrace(index, kind, at, at, random.Int(1, 1000000)));
                    camped = true;

                    // A bedroll usually has its pot a few steps off.
                    if (kind == RoomTraceKind.Bedroll && random.Chance(0.7f) && Spot(floor, section, 14f, random) is Vector2 beside && beside.DistanceTo(at) > 30f)
                    {
                        traces.Add(new RoomTrace(index, RoomTraceKind.CookPot, beside, beside, random.Int(1, 1000000)));
                    }
                }
            }

            if (!occupied && random.Float() < TrailChance && Entry(floor, section) is Vector2 from && Spot(floor, section, 12f, random) is Vector2 end && end.DistanceTo(from) > 50f)
            {
                traces.Add(new RoomTrace(index, RoomTraceKind.BloodTrail, from, end, random.Int(1, 1000000)));
            }
        }

        return traces;
    }

    // A free spot of a room, wide enough for the thing, or null.
    private static Vector2? Spot(ZoneInfo floor, RoomSection section, float half, SeededRandom random)
    {
        float left = section.X0 + half + 10f;
        float right = Math.Max(left + 1f, section.X1 - half - 10f);
        for (int attempt = 0; attempt < 12; attempt++)
        {
            float x = MathF.Round(random.Range(left, right));
            float y = MathF.Round(random.Range(section.Y0 + 20f, Math.Max(section.Y0 + 21f, section.Y1 - 16f)));
            if (!floor.Props.Any(p => p.Def.Placement != PropPlacement.Wall && Math.Abs(p.X - x) < (p.Def.Width / 2f) + half && y > p.FootY - p.Def.Height - 8f && y < p.FootY + 12f)
                && !floor.Doorways.Any(d => Math.Abs(d.X - x) < half + 24f && Math.Abs(d.Y - y) < 36f))
            {
                return new Vector2(x, y);
            }
        }

        return null;
    }

    // The first doorway into a room, a step inside it.
    private static Vector2? Entry(ZoneInfo floor, RoomSection section)
    {
        foreach (Doorway doorway in floor.Doorways)
        {
            if (doorway.Horizontal)
            {
                if (doorway.X > section.X0 && doorway.X < section.X1)
                {
                    if (Math.Abs(doorway.Y - section.Y0) < 12f)
                    {
                        return new Vector2(doorway.X, section.Y0 + 8f);
                    }

                    if (Math.Abs(doorway.Y - section.Y1) < 12f)
                    {
                        return new Vector2(doorway.X, section.Y1 - 8f);
                    }
                }
            }
            else if (doorway.Y > section.Y0 && doorway.Y < section.Y1)
            {
                if (Math.Abs(doorway.X - section.X0) < 1f)
                {
                    return new Vector2(section.X0 + 10f, doorway.Y);
                }

                if (Math.Abs(doorway.X - section.X1) < 1f)
                {
                    return new Vector2(section.X1 - 10f, doorway.Y);
                }
            }
        }

        return null;
    }
}
