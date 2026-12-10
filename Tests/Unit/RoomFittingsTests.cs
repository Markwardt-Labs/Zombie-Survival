namespace Markwardt.ZombieSurvival;

public class RoomFittingsTests(Node testScene) : TestClass(testScene)
{
    private static IEnumerable<(CityMap City, ZoneInfo Floor, BuildingInfo Building)> Floors()
    {
        foreach (CityMap city in TestCities.Get([4, 15]))
        {
            foreach (ZoneInfo floor in city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor))
            {
                yield return (city, floor, city.Buildings[floor.BuildingId]);
            }
        }
    }

    private static IReadOnlyList<RoomFitting> Plan(ZoneInfo floor, BuildingInfo building)
        => RoomFittings.Plan(floor, building.Type, building.Ruin, WallDecorRules.Offsets(floor), []);

    [Test]
    public void AFittingNeverCoversADoorAWindowADecorationOrFurniture()
    {
        int fittings = 0;
        foreach ((CityMap _, ZoneInfo floor, BuildingInfo building) in Floors())
        {
            IReadOnlyDictionary<int, Vector2> hung = WallDecorRules.Offsets(floor);
            List<Rect2> openings = RoomFittings.Taken(floor, hung, [], false);
            List<Rect2> standing = RoomFittings.Taken(floor, hung, [], true);
            IReadOnlyList<RoomFitting> planned = Plan(floor, building);
            for (int i = 0; i < planned.Count; i++)
            {
                RoomFitting fitting = planned[i];
                (RoomFittings.IsDamage(fitting.Kind) ? openings : standing).Any(t => t.Intersects(fitting.Area)).ShouldBeFalse($"{floor.Id} {fitting.Kind}");
                planned.Skip(i + 1).Any(o => o.Area.Intersects(fitting.Area)).ShouldBeFalse($"{floor.Id} {fitting.Kind}");
                RoomSection section = floor.Sections[fitting.Section];
                section.Row.ShouldBe(0);
                fitting.Area.Position.X.ShouldBeGreaterThanOrEqualTo(section.X0 + ZoneInfo.SideWall);
                fitting.Area.End.X.ShouldBeLessThanOrEqualTo(section.X1 - ZoneInfo.SideWall);
                fitting.Area.Position.Y.ShouldBeGreaterThanOrEqualTo(0f);
                fitting.Area.End.Y.ShouldBeLessThanOrEqualTo(ZoneInfo.FloorTop);
                fittings++;
            }
        }

        fittings.ShouldBeGreaterThan(500);
    }

    [Test]
    public void ThePlanRepeatsAndTellsThePlaceApart()
    {
        Dictionary<BuildingType, HashSet<RoomFittingKind>> byType = [];
        foreach ((CityMap _, ZoneInfo floor, BuildingInfo building) in Floors())
        {
            Plan(floor, building).ShouldBe(Plan(floor, building));
            byType.TryAdd(building.Type, []);
            byType[building.Type].UnionWith(Plan(floor, building).Select(f => f.Kind));
        }

        byType[BuildingType.Clinic].ShouldContain(RoomFittingKind.EyeChart);
        byType[BuildingType.Church].ShouldContain(RoomFittingKind.Cross);
        byType[BuildingType.House].ShouldContain(RoomFittingKind.Photos);
        byType[BuildingType.Warehouse].ShouldContain(RoomFittingKind.ChainHoist);
        byType[BuildingType.House].ShouldNotContain(RoomFittingKind.ChainHoist);
        RoomFittings.Choices(BuildingType.Bank, RoomType.Lobby, District.Downtown).ShouldContain(RoomFittingKind.ClockRow);
    }

    [Test]
    public void EveryFittingIsPaintedInsideItsSizeInEveryLook()
    {
        List<string> spilled = [];
        foreach (RoomFittingKind kind in Enum.GetValues<RoomFittingKind>())
        {
            for (int look = 0; look < RoomFittings.Looks; look++)
            {
                PixelCanvas canvas = FittingArt.Paint(kind, look);
                if (canvas.Spilled > 0)
                {
                    spilled.Add($"{kind} {look}: {canvas.Spilled}");
                }

                (canvas.Width, canvas.Height).ShouldBe((RoomFittings.Size(kind).Width, RoomFittings.Size(kind).Height));
                canvas.Image.IsInvisible().ShouldBeFalse($"{kind} {look}");
                canvas.Image.Dispose();
            }
        }

        spilled.ShouldBeEmpty(string.Join(", ", spilled));
    }

    [Test]
    public void FloorMarksStayOnTheFloorAndRuinCracksIt()
    {
        HashSet<RoomFloorMarkKind> seen = [];
        foreach ((CityMap _, ZoneInfo floor, BuildingInfo building) in Floors())
        {
            IReadOnlyList<RoomFloorMark> marks = RoomFloorMarks.Plan(floor, building.Type, building.Ruin);
            foreach (RoomFloorMark mark in marks)
            {
                mark.Area.Position.X.ShouldBeGreaterThanOrEqualTo(0f, $"{floor.Id} {mark.Kind}");
                mark.Area.End.X.ShouldBeLessThanOrEqualTo(floor.Width, $"{floor.Id} {mark.Kind}");
                mark.Area.Position.Y.ShouldBeGreaterThanOrEqualTo(ZoneInfo.FloorTop, $"{floor.Id} {mark.Kind}");
                mark.Area.End.Y.ShouldBeLessThanOrEqualTo(floor.Height, $"{floor.Id} {mark.Kind}");
                seen.Add(mark.Kind);
            }

            RoomFloorMarks.Plan(floor, building.Type, 0).ShouldNotContain(m => m.Kind == RoomFloorMarkKind.Cracks || m.Kind == RoomFloorMarkKind.Rubble);
        }

        seen.ShouldContain(RoomFloorMarkKind.Drain);
        seen.ShouldContain(RoomFloorMarkKind.AisleRunner);
        seen.ShouldContain(RoomFloorMarkKind.BayLines);
        seen.ShouldContain(RoomFloorMarkKind.Cracks);
    }

    [Test]
    public void WindowsAreDressedByThePlaceAndBreakWithRuin()
    {
        HashSet<WindowDressing> Dressings(BuildingType building, int ruin)
            => [.. Enumerable.Range(1, 400).Select(seed => WindowDressingRules.Choose(building, RoomType.Living, District.Midtown, ruin, new WindowInfo { Side = GateSide.North, Position = 60f, Kind = WindowKind.Medium, Seed = seed }).Dressing)];

        Dressings(BuildingType.Office, 0).ShouldContain(WindowDressing.Blinds);
        Dressings(BuildingType.Office, 0).ShouldNotContain(WindowDressing.CafeCurtain);
        Dressings(BuildingType.Diner, 0).ShouldContain(WindowDressing.CafeCurtain);
        Dressings(BuildingType.Church, 0).ShouldContain(WindowDressing.Leaded);
        Dressings(BuildingType.House, 3).ShouldContain(WindowDressing.Boards);
        Dressings(BuildingType.House, 3).ShouldContain(WindowDressing.Broken);
        WindowDressingRules.Choose(BuildingType.Church, RoomType.Sanctuary, District.OldTown, 3, new WindowInfo { Side = GateSide.North, Position = 60f, Kind = WindowKind.Tall, Stained = true, Seed = 5 }).Dressing.ShouldBe(WindowDressing.Bare);
    }

    [Test]
    public void ThingsThatSoundAreFoundWhereTheyStandAndOnlyNearOnesAreHeard()
    {
        HashSet<string> heard = [];
        foreach ((CityMap city, ZoneInfo floor, BuildingInfo building) in Floors())
        {
            foreach (PlaceSound source in PlaceSounds.Sources(floor, Plan(floor, building)))
            {
                SoundBank.Has(source.Name).ShouldBeTrue(source.Name);
                heard.Add(source.Name);
            }
        }

        foreach (ZoneInfo roof in TestCities.Get([4])[0].Zones.Where(z => z.IsRoof))
        {
            heard.UnionWith(PlaceSounds.Sources(roof, []).Select(s => s.Name));
        }

        heard.ShouldContain("clocktick");
        heard.ShouldContain("tapdrip");
        heard.ShouldContain("turbinecreak");
        IReadOnlyList<PlaceSound> two = [new("clocktick", new Vector2(10f, 100f)), new("tapdrip", new Vector2(900f, 100f))];
        PlaceSounds.Near(two, new Vector2(0f, 120f), 0.99f)!.Value.Name.ShouldBe("clocktick");
        PlaceSounds.Near(two, new Vector2(450f, 100f), 0.5f).ShouldBeNull();
    }

    [Test]
    public void PlacesHaveVoicesAndAirOfTheirOwn()
    {
        foreach (float roll in new[] { 0f, 0.3f, 0.6f, 0.99f })
        {
            foreach (BuildingType building in Enum.GetValues<BuildingType>())
            {
                SoundBank.Has(PlaceSounds.Of(building, roll)).ShouldBeTrue();
            }

            foreach (AccessType access in Enum.GetValues<AccessType>())
            {
                SoundBank.Has(PlaceSounds.Tunnel(access, roll)).ShouldBeTrue();
            }
        }

        PlaceSounds.Tunnel(AccessType.Subway, 0f).ShouldNotBe(PlaceSounds.Tunnel(AccessType.Catacomb, 0f));
        float[] Levels(BuildingType building)
        {
            float[] levels = new float[AmbiencePlan.LayerCount];
            AmbiencePlan.Fill(new AmbienceScene(ZoneKind.Room, AccessType.Street, District.Midtown, false, RideKind.None, false, Building: building), levels, new float[AmbiencePlan.LayerCount]);
            return levels;
        }

        Levels(BuildingType.Cathedral)[(int)AmbienceLayer.HallAir].ShouldBe(1f);
        Levels(BuildingType.Foundry)[(int)AmbienceLayer.Works].ShouldBe(1f);
        Levels(BuildingType.Hospital)[(int)AmbienceLayer.Ward].ShouldBe(1f);
        Levels(BuildingType.House)[(int)AmbienceLayer.HallAir].ShouldBe(0f);
        Levels(BuildingType.House)[(int)AmbienceLayer.Works].ShouldBe(0f);

        foreach (string name in SoundBank.Places)
        {
            short[] samples = SoundBank.Samples(name);
            samples.Length.ShouldBeLessThan(SoundBank.SampleRate * 4, name);
            samples.Max(s => Math.Abs((int)s)).ShouldBeInRange(2000, 16000, name);
        }
    }
}
