namespace Markwardt.ZombieSurvival;

public sealed partial class AutoPilot
{
    /// <summary>Strangers in a street, a talk with one, a bedroll, a lightning strike and a looter band, with a screenshot of each.</summary>
    private async Task Living(GameWorld world)
    {
        CityMap city = world.City;
        int street = city.Info(District.Midtown)?.Streets[0] ?? 0;
        ZoneInfo zone = city.Zones[street];
        world.DebugTeleport(street, new Vector2(Math.Min(1500, zone.Floor.End.X - 700), CityMap.LaneY));
        await Wait(1.0);

        GD.Print($"living: strangers began={world.ForceEvent(WorldEventKind.Strangers)}");
        await Wait(1.0);
        StrangerSpot? stranger = world.DebugStrangers.FirstOrDefault();
        if (stranger != null)
        {
            world.DebugTeleport(stranger.Zone, stranger.Position + new Vector2(-24, 4));
            await Wait(1.0);
            GD.Print($"living: stranger {stranger.Name} party={stranger.Party} prompt='{world.PromptText}'");
            Shot("living_stranger");
            await Tap(GameInput.Interact);
            await Wait(0.8);
            GD.Print($"living: talking={world.Talking}");
            Shot("living_stranger_talk");
            world.EndTalk(null);
            await Wait(0.3);
        }

        world.DebugLayBedroll();
        await Wait(0.8);
        GD.Print($"living: bedroll={world.LocalBedroll != null} prompt='{world.PromptText}'");
        Shot("living_bedroll");

        GD.Print($"living: lightning began={world.ForceEvent(WorldEventKind.LightningStrike)}");
        await Wait(1.2);
        Shot("living_lightning");
        GD.Print($"living: looters began={world.ForceEvent(WorldEventKind.LooterBand)}");
        await Wait(1.0);
        Shot("living_looters");
        foreach (RaidType type in RaidTypeRules.Special)
        {
            world.DebugStartRaid(type);
            await Wait(1.0);
            GD.Print($"living: raid {type} -> {world.CurrentRaidType} active={world.RaidActive}");
        }
    }
}
