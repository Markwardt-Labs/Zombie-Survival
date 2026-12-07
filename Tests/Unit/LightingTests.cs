namespace Markwardt.ZombieSurvival;

public class LightingTests(Node testScene) : TestClass(testScene)
{
    private static float Brightness(Color color)
        => (color.R + color.G + color.B) / 3f;

    [Test]
    public void DaylightFollowsTheSun()
    {
        DayCycle.DaylightAt(12f).ShouldBe(1f, 0.001f);
        DayCycle.DaylightAt(0f).ShouldBe(0f, 0.001f);
        DayCycle.DaylightAt(23f).ShouldBe(0f, 0.001f);
        DayCycle.DaylightAt(6.5f).ShouldBeInRange(0.05f, 0.95f);
        DayCycle.DaylightAt(19f).ShouldBeInRange(0.05f, 0.95f);
    }

    [Test]
    public void OutdoorLightIsDarkAtNightAndBrightAtNoon()
    {
        Brightness(DayCycle.AmbientAt(12f)).ShouldBeGreaterThan(Brightness(DayCycle.AmbientAt(1f)) * 2.5f);
        Brightness(DayCycle.InteriorAmbientAt(1f)).ShouldBeLessThan(Brightness(DayCycle.AmbientAt(1f)) * 0.5f);
        Brightness(DayCycle.InteriorAmbientAt(12f)).ShouldBeGreaterThan(Brightness(DayCycle.InteriorAmbientAt(1f)) * 2.5f);
        Color dusk = DayCycle.AmbientAt(18.7f);
        dusk.R.ShouldBeGreaterThan(dusk.B);
    }

    [Test]
    public void TheClockWrapsAfterOneDay()
    {
        DayCycle cycle = new();
        cycle.Set(8f);
        cycle.Advance(DayCycle.DayLength);
        cycle.Hour.ShouldBe(8f, 0.01f);
        cycle.Advance(DayCycle.DayLength / 2f);
        cycle.Hour.ShouldBe(20f, 0.01f);
        cycle.Set(-1f);
        cycle.Hour.ShouldBe(23f, 0.001f);
    }

    [Test]
    public void SkiesChangeThroughTheDay()
    {
        DayCycle.SkyAt(2f).From.ShouldBe(SkyPhase.Night);
        DayCycle.SkyAt(12f).From.ShouldBe(SkyPhase.Day);
        (SkyPhase from, SkyPhase to, float blend) = DayCycle.SkyAt(7.5f);
        from.ShouldBe(SkyPhase.Dawn);
        to.ShouldBe(SkyPhase.Day);
        blend.ShouldBeInRange(0f, 1f);
        DayCycle.SkyAt(19.5f).To.ShouldBe(SkyPhase.Night);
    }

    [Test]
    public void WindowsLetInLightOnlyAsBrightAsItIsOutside()
    {
        DayCycle cycle = new();
        cycle.Set(12f);
        float noon = cycle.OutsideLevel;
        cycle.Set(2f);
        float night = cycle.OutsideLevel;
        noon.ShouldBe(1f, 0.001f);
        night.ShouldBeInRange(0.05f, 0.2f);
        WindowInfo plain = new() { Side = GateSide.North, Position = 100f, Kind = WindowKind.Medium };
        (plain with { Kind = WindowKind.Shopfront }).Strength.ShouldBeGreaterThan(plain.Strength);
    }

