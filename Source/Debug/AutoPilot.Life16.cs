namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private int lifeFails;

    private void LifeCheck(bool ok, string text)
    {
        if (!ok)
        {
            lifeFails++;
            GD.Print($"LIFE16 FAIL {text}");
        }
    }

    /// <summary>Checks the round sixteen people and animals visuals (`--part=hands|tools|critters|people|pets`, default hands and tools): `hands` shows every plant at its three stages, a remote peer with a basket at a plant and a bucket at a barrel, and the barrel dripping in rain (`life16_plant_*`, `life16_barrel_*`); `tools` shows a remote peer with each held tool of the hold actions in a row (`life16_tools`); `critters` paints a sheet of the new animals and loops (`life16_critter_sheet`), then finds a street with each new critter (cormorant, rooster, roach) and loop (flies, moths, roof cat) and shoots it at its hour (`life16_critter_KIND`, `life16_loop_KIND`), and fires a shot beside a flock of pigeons to see them break cover (`life16_flush_a|b|c`); `people` paints a sheet of the new calm idle poses, eating, mending, cleaning a rifle, reading a map and rubbing the hands, for four looks (`life16_people.png`) and checks which hours allow them. Prints `LIFE16 FAIL` lines.</summary>
    private async Task Life16(GameWorld world)
    {
        string[] parts = arguments.GetValueOrDefault("part", "hands,tools").Split(',');
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = !arguments.ContainsKey("dim");
        world.Lighting.Cycle.Set(arguments.TryGetValue("hour", out string? hour) ? float.Parse(hour, System.Globalization.CultureInfo.InvariantCulture) : 12f);
        world.DebugMuteStory();
        world.DebugHeal();
        world.Hud.Visible = false;
        if (parts.Contains("hands"))
        {
            await LifeHands(world);
        }

        if (parts.Contains("tools"))
        {
            await LifeTools(world);
        }

        if (parts.Contains("critters"))
        {
            await LifeCritters(world);
        }

        if (parts.Contains("people"))
        {
            LifePeople();
        }

        GD.Print($"life16 done, {lifeFails} failures");
    }

    // How far the nearest other street prop stands from a site along the street, so a shot of it is not hidden behind a bus.
    private static float LifeClearance(GameWorld world, ForageSite site)
        => Math.Min(90f, world.City.Zones[site.Zone].StreetProps.Select(p => Math.Abs(p.Position.X - site.Position.X) + (Math.Abs(p.Position.Y - site.Position.Y) * 0.5f)).DefaultIfEmpty(90f).Min());

    private async Task LifeSendWork(PlayerActor peer, int zone, CrewTool tool, bool bends, int ticks)
    {
        byte wire = (byte)((int)tool | (bends ? 0x80 : 0));
        for (int tick = 0; tick < ticks; tick++)
        {
            peer.ApplyState(zone, peer.Position, true, AnimClip.Idle, PlayerActor.MaxHealth, false, false, null, 0, wire);
            await Wait(0.05);
        }
    }

    private async Task LifeHands(GameWorld world)
    {
        foreach (PlantKind kind in Enum.GetValues<PlantKind>())
        {
            ForageSite? plant = world.ForageSites.Where(s => s.Kind == ForageKind.Plant && s.Plant == kind).OrderByDescending(s => LifeClearance(world, s)).FirstOrDefault();
            if (plant == null)
            {
                continue;
            }

            world.DebugClearZone(plant.Zone);
            world.DebugTeleport(plant.Zone, plant.Position + new Vector2(150f, 8f));
            await Wait(1.4);
            Crop(world, $"life16_plant_{kind}_ripe", plant.Position + new Vector2(0f, -14f), 40f, 30f, 4);
            PlayerActor peer = world.DebugAddRemotePlayer(500, "Picker", SurvivorLook.Gallery[4], plant.Zone, plant.Position + new Vector2(-6f, 10f), WeaponStyle.None);
            await LifeSendWork(peer, plant.Zone, CrewTool.Basket, true, 12);
            LifeCheck(peer.WorkTool == CrewTool.Basket, "a remote peer does not show the basket");
            await LifeSendWork(peer, plant.Zone, CrewTool.Basket, true, 4);
            Crop(world, $"life16_plant_{kind}_picking_a", plant.Position + new Vector2(0f, -10f), 40f, 30f, 4);
            await LifeSendWork(peer, plant.Zone, CrewTool.Basket, true, 3);
            Crop(world, $"life16_plant_{kind}_picking_b", plant.Position + new Vector2(0f, -10f), 40f, 30f, 4);
            peer.ApplyState(plant.Zone, peer.Position, true, AnimClip.Idle, PlayerActor.MaxHealth, false, false, null, 0, 0);
            world.DebugRemovePlayer(500);
            world.Forage.Pick(plant.Id, world.PlayedSeconds);
            await Wait(1.5);
            LifeCheck(ForageLook.PlantStage(world.Forage, plant.Id, world.PlayedSeconds) == ForageLook.PlantBare, $"{kind} is not bare just after the pick");
            Crop(world, $"life16_plant_{kind}_bare", plant.Position + new Vector2(0f, -14f), 40f, 30f, 4);
            world.Forage.Load(new ForageData { Picked = new Dictionary<int, double> { [plant.Id] = world.PlayedSeconds + (ForageRules.RegrowSeconds * 0.2) } });
            await Wait(1.5);
            LifeCheck(ForageLook.PlantStage(world.Forage, plant.Id, world.PlayedSeconds) == ForageLook.PlantSprouting, $"{kind} does not sprout near the end of the regrowth");
            Crop(world, $"life16_plant_{kind}_sprouting", plant.Position + new Vector2(0f, -14f), 40f, 30f, 4);
            world.Forage.Load(new ForageData());
        }

        ForageSite barrel = world.ForageSites.Where(s => s.Kind == ForageKind.Barrel).OrderByDescending(s => LifeClearance(world, s)).First();
        world.DebugClearZone(barrel.Zone);
        world.DebugTeleport(barrel.Zone, barrel.Position + new Vector2(150f, 8f));
        await Wait(1.4);
        Crop(world, "life16_barrel_dry", barrel.Position + new Vector2(-4f, -14f), 40f, 30f, 4);
        world.DebugStorm();
        await Wait(1.4);
        GD.Print($"barrel {barrel.Position} local {world.Local.Position} camera {world.DebugCameraCenter}");
        Shot("life16_barrel_frame");
        Crop(world, "life16_barrel_rain_a", barrel.Position + new Vector2(-4f, -14f), 40f, 30f, 4);
        await Wait(0.37);
        Crop(world, "life16_barrel_rain_b", barrel.Position + new Vector2(-4f, -14f), 40f, 30f, 4);
        world.Forage.SetWater(barrel.Id, 2);
        await Wait(1.5);
        Crop(world, "life16_barrel_half", barrel.Position + new Vector2(-4f, -14f), 40f, 30f, 4);
        PlayerActor drawer = world.DebugAddRemotePlayer(501, "Drawer", SurvivorLook.Gallery[5], barrel.Zone, barrel.Position + new Vector2(-22f, 9f), WeaponStyle.None);
        await LifeSendWork(drawer, barrel.Zone, CrewTool.Bucket, true, 14);
        Crop(world, "life16_barrel_bucket_a", barrel.Position + new Vector2(-8f, -14f), 40f, 30f, 4);
        await LifeSendWork(drawer, barrel.Zone, CrewTool.Bucket, true, 8);
        Crop(world, "life16_barrel_bucket_b", barrel.Position + new Vector2(-8f, -14f), 40f, 30f, 4);
        world.DebugRemovePlayer(501);
        world.Forage.SetWater(barrel.Id, 0);
        await Wait(1.5);
        Crop(world, "life16_barrel_after", barrel.Position + new Vector2(-4f, -14f), 40f, 30f, 4);
    }

    private async Task LifeTools(GameWorld world)
    {
        ZoneInfo street = world.City.Zones.First(z => z.Kind == ZoneKind.Street);
        world.DebugClearZone(street.Id);
        Vector2 spot = new(street.Width / 2f, street.Arrival(world.City.Gates[0]).Y);
        world.DebugTeleport(street.Id, spot + new Vector2(0f, 30f));
        await Wait(1.2);
        CrewTool[] jobs = [CrewTool.Basket, CrewTool.Bucket, CrewTool.Crowbar, CrewTool.Lockpick, CrewTool.Hand, CrewTool.Shovel, CrewTool.Coil, CrewTool.Bowl, CrewTool.Plate];
        List<PlayerActor> peers = [];
        for (int i = 0; i < jobs.Length; i++)
        {
            peers.Add(world.DebugAddRemotePlayer(520 + i, $"Worker{i}", SurvivorLook.Gallery[(i + 1) % SurvivorLook.Gallery.Length], street.Id, spot + new Vector2(-120f + (i * 30f), 6f - ((i % 2) * 8f)), WeaponStyle.None));
        }

        for (int tick = 0; tick < 24; tick++)
        {
            for (int i = 0; i < jobs.Length; i++)
            {
                bool bends = jobs[i] is not (CrewTool.Plate or CrewTool.Hand);
                byte wire = (byte)((int)jobs[i] | (bends ? 0x80 : 0));
                peers[i].ApplyState(street.Id, peers[i].Position, i % 2 == 0, AnimClip.Idle, PlayerActor.MaxHealth, false, false, null, 0, wire);
            }

            await Wait(0.05);
        }

        for (int i = 0; i < jobs.Length; i++)
        {
            LifeCheck(peers[i].WorkTool == jobs[i], $"a remote peer shows {peers[i].WorkTool}, not {jobs[i]}");
        }

        Crop(world, "life16_tools", spot + new Vector2(0f, -14f), 140f, 34f, 3);
        Crop(world, "life16_tools_left", spot + new Vector2(-65f, -14f), 75f, 34f, 5);
        Crop(world, "life16_tools_right", spot + new Vector2(55f, -14f), 75f, 34f, 5);
        for (int i = 0; i < jobs.Length; i++)
        {
            world.DebugRemovePlayer(520 + i);
        }
    }

    private async Task LifeCritters(GameWorld world)
    {
        LifeCritterSheet();
        (CritterKind Kind, float Hour)[] kinds = [(CritterKind.Cormorant, 12f), (CritterKind.Rooster, 6.5f), (CritterKind.Roach, 23f)];
        foreach ((CritterKind kind, float hour) in kinds)
        {
            (ZoneInfo Zone, CritterSpot Spot)? found = null;
            foreach (ZoneInfo zone in world.City.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                CritterSpot? spot = AmbientCritters.Plan(world.City, zone).FirstOrDefault(c => c.Kind == kind);
                if (spot != null)
                {
                    found = (zone, spot);
                    break;
                }
            }

            LifeCheck(found != null, $"no street plans a {kind}");
            if (found is not { } at)
            {
                continue;
            }

            world.Lighting.Cycle.Set(hour);
            world.DebugClearZone(at.Zone.Id);
            world.DebugTeleport(at.Zone.Id, at.Spot.Position + new Vector2(230f, 10f));
            await Wait(16.0);
            Crop(world, $"life16_critter_{kind}", at.Spot.Position + new Vector2(0f, -10f), 60f, 40f, 4);
            Shot($"life16_critter_{kind}_frame");
        }

        world.Lighting.Cycle.Set(12f);
        (AmbientLoopKind Kind, float Hour)[] loops = [(AmbientLoopKind.FlySwarm, 12f), (AmbientLoopKind.StreetMoths, 23f), (AmbientLoopKind.RoofCat, 12f)];
        foreach ((AmbientLoopKind kind, float hour) in loops)
        {
            (ZoneInfo Zone, AmbientLoop Loop)? found = null;
            foreach (ZoneInfo zone in world.City.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                AmbientLoop? loop = AmbientLoops.Plan(world.City, zone).FirstOrDefault(l => l.Kind == kind);
                if (loop != null)
                {
                    found = (zone, loop);
                    break;
                }
            }

            LifeCheck(found != null, $"no street plans a {kind} loop");
            if (found is not { } at)
            {
                continue;
            }

            world.Lighting.Cycle.Set(hour);
            world.DebugClearZone(at.Zone.Id);
            world.DebugTeleport(at.Zone.Id, new Vector2(at.Loop.Position.X + 60f, CityMap.FloorBottom - 30f));
            await Wait(2.0);
            Crop(world, $"life16_loop_{kind}", at.Loop.Position + new Vector2(8f, 12f), 60f, 45f, 4);
            Shot($"life16_loop_{kind}_frame");
        }

        world.Lighting.Cycle.Set(12f);
        ZoneInfo street = world.City.Zones.First(z => z.Kind == ZoneKind.Street && AmbientCritters.Plan(world.City, z).Count(c => c.Kind == CritterKind.Pigeon) >= 3);
        List<CritterSpot> pigeons = [.. AmbientCritters.Plan(world.City, street).Where(c => c.Kind == CritterKind.Pigeon)];
        world.DebugClearZone(street.Id);
        Vector2 flock = pigeons[0].Position;
        world.DebugTeleport(street.Id, flock + new Vector2(240f, 10f));
        await Wait(12.0);
        Crop(world, "life16_flush_a", flock + new Vector2(0f, -30f), 160f, 60f, 3);
        world.DebugFireShot(flock + new Vector2(140f, -14f));
        await Wait(0.5);
        Crop(world, "life16_flush_b", flock + new Vector2(0f, -30f), 160f, 60f, 3);
        await Wait(0.8);
        Crop(world, "life16_flush_c", flock + new Vector2(0f, -30f), 160f, 60f, 3);
    }

    private void LifeCritterSheet()
    {
        List<Image> row = [];
        foreach (CritterKind kind in new[] { CritterKind.Cormorant, CritterKind.Rooster, CritterKind.Roach })
        {
            for (int variant = 0; variant < CritterRules.Variants(kind); variant++)
            {
                for (int frame = 0; frame < CritterRules.Frames(kind); frame++)
                {
                    row.Add(CritterArt.ImageOf(CritterArt.Key(kind, variant, frame)));
                }
            }
        }

        foreach (AmbientLoopKind kind in new[] { AmbientLoopKind.FlySwarm, AmbientLoopKind.StreetMoths, AmbientLoopKind.RoofCat })
        {
            for (int frame = 0; frame < AmbientLoops.Frames(kind); frame++)
            {
                row.Add(AmbientArt.ImageOf(AmbientArt.Loop(kind, frame)));
            }
        }

        int width = row.Sum(i => i.GetWidth() + 4);
        int height = row.Max(i => i.GetHeight());
        Image sheet = Image.CreateEmpty(width, height + 4, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.35f, 0.38f, 0.42f));
        int x = 2;
        foreach (Image image in row)
        {
            sheet.BlendRect(image, new Rect2I(0, 0, image.GetWidth(), image.GetHeight()), new Vector2I(x, 2 + (height - image.GetHeight())));
            x += image.GetWidth() + 4;
        }

        sheet.Resize(sheet.GetWidth() * 5, sheet.GetHeight() * 5, Image.Interpolation.Nearest);
        sheet.SavePng($"{output}/life16_critter_sheet.png");
        GD.Print("shot life16_critter_sheet");
    }

    private void LifePeople()
    {
        NpcIdlePose[] poses = [NpcIdlePose.Eat, NpcIdlePose.Mend, NpcIdlePose.Clean, NpcIdlePose.ReadMap, NpcIdlePose.Warm];
        NpcIdleContext plain = new(false, false, false, false, false);
        LifeCheck(NpcIdleRules.Allowed(plain, 12.5f).Contains(NpcIdlePose.Eat), "nobody eats at the noon table");
        LifeCheck(!NpcIdleRules.Allowed(plain, 9f).Contains(NpcIdlePose.Eat), "somebody eats at nine in the morning");
        LifeCheck(NpcIdleRules.Allowed(plain, 23f).Contains(NpcIdlePose.Warm), "nobody rubs their hands at night");
        LifeCheck(!NpcIdleRules.Allowed(plain, 12f).Contains(NpcIdlePose.Warm), "somebody rubs their hands at noon");
        LifeCheck(NpcIdleRules.Allowed(plain, 12f).Contains(NpcIdlePose.Mend), "nobody mends by day");
        LifeCheck(NpcIdleRules.Allowed(new NpcIdleContext(false, true, false, false, false), 12f).Count(p => p == NpcIdlePose.Clean) > NpcIdleRules.Allowed(plain, 12f).Count(p => p == NpcIdlePose.Clean), "a guard does not clean the rifle more often");
        List<Image> cells = [];
        int rows = 4;
        for (int look = 0; look < rows; look++)
        {
            Texture2D[][] set = IdleArt.Build(SurvivorLook.Gallery[(look * 3) + 1]);
            foreach (NpcIdlePose pose in poses)
            {
                Texture2D[] frames = set[(int)pose];
                LifeCheck(frames.Length > 0, $"{pose} has no frames");
                foreach (Texture2D frame in frames)
                {
                    cells.Add(frame.GetImage());
                }
            }
        }

        int perRow = poses.Select(p => IdleArt.Build(SurvivorLook.Gallery[1])[(int)p].Length).Sum();
        Image first = cells[0];
        int cellW = first.GetWidth() + 2;
        int cellH = first.GetHeight() + 2;
        Image sheet = Image.CreateEmpty((perRow * cellW) + 2, (rows * cellH) + 2, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.3f, 0.34f, 0.38f));
        for (int i = 0; i < cells.Count; i++)
        {
            sheet.BlendRect(cells[i], new Rect2I(0, 0, cells[i].GetWidth(), cells[i].GetHeight()), new Vector2I(2 + ((i % perRow) * cellW), 2 + ((i / perRow) * cellH)));
        }

        sheet.Resize(sheet.GetWidth() * 3, sheet.GetHeight() * 3, Image.Interpolation.Nearest);
        sheet.SavePng($"{output}/life16_people.png");
        GD.Print("shot life16_people");
    }
}
