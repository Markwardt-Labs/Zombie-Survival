namespace Markwardt.ZombieSurvival;

/// <summary>The kinds of cheap looping ambient sprites of the streets and tunnels.</summary>
public enum AmbientLoopKind
{
    /// <summary>A flag fluttering on a pole on a roof.</summary>
    Flag,

    /// <summary>The flame of a burning barrel.</summary>
    Flame,

    /// <summary>Steam rising from a manhole.</summary>
    Steam,

    /// <summary>A drop falling from a pipe.</summary>
    Drip,

    /// <summary>A spinning turbine vent on a roof.</summary>
    Vent,

    /// <summary>A shop sign swaying on its bracket.</summary>
    HangingSign,

    /// <summary>Smoke rising from a wreck or a ruin.</summary>
    Smoke,

    /// <summary>A red light that blinks on a mast or pole.</summary>
    RadioBlink,

    /// <summary>A neon sign in a shop window that flickers, in three words and colors.</summary>
    NeonFlicker,

    /// <summary>A rooftop fan whose blades turn.</summary>
    SpinFan,

    /// <summary>The jets of a fountain splashing.</summary>
    FountainSplash,

    /// <summary>A campfire beside a tent.</summary>
    Campfire,

    /// <summary>A windsock on a pole that swings in the wind.</summary>
    Windsock,

    /// <summary>Laundry strung across a wall that sways.</summary>
    Clothesline,

    /// <summary>A rat under a bin whose tail twitches.</summary>
    RatTail,

    /// <summary>Birds on a wire that bob their heads.</summary>
    WireBirds,

    /// <summary>The warning light of a crane that cycles off, amber and white.</summary>
    CraneLight,

    /// <summary>The lamps of a traffic light cycling red, green and yellow once every few seconds.</summary>
    TrafficCycle,

    /// <summary>A wisp of smoke from a small brick chimney on a roof.</summary>
    ChimneySmoke,

    /// <summary>A radar dish turning on a mast on a roof.</summary>
    RadarSweep,

    /// <summary>The red and blue light bar of a fire engine flashing.</summary>
    EngineLights,

    /// <summary>A spark jumping from the wire of a tram.</summary>
    TramSpark,

    /// <summary>A string of pennants fluttering across a front.</summary>
    Bunting,

    /// <summary>The flame of a gas flare stack on an industrial roof.</summary>
    GasFlare,

    /// <summary>Steam puffing from a roof pipe.</summary>
    RoofSteam,

    /// <summary>A weathervane swinging on a roof.</summary>
    Weathervane,

    /// <summary>A lantern swaying on a bracket beside a door.</summary>
    HangingLantern,

    /// <summary>A buoy lamp that blinks.</summary>
    BuoyLight,

    /// <summary>Moths fluttering round a lantern stand.</summary>
    LampMoths,

    /// <summary>An amber lamp on a signal pole that blinks.</summary>
    SignalBlink,

    /// <summary>The flame of a torch on a cart.</summary>
    TorchFlame,

    /// <summary>The heat shimmer and glow over a patio heater.</summary>
    PatioGlow,

    /// <summary>Steam from a boiling pot.</summary>
    BoilSteam,

    /// <summary>Vapour venting from a tank.</summary>
    TankVent,

    /// <summary>Dust drifting from a hopper bin.</summary>
    HopperDust,

    /// <summary>A red beacon on a tall roof that blinks.</summary>
    RoofBeacon,

    /// <summary>A hanging plant swaying at a window.</summary>
    HangingPlant,

    /// <summary>A dark plume from an industrial stack.</summary>
    StackPlume,

    /// <summary>The faint, faulty glow of a dead screen on battery, which flickers.</summary>
    ScreenFlicker,

    /// <summary>Steam hissing from the vent of a decontamination tunnel.</summary>
    VentHiss,

    /// <summary>A banner or flag at half mast swaying on its pole.</summary>
    BannerSwing,

    /// <summary>A drop forming at a tap or jug, falling and splashing.</summary>
    TapDrip,

