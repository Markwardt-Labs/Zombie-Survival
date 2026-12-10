namespace Markwardt.ZombieSurvival;

public class ManorHomeTests(Node testScene) : TestClass(testScene)
{
    private static readonly ManorHomeState busy = new()
    {
        Day = 30,
        Raids = 7,
        Outposts = 7,
        Districts = 6,
        Jobs = 14,
        CampsFreed = 3,
        Elites = 2,
        Fallen = 4,
        Fish = 12,
        Pets = 2,
        Powers = 2,
        Won = true,
        Residents = [.. Enumerable.Range(0, 8).Select(i => new ManorResident(i + 1, (SurvivorTrade)(i % 7), (Belonging)(i * 4), i == 2))],
    };

    private static (CityMap City, List<ManorRoomSpace> Rooms) Manor(int seed, bool built)
    {
        CityMap city = TestCities.Get(seed);
        IReadOnlyList<BaseSpot> spots = built ? BaseLayoutPlan.ForCity(city, city.Manor.BuildingId, BaseProjects.All.Select(p => p.Id), seed).Spots : [];
        return (city, ManorHomeSpaces.Rooms(city, spots, _ => null));
    }

    [Test]
    public void AKeepsakeNeverCoversWhatStandsInTheRoomsOfTheManor()
    {
        foreach ((int seed, bool built) in new[] { (4, false), (4, true), (15, true) })
        {
            (CityMap _, List<ManorRoomSpace> rooms) = Manor(seed, built);
            IReadOnlyList<ManorKeepsake> keepsakes = ManorHomePlan.Rooms(rooms, busy, seed);
            keepsakes.Count.ShouldBeGreaterThan(25);
            for (int i = 0; i < keepsakes.Count; i++)
            {
                ManorKeepsake keepsake = keepsakes[i];
                bool wall = keepsake.Mount == ManorMount.Wall;
                ManorRoomSpace room = rooms.First(r => r.Zone == keepsake.Zone && keepsake.Area.GetCenter().X >= r.X0 && keepsake.Area.GetCenter().X < r.X1);
                (wall ? room.Wall : room.Floor).Any(t => t.Intersects(keepsake.Area)).ShouldBeFalse($"{seed} {keepsake.Kind} {keepsake.Area}");
                keepsakes.Skip(i + 1).Any(o => o.Zone == keepsake.Zone && o.Mount == keepsake.Mount && o.Area.Intersects(keepsake.Area)).ShouldBeFalse($"{seed} {keepsake.Kind}");
                keepsake.Area.Position.X.ShouldBeGreaterThanOrEqualTo(room.X0 + ZoneInfo.SideWall);
                keepsake.Area.End.X.ShouldBeLessThanOrEqualTo(room.X1 - ZoneInfo.SideWall);
                keepsake.Area.Position.Y.ShouldBeGreaterThanOrEqualTo(wall ? 0f : ZoneInfo.FloorTop);
                keepsake.Area.End.Y.ShouldBeLessThanOrEqualTo(wall ? ZoneInfo.FloorTop : ZoneInfo.FloorTop + ManorInteriorPlan.ManorDepth);
            }
        }
    }

    [Test]
    public void WhatWasDoneAndWhoLivesThereShows()
    {
        (CityMap _, List<ManorRoomSpace> rooms) = Manor(4, false);
        List<ManorKeepsakeKind> bare = [.. ManorHomePlan.Rooms(rooms, new ManorHomeState(), 4).Select(k => k.Kind)];
        List<ManorKeepsakeKind> full = [.. ManorHomePlan.Rooms(rooms, busy, 4).Select(k => k.Kind)];
        ManorKeepsakeKind[] won = [ManorKeepsakeKind.OutpostMap, ManorKeepsakeKind.RaiderTrophy, ManorKeepsakeKind.CampFlags, ManorKeepsakeKind.JobBoard, ManorKeepsakeKind.Remembrance, ManorKeepsakeKind.Laurel, ManorKeepsakeKind.PetBed];
        foreach (ManorKeepsakeKind kind in won)
        {
            full.ShouldContain(kind);
            bare.ShouldNotContain(kind);
        }

        bare.ShouldContain(ManorKeepsakeKind.PotRack);
        bare.ShouldContain(ManorKeepsakeKind.CoatRack);
        full.Count(k => k is ManorKeepsakeKind.KeepsakeShelf or ManorKeepsakeKind.KeepsakeLedge).ShouldBe(ManorHomeState.MostResidents);
    }

    [Test]
    public void ThePlanRepeatsAndTheKeyFollowsWhatShows()
    {
        (CityMap _, List<ManorRoomSpace> rooms) = Manor(15, true);
        ManorHomePlan.Rooms(rooms, busy, 15).ShouldBe(ManorHomePlan.Rooms(rooms, busy, 15));
        (busy with { Raids = 8 }).Key.ShouldBe(busy.Key);
        (busy with { Raids = 1 }).Key.ShouldNotBe(busy.Key);
        (busy with { Residents = [] }).Key.ShouldNotBe(busy.Key);
    }

    [Test]
    public void ThingsStandingInTheYardAreWhereNobodyWalks()
    {
        CityMap city = TestCities.Get(4);
        ManorGrounds manor = city.Manor;
        ZoneInfo yard = city.Zones[manor.YardZone];
        ManorYardSpace space = new(yard.Id, manor.HouseX, manor.HouseBaseY, manor.YardGateX, manor.FenceY, yard.Width, []);
        IReadOnlyList<ManorKeepsake> keepsakes = ManorHomePlan.Yard(space, busy, 4);
        List<ManorKeepsake> standing = [.. keepsakes.Where(k => k.Mount == ManorMount.Stand)];
        standing.Count.ShouldBe(4);
        foreach (ManorKeepsake keepsake in standing)
        {
            (keepsake.Area.End.Y <= yard.Floor.Position.Y || keepsake.Area.End.Y >= yard.Floor.End.Y).ShouldBeTrue($"{keepsake.Kind} {keepsake.Area}");
            standing.Count(o => o.Area.Intersects(keepsake.Area)).ShouldBe(1);
        }

        keepsakes.Count(k => k.Kind == ManorKeepsakeKind.CampBanner).ShouldBe(3);
        ManorHomePlan.Yard(space, new ManorHomeState(), 4).Select(k => k.Kind).ShouldBe([ManorKeepsakeKind.Woodpile, ManorKeepsakeKind.BootBench]);
    }

    [Test]
    public void EveryKeepsakeIsPaintedInsideItsSize()
    {
        foreach (ManorKeepsakeKind kind in Enum.GetValues<ManorKeepsakeKind>())
        {
            bool shelf = kind is ManorKeepsakeKind.KeepsakeShelf or ManorKeepsakeKind.KeepsakeLedge;
            for (int amount = 0; amount <= (shelf ? 35 : 12); amount++)
            {
                PixelCanvas canvas = ManorKeepsakeArt.Paint(kind, amount, shelf ? (amount % 7) + (amount % 2 * 100) : amount % 4);
                canvas.Spilled.ShouldBe(0, $"{kind} {amount}");
                new Vector2I(canvas.Width, canvas.Height).ShouldBe(ManorHomePlan.Size(kind));
                canvas.Image.GetUsedRect().HasArea().ShouldBeTrue($"{kind} {amount}");
                canvas.Image.Dispose();
            }
        }
    }
}
