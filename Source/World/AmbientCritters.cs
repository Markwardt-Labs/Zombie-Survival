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

    /// <summary>A crow, black.</summary>
    Crow,

    /// <summary>A duck, brown or white, that waddles and never flies off.</summary>
    Duck,

    /// <summary>An owl that is out after dark.</summary>
    Owl,

    /// <summary>A rat at the bins at night.</summary>
    Rat,

    /// <summary>A rabbit at dawn and dusk.</summary>
    Rabbit,

    /// <summary>A hedgehog that comes out in the evening.</summary>
    Hedgehog,

    /// <summary>A fox out at night.</summary>
    Fox,

    /// <summary>A lizard sunning itself in the warm hours.</summary>
    Lizard,

    /// <summary>A crab on the waterfront.</summary>
    Crab,

    /// <summary>A butterfly on a dry day.</summary>
    Butterfly,

    /// <summary>A stray hen scratching about a yard or an old square.</summary>
    Hen,

    /// <summary>A heron standing at the water's edge of the waterfront.</summary>
    Heron,

    /// <summary>An opossum at the bins after dark.</summary>
    Opossum,

    /// <summary>A goose that grazes along a verge and never flies off.</summary>
    Goose,

    /// <summary>A cormorant on the waterfront that stands with its wings spread to dry.</summary>
    Cormorant,

    /// <summary>A rooster that crows at first light about the yards and old streets.</summary>
    Rooster,

    /// <summary>A cockroach that scuttles about the bins in the dark.</summary>
    Roach,
}

/// <summary>A place where a small animal lives: where it sits, which kind and look it is and how far it wanders.</summary>
/// <param name="Position">The foot of the animal at home.</param>
/// <param name="Kind">The kind of animal.</param>
/// <param name="Variant">The coat or plumage, below <see cref="CritterRules.Variants"/>.</param>
/// <param name="Seed">A seed for its own choices.</param>
/// <param name="Reach">How far it wanders from home, in pixels.</param>
public sealed record CritterSpot(Vector2 Position, CritterKind Kind, int Variant, int Seed, float Reach);

/// <summary>What each small animal does and when: how many frames and looks it has, when it is about, how fast it moves, how close a person may come before it bolts and whether it flies off or runs.</summary>
public static partial class CritterRules
{
    /// <summary>The share the alarm distances of the street animals shrink to in a quiet spell.</summary>
    public static readonly float CalmAlarm = 0.55f;

    /// <summary>Returns how calm the street animals are: fully in a quiet spell of the director or on a quiet day at the base, else not at all.</summary>
    public static float Calm(DirectorPhase phase, BaseDayKind day)
        => phase == DirectorPhase.Quiet || day == BaseDayKind.Quiet ? 1f : 0f;

    /// <summary>Returns the alarm distances scaled for how calm the animals are: they let a person closer and are slower to bolt.</summary>
    public static (float Close, float Run) Soothed(float close, float run, float calm)
        => (close * (1f - (calm * (1f - CalmAlarm))), run * (1f - (calm * (1f - CalmAlarm))));

