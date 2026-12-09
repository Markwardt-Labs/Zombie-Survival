namespace Markwardt.ZombieSurvival;

public sealed partial class GameWorld
{
    private float carAlarmLeft;

    private float carAlarmPulse;

    private int carAlarmBeat;

    private int carAlarmZone;

    private Vector2 carAlarmPoint;

    /// <summary>Sets a car alarm off in the street: it rings every few seconds and the dead near enough follow the sound.</summary>
    private bool StartCarAlarm(int street, Vector2 around)
    {
        if (carAlarmLeft > 0f)
        {
            return false;
        }

        Vector2? point = City.FindStreetPoint(spawnRandom, street, around, 320f, 640f);
        if (point == null)
        {
            return false;
        }

        carAlarmZone = street;
        carAlarmPoint = new Vector2(point.Value.X, CityMap.LaneY);
        carAlarmLeft = WorldEventPlan.AlarmSeconds;
        carAlarmPulse = 0f;
        return true;
    }

    private void TickCarAlarm(float dt)
    {
        if (carAlarmLeft <= 0f)
        {
            return;
        }

        carAlarmLeft -= dt;
        carAlarmPulse -= dt;
        if (carAlarmPulse > 0f)
        {
            return;
        }

        carAlarmPulse = WorldEventPlan.AlarmPulse;
        BroadcastSound(carAlarmBeat++ % 3 == 2 ? "carhorn" : "alarm", carAlarmZone, carAlarmPoint);
        BroadcastFx(carAlarmZone, carAlarmPoint, FxKind.CarAlarm);
        LureZombies(carAlarmZone, carAlarmPoint, WorldEventPlan.AlarmRadius * WeatherRules.NoiseFactor(eventKind), carAlarmPoint, WorldEventPlan.AlarmPulse + 2f);
    }

    /// <summary>Fires a few shots out of sight: the dead of the street drift toward the sound and stand there for a while.</summary>
    private bool HearGunfire(int street, Vector2 around, District district)
    {
        Vector2? point = City.FindStreetPoint(spawnRandom, street, around, 520f, 900f);
        if (point == null)
        {
            return false;
        }

        Vector2 spot = new(point.Value.X, CityMap.LaneY);
        int shots = spawnRandom.Int(3, 6);
        for (int i = 0; i < shots; i++)
        {
            BroadcastSound(spawnRandom.Chance(0.5f) ? "shot_pistol" : "shot_rifle", street, spot);
        }

        LureZombies(street, spot, WorldEventPlan.GunfireRadius * WeatherRules.NoiseFactor(eventKind), spot, WorldEventPlan.GunfireSeconds);
        SpawnAround(street, spot, Difficulty.Zombies(ZombieRoster.Scale(spawnRandom.Int(1, 3), ZombieGroup, 4, district, Players.Count)), 30f, 140f, false);
        return true;
    }

    /// <summary>Leaves a traveler's bag beside a wreck, with the dead that chased them standing nearby.</summary>
    private bool LeaveRoadsideStash(int street, Vector2 around, District district)
    {
        Vector2? start = City.FindStreetPoint(spawnRandom, street, around, 320f, 640f);
        if (start == null)
        {
            return false;
        }

        ZoneInfo zone = City.Zones[street];
        float x = Math.Clamp(start.Value.X, zone.Floor.Position.X + 260f, zone.Floor.End.X - 260f);
        IReadOnlyList<string> wrecks = WorldEventPlan.ConvoyProps(district);
        AddSite(EventSiteKind.Wreck, street, new Vector2(x, zone.Floor.End.Y - 8f), wrecks[spawnRandom.Int(0, wrecks.Count)]);
        AddSite(EventSiteKind.Crate, street, new Vector2(x + 70f, zone.Floor.End.Y - 8f), spawnRandom.Chance(0.5f) ? "duffel_st" : "suitcase_st", EventSite.BagSeed + spawnRandom.Int(0, 3));
        SpawnAround(street, new Vector2(x, CityMap.LaneY), Difficulty.Zombies(ZombieRoster.Scale(spawnRandom.Int(2, 5), ZombieGroup, 6, district, Players.Count)), 40f, 180f, false);
        BroadcastSound("click", street, new Vector2(x, CityMap.LaneY));
        return true;
    }

    /// <summary>Puts a howler at the edge of a street, calling.</summary>
    private bool LeaveHowler(int street, Vector2 around, District district)
    {
        Vector2? point = City.FindStreetPoint(spawnRandom, street, around, 380f, 700f);
        if (point == null)
        {
            return false;
        }

        ZombieActor howler = SpawnZombie(ZombieKind.Howler, street, point.Value);
        howler.Aggro = false;
        SpawnAround(street, point.Value, Difficulty.Zombies(ZombieRoster.Scale(spawnRandom.Int(1, 4), ZombieGroup, 5, district, Players.Count)), 60f, 220f, false);
        BroadcastSound("howl", street, point.Value);
        return true;
    }
}
