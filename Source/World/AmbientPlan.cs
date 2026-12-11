namespace Markwardt.ZombieSurvival;

/// <summary>What a crow sits on.</summary>
public enum PerchSurface : byte
{
    /// <summary>The measured roof line of a building.</summary>
    Roof,

    /// <summary>The top of a utility pole or a lamp.</summary>
    Pole,

    /// <summary>A wire strung between two poles.</summary>
    Wire,
}

/// <summary>A place a crow sits: the point its feet stand on, so its sprite (16 by 12) is drawn from 8 left and 12 up of it.</summary>
public sealed record Perch(Vector2 Position, int Seed)
{
    /// <summary>Gets what the crow sits on.</summary>
    public PerchSurface Surface { get; init; }
}

/// <summary>A vertical blade sign on the corner of a building, with its text, tube color and how it lights up at night.</summary>
public sealed record BladeSign(Vector2 Position, bool RightEdge, string Text, int Color, int Lit, int Seed)
{
    /// <summary>Gets whether the sign is neon (lit at night).</summary>
    public bool Neon => Lit > 0;
}

/// <summary>A glow halo around a street lamp that still burns. <see cref="Warm"/> marks a gas lamp, which burns without power.</summary>
public sealed record LampGlow(Vector2 Position, bool Warm, bool Flicker, int Seed)
{
    /// <summary>Gets how the lamp burns (see <see cref="LampPlan"/>).</summary>
    public LampKind Kind { get; init; } = Flicker ? LampKind.Flicker : LampKind.Steady;

    /// <summary>Gets the color of its light.</summary>
    public LampTone Tone { get; init; } = Warm ? LampTone.Warm : LampTone.Cool;

    /// <summary>Gets how far below the lamp its pool of light lies on the ground: the height of the post, or less for a lamp on a wall.</summary>
    public float FootDrop { get; init; } = LampPlan.HeadHeight;

    /// <summary>Gets whether it is the lamp over a front door, which hangs on the wall instead of standing on a post.</summary>
    public bool Entrance { get; init; }
}

/// <summary>A wire strung between two utility poles.</summary>
public sealed record Wire(Vector2 From, Vector2 To, float Sag);

/// <summary>A spot where rats live: they scurry out of it and back.</summary>
public sealed record RatSpot(Vector2 Position, float Reach, int Seed);

/// <summary>A pool of rain water: it appears when it rains and rings with ripples.</summary>
public sealed record RainPuddle(Vector2 Position, int Width, float Phase);

/// <summary>
/// The pure, seeded plan of the ambient life of a street (crows, blade signs and neon, lamp halos, wires, rats and rain puddles), made from the street's own props and buildings with its own random stream (6101) so nothing of the city moves.
/// It is the same on every peer; only the runtime view (<c>AmbientLife</c>) animates it.
/// </summary>
public static class AmbientPlan
{
    /// <summary>The height of a utility pole sprite and the height of its crossarm above the foot.</summary>
    public static readonly float PoleHeight = 112f;

    /// <summary>The longest span of wire between two poles.</summary>
    public static readonly float WireSpan = 460f;

    private static SpriteFoot? crowFoot;

    // A crow sits only where the roof is level a few pixels to each side of its feet, never on a spike, a ridge or a sloping cable.
    private static readonly int crowSettle = 3;

    private static readonly Dictionary<BuildingType, (string[] Texts, bool Neon)> signKinds = new()
    {
        [BuildingType.Bar] = (["BAR", "PUB", "OPEN", "BEER"], true),
        [BuildingType.Pharmacy] = (["RX", "DRUGS", "PHARMA"], true),
        [BuildingType.Hotel] = (["HOTEL", "MOTEL", "INN"], true),
        [BuildingType.Diner] = (["EAT", "DINER", "FOOD"], true),
        [BuildingType.Theater] = (["FILM", "SHOW", "CINEMA"], true),
        [BuildingType.Laundromat] = (["WASH", "SUDS"], true),
        [BuildingType.CornerShop] = (["SHOP", "MART"], false),
        [BuildingType.Hardware] = (["TOOLS", "HARDWARE"], false),
        [BuildingType.Bakery] = (["BREAD", "BAKERY"], false),
        [BuildingType.Garage] = (["AUTO", "TIRES"], false),
        [BuildingType.Bank] = (["BANK"], false),
        [BuildingType.Library] = (["BOOKS", "LIBRARY"], false),
        [BuildingType.Supermarket] = (["MARKET"], false),
        [BuildingType.Clinic] = (["CLINIC", "HEALTH"], false),
        [BuildingType.PoliceStation] = (["POLICE"], false),
    };

