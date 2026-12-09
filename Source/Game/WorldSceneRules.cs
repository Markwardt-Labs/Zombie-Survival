namespace Markwardt.ZombieSurvival;

/// <summary>The small prop reactions that go with the noises and events of the world: what each one is, where it hangs and how long it lasts.</summary>
public enum WorldSceneKind : byte
{
    None = 0,

    /// <summary>A church bell swinging on a facade.</summary>
    ChurchBell,

    /// <summary>A generator that shakes and puffs with a lit window above it.</summary>
    Generator,

    /// <summary>A flare streaking over the roofs.</summary>
    FlareArc,

    /// <summary>A pale train light sliding along the far end of the street.</summary>
    TrainGlow,

    /// <summary>A shutter that drops across a shop front.</summary>
    ShutterDrop,

    /// <summary>Glass shards falling from a window.</summary>
    GlassShards,

    /// <summary>A siren lamp on a roof flashing red and blue.</summary>
    SirenLamp,

    /// <summary>A few dogs sitting at the curb with their heads back.</summary>
    DogFlock,

    /// <summary>A burst pipe spraying water.</summary>
    PipeSpray,

    /// <summary>A window lit warm while a hymn is sung.</summary>
    HymnNotes,

    /// <summary>A puff of steam from a roof pipe: a shift whistle.</summary>
    WhistleSteam,

    /// <summary>A string of firecrackers popping with smoke.</summary>
    Crackers,

    /// <summary>A scaffold falling in dust.</summary>
    ScaffoldDust,

    /// <summary>A radio glowing in a window.</summary>
    RadioGlow,

    /// <summary>A pack dropped in the street.</summary>
    PackDrop,

    /// <summary>A roof letting go in a cloud of dust.</summary>
    RoofDust,

    /// <summary>A cart that rattles along the curb.</summary>
    CartRattle,

    /// <summary>A bell buoy swinging.</summary>
    BuoySwing,

    /// <summary>An iron gate shaking.</summary>
    GateShake,

    /// <summary>A window lit warm while a fiddle plays.</summary>
    FiddleNotes,

    /// <summary>A tower of scaffolding swaying.</summary>
    TowerSway,

    /// <summary>A chimney crumbling in brick dust.</summary>
    ChimneyDust,

    /// <summary>Pigeons bursting off a roof.</summary>
    WingFlap,

    /// <summary>A school bell swinging on its bracket.</summary>
    SchoolBell,

    /// <summary>A stuck horn: an amber lamp blinking.</summary>
    HornLamp,

    /// <summary>A tin can on a string swaying.</summary>
    CanSway,

    /// <summary>An owl on a roof edge.</summary>
    OwlRoof,

    /// <summary>Crows circling a dropped bag.</summary>
    Crows,

    /// <summary>A heap of rubble left by a wall that came down.</summary>
    RubbleHeap,

    /// <summary>Dust and a toppled lantern where an ambush is about to fall on a route.</summary>
    AmbushDust,

    /// <summary>Empty crates and scattered boxes where thieves emptied a route.</summary>
    TheftCrates,

    /// <summary>A bag of loot that pops out of a fallen hostile or elite and hops to whoever killed it.</summary>
    LootBag,

    /// <summary>A lit window with steam curling out: a kettle.</summary>
    KettleSteam,

    /// <summary>Bottles rolling along the gutter.</summary>
    BottleRoll,

    /// <summary>A clock face on a facade with its hands turning.</summary>
    ClockFace,

    /// <summary>A manhole lid jumping on a plume of steam.</summary>
    ManholeSteam,

    /// <summary>A weathervane spinning on a roof.</summary>
    VaneSpin,

    /// <summary>A tarp cracking in the wind on a facade.</summary>
    TarpFlap,

    /// <summary>A barrel fire flaring with sparks.</summary>
    BarrelFlare,

    /// <summary>A street lamp flickering with moths.</summary>
    LampBuzz,

    /// <summary>A searchlight on a roof sweeping its beam over the street.</summary>
    SearchBeam,

    /// <summary>A quarantine loudspeaker horn on a wall crackling.</summary>
    TannoyHorn,

    /// <summary>A column of smoke from a burn pit behind the roofs.</summary>
    PyrePlume,

    /// <summary>A small drone crossing the sky with a blinking light.</summary>
    DroneFlyby,

    /// <summary>A transformer on a pole throwing sparks.</summary>
    SparkPole,

    /// <summary>A boarded door that shakes under pounding from inside.</summary>
    PoundedDoor,

    /// <summary>An army column rolling along the road, leaving ruts and a dropped ration crate.</summary>
    ConvoyPass,

