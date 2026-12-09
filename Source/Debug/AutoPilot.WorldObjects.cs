namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private int worldObjectFails;

    private void WorldCheck(bool ok, string text)
    {
        if (!ok)
        {
            worldObjectFails++;
            GD.Print($"WORLDOBJECTS FAIL {text}");
        }
    }

    /// <summary>Shows the states of world objects: opened and locked containers (rooms and streets), the safe door, the safehouse cache, the moved secret piece, picked plants and the filling rain barrel, the barter goods on the stall counter, the pay crates at the contract board and the bright moon. `--part=containers,street,safe,cache,secret,forage,trade,board,moon`; each part writes a contact sheet `wo_*.png` of before and after crops.</summary>
    private async Task WorldObjects(GameWorld world)
    {
        HashSet<string> parts = [.. arguments.GetValueOrDefault("part", "containers,street,safe,cache,secret,forage,trade,board,moon").Split(',')];
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = true;
        world.Lighting.Cycle.Set(12f);
        world.DebugMuteStory();
        world.DebugHeal();
        await Wait(0.4);
        if (parts.Contains("containers"))
        {
            await WorldRooms(world);
        }

        if (parts.Contains("street"))
        {
            await WorldStreet(world);
        }

        if (parts.Contains("safe"))
        {
            await WorldSafe(world);
        }

        if (parts.Contains("cache"))
        {
            await WorldCache(world);
        }

        if (parts.Contains("secret"))
        {
            await WorldSecret(world);
        }

        if (parts.Contains("forage"))
        {
            await WorldForage(world);
        }

        if (parts.Contains("trade"))
        {
            await WorldTrade(world);
        }

        if (parts.Contains("board"))
        {
            await WorldBoard(world);
        }

        if (parts.Contains("moon"))
        {
            await WorldMoon(world);
        }

        GD.Print($"worldobjects: {(worldObjectFails == 0 ? "ok" : $"{worldObjectFails} FAIL")}");
    }

    private Image CropImage(GameWorld world, Vector2 at, float halfWidth, float halfHeight, int zoom)
    {
        Image frame = GetViewport().GetTexture().GetImage();
        float scale = frame.GetWidth() / 640f;
        Vector2 center = (at - world.DebugCameraCenter + new Vector2(320f, 180f)) * scale;
        int width = (int)(halfWidth * 2f * scale);
        int height = (int)(halfHeight * 2f * scale);
        Rect2I rect = new((int)Math.Clamp(center.X - (width / 2f), 0f, frame.GetWidth() - width), (int)Math.Clamp(center.Y - (height / 2f), 0f, frame.GetHeight() - height), width, height);
        Image piece = frame.GetRegion(rect);
        piece.Resize(piece.GetWidth() * zoom / 2, piece.GetHeight() * zoom / 2, Image.Interpolation.Nearest);
        return piece;
    }

    // Lays crops in rows of `columns` on one image, with a dark gap, and saves it.
    private void WorldSheet(string name, List<Image> crops, int columns)
    {
        if (crops.Count == 0)
        {
            return;
        }

        int cellW = crops.Max(i => i.GetWidth()) + 4;
        int cellH = crops.Max(i => i.GetHeight()) + 4;
        int rows = (crops.Count + columns - 1) / columns;
        Image sheet = Image.CreateEmpty(cellW * Math.Min(columns, crops.Count), cellH * rows, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.08f, 0.08f, 0.1f));
        for (int i = 0; i < crops.Count; i++)
        {
            sheet.BlitRect(crops[i], new Rect2I(Vector2I.Zero, crops[i].GetSize()), new Vector2I((i % columns) * cellW, (i / columns) * cellH));
        }

        sheet.SavePng($"{output}/{name}.png");
        GD.Print($"shot {name} ({crops.Count} crops)");
    }

    private async Task WorldRooms(GameWorld world)
    {
        List<(ZoneInfo Zone, ContainerInfo Box)> picks = [];
        HashSet<string> seen = [];
        foreach (ZoneInfo zone in world.City.Zones.Where(z => z.IsRoom && !world.City.Buildings[z.BuildingId].IsManor && !world.IsPlaceBuilding(z.BuildingId)))
        {
            foreach (ContainerInfo box in zone.Containers)
            {
                PlacedProp prop = zone.Props[box.PropIndex];
                bool locked = world.LockOf(zone, box) == LockKind.Pick;
                string kind = $"{box.Kind}{(locked ? "L" : string.Empty)}";
                if (prop.Def.Placement != PropPlacement.Wall && box.Kind != ContainerKind.Safe && prop.Def.Id != SafehouseRules.CacheProp && seen.Add(kind) && picks.Count < 15)
                {
                    picks.Add((zone, box));
                }
            }
        }

        GD.Print($"worldobjects: {picks.Count} room containers: {string.Join(",", picks.Select(p => p.Box.Kind))}");
        List<Image> crops = [];
        foreach ((ZoneInfo zone, ContainerInfo box) in picks)
        {
            PlacedProp prop = zone.Props[box.PropIndex];
            world.DebugTeleport(zone.Id, prop.UsePoint);
            await Wait(0.5);
            ZoneView view = world.DebugLocalView;
            LockKind lockKind = world.LockOf(zone, box);
            int before = view.ContainerLookKey(box.Id);
            Vector2 center = new(prop.X, prop.FootY - (prop.Def.Height / 2f));
            crops.Add(CropImage(world, center, 40f, 32f, 4));
            world.DebugSearchFor(world.Local.PeerId, zone.Id, box.Id);
            world.RefreshContainerLooks();
            await Wait(0.3);
            int after = view.ContainerLookKey(box.Id);
            crops.Add(CropImage(world, center, 40f, 32f, 4));
            WorldCheck(before >= 0 && (before & 1) == 0, $"{box.Kind} {prop.Def.Id} unsearched key {before}");
            WorldCheck(after >= 0 && (after & 1) == 1, $"{box.Kind} {prop.Def.Id} searched key {after}");
            WorldCheck(lockKind != LockKind.Pick || (before >> 1 & 3) == (int)PadlockState.Shut, $"{box.Kind} locked shows a padlock ({before})");
            WorldCheck(lockKind != LockKind.Pick || (after >> 1 & 3) == (int)PadlockState.Open, $"{box.Kind} picked shows an open padlock ({after})");
        }

        WorldSheet("wo_containers", crops, 4);
    }

    private async Task WorldStreet(GameWorld world)
    {
        List<(ZoneInfo Zone, ContainerInfo Box, StreetProp Prop)> picks = [];
        HashSet<string> seen = [];
        foreach (ZoneInfo zone in world.City.Zones.Where(z => z.IsStreetLike || z.IsRoof))
        {
            foreach (ContainerInfo box in zone.Containers)
            {
                StreetProp prop = StreetContainers.PropOf(zone, box);
                if (seen.Add(prop.Id) && picks.Count < 16)
                {
                    picks.Add((zone, box, prop));
                }
            }
        }

        GD.Print($"worldobjects: {picks.Count} street containers: {string.Join(",", picks.Select(p => p.Prop.Id))}");
        List<Image> crops = [];
        foreach ((ZoneInfo zone, ContainerInfo box, StreetProp prop) in picks)
        {
            world.DebugClearZone(zone.Id);
            world.DebugTeleport(zone.Id, box.UsePoint);
            await Wait(0.9);
            ZoneView view = world.DebugLocalView;
            int before = view.ContainerLookKey(box.Id);
            Vector2 center = prop.Position + new Vector2(0f, -22f);
            crops.Add(CropImage(world, center, 45f, 34f, 4));
            world.DebugSearchFor(world.Local.PeerId, zone.Id, box.Id);
            world.RefreshContainerLooks();
            await Wait(0.3);
            int after = view.ContainerLookKey(box.Id);
            crops.Add(CropImage(world, center, 45f, 34f, 4));
            WorldCheck(before >= 0 && (before & 1) == 0, $"street {prop.Id} unsearched key {before}");
            WorldCheck(after >= 0 && (after & 1) == 1, $"street {prop.Id} searched key {after}");
        }

        WorldSheet("wo_street", crops, 4);
    }

    private async Task WorldSafe(GameWorld world)
    {
        List<Image> crops = [];
        foreach ((ZoneInfo zone, ContainerInfo box) in world.City.Zones.Where(z => z.IsRoom).SelectMany(z => z.Containers.Where(c => c.Kind == ContainerKind.Safe).Select(c => (z, c))).Take(3))
        {
            PlacedProp prop = zone.Props[box.PropIndex];
            world.DebugTeleport(zone.Id, prop.UsePoint);
            await Wait(0.5);
            ZoneView view = world.DebugLocalView;
            Vector2 center = new(prop.X, prop.FootY - (prop.Def.Height / 2f));
            int before = view.ContainerLookKey(box.Id);
            crops.Add(CropImage(world, center, 40f, 32f, 4));
            world.DebugSearchFor(world.Local.PeerId, zone.Id, box.Id);
            world.RefreshContainerLooks();
            await Wait(0.3);
            crops.Add(CropImage(world, center, 40f, 32f, 4));
            WorldCheck((before & 1) == 0 && (view.ContainerLookKey(box.Id) & 1) == 1, $"safe door opens after the key (before {before}, after {view.ContainerLookKey(box.Id)})");
        }

        WorldCheck(crops.Count > 0, "a safe exists in some room");
        WorldSheet("wo_safe", crops, 4);
    }

    private async Task WorldCache(GameWorld world)
    {
        List<Image> crops = [];
        foreach (SafehousePlan plan in world.Safehouses.Take(2))
        {
            ZoneInfo zone = world.City.Zones[plan.Zone];
            ContainerInfo box = zone.Containers.First(c => c.Id == plan.Container);
            world.DebugTeleport(zone.Id, plan.Cache + new Vector2(0f, 10f));
            await Wait(0.5);
            ZoneView view = world.DebugLocalView;
            Vector2 center = plan.Cache + new Vector2(0f, -14f);
            int before = view.ContainerLookKey(box.Id);
            crops.Add(CropImage(world, center, 40f, 32f, 4));
            world.DebugSearchFor(world.Local.PeerId, zone.Id, box.Id);
            world.RefreshContainerLooks();
            await Wait(0.3);
            crops.Add(CropImage(world, center, 40f, 32f, 4));
            WorldCheck((before & 8) == 8 && (view.ContainerLookKey(box.Id) & 8) == 0, $"cache full then empty (before {before}, after {view.ContainerLookKey(box.Id)})");
        }

        WorldCheck(crops.Count > 0, "a safehouse exists");
        WorldSheet("wo_cache", crops, 4);
    }

    private async Task WorldSecret(GameWorld world)
    {
        List<Image> crops = [];
        foreach (SecretPlan plan in world.Secrets.GroupBy(s => s.Kind).Select(g => g.First()).Take(4))
        {
            ZoneInfo zone = world.City.Zones[plan.Zone];
            PlacedProp prop = zone.Props[plan.PropIndex];
            world.DebugTeleport(zone.Id, prop.UsePoint);
            await Wait(0.5);
            ZoneView view = world.DebugLocalView;
            Vector2 center = new(prop.X, prop.FootY - (prop.Def.Height / 2f));
            crops.Add(CropImage(world, center, 45f, 34f, 4));
            WorldCheck(!view.SecretMoved, $"{plan.Kind} piece stays put before the find");
            world.DebugFindSecret(world.Local.PeerId, plan.Building);
            world.RefreshContainerLooks();
            await Wait(0.4);
            crops.Add(CropImage(world, center, 45f, 34f, 4));
            WorldCheck(view.SecretMoved, $"{plan.Kind} piece is moved after the find");
        }

        WorldCheck(crops.Count > 0, "a secret exists");
        WorldSheet("wo_secret", crops, 4);
    }

    private async Task WorldForage(GameWorld world)
    {
        List<Image> crops = [];
        foreach (PlantKind kind in Enum.GetValues<PlantKind>())
        {
            ForageSite? plant = world.ForageSites.FirstOrDefault(s => s.Kind == ForageKind.Plant && s.Plant == kind);
            if (plant == null)
            {
                continue;
            }

            world.DebugClearZone(plant.Zone);
            world.DebugTeleport(plant.Zone, plant.Position + new Vector2(0f, 8f));
            await Wait(1.3);
            Vector2 center = plant.Position + new Vector2(0f, -16f);
            crops.Add(CropImage(world, center, 32f, 26f, 4));
            world.Forage.Pick(plant.Id, world.PlayedSeconds);
            await Wait(1.3);
            crops.Add(CropImage(world, center, 32f, 26f, 4));
            WorldCheck(ForageLook.PlantPicked(world.Forage, plant.Id, world.PlayedSeconds), $"{kind} shows picked");
        }

        ForageSite? barrel = world.ForageSites.FirstOrDefault(s => s.Kind == ForageKind.Barrel);
        if (barrel != null)
        {
            world.DebugClearZone(barrel.Zone);
            world.DebugTeleport(barrel.Zone, barrel.Position + new Vector2(24f, 8f));
            for (int units = 0; units <= ForageRules.BarrelCapacity; units++)
            {
                world.Forage.SetWater(barrel.Id, units);
                await Wait(1.3);
                crops.Add(CropImage(world, barrel.Position + new Vector2(0f, -16f), 32f, 26f, 4));
            }
        }

        WorldSheet("wo_forage", crops, 4);
    }

    private async Task WorldTrade(GameWorld world)
    {
        world.DebugTeleport(0, new Vector2(900f, CityMap.BaseY + 60f));
        world.DebugTrader(0, 900f);
        await Wait(1.5);
        TradeVisit visit = world.Trader!;
        List<Image> crops = [];
        Vector2 stall = visit.Position + new Vector2(0f, -30f);
        crops.Add(CropImage(world, stall, 70f, 46f, 4));
        int index = visit.Offers.FindIndex(o => o.Stock > 0);
        visit.LastOffer = index;
        visit.Deals++;
        await Wait(2.6);
        crops.Add(CropImage(world, stall, 70f, 46f, 4));
        WorldSheet("wo_barter", crops, 2);
        WorldCheck(visit.Deals == 1 && index >= 0, "the trader made a deal to show");
    }

    private async Task WorldBoard(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo home = city.Buildings[city.Sources[SourceKind.Food]];
        ZoneInfo room = city.Zones[home.Rooms[0]];
        world.DebugTeleport(room.Id, room.Floor.GetCenter());
        await Wait(0.4);
        world.DebugBaseWithBoard();
        await Wait(0.6);
        (int Zone, float X)? board = world.DebugBoardSpot();
        WorldCheck(board != null, "the base has a board");
        if (board == null)
        {
            return;
        }

        world.DebugTeleport(board.Value.Zone, new Vector2(board.Value.X - 30f, room.Floor.Position.Y + 26f));
        List<Image> crops = [];
        Vector2 at = new(board.Value.X, room.Floor.Position.Y - 6f);
        foreach (int paid in new[] { 0, 1, 3 })
        {
            world.Contracts.Load(world.Contracts.ToData() with { Completed = paid });
            await Wait(0.8);
            crops.Add(CropImage(world, at, 50f, 34f, 4));
        }

        WorldSheet("wo_board", crops, 3);
    }

    private async Task WorldMoon(GameWorld world)
    {
        world.Lighting.Cycle.Set(23f);
        world.DebugTeleport(0, new Vector2(900f, CityMap.BaseY + 60f));
        await Wait(1.0);
        Shot("wo_moon_plain");
        world.DebugHoldEvent(WorldEventKind.BrightMoon);
        await Wait(5.5);
        WorldCheck(world.Lighting.Moon > 0.9f, $"the bright moon event lights the moon ({world.Lighting.Moon:0.00})");
        foreach (District district in Enum.GetValues<District>().Take(4))
        {
            ZoneInfo street = world.City.Zones.FirstOrDefault(z => z.Kind == ZoneKind.Street && z.District == district && z.Id != world.City.Manor.StreetZone) ?? world.City.Zones[0];
            world.DebugClearZone(street.Id);
            world.DebugTeleport(street.Id, new Vector2(900f, CityMap.BaseY + 60f));
            await Wait(1.2);
            Shot($"wo_moon_bright_{district}");
        }

        world.DebugHoldEvent(WorldEventKind.None);
    }
}
