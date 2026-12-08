namespace Markwardt.ZombieSurvival;

public sealed partial class GameWorld
{
    private float beaconLeft;

    private float beaconPulse;

    private float beaconEvery;

    private float beaconRadius;

    private string beaconSound = string.Empty;

    private int beaconZone;

    private Vector2 beaconPoint;

    /// <summary>Starts a far off noise that repeats and draws the dead of the street toward it (a bell, a generator); only one at a time.</summary>
    private bool StartBeacon(string sound, float seconds, float every, float radius, int street, Vector2 around)
    {
        if (beaconLeft > 0f)
        {
            return false;
        }

        Vector2? point = City.FindStreetPoint(spawnRandom, street, around, 460f, 820f);
        if (point == null)
        {
            return false;
        }

        beaconSound = sound;
        beaconLeft = seconds;
        beaconEvery = every;
        beaconRadius = radius;
        beaconPulse = 0f;
        beaconZone = street;
        beaconPoint = new Vector2(point.Value.X, CityMap.LaneY);
        return true;
    }

    private void TickBeacon(float dt)
    {
        if (beaconLeft <= 0f)
        {
            return;
        }

        beaconLeft -= dt;
        beaconPulse -= dt;
        if (beaconPulse > 0f)
        {
            return;
        }

        beaconPulse = beaconEvery;
        BroadcastSound(beaconSound, beaconZone, beaconPoint);
        BroadcastScene(beaconSound == "bell" ? WorldSceneKind.ChurchBell : WorldSceneKind.Generator, beaconZone, beaconPoint);
        LureZombies(beaconZone, beaconPoint, beaconRadius * WeatherRules.NoiseFactor(eventKind), beaconPoint, beaconEvery + 3f);
    }

    /// <summary>Brings a wall down a street away: one crash that draws the dead of the street, and a few of them under the dust.</summary>
    private bool CollapseWall(int street, Vector2 around, District district)
    {
        Vector2? point = City.FindStreetPoint(spawnRandom, street, around, 380f, 700f);
        if (point == null)
        {
            return false;
        }

        Vector2 spot = new(point.Value.X, CityMap.LaneY);
        BroadcastSound("wallcrash", street, spot);
        BroadcastFx(street, spot + new Vector2(0f, -20f), FxKind.Wood);
        BroadcastScene(WorldSceneKind.RubbleHeap, street, spot);
        LureZombies(street, spot, 700f * WeatherRules.NoiseFactor(eventKind), spot, 12f);
        SpawnAround(street, spot, Difficulty.Zombies(ZombieRoster.Scale(spawnRandom.Int(2, 5), ZombieGroup, 6, district, Players.Count)), 30f, 120f, false);
        return true;
    }

    /// <summary>Leaves the dead milling around a dropped bag with crows calling over it.</summary>
    private bool LeaveCrows(int street, Vector2 around, District district)
    {
        Vector2? start = City.FindStreetPoint(spawnRandom, street, around, 420f, 800f);
        if (start == null)
        {
            return false;
        }

        ZoneInfo zone = City.Zones[street];
        float x = Math.Clamp(start.Value.X, zone.Floor.Position.X + 260f, zone.Floor.End.X - 260f);
        AddSite(EventSiteKind.Crate, street, new Vector2(x, zone.Floor.End.Y - 8f), spawnRandom.Chance(0.5f) ? "duffel_st" : "suitcase_st", EventSite.BagSeed + spawnRandom.Int(0, 3));
        SpawnAround(street, new Vector2(x, CityMap.LaneY), Difficulty.Zombies(ZombieRoster.Scale(spawnRandom.Int(3, 7), ZombieGroup, 8, district, Players.Count)), 40f, 160f, false);
        BroadcastSound("crowcall", street, new Vector2(x, CityMap.LaneY));
        BroadcastScene(WorldSceneKind.Crows, street, new Vector2(x, CityMap.LaneY));
        return true;
    }
}
