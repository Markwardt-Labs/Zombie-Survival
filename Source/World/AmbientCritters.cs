namespace Markwardt.ZombieSurvival;

/// <summary>The small street animals of the ambient life.</summary>
public enum CritterKind : byte
{
    /// <summary>A stray cat, in one of six coats.</summary>
    Cat,

    /// <summary>A pigeon on the pavement, grey, white or brown.</summary>
    Pigeon,

    /// <summary>A sparrow, hopping along suburb streets.</summary>
    Sparrow,

    /// <summary>A gull on the waterfront.</summary>
    Gull,

    /// <summary>A squirrel, grey or red.</summary>
    Squirrel,

    /// <summary>A frog that only comes out when the ground is wet.</summary>
    Frog,

    /// <summary>A raccoon at the bins after dark.</summary>
    Raccoon,
}

/// <summary>A place where a small animal lives: where it sits, which kind and look it is and how far it wanders.</summary>
/// <param name="Position">The foot of the animal at home.</param>
/// <param name="Kind">The kind of animal.</param>
/// <param name="Variant">The coat or plumage, below <see cref="CritterRules.Variants"/>.</param>
/// <param name="Seed">A seed for its own choices.</param>
/// <param name="Reach">How far it wanders from home, in pixels.</param>
public sealed record CritterSpot(Vector2 Position, CritterKind Kind, int Variant, int Seed, float Reach);

/// <summary>What each small animal does and when: how many frames and looks it has, when it is about, how fast it moves, how close a person may come before it bolts and whether it flies off or runs.</summary>
public static class CritterRules
{
    /// <summary>Returns the number of frames of an animal (see <see cref="CritterArt"/>).</summary>
    public static int Frames(CritterKind kind)
        => kind switch
        {
            CritterKind.Cat or CritterKind.Pigeon or CritterKind.Sparrow or CritterKind.Gull => 5,
            CritterKind.Frog => 3,
            _ => 4,
        };

    /// <summary>Returns the number of looks (coats and plumages) of an animal.</summary>
    public static int Variants(CritterKind kind)
        => kind switch
        {
            CritterKind.Cat => 6,
            CritterKind.Pigeon => 3,
            CritterKind.Raccoon => 2,
            _ => 2,
        };

    /// <summary>Returns whether an animal takes to the air when startled, as the birds do; the others run or hop away.</summary>
    public static bool Flies(CritterKind kind)
        => kind is CritterKind.Pigeon or CritterKind.Sparrow or CritterKind.Gull;

    /// <summary>Returns the frames an animal rests in: the first is standing or sitting, the second a small movement of the head or a paw.</summary>
    public static (int Still, int Move) Idle(CritterKind kind)
        => (0, 1);

    /// <summary>Returns the frames of walking or running, two that alternate.</summary>
    public static (int A, int B) Walk(CritterKind kind)
        => kind switch
        {
            CritterKind.Pigeon or CritterKind.Sparrow or CritterKind.Gull => (0, 2),
            CritterKind.Frog => (0, 2),
            _ => (2, 3),
        };

    /// <summary>Returns the frame of a cat asleep in the sun, or minus one for the animals that never sleep in the open.</summary>
    public static int Sleeping(CritterKind kind)
        => kind == CritterKind.Cat ? 4 : -1;

    /// <summary>Returns whether an animal is about at a time: by day for the birds and squirrels, not deep in the night for cats, after dark for raccoons and only when the ground is wet for frogs.</summary>
    public static bool Active(CritterKind kind, float hour, float night, float wetness)
        => kind switch
        {
            CritterKind.Cat => night < 0.85f,
            CritterKind.Pigeon or CritterKind.Sparrow or CritterKind.Gull => AmbientPlan.CrowsOut(hour),
            CritterKind.Squirrel => hour is >= 7f and <= 18f,
            CritterKind.Frog => wetness > 0.3f,
            _ => night > 0.55f,
        };

    /// <summary>Returns the speed of an animal when it strolls and when it flees, in pixels a second.</summary>
    public static (float Stroll, float Flee) Speeds(CritterKind kind)
        => kind switch
        {
            CritterKind.Cat => (22f, 120f),
            CritterKind.Pigeon or CritterKind.Gull => (16f, 95f),
            CritterKind.Sparrow => (20f, 105f),
            CritterKind.Squirrel => (30f, 140f),
            CritterKind.Frog => (10f, 80f),
            _ => (24f, 110f),
        };

    /// <summary>Returns how close a person may come before the animal bolts, and how close while running.</summary>
    public static (float Close, float Run) Alarm(CritterKind kind)
        => kind switch
        {
            CritterKind.Frog => (34f, 80f),
            CritterKind.Cat => (46f, 110f),
            CritterKind.Squirrel => (48f, 110f),
            CritterKind.Sparrow => (56f, 125f),
            _ => (52f, 120f),
        };
}

