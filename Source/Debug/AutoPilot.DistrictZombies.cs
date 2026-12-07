namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static readonly ZombieKind[] districtKinds = [ZombieKind.Stalker, ZombieKind.Soldier, ZombieKind.Drowned, ZombieKind.HiveMother, ZombieKind.Swimmer, ZombieKind.Grinder, ZombieKind.Revenant, ZombieKind.Warden];

    /// <summary>Shows a row of every district zombie in a street, the elite look, and prints what the district behaviours did: ambush lairs, the stalker's flashlight, the hive cap, regeneration, poison, the shock wave and the elite guarding a source.</summary>
    private async Task DistrictZombies(GameWorld world)
    {
        CityMap city = world.City;
        world.Hud.Visible = arguments.ContainsKey("hud");
        world.DebugTeleport(3, new Vector2(1200, CityMap.LaneY));
        await Wait(0.5);
        List<ZombieActor> row = world.DebugSpawnKinds(districtKinds, 36f, 38f, false);
        await Wait(0.4);
        Shot("districtzombies_row");
        GD.Print($"kinds={string.Join(",", row.Select(z => $"{z.Kind}:{z.MaxHealth:0}hp:{z.Speed:0}"))}");
        foreach (ZombieActor zombie in row)
        {
            world.DebugHit(zombie, 3000f);
        }

        await Wait(1.2);
        Shot("districtzombies_dead");
        world.DebugTeleport(3, new Vector2(2600, CityMap.LaneY));
        await Wait(0.4);
        List<ZombieActor> elites = [];
        for (int i = 0; i < districtKinds.Length; i++)
        {
            elites.Add(world.DebugSpawnElite(districtKinds[i], SourceKind.BeaconPower, new Vector2(36f + (i * 38f), ((i % 2) * 10) - 5)));
        }

        await Wait(0.5);
        Shot("districtzombies_elites");
        GD.Print($"elites={string.Join(",", elites.Select(z => $"{z.Kind}:{z.MaxHealth:0}hp:elite={z.Elite}"))}");
        foreach (ZombieActor zombie in elites)
        {
            world.DebugHit(zombie, 100000f);
        }

        ZoneInfo subway = city.Zones.First(z => z.Kind == ZoneKind.Tunnel && z.Access == AccessType.Subway);
        world.DebugTeleport(subway.Id, new Vector2(300, CityMap.LaneY));
        await Wait(1.5);
        int stalkers = world.Zombies.Values.Count(z => z.Zone == subway.Id && z.Kind == ZombieKind.Stalker && z.State == ZombieState.Dormant);
        GD.Print($"subway {subway.Id} width={subway.Width}: dormant stalkers={stalkers}");
        ZombieActor? near = world.Zombies.Values.Where(z => z.Zone == subway.Id && z.State == ZombieState.Dormant).OrderBy(z => z.Position.DistanceTo(new Vector2(300, CityMap.LaneY))).FirstOrDefault();
        if (near != null)
        {
            float dist = near.Position.X - 300f;
            world.DebugTeleport(subway.Id, new Vector2(near.Position.X - 130f, near.Position.Y));
            world.DebugFlashlight(false);
            await Wait(1.0);
            GD.Print($"stalker at 130px without flashlight: state={near.State}");
            world.DebugFlashlight(true);
            await Wait(1.0);
            GD.Print($"stalker at 130px with flashlight: state={near.State} dist0={dist:0}");
            Shot("districtzombies_stalker");
            await Wait(1.0);
            Shot("districtzombies_stalker_hunt");
            world.DebugFlashlight(false);
        }

        ZoneInfo large = city.Zones.First(z => z.Kind == ZoneKind.Tunnel && z.Access == AccessType.LargeSewer);
        GD.Print($"large sewer {large.Id}: swimmers dormant={world.DebugLairs(large.Id)}");
        ZoneInfo medical = city.Zones.First(z => z.Kind == ZoneKind.Street && z.District == District.Medical);
        GD.Print($"medical street {medical.Id}: crawlers dormant={world.DebugLairs(medical.Id)} heaps={city.Rubble.Count(r => r.Zone == medical.Id)}");

        ZoneInfo sewer = city.Zones.First(z => z.Kind == ZoneKind.Tunnel && z.Access == AccessType.Sewer);
        world.DebugTeleport(sewer.Id, new Vector2(500, CityMap.LaneY));
        await Wait(0.4);
        ZombieActor drowned = world.DebugSpawnKinds([ZombieKind.Drowned], 200f, 0f, true)[0];
        ZombieActor walker = world.DebugSpawnKinds([ZombieKind.Walker], 200f, 0f, false)[0];
        GD.Print($"in the sewer drowned speed={drowned.Speed:0.0} base={ZombieStats.For(ZombieKind.Drowned).Speed:0} walker={walker.Speed:0.0}");
        float hp = world.DebugHealth();
        world.DebugTeleport(sewer.Id, drowned.Position + new Vector2(-30f, 0f));
        await Wait(4.5);
        GD.Print($"poison: hp before={hp:0} after={world.DebugHealth():0} state={drowned.State}");
        world.DebugHit(drowned, 3000f);
        world.DebugHit(walker, 3000f);

        world.DebugTeleport(3, new Vector2(3200, CityMap.LaneY));
        await Wait(0.4);
        world.DebugHeal();
        ZombieActor mother = world.DebugSpawnKinds([ZombieKind.HiveMother], 120f, 0f, false)[0];
        await Wait(1.0);
        Shot("districtzombies_hive_start");
        for (int i = 0; i < 30; i++)
        {
            world.DebugHeal();
            await Wait(1.0);
        }

        Shot("districtzombies_hive");
        GD.Print($"hive brood after 30s={world.DebugBrood(mother)} cap={ZombieRules.HiveCap}");
        world.DebugHit(mother, 100000f);

        world.DebugHeal();
        ZombieActor revenant = world.DebugSpawnKinds([ZombieKind.Revenant], 80f, 0f, false)[0];
        await Wait(0.3);
        world.DebugHit(revenant, 20f);
        float hurt = revenant.Health;
        await Wait(6.0);
        GD.Print($"revenant regen: after hit={hurt:0.0} 6s later={revenant.Health:0.0} max={revenant.MaxHealth:0.0} crippled={revenant.Crippled}");
        world.DebugHit(revenant, 40f);
        float crippledHealth = revenant.Health;
        await Wait(6.0);
        GD.Print($"revenant after a heavy hit: {crippledHealth:0.0} -> {revenant.Health:0.0} crippled={revenant.Crippled}");
        world.DebugHit(revenant, 100000f);

        world.DebugHeal();
        ZombieActor grinder = world.DebugSpawnKinds([ZombieKind.Grinder], 30f, 0f, false)[0];
        await Wait(0.3);
        float before = world.DebugHealth();
        world.DebugHit(grinder, 100000f);
        await Wait(0.8);
        Shot("districtzombies_shockwave");
        GD.Print($"grinder shock wave: hp {before:0} -> {world.DebugHealth():0}");

        SourceKind source = SourceKind.Food;
        ZombieActor? elite = world.DebugEnterEliteBuilding(source);
        await Wait(1.0);
        Shot("districtzombies_elite_room");
        GD.Print($"elite of {source}: found={elite != null} kind={elite?.Kind} hp={elite?.MaxHealth:0} guarded={world.Elites.Guarded(source)} connected={world.Campaign.IsConnected(source)}");
        if (elite != null)
        {
            world.DebugHit(elite, 100000f);
            await Wait(0.5);
            GD.Print($"after kill: guarded={world.Elites.Guarded(source)} killed={string.Join(",", world.Elites.Killed)}");
        }

        GD.Print($"elite plan: {string.Join(", ", world.Elites.Plan.Select(e => $"{e.Source}={e.Kind}"))}");
    }
}