    /// <summary>A thin trail of smoke leaning in the wind, from a flare canister or a smoking rack.</summary>
    DriftSmoke,

    /// <summary>A cloud of flies circling over a sheeted body or a heap of rubbish in the warm hours, with a faint buzz.</summary>
    FlySwarm,

    /// <summary>Moths round the head of a street lamp after dark.</summary>
    StreetMoths,

    /// <summary>A cat sitting on a roof ridge, its tail flicking and its head turning now and then.</summary>
    RoofCat,
}

/// <summary>One looping ambient sprite, by its top left corner.</summary>
/// <param name="Kind">Which loop.</param>
/// <param name="Position">Top left corner in the zone.</param>
/// <param name="Seed">Seed that offsets the animation so neighbours do not move together.</param>
/// <param name="Flip">Whether the sprite is mirrored.</param>
/// <param name="Variant">Which look of the kind, such as the symbol of a sign.</param>
/// <param name="Foot">The row it is sorted by among the things of the street, or zero for what hangs over all of them (roofs, poles and wires).</param>
public sealed record AmbientLoop(AmbientLoopKind Kind, Vector2 Position, int Seed, bool Flip, int Variant, float Foot = 0f);

/// <summary>
/// The pure, seeded plan and timing of the looping ambient sprites, made from the props and buildings of a street or tunnel with its own random stream (6101, zone, 5) so nothing of the city moves. Every loop has two to four frames
/// that change at a fixed pace (never more than about seven times a second, and the blinking light at most twice every 1.6 s), the plan holds a bounded number per zone and the view only builds the ones near the camera.
/// </summary>
public static partial class AmbientLoops
{
    /// <summary>The most loops a zone plans.</summary>
    public static readonly int MaxPerZone = 120;

    private static readonly int basePerZone = 90;

    private static readonly Dictionary<BuildingType, int> signSymbols = new()
    {
        [BuildingType.Bakery] = 0,
        [BuildingType.Hardware] = 1,
        [BuildingType.Library] = 2,
        [BuildingType.CornerShop] = 3,
    };

    private static readonly BuildingType[] flagKinds = [BuildingType.PoliceStation, BuildingType.School, BuildingType.Armory, BuildingType.Barracks, BuildingType.CivilDefense, BuildingType.Library, BuildingType.Bank, BuildingType.Hospital];

    private static readonly BuildingType[] ventKinds = [BuildingType.Warehouse, BuildingType.Garage, BuildingType.Supermarket, BuildingType.Hardware, BuildingType.Foundry, BuildingType.PumpStation, BuildingType.ConstructionYard, BuildingType.PowerPlant, BuildingType.Laundromat];

    /// <summary>The row of what is fixed to a front: just in front of the front itself and behind its doors, its ladders and everything that stands on the pavement.</summary>
    public static readonly float WallFoot = CityMap.BaseY;

    /// <summary>Returns how many frames a loop has.</summary>
    public static int Frames(AmbientLoopKind kind)
        => kind switch
        {
            AmbientLoopKind.Steam or AmbientLoopKind.Vent or AmbientLoopKind.HangingSign or AmbientLoopKind.Smoke => 4,
            AmbientLoopKind.RadioBlink => 2,
            AmbientLoopKind.SpinFan or AmbientLoopKind.FountainSplash or AmbientLoopKind.ChimneySmoke or AmbientLoopKind.RadarSweep or AmbientLoopKind.RoofSteam or AmbientLoopKind.BoilSteam or AmbientLoopKind.TankVent or AmbientLoopKind.StackPlume or AmbientLoopKind.HopperDust or AmbientLoopKind.VentHiss or AmbientLoopKind.BannerSwing or AmbientLoopKind.DriftSmoke or AmbientLoopKind.FlySwarm => 4,
            _ => 3,
        };

    /// <summary>Returns how many looks a kind has.</summary>
    public static int Variants(AmbientLoopKind kind)
        => kind switch
        {
            AmbientLoopKind.HangingSign => 4,
            AmbientLoopKind.NeonFlicker => 3,
            AmbientLoopKind.FountainSplash => 2,
            AmbientLoopKind.ScreenFlicker or AmbientLoopKind.DriftSmoke => 2,
            AmbientLoopKind.BannerSwing => 3,
            _ => 1,
        };