    /// <summary>Returns the number of frames of an animal (see <see cref="CritterArt"/>).</summary>
    public static int Frames(CritterKind kind)
        => kind switch
        {
            CritterKind.Cat => 6,
            CritterKind.Pigeon or CritterKind.Sparrow or CritterKind.Gull or CritterKind.Crow or CritterKind.Owl or CritterKind.Butterfly or CritterKind.Heron or CritterKind.Cormorant => 5,
            CritterKind.Frog or CritterKind.Duck or CritterKind.Crab or CritterKind.Goose => 3,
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
        => kind is CritterKind.Pigeon or CritterKind.Sparrow or CritterKind.Gull or CritterKind.Crow or CritterKind.Owl or CritterKind.Butterfly or CritterKind.Heron or CritterKind.Cormorant;

    /// <summary>Returns the frames an animal rests in: the first is standing or sitting, the second a small movement of the head or a paw.</summary>
    public static (int Still, int Move) Idle(CritterKind kind)
        => (0, 1);

    /// <summary>Returns the frames of walking or running, two that alternate.</summary>
    public static (int A, int B) Walk(CritterKind kind)
        => kind switch
        {
            CritterKind.Pigeon or CritterKind.Sparrow or CritterKind.Gull or CritterKind.Crow or CritterKind.Owl or CritterKind.Butterfly or CritterKind.Heron or CritterKind.Cormorant => (0, 2),
            CritterKind.Frog or CritterKind.Duck or CritterKind.Crab or CritterKind.Goose => (0, 2),
            _ => (2, 3),
        };

    /// <summary>Returns the frame of a cat asleep in the sun, or minus one for the animals that never sleep in the open.</summary>
    public static int Sleeping(CritterKind kind)
        => kind == CritterKind.Cat ? 4 : -1;

    /// <summary>Returns the frame of an animal that stands its ground a moment before it runs from the dead, back arched and tail up, or minus one for those that just go. Only the cat does.</summary>
    public static int Bristling(CritterKind kind)
        => kind == CritterKind.Cat ? 5 : -1;

    /// <summary>Returns whether the eyes of an animal shine back at a flashlight in the dark.</summary>
    public static bool EyesShine(CritterKind kind)
        => kind is CritterKind.Cat or CritterKind.Raccoon or CritterKind.Fox or CritterKind.Opossum or CritterKind.Rat or CritterKind.Owl or CritterKind.Hedgehog;

    /// <summary>Returns whether an animal is about at a time: by day for the birds and squirrels, not deep in the night for cats, after dark for raccoons and only when the ground is wet for frogs.</summary>
    public static bool Active(CritterKind kind, float hour, float night, float wetness)
        => kind switch
        {
            CritterKind.Cat => night < 0.85f,
            CritterKind.Pigeon or CritterKind.Sparrow or CritterKind.Gull => AmbientPlan.CrowsOut(hour),
            CritterKind.Squirrel => hour is >= 7f and <= 18f,
            CritterKind.Frog => wetness > 0.3f,
            CritterKind.Crow or CritterKind.Duck or CritterKind.Goose or CritterKind.Heron or CritterKind.Hen or CritterKind.Cormorant => AmbientPlan.CrowsOut(hour),
            CritterKind.Rooster => Crows(hour),
            CritterKind.Roach => night > 0.3f,
            CritterKind.Crab => true,
            CritterKind.Butterfly => hour is >= 8f and <= 18f && wetness < 0.2f,
            CritterKind.Lizard => hour is >= 9f and <= 17f && wetness < 0.3f,
            CritterKind.Rabbit => hour is >= 5f and <= 9f or >= 17f and <= 21f,
            CritterKind.Rat or CritterKind.Hedgehog => night > 0.4f,
            _ => night > 0.55f,
        };

    /// <summary>Returns whether an animal keeps out of sight in a weather: hail and dust drive nearly everything to cover, thunder and gales clear the birds, rain sends the cats and hens in and a cold snap stills the small cold blooded ones.</summary>
    public static bool Sheltering(CritterKind kind, WorldEventKind weather)
        => weather switch
        {
            WorldEventKind.Hail or WorldEventKind.DustStorm => kind is not (CritterKind.Roach or CritterKind.Crab or CritterKind.Frog),
            WorldEventKind.Thunderstorm or WorldEventKind.Windstorm => Flies(kind) || kind is CritterKind.Hen or CritterKind.Rooster or CritterKind.Squirrel or CritterKind.Cat or CritterKind.Rabbit,
            WorldEventKind.Storm => kind is CritterKind.Butterfly or CritterKind.Cat or CritterKind.Hen or CritterKind.Rooster or CritterKind.Sparrow,
            WorldEventKind.ColdSnap => kind is CritterKind.Butterfly or CritterKind.Lizard or CritterKind.Frog or CritterKind.Roach or CritterKind.Hedgehog,
            _ => false,
        };

    /// <summary>Returns whether the bats keep to their roosts in a weather: anything that beats them out of the air, and a cold snap.</summary>
    public static bool BatsSheltering(WorldEventKind weather)
        => weather is WorldEventKind.Storm or WorldEventKind.ColdSnap || Sheltering(CritterKind.Crow, weather);

    /// <summary>Returns whether a looping sprite that is an animal (birds on a wire, a cat on a ridge, a rat's tail, flies and moths) is under cover in a weather. Loops that are not animals never are.</summary>
    public static bool Sheltering(AmbientLoopKind kind, WorldEventKind weather)
        => kind switch
        {
            AmbientLoopKind.WireBirds => weather == WorldEventKind.Storm || Sheltering(CritterKind.Pigeon, weather),
            AmbientLoopKind.RoofCat => weather == WorldEventKind.Storm || Sheltering(CritterKind.Cat, weather),
            AmbientLoopKind.RatTail => Sheltering(CritterKind.Rat, weather),
            AmbientLoopKind.FlySwarm or AmbientLoopKind.LampMoths or AmbientLoopKind.StreetMoths => BatsSheltering(weather),
            _ => false,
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
            CritterKind.Crow or CritterKind.Owl => (18f, 100f),
            CritterKind.Duck => (12f, 40f),
            CritterKind.Goose => (14f, 50f),
            CritterKind.Hen => (14f, 80f),
            CritterKind.Heron => (9f, 90f),
            CritterKind.Opossum => (14f, 90f),
            CritterKind.Rat or CritterKind.Lizard => (26f, 130f),
            CritterKind.Rabbit => (26f, 150f),
            CritterKind.Hedgehog or CritterKind.Crab => (8f, 30f),
            CritterKind.Cormorant => (10f, 90f),
            CritterKind.Rooster => (16f, 85f),
            CritterKind.Roach => (34f, 150f),
            CritterKind.Fox => (26f, 150f),
            CritterKind.Butterfly => (14f, 60f),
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
            CritterKind.Crab or CritterKind.Hedgehog or CritterKind.Lizard => (30f, 76f),
            CritterKind.Roach => (36f, 90f),
            CritterKind.Cormorant => (60f, 125f),
            CritterKind.Fox or CritterKind.Rabbit or CritterKind.Owl or CritterKind.Heron => (66f, 135f),
            _ => (52f, 120f),
        };
}

/// <summary>The pure, seeded plan of the small animals of a street, from its own stream (6102) so nothing else moves: cats near bins and alleys, flocks of pigeons, sparrows or gulls by district, squirrels in the leafy districts, frogs by the water and raccoons at the bins. Same for every peer.</summary>
public static partial class AmbientCritters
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
            for (int step = 0; step <= 120; step++)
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