    /// <summary>A flare that hangs on a small canopy over the street and lights it red, then falls and leaves its casing smoking.</summary>
    FlareHang,

    /// <summary>Street lamps that swell brighter as a surge builds and burst one after another, leaving glass.</summary>
    SurgeLamps,

    /// <summary>A shop front with its shutter torn off and looters running out with crates, leaving a split crate and tins.</summary>
    RaidSmash,
}

/// <summary>Where on the street a scene hangs.</summary>
public enum SceneAnchor : byte
{
    /// <summary>On the road at the lane.</summary>
    Lane,

    /// <summary>At the foot of the building fronts, on the back sidewalk.</summary>
    Facade,

    /// <summary>At roof height above the fronts.</summary>
    Roof,

    /// <summary>High over the street.</summary>
    Sky,
}

/// <summary>Pure rules of the prop reactions: which scene a world event shows, where it hangs, how long it stays and whether it is a light that also glows at the screen edge when it is out of sight.</summary>
public static class WorldSceneRules
{
    /// <summary>The farthest from the camera a scene still draws.</summary>
    public static readonly float DrawRange = 760f;

    /// <summary>The seconds a scene lingers after its last pulse, for the ones the noise repeats.</summary>
    public static readonly float PulseSeconds = 6f;

    /// <summary>Returns the y of the feet and the way (1 right, -1 left) the looters of a raided shop front at an x run: the first line from the pavement edge down into the road, then the first way, along which the fewest steps are hidden behind a sign, a car or anything else standing in front.</summary>
    public static (float Y, int Way) LooterRun(IReadOnlyList<StreetProp> props, float x)
    {
        (float Y, int Way) best = (CityMap.LaneY - 14f, 1);
        int fewest = int.MaxValue;
        foreach (float y in looterLines)
        {
            foreach (int way in looterWays)
            {
                int hidden = HiddenSteps(props, x, y, way);
                if (hidden < fewest)
                {
                    fewest = hidden;
                    best = (y, way);
                }
            }
        }

        return best;
    }

    /// <summary>Returns how many steps of a looter's run along a line are hidden behind a prop that is drawn in front.</summary>
    public static int HiddenSteps(IReadOnlyList<StreetProp> props, float x, float y, int way)
    {
        int hidden = 0;
        for (float step = -10f; step <= looterRunSeen; step += 10f)
        {
            Vector2 foot = new(x + (way * step), y);
            if (props.Any(p => StreetPropCatalog.TryGet(p.Id, out StreetPropDef? def) && LairPlan.Covers(p.Position, def.Width, def.Height, foot, looterWidth, looterHeight)))
            {
                hidden++;
            }
        }

        return hidden;
    }

    private static readonly float[] looterLines = [CityMap.LaneY - 14f, CityMap.LaneY - 4f, CityMap.LaneY + 6f, CityMap.LaneY + 16f];

    private static readonly int[] looterWays = [1, -1];

    // The width and height of a looter with a crate, and how far of the run the camera at the spot sees.
    private static readonly float looterWidth = 14f;

    private static readonly float looterHeight = 42f;

    private static readonly float looterRunSeen = 300f;

