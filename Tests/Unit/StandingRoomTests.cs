namespace Markwardt.ZombieSurvival;

public sealed class StandingRoomTests(Node testScene) : TestClass(testScene)
{
    private static ZoneInfo Street(params (string Id, Vector2 Foot)[] props)
    {
        ZoneInfo zone = new() { Id = 0, Kind = ZoneKind.Street, Width = 2000f, Height = 360f, Floor = new Rect2(0f, 220f, 2000f, 120f) };
        foreach ((string id, Vector2 foot) in props)
        {
            StreetPropDef def = StreetPropCatalog.Get(id);
            zone.StreetProps.Add(new StreetProp { Id = id, Position = foot, Seed = 1 });
            zone.Blockers.Add(Colliders.Of(def, foot));
        }

        return zone;
    }

    [Test]
    public void SomebodyIsMovedOutOfAWreckAndFromBehindIt()
    {
        ZoneInfo zone = Street(("city_bus", new Vector2(1000f, 292f)));
        Vector2 behind = new(1000f, 262f);
        StandingRoom.Clear(zone, behind).ShouldBeFalse();
        Vector2 found = StandingRoom.Near(zone, behind).ShouldNotBeNull();
        StandingRoom.Clear(zone, found).ShouldBeTrue();
        zone.CanStandBody(found).ShouldBeTrue();
        StandingRoom.Covered(zone, found).ShouldBeLessThanOrEqualTo(StandingRoom.MostCovered);
    }

    [Test]
    public void OpenGroundIsKeptAndTakenGroundIsNot()
    {
        ZoneInfo zone = Street();
        Vector2 spot = new(500f, 284f);
        StandingRoom.Near(zone, spot).ShouldBe(spot);
        Vector2 beside = StandingRoom.Near(zone, spot, 7f, 360f, [spot]).ShouldNotBeNull();
        (Math.Abs(beside.X - spot.X) >= 12f || Math.Abs(beside.Y - spot.Y) >= 12f).ShouldBeTrue();
    }

    [Test]
    public void TradersCartStandsClearInTheStreetsOfSharedCities()
    {
        foreach (CityMap city in TestCities.Get([4, 15, 12345]))
        {
            foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                for (float x = 400f; x < zone.Width - 400f; x += 900f)
                {
                    Vector2 stall = StandingRoom.Stall(zone, new Vector2(x, CityMap.LaneY - 2f), TraderArt.StallWidth / 2f, TraderArt.CounterWidth / 2f, _ => true);
                    zone.CanStandBody(stall, true).ShouldBeTrue($"seed {city.Seed} street {zone.Id} x {x}");
                }
            }
        }
    }
}
