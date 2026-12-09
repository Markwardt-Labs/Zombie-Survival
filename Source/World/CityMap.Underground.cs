namespace Markwardt.ZombieSurvival;

public sealed partial class CityMap
{
    /// <summary>Runs the round thirteen passes for the places under and above the streets, each from a stream of its own (9600 for tunnels, 9700 for roofs) after the coverage pass, so no earlier prop, container or encounter moves.</summary>
    private void ApplyUnderground()
    {
        foreach (ZoneInfo tunnel in Zones.Where(z => z.Kind == ZoneKind.Tunnel))
        {
            DistrictDressing.TunnelUnderground(tunnel, SeededRandom.From(Seed, 9600, tunnel.Id));
        }

        foreach (BuildingInfo building in Buildings.Where(b => b.HasRoof))
        {
            RoofLayout.Dress(Zones[building.Roof], SeededRandom.From(Seed, 9700, building.Roof), building.Type);
        }
    }
}
