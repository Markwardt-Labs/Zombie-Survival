namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static DialogueTree LongTree()
    {
        DialogueBuilder builder = new("tour");
        NodeBuilder start = builder.Node(DialogueTree.StartId);
        start.Say("I have been walking since the lights went out, past the school, through the flooded underpass and the whole length of Harbor Road, and I have not seen a single living soul who was not trying to take what little I carried with me. Do you have any idea what that does to a person after eleven days? Please, tell me you have a place with a door that locks.");
        start.Choice("Where did you come from, exactly?", "more");
        start.Choice("We have a base with a locked door, a stove and two guards. You are welcome to come and rest.", "more");
        start.Choice("What can you trade? I need bandages, nails and a lot of clean water if you have it.", "more", needs: _ => false, why: "You need 12 clean water");
        start.Choice("Leave me alone.", null);
        start.Choice("Tell me about the others you saw on the road.", "more");
        start.Choice("Do you know a way through the flooded underpass without getting bitten?", "more");
        start.Choice("Never mind.", null);
        builder.Node("more").Say("Short answer.").Choice("Back.", DialogueTree.StartId);
        return builder.Build();
    }

    private async Task TourDialogue(GameWorld world)
    {
        GameSettings settings = GameSettings.Current;
        string saved = FileAccess.FileExists("user://settings.json") ? FileAccess.GetFileAsString("user://settings.json") : string.Empty;
        try
        {
            world.Lighting.Cycle.Set(15f);
            world.DebugTeleport(world.City.StartZone, new Vector2(900f, CityMap.LaneY));
            await Wait(0.6);
            DialogueSpeaker speaker = new() { Id = 7, Kind = DialogueKind.Survivor, Name = "Bartholomew Featherstonehaugh", Trade = SurvivorTrade.Cook, Look = new SurvivorLook { Female = false, HairStyle = 2, Shirt = 4 } };
            foreach (int percent in new[] { 100, 125, 150 })
            {
                settings.UiScalePercent = percent;
                DialogueSession session = new(LongTree(), new DialogueContext { Speaker = speaker });
                world.Hud.ShowDialogue(session, speaker, i =>
                {
                    session.Choose(i);
                    world.Hud.RefreshDialogue();
                }, world.Hud.CloseDialogue);
                await Wait(0.3);
                world.Hud.DialogueBox!.Skip();
                await Wait(0.4);
                Rect2 shown = world.Hud.DialogueBox.ShownRect;
                Vector2 view = GetViewport().GetVisibleRect().Size;
                bool inside = shown.Position.X >= -0.5f && shown.Position.Y >= -0.5f && shown.End.X <= view.X + 0.5f && shown.End.Y <= view.Y + 0.5f;
                GD.Print($"TOUR {(inside ? "ok" : "FAIL")}: dialogue {percent} rect={shown.Position}..{shown.End} view={view} options={session.Options.Count}");
                Shot($"dialogue_{percent}_long");
                world.Hud.DialogueBox.Pick(4);
                await Wait(0.3);
                world.Hud.CloseDialogue();
                await Wait(0.1);
            }

            settings.UiScalePercent = 100;
            settings.LargeText = true;
            UiKit.ApplyTextSize();
            DialogueSession large = new(LongTree(), new DialogueContext { Speaker = speaker });
            world.Hud.ShowDialogue(large, speaker, i => large.Choose(i), world.Hud.CloseDialogue);
            await Wait(0.3);
            world.Hud.DialogueBox!.Skip();
            await Wait(0.4);
            Shot("dialogue_large_text");
            world.Hud.CloseDialogue();
            settings.LargeText = false;
            UiKit.ApplyTextSize();

            SpecialPlan? plan = world.Places.FirstOrDefault();
            if (plan != null)
            {
                world.DebugTeleport(plan.Zone, plan.Position + new Vector2(-30f, 6f));
                await Wait(0.8);
                Shot("dialogue_marker_place");
                await Tap(GameInput.Interact);
                await Wait(2.5);
                Shot("dialogue_place_real");
                world.EndTalk(null);
            }
        }
        finally
        {
            world.Hud.CloseDialogue();
            settings.UiScalePercent = 100;
            settings.LargeText = false;
            UiKit.ApplyTextSize();
            if (saved.Length > 0)
            {
                using FileAccess file = FileAccess.Open("user://settings.json", FileAccess.ModeFlags.Write);
                file.StoreString(saved);
            }
            else
            {
                DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath("user://settings.json"));
            }
        }
    }

    private void TourCamera(GameWorld world, string label)
    {
        ZoneInfo zone = world.City.Zones[world.Local.Zone];
        Vector2 centre = world.DebugCameraCenter;
        Vector2 view = CameraRules.ViewSize;
        bool wide = zone.Width > view.X;
        bool high = zone.Height > view.Y;
        bool okX = !wide || (centre.X >= (view.X / 2f) - 1f && centre.X <= zone.Width - (view.X / 2f) + 1f);
        bool okY = !high || (centre.Y >= (view.Y / 2f) - 1f && centre.Y <= zone.Height - (view.Y / 2f) + 1f);
        GD.Print($"TOUR {(okX && okY ? "ok" : "FAIL")}: camera {label} centre={centre} zone={zone.Width}x{zone.Height} window={GetWindow().Size}");
    }

    private async Task TourAspect(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.Cycle.Set(14f);
        ZoneInfo street = city.Zones[city.StartZone];
        world.DebugClearZone(street.Id);
        foreach ((float x, string name) in new[] { (60f, "left"), (street.Width * 0.5f, "mid"), (street.Width - 60f, "right") })
        {
            world.DebugTeleport(street.Id, new Vector2(x, CityMap.LaneY));
            await Wait(0.9);
            TourCamera(world, $"street {name}");
            Shot($"aspect_street_{name}");
        }

        world.DebugTeleport(street.Id, new Vector2(60f, CityMap.FloorTop + 14f));
        await Wait(0.9);
        Shot("aspect_street_left_sidewalk");
        ZoneInfo room = city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor).OrderBy(z => z.Id).First();
        world.Lighting.DebugBrightInteriors = true;
        world.DebugClearZombies(room.BuildingId);
        foreach ((Vector2 at, string name) in new[] { (new Vector2(room.Floor.Position.X + 24f, room.Floor.Position.Y + 20f), "topleft"), (new Vector2(room.Floor.End.X - 24f, room.Floor.End.Y - 10f), "bottomright") })
        {
            world.DebugTeleport(room.Id, OpenSpot(room, at));
            await Wait(0.9);
            TourCamera(world, $"room {name}");
            Shot($"aspect_room_{name}");
        }

        ZoneInfo tunnel = city.Zones.First(z => z.Kind == ZoneKind.Tunnel);
        world.DebugClearZone(tunnel.Id);
        world.DebugTeleport(tunnel.Id, new Vector2(tunnel.Floor.Position.X + 30f, tunnel.Floor.GetCenter().Y));
        await Wait(0.9);
        TourCamera(world, "tunnel left");
        Shot("aspect_tunnel_left");
        ManorGrounds manor = city.Manor;
        ZoneInfo yard = city.Zones[manor.YardZone];
        world.DebugTeleport(yard.Id, new Vector2(yard.Floor.End.X - 30f, yard.Floor.End.Y - 20f));
        await Wait(0.9);
        TourCamera(world, "yard corner");
        Shot("aspect_yard_corner");
    }

    private async Task TourMarker(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.Cycle.Set(13f);
        world.Lighting.DebugBrightInteriors = true;
        async Task Mark(string name, int zone, Vector2 at, double wait = 0.9)
        {
            world.DebugTeleport(zone, at);
            await Wait(wait);
            GD.Print($"TOUR marker {name}: '{world.MarkerSummary}' prompt='{world.PromptText}'");
            Shot($"marker_{name}");
        }

        ZoneInfo? streetBox = city.Zones.FirstOrDefault(z => z.Kind == ZoneKind.Street && z.Containers.Count > 0);
        if (streetBox != null)
        {
            world.DebugClearZone(streetBox.Id);
            await Mark("street_container", streetBox.Id, streetBox.Containers[0].UsePoint);
            if (streetBox.Containers.Count > 1)
            {
                await Mark("street_container2", streetBox.Id, streetBox.Containers[^1].UsePoint);
            }
        }

        BuildingInfo building = city.Buildings.First(b => !b.IsManor && b.FrontGate >= 0);
        DoorState front = world.Door(city.Gates[building.FrontGate].DoorId);
        world.DebugClearZone(building.Street);
        foreach (string state in new[] { "shut", "open", "barricaded", "broken" })
        {
            front.Repair();
            front.Barricade = 0;
            front.Open = state == "open";
            if (state == "barricaded")
            {
                front.AddBarricade();
                front.AddBarricade();
            }

            if (state == "broken")
            {
                front.Hit(9999f);
            }

            await Mark($"door_{state}", building.Street, new Vector2(building.DoorX, CityMap.FloorTop + 14f));
        }

        front.Repair();
        front.Barricade = 0;
        front.Open = false;
        world.DebugGive("planks", 4);
        world.DebugGive("lockpick", 1);
        BuildingInfo tall = city.Buildings.Where(b => !b.IsManor && b.Floors >= 2).OrderByDescending(b => b.Floors).First();
        ZoneInfo ground = tall.Rooms.Select(id => city.Zones[id]).First(z => z.Level == 0 && z.Gates.Any(g => g.Kind == GateKind.StairsUp));
        GateInfo stairs = ground.Gates.First(g => g.Kind == GateKind.StairsUp);
        world.DebugClearZombies(tall.Id);
        foreach (string state in new[] { "open", "shut", "barricaded" })
        {
            DoorState door = world.Door(stairs.DoorId);
            door.Repair();
            door.Barricade = 0;
            door.Open = state == "open";
            if (state == "barricaded")
            {
                door.AddBarricade();
            }

            await Mark($"stairs_{state}", ground.Id, ground.Arrival(stairs));
        }

        GateInfo? alley = city.Zones[city.StartZone].Gates.FirstOrDefault(g => g.Kind == GateKind.Alley);
        if (alley != null)
        {
            await Mark("alley_gate", city.StartZone, new Vector2(alley.Position, alley.Side == GateSide.North ? CityMap.FloorTop + 14f : CityMap.FloorBottom - 16f));
        }

        SurvivorEncounter survivor = world.Encounters[0];
        world.DebugClearZombies(survivor.Home);
        await Mark("survivor", survivor.Zone, survivor.Position + new Vector2(-24f, 4f), 1.0);
        world.DebugTeleport(survivor.Zone, survivor.Position + new Vector2(-24f, 4f));
        if (world.Marker.GetParent() is Node2D entities)
        {
            Node2D speaker = new() { Position = survivor.Position, Name = "TourSpeaker" };
            entities.AddChild(speaker);
            world.DebugBark(speaker, BarkSituation.Zombie);
            await Wait(0.8);
            Rect2 marker = world.Marker.Bounds;
            Rect2 bubble = speaker.GetNodeOrNull<SpeechBubble>("Bubble")?.Bounds ?? new Rect2();
            bool apart = bubble.Size.X <= 0f || marker.Size.X <= 0f || !marker.Intersects(bubble);
            GD.Print($"TOUR {(apart ? "ok" : "FAIL")}: bubble {bubble} clear of marker {marker}");
            Shot("marker_bubble_stack");
            speaker.QueueFree();
        }

        int zone = city.StartZone;
        world.DebugClearZone(zone);
        world.DebugTeleport(zone, new Vector2(700f, CityMap.LaneY));
        await Wait(0.5);
        world.DebugTrader(zone, 900f);
        await Wait(1.0);
        await Mark("trader", zone, new Vector2(900f, CityMap.LaneY + 8f));
        await Mark("trader_edge", zone, new Vector2(900f, CityMap.FloorTop + 10f));
        world.DebugRecruitParty(2);
        world.DebugDogAdoptAll();
        await Wait(1.0);
        Shot("marker_party_dogs");
        foreach (SpecialPlan plan in world.Places.Take(2))
        {
            await Mark($"place_{plan.Location.Key}", plan.Zone, plan.Position + new Vector2(-30f, 6f), 1.0);
        }

        (ZoneInfo Room, PlacedProp Prop) shelter = city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor).SelectMany(z => z.Props.Where(p => p.Def.Shelter && z.Containers.All(c => c.PropIndex != p.Index)).Select(p => (Room: z, Prop: p))).First();
        world.DebugClearZombies(shelter.Room.BuildingId);
        await Mark("hide", shelter.Room.Id, shelter.Prop.UsePoint);
        GameSettings.Current.ActionLabels = true;
        GameSettings.Current.HighContrastPrompts = true;
        KeyBindings.Touch();
        await Wait(0.5);
        Shot("marker_hide_labels_contrast");
        GameSettings.Current.ActionLabels = false;
        GameSettings.Current.HighContrastPrompts = false;
        KeyBindings.Touch();
    }

    private async Task TourNight(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.DebugBrightInteriors = false;
        ZoneInfo street = city.Zones[city.StartZone];
        world.DebugClearZone(street.Id);
        foreach (float hour in new[] { 4.5f, 5.5f, 6.0f, 7.0f, 17.5f, 18.5f, 19.5f, 21f })
        {
            world.Lighting.Cycle.Set(hour);
            await TourShot(world, street.Id, new Vector2(street.Width * 0.5f, CityMap.LaneY), $"night_street_{hour:0.0}", 1.2);
        }

        world.Lighting.Cycle.Set(23.5f);
        world.DebugGive("flashlight", 1);
        world.DebugGive("battery", 2);
        world.DebugFlashlight(true);
        await TourShot(world, street.Id, new Vector2(street.Width * 0.5f, CityMap.LaneY), "night_street_flashlight", 1.2);
        ZoneInfo room = city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor && z.Windows.Count > 0 && z.Doorways.Count > 0).OrderBy(z => z.Id).First();
        world.DebugClearZombies(room.BuildingId);
        await TourShot(world, room.Id, OpenSpot(room, room.Floor.GetCenter()), "night_room_flashlight", 1.2);
        world.DebugFlashlight(false);
        await TourShot(world, room.Id, OpenSpot(room, room.Floor.GetCenter()), "night_room_dark", 1.2);
        Doorway door = room.Doorways[0];
        DoorState state = world.Door(door.DoorId);
        state.Repair();
        state.Barricade = 0;
        state.Open = false;
        Vector2 near = door.Horizontal ? new Vector2(door.X + 40f, door.Y + 40f) : new Vector2(door.X - 50f, door.Y + 10f);
        await TourShot(world, room.Id, OpenSpot(room, near), "night_doorway_shut", 1.2);
        state.Open = true;
        await Wait(0.8);
        Shot("night_doorway_open");
        state.Open = false;
        world.DebugStorm();
        await TourShot(world, room.Id, OpenSpot(room, room.Floor.GetCenter()), "night_room_rain", 1.5);
        world.Lighting.Cycle.Set(15f);
        await TourShot(world, room.Id, OpenSpot(room, room.Floor.GetCenter()), "night_room_rain_day", 1.5);
        await TourShot(world, street.Id, new Vector2(street.Width * 0.5f, CityMap.LaneY), "night_street_rain_day", 1.5);
    }

    private async Task TourEffects(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.DebugBrightInteriors = true;
        world.Lighting.Cycle.Set(20.5f);
        ZoneInfo street = city.Zones[city.StartZone];
        world.DebugClearZone(street.Id);
        world.DebugTeleport(street.Id, new Vector2(street.Width * 0.5f, CityMap.LaneY));
        await Wait(0.6);
        List<ZombieActor> row = world.DebugSpawnKinds([ZombieKind.Walker, ZombieKind.Bloater, ZombieKind.Burned, ZombieKind.Brute, ZombieKind.Riot, ZombieKind.Screamer], 50f, 26f, false);
        await Wait(0.6);
        Shot("effects_idle");
        foreach (ZombieActor zombie in row)
        {
            world.DebugHit(zombie, 5f);
        }

        await Wait(0.12);
        Shot("effects_hit_flash");
        await Wait(0.5);
        Shot("effects_hurt");
        foreach (ZombieActor zombie in row.Take(3))
        {
            world.DebugKill(zombie);
        }

        world.DebugHeal();
        await Wait(0.25);
        Shot("effects_death_early");
        await Wait(1.2);
        Shot("effects_death_gas_fire");
        world.DebugHeal();
        await Wait(5.0);
        world.DebugHeal();
        Shot("effects_corpses");
        world.DebugClearZone(street.Id);
        world.DebugSpawnElite(ZombieKind.Brute, SourceKind.Food, new Vector2(60f, 0f));
        world.DebugSpawnElite(ZombieKind.Walker, SourceKind.Fuel, new Vector2(120f, 6f));
        world.DebugRaidWarning();
        await Wait(1.2);
        Shot("effects_elites");
        GameSettings.Current.ReduceFlashing = true;
        world.Hud.Flash(Colors.White);
        await Wait(0.1);
        Shot("effects_flash_reduced");
        GameSettings.Current.ReduceFlashing = false;
        world.Hud.Flash(Colors.White);
        await Wait(0.1);
        Shot("effects_flash_full");
        world.DebugHordeNow(8);
        await Wait(2.5);
        Shot("effects_horde");
        world.DebugEndHorde();
        world.DebugClearZone(street.Id);
    }

    private void TourSheet(string name, string label, IReadOnlyList<FigureFrames> figures, IReadOnlyList<string> names)
    {
        int cell = 96;
        List<Texture2D[]> ClipsOf(FigureFrames f) => [f.Idle, f.Walk, f.Attack, f.Hurt, f.Die];
        int columns = figures.Max(f => ClipsOf(f).Sum(c => c.Length));
        Image sheet = Image.CreateEmpty(columns * cell, figures.Count * 2 * cell, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.42f, 0.5f, 0.55f));
        for (int row = 0; row < figures.Count; row++)
        {
            FigureFrames f = figures[row];
            for (int flip = 0; flip < 2; flip++)
            {
                int column = 0;
                foreach (Texture2D[] clip in ClipsOf(f))
                {
                    foreach (Texture2D frame in clip)
                    {
                        Image image = frame.GetImage();
                        if (flip == 1)
                        {
                            image.FlipX();
                        }

                        Vector2I origin = new(column * cell, ((row * 2) + flip) * cell);
                        Vector2I place = new(origin.X + ((cell - image.GetWidth()) / 2), origin.Y + cell - 14 - (int)f.Feet.Y);
                        sheet.BlendRect(image, new Rect2I(Vector2I.Zero, image.GetSize()), place);
                        for (int x = 0; x < cell; x += 2)
                        {
                            sheet.SetPixel(origin.X + x, origin.Y + cell - 14, new Color(1f, 0f, 0f, 0.6f));
                        }

                        column++;
                    }
                }
            }
        }

        sheet.SavePng($"{output}/{name}.png");
        GD.Print($"shot {name} {label}: {string.Join(", ", names)}");
    }

    private void TourAnimations()
    {
        ZombieKind[] kinds = Enum.GetValues<ZombieKind>();
        for (int start = 0; start < kinds.Length; start += 5)
        {
            ZombieKind[] chunk = kinds.Skip(start).Take(5).ToArray();
            TourSheet($"anim_zombies_{start / 5}", "zombies", chunk.Select(k => ArtLibrary.Zombie(k, 0)).ToList(), chunk.Select(k => k.ToString()).ToList());
        }

        HostileKind[] hostiles = Enum.GetValues<HostileKind>();
        TourSheet("anim_hostiles", "hostiles", hostiles.Select(k => ArtLibrary.Hostile(k, 0)).ToList(), hostiles.Select(k => k.ToString()).ToList());
        WeaponStyle[] weapons = [WeaponStyle.None, WeaponStyle.Bat, WeaponStyle.Knife];
        SurvivorLook male = new() { Female = false, HairStyle = 1, Shirt = 2 };
        SurvivorLook female = new() { Female = true, HairStyle = 2, Shirt = 9 };
        List<FigureFrames> survivors = [];
        List<string> names = [];
        foreach (WeaponStyle weapon in weapons)
        {
            survivors.Add(ArtLibrary.Survivor(male, weapon));
            survivors.Add(ArtLibrary.Survivor(female, weapon));
            names.Add($"male {weapon}");
            names.Add($"female {weapon}");
        }

        TourSheet("anim_survivors", "survivors", survivors, names);
    }
}
