namespace Markwardt.ZombieSurvival;

public sealed partial class AutoPilot
{
    private int tourChecks;

    private int tourFailed;

    private void TourCheck(string name, bool ok)
    {
        tourChecks++;
        tourFailed += ok ? 0 : 1;
        if (!ok)
        {
            GD.Print($"TOUR FAIL {name}");
        }
    }

    private static void CollectLoops(Node node, List<LoopNode> found)
    {
        if (node is LoopNode loop)
        {
            found.Add(loop);
        }

        foreach (Node child in node.GetChildren())
        {
            CollectLoops(child, found);
        }
    }

    /// <summary>Visits one loop of every ambient kind, samples its frames over time and checks that it animates, changes no faster than its pace, is visible near the camera and hidden when the camera is far, and shoots two frames of it.</summary>
    private async Task TourLoops(GameWorld world)
    {
        world.Lighting.Cycle.Set(12f);
        foreach (AmbientLoopKind kind in Enum.GetValues<AmbientLoopKind>())
        {
            (ZoneInfo Zone, AmbientLoop Loop)? pick = null;
            foreach (ZoneInfo zone in world.City.Zones.Where(z => z.Kind is ZoneKind.Street or ZoneKind.Tunnel))
            {
                AmbientLoop? loop = AmbientLoops.Plan(world.City, zone).FirstOrDefault(l => l.Kind == kind && l.Position.X > 200f);
                if (loop != null)
                {
                    pick = (zone, loop);
                    break;
                }
            }

            if (pick == null)
            {
                GD.Print($"TOUR FAIL no {kind} loop is planned in any street or tunnel");
                tourFailed++;
                continue;
            }

            (ZoneInfo zoneOf, AmbientLoop planned) = pick.Value;
            // Moths are only about while their lamp burns.
            world.Lighting.Cycle.Set(kind == AmbientLoopKind.StreetMoths ? 23f : 12f);
            world.DebugClearZone(zoneOf.Id);
            float y = zoneOf.Kind == ZoneKind.Tunnel ? zoneOf.Floor.GetCenter().Y + 10f : CityMap.LaneY;
            world.DebugTeleport(zoneOf.Id, new Vector2(planned.Position.X + 20f, y));
            await Wait(1.2);
            List<LoopNode> nodes = [];
            CollectLoops(world, nodes);
            // A piece that hangs may be moved clear of a name board, so it is matched by what it is rather than where.
            LoopNode? node = nodes.FirstOrDefault(n => n.Loop.Kind == kind && n.Loop.Seed == planned.Seed && Math.Abs(n.Loop.Position.X - planned.Position.X) < 200f);
            TourCheck($"{kind}: node built", node != null);
            if (node == null)
            {
                continue;
            }

            TourCheck($"{kind}: visible near the camera", node.Visible);
            HashSet<Texture2D> seen = [];
            int changes = 0;
            Texture2D? last = null;
            ulong started = Time.GetTicksMsec();
            for (int i = 0; i < 36; i++)
            {
                if (node.Texture != last)
                {
                    changes++;
                    last = node.Texture;
                }

                if (node.Texture != null)
                {
                    seen.Add(node.Texture);
                }

                if (i == 4)
                {
                    Shot($"loop_{kind}_a");
                }

                await Wait(0.05);
            }

            Shot($"loop_{kind}_b");
            double seconds = (Time.GetTicksMsec() - started) / 1000.0;
            TourCheck($"{kind}: animates ({seen.Count} frames seen)", seen.Count >= 2);
            TourCheck($"{kind}: frame changes stay under 8 per second ({changes} in {seconds:0.0} s)", changes / seconds <= 8.0);
            TourCheck($"{kind}: sorts with the street, not over the interface", node.GetParent() is Node2D parent && parent.ZIndex < 3000);
            world.DebugTeleport(zoneOf.Id, new Vector2(Math.Clamp(planned.Position.X + 1400f, 100f, zoneOf.Width - 100f), y));
            await Wait(0.5);
            TourCheck($"{kind}: hidden or freed when the camera is far", !GodotObject.IsInstanceValid(node) || !node.Visible || Math.Abs(node.Position.X - world.DebugCameraCenter.X) < 400f);
        }

        GD.Print($"TOUR loops: {tourChecks} checks, {tourFailed} failed");
    }

