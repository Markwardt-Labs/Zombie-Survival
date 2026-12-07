namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Makes a base with guards, a turret and an electric fence, starts a raid and takes screenshots of the guards waiting, striking and the fallen raiders.</summary>
    private async Task Defenders(GameWorld world)
    {
        CityMap city = world.City;
        world.Hud.Visible = arguments.ContainsKey("hud");
        BuildingInfo home = city.Buildings[city.Sources[SourceKind.Food]];
        ZoneInfo room = city.Zones[home.Rooms[0]];
        world.DebugTeleport(room.Id, room.Floor.GetCenter());
        await Wait(0.4);
        world.CampaignAction("base");
        await Wait(0.3);
        GD.Print($"encounters={world.Encounters.Count(e => e.Specialist == null)} food={world.Campaign.IsConnected(SourceKind.Food)} capacity={world.Survivors.Capacity}");
        int guards = world.DebugSetupDefense(int.Parse(arguments.GetValueOrDefault("guards", "5"), System.Globalization.CultureInfo.InvariantCulture), !arguments.ContainsKey("noturret"), !arguments.ContainsKey("nofence"));
        GD.Print($"base={world.Campaign.Base} guards={guards} projects={string.Join(",", world.Campaign.Projects)}");
        world.DebugTeleport(home.Street, new Vector2(home.DoorX, CityMap.LaneY + 24));
        await Wait(0.8);
        Shot("defenders_calm");
        GD.Print($"calm: {world.DebugDefenseSummary()}");
        world.DebugBeginRaid();
        world.DebugHoldDefense();
        await Wait(1.2);
        world.DebugHeal();
        Shot("defenders_gather");
        GD.Print($"gather: {world.DebugDefenseSummary()}");
        for (int wait = 0; wait < 5; wait++)
        {
            await Wait(1.0);
            world.DebugHeal();
        }

        Shot("defenders_arrive");
        GD.Print($"arrive: {world.DebugDefenseSummary()}");
        for (int round = 0; round < 3; round++)
        {
            world.DebugHeal();
            world.DebugDefendNow();
            for (int frame = 0; frame < 4; frame++)
            {
                await Wait(0.12);
                Shot($"defenders_fight{round}_{frame}");
            }

            GD.Print($"round {round}: {world.DebugDefenseSummary()} clips={string.Join(",", world.Defenders.Values.Select(d => d.Clip))}");
        }

        await Wait(1.5);
        world.DebugHeal();
        Shot("defenders_corpses");
        GD.Print($"end: {world.DebugDefenseSummary()}");
    }
}