    /// <summary>Returns the seconds one frame of a loop lasts.</summary>
    public static float Pace(AmbientLoopKind kind)
        => kind switch
        {
            AmbientLoopKind.Flag => 0.2f,
            AmbientLoopKind.Flame => 0.16f,
            AmbientLoopKind.Steam => 0.22f,
            AmbientLoopKind.Drip => 0.4f,
            AmbientLoopKind.Vent => 0.14f,
            AmbientLoopKind.HangingSign => 0.4f,
            AmbientLoopKind.Smoke => 0.28f,
            AmbientLoopKind.NeonFlicker => 0.14f,
            AmbientLoopKind.SpinFan => 0.14f,
            AmbientLoopKind.FountainSplash => 0.18f,
            AmbientLoopKind.Campfire => 0.15f,
            AmbientLoopKind.Windsock => 0.35f,
            AmbientLoopKind.Clothesline => 0.45f,
            AmbientLoopKind.RatTail => 0.5f,
            AmbientLoopKind.WireBirds => 0.6f,
            AmbientLoopKind.CraneLight => 0.6f,
            AmbientLoopKind.TrafficCycle => 2.4f,
            AmbientLoopKind.ChimneySmoke or AmbientLoopKind.RoofSteam => 0.3f,
            AmbientLoopKind.RadarSweep => 0.45f,
            AmbientLoopKind.EngineLights => 0.25f,
            AmbientLoopKind.TramSpark => 0.7f,
            AmbientLoopKind.Bunting => 0.4f,
            AmbientLoopKind.GasFlare => 0.17f,
            AmbientLoopKind.Weathervane => 0.9f,
            AmbientLoopKind.HangingLantern => 0.5f,
            AmbientLoopKind.BuoyLight => 0.8f,
            AmbientLoopKind.LampMoths => 0.18f,
            AmbientLoopKind.SignalBlink or AmbientLoopKind.RoofBeacon => 0.8f,
            AmbientLoopKind.TorchFlame => 0.15f,
            AmbientLoopKind.PatioGlow => 0.3f,
            AmbientLoopKind.BoilSteam or AmbientLoopKind.TankVent => 0.25f,
            AmbientLoopKind.HopperDust => 0.3f,
            AmbientLoopKind.HangingPlant => 0.5f,
            AmbientLoopKind.StackPlume => 0.32f,
            AmbientLoopKind.ScreenFlicker => 0.45f,
            AmbientLoopKind.VentHiss => 0.22f,
            AmbientLoopKind.BannerSwing => 0.35f,
            AmbientLoopKind.TapDrip => 0.3f,
            AmbientLoopKind.DriftSmoke => 0.3f,
            AmbientLoopKind.FlySwarm => 0.16f,
            AmbientLoopKind.StreetMoths => 0.18f,
            AmbientLoopKind.RoofCat => 0.9f,
            _ => 0.8f,
        };

    /// <summary>Returns the frame a loop shows at a time. The blinking light is on for the first 0.3 s of every 1.6 s.</summary>
    public static int Frame(AmbientLoopKind kind, float time, int seed)
    {
        if (kind == AmbientLoopKind.RadioBlink)
        {
            return (time + ((seed % 16) * 0.1f)) % 1.6f < 0.3f ? 1 : 0;
        }

        if (kind == AmbientLoopKind.NeonFlicker)
        {
            return NeonFrame(time, seed);
        }

        return (int)((MathF.Floor(time / Pace(kind)) + (seed % 7)) % Frames(kind));
    }