/// <summary>The pure, seeded plan of the small animals of a street, from its own stream (6102) so nothing else moves: cats near bins and alleys, flocks of pigeons, sparrows or gulls by district, squirrels in the leafy districts, frogs by the water and raccoons at the bins. Same for every peer.</summary>
public static class AmbientCritters
{
    /// <summary>Returns the animals of a street, empty for other zones.</summary>
    public static IReadOnlyList<CritterSpot> Plan(CityMap city, ZoneInfo street)
    {
        if (street.Kind != ZoneKind.Street)
        {
            return [];
        }

        SeededRandom random = SeededRandom.From(city.Seed, 6102, street.Id, 1);
        List<CritterSpot> spots = [];
        List<float> bins = [.. street.StreetProps.Where(p => p.Id is "dumpster" or "trash_heap" or "trash_bags" or "trash_can").Select(p => p.Position.X)];
        District district = street.District;

        float Ground()
            => MathF.Round(random.Range(CityMap.FloorTop + 10f, CityMap.FloorBottom - 8f));

        float AnyX()
            => MathF.Round(random.Range(180f, Math.Max(200f, street.Width - 180f)));

        float NearBin()
            => bins.Count > 0 ? MathF.Round(random.Pick(bins) + random.Range(-26f, 26f)) : AnyX();

        // An animal never sits inside a prop it would be drawn through: its spot slides along the street to the nearest clear place.
        List<Rect2> blockers = [.. street.StreetProps.Select(p => StreetPropCatalog.TryGet(p.Id, out StreetPropDef? def) && def.Blocks ? Colliders.Of(def, p.Position).Grow(6f) : default).Where(r => r.Size.X > 0f)];

        float Clear(float x, float y)
        {
            for (int step = 0; step <= 40; step++)
            {
                foreach (float shifted in new[] { x + (step * 6f), x - (step * 6f) })
                {
                    Vector2 point = new(shifted, y);
                    if (shifted > 40f && shifted < street.Width - 40f && !blockers.Any(b => b.HasPoint(point)))
                    {
                        return shifted;
                    }
                }
            }

            return x;
        }

        void Add(CritterKind kind, float x, float y, float reach)
        {
            x = Clear(x, y);
            int variant = random.Int(0, CritterRules.Variants(kind));
            spots.Add(new CritterSpot(new Vector2(x, y), kind, variant, random.Int(1, 1000000), reach));
        }

        int cats = 1 + random.Int(0, 3) + (district is District.Suburbs or District.OldTown ? 1 : 0) - (district == District.Industrial ? 1 : 0);
        for (int i = 0; i < cats; i++)
        {
            Add(CritterKind.Cat, random.Chance(0.6f) ? NearBin() : AnyX(), Ground(), 42f);
        }

        CritterKind? flock = district switch
        {
            District.Waterfront => CritterKind.Gull,
            District.Suburbs => CritterKind.Sparrow,
            District.Military => null,
            _ => CritterKind.Pigeon,
        };
        if (flock is { } birds)
        {
            int flocks = 2 + random.Int(0, 3);
            for (int f = 0; f < flocks; f++)
            {
                float x = AnyX();
                float y = Ground();
                int size = 2 + random.Int(0, 3);
                for (int i = 0; i < size; i++)
                {
                    Add(birds, MathF.Round(x + random.Range(-28f, 28f)), MathF.Round(Math.Clamp(y + random.Range(-9f, 9f), CityMap.FloorTop + 8f, CityMap.FloorBottom - 6f)), 36f);
                }
            }
        }

        int squirrels = district switch { District.Suburbs => 2, District.OldTown or District.Midtown => 1, _ => 0 };
        for (int i = 0; i < squirrels; i++)
        {
            Add(CritterKind.Squirrel, AnyX(), MathF.Round(random.Range(CityMap.FloorTop + 8f, CityMap.FloorTop + 40f)), 70f);
        }

        int frogs = district switch { District.Waterfront => 3, District.Suburbs => 2, District.Industrial or District.OldTown => 1, _ => 0 };
        for (int i = 0; i < frogs; i++)
        {
            Add(CritterKind.Frog, AnyX(), Ground(), 30f);
        }

        int raccoons = district == District.Industrial ? 2 : district is District.Downtown or District.Military ? 0 : 1;
        for (int i = 0; i < raccoons; i++)
        {
            Add(CritterKind.Raccoon, NearBin(), MathF.Round(random.Range(CityMap.FloorBottom - 30f, CityMap.FloorBottom - 6f)), 50f);
        }

        return spots;
    }
}