        PlanNinth(city, street, spots, bins, Add);
        PlanEleventh(city, street, spots, bins, Add);
        PlanSixteenth(city, street, spots, bins, Add);
        return spots;
    }

    // The round eight animals come from a stream of their own after every older one, so the older animals stay where they were.
    private static void PlanNinth(CityMap city, ZoneInfo street, List<CritterSpot> spots, List<float> bins, Action<CritterKind, float, float, float> add)
    {
        SeededRandom own = SeededRandom.From(city.Seed, 9102, street.Id, 1);
        District district = street.District;
        float AnyX()
            => MathF.Round(own.Range(180f, Math.Max(200f, street.Width - 180f)));

        float NearBin()
            => bins.Count > 0 ? MathF.Round(own.Pick(bins) + own.Range(-26f, 26f)) : AnyX();

        float Ground()
            => MathF.Round(own.Range(CityMap.FloorTop + 10f, CityMap.FloorBottom - 8f));

        void Group(CritterKind kind, int groups, int low, int high, float reach)
        {
            for (int g = 0; g < groups; g++)
            {
                float x = AnyX();
                float y = Ground();
                int size = own.Int(low, high + 1);
                for (int i = 0; i < size; i++)
                {
                    add(kind, MathF.Round(x + own.Range(-24f, 24f)), MathF.Round(Math.Clamp(y + own.Range(-8f, 8f), CityMap.FloorTop + 8f, CityMap.FloorBottom - 6f)), reach);
                }
            }
        }

        if (district is District.Downtown or District.Midtown or District.Industrial or District.OldTown or District.Military)
        {
            Group(CritterKind.Crow, own.Int(1, 3), 1, 3, 40f);
        }

        if (district == District.Waterfront)
        {
            Group(CritterKind.Duck, own.Int(1, 3), 2, 4, 30f);
            Group(CritterKind.Crab, own.Int(1, 3), 1, 2, 24f);
        }
        else if (district == District.Suburbs && own.Chance(0.5f))
        {
            Group(CritterKind.Duck, 1, 2, 3, 30f);
        }

        if (district is District.OldTown or District.Suburbs or District.Medical && own.Chance(0.6f))
        {
            add(CritterKind.Owl, AnyX(), Ground(), 20f);
        }

        int rats = district is District.Industrial ? 3 : district is District.Downtown or District.Waterfront ? 2 : 1;
        for (int i = 0; i < rats; i++)
        {
            add(CritterKind.Rat, NearBin(), MathF.Round(own.Range(CityMap.FloorBottom - 24f, CityMap.FloorBottom - 6f)), 36f);
        }

        if (district is District.Suburbs or District.Medical or District.OldTown)
        {
            Group(CritterKind.Rabbit, 1, 1, district == District.Suburbs ? 3 : 2, 50f);
            if (own.Chance(0.5f))
            {
                add(CritterKind.Hedgehog, AnyX(), Ground(), 30f);
            }

            Group(CritterKind.Butterfly, 1, 1, district == District.Suburbs ? 3 : 2, 60f);
        }

        if (district is District.Military or District.Industrial || district == District.Suburbs && own.Chance(0.4f))
        {
            add(CritterKind.Fox, AnyX(), Ground(), 70f);
        }

        if (district is District.Industrial or District.Military or District.Waterfront)
        {
            Group(CritterKind.Lizard, 1, 1, 2, 36f);
        }
    }

    // The round eleven animals come last from a stream of their own: hens, geese, herons and opossums by district, and the animals that gather at the new props (crows at the sheeted bodies, cats at the fish and the produce, gulls at the drying line, pigeons under a shuttered stall).
    private static void PlanEleventh(CityMap city, ZoneInfo street, List<CritterSpot> spots, List<float> bins, Action<CritterKind, float, float, float> add)
    {
        SeededRandom own = SeededRandom.From(city.Seed, 9301, street.Id, 1);
        District district = street.District;
        float AnyX()
            => MathF.Round(own.Range(180f, Math.Max(200f, street.Width - 180f)));

        float Ground()
            => MathF.Round(own.Range(CityMap.FloorTop + 10f, CityMap.FloorBottom - 8f));

        void Group(CritterKind kind, int low, int high, float reach)
        {
            float x = AnyX();
            float y = Ground();
            int size = own.Int(low, high + 1);
            for (int i = 0; i < size; i++)
            {
                add(kind, MathF.Round(x + own.Range(-22f, 22f)), MathF.Round(Math.Clamp(y + own.Range(-8f, 8f), CityMap.FloorTop + 8f, CityMap.FloorBottom - 6f)), reach);
            }
        }

        void At(string[] ids, CritterKind kind, int low, int high, float reach, float chance)
        {
            foreach (StreetProp prop in street.StreetProps.Where(p => ids.Contains(p.Id)).Take(2))
            {
                if (!own.Chance(chance))
                {
                    continue;
                }

                int size = own.Int(low, high + 1);
                for (int i = 0; i < size; i++)
                {
                    add(kind, MathF.Round(prop.Position.X + own.Range(-26f, 26f)), MathF.Round(Math.Clamp(prop.Position.Y + own.Range(2f, 14f), CityMap.FloorTop + 8f, CityMap.FloorBottom - 6f)), reach);
                }
            }
        }

        switch (district)
        {
            case District.Suburbs:
                Group(CritterKind.Hen, 2, 3, 40f);
                if (own.Chance(0.5f))
                {
                    Group(CritterKind.Goose, 2, 3, 30f);
                }

                break;
            case District.OldTown:
                Group(CritterKind.Hen, 1, 3, 40f);
                if (own.Chance(0.4f))
                {
                    Group(CritterKind.Goose, 2, 2, 30f);
                }

                break;
            case District.Waterfront:
                for (int i = own.Int(1, 3); i > 0; i--)
                {
                    add(CritterKind.Heron, AnyX(), Ground(), 26f);
                }

                Group(CritterKind.Goose, 2, 3, 30f);
                break;
        }

        if (district is District.Suburbs or District.Midtown or District.Medical or District.OldTown)
        {
            add(CritterKind.Opossum, bins.Count > 0 ? MathF.Round(own.Pick(bins) + own.Range(-26f, 26f)) : AnyX(), MathF.Round(own.Range(CityMap.FloorBottom - 26f, CityMap.FloorBottom - 6f)), 40f);
        }

        At(["sheet_bodies"], CritterKind.Crow, 1, 3, 30f, 0.85f);
        At(["fish_crates", "fish_rack", "fish_drying_line"], CritterKind.Cat, 1, 1, 36f, 0.7f);
        At(["produce_rack"], CritterKind.Cat, 1, 1, 36f, 0.6f);
        At(["fish_drying_line", "rod_rack"], CritterKind.Gull, 2, 3, 36f, 0.8f);
        At(["shuttered_stall"], CritterKind.Pigeon, 2, 3, 36f, 0.7f);
    }
}