    [Test]
    public void WindowsOnlyAppearInOutsideWallsAndNeverInDoors()
    {
        HashSet<GateSide> sidesSeen = [];
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo room in map.Zones.Where(z => z.IsRoom))
            {
                foreach (WindowInfo window in room.Windows)
                {
                    sidesSeen.Add(window.Side);
                    room.Doorways.Any(d => !d.Horizontal && window.Side is GateSide.North or GateSide.South && Math.Abs(d.X - window.Position) < window.Width / 2f).ShouldBeFalse($"{room.Name} has a window where a partition meets the wall");
                    foreach (GateInfo gate in room.Gates.Where(g => g.Side == window.Side))
                    {
                        Math.Abs(gate.Position - window.Position).ShouldBeGreaterThan(window.Width / 2f, $"{room.Name} {room.RoomType} {window.Kind} {window.Side} window overlaps a {gate.Kind} at {gate.Position} vs {window.Position}");
                    }

                    if (window.Side is GateSide.North or GateSide.South)
                    {
                        window.Position.ShouldBeInRange(window.Width / 2f + 14f, room.Width - window.Width / 2f - 14f);
                    }
                    else
                    {
                        window.Position.ShouldBeInRange(ZoneInfo.FloorTop, room.Height);
                    }
                }
            }
        }

        sidesSeen.Count.ShouldBe(4);
    }

    [Test]
    public void SomeRoomsHaveNoWindowsAtAll()
    {
        Dictionary<RoomType, List<int>> counts = [];
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo floor in map.Zones.Where(z => z.IsRoom && !map.Buildings[z.BuildingId].IsManor))
            {
                int lastRow = floor.Sections.Max(s => s.Row);
                foreach (RoomSection section in floor.Sections)
                {
                    int windows = floor.Windows.Count(w => w.Side switch
                    {
                        GateSide.North => section.Row == 0 && w.Position >= section.X0 && w.Position < section.X1,
                        GateSide.South => section.Row == lastRow && w.Position >= section.X0 && w.Position < section.X1,
                        GateSide.West => section.X0 <= 1f && w.Position >= section.Y0 && w.Position < section.Y1,
                        _ => section.X1 >= floor.Width - 1f && w.Position >= section.Y0 && w.Position < section.Y1,
                    });
                    if (!counts.TryGetValue(section.Type, out List<int>? list))
                    {
                        list = [];
                        counts[section.Type] = list;
                    }

                    list.Add(windows);
                }
            }
        }

        if (counts.TryGetValue(RoomType.Vault, out List<int>? vaults))
        {
            vaults.ShouldAllBe(c => c == 0);
        }

        counts.Values.SelectMany(c => c).Any(c => c == 0).ShouldBeTrue();
        counts.Values.SelectMany(c => c).Max().ShouldBeGreaterThan(2);
    }

    [Test]
    public void ChurchesGetStainedGlassAndCellsGetBars()
    {
        bool stained = false;
        bool barred = false;
        foreach (int seed in new[] { 4, 15, 12345, 1, 2, 3, 5, 6, 7, 8 })
        {
            if (stained && barred)
            {
                break;
            }

            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo room in map.Zones.Where(z => z.IsRoom))
            {
                stained |= room.RoomType == RoomType.Sanctuary && room.Windows.Any(w => w.Stained);
                barred |= room.RoomType == RoomType.Cell && room.Windows.Any(w => w.Barred);
            }
        }

        stained.ShouldBeTrue();
        barred.ShouldBeTrue();
    }

    [Test]
    public void TheManorHasWindowsOnItsOutsideWalls()
    {
        CityMap map = TestCities.Get(4);
        BuildingInfo manor = map.Buildings.First(b => b.IsManor);
        manor.Rooms.Count.ShouldBe(2);
        manor.Rooms.Sum(id => map.Zones[id].Windows.Count).ShouldBeGreaterThanOrEqualTo(8);
        manor.Rooms.Sum(id => map.Zones[id].Sections.Count).ShouldBe(6);
    }

    [Test]
    public void ItemsForTheFlashlightExist()
    {
        ItemCatalog.Get("flashlight").IsTool.ShouldBeTrue();
        ItemCatalog.Get("flashlight").Durability.ShouldBeGreaterThan(0);
        ItemCatalog.Get("battery").MaxStack.ShouldBeGreaterThan(1);
        Inventory bag = new();
        bag.Add("flashlight");
        bag.Slots[0]!.Durability.ShouldBe(ItemCatalog.Get("flashlight").Durability);
        ItemStack.Create("flashlight").Durability.ShouldBe(ItemCatalog.Get("flashlight").Durability);
    }

    [Test]
    public void WindowsDrawBehindPropsAndPeopleButAboveTheWallPaint()
    {
        CityMap map = TestCities.Get(4);
        ZoneInfo room = map.Zones.First(z => z.IsRoom && z.Windows.Count > 0);
        RoomWindow window = new(room, room.Windows[0]);
        window.ZIndex.ShouldBeLessThan(0);
        window.ZIndex.ShouldBeGreaterThan(-2);
        window.QueueFree();
    }

    [Test]
    public void HurtScreenShowsBloodByHealthAndATintBelowAQuarter()
    {
        GameHud.BloodFor(1f).ShouldBe(0f);
        GameHud.BloodFor(0.75f).ShouldBeGreaterThan(0f);
        GameHud.BloodFor(0.5f).ShouldBeGreaterThan(GameHud.BloodFor(0.75f));
        GameHud.BloodFor(0.25f).ShouldBeGreaterThan(GameHud.BloodFor(0.5f));
        GameHud.TintFor(0.5f).ShouldBe(0f);
        GameHud.TintFor(0.25f).ShouldBe(0f);
        GameHud.TintFor(0.24f).ShouldBeGreaterThan(0f);
        GameHud.TintFor(0f).ShouldBeGreaterThan(GameHud.TintFor(0.2f));
    }
}