    /// <summary>Returns whether a loop is a glow that is drawn unaffected by the night ambient.</summary>
    public static bool Glows(AmbientLoopKind kind)
        => kind is AmbientLoopKind.Flame or AmbientLoopKind.RadioBlink or AmbientLoopKind.NeonFlicker or AmbientLoopKind.Campfire or AmbientLoopKind.CraneLight or AmbientLoopKind.TrafficCycle or AmbientLoopKind.EngineLights or AmbientLoopKind.TramSpark or AmbientLoopKind.GasFlare or AmbientLoopKind.HangingLantern or AmbientLoopKind.BuoyLight or AmbientLoopKind.SignalBlink or AmbientLoopKind.TorchFlame or AmbientLoopKind.PatioGlow or AmbientLoopKind.RoofBeacon or AmbientLoopKind.ScreenFlicker or AmbientLoopKind.StreetMoths;

    /// <summary>Returns whether a loop is lit from the mains, so it is dark in a blackout or a power cut (flames, gas, batteries and buoys are not).</summary>
    public static bool NeedsPower(AmbientLoopKind kind)
        => kind is AmbientLoopKind.NeonFlicker or AmbientLoopKind.ScreenFlicker or AmbientLoopKind.TrafficCycle or AmbientLoopKind.SignalBlink or AmbientLoopKind.CraneLight or AmbientLoopKind.RadioBlink or AmbientLoopKind.RoofBeacon or AmbientLoopKind.TramSpark;

    /// <summary>Returns how strongly a glowing loop shines: lamps and signs are dim in daylight and full at night, fire always.</summary>
    public static float GlowStrength(AmbientLoopKind kind, float night)
        => kind is AmbientLoopKind.RadioBlink or AmbientLoopKind.NeonFlicker or AmbientLoopKind.TrafficCycle or AmbientLoopKind.CraneLight or AmbientLoopKind.HangingLantern or AmbientLoopKind.BuoyLight or AmbientLoopKind.SignalBlink or AmbientLoopKind.RoofBeacon or AmbientLoopKind.PatioGlow or AmbientLoopKind.ScreenFlicker ? 0.55f + (0.45f * night) : 1f;

