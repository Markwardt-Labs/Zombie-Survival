namespace Markwardt.ZombieSurvival.Tests;

/// <summary>Checks where tunnels are lit and where their painted tags hang.</summary>
public sealed class TunnelDecorTests(Node testScene) : TestClass(testScene)
{
    private static IEnumerable<(CityMap City, ZoneInfo Zone)> Tunnels()
        => new[] { 4, 15, 12345 }.Select(TestCities.Get).SelectMany(city => city.Zones.Where(z => z.Kind == ZoneKind.Tunnel).Select(z => (city, z)));

    [Test]
    public void TagsHangClearOfWhatStandsInFrontAndEachOther()
    {
        foreach ((CityMap _, ZoneInfo zone) in Tunnels())
        {
            float half = (StreetPropCatalog.Get("tunnel_graffiti").Width / 2f) - 8f;
            Dictionary<int, float> places = TunnelDecor.TagPlaces(zone, TunnelWall.Plan(zone));
            foreach ((int index, float x) in places)
            {
                TunnelDecor.Covers(zone, zone.StreetProps[index].Position.Y).Any(c => c.From < x + half && c.To > x - half).ShouldBeFalse($"{zone.Access} {x}");
            }

            List<float> placed = [.. places.Values.Order()];

            for (int i = 1; i < placed.Count; i++)
            {
                (placed[i] - placed[i - 1]).ShouldBeGreaterThanOrEqualTo(half * 2f, $"{zone.Access} {placed[i]}");
            }
        }
    }

    [Test]
    public void EveryWayUpAndEveryTunnelIsLit()
    {
        foreach ((CityMap _, ZoneInfo zone) in Tunnels())
        {
            List<TunnelLight> lights = TunnelDecor.Lights(zone, TunnelWall.Plan(zone));
            lights.Count(l => l.Kind == TunnelLightKind.Shaft).ShouldBe(zone.Gates.Count(g => g.Kind != GateKind.RubbleEdge));
            if (zone.Access != AccessType.Catacomb)
            {
                lights.Count(l => l.Kind == TunnelLightKind.Bulkhead).ShouldBeGreaterThan(1, zone.Access.ToString());
            }

            if (zone.Access != AccessType.Subway)
            {
                lights.ShouldContain(l => l.Kind == TunnelLightKind.Fungus, zone.Access.ToString());
            }

            TunnelDecor.Lights(zone, TunnelWall.Plan(zone)).ShouldBe(lights);
        }
    }
}