    /// <summary>Returns the scene an event kind shows, or none.</summary>
    public static WorldSceneKind OfEvent(WorldEventKind kind)
        => kind switch
        {
            WorldEventKind.BellsToll => WorldSceneKind.ChurchBell,
            WorldEventKind.GeneratorHum => WorldSceneKind.Generator,
            WorldEventKind.WallCollapse => WorldSceneKind.RubbleHeap,
            WorldEventKind.CarrionCrows => WorldSceneKind.Crows,
            WorldEventKind.FlareArc => WorldSceneKind.FlareArc,
            WorldEventKind.TrainHorn => WorldSceneKind.TrainGlow,
            WorldEventKind.ShutterSlam => WorldSceneKind.ShutterDrop,
            WorldEventKind.GlassCrash => WorldSceneKind.GlassShards,
            WorldEventKind.SirenWail => WorldSceneKind.SirenLamp,
            WorldEventKind.DogChorus => WorldSceneKind.DogFlock,
            WorldEventKind.PipeBurst => WorldSceneKind.PipeSpray,
            WorldEventKind.HymnDrift => WorldSceneKind.HymnNotes,
            WorldEventKind.ShiftWhistle => WorldSceneKind.WhistleSteam,
            WorldEventKind.Crackers => WorldSceneKind.Crackers,
            WorldEventKind.ScaffoldFall => WorldSceneKind.ScaffoldDust,
            WorldEventKind.RadioSong => WorldSceneKind.RadioGlow,
            WorldEventKind.PackThud => WorldSceneKind.PackDrop,
            WorldEventKind.RoofCollapse => WorldSceneKind.RoofDust,
            WorldEventKind.CartRattle => WorldSceneKind.CartRattle,
            WorldEventKind.BuoyBell => WorldSceneKind.BuoySwing,
            WorldEventKind.GateClang => WorldSceneKind.GateShake,
            WorldEventKind.FiddleTune => WorldSceneKind.FiddleNotes,
            WorldEventKind.TowerCreak => WorldSceneKind.TowerSway,
            WorldEventKind.ChimneyFall => WorldSceneKind.ChimneyDust,
            WorldEventKind.WingClap => WorldSceneKind.WingFlap,
            WorldEventKind.SchoolBell => WorldSceneKind.SchoolBell,
            WorldEventKind.HornStuck => WorldSceneKind.HornLamp,
            WorldEventKind.CanRattle => WorldSceneKind.CanSway,
            WorldEventKind.OwlHoot => WorldSceneKind.OwlRoof,
            WorldEventKind.KettleWhistle => WorldSceneKind.KettleSteam,
            WorldEventKind.BottleRoll => WorldSceneKind.BottleRoll,
            WorldEventKind.ClockChime => WorldSceneKind.ClockFace,
            WorldEventKind.ManholeLid => WorldSceneKind.ManholeSteam,
            WorldEventKind.VaneCreak => WorldSceneKind.VaneSpin,
            WorldEventKind.TarpFlap => WorldSceneKind.TarpFlap,
            WorldEventKind.BarrelFlare => WorldSceneKind.BarrelFlare,
            WorldEventKind.LampBuzz => WorldSceneKind.LampBuzz,
            WorldEventKind.SearchlightSweep => WorldSceneKind.SearchBeam,
            WorldEventKind.TannoyCrackle => WorldSceneKind.TannoyHorn,
            WorldEventKind.PyreSmoke => WorldSceneKind.PyrePlume,
            WorldEventKind.DroneBuzz => WorldSceneKind.DroneFlyby,
            WorldEventKind.TransformerSpark => WorldSceneKind.SparkPole,
            WorldEventKind.DoorPounding => WorldSceneKind.PoundedDoor,
            WorldEventKind.ConvoyPass => WorldSceneKind.ConvoyPass,
            WorldEventKind.SignalFlare => WorldSceneKind.FlareHang,
            WorldEventKind.BlockSurge => WorldSceneKind.SurgeLamps,
            WorldEventKind.ShopRaid => WorldSceneKind.RaidSmash,
            _ => WorldSceneKind.None,
        };

    /// <summary>Returns where a scene hangs.</summary>
    public static SceneAnchor AnchorOf(WorldSceneKind kind)
        => kind switch
        {
            WorldSceneKind.PackDrop or WorldSceneKind.Crackers or WorldSceneKind.ScaffoldDust or WorldSceneKind.CartRattle or WorldSceneKind.Crows or WorldSceneKind.AmbushDust or WorldSceneKind.LootBag or WorldSceneKind.BottleRoll or WorldSceneKind.ManholeSteam or WorldSceneKind.BarrelFlare or WorldSceneKind.LampBuzz or WorldSceneKind.SparkPole or WorldSceneKind.ConvoyPass => SceneAnchor.Lane,
            WorldSceneKind.ChurchBell or WorldSceneKind.Generator or WorldSceneKind.RubbleHeap or WorldSceneKind.ShutterDrop or WorldSceneKind.GlassShards or WorldSceneKind.PipeSpray or WorldSceneKind.HymnNotes or WorldSceneKind.RadioGlow or WorldSceneKind.BuoySwing or WorldSceneKind.GateShake or WorldSceneKind.FiddleNotes or WorldSceneKind.TowerSway or WorldSceneKind.SchoolBell or WorldSceneKind.CanSway or WorldSceneKind.DogFlock or WorldSceneKind.KettleSteam or WorldSceneKind.ClockFace or WorldSceneKind.TarpFlap or WorldSceneKind.TannoyHorn or WorldSceneKind.PyrePlume or WorldSceneKind.PoundedDoor or WorldSceneKind.SurgeLamps or WorldSceneKind.RaidSmash
            // The crates of a theft lie on the pavement by the flag, where the wrecks on the road cannot hide them.
            or WorldSceneKind.TheftCrates => SceneAnchor.Facade,
            WorldSceneKind.SirenLamp or WorldSceneKind.WhistleSteam or WorldSceneKind.RoofDust or WorldSceneKind.ChimneyDust or WorldSceneKind.WingFlap or WorldSceneKind.OwlRoof or WorldSceneKind.HornLamp or WorldSceneKind.VaneSpin or WorldSceneKind.SearchBeam => SceneAnchor.Roof,
            _ => SceneAnchor.Sky,
        };

