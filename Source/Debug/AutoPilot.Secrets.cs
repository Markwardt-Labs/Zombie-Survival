namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Visits searchable props of the streets: several kinds in the start street, the signature kind of each district street and tunnel, the search prompt, a search and a smashed vending machine, and the searched look.</summary>
    private async Task StreetLoot(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.Cycle.Set(12f);
        GD.Print($"street containers: {string.Join(", ", city.Zones.Where(z => z.IsStreetLike).Select(z => $"zone {z.Id} {z.District} {z.Kind}: {z.Containers.Count}"))}");
        ZoneInfo start = city.Zones[city.StartZone];
        GD.Print($"start street kinds: {string.Join(", ", start.Containers.GroupBy(c => c.Kind).Select(g => $"{g.Key} {g.Count()}"))}");
        List<(ZoneInfo Zone, ContainerInfo Container)> stops = [];
        foreach (ContainerKind kind in new[] { ContainerKind.Vehicle, ContainerKind.Mailbox, ContainerKind.Dumpster, ContainerKind.Vending, ContainerKind.StreetLocker })
        {
            foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street && z.District is District.Suburbs or District.Midtown))
            {
                if (zone.Containers.FirstOrDefault(c => c.Kind == kind) is { } found)
                {
                    stops.Add((zone, found));
                    break;
                }
            }
        }

        foreach ((District district, ContainerKind kind) in new[] { (District.Military, ContainerKind.MilitaryCrate), (District.Medical, ContainerKind.CrashCart), (District.Industrial, ContainerKind.Cargo), (District.OldTown, ContainerKind.Reliquary) })
        {
            ZoneInfo zone = city.Zones.First(z => z.Kind == ZoneKind.Street && z.District == district);
            stops.Add((zone, zone.Containers.First(c => c.Kind == kind)));
        }

        foreach (AccessType access in new[] { AccessType.Subway, AccessType.Sewer, AccessType.Catacomb })
        {
            ZoneInfo tunnel = city.Zones.First(z => z.Kind == ZoneKind.Tunnel && z.Access == access);
            stops.Add((tunnel, tunnel.Containers.First()));
        }

        int index = 0;
        foreach ((ZoneInfo zone, ContainerInfo container) in stops)
        {
            index++;
            string name = $"streetloot_{index:00}_{container.Kind}";
            world.Local.Health = 100f;
            world.DebugClearZone(zone.Id);
            world.DebugTeleport(zone.Id, container.UsePoint);
            await Wait(1.1);
            GD.Print($"{index}: {zone.District} {zone.Kind} zone {zone.Id} {container.Name} ({container.Kind}) at {container.UsePoint} lock={world.LockOf(zone, container)} prompt='{world.PromptText}' seconds={StreetContainers.Seconds(zone, container)}");
            Shot(name);
        }

        ZoneInfo suburbs = stops[0].Zone;
        foreach (ContainerKind kind in new[] { ContainerKind.Vending, ContainerKind.Vehicle, ContainerKind.Mailbox })
        {
            (ZoneInfo zone, ContainerInfo container) = stops.FirstOrDefault(s => s.Container.Kind == kind);
            if (container == null || world.LockOf(zone, container) != LockKind.None)
            {
                continue;
            }

            world.Local.Health = 100f;
            world.DebugClearZone(zone.Id);
            world.DebugTeleport(zone.Id, container.UsePoint);
            await Wait(0.9);
            int before = world.Local.Bag.Slots.Count(s => s != null);
            GD.Print($"search {container.Kind}: prompt='{world.PromptText}'");
            await Tap(GameInput.Interact);
            await Wait(StreetContainers.Seconds(zone, container) / 2.0);
            Shot($"streetloot_searching_{container.Kind}");
            await Wait((StreetContainers.Seconds(zone, container) / 2.0) + 0.8);
            GD.Print($"searched {container.Kind}: searched={world.IsSearched(zone.Id, container.Id)} bag slots {before} -> {world.Local.Bag.Slots.Count(s => s != null)} prompt now='{world.PromptText}'");
            Shot($"streetloot_searched_{container.Kind}");
        }

        GD.Print($"start street zone {suburbs.Id} searched containers: {suburbs.Containers.Count(c => world.IsSearched(suburbs.Id, c.Id))}");
    }

    /// <summary>Visits hidden stashes: the furniture with its hint, the prompt, the hold, the loot in the bag and the opened spot, for an ordinary building and each district kind.</summary>
    private async Task Secrets(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.Cycle.Set(12f);
        GD.Print($"secrets={world.Secrets.Count}: {string.Join(", ", world.Secrets.GroupBy(s => s.Kind).Select(g => $"{g.Key} {g.Count()}"))}");
        List<SecretPlan> picks = [];
        foreach (SecretKind kind in Enum.GetValues<SecretKind>())
        {
            if (world.Secrets.FirstOrDefault(s => s.Kind == kind) is { } plan)
            {
                picks.Add(plan);
            }
        }

        SaveSecretArt(picks, city);
        int index = 0;
        foreach (SecretPlan plan in picks)
        {
            index++;
            ZoneInfo room = city.Zones[plan.Zone];
            PlacedProp prop = room.Props[plan.PropIndex];
            GD.Print($"{index}: {plan.Kind} building {plan.Building} {city.Buildings[plan.Building].Type} {plan.District} prop {prop.Def.Id} at ({prop.X}, {prop.FootY}) use {plan.Use}");
            world.Local.Health = 100f;
            world.DebugClearZombies(plan.Building);
            world.DebugTeleport(plan.Zone, plan.Use + new Vector2(index == 1 ? -80f : 70f, 4f));
            await Wait(1.0);
            string name = $"secret_{index:00}_{plan.Kind}";
            Shot($"{name}_hint");
            world.DebugTeleport(plan.Zone, plan.Use);
            await Wait(0.7);
            GD.Print($"prompt='{world.PromptText}'");
            Shot($"{name}_prompt");
            int before = world.Local.Bag.Slots.Count(s => s != null);
            await Tap(GameInput.Interact);
            await Wait(2.0);
            Shot($"{name}_holding");
            await Wait(2.4);
            GD.Print($"found={world.IsSecretFound(plan.Building)} bag slots {before} -> {world.Local.Bag.Slots.Count(s => s != null)} prompt now='{world.PromptText}' items={string.Join(",", world.Local.Bag.Slots.Where(s => s != null).Select(s => $"{s!.Id}x{s.Count}"))}");
            Shot($"{name}_found");
            world.DebugTeleport(plan.Zone, plan.Use + new Vector2(index == 1 ? -80f : 70f, 4f));
            await Wait(0.8);
            Shot($"{name}_after");
        }
    }

    private void SaveSecretArt(List<SecretPlan> picks, CityMap city)
    {
        foreach (SecretPlan plan in picks)
        {
            PlacedProp prop = city.Zones[plan.Zone].Props[plan.PropIndex];
            PixelCanvas baseArt = InteriorArt.Prop(prop.Def.Id, RoomLooks.Of(city.Zones[plan.Zone], prop));
            int w = prop.Def.Width;
            int h = prop.Def.Height;
            PixelCanvas sheet = new((w * 2) + 4, h);
            for (int state = 0; state < 2; state++)
            {
                PixelCanvas overlay = state == 0 ? new PixelCanvas(w, h) : SecretArt.Paint(prop.Def, RoomLooks.Of(city.Zones[plan.Zone], prop), plan.Kind);
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        sheet.Put((state * (w + 4)) + x, y, new Color(0.35f, 0.33f, 0.4f));
                        Color below = baseArt.Get(x, y);
                        Color over = overlay.Get(x, y);
                        sheet.Set((state * (w + 4)) + x, y, below);
                        sheet.Set((state * (w + 4)) + x, y, over);
                    }
                }
            }

            Image big = sheet.Image;
            big.Resize(sheet.Width * 6, sheet.Height * 6, Image.Interpolation.Nearest);
            big.SavePng($"{output}/secretart_{plan.Kind}_{prop.Def.Id}.png");
        }
    }
}
