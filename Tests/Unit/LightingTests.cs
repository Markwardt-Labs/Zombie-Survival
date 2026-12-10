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
    public void ARoomByDayOpensUpAndTheLawnCatchesTheMoon()
    {
        Brightness(DayCycle.InteriorAmbientAt(12f)).ShouldBeGreaterThan(Brightness(DayCycle.InteriorAmbientAt(23f)) * 5f);
        GameHud.EdgeDarkness(true, 1f).ShouldBeLessThan(GameHud.EdgeDarkness(true, 0f) - 0.2f);
        GameHud.EdgeDarkness(false, 1f).ShouldBe(GameHud.EdgeDarkness(false, 0f));

        Color night = DayCycle.AmbientAt(23f);
        float full = Brightness(DayCycle.OpenGroundAmbient(night, 23f, 1f));
        float none = Brightness(DayCycle.OpenGroundAmbient(night, 23f, 0f));
        none.ShouldBeGreaterThan(Brightness(night) * 1.2f);
        full.ShouldBeGreaterThan(none);
        full.ShouldBeLessThan(Brightness(DayCycle.AmbientAt(12f)) * 0.45f);
        DayCycle.OpenGroundAmbient(DayCycle.AmbientAt(12f), 12f, 1f).ShouldBe(DayCycle.AmbientAt(12f));
    }

    [Test]
    public void EveryNightHourHasItsOwnMood()
    {
        Color dusk = DayCycle.AmbientAt(21f);
        Color evening = DayCycle.AmbientAt(23f);
        Color deep = DayCycle.AmbientAt(3f);
        Color before = DayCycle.AmbientAt(4.8f);
        dusk.R.ShouldBeGreaterThan(evening.R + 0.05f);
        dusk.R.ShouldBeGreaterThan(dusk.G);
        evening.B.ShouldBeGreaterThan(evening.R * 2f);
        before.R.ShouldBeGreaterThan(deep.R * 1.5f);
        Brightness(before).ShouldBeGreaterThan(Brightness(deep) * 1.3f);
        Brightness(DayCycle.AmbientAt(0f)).ShouldBe(Brightness(DayCycle.AmbientAt(24f)), 0.001f);
        foreach (float hour in new[] { 22.5f, 0f, 1.5f, 3f })
        {
            DayCycle.AmbientAt(hour, 0f).B.ShouldBeGreaterThan(DayCycle.AmbientAt(hour, 0f).R * 2f, $"hour {hour} stays a blue night");
            Brightness(DayCycle.AmbientAt(hour, 0f)).ShouldBeGreaterThan(0.1f, $"zombies stay visible at {hour} even with no moon");
        }
    }

    [Test]
    public void TheMoonBrightensAndBluesTheNightButNotTheDay()
    {
        DayCycle.MoonlightOfPhase(0).ShouldBe(1f);
        DayCycle.MoonlightOfPhase(4).ShouldBe(0f);
        DayCycle.MoonlightOfPhase(2).ShouldBe(DayCycle.MoonlightOfPhase(6));
        DayCycle.MoonlightOfPhase(1).ShouldBeGreaterThan(DayCycle.MoonlightOfPhase(3));
        Color full = DayCycle.AmbientAt(0f, 1f);
        Color half = DayCycle.AmbientAt(0f, 0.5f);
        Color none = DayCycle.AmbientAt(0f, 0f);
        Brightness(full).ShouldBeGreaterThan(Brightness(half));
        Brightness(half).ShouldBeGreaterThan(Brightness(none));
        (full.B - full.R).ShouldBeGreaterThan(half.B - half.R);
        half.ShouldBe(DayCycle.AmbientAt(0f));
        DayCycle.AmbientAt(12f, 1f).ShouldBe(DayCycle.AmbientAt(12f, 0f));
        DayCycle.AmbientAt(8f, 1f).ShouldBe(DayCycle.AmbientAt(8f, 0f));
        DayCycle.MoonWeight(12f).ShouldBe(0f);
        DayCycle.MoonWeight(0f).ShouldBe(1f);
        DayCycle cycle = new();
        cycle.Set(0f);
        cycle.Moonlight = 1f;
        cycle.Ambient.ShouldBe(full);
    }

    [Test]
    public void ADuskGlowLiesOnTheHorizonAfterSunsetAndAGreyBlueOneBeforeDawn()
    {
        Color dusk = DayCycle.HorizonGlowAt(20.3f);
        Color dawn = DayCycle.HorizonGlowAt(4.9f);
        dusk.A.ShouldBeGreaterThan(0.2f);
        dusk.R.ShouldBeGreaterThan(dusk.G);
        dawn.A.ShouldBeGreaterThan(0.15f);
        dawn.B.ShouldBeGreaterThan(dawn.R);
        dawn.G.ShouldBeGreaterThan(dusk.G);
        foreach (float hour in new[] { 0f, 1.5f, 12f, 16f, 23.5f })
        {
            DayCycle.HorizonGlowAt(hour).A.ShouldBe(0f, 0.01f);
        }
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
