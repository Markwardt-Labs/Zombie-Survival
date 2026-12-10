namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private readonly List<(string Label, Image Frame)> reel = [];

    private GameWorld? watched;

    private Vector2 lastCamera;

    private ulong jumpAllowedUntil;

    private int reelSheets;

    private int cameraJumps;

    private int facingFaults;

    private int facingRun;

    private float maxCameraLead;

    private bool walkingRight;

    private bool walkingLeft;

    private void WatchFrame()
    {
        if (watched == null || watched.Local == null)
        {
            return;
        }

        Vector2 camera = watched.DebugCameraCenter;
        float step = camera.DistanceTo(lastCamera);
        if (step > 60f && Time.GetTicksMsec() > jumpAllowedUntil && lastCamera != Vector2.Zero)
        {
            cameraJumps++;
            GD.Print($"PLAYTHROUGH FAIL camera jumped {step:0} px in one frame at {camera} (player {watched.Local.Position})");
        }

        lastCamera = camera;
        if (Time.GetTicksMsec() > jumpAllowedUntil + 600)
        {
            maxCameraLead = Math.Max(maxCameraLead, Math.Abs(camera.X - watched.Local.Position.X));
        }

        bool wrong = (walkingRight && !watched.Local.FacingRight) || (walkingLeft && watched.Local.FacingRight);
        facingRun = wrong ? facingRun + 1 : 0;
        if (facingRun == 6)
        {
            facingFaults++;
            GD.Print($"PLAYTHROUGH FAIL facing is {(watched.Local.FacingRight ? "right" : "left")} while walking {(walkingRight ? "right" : "left")}");
        }
    }

    private void AllowJump(double seconds = 0.6)
        => jumpAllowedUntil = Time.GetTicksMsec() + (ulong)(seconds * 1000d);

    /// <summary>Keeps a frame for the next contact sheet, shrunk to the 640x360 canvas, with a label that says what moment it is.</summary>
    private void Keep(string label)
    {
        Image image = GetViewport().GetTexture().GetImage();
        image.Resize(640, 360, Image.Interpolation.Nearest);
        reel.Add((label, image));
    }

    /// <summary>Keeps frames every `interval` seconds for `seconds`, so a motion can be read in sequence.</summary>
    private async Task Reel(string label, double seconds, double interval)
    {
        int count = Math.Max(1, (int)Math.Round(seconds / interval));
        for (int i = 0; i < count; i++)
        {
            await Wait(interval);
            Keep($"{label} {(i + 1) * interval:0.00}s");
        }
    }

    /// <summary>Writes the kept frames to numbered contact sheets of six (two columns by three rows), then clears them.</summary>
    private void Sheet(string name)
    {
        for (int start = 0; start < reel.Count; start += 6)
        {
            Image sheet = Image.CreateEmpty(1280, 1080, false, Image.Format.Rgba8);
            sheet.Fill(Colors.Black);
            for (int i = 0; i < 6 && start + i < reel.Count; i++)
            {
                sheet.BlitRect(reel[start + i].Frame, new Rect2I(0, 0, 640, 360), new Vector2I((i % 2) * 640, (i / 2) * 360));
            }

            string file = $"{output}/pt_{reelSheets:00}_{name}_{start / 6}.png";
            sheet.SavePng(file);
            GD.Print($"sheet {file}: {string.Join(" | ", reel.Skip(start).Take(6).Select(r => r.Label))}");
        }

        reelSheets++;
        reel.Clear();
    }

    private async Task WalkReel(GameWorld world, string label, string action, double seconds, double interval)
    {
        walkingRight = action == GameInput.Right;
        walkingLeft = action == GameInput.Left;
        Input.ActionPress(action);
        await Reel(label, seconds, interval);
        Input.ActionRelease(action);
        walkingRight = false;
        walkingLeft = false;
        await Wait(0.3);
    }

    private void Warp(GameWorld world, int zone, Vector2 position)
    {
        AllowJump();
        world.DebugTeleport(zone, position);
    }

    /// <summary>Drives the real game the way a player would, over a long session, keeping frames at regular intervals and right after every action as contact sheets (pt_NN_part_K.png) and checking camera snaps and facing while walking. `--part=a,b` picks parts among start, house, roof, districts, combat, items, menu, talk, night, rain, horde, death, loops, zombies.</summary>
    private async Task Playthrough(GameWorld world)
    {
        watched = world;
        HashSet<string> parts = [.. arguments.GetValueOrDefault("part", string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries)];
        bool Wanted(string part) => parts.Count == 0 || parts.Contains(part);
        CityMap city = world.City;
        float lane = CityMap.LaneY;
        int street = city.StartZone;
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(8f);
        world.DebugGive("bat", 1);
        world.DebugGive("pistol", 1);
        world.DebugGive("ammo_9mm", 60);
        world.DebugGive("bandage", 3);
        world.DebugGive("tuna", 2);
        world.DebugGive("flashlight", 1);
        world.DebugGive("battery", 2);

        if (Wanted("start"))
        {
            Warp(world, street, new Vector2(CityMap.Margin + 120f, lane));
            await Wait(1.0);
            Keep("start");
            await WalkReel(world, "walk right", GameInput.Right, 6.0, 1.0);
            Input.ActionPress(GameInput.Sprint);
            await WalkReel(world, "sprint left", GameInput.Left, 4.0, 0.5);
            Input.ActionRelease(GameInput.Sprint);
            Sheet("start");
        }

        if (Wanted("house"))
        {
            // Not every starting street has a house.
            BuildingInfo house = city.Buildings.Where(b => b.Street == street && !b.IsManor).OrderBy(b => b.Type == BuildingType.House ? 0 : 1).First();
            Warp(world, street, new Vector2(house.DoorX - 60f, CityMap.FloorTop + 60f));
            await Wait(0.8);
            Keep("before door");
            Input.ActionPress(GameInput.Right);
            await Reel("walk to door", 0.8, 0.2);
            Input.ActionRelease(GameInput.Right);
            Warp(world, street, new Vector2(house.DoorX, CityMap.FloorTop + 36f));
            await Wait(0.3);
            Keep("at the door");
            AllowJump(1.0);
            await Hold(GameInput.Up, 1.0);
            Keep("walked up");
            AllowJump(1.0);
            await Tap(GameInput.Interact);
            await Reel("fade in", 0.6, 0.08);
            await Wait(0.5);
            ZoneInfo room = city.Zones[world.Local.Zone];
            Keep($"inside {room.Name}");
            foreach (ContainerInfo container in room.Containers.Take(2))
            {
                Warp(world, room.Id, container.UsePoint);
                await Wait(0.5);
                Keep($"at {container.Name}");
                Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = true });
                await Wait(0.1);
                Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = false });
                await Reel($"search {container.Name}", 3.0, 0.5);
            }

            Sheet("house");
            BuildingInfo tall = city.Buildings.Where(b => b.Floors >= 2 && b.RoofAccess == RoofAccess.Stairs && !b.IsManor && b.Street == street).DefaultIfEmpty(city.Buildings.First(b => b.Floors >= 2 && b.RoofAccess == RoofAccess.Stairs && !b.IsManor)).First();
            Warp(world, tall.Street, new Vector2(tall.DoorX, CityMap.FloorTop + 30f));
            await Wait(0.4);
            world.DebugClearZombies(tall.Id);
            AllowJump(1.0);
            world.DebugUseGate(tall.FrontGate);
            await Reel("enter", 0.7, 0.1);
            await Wait(0.6);
            for (int floor = 0; floor < tall.Floors; floor++)
            {
                ZoneInfo level = city.Zones[world.Local.Zone];
                GateInfo? up = level.Gates.FirstOrDefault(g => g.Kind == GateKind.StairsUp);
                if (up == null)
                {
                    break;
                }

                Warp(world, level.Id, level.Arrival(up) + new Vector2(0f, 30f));
                world.DebugOpenDoor(up.DoorId);
                await Wait(0.4);
                Keep($"stairs on {level.Name}");
                AllowJump(1.0);
                world.DebugUseGate(up.Id);
                await Reel("stairs fade", 0.6, 0.1);
                await Wait(0.5);
                if (city.Zones[world.Local.Zone].IsRoof)
                {
                    break;
                }
            }

            Sheet("stairs");
        }

        if (Wanted("roof"))
        {
            BuildingInfo tall = city.Buildings.First(b => b.RoofAccess == RoofAccess.Stairs && b.HasRoof && !b.IsManor);
            ZoneInfo roof = city.Zones[tall.Roof];
            Warp(world, roof.Id, roof.Floor.GetCenter());
            await Wait(0.8);
            Keep("roof");
            await WalkReel(world, "roof right", GameInput.Right, 2.0, 0.5);
            await WalkReel(world, "roof left", GameInput.Left, 2.0, 0.5);
            if (roof.Containers.Count > 0)
            {
                Warp(world, roof.Id, roof.Containers[0].UsePoint);
                await Wait(0.5);
                Keep("roof container");
            }

            GateInfo down = roof.Gates.First();
            AllowJump(1.0);
            world.DebugUseGate(down.Id);
            await Reel("leave roof", 0.8, 0.1);
            Sheet("roof");
        }

        if (Wanted("districts"))
        {
            District[] districts = [District.Downtown, District.Industrial, District.OldTown];
            foreach (District district in districts)
            {
                ZoneInfo zone = city.Zones.First(z => z.Kind == ZoneKind.Street && z.District == district && z.StreetIndex >= 0);
                Warp(world, zone.Id, new Vector2(CityMap.Margin + 150f, lane + 6f));
                world.DebugClearZone(zone.Id);
                await Wait(0.8);
                Keep($"{district} start");
                await WalkReel(world, $"{district} walk", GameInput.Right, 5.0, 1.0);
                Warp(world, zone.Id, new Vector2(zone.Width - CityMap.Margin - 220f, lane + 6f));
                await Wait(0.6);
                await WalkReel(world, $"{district} to the end", GameInput.Right, 3.5, 0.7);
                GateInfo? alley = zone.Gates.FirstOrDefault(g => g.Kind == GateKind.Alley && g.Side == GateSide.North);
                if (alley != null)
                {
                    Warp(world, zone.Id, new Vector2(alley.Position, CityMap.FloorTop + 40f));
                    await Wait(0.5);
                    Keep("at the gate");
                    AllowJump(1.0);
                    world.DebugUseGate(alley.Id);
                    await Reel("fade through", 0.6, 0.06);
                    await Wait(0.6);
                    Keep("other side");
                }

                Sheet($"district_{district}");
            }
        }

        if (Wanted("combat"))
        {
            Warp(world, street, new Vector2(1300f, lane));
            world.DebugClearZone(street);
            world.Lighting.Cycle.Set(13f);
            world.UseSlot(SlotOf(world, "bat"));
            await Wait(1.0);
            world.SpawnZombie(ZombieKind.Walker, street, new Vector2(1300f + 130f, lane));
            world.SpawnZombie(ZombieKind.Walker, street, new Vector2(1300f + 190f, lane + 10f));
            world.SpawnZombie(ZombieKind.Runner, street, new Vector2(1300f - 230f, lane - 6f));
            await Reel("approach", 1.5, 0.3);
            Input.ActionPress(GameInput.Attack);
            await Reel("melee", 5.0, 0.25);
            Input.ActionRelease(GameInput.Attack);
            GD.Print($"combat melee: {world.DebugSummary()}");
            Sheet("melee");
            world.DebugClearZone(street);
            world.DebugHeal();
            world.UseSlot(SlotOf(world, "pistol"));
            await Wait(0.3);
            await Tap(GameInput.Reload);
            await Reel("reload", 1.8, 0.3);
            world.SpawnZombie(ZombieKind.Walker, street, new Vector2(world.Local.Position.X + 180f, lane));
            world.SpawnZombie(ZombieKind.Walker, street, new Vector2(world.Local.Position.X + 260f, lane + 8f));
            await Wait(0.4);
            Keep("pistol ready");
            Shot("pt_pistol_ready");
            GD.Print($"pistol ready: clip {world.Local.Clip} busy {world.Local.Busy} hp {world.Local.Health}");
            await PressAttack(0.05);
            for (int i = 0; i < 4; i++)
            {
                await Wait(0.04);
                Keep($"shot {i}");
            }

            await Reel("after the shot", 1.0, 0.25);
            for (int i = 0; i < 4; i++)
            {
                await PressAttack(0.05);
                await Reel("firing", 0.5, 0.25);
            }

            await Reel("corpses", 2.5, 0.5);
            Sheet("ranged");
        }

        if (Wanted("items"))
        {
            world.HurtPlayer(world.Local, 30f, 1f);
            await Wait(0.5);
            Keep("hurt");
            world.UseSlot(SlotOf(world, "bandage"));
            await Reel("bandage", 2.0, 0.4);
            world.UseSlot(SlotOf(world, "tuna"));
            await Reel("food", 2.0, 0.4);
            world.UseSlot(SlotOf(world, "bat"));
            await Reel("bat out", 0.8, 0.4);
            Sheet("items");
        }

        if (Wanted("menu"))
        {
            Keep("before menu");
            foreach (MenuTab tab in new[] { MenuTab.Inventory, MenuTab.Crafting, MenuTab.Journal })
            {
                world.Hud.OpenMenu(tab);
                await Wait(0.7);
                Shot($"menu_{tab}");
                Keep(tab.ToString());
            }

            world.Hud.CloseMenu();
            await Reel("menu closed", 0.8, 0.2);
            Sheet("menu");
        }

        if (Wanted("talk") && world.Encounters.Count > 0)
        {
            SurvivorEncounter encounter = world.Encounters.First();
            world.DebugClearZombies(encounter.Id);
            Warp(world, encounter.Zone, encounter.Position + new Vector2(-70f, 6f));
            await Wait(0.6);
            Keep("far");
            Warp(world, encounter.Zone, encounter.Position + new Vector2(-24f, 4f));
            await Wait(0.5);
            Keep($"prompt: {world.PromptText}");
            await Tap(GameInput.Interact);
            await Reel("dialogue", 3.0, 0.5);
            world.EndTalk(null);
            Warp(world, street, new Vector2(700f, lane));
            await Wait(0.5);
            world.DebugTrader(street, 900f);
            await Wait(1.2);
            Warp(world, street, new Vector2(900f, lane + 8f));
            await Wait(0.9);
            Keep("at the stall");
            await Tap(GameInput.Interact);
            await Reel("trade", 1.5, 0.5);
            world.Hud.CloseOpenPanel();
            world.EndTalk(null);
            Sheet("talk");
        }

        if (Wanted("night"))
        {
            Warp(world, street, new Vector2(1500f, lane));
            world.DebugClearZone(street);
            world.DebugHeal();
            await Wait(0.5);
            float hour = 17.5f;
            for (int i = 0; i < 40; i++)
            {
                hour += 0.14f;
                world.Lighting.Cycle.Set(hour);
                await Wait(0.2);
                if (i % 4 == 3)
                {
                    Keep($"hour {hour:0.0}");
                }
            }

            world.SpawnZombie(ZombieKind.Walker, street, new Vector2(1500f + 260f, lane));
            world.SpawnZombie(ZombieKind.Walker, street, new Vector2(1500f - 300f, lane + 8f));
            await Reel("zombies come", 2.0, 0.5);
            world.DebugFlashlight(true);
            await Reel("flashlight", 2.0, 0.5);
            world.DebugFlashlight(false);
            Sheet("night");
        }

        if (Wanted("rain"))
        {
            world.DebugClearZone(street);
            world.DebugHeal();
            world.Lighting.Cycle.Set(13f);
            world.ForceEvent(WorldEventKind.Storm);
            await Reel("rain", 6.0, 1.0);
            Sheet("rain");
        }

        if (Wanted("horde"))
        {
            world.Lighting.Cycle.Set(10f);
            Warp(world, street, new Vector2(1500f, lane));
            world.DebugClearZone(street);
            world.DebugHeal();
            world.DebugPhase(DirectorPhase.Warning);
            await Reel("warning", 3.0, 1.0);
            await Wait(5.5);
            await Reel("horde", 8.0, 1.0);
            world.DebugHeal();
            world.UseSlot(SlotOf(world, "bat"));
            Input.ActionPress(GameInput.Attack);
            await Reel("horde fight", 5.0, 1.0);
            Input.ActionRelease(GameInput.Attack);
            Sheet("horde");
        }

        if (Wanted("death"))
        {
            world.DebugEndHorde();
            world.HurtPlayer(world.Local, 999f, 1f);
            await Reel("dying", 3.0, 0.3);
            Shot("death_screen");
            await Wait(2.0);
            AllowJump(1.5);
            world.RespawnLocal();
            await Reel("respawn", 2.5, 0.3);
            Sheet("death");
        }

        if (parts.Contains("zombies"))
        {
            Warp(world, street, new Vector2(1500f, lane));
            world.DebugClearZone(street);
            world.Lighting.Cycle.Set(13f);
            await Wait(0.8);
            ZombieKind[][] batches = [[ZombieKind.Lurker, ZombieKind.Rotter, ZombieKind.Mauler], [ZombieKind.Prowler, ZombieKind.Sludge, ZombieKind.Howler], [ZombieKind.Ripper, ZombieKind.Walker]];
            foreach (ZombieKind[] batch in batches)
            {
                List<ZombieActor> row = world.DebugSpawnKinds(batch, 140f, 90f, false);
                await Reel($"{string.Join("/", batch)} idle", 1.5, 0.75);
                GD.Print($"zombies idle: {string.Join(" ", row.Select(z => $"{z.Kind}:{z.State}:{z.Clip}"))}");
                foreach (ZombieActor zombie in row)
                {
                    zombie.Aggro = true;
                }

                await Reel($"{string.Join("/", batch)} wake", 3.0, 0.5);
                GD.Print($"zombies woken: {string.Join(" ", row.Select(z => $"{z.Kind}:{z.State}:{z.Clip}"))}");
                world.DebugClearZone(street);
                world.DebugHeal();
            }

            Sheet("zombies");
        }

        if (parts.Contains("journal"))
        {
            world.DebugRecruit(3);
            world.DebugAddRequests();
            world.DebugFillJournal();
            await Wait(0.3);
            for (int page = 0; page <= 6; page++)
            {
                world.Hud.OpenJournalTab(page);
                await Wait(0.5);
                Shot($"pt_journal_{page}");
            }

            world.Hud.OpenJournalNote(NoteCatalog.Count - 1);
            await Wait(0.5);
            Shot("pt_journal_longnote");
            world.Hud.CloseMenu();
        }

        if (parts.Contains("census"))
        {
            foreach (int seed in new[] { 4, 15, 12345, 7, 99 })
            {
                CityMap generated = CityMap.Generate(seed);
                Dictionary<AmbientLoopKind, int> counts = [];
                foreach (ZoneInfo zone in generated.Zones.Where(z => z.Kind is ZoneKind.Street or ZoneKind.Tunnel))
                {
                    foreach (AmbientLoop loop in AmbientLoops.Plan(generated, zone))
                    {
                        counts[loop.Kind] = counts.GetValueOrDefault(loop.Kind) + 1;
                    }
                }

                int props = generated.Zones.Sum(z => z.StreetProps.Count(p => p.Id is "fire_engine" or "tram_car" or "buoy_pile" or "portal_crane" or "traffic_light"));
                GD.Print($"CENSUS props {string.Join(",", new[] { "fire_engine", "tram_car", "buoy_pile", "portal_crane", "traffic_light" }.Select(id => $"{id}={generated.Zones.Sum(z => z.StreetProps.Count(p => p.Id == id))}"))} streets {generated.Zones.Count(z => z.Kind == ZoneKind.Street)}");
                GD.Print($"CENSUS seed {seed}: props {props}; {string.Join(", ", Enum.GetValues<AmbientLoopKind>().Where(k => k >= AmbientLoopKind.CraneLight || k == AmbientLoopKind.TrafficCycle).Select(k => $"{k}={counts.GetValueOrDefault(k)}"))}");
            }
        }

        GD.Print($"playthrough: camera jumps {cameraJumps}, facing faults {facingFaults}, widest camera lead {maxCameraLead:0}");
    }
}
