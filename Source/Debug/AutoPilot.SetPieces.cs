namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Teleports to the street set pieces of every district (the clusters of third round props) and shoots each; --hour sets the time of day (default 12), --per the number of shots per district (default 3).</summary>
    private async Task SetPieces(GameWorld world)
    {
        world.Hud.Visible = false;
        world.Lighting.Cycle.Set(float.Parse(arguments.GetValueOrDefault("hour", "12"), System.Globalization.CultureInfo.InvariantCulture));
        world.Lighting.DebugFreezeClock = true;
        int per = int.Parse(arguments.GetValueOrDefault("per", "3"), System.Globalization.CultureInfo.InvariantCulture);
        HashSet<string> mine = [.. StreetPropCatalog.FourthIds.Except(["fallen_cables", "drip_decal", "tunnel_graffiti", "pipe_bundle", "subway_car", "subway_car_open", "underpass_flood"]).Concat(StreetPropCatalog.ThirdIds.Except(["utility_pole", "sandwich_board", "shopping_carts", "vending_pair", "water_fountain"]))];
        foreach (District district in Enum.GetValues<District>())
        {
            int shots = 0;
            foreach (ZoneInfo street in world.City.Zones.Where(z => z.Kind == ZoneKind.Street && z.District == district && z.StreetIndex >= 0))
            {
                List<float> centers = [];
                foreach (StreetProp prop in street.StreetProps.Where(p => mine.Contains(p.Id)).OrderBy(p => p.Position.X))
                {
                    if (centers.Count == 0 || prop.Position.X - centers[^1] > 220f)
                    {
                        centers.Add(prop.Position.X + 40f);
                    }
                }

                GD.Print($"setpieces {district} street {street.Id}: {centers.Count} clusters ({string.Join(", ", street.SetPieces)})");
                world.DebugClearZone(street.Id);
                foreach (float x in centers)
                {
                    if (shots >= per)
                    {
                        break;
                    }

                    await TourShot(world, street.Id, new Vector2(x, CityMap.LaneY + 6f), $"setpiece_{district}_{shots}", 1.2);
                    shots++;
                }
            }
        }
    }
}
