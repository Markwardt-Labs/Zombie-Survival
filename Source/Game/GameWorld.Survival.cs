namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    // The gap between two things the survivor mutters about their body, and how long before a trouble that goes on is muttered about again.
    private static readonly float mutterGap = 14f;

    private static readonly float mutterAgain = 100f;

    private static readonly float campfireReach = 70f;

    private static readonly float flameReach = 56f;

    private static readonly float rainSoak = 3f;

    private static readonly float servingSeconds = 2.5f;

    // The worst first: the first of these that is new or due is what the survivor says.
    private static readonly (SurvivalSigns Sign, SurvivalSigns Unless, string Line)[] mutters =
    [
        (SurvivalSigns.Freezing, SurvivalSigns.None, "Can't feel my hands."),
        (SurvivalSigns.Overheating, SurvivalSigns.None, "I'm cooking in this."),
        (SurvivalSigns.Parched, SurvivalSigns.None, "My throat is like sand."),
        (SurvivalSigns.Starving, SurvivalSigns.None, "I'm starving."),
        (SurvivalSigns.Fever, SurvivalSigns.None, "I'm burning up."),
        (SurvivalSigns.Festering, SurvivalSigns.None, "That cut's gone bad."),
        (SurvivalSigns.Exhausted, SurvivalSigns.None, "Can't keep my eyes open."),
        (SurvivalSigns.Cold, SurvivalSigns.Freezing, "So cold."),
        (SurvivalSigns.Thirsty, SurvivalSigns.Parched, "I need water."),
        (SurvivalSigns.Hungry, SurvivalSigns.Starving, "I could eat."),
        (SurvivalSigns.Hot, SurvivalSigns.Overheating, "Too hot."),
        (SurvivalSigns.Tired, SurvivalSigns.Exhausted, "I'm worn out."),
        (SurvivalSigns.Wet, SurvivalSigns.None, "Soaked through."),
    ];

    private readonly Dictionary<SurvivalSigns, double> muttered = [];

    private double mutterReady;

    private SurvivalSigns lastSigns;

    /// <summary>Gets the needs of the local player: food, water, rest, temperature, wet clothes, fever and wounds. Each machine keeps its own player's.</summary>
    public SurvivalState Survival { get; } = new();

    /// <summary>Gets the factor on stamina recovery from the needs.</summary>
    public float SurvivalStamina
        => SurvivalRules.StaminaFactor(Survival.Signs, eventKind is WorldEventKind.ColdSnap or WorldEventKind.Heatwave && City.Zones[Local.Zone].IsOutdoors) * (Survival.Thriving ? SurvivalRules.ThrivingStamina : 1f);

    private void UpdateSurvival(float dt)
    {
        if (Local.Dead)
        {
            lastSigns = SurvivalSigns.None;
            return;
        }

        Survival.Tick(dt, SurvivalNow(), SurvivalRules.Harshness(Difficulty.Level));
        float floor = SurvivalRules.HealthFloor(Difficulty.Level) * MaxHealthNow;
        float drain = Math.Min(Survival.HealthDrain * dt, Local.Health - floor);
        if (drain > 0f)
        {
            Local.Damage(drain);
        }

        if (!Local.Dead)
        {
            MutterAboutNeeds();
        }
    }

    // What the world around the local player does to them this step.
    private SurvivalStep SurvivalNow()
    {
        ZoneInfo zone = City.Zones[Local.Zone];
        bool byFire = HeatNear(Local.Zone, Local.Position);
        bool raining = WorldEventPlan.Rains(eventKind) && zone.IsOutdoors && zone.Kind != ZoneKind.Tunnel && !Local.IsHiding && !KeptDry();
        float hour = lighting.Cycle.Hour;
        float dry = byFire ? 5f : zone.IsRoom ? 1f : zone.Kind != ZoneKind.Tunnel && lighting.Cycle.Daylight > 0.5f ? 0.6f : 0.3f;
        return new SurvivalStep
        {
            Air = ClimateRules.Target(ClimateNow(byFire)),
            Soak = raining ? rainSoak : 0f,
            Dry = dry,
            Wading = TunnelWater.At(zone, Local.Position),
            ByFire = byFire,
            Moving = Local.Moving,
            Sprinting = Local.Sprinting,
            Sitting = Local.Sitting,
            Night = hour >= 21f || hour < 5f,
            Tended = Campaign.Base >= 0 && CurrentBuilding == Campaign.Base && Survivors.MedicHealing > 0f,
        };
    }

    private ClimateInput ClimateNow(bool byFire)
    {
        IEnumerable<ItemStack?> worn = Local.Bag.Worn;
        Func<string, int> have = Local.Bag.CountOf;
        List<ClothingTrait> traits = worn.Where(s => s != null).Select(s => ClothingRules.Of(s!.Id)).ToList();
        float warmth = Math.Min(ClothingRules.MaxWarm, traits.Sum(t => t.Warm)) + (have("wintercoat") > 0 ? 0.35f : 0f) + (have("thermos") > 0 ? 0.1f : 0f) + (have("handwarmers") > 0 ? 0.1f : 0f) + (Vitals.Has(VitalKind.Warm) ? 0.4f : 0f);
        return new ClimateInput
        {
            Daylight = lighting.Cycle.Daylight,
            Weather = eventKind,
            Zone = City.Zones[Local.Zone].Kind,
            Warmth = warmth,
            Heavy = Math.Min(ClothingRules.MaxHot, traits.Sum(t => t.Hot)),
            Cooling = Math.Min(0.3f, traits.Sum(t => t.Cool)) + (have("canteen") > 0 ? 0.15f : 0f),
            Wetness = Survival.Wetness,
            ByFire = byFire,
            Sprinting = Local.Sprinting,
        };
    }

    // Rain gear worn or carried keeps the clothes dry.
    private bool KeptDry()
        => Local.Bag.Worn.Any(s => s != null && ClothingRules.Of(s.Id).Rain) || Local.Bag.CountOf("poncho") > 0 || Local.Bag.CountOf("umbrella") > 0;

    /// <summary>Returns whether something that warms burns close by a spot, see <see cref="HeatSpot"/>.</summary>
    public bool HeatNear(int zone, Vector2 position)
        => HeatSpot(zone, position) != null;

    /// <summary>Returns where something that warms burns close by a spot, or null: a campfire, a fire barrel, a hearth, a brazier, a base stove or forge at work, the barrel flames and camp fires of a street, a patio heater with the power on, or burning fuel.</summary>
    public Vector2? HeatSpot(int zone, Vector2 position)
    {
        foreach (Campfire fire in campfires)
        {
            if (fire.Zone == zone && position.DistanceTo(fire.Position) <= campfireReach)
            {
                return fire.Position;
            }
        }

        if (views.TryGetValue(zone, out ZoneView? view) && view.FlameNear(view.Entities.ToGlobal(position), flameReach) is { } flame)
        {
            return view.Entities.ToLocal(flame);
        }

        foreach ((Vector2 spot, bool mains) in LoopFires(zone))
        {
            if (Math.Abs(spot.X - position.X) <= flameReach && Math.Abs(spot.Y - position.Y) <= flameReach && !(mains && PowerOut))
            {
                return spot;
            }
        }

        // The stove at a meal, and the coals of a forge or foundry: always under a roof, in the open while worked.
        foreach (BaseSpot spot in BaseSpotsIn(zone))
        {
            bool hot = spot.Prop is BaseProp.Forge or BaseProp.Foundry
                ? City.Zones[zone].IsRoom || BaseActive(spot.Prop)
                : spot.Prop == BaseProp.Stove && BaseActive(spot.Prop);
            if (hot && position.DistanceTo(spot.Foot) <= campfireReach)
            {
                return spot.Foot;
            }
        }

        foreach (Vector2 fuel in BurningFuel(zone))
        {
            if (position.DistanceTo(fuel) <= campfireReach)
            {
                return fuel;
            }
        }

        return null;
    }

    private bool PowerOut => eventKind is WorldEventKind.Blackout or WorldEventKind.PowerOutage;

    // The warming flames among the looping sprites of a street, planned once for each zone.
    private IReadOnlyList<(Vector2 Spot, bool Mains)> LoopFires(int zone)
    {
        if (!loopFires.TryGetValue(zone, out List<(Vector2 Spot, bool Mains)>? fires))
        {
            fires = [.. AmbientLoops.Plan(City, City.Zones[zone]).Where(l => PropFires.Warms(l.Kind)).Select(l => (new Vector2(l.Position.X + 8f, l.Foot > 0f ? l.Foot : l.Position.Y), AmbientLoops.NeedsPower(l.Kind)))];
            loopFires[zone] = fires;
        }

        return fires;
    }

    private readonly Dictionary<int, List<(Vector2 Spot, bool Mains)>> loopFires = [];

    private void MutterAboutNeeds()
    {
        SurvivalSigns signs = Survival.Signs;
        SurvivalSigns fresh = signs & ~lastSigns;
        lastSigns = signs;
        foreach (SurvivalSigns sign in muttered.Keys.Where(s => !signs.HasFlag(s)).ToList())
        {
            muttered.Remove(sign);
        }

        if (playTime < mutterReady || Local.IsHiding || Local.GetChildren().Any(c => c is SpeechBubble))
        {
            lastSigns &= ~fresh;
            return;
        }

        foreach ((SurvivalSigns sign, SurvivalSigns unless, string line) in mutters)
        {
            if (!signs.HasFlag(sign) || (unless != SurvivalSigns.None && signs.HasFlag(unless)) || (!fresh.HasFlag(sign) && muttered.TryGetValue(sign, out double said) && playTime < said + mutterAgain))
            {
                continue;
            }

            LocalSay(line);
            muttered[sign] = playTime;
            mutterReady = playTime + mutterGap;
            return;
        }
    }

    // A plate or a cup handed over a counter is held for a while and does what it holds.
    private void ServeAtCounter(PlaceServing serving)
    {
        Survival.Consume(new Nutrition(serving.Food, serving.Water), true);
        if (serving.WarmsThrough)
        {
            Survival.WarmThrough();
        }

        Local.StartWork(serving.Food > 0f ? CrewTool.Plate : CrewTool.Bottle, servingSeconds, false);
    }

    // Eating, drinking and taking things feeds the needs and treats what ails them.
    private void ApplyNourishment(string item)
    {
        Survival.Consume(NutritionRules.Of(item), GearRules.IsHot(item));
        Survival.Treat(item);
    }

    // Whether using an item would do something for the needs or an ailment, so it is not refused at full health.
    private bool BodyWants(string item)
        => Survival.Wants(NutritionRules.Of(item)) || Survival.Treats(item) || (Illness.Sick && IllnessRules.Cures(item));

    // A wound that stopped bleeding by itself, with nothing bound on it, may turn bad.
    private void WoundLeftOpen()
    {
        if (GD.Randf() < SurvivalRules.FesterChance * SurvivalRules.Harshness(Difficulty.Level) * SkillRules.SicknessFactor(Skills.Level(SkillKind.Medicine)))
        {
            Survival.Fester();
        }
    }
}