    // A front painted as another trade than its building type says that trade on its blade sign.
    private static readonly Dictionary<FacadeStyle, string[]> styleSigns = new()
    {
        [FacadeStyle.Butcher] = ["MEATS", "DELI"],
        [FacadeStyle.Florist] = ["FLOWERS", "BLOOMS"],
        [FacadeStyle.Gym] = ["GYM", "FIT"],
        [FacadeStyle.BarberShop] = ["CUTS", "BARBER"],
        [FacadeStyle.GasStation] = ["GAS", "FUEL"],
        [FacadeStyle.FireStation] = ["FIRE", "RESCUE"],
        [FacadeStyle.PawnShop] = ["PAWN", "LOANS"],
        [FacadeStyle.TattooParlor] = ["TATTOO", "INK"],
        [FacadeStyle.ThriftShop] = ["THRIFT", "RESALE"],
        [FacadeStyle.Tailor] = ["TAILOR", "SEWING"],
        [FacadeStyle.HardwareStore] = ["TOOLS", "HARDWARE"],
        [FacadeStyle.InternetCafe] = ["NET", "CAFE"],
    };

    /// <summary>Returns every text a blade sign can carry, so tests can check the font has the letters and the art paints them.</summary>
    public static IEnumerable<string> SignTexts()
        => signKinds.Values.SelectMany(v => v.Texts).Concat(styleSigns.Values.SelectMany(v => v)).Distinct();

    /// <summary>Returns the perches of the crows of a street: building roofs, the tops of poles and lamps, and spots along the wires.</summary>
    public static IReadOnlyList<Perch> Perches(CityMap city, ZoneInfo street)
    {
        if (street.Kind != ZoneKind.Street)
        {
            return [];
        }

        SeededRandom random = SeededRandom.From(city.Seed, 6101, street.Id, 1);
        List<Perch> perches = [];
        foreach (BuildingInfo building in city.Buildings.Where(b => b.Street == street.Id && !b.IsManor))
        {
            if (building.Height >= 70 && random.Chance(0.4f))
            {
                float half = (building.Width / 2f) - 14f;
                float wanted = building.CenterX + random.Range(-half, half);
                int seed = random.Int(1, 1000000);
                if (RoofPerch(building, wanted, seed, out Vector2 spot))
                {
                    perches.Add(new Perch(spot, seed));
                }
            }
        }

        foreach (StreetProp prop in street.StreetProps.Where(p => p.Id is "utility_pole" or "lamp_post" or "gas_lamp"))
        {
            if (!random.Chance(prop.Id == "utility_pole" ? 0.6f : 0.25f))
            {
                continue;
            }

            float top = prop.Id == "utility_pole" ? prop.Position.Y - PoleHeight + 6f : prop.Position.Y - 78f;
            perches.Add(new Perch(new Vector2(prop.Position.X + (prop.Id == "utility_pole" ? random.Range(-9f, 9f) : 0f), top), random.Int(1, 1000000)) { Surface = PerchSurface.Pole });
        }

        foreach (Wire wire in Wires(street))
        {
            int birds = random.Int(0, 2);
            for (int i = 0; i < birds; i++)
            {
                float t = random.Range(0.2f, 0.8f);
                perches.Add(new Perch(new Vector2(MathF.Round(Mathf.Lerp(wire.From.X, wire.To.X, t)), MathF.Round(WireY(wire, t))), random.Int(1, 1000000)) { Surface = PerchSurface.Wire });
            }
        }

        return perches;
    }

    /// <summary>Returns where a crow's feet go on the roof of a building near a wanted x: on the nearest level stretch of the measured roof line (its feet columns and its feet row, taken from the painted perched frames and mirrored as its seed flips it) so it stands on the roof and never in the air. Returns false when the roof has no level stretch of that width near enough.</summary>
    public static bool RoofPerch(BuildingInfo building, float wantedX, int seed, out Vector2 spot)
    {
        spot = default;
        if (building.RoofProfile is not { } roof)
        {
            return false;
        }

        SpriteFoot foot = CrowFoot();
        (int first, int last) = foot.Facing(seed % 2 == 0);
        int wanted = (int)MathF.Round(wantedX - (foot.Width / 2) - building.PictureLeft);
        if (!roof.Find(wanted, first - crowSettle, last + crowSettle, 30, out int left, out int row))
        {
            return false;
        }

        spot = new Vector2(MathF.Round(building.PictureLeft + left + (foot.Width / 2)), CityMap.BaseY - roof.Height + row + foot.Height - foot.FeetRow);
        return true;
    }