    /// <summary>Shoots the far smoke columns of the smokiest districts against a low sun and moon at several camera positions, to see how the horizon smoke crosses the sun disc.</summary>
    private async Task TourSkySmoke(GameWorld world)
    {
        foreach (District district in new[] { District.Industrial, District.Downtown })
        {
            ZoneInfo? street = world.City.Zones.FirstOrDefault(z => z.Kind == ZoneKind.Street && z.District == district && z.Id != 0 && z.StreetIndex >= 0);
            if (street == null)
            {
                continue;
            }

            world.DebugClearZone(street.Id);
            foreach (float hour in new[] { 7.2f, 17.5f, 19f })
            {
                world.Lighting.Cycle.Set(hour);
                for (int i = 0; i < 4; i++)
                {
                    await TourShot(world, street.Id, new Vector2(street.Width * (0.15f + (i * 0.22f)), CityMap.LaneY + 6f), $"sky_{district}_{hour:0.0}_{i}", 0.5);
                }
            }
        }
    }

    /// <summary>Night at 23:00 with the local player, zombies of several kinds, a survivor, a dog and remote players spread along a street without a flashlight, to check that every figure stays readable.</summary>
    private async Task TourNightFigures(GameWorld world)
    {
        world.Lighting.DebugBrightInteriors = false;
        ZoneInfo street = world.City.Zones[world.City.StartZone];
        world.DebugClearZone(street.Id);
        world.Lighting.Cycle.Set(23f);
        Vector2 spot = new(street.Width / 2f, CityMap.LaneY + 6f);
        world.DebugTeleport(street.Id, spot);
        SurvivorLook[] looks = [SurvivorLook.Gallery[3], SurvivorLook.Gallery[12]];
        for (int i = 0; i < looks.Length; i++)
        {
            world.DebugAddRemotePlayer(110 + i, $"Pal{i}", looks[i], street.Id, spot + new Vector2(-80f - (i * 40f), 4f - (i * 6f)), WeaponStyle.None);
        }

        world.DebugSpawnKinds([ZombieKind.Walker, ZombieKind.Bloater, ZombieKind.Burned, ZombieKind.Brute, ZombieKind.Riot], 60f, 38f, false);
        await Wait(1.0);
        Shot("nightfigures_street");
        world.Lighting.Cycle.Set(4.5f);
        await Wait(0.8);
        Shot("nightfigures_predawn");
    }
}

public sealed partial class AutoPilot
{
    private readonly List<Image> sheet = [];

    private int sheetCount;

    // Adds the current view to a contact sheet of six shots, saved when full or flushed, so a long audit needs few images to look at.
    private void SheetAdd(string label)
    {
        Image image = GetViewport().GetTexture().GetImage();
        image.Resize(480, 270, Image.Interpolation.Bilinear);
        sheet.Add(image);
        GD.Print($"sheet {sheetCount}: {label}");
        if (sheet.Count == 6)
        {
            SheetFlush();
        }
    }

    private void SheetFlush()
    {
        if (sheet.Count == 0)
        {
            return;
        }

        Image page = Image.CreateEmpty(480 * 3, 270 * 2, false, Image.Format.Rgba8);
        for (int i = 0; i < sheet.Count; i++)
        {
            page.BlitRect(sheet[i], new Rect2I(0, 0, 480, 270), new Vector2I(480 * (i % 3), 270 * (i / 3)));
        }

        page.SavePng($"{output}/sheet_{sheetCount++:00}.png");
        sheet.Clear();
    }

