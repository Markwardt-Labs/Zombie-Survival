namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private async Task FinalRaid(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo home = city.Buildings[city.Sources[SourceKind.Food]];
        ZoneInfo room = city.Zones[home.Rooms[0]];
        world.DebugTeleport(room.Id, room.Floor.GetCenter());
        await Wait(0.4);
        world.CampaignAction("base");
        await Wait(0.3);
        GD.Print($"blocker before parts: {world.BeaconBlocker()}");
        world.Campaign.AddProject(BaseProjects.BeaconTower);
        world.Campaign.AddProject(BaseProjects.SirenArray);
        world.Campaign.AddProject(BaseProjects.BeaconLink);
        GD.Print($"blocker with parts: {world.BeaconBlocker()}");
        world.Hud.ToggleLocations();
        await Wait(0.4);
        Shot("beacon_survey");
        world.Hud.ToggleLocations();
        world.ActivateBeacon();
        await Wait(1.0);
        GD.Print($"phase={world.Campaign.Beacon} raiders={world.DebugFinalRaiders}");
        world.DebugTeleport(home.Street, new Vector2(home.DoorX, CityMap.LaneY));
        await Wait(3.0);
        Shot("beacon_street");
        world.DebugFinishFinalRaid();
        await Wait(6.0);
        GD.Print($"after: phase={world.Campaign.Beacon} raiders={world.DebugFinalRaiders}");
        Shot("beacon_won");
    }
}
