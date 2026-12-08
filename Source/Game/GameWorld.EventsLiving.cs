namespace Markwardt.ZombieSurvival;

public sealed partial class GameWorld
{
    /// <summary>Hits a point in the street with a bolt: thunder, a flash of sparks and a fire that draws the dead.</summary>
    private bool StrikeLightning(int street, Vector2 around)
    {
        Vector2? point = City.FindStreetPoint(spawnRandom, street, around, 260f, 620f);
        if (point == null)
        {
            return false;
        }

        Vector2 spot = new(point.Value.X, CityMap.LaneY);
        BroadcastFx(street, spot, FxKind.Spark);
        BroadcastSound(spawnRandom.Chance(0.5f) ? "thunder_b" : "thunder_c", street, spot);
        HostStartPatch(street, spot, GadgetRules.ThrowMolotov);
        return true;
    }

    /// <summary>Leaves a wrecked vehicle with hostile survivors picking through it.</summary>
    private bool LeaveLooterBand(int street, Vector2 around, District district)
    {
        Vector2? start = City.FindStreetPoint(spawnRandom, street, around, 420f, 720f);
        if (start == null || bands.Any(b => b.Kind == HostileBandKind.Caravan))
        {
            return false;
        }

        ZoneInfo zone = City.Zones[street];
        float x = Math.Clamp(start.Value.X, zone.Floor.Position.X + 200f, zone.Floor.End.X - 200f);
        IReadOnlyList<string> props = WorldEventPlan.ConvoyProps(district);
        AddSite(EventSiteKind.Wreck, street, new Vector2(x, zone.Floor.End.Y - 8f), props[0]);
        AddSite(EventSiteKind.Cargo, street, new Vector2(x + 60f, zone.Floor.End.Y - 6f), "supply_crate");
        HostileBand band = new(nextBandId++, HostileBandKind.Caravan);
        int count = 2 + (ZombieGroup >= 4 ? 1 : 0) + (Players.Count > 2 ? 1 : 0);
        for (int i = 0; i < count; i++)
        {
            Vector2 point = new(Math.Clamp(x - 30f + (i * 26f), CityMap.Margin, zone.Width - CityMap.Margin), CityMap.LaneY + (((i % 3) - 1) * 16f));
            if (!zone.CanStand(point))
            {
                point = new Vector2(point.X, CityMap.LaneY);
            }

            SpawnHostile(i == 0 ? HostileKind.Leader : HostileKind.Raider, street, point, band);
        }

        bands.Add(band);
        BroadcastSound("hostilegrunt", street, new Vector2(x, CityMap.LaneY));
        return true;
    }
}
