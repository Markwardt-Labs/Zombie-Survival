namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Ends things in front of the player: the trader's visit, a stranger's stay, a raid and an outpost fight the keeper wins; prints "DEPARTURES FAIL" lines when something vanishes in view.</summary>
    private async Task Departures(GameWorld world)
    {
        int zone = world.City.StartZone;
        float lane = CityMap.LaneY;
        int failed = 0;
        void Check(bool passed, string what)
        {
            if (!passed)
            {
                failed++;
                GD.Print($"DEPARTURES FAIL {what}");
            }
        }

        world.DebugTeleport(zone, new Vector2(900f, lane + 16f));
        await Wait(0.5);
        world.DebugTrader(zone, 1010f);
        int stranger = world.DebugAddStranger(zone, new Vector2(800f, lane));
        await Wait(1.5);
        Shot("departures_stay");
        world.DebugEndStays();
        await Wait(0.8);
        Check(world.Departing.Count(f => f.Walking) == 2, $"{world.Departing.Count(f => f.Walking)} walking away, not 2 (stranger {stranger})");
        Shot("departures_leaving_a");
        await Wait(2.5);
        Shot("departures_leaving_b");
        await Wait(20);
        Check(!world.Departing.Any(f => f.Walking), "someone is still walking after 20 s");
        Check(world.Departing.Count == 1, $"{world.Departing.Count} left standing, not the bare stall alone");
        Shot("departures_gone");

        int street = 3;
        int outpost = world.DebugClaimOutpost(street);
        BuildingInfo building = world.City.Buildings[outpost];
        world.DebugTeleport(street, new Vector2(building.DoorX - 170f, lane));
        world.DebugRecruit(1);
        Check(world.DebugKeep(outpost), "no keeper took the outpost");
        await Wait(1.5);
        Shot("departures_keeper");
        int before = world.Hostiles.Values.Count(h => h.Alive);
        int beaten = world.DebugRepelScouts(outpost);
        await Wait(0.05);
        Shot("departures_volley");
        await Wait(0.9);
        Shot("departures_fallen");
        Check(beaten > 0 && world.Hostiles.Values.Count(h => !h.Alive) >= beaten, $"{beaten} scouts, {world.Hostiles.Values.Count(h => !h.Alive)} bodies (alive before {before})");

        BuildingInfo home = world.City.Buildings[world.Campaign.Base];
        world.DebugTeleport(home.Street, new Vector2(home.DoorX - 60f, lane));
        await Wait(0.5);
        world.DebugBuildForRaid();
        world.DebugStartRaid(RaidType.Standard);
        await Wait(1.5);
        int dragged = world.DebugBringRaiders(home.Street);
        await Wait(0.5);
        Shot("departures_raid");
        int standing = world.Zombies.Values.Where(z => z.Zone == home.Street && z.Alive).Count();
        world.DebugEndRaid();
        await Wait(0.2);
        int left = world.Zombies.Values.Where(z => z.Zone == home.Street && z.Alive).Count();
        Check(dragged > 0 && left >= dragged, $"{dragged} raiders in view, {left} of {standing} zombies left after the raid ended");
        Shot("departures_raid_over");
        await Wait(4);
        Shot("departures_raid_drift");

        // A yard is not swept by distance: whoever is let go there must still be gone once nobody looks.
        int yard = world.City.Manor.YardZone;
        Vector2 middle = world.City.Zones[yard].Floor.GetCenter();
        world.DebugTeleport(yard, middle);
        await Wait(0.5);
        world.DebugClearZone(yard);
        world.DebugSpawnAt(yard, middle + new Vector2(60f, 0f), 3, false);
        await Wait(0.2);
        world.DebugWithdraw(yard);
        int held = world.ZombiesInZone(yard).Count(z => z.Alive);
        Check(held == 3, $"{held} of 3 zombies let go in view stayed");
        world.DebugTeleport(zone, new Vector2(900f, lane + 16f));
        await Wait(4.5);
        int stuck = world.Zombies.Values.Count(z => z.Alive && z.Zone == yard && z.Withdrawn);
        Check(stuck == 0, $"{stuck} zombies let go in the yard are still there with nobody to see them");
        GD.Print(failed == 0 ? "departures: ok" : $"departures: {failed} FAIL");
    }
}