    /// <summary>Returns where the perched crow touches its perch, measured from its two perched frames.</summary>
    public static SpriteFoot CrowFoot()
        => crowFoot ??= SpriteFoot.Of([AmbientArt.ImageOf(AmbientArt.Crow(0)), AmbientArt.ImageOf(AmbientArt.Crow(1))]);

    /// <summary>Returns the y of a wire at a fraction of its span: a sagging curve.</summary>
    public static float WireY(Wire wire, float t)
        => Mathf.Lerp(wire.From.Y, wire.To.Y, t) + (MathF.Sin(t * MathF.PI) * wire.Sag);

    /// <summary>Returns the wires between neighbouring utility poles of a street that stand close enough.</summary>
    public static IReadOnlyList<Wire> Wires(ZoneInfo street)
    {
        List<StreetProp> poles = [.. street.StreetProps.Where(p => p.Id == "utility_pole").OrderBy(p => p.Position.X)];
        List<Wire> wires = [];
        for (int i = 1; i < poles.Count; i++)
        {
            if (poles[i].Position.X - poles[i - 1].Position.X <= WireSpan)
            {
                foreach (float offset in new[] { 3f, 10f })
                {
                    float y0 = poles[i - 1].Position.Y - PoleHeight + 8f + (offset > 5f ? 0f : 2f);
                    float y1 = poles[i].Position.Y - PoleHeight + 8f + (offset > 5f ? 0f : 2f);
                    wires.Add(new Wire(new Vector2(poles[i - 1].Position.X - 12f + offset, y0), new Vector2(poles[i].Position.X - 12f + offset, y1), 9f));
                }
            }
        }

        return wires;
    }

    /// <summary>Returns the blade signs of the corner buildings of a street. Neon kinds (bars, pharmacies, motels, diners, cinemas, laundromats) usually carry one that lights at night; other shops sometimes carry a plain one.</summary>
    public static IReadOnlyList<BladeSign> Blades(CityMap city, ZoneInfo street)
    {
        List<BladeSign> signs = [];
        if (street.Kind != ZoneKind.Street)
        {
            return signs;
        }

        foreach (BuildingInfo building in city.Buildings.Where(b => b.Street == street.Id && !b.IsManor))
        {
            if (!signKinds.TryGetValue(building.Type, out (string[] Texts, bool Neon) kind) || building.Height < 80)
            {
                continue;
            }

            SeededRandom random = SeededRandom.From(building.Seed, 6101, 2);
            if (!random.Chance(kind.Neon ? 0.75f : 0.3f))
            {
                continue;
            }

            bool right = random.Chance(0.5f);
            string text = random.Pick(styleSigns.GetValueOrDefault(FacadeStyles.Of(building.Type, building.Seed, building.District)) ?? kind.Texts);
            float edge = building.CenterX + ((right ? 1f : -1f) * ((building.Width / 2f) - 4f));
            float y = CityMap.BaseY - random.Range(50f, Math.Min(96f, building.Height - 34f));
            int lit = kind.Neon ? (random.Chance(0.3f) ? 2 : 1) : 0;
            signs.Add(new BladeSign(new Vector2(MathF.Round(edge), MathF.Round(y)), right, text, random.Int(0, AmbientArt.NeonColors.Length - 1), lit, random.Int(1, 1000000)));
        }

        return signs;
    }

    /// <summary>Returns the lamps of a street that still glow at night: every gas lamp of Old Town and one in three of the electric lamps (emergency batteries), each steady, flickering, failing, bright or tinted (<see cref="LampPlan"/>). Dead lamps are left out.</summary>
    public static IReadOnlyList<LampGlow> Lamps(ZoneInfo street)
        => LampPlan.Burning(street);

