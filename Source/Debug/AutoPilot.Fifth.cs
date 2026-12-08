namespace Markwardt.ZombieSurvival;

public sealed partial class AutoPilot
{
    private int fifthChecks;

    private int fifthFailed;

    private void Check(string name, bool ok)
    {
        fifthChecks++;
        fifthFailed += ok ? 0 : 1;
        GD.Print($"fifth: {(ok ? "ok" : "FAIL")} {name}");
    }

    /// <summary>Plays the fifth round content through in one run with assertions: the prowler and the sludge, the dog commands, the new contract kinds with their markers, the street finds, the events, the two new skills, the forge and loom recipes and the recovery of arrows. Failures print as `fifth: FAIL`.</summary>
    private async Task Fifth(GameWorld world)
    {
        fifthChecks = 0;
        fifthFailed = 0;
        CityMap city = world.City;
        world.Lighting.Cycle.Set(12f);
        await FifthZombies(world);
        await FifthDogs(world);
        await FifthContracts(world);
        await FifthFinds(world);
        await FifthMaking(world);
        GD.Print($"fifth: {fifthChecks} checks, {fifthFailed} failed, {world.DebugSummary()} street={city.StartZone}");
    }

    private async Task FifthZombies(GameWorld world)
    {
        int street = world.City.StartZone;
        world.DebugClearZone(street);
        world.DebugTeleport(street, new Vector2(1500f, CityMap.LaneY));
        await Wait(0.8);
        world.DebugSpawn(1, ZombieKind.Prowler, 220f, false);
        world.DebugSpawn(1, ZombieKind.Sludge, 300f, false);
        await Wait(0.8);
        Check("a prowler stands in the street", world.DebugCountKind(ZombieKind.Prowler) == 1);
        Check("a sludge stands in the street", world.DebugCountKind(ZombieKind.Sludge) == 1);
        Check("the sludge is tougher and slower than the prowler", ZombieStats.For(ZombieKind.Sludge).Health > ZombieStats.For(ZombieKind.Prowler).Health && ZombieStats.For(ZombieKind.Sludge).Speed < ZombieStats.For(ZombieKind.Prowler).Speed);
        Shot("fifth_zombies");
        world.DebugClearZone(street);
    }

    private async Task FifthDogs(GameWorld world)
    {
        DogSpot spot = world.DogSpots[0];
        world.DebugClearZone(spot.Zone);
        world.DebugTeleport(spot.Zone, spot.Position + new Vector2(-60f, 0f));
        await Wait(0.8);
        Check("a stray is befriended", world.DebugAdopt(spot.Id));
        await Wait(1.2);
        Vector2 here = world.DebugDogPosition(spot.Id) ?? Vector2.Zero;
        world.DebugTeleport(spot.Zone, here + new Vector2(-30f, 0f));
        await Wait(0.8);
        Check("the dog offers its first command", world.PromptText?.Contains("stay") == true);
        Shot("fifth_dog_prompt");
        await Tap(GameInput.Interact);
        await Wait(0.8);
        Check("E tells the dog to stay", world.DebugDogCommand(spot.Id) == DogCommand.Stay);
        Vector2 stayAt = world.DebugDogPosition(spot.Id) ?? Vector2.Zero;
        world.DebugTeleport(spot.Zone, stayAt + new Vector2(-300f, 0f));
        await Wait(2.5);
        Check("a dog told to stay stays", (world.DebugDogPosition(spot.Id) ?? Vector2.Zero).DistanceTo(stayAt) < 40f);
        Shot("fifth_dog_stay");

        world.DebugTeleport(spot.Zone, stayAt + new Vector2(-30f, 0f));
        await Wait(0.8);
        await Tap(GameInput.Interact);
        await Wait(0.6);
        Check("E again tells it to guard", world.DebugDogCommand(spot.Id) == DogCommand.Guard);
        world.DebugSpawnAt(spot.Zone, stayAt + new Vector2(90f, 0f), 1, false);
        float before = world.DebugZombieHealth();
        await Wait(4.0);
        Check("a guarding dog fights what comes near its spot", world.DebugZombieHealth() < before);
        world.DebugClearZone(spot.Zone);

        ZoneInfo zone = world.City.Zones[spot.Zone];
        ContainerInfo? box = zone.Containers.FirstOrDefault();
        world.DebugTellDog(spot.Id, DogCommand.Follow);
        if (box != null)
        {
            world.DebugMoveDog(spot.Id, box.UsePoint + new Vector2(-140f, 4f));
            world.DebugTeleport(spot.Zone, box.UsePoint + new Vector2(-190f, 0f));
            await Wait(0.15);
            world.DebugTellDog(spot.Id, DogCommand.Fetch);
            await Wait(4.5);
            string state = world.DebugDogState(spot.Id);
            GD.Print($"fifth: fetch {state}");
            Check("a fetching dog runs to the container or comes back", (world.DebugDogPosition(spot.Id) ?? Vector2.Zero).DistanceTo(box.UsePoint) < 60f || world.DebugDogCommand(spot.Id) == DogCommand.Follow);
            Shot("fifth_dog_fetch");
        }

        world.DebugTellDog(spot.Id, DogCommand.Follow);
        world.DebugMoveDog(spot.Id, world.Local.Position + new Vector2(-40f, 0f));
        await Wait(0.2);
        world.DebugTellDog(spot.Id, DogCommand.Stay);
        world.DebugTeleport(spot.Zone, world.Local.Position + new Vector2(world.Local.Position.X > 600f ? -260f : 260f, 0f));
        await Wait(0.5);
        world.DebugTeleport(spot.Zone, (world.DebugDogPosition(spot.Id) ?? Vector2.Zero) + new Vector2(-30f, 0f));
        await Wait(0.3);
        world.DebugTellDog(spot.Id, DogCommand.Follow);
        world.DebugTeleport(spot.Zone, world.Local.Position + new Vector2(world.Local.Position.X > 600f ? -260f : 260f, 0f));
        await Wait(4.0);
        GD.Print($"fifth: heel {world.DebugDogState(spot.Id)} me=({world.Local.Position.X:0},{world.Local.Position.Y:0}) zone={world.Local.Zone}");
        Check("a dog called to heel follows again", (world.DebugDogPosition(spot.Id) ?? new Vector2(9999f, 0f)).DistanceTo(world.Local.Position) < 160f);
        world.DebugTeleport(spot.Zone, (world.DebugDogPosition(spot.Id) ?? Vector2.Zero) + new Vector2(-30f, 0f));
        await Wait(0.2);
        world.DebugTellDog(spot.Id, DogCommand.Guard);
        DogRoster copy = new();
        copy.Load(JsonSerializer.Deserialize<DogData>(JsonSerializer.Serialize(world.Dogs.ToData()))!);
        Check("the command is saved with the dogs", copy.Find(spot.Id)?.Command == DogCommand.Guard);
        world.DebugTellDog(spot.Id, DogCommand.Follow);
    }