    /// <summary>Plans the loops of a street or tunnel: flames in the barrel camps, steam from manholes, drips from pipes, smoke over wrecks and ruins, blinking lights on poles and towers, and on the roofs of buildings flags, vents and swaying signs.</summary>
    public static IReadOnlyList<AmbientLoop> Plan(CityMap city, ZoneInfo zone)
    {
        List<AmbientLoop> loops = [];
        if (zone.Kind is not (ZoneKind.Street or ZoneKind.Tunnel))
        {
            return loops;
        }

        SeededRandom random = SeededRandom.From(city.Seed, 6101, zone.Id, 5);
        foreach (StreetProp prop in zone.StreetProps)
        {
            Vector2 foot = prop.Position;
            switch (prop.Id)
            {
                case "barrel_camp":
                    foreach (int barrel in new[] { 4, 22 })
                    {
                        float left = prop.Flip ? foot.X + 33f - (barrel + 2f) - 10f : foot.X - 33f + barrel + 2f;
                        loops.Add(new AmbientLoop(AmbientLoopKind.Flame, new Vector2(MathF.Round(left), MathF.Round(foot.Y - 31f)), random.Int(1, 1000), prop.Flip, 0, foot.Y));
                    }

                    break;
                case "manhole" when zone.Kind == ZoneKind.Street && random.Chance(0.5f):
                    loops.Add(new AmbientLoop(AmbientLoopKind.Steam, new Vector2(MathF.Round(foot.X - 7f), MathF.Round(foot.Y - 29f)), random.Int(1, 1000), random.Chance(0.5f), 0, foot.Y));
                    break;
                case "pipe_bundle" or "valve_manifold" or "pipe_run" or "drip_decal" when random.Chance(0.6f):
                    float spread = Math.Max(4f, StreetPropCatalog.Get(prop.Id).Width / 3f);
                    loops.Add(new AmbientLoop(AmbientLoopKind.Drip, new Vector2(MathF.Round(foot.X + random.Range(-spread, spread)), MathF.Round(foot.Y - 21f)), random.Int(1, 1000), false, 0, foot.Y));
                    break;
                case "burned_car" or "collapsed_front" or "rubble_heap" or "burned_food_truck" when random.Chance(0.6f):
                    loops.Add(new AmbientLoop(AmbientLoopKind.Smoke, new Vector2(MathF.Round(foot.X - 8f + random.Range(-10f, 10f)), MathF.Round(foot.Y - StreetPropCatalog.Get(prop.Id).Height - 20f)), random.Int(1, 1000), random.Chance(0.5f), 0, foot.Y));
                    break;
                case "utility_pole" when random.Chance(0.3f):
                    loops.Add(new AmbientLoop(AmbientLoopKind.RadioBlink, new Vector2(MathF.Round(foot.X - 3f), MathF.Round(foot.Y - AmbientPlan.PoleHeight - 3f)), random.Int(1, 1000), false, 0));
                    break;
                case "watch_tower":
                    loops.Add(new AmbientLoop(AmbientLoopKind.RadioBlink, new Vector2(MathF.Round(foot.X - 3f), MathF.Round(foot.Y - 106f)), random.Int(1, 1000), false, 0));
                    break;
            }
        }

        if (zone.Kind == ZoneKind.Street)
        {
            foreach (BuildingInfo building in city.Buildings.Where(b => b.Street == zone.Id && !b.IsManor))
            {
                SeededRandom own = SeededRandom.From(building.Seed, 6101, 5);
                float half = (building.Width / 2f) - 16f;
                if (building.Type == BuildingType.RadioTower)
                {
                    // The red light sits on the tip of the mast, which is not at the middle of the building.
                    int tip = building.RoofProfile?.HighestColumn() ?? -1;
                    int seed = own.Int(1, 1000);
                    if (tip >= 0)
                    {
                        loops.Add(new AmbientLoop(AmbientLoopKind.RadioBlink, new Vector2(MathF.Round(building.PictureLeft + tip - 3f), CityMap.BaseY - building.RoofProfile!.Height + building.RoofProfile.TopAt(tip) - 2f), seed, false, 0));
                    }
                }

                if (building.Height >= 70 && flagKinds.Contains(building.Type) && own.Chance(0.45f))
                {
                    AddRoof(loops, building, AmbientLoopKind.Flag, building.CenterX + own.Range(-half, half), own.Int(1, 1000), own.Chance(0.5f));
                }

                if (building.Height >= 70 && ventKinds.Contains(building.Type) && own.Chance(0.5f))
                {
                    AddRoof(loops, building, AmbientLoopKind.Vent, building.CenterX + own.Range(-half, half), own.Int(1, 1000), false);
                }

                if (building.Height >= 80 && signSymbols.TryGetValue(building.Type, out int symbol) && own.Chance(0.4f))
                {
                    bool right = own.Chance(0.5f);
                    float edge = building.CenterX + ((right ? 1f : -1f) * ((building.Width / 2f) - 4f));
                    loops.Add(new AmbientLoop(AmbientLoopKind.HangingSign, new Vector2(MathF.Round(right ? edge - 18f : edge), MathF.Round(CityMap.BaseY - own.Range(52f, Math.Min(78f, building.Height - 30f)))), own.Int(1, 1000), right, symbol, WallFoot));
                }
            }
        }

        IReadOnlyList<AmbientLoop> more = [.. PlanMore(city, zone).Take(MaxPerZone - Math.Min(basePerZone, loops.Count))];
        int used = Math.Min(basePerZone, loops.Count) + more.Count;
        IReadOnlyList<AmbientLoop> eighth = [.. PlanEighth(city, zone).Take(Math.Max(0, MaxPerZone - used))];
        IReadOnlyList<AmbientLoop> ninth = [.. PlanNinth(city, zone).Take(Math.Max(0, MaxPerZone - used - eighth.Count))];
        IReadOnlyList<AmbientLoop> eleventh = [.. PlanEleventh(city, zone).Take(Math.Max(0, MaxPerZone - used - eighth.Count - ninth.Count))];
        return [.. loops.Take(basePerZone), .. more, .. eighth, .. ninth, .. eleventh, .. PlanSixteenth(city, zone).Take(Math.Max(0, MaxPerZone - used - eighth.Count - ninth.Count - eleventh.Count))];
    }
}
