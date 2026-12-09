namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private int baseWorkFailures;

    private void WorkCheck(bool ok, string text)
    {
        if (!ok)
        {
            baseWorkFailures++;
            GD.Print($"BASEWORK FAIL {text}");
        }
    }

    /// <summary>Builds the manor base with its stations, a crew and the four specialists, then shoots the mechanics that showed nothing before: missed meals and a leaver, a scuffle between rivals, the specialists at their posts, bench repair and a fitted mod, the stash lid and its gaps, the fuel cans, a dog eating, a party told to hold, every armor piece on the figure and the dead of the difficulty. `--part=crew|bench|stash|fuel|dog|party|armor|zombie|food` runs one; prints `BASEWORK FAIL` lines.</summary>
    private async Task BaseWorkTour(GameWorld world)
    {
        CityMap city = world.City;
        string part = arguments.GetValueOrDefault("part", "all");
        BuildingInfo manor = city.Buildings[city.Manor.BuildingId];
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = !arguments.ContainsKey("dim");
        world.Lighting.Cycle.Set(10f);
        world.DebugMuteStory();
        world.Manor.Deposit("beans", 40);
        world.Manor.Deposit("planks", 30);
        world.Manor.Deposit("scrap", 20);
        world.DebugCampaign(c => c.SetBase(manor.Id));
        string[] projects =
        [
            BaseProjects.Kitchen, BaseProjects.Garden, BaseProjects.Workbench, BaseProjects.Forge, BaseProjects.Infirmary, BaseProjects.DressingStation,
            BaseProjects.WatchPost, BaseProjects.Lookout, BaseProjects.FeastTable, BaseProjects.HearthRoom, BaseProjects.BunkRoom, BaseProjects.Laboratory,
            BaseProjects.Generator, BaseProjects.FuelStore, BaseProjects.VehicleBay, BaseProjects.Gatehouse,
        ];
        world.DebugCampaign(c =>
        {
            foreach (string id in projects)
            {
                c.AddProject(id);
            }
        });
        int joined = world.DebugRecruit(8);
        world.DebugForceRoles(SurvivorRole.Guard, SurvivorRole.Crafter, SurvivorRole.Medic, SurvivorRole.Farmer, SurvivorRole.Engineer, SurvivorRole.Farmer, SurvivorRole.Guard, SurvivorRole.Crafter);
        int specialists = world.DebugRecruitSpecialists();
        await Wait(1.5);
        List<int> rooms = [.. manor.Rooms.OrderBy(r => r)];
        GD.Print($"BASEWORK rooms {string.Join(",", rooms)} lab zones {string.Join(",", world.BaseSpots.Where(s => s.Prop == BaseProp.LabBench).Select(s => s.Zone))} yard {city.Manor.YardZone}");
        GD.Print($"BASEWORK setup: {joined} recruited, {specialists} specialists, {world.BaseSpots.Count} props, skipped {string.Join(",", world.BaseSkipped.Select(s => s.Prop))}");
        if (part is "all" or "crew")
        {
            await BaseWorkCrew(world, city, rooms);
        }

        if (part is "all" or "bench")
        {
            await BaseWorkBench(world, city, rooms);
        }

        if (part is "all" or "stash")
        {
            await BaseWorkStash(world, city);
        }

        if (part is "all" or "fuel")
        {
            await BaseWorkFuel(world, city);
        }

        if (part is "all" or "dog")
        {
            await BaseWorkDog(world, city, rooms);
        }

        if (part is "all" or "party")
        {
            await BaseWorkParty(world, city);
        }

        if (part is "all" or "armor")
        {
            BaseWorkArmor();
        }

        if (part is "all" or "zombie")
        {
            await BaseWorkZombies(world, city);
        }

        if (part is "all" or "food")
        {
            await BaseWorkFood(world, city, rooms);
        }

        GD.Print(baseWorkFailures == 0 ? "basework: ok" : $"basework: {baseWorkFailures} FAIL");
    }

    private static int Room(List<int> rooms, int index)
        => rooms[Math.Min(index, rooms.Count - 1)];

    private async Task BaseWorkCrew(GameWorld world, CityMap city, List<int> rooms)
    {
        // Missed meals: slumped survivors with an empty bowl at the noon table.
        int mess = Room(rooms, 0);
        List<SurvivorMember> regulars = [.. world.Survivors.Members.Where(m => m.Specialist == null)];
        for (int i = 0; i < regulars.Count; i += 2)
        {
            world.DebugMissed(regulars[i].Id, 1 + (i % 4 / 2));
        }

        world.Lighting.Cycle.Set(12.4f);
        world.DebugTeleport(mess, city.Zones[mess].Floor.GetCenter());
        await Wait(1.6);
        world.EndTalk(null);
        List<CrewActor> here = [.. world.DebugCrew.Where(c => c.Zone == mess)];
        GD.Print($"BASEWORK meals: {string.Join(" ", here.Select(c => $"{c.MemberId}:{c.Pose}/{c.Tool}/missed{c.Missed}"))}");
        WorkCheck(here.Any(c => c.Pose == CrewPose.Eat && c.Missed > 0 && c.Tool == CrewTool.EmptyBowl), "meals: no hungry survivor holds an empty bowl");
        WorkCheck(here.Any(c => c.Pose == CrewPose.Eat && c.Missed == 0 && c.Tool == CrewTool.Bowl), "meals: no fed survivor holds a full bowl");
        foreach (CrewActor crew in here.Where(c => c.Pose == CrewPose.Eat && c.Missed > 0).Take(1))
        {
            world.DebugTeleport(mess, crew.Position + new Vector2(-70f, 12f));
            await Wait(0.8);
            world.EndTalk(null);
            Shot("basework_meals");
            Crop(world, "basework_meals_zoom", crew.Position + new Vector2(0f, -22f), 55f, 45f, 5);
        }

        // A survivor who left walks out of the base.
        CrewActor? leaver = here.FirstOrDefault(c => c.Missed > 0);
        if (leaver != null)
        {
            world.DebugDismiss(leaver.MemberId);
            await Wait(1.3);
            WorkCheck(world.DebugDeparting >= 1, "leaver: nobody walks out");
            Shot("basework_leaver");
            await Wait(8.0);
            WorkCheck(world.DebugDeparting == 0, "leaver: the figure never left");
        }

        // A scuffle: two rivals close in, trade blows and part.
        List<SurvivorMember> pair = [.. world.Survivors.Members.Where(m => m.Specialist == null).Take(2)];
        if (pair.Count == 2)
        {
            world.Lighting.Cycle.Set(6.15f);
            world.DebugScuffle(pair[0].Id, pair[1].Id);
            world.DebugTeleport(mess, city.Zones[mess].Floor.GetCenter());
            await Wait(1.4);
            world.EndTalk(null);
            CrewActor? first = world.DebugCrew.FirstOrDefault(c => c.MemberId == pair[0].Id);
            CrewActor? second = world.DebugCrew.FirstOrDefault(c => c.MemberId == pair[1].Id);
            WorkCheck(first != null && second != null && first.Zone == second.Zone, "scuffle: the rivals are not in one room");
            if (first != null && second != null)
            {
                GD.Print($"BASEWORK scuffle: {first.Scuffle} gap {Math.Abs(first.Position.X - second.Position.X):0}");
                WorkCheck(first.Scuffle == ScufflePhase.Fight && second.Scuffle == ScufflePhase.Fight, $"scuffle: phase is {first.Scuffle}");
                WorkCheck(Math.Abs(first.Position.X - second.Position.X) <= ScuffleRules.FightGap + 3f, "scuffle: the rivals did not close in");
                world.DebugTeleport(first.Zone, ((first.Position + second.Position) / 2f) + new Vector2(-80f, 10f));
                await Wait(1.2);
                world.EndTalk(null);
                first = world.DebugCrew.FirstOrDefault(c => c.MemberId == pair[0].Id) ?? first;
                second = world.DebugCrew.FirstOrDefault(c => c.MemberId == pair[1].Id) ?? second;
                GD.Print($"BASEWORK scuffle again: {first.Scuffle} at {first.Position} and {second.Position}");
                Shot("basework_scuffle");
                Crop(world, "basework_scuffle_zoom", (first.Position + second.Position) / 2f + new Vector2(0f, -22f), 70f, 45f, 4);
                await Wait(0.45);
                Crop(world, "basework_scuffle_zoom2", (first.Position + second.Position) / 2f + new Vector2(0f, -22f), 70f, 45f, 4);
                world.Lighting.Cycle.Set(6.9f);
                await Wait(0.8);
                WorkCheck(first.Scuffle == ScufflePhase.None, "scuffle: it never ended");
            }
        }

        // The specialists at their posts.
        world.Lighting.Cycle.Set(10f);
        int lab = world.BaseSpots.Where(s => s.Prop == BaseProp.LabBench).Select(s => s.Zone).DefaultIfEmpty(rooms[0]).First();
        foreach ((Specialist who, int room, CrewPose pose) in new[] { (Specialist.Scientist, lab, CrewPose.Study), (Specialist.Engineer, Room(rooms, 1), CrewPose.Hammer), (Specialist.Scout, city.Manor.YardZone, CrewPose.Watch) })
        {
            world.DebugTeleport(room, who == Specialist.Scout ? world.BaseSpots.First(s => s.Prop is BaseProp.Lookout or BaseProp.WatchPost).Foot + new Vector2(0f, 46f) : city.Zones[room].Floor.GetCenter());
            await Wait(1.6);
            world.EndTalk(null);
            CrewActor? at = world.DebugCrew.FirstOrDefault(c => c.Specialist == who);
            GD.Print($"BASEWORK specialist {who}: {(at == null ? "absent" : $"{at.Pose}/{at.Tool} zone {at.Zone}")}");
            WorkCheck(at != null && at.Pose == pose, $"{who}: not at the post ({at?.Pose})");
            if (at != null)
            {
                world.DebugTeleport(at.Zone, at.Position + new Vector2(60f, 10f));
                await Wait(0.8);
                Shot($"basework_{who}");
                Crop(world, $"basework_{who}_zoom", at.Position + new Vector2(0f, -22f), 55f, 45f, 5);
            }
        }
    }

    private async Task BaseWorkBench(GameWorld world, CityMap city, List<int> rooms)
    {
        int bench = Room(rooms, 1);
        BaseSpot? workbench = world.BaseSpots.Where(s => s.Zone == bench && s.Prop == BaseProp.Workbench).Cast<BaseSpot?>().FirstOrDefault();
        world.Lighting.Cycle.Set(10f);
        world.DebugTeleport(bench, workbench is { } w ? w.Foot + new Vector2(-30f, 22f) : city.Zones[bench].Floor.GetCenter());
        await Wait(1.0);
        world.DebugBenchGear();
        world.DebugRepairHeld();
        await Wait(0.45);
        WorkCheck(world.Local.Working && world.Local.WorkTool == CrewTool.Hammer, "bench: the player does not work with a hammer");
        Shot("basework_repair");
        Crop(world, "basework_repair_zoom", world.Local.Position + new Vector2(8f, -22f), 55f, 45f, 5);
        await Wait(1.2);
        WorkCheck(!world.Local.Working, "bench: the work never ended");
        world.FitMod(ModRules.Reinforced);
        await Wait(0.45);
        WorkCheck(world.Local.Working && world.Local.WorkTool == CrewTool.Wrench, "bench: fitting a mod shows no wrench");
        Crop(world, "basework_mod_zoom", world.Local.Position + new Vector2(8f, -22f), 55f, 45f, 5);
        await Wait(1.2);
    }

    private async Task BaseWorkStash(GameWorld world, CityMap city)
    {
        BaseSpot stash = world.BaseSpots.First(s => s.Prop == BaseProp.Stash);
        world.Lighting.Cycle.Set(10f);
        foreach (string id in world.Manor.Stash.Keys.ToList())
        {
            world.Manor.Take(id, world.Manor.Stash[id]);
        }

        world.DebugStash("beans", 150);
        world.DebugTeleport(stash.Zone, stash.Foot + new Vector2(0f, 44f));
        await Wait(1.5);
        Crop(world, "basework_stash_full", stash.Foot + new Vector2(0f, -14f), 50f, 40f, 5);
        int full = world.BaseStageOf(stash);
        world.DebugStash("beans", 5);
        await Wait(0.3);
        Crop(world, "basework_stash_lid", stash.Foot + new Vector2(0f, -14f), 50f, 40f, 5);
        await Wait(0.2);
        Crop(world, "basework_stash_lid2", stash.Foot + new Vector2(0f, -14f), 50f, 40f, 5);
        await Wait(1.2);
        // A raid or a theft takes most of it: the shelves show gaps.
        world.Manor.Take("beans", 100);
        await Wait(0.6);
        int gaps = world.BaseStageOf(stash);
        GD.Print($"BASEWORK stash: full look {full}, after the loss {gaps}");
        WorkCheck(full == 3, $"stash: a full stack shows look {full}");
        WorkCheck(gaps >= 4 && gaps <= 6, $"stash: no gaps after a loss (look {gaps})");
        Crop(world, "basework_stash_gaps", stash.Foot + new Vector2(0f, -14f), 50f, 40f, 5);
    }

    private async Task BaseWorkFuel(GameWorld world, CityMap city)
    {
        BaseSpot? store = world.BaseSpots.Where(s => s.Prop == BaseProp.FuelStore).Cast<BaseSpot?>().FirstOrDefault();
        BaseSpot? car = world.BaseSpots.Where(s => s.Prop == BaseProp.Vehicle).Cast<BaseSpot?>().FirstOrDefault();
        WorkCheck(store != null, "fuel: the fuel store found no place");
        if (store is not { } rack)
        {
            return;
        }

        world.Lighting.Cycle.Set(10f);
        world.DebugTeleport(rack.Zone, rack.Foot + new Vector2(0f, 42f));
        await Wait(1.4);
        int none = world.BaseStageOf(rack);
        Crop(world, "basework_fuel_none", rack.Foot + new Vector2(0f, -14f), 60f, 40f, 5);
        world.DebugStash("fuel", 2);
        await Wait(0.8);
        int few = world.BaseStageOf(rack);
        Crop(world, "basework_fuel_few", rack.Foot + new Vector2(0f, -14f), 60f, 40f, 5);
        world.DebugStash("fuel", 6);
        await Wait(0.8);
        int many = world.BaseStageOf(rack);
        Crop(world, "basework_fuel_many", rack.Foot + new Vector2(0f, -14f), 60f, 40f, 5);
        GD.Print($"BASEWORK fuel: {none} {few} {many}");
        WorkCheck(none == 0 && few == 1 && many == 2, "fuel: the rack does not follow the fuel in the stash");
        if (car is { } parked)
        {
            if (parked.Zone != rack.Zone)
            {
                world.DebugTeleport(parked.Zone, parked.Foot + new Vector2(0f, 42f));
                await Wait(1.2);
            }

            WorkCheck(world.BaseStageOf(parked) >= 2, "fuel: the parked car shows no can");
            Crop(world, "basework_fuel_car", parked.Foot + new Vector2(0f, -14f), 70f, 45f, 4);
        }
    }

    private async Task BaseWorkDog(GameWorld world, CityMap city, List<int> rooms)
    {
        world.DebugDogAdoptAll();
        world.DebugDogTakeAlong();
        world.Lighting.Cycle.Set(10f);
        await Wait(1.0);
        GD.Print($"BASEWORK dogs: {world.DebugDogSummary()}");
        int id = world.Dogs.Members.Where(m => !m.AtBase).Select(m => m.Id).DefaultIfEmpty(-1).First();
        if (id < 0)
        {
            WorkCheck(false, "dog: no dog on the roster");
            return;
        }

        world.Manor.Deposit(DogRules.Food[0], 10);
        world.DebugStarveDogs();
        await Wait(1.2);
        Vector2? at = world.DebugDogPosition(id);
        int zone = world.Dogs.Find(id) != null ? world.DebugDogZone(id) : 0;
        WorkCheck(world.DebugDogEating(id), "dog: the dog does not sit down to eat");
        if (at is { } where)
        {
            world.DebugTeleport(zone, where + new Vector2(-50f, 8f));
            await Wait(0.7);
            Shot("basework_dog");
            Crop(world, "basework_dog_zoom", where + new Vector2(0f, -12f), 50f, 35f, 5);
        }

        await Wait(8.0);
        WorkCheck(!world.DebugDogEating(id), "dog: the dog never finished");
    }

    private async Task BaseWorkParty(GameWorld world, CityMap city)
    {
        if (world.DebugRecruitParty(2) == 0)
        {
            world.DebugPartyFromCrew(2);
        }

        world.DebugTeleport(city.Manor.StreetZone, new Vector2(city.Manor.StreetGateX, CityMap.LaneY));
        await Wait(0.5);
        world.DebugTeleportParty(city.Manor.StreetZone, new Vector2(city.Manor.StreetGateX, CityMap.LaneY));
        await Wait(1.0);
        world.DebugPartyHold(false);
        await Wait(0.6);
        Crop(world, "basework_party_follow", world.Local.Position + new Vector2(-50f, -22f), 90f, 45f, 4);
        world.DebugPartyHold(true);
        await Wait(0.8);
        WorkCheck(world.DebugParty.Any(p => p.Braced), "party: nobody stands braced when told to hold");
        Crop(world, "basework_party_hold", world.Local.Position + new Vector2(-50f, -22f), 90f, 45f, 4);
        world.DebugPartyHold(false);
        await Wait(0.8);
        WorkCheck(world.DebugParty.All(p => !p.Braced), "party: the stance stays after follow");
    }

    // Every armor piece on a figure, helmets then body pieces, on two contact sheets.
    private void BaseWorkArmor()
    {
        SurvivorLook basic = SurvivorLook.Gallery[3] with { Helmet = 0, Vest = 0, Accessory = 0, Headwear = 0, Pack = 0 };
        foreach ((string label, ArmorSlot slot) in new[] { ("helmets", ArmorSlot.Head), ("bodies", ArmorSlot.Body) })
        {
            List<ArmorDef> pieces = [.. ArmorRules.All.Where(a => a.Slot == slot)];
            int columns = 8;
            int rows = (pieces.Count + columns - 1) / columns;
            Image sheet = Image.CreateEmpty(columns * 96, rows * 108, false, Image.Format.Rgba8);
            sheet.Fill(new Color(0.22f, 0.24f, 0.26f));
            for (int i = 0; i < pieces.Count; i++)
            {
                SurvivorLook look = slot == ArmorSlot.Head ? basic with { Helmet = pieces[i].Look } : basic with { Vest = pieces[i].Look };
                Image figure = ArtLibrary.Survivor(look, WeaponStyle.None).Idle[0].GetImage();
                figure.Convert(Image.Format.Rgba8);
                Image big = (Image)figure.Duplicate();
                big.Resize(big.GetWidth() * 2, big.GetHeight() * 2, Image.Interpolation.Nearest);
                int x = (i % columns * 96) + Math.Max(0, (96 - big.GetWidth()) / 2);
                int y = (i / columns * 108) + Math.Max(0, 104 - big.GetHeight());
                sheet.BlitRect(big, new Rect2I(0, 0, Math.Min(big.GetWidth(), 96), Math.Min(big.GetHeight(), 104)), new Vector2I(x, y));
                GD.Print($"BASEWORK armor {label} {i}: {pieces[i].Id} look {pieces[i].Look}");
            }

            sheet.SavePng($"{output}/basework_armor_{label}.png");
            GD.Print($"shot basework_armor_{label}");
        }

        HashSet<string> seen = [];
        foreach (ArmorDef piece in ArmorRules.All)
        {
            SurvivorLook look = piece.Slot == ArmorSlot.Head ? basic with { Helmet = piece.Look } : basic with { Vest = piece.Look };
            WorkCheck(seen.Add(Convert.ToHexString(ArtLibrary.Survivor(look, WeaponStyle.None).Idle[0].GetImage().GetData()) + piece.Slot), $"armor: {piece.Id} looks like another piece");
        }
    }

    private async Task BaseWorkZombies(GameWorld world, CityMap city)
    {
        world.Lighting.Cycle.Set(12f);
        world.DebugTeleport(city.Manor.StreetZone, new Vector2(city.Manor.StreetGateX, CityMap.LaneY));
        await Wait(0.8);
        world.DebugSpawnRow(world.Local.Position.X + 60f, 40f, false);
        await Wait(1.2);
        GD.Print($"BASEWORK difficulty {world.Difficulty.Name}: tint {world.Difficulty.ZombieTint}");
        Shot($"basework_zombies_{world.Difficulty.Name}");
    }

    // Eating a cooked dish and a raw ingredient: a steaming bowl against a pale one.
    private async Task BaseWorkFood(GameWorld world, CityMap city, List<int> rooms)
    {
        world.Lighting.Cycle.Set(10f);
        world.DebugTeleport(Room(rooms, 0), city.Zones[Room(rooms, 0)].Floor.GetCenter());
        await Wait(1.0);
        world.Local.Health = 40f;
        world.DebugGive("friedeggs", 1);
        world.DebugGive("eggs", 1);
        await Wait(0.2);
        world.DebugUseItem("friedeggs");
        await Wait(0.5);
        WorkCheck(world.Local.WorkTool == CrewTool.Plate, $"food: a cooked dish shows {world.Local.WorkTool}");
        Crop(world, "basework_food_cooked", world.Local.Position + new Vector2(8f, -22f), 45f, 40f, 5);
        await Wait(1.5);
        world.DebugUseItem("eggs");
        await Wait(0.5);
        WorkCheck(world.Local.WorkTool == CrewTool.RawPlate, $"food: a raw ingredient shows {world.Local.WorkTool}");
        Crop(world, "basework_food_raw", world.Local.Position + new Vector2(8f, -22f), 45f, 40f, 5);
        await Wait(1.5);
    }
}