    private async Task FifthContracts(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo home = city.Buildings[city.Sources[SourceKind.Food]];
        ZoneInfo room = city.Zones[home.Rooms[0]];
        world.DebugTeleport(room.Id, room.Floor.GetCenter());
        await Wait(0.4);
        world.DebugBaseWithBoard();
        world.DebugReputation(140);
        await Wait(0.6);
        (int Zone, float X)? board = world.DebugBoardSpot();
        Check("the base has a contract board", board != null);
        if (board == null)
        {
            return;
        }

        int newJobs = world.LivingCount("newjobs");
        foreach (ContractKind kind in new[] { ContractKind.Scout, ContractKind.Nest, ContractKind.Strip, ContractKind.Medevac, ContractKind.Chaperone })
        {
            Contract? job = world.DebugOffer(kind);
            Check($"{kind} job is offered", job != null);
            if (job == null)
            {
                continue;
            }

            world.ContractAction("accept", job.Id);
            await Wait(0.5);
            Check($"{kind} job is taken", world.Contracts.FindActive(job.Id) != null);
            if (job.Spots.Count > 0)
            {
                ContractSpot site = job.Spots[0];
                world.DebugClearZone(site.Zone);
                world.DebugTeleport(site.Zone, site.Point + new Vector2(-70f, 0f));
                await Wait(1.2);
                Check($"{kind} marker stands in the street", world.DebugContractMarkers > 0);
                Shot($"fifth_job_{kind.ToString().ToLowerInvariant()}");
            }

            world.DebugFinishContract(job.Id);
            world.DebugTeleport(board.Value.Zone, new Vector2(board.Value.X, room.Floor.Position.Y + 24f));
            await Wait(0.6);
            world.ContractAction("turnin", job.Id);
            await Wait(0.6);
            Check($"{kind} job is handed in", world.Contracts.FindActive(job.Id) == null);
        }

        Check("the new jobs are counted", world.LivingCount("newjobs") - newJobs >= 3);
    }