    /// <summary>Returns the rat spots of a zone: the mouths of the alleys and the dumpsters of a street, and along the floor of a sewer or catacomb.</summary>
    public static IReadOnlyList<RatSpot> Rats(CityMap city, ZoneInfo zone)
    {
        SeededRandom random = SeededRandom.From(city.Seed, 6101, zone.Id, 3);
        List<RatSpot> spots = [];
        if (zone.Kind == ZoneKind.Street)
        {
            foreach (GateInfo gate in zone.Gates.Where(g => g.Kind == GateKind.Alley))
            {
                spots.Add(new RatSpot(new Vector2(gate.Position + random.Range(-26f, 26f), gate.Side == GateSide.North ? CityMap.FloorTop + 14f : CityMap.FloorBottom - 8f), 70f, random.Int(1, 1000000)));
            }

            foreach (StreetProp prop in zone.StreetProps.Where(p => p.Id is "dumpster" or "trash_heap" or "trash_bags"))
            {
                if (random.Chance(0.35f))
                {
                    spots.Add(new RatSpot(new Vector2(prop.Position.X + random.Range(-20f, 20f), prop.Position.Y + 3f), 60f, random.Int(1, 1000000)));
                }
            }
        }
        else if (zone.Kind == ZoneKind.Tunnel && zone.Access is AccessType.Sewer or AccessType.LargeSewer or AccessType.Catacomb)
        {
            for (float x = 260f; x < zone.Width - 200f; x += random.Range(260f, 420f))
            {
                spots.Add(new RatSpot(new Vector2(x, random.Range(zone.Floor.Position.Y + 12f, zone.Floor.End.Y - 6f)), 90f, random.Int(1, 1000000)));
            }
        }

        return spots;
    }

    /// <summary>Returns the rain puddles of a street chunk: a few pools on the sidewalks and the road.</summary>
    public static IReadOnlyList<RainPuddle> Puddles(int citySeed, ZoneInfo zone, int chunk, float x0, float x1)
    {
        SeededRandom random = SeededRandom.From(citySeed, 6101, zone.Id, 4, chunk);
        List<RainPuddle> puddles = [];
        int count = zone.District == District.Waterfront ? 7 : 5;
        for (int i = 0; i < count; i++)
        {
            puddles.Add(new RainPuddle(new Vector2(MathF.Round(random.Range(x0 + 20f, x1 - 20f)), MathF.Round(random.Range(CityMap.FloorTop + 8f, CityMap.FloorBottom - 6f))), random.Int(18, 40), random.Range(0f, 1f)));
        }

        return puddles;
    }

    /// <summary>Returns how lit a neon sign is at a time, from zero to one. Signs of lit kind 1 burn steadily; kind 2 flicker, switching at most about three times a second.</summary>
    public static float NeonLevel(int lit, float time, int seed)
    {
        if (lit <= 0)
        {
            return 0f;
        }

        if (lit == 1)
        {
            return 1f;
        }

        // A 3.6 s cycle: steady, then a short dip to a faint glow, a brief return and a second dip. Every switch is at least 0.4 s from the last.
        float t = (time + ((seed % 36) * 0.1f)) % 3.6f;
        return t switch
        {
            >= 2.0f and < 2.4f => 0.25f,
            >= 2.8f and < 3.2f => 0.25f,
            _ => 1f,
        };
    }

    /// <summary>Returns how strongly a halo burns: gentle wavering for a flicker, steady otherwise (see <see cref="LampPlan.Level(LampKind, float, int)"/> for all kinds).</summary>
    public static float LampLevel(bool flicker, float time, int seed)
        => flicker ? 0.82f + (0.1f * MathF.Sin((time * 5.3f) + seed)) + (0.06f * MathF.Sin((time * 11.1f) + (seed * 0.7f))) : 1f;

    /// <summary>Returns how dark it is for the glowing things (neon, halos): zero by day, one at night, easing through dusk and dawn.</summary>
    public static float Night(float daylight)
        => 1f - Math.Clamp((daylight - 0.1f) / 0.55f, 0f, 1f);

    /// <summary>Returns whether the crows are out at a time of day: by daylight only.</summary>
    public static bool CrowsOut(float hour)
        => hour is >= 6.5f and <= 18.2f;

    /// <summary>Returns whether the bats fly at a time of day: from the last light of dusk into the early night.</summary>
    public static bool BatsOut(float hour)
        => hour is >= 17.4f and <= 21f;
}

/// <summary>The rules that make birds and rats startle and flee, kept apart from the nodes so they can be tested.</summary>
public static class StartleRules
{
    /// <summary>The speed the dead that hunt count as for startling animals: they crash about, so they are noticed from the running distance.</summary>
    public static readonly float HuntingSpeed = 110f;

    /// <summary>Returns whether an animal on the ground or a perch bolts from a person at a distance who moves at a speed: anyone close, or anyone running by.</summary>
    public static bool Bolts(float distance, float speed, float closeRange, float runRange)
        => distance < closeRange || (speed > 70f && distance < runRange);

    /// <summary>Returns whether a crow that has flown away may come back: nobody is near its perch and enough time has passed.</summary>
    public static bool MayReturn(float awaySeconds, float nearestPlayer)
        => awaySeconds > 9f && nearestPlayer > 170f;
}