    /// <summary>Returns the y of the foot of a scene for an anchor.</summary>
    public static float YOf(SceneAnchor anchor)
        => anchor switch
        {
            SceneAnchor.Lane => CityMap.LaneY,
            SceneAnchor.Facade => CityMap.BaseY + 18f,
            SceneAnchor.Roof => CityMap.BaseY - 96f,
            _ => 72f,
        };

    /// <summary>Returns how many seconds a scene shows after it starts or pulses.</summary>
    public static float SecondsOf(WorldSceneKind kind)
        => kind switch
        {
            WorldSceneKind.ChurchBell or WorldSceneKind.Generator => PulseSeconds,
            WorldSceneKind.FlareArc => 5f,
            WorldSceneKind.TrainGlow => 9f,
            WorldSceneKind.Crows => 150f,
            WorldSceneKind.AmbushDust => RoutePlan.WarningSeconds + 30f,
            WorldSceneKind.LootBag => 1.2f,
            WorldSceneKind.TheftCrates => 240f,
            WorldSceneKind.RubbleHeap => 600f,
            WorldSceneKind.SearchBeam => 14f,
            WorldSceneKind.PyrePlume => 20f,
            WorldSceneKind.DroneFlyby or WorldSceneKind.PoundedDoor => 10f,
            WorldSceneKind.ConvoyPass => 40f,
            WorldSceneKind.FlareHang => 38f,
            WorldSceneKind.SurgeLamps => 30f,
            WorldSceneKind.RaidSmash => 30f,
            WorldSceneKind.PackDrop or WorldSceneKind.ShutterDrop or WorldSceneKind.DogFlock => 12f,
            WorldSceneKind.SirenLamp or WorldSceneKind.HymnNotes or WorldSceneKind.RadioGlow or WorldSceneKind.FiddleNotes or WorldSceneKind.HornLamp or WorldSceneKind.KettleSteam or WorldSceneKind.ClockFace or WorldSceneKind.LampBuzz => 14f,
            _ => 8f,
        };

    /// <summary>Returns whether a scene of an age is still worth building for someone who was not there when it started: a late joiner or a player who walks into the street afterwards.</summary>
    public static bool Replays(WorldSceneKind kind, float age)
        => kind is not (WorldSceneKind.None or WorldSceneKind.LootBag) && age >= 0f && age < SecondsOf(kind) - 1f;

    /// <summary>Returns whether a scene is a flashing or glowing light, which also shows at the edge of the screen when it is out of sight.</summary>
    public static bool IsLight(WorldSceneKind kind)
        => kind is WorldSceneKind.FlareArc or WorldSceneKind.TrainGlow or WorldSceneKind.SirenLamp or WorldSceneKind.HornLamp or WorldSceneKind.BarrelFlare or WorldSceneKind.LampBuzz or WorldSceneKind.SearchBeam or WorldSceneKind.PyrePlume or WorldSceneKind.SparkPole or WorldSceneKind.TannoyHorn or WorldSceneKind.FlareHang or WorldSceneKind.SurgeLamps;

    /// <summary>Returns whether the noise of an event repeats so its scene is renewed at each pulse instead of starting again.</summary>
    public static bool Renewed(WorldSceneKind kind)
        => kind is WorldSceneKind.ChurchBell or WorldSceneKind.Generator;

    /// <summary>How far from a spot another scene of the same kind counts as the same one when it pulses again.</summary>
    public static readonly float SameSpot = 40f;

    /// <summary>Returns how bright a flashing light is at a moment: at most three flashes a second, and a steady dim glow when flashing is reduced.</summary>
    public static float Flash(float age, float perSecond, bool reduced)
    {
        float rate = Math.Clamp(perSecond, 0.5f, 3f);
        if (reduced)
        {
            return 0.35f;
        }

        return (age * rate) % 1f < 0.5f ? 1f : 0.15f;
    }

    /// <summary>Returns the swing angle in radians of a hanging prop at an age: it starts at a peak and dies away over its time.</summary>
    public static float Swing(float age, float seconds, float peak, float pace)
    {
        float decay = Math.Clamp(1f - (age / Math.Max(0.1f, seconds)), 0f, 1f);
        return peak * decay * MathF.Sin(age * pace);
    }
}