    private async Task FifthFinds(GameWorld world)
    {
        world.Lighting.Cycle.Set(12f);
        world.DebugClearBag();
        foreach (EncounterKind kind in new[] { EncounterKind.ForgeCart, EncounterKind.SeamstressTrunk, EncounterKind.KidsFort, EncounterKind.DeadDrop, EncounterKind.FishermansBucket, EncounterKind.HerbalistCart })
        {
            EncounterPlan? plan = world.StreetEncounters.Plans.FirstOrDefault(p => p.Kind == kind);
            if (plan == null)
            {
                GD.Print($"fifth: no {kind} in this city");
                continue;
            }

            world.DebugClearZone(plan.Zone);
            await Visit(world, [plan], kind, kind == EncounterKind.DeadDrop ? [("lockpick", 1)] : [], kind.ToString().ToLowerInvariant(), 3.5);
            Check($"{kind} find is opened", world.StreetEncounters.State(plan).Done);
        }

        int street = world.City.StartZone;
        world.DebugClearZone(street);
        world.DebugTeleport(street, new Vector2(1500f, CityMap.LaneY));
        await Wait(0.6);
        foreach (WorldEventKind kind in new[] { WorldEventKind.SmokePall, WorldEventKind.Windstorm, WorldEventKind.BellsToll, WorldEventKind.WallCollapse, WorldEventKind.GeneratorHum, WorldEventKind.CarrionCrows })
        {
            world.DebugEndBeacon();
            bool began = world.ForceEvent(kind);
            Check($"{kind} event begins", began);
            await Wait(1.5);
            if (kind is WorldEventKind.SmokePall or WorldEventKind.WallCollapse)
            {
                Shot($"fifth_{kind}");
            }
        }

        world.DebugClearZone(street);
    }

    private async Task FifthMaking(GameWorld world)
    {
        world.DebugGrantXp(SkillKind.Marksmanship, 6000);
        world.DebugGrantXp(SkillKind.Mechanics, 6000);
        await Wait(0.3);
        Check("marksmanship reaches the top of its perks", world.Skills.Level(SkillKind.Marksmanship) >= 10);
        Check("mechanics reaches the top of its perks", world.Skills.Level(SkillKind.Mechanics) >= 10);
        Check("a high marksman gets more arrows back", SkillRules.RecoveryBonus(10) > SkillRules.RecoveryBonus(0) && RangedRules.Recovered("arrow", SkillRules.RecoveryBonus(10), 0.01f));

        CityMap city = world.City;
        int street = city.StartZone;
        world.DebugClearBag();
        world.DebugClearZone(street);
        world.DebugTeleport(street, new Vector2(1500f, CityMap.LaneY));
        await Wait(0.8);
        world.DebugGive("bow", 1);
        world.DebugGive("arrow", 20);
        world.UseSlot(SlotOf(world, "bow"));
        int arrows = world.Local.Bag.CountOf("arrow");
        int recovered = world.LivingCount("recovered");
        int shots = 0;
        for (int i = 0; i < 6; i++)
        {
            world.SpawnZombie(ZombieKind.Walker, street, new Vector2(1600f, CityMap.LaneY));
            Input.ParseInputEvent(new InputEventAction { Action = GameInput.Reload, Pressed = true });
            await Wait(0.15);
            Input.ParseInputEvent(new InputEventAction { Action = GameInput.Reload, Pressed = false });
            await Wait(RangedRules.Of("bow")!.Reload + 0.4f);
            await PressAttack(0.05);
            await Wait(0.5);
            shots++;
            world.DebugClearZone(street);
        }

        int back = world.LivingCount("recovered") - recovered;
        GD.Print($"fifth: arrows {arrows} -> {world.Local.Bag.CountOf("arrow")} after {shots} shots, {back} recovered");
        Check("arrows are used up no faster than they are fired", arrows > 0 && world.Local.Bag.CountOf("arrow") >= arrows - shots);
        Shot("fifth_bow");

        world.DebugClearBag();
        BuildingInfo home = city.Buildings[city.Sources[SourceKind.Food]];
        ZoneInfo room = city.Zones[home.Rooms[0]];
        world.DebugTeleport(room.Id, room.Floor.GetCenter());
        await Wait(0.5);
        world.DebugCampaign(c =>
        {
            foreach (string project in new[] { BaseProjects.Workbench, BaseProjects.Forge, BaseProjects.Loom })
            {
                c.AddProject(project);
            }
        });
        int made = 0;
        foreach (Recipe recipe in ItemCatalogFifth.Made.Where(r => r.Station is "forge" or "loom"))
        {
            foreach (KeyValuePair<string, int> input in recipe.Inputs)
            {
                world.DebugGive(input.Key, input.Value);
            }

            string? blocker = world.CraftBlocker(recipe);
            Check($"{recipe.Output} can be made at the {recipe.Station} ({blocker})", blocker == null);
            if (blocker == null)
            {
                int crafted = world.Campaign.Crafted;
                world.Craft(recipe.Output);
                made += world.Campaign.Crafted - crafted;
            }
        }

        Check("every forge and loom recipe was made", made == ItemCatalogFifth.Made.Count(r => r.Station is "forge" or "loom"));
        Shot("fifth_base");
    }
}
