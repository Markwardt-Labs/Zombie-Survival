namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static string NetState(GameWorld world)
        => $"base={world.Campaign.Base} outposts={string.Join(',', world.Campaign.Outposts.Order())} blocked={string.Join(',', world.Campaign.Blocked.Order())} lost={string.Join(',', world.Campaign.Lost.Order())} projects={string.Join(',', world.Campaign.Projects.Order())} beacon={world.Campaign.Beacon} survivors={world.Survivors.Count} members=[{string.Join(',', world.Survivors.Members.OrderBy(m => m.Id).Select(m => $"{m.Id}:{m.Role}:{m.Outpost}"))}] specialists=[{string.Join(',', world.Survivors.Specialists.OrderBy(m => m.Id).Select(m => m.Specialist))}] requests=[{string.Join(',', world.Requests.Active.OrderBy(r => r.Id).Select(r => $"{r.Id}:{r.Kind}"))}] event={world.ActiveEvent} sites={world.EventSites.Count} elitesKilled=[{string.Join(',', world.Elites.Killed.Order())}] done={world.Campaign.Done.Count} powers={world.Campaign.Powers.Count} stash={world.Manor.Stash.Where(s => s.Value > 0).Sum(s => s.Value)} rubble={world.City.Rubble.Count(r => world.RubbleCleared(r.Id))}";

    private static string NetLocalState(GameWorld world)
        => $"[local zone={world.Local.Zone} bag={world.Local.Bag.Slots.Where(s => s != null).Sum(s => s!.Count)} melee={world.Skills.Level(SkillKind.Melee)}/{world.Skills.Xp(SkillKind.Melee)} stealth={world.Skills.Xp(SkillKind.Stealth)} party=[{world.DebugPartySummary()}] zombies={world.DebugZombieCounts()} hostiles=[{world.DebugHostileSummary()}]]";

    private async Task NetSmokeHost(GameWorld world)
    {
        await Wait(8);
        CityMap city = world.City;
        BuildingInfo home = city.Buildings[city.Sources[SourceKind.Food]];
        ZoneInfo room = city.Zones[home.Rooms[0]];
        world.DebugTeleport(room.Id, room.Floor.GetCenter());
        await Wait(0.5);
        world.CampaignAction("base");
        foreach (ItemDef item in ItemCatalog.All)
        {
            world.DebugStash(item.Id, 300);
        }

        await Wait(0.5);
        world.DebugSpawnCamps();
        foreach (HostileActor hostile in world.Hostiles.Values.ToList())
        {
            world.DebugKillHostile(hostile);
        }

        world.DebugKillElites();

        foreach (int site in city.Sources.Values)
        {
            world.DebugClaimToward(city.OutpostPoint(site));
        }

        world.DebugRecruitParty(2);
        world.DebugKeepers(world.Campaign.Outposts.Count);
        world.DebugRecruitSpecialists();

        await Wait(1);
        for (int pass = 0; pass < 3; pass++)
        {
            foreach (BaseProject project in BaseProjects.All.Where(p => !world.Campaign.HasProject(p.Id)))
            {
                world.CampaignAction($"project:{project.Id}");
                await Wait(0.1);
            }
        }

        world.DebugAddRequests();
        world.DebugTeleport(home.Street, new Vector2(home.DoorX, CityMap.LaneY));
        await Wait(1);
        world.DebugSpawnKinds([ZombieKind.Walker, ZombieKind.Stalker, ZombieKind.Bloater], 300f, 80f, true);
        world.DebugSpawnHostileRow(500f, 60f);
        world.DebugSpawnElite(ZombieKind.Walker, SourceKind.Food, new Vector2(-250f, 0f));
        world.ForceEvent(WorldEventKind.SupplyDrop);
        await Wait(3);
        world.ForceEvent(WorldEventKind.Storm);
        if (world.Campaign.Outposts.Count > 2)
        {
            world.DebugRouteIncident(RouteIncident.Blocked, world.Campaign.Outposts.Order().ElementAt(2));
        }

        world.DebugGrantXp(SkillKind.Stealth, 50);
        await Wait(8);
        GD.Print($"NETHOST {NetState(world)} {NetLocalState(world)}");
        PlayerActor? other = world.Players.Values.FirstOrDefault(p => !p.IsLocal);
        if (other != null)
        {
            SkillSet seen = world.SkillsOf(other.PeerId);
            GD.Print($"NETHOST sees client skills melee={seen.Level(SkillKind.Melee)}/{seen.Xp(SkillKind.Melee)} zone={other.Zone} fingerprint={world.DebugFingerprint()}");
        }

        Shot("net_host");
        await Wait(14);
        GD.Print($"NETHOST2 {NetState(world)}");
        await Wait(8);
    }

    private async Task NetSmokeClient(GameWorld world)
    {
        await Wait(5);
        world.DebugGrantXp(SkillKind.Melee, 120);
        CityMap city = world.City;
        BuildingInfo shop = city.Buildings.First(b => !b.IsManor && b.FrontGate >= 0 && city.Zones[b.Rooms[0]].Containers.Count > 2 && b.Street == 2);
        ZoneInfo room = city.Zones[shop.Rooms[0]];
        world.DebugTeleport(room.Id, room.Floor.GetCenter());
        await Wait(1);
        foreach (ContainerInfo container in room.Containers.Take(3))
        {
            world.DebugTeleport(room.Id, SoakSearchSpot(room, container));
            await Wait(0.3);
            Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = true });
            await Wait(0.2);
            Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = false });
            await Wait(1.4);
        }

        GD.Print($"NETCLIENT searched a room of {shop.Name}: {NetLocalState(world)}");
        await Wait(8);
        world.DebugTeleport(shop.Street, new Vector2(shop.DoorX, CityMap.LaneY));
        await Wait(14);
        GD.Print($"NETCLIENT {NetState(world)} {NetLocalState(world)}");
        Shot("net_client");
    }
}