    /// <summary>Shoots the ground and top furnished floors of one building of every type, then the rooms of every new facade style, as contact sheets of six (the order is in the log). Interiors are lit bright unless --dim.</summary>
    private async Task TourBuildings(GameWorld world)
    {
        CityMap city = world.City;
        HashSet<int> done = [];
        List<(string Label, BuildingInfo Building)> picks = [];
        foreach (BuildingType type in Enum.GetValues<BuildingType>().Where(t => t != BuildingType.Manor))
        {
            BuildingInfo? building = city.Buildings.FirstOrDefault(b => b.Type == type && !b.IsManor && b.Rooms.Count > 0);
            if (building != null && done.Add(building.Id))
            {
                picks.Add((type.ToString(), building));
            }
        }

        foreach (FacadeStyle style in FacadeStyles.All)
        {
            foreach (BuildingInfo building in city.Buildings.Where(b => !b.IsManor && b.Rooms.Count > 0 && FacadeStyles.Of(b.Type, b.Seed, b.District) == style).Take(2))
            {
                if (done.Add(building.Id))
                {
                    picks.Add(($"style {style}", building));
                }
            }
        }

        foreach ((string label, BuildingInfo building) in picks)
        {
            world.DebugClearZombies(building.Id);
            int[] rooms = building.Rooms.Count > 1 ? [building.Rooms[0], building.Rooms[^1]] : [building.Rooms[0]];
            foreach (int id in rooms)
            {
                ZoneInfo room = city.Zones[id];
                world.DebugTeleport(id, OpenSpot(room, room.Floor.GetCenter()));
                await Wait(0.55);
                SheetAdd($"{label} {building.Name} zone {id} level {room.Level}");
            }
        }

        SheetFlush();
    }
}

public sealed partial class AutoPilot
{
    /// <summary>Befriends the first stray and shoots it under each command (follow, stay, guard, fetch) and hurt, to check the dog sprite states. Shots land on a contact sheet.</summary>
    private async Task TourDogs(GameWorld world)
    {
        world.Lighting.Cycle.Set(12f);
        DogSpot spot = world.DogSpots[0];
        world.DebugClearZone(spot.Zone);
        world.DebugTeleport(spot.Zone, spot.Position + new Vector2(-60f, 0f));
        await Wait(0.8);
        world.DebugAdopt(spot.Id);
        await Wait(1.2);
        Vector2 here = world.DebugDogPosition(spot.Id) ?? spot.Position;
        world.DebugTeleport(spot.Zone, here + new Vector2(-40f, 0f));
        foreach (DogCommand command in Enum.GetValues<DogCommand>())
        {
            world.DebugTellDog(spot.Id, command);
            await Wait(0.9);
            Shot($"dog_{command}");
            SheetAdd($"dog {command} {world.DebugDogState(spot.Id)}");
        }

        world.DebugTellDog(spot.Id, DogCommand.Follow);
        SheetFlush();
    }

    /// <summary>Visits every special place: the street front of its building and the room with its character, on contact sheets, so the new shops (surplus, chandlery, locksmith, lamp oil) are seen inside and out.</summary>
    private async Task TourPlaces(GameWorld world)
    {
        world.Lighting.Cycle.Set(12f);
        foreach (SpecialPlan plan in world.Places)
        {
            BuildingInfo building = world.City.Buildings[plan.Building];
            world.DebugClearZombies(building.Id);
            if (building.Street >= 0)
            {
                world.DebugClearZone(building.Street);
                world.DebugTeleport(building.Street, new Vector2(building.CenterX, CityMap.LaneY + 6f));
                await Wait(0.7);
                SheetAdd($"{plan.Location.Name} outside");
            }

            world.DebugTeleport(plan.Zone, plan.Position + new Vector2(-34f, 6f));
            await Wait(0.7);
            SheetAdd($"{plan.Location.Name} inside prompt='{world.PromptText}'");
        }

        SheetFlush();
    }
}
