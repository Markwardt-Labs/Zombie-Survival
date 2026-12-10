namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private BaseLayout? baseLayout;

    private string baseLayoutKey = string.Empty;

    private readonly HashSet<int> baseBlockZones = [];

    private static readonly float mostRainSeconds = 80f;

    private float rainSeconds;

    private double spoilCheckedAt = -10.0;

    private int perishable;

    private BaseDayLook baseDayLook;

    private int baseDayLookDay = -1;

    private float stashPeak;

    private int stashSeen = -1;

    /// <summary>Gets the text that changes whenever the props of the base change, so views rebuild only then.</summary>
    public string BaseDressKey => baseLayoutKey;

    /// <summary>Returns the base props standing in a zone: the stash and the props of every built project, nothing before the base is taken.</summary>
    public IReadOnlyList<BaseSpot> BaseSpotsIn(int zone)
        => baseLayout == null ? [] : [.. baseLayout.In(zone)];

    /// <summary>Gets the base props that found no place on the ground of the base.</summary>
    public IReadOnlyList<(string Project, BaseProp Prop)> BaseSkipped => baseLayout?.Skipped ?? [];

    /// <summary>Gets every placed base prop.</summary>
    public IReadOnlyList<BaseSpot> BaseSpots => baseLayout?.Spots ?? [];

    /// <summary>Gets the dressing the base wears today, set by a base event at dawn and gone with the day.</summary>
    public BaseDayLook BaseDay => baseDayLookDay == DayNumber ? baseDayLook : BaseDayRules.LookOf(status.Day);

    /// <summary>Dresses the base for today's event and draws the props again.</summary>
    public void SetBaseDayLook(BaseDayLook look)
    {
        baseDayLook = look;
        baseDayLookDay = DayNumber;
        RefreshBaseMarkers();
    }

    /// <summary>Gets the hour of the day the base looks follow.</summary>
    public float BaseHour => lighting.Cycle.Hour;

    /// <summary>Gets how many of the things in the stash there are.</summary>
    public int StashTotal => Manor.Stash.Values.Sum();

    /// <summary>Gets whether the base lamps shine now: lit in the dark unless a power outage has no generator behind it.</summary>
    public bool BaseLampsLit => BaseStages.LampLit(lighting.Cycle.Daylight, eventKind == WorldEventKind.PowerOutage, Campaign.HasProject(BaseProjects.Generator));

    /// <summary>Returns how spoiled the food looks at a prop: the stash shows flies when perishable food is left out and a green tint for a pile of it; the cold box shows them only while the power is out and nothing runs it.</summary>
    public int BaseSpoilOf(BaseProp prop)
    {
        if (prop is not (BaseProp.Stash or BaseProp.ColdLarder))
        {
            return 0;
        }

        if (playTime >= spoilCheckedAt + 1.0)
        {
            spoilCheckedAt = playTime;
            perishable = Manor.Stash.Where(e => FoodRules.SpoilRate(e.Key) > 0f).Sum(e => e.Value);
        }

        bool outage = eventKind == WorldEventKind.PowerOutage;
        bool kept = prop == BaseProp.ColdLarder
            ? BaseStages.LarderFrost(outage, Campaign.HasProject(BaseProjects.Generator))
            : NinthGoods.ColdKeeping(Campaign.HasProject(BaseProjects.Generator), Campaign.HasProject(BaseProjects.ColdLarder), HasSpecialist(Specialist.Engineer)) || Campaign.HasProject(BaseProjects.RootCellar);
        return BaseStages.SpoilLevel(perishable, kept);
    }

    /// <summary>Gets whether the electric fence has power: always, but dead in a power outage unless the base has a generator.</summary>
    public bool BaseFencePowered => WorldEventPlan.FencePowered(eventKind, Campaign.HasProject(BaseProjects.Generator));

    /// <summary>Gets the chalk marks on the tally slate for the days survived, the same on every machine.</summary>
    public int TallyDayMarks => BaseTally.DayMarks(DayNumber);

    /// <summary>Gets the chalk marks on the tally slate for the zombies put down, read from the shared counter.</summary>
    public int TallyKillMarks => BaseTally.KillMarks(Campaign.Stats.GetValueOrDefault(PlayStat.Kills));

    /// <summary>Gets how many notes are pinned on the cork board: one for each different note the players have read.</summary>
    public int PinnedNotes => BaseTally.Pins(Campaign.Stats.GetValueOrDefault(PlayStat.Notes));

    /// <summary>Returns the look stage a base prop shows now.</summary>
    public int BaseStageOf(BaseSpot spot)
        => spot.Prop switch
        {
            BaseProp.Stash => RaidLook.Ransacked(status.Stage) ? BaseStages.RansackedStash : BaseStages.StashLook(StashTotal, stashPeak),
            BaseProp.FuelStore => BaseStages.FuelStage(Manor.Stash.GetValueOrDefault("fuel")),
            BaseProp.Planters or BaseProp.PotatoBed or BaseProp.FarmField => BaseStages.CropStage(lighting.Cycle.Hour) + (BaseTally.Wear(DayNumber) >= 1 ? BaseStages.CropStages : 0),
            BaseProp.Bunk => BunkSleepers(spot),
            BaseProp.LabBench => BaseStages.JarStage(Campaign.Powers.Count),
            BaseProp.RainBarrel or BaseProp.RainNetwork => BaseStages.BarrelStage(rainSeconds),
            BaseProp.FeastTable => BaseDay == BaseDayLook.Feast || BaseCrewRules.MealTime(lighting.Cycle.Hour) ? 1 : 0,
            BaseProp.ColdLarder => BaseStages.LarderFrost(eventKind == WorldEventKind.PowerOutage, Campaign.HasProject(BaseProjects.Generator)) ? 1 : 0,
            BaseProp.Memorial => BaseDay == BaseDayLook.Funeral ? 1 : 0,
            BaseProp.WatchPost => Survivors.Members.Any(m => m.Role == SurvivorRole.Guard) && lighting.Cycle.Daylight < 0.62f ? 1 : 0,
            BaseProp.SentryBell => RaidActive ? 1 : 0,
            BaseProp.Vehicle => RideLookRules.ParkedCar(Campaign.HasProject(BaseProjects.VehicleUpgrade), Manor.Stash.GetValueOrDefault("fuel") > 0, ParkedLook(RideKind.Car, City.Zones[spot.Zone].Kind is ZoneKind.Yard or ZoneKind.Street)),
            BaseProp.BoatStand => RideLookRules.ParkedCraft(ParkedLook(RideKind.Boat, false)),
            BaseProp.HandcarCradle => RideLookRules.ParkedCraft(ParkedLook(RideKind.Handcar, false)),
            BaseProp.BeaconCable => Campaign.HasProject(BaseProjects.Generator) && Campaign.HasProject(BaseProjects.BeaconTower) ? 1 : 0,
            BaseProp.Cot => spot.Variant == 0 && Players.Values.Any(p => p.Zone == spot.Zone && p.Health < MaxHealthNow) ? 1 : 0,
            BaseProp.GarrisonBanner => Math.Clamp(GarrisonRules.Rank(true, Progress.Raids) / 2, 0, 3),
            BaseProp.Workbench => BaseTally.BenchTier(Campaign.Projects) + (3 * BaseTally.Wear(DayNumber)),
            BaseProp.Stove or BaseProp.Forge or BaseProp.Armory => BaseTally.Wear(DayNumber),
            BaseProp.ToolWall => BaseTally.BenchTier(Campaign.Projects),
            BaseProp.Generator => BaseTally.PowerTier(Campaign.Projects),
            _ => 0,
        };

    // A parked ride ages and fills up like a driven one; snow and splashes only reach it in the open.
    private RideLook ParkedLook(RideKind ride, bool open)
        => RideLookRules.For(ride, 1, DayNumber, open && WorldEventPlan.Rains(ActiveEvent), open && GroundSnow > 0.4f, ConnectedSources().Count);

    // The survivors asleep at this hour fill the bunks in order, two to a bunk, so the beds hold lumps by night and are made by day.
    private int BunkSleepers(BaseSpot spot)
    {
        float hour = lighting.Cycle.Hour;
        if (!RoutinePlan.IsSleepHour(hour))
        {
            return 0;
        }

        int asleep = Survivors.Members.Count(m => LivesAtBase(m) && RoutineOf(m, hour) == RoutineActivity.Sleeping);
        int index = BaseSpots.Where(s => s.Prop == BaseProp.Bunk).ToList().IndexOf(spot);
        return Math.Clamp(asleep - (index * 2), 0, 2);
    }

    /// <summary>Returns whether a base prop is working now: a stove at the meals, a forge in the workday, the lab while research runs.</summary>
    public bool BaseActive(BaseProp prop)
        => BaseStages.Working(prop, lighting.Cycle.Hour, Campaign.Researching != null);

    private void RefreshBaseLayout()
    {
        if (Campaign == null || !IsReady)
        {
            return;
        }

        List<Specialist> specialists = [.. Enum.GetValues<Specialist>().Where(HasSpecialist)];
        string key = Campaign.Base < 0 ? string.Empty : $"{Campaign.Base}|{string.Join(',', Campaign.Projects.Order())}|{BaseDay}|{Survivors.Capacity}|{string.Join(',', specialists)}";
        if (key == baseLayoutKey)
        {
            return;
        }

        baseLayoutKey = key;
        foreach (int zone in baseBlockZones.ToList())
        {
            SetWorldBlocks($"basedress:{zone}", zone, []);
        }

        baseBlockZones.Clear();
        if (Campaign.Base < 0)
        {
            baseLayout = null;
            return;
        }

        baseLayout = BaseLayoutPlan.ForCity(City, Campaign.Base, Campaign.Projects, Seed, StaticBlockers, BaseDay, Survivors.Capacity, specialists);
        foreach ((BaseProp prop, int variant) in baseLayout.Spots.Select(s => (s.Prop, s.Variant)).Distinct())
        {
            BasePropArt.Prepare(prop, variant);
        }

        BaseDetailArt.PrepareAll();

        foreach (int zone in baseLayout.Spots.Select(s => s.Zone).Distinct())
        {
            List<Rect2> rects = baseLayout.BlockersIn(zone);
            if (rects.Count > 0)
            {
                SetWorldBlocks($"basedress:{zone}", zone, rects);
                baseBlockZones.Add(zone);
            }
        }
    }

    // The blockers a zone was made with, without the ones added at run time, so the plan is the same on every machine at any moment.
    private IReadOnlyList<Rect2> StaticBlockers(ZoneInfo zone)
    {
        HashSet<Rect2> added = [];
        foreach ((int owner, List<Rect2> rects) in worldBlocks.Values)
        {
            if (owner == zone.Id)
            {
                added.UnionWith(rects);
            }
        }

        return [.. zone.Blockers.Where(b => !added.Contains(b))];
    }

    private DressingData DressingToData()
        => new() { Rain = rainSeconds, StashPeak = stashPeak, KindDay = baseDayKindDay, Kind = (int)baseDayKind, LookDay = baseDayLookDay, Look = (int)baseDayLook };

    private void LoadDressing(DressingData data)
    {
        rainSeconds = Math.Clamp(data.Rain, 0f, mostRainSeconds);
        stashPeak = Math.Max(0f, data.StashPeak);
        baseDayKindDay = data.KindDay;
        baseDayKind = Enum.IsDefined((BaseDayKind)data.Kind) ? (BaseDayKind)data.Kind : BaseDayKind.Ordinary;
        baseDayLookDay = data.LookDay;
        baseDayLook = Enum.IsDefined((BaseDayLook)data.Look) ? (BaseDayLook)data.Look : BaseDayLook.None;
    }

    private void UpdateBaseDressing(float dt)
    {
        int total = StashTotal;
        stashPeak = BaseStages.StashPeak(stashPeak, total, dt);
        if (total != stashSeen)
        {
            // The stash and fuel props show stock at once, not at the next marker refresh.
            stashSeen = total;
            foreach (ZoneView view in views.Values)
            {
                view.RefreshBaseDressing();
            }
        }

        bool raining = WorldEventPlan.Rains(eventKind);
        float fill = BaseStages.BarrelFill(raining, Campaign.HasProject(BaseProjects.RainNetwork));
        if (fill > 0f)
        {
            rainSeconds = Math.Min(mostRainSeconds, rainSeconds + (fill * dt));
        }
        else if (!raining && lighting.Cycle.Hour is >= 6f and < 6.05f)
        {
            rainSeconds = 0f;
        }
    }
}
