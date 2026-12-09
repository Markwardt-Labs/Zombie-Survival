namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Round sixteen base, craft, vehicle and weather shots. `--part=sheet|wear|craft|ride|puddle`: `sheet` a contact sheet `b16_sheet.png` of the worn, tiered and roof looks of the base props; `wear` the manor workshop and yard at day 1 and day 30 and a building roof base `b16_wear_*.png`; `craft` a bench and a kitchen recipe made, in work and laid out `b16_craft_*.png`; `ride` a car at night with its headlights and tyre tracks in rain `b16_ride_*.png`; `puddle` a wet street at night with lamp reflections `b16_puddle.png`. Prints `BASE16 FAIL` lines.</summary>
    private async Task Base16(GameWorld world)
    {
        string part = arguments.GetValueOrDefault("part", "all");
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = !arguments.ContainsKey("dim");
        world.DebugMuteStory();
        world.Lighting.Cycle.Set(12f);
        if (part is "all" or "sheet")
        {
            Base16Sheet();
        }

        if (part is "all" or "wear")
        {
            await Base16Wear(world);
        }

        if (part is "all" or "craft")
        {
            await Base16Craft(world);
        }

        if (part is "all" or "ride")
        {
            await Base16Ride(world);
        }

        if (part is "all" or "puddle")
        {
            await Base16Puddle(world);
        }

        GD.Print("base16 done");
    }

    private void Base16Sheet()
    {
        (BaseProp Prop, int Variant, int Stages)[] rows =
        [
            (BaseProp.Workbench, 0, 9), (BaseProp.Stove, 0, 3), (BaseProp.Forge, 0, 3), (BaseProp.Armory, 0, 3), (BaseProp.ToolWall, 0, 3), (BaseProp.Generator, 0, 3),
            (BaseProp.Planters, 0, 8), (BaseProp.Planters, 1, 8), (BaseProp.PotatoBed, 1, 4), (BaseProp.RainBarrel, 0, 4), (BaseProp.RainBarrel, 1, 4), (BaseProp.Palisade, 0, 1), (BaseProp.Palisade, 1, 1),
        ];
        int scale = 3;
        int cell = 90;
        Image sheet = Image.CreateEmpty(cell * 9 * scale, rows.Length * 66 * scale, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.22f, 0.24f, 0.26f));
        for (int row = 0; row < rows.Length; row++)
        {
            for (int stage = 0; stage < rows[row].Stages; stage++)
            {
                Image tile = BasePropArt.Get(rows[row].Prop, rows[row].Variant, stage).GetImage();
                tile.Convert(Image.Format.Rgba8);
                tile.Resize(tile.GetWidth() * scale, tile.GetHeight() * scale, Image.Interpolation.Nearest);
                sheet.BlendRect(tile, new Rect2I(Vector2I.Zero, tile.GetSize()), new Vector2I(stage * cell * scale, ((row * 66) + 66 - (tile.GetHeight() / scale)) * scale));
            }
        }

        sheet.SavePng($"{output}/b16_sheet.png");
        GD.Print("shot b16_sheet");
    }

    private async Task Base16Wear(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo manor = city.Buildings[city.Manor.BuildingId];
        world.Manor.Deposit("beans", 40);
        world.Manor.Deposit("planks", 30);
        world.Manor.Deposit("scrap", 20);
        world.DebugCampaign(c => c.SetBase(manor.Id));
        string[] ids =
        [
            BaseProjects.Kitchen, BaseProjects.Workbench, BaseProjects.Forge, BaseProjects.Foundry, BaseProjects.Armory, BaseProjects.ToolWall, BaseProjects.Generator,
            BaseProjects.Garden, BaseProjects.RainCollector, BaseProjects.ElectricFence, BaseProjects.Floodlights, BaseProjects.Turret, BaseProjects.RadioRoom, BaseProjects.Laboratory,
        ];
        world.DebugCampaign(c =>
        {
            foreach (string id in ids)
            {
                c.AddProject(id);
            }
        });
        await Wait(1.2);
        foreach ((int nights, string label) in new[] { (0, "d1"), (30, "d30") })
        {
            world.Progress.Nights = nights;
            await Wait(0.6);
            foreach (BaseProp prop in new[] { BaseProp.Workbench, BaseProp.Stove, BaseProp.Forge, BaseProp.Armory, BaseProp.Generator, BaseProp.ToolWall })
            {
                BaseSpot? spot = world.BaseSpots.FirstOrDefault(s => s.Prop == prop);
                if (spot == null)
                {
                    GD.Print($"BASE16 note {prop} not placed");
                    continue;
                }

                world.DebugTeleport(spot.Zone, new Vector2(spot.Foot.X, spot.Foot.Y + 60f));
                await Wait(0.7);
                world.EndTalk(null);
                Shot($"b16_wear_{label}_{prop}");
            }

            BaseSpot? garden = world.BaseSpots.FirstOrDefault(s => s.Prop == BaseProp.Planters);
            if (garden != null)
            {
                world.DebugTeleport(garden.Zone, new Vector2(garden.Foot.X, garden.Foot.Y + 70f));
                await Wait(0.7);
                world.EndTalk(null);
                Shot($"b16_wear_{label}_yard");
            }
        }

        world.Progress.Nights = 0;
        BuildingInfo? building = city.Buildings.Where(b => !b.IsManor && b.Rooms.Count >= 2 && b.HasRoof && b.FrontGate >= 0).OrderByDescending(b => b.Rooms.Count).FirstOrDefault();
        if (building == null)
        {
            return;
        }

        world.DebugCampaign(c => c.SetBase(building.Id));
        await Wait(0.8);
        string[] roofIds = [BaseProjects.Garden, BaseProjects.RainCollector, BaseProjects.Palisade, BaseProjects.PotatoBed, BaseProjects.RainNetwork, BaseProjects.Generator];
        world.DebugCampaign(c =>
        {
            foreach (string id in roofIds)
            {
                c.AddProject(id);
            }
        });
        await Wait(1.2);
        ZoneInfo roof = city.Zones[building.Roof];
        GD.Print($"BASE16 roof props {string.Join(",", world.BaseSpots.Where(s => s.Zone == roof.Id).Select(s => $"{s.Prop}:{s.Variant}"))}");
        world.DebugTeleport(roof.Id, roof.Floor.GetCenter());
        await Wait(0.8);
        world.EndTalk(null);
        Shot("b16_wear_roof");
    }

    private async Task Base16Craft(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo manor = city.Buildings[city.Manor.BuildingId];
        world.DebugCampaign(c => c.SetBase(manor.Id));
        world.DebugCampaign(c =>
        {
            c.AddProject(BaseProjects.Workbench);
            c.AddProject(BaseProjects.Kitchen);
            c.AddProject(BaseProjects.Purifier);
        });
        await Wait(1.2);
        foreach ((string station, string label) in new[] { (BaseProjects.Workbench, "bench"), (BaseProjects.Kitchen, "kitchen"), (BaseProjects.Purifier, "purifier") })
        {
            Recipe? recipe = Recipes.All.FirstOrDefault(r => r.Station == station && r.Engineers == 0 && r.Source == null);
            BaseSpot? spot = world.BaseSpots.FirstOrDefault(s => s.Project == station);
            if (recipe == null || spot == null)
            {
                GD.Print($"BASE16 FAIL craft {label}: recipe {recipe?.Output} spot {spot?.Prop}");
                continue;
            }

            world.DebugTeleport(spot.Zone, new Vector2(spot.Foot.X, spot.Foot.Y + 50f));
            await Wait(0.7);
            foreach (KeyValuePair<string, int> input in recipe.Inputs)
            {
                world.Local.Bag.Add(input.Key, input.Value);
            }

            world.EndTalk(null);
            world.Craft(recipe.Output);
            GD.Print($"BASE16 craft {label}: {recipe.Output} blocker {world.CraftBlocker(recipe)}");
            await Wait(0.35);
            Shot($"b16_craft_{label}_work");
            await Wait(1.2);
            Shot($"b16_craft_{label}_done");
            await Wait(CraftWork.LaidSeconds);
        }
    }

    private async Task Base16Ride(GameWorld world)
    {
        CityMap city = world.City;
        world.DebugCampaign(c =>
        {
            c.AddProject(BaseProjects.VehicleBay);
        });
        world.Local.Bag.Add("fuel", 2);
        ZoneInfo? street = city.Zones.Where(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0 && world.RideAt(z.Id) == RideKind.Car).OrderBy(z => z.Blockers.Count / (float)z.Width).FirstOrDefault();
        if (street == null)
        {
            GD.Print("BASE16 FAIL ride: no street gives a car");
            return;
        }

        world.DebugClearZone(street.Id);
        world.Lighting.Cycle.Set(19.5f);
        world.ForceEvent(WorldEventKind.Storm);
        await Wait(6.0);
        world.DebugHeal();
        float x = street.Width * 0.4f;
        for (int i = 0; i < 70; i++)
        {
            x += 6f;
            world.DebugTeleport(street.Id, new Vector2(x, CityMap.LaneY + 14f));
            await Wait(0.05);
        }

        GD.Print($"BASE16 ride {world.Local.Ride} tracks {world.Trail?.Count ?? -1}");
        if (world.Local.Ride != RideKind.Car || (world.Trail?.Count ?? 0) == 0)
        {
            GD.Print("BASE16 FAIL ride: no car under the driver or no tracks laid");
        }

        world.EndTalk(null);
        Shot("b16_ride_night");
        world.Lighting.Cycle.Set(12f);
        await Wait(1.5);
        Shot("b16_ride_day");
        world.DebugCampaign(c => c.AddProject(BaseProjects.VehicleUpgrade));
        world.Lighting.Cycle.Set(23f);
        await Wait(0.5);
        Shot("b16_ride_upgraded");
    }

    private async Task Base16Puddle(GameWorld world)
    {
        CityMap city = world.City;
        ZoneInfo? street = city.Zones.Where(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0).OrderByDescending(z => LampPlan.Burning(z).Count).FirstOrDefault();
        if (street == null)
        {
            return;
        }

        IReadOnlyList<LampGlow> lamps = LampPlan.Burning(street);
        List<float> spots = [];
        foreach (LampGlow lamp in lamps)
        {
            (int first, int last) = StreetChunking.Visible(lamp.Position.X, street.Width);
            for (int index = first; index <= last && spots.Count < 3; index++)
            {
                (float x0, float x1) = StreetChunking.Span(index, street.Width);
                RainPuddle? near = AmbientPlan.Puddles(world.City.Seed, street, index, x0, x1).Where(p => Math.Abs(p.Position.X - lamp.Position.X) < 60f).FirstOrDefault();
                if (near != null)
                {
                    spots.Add((near.Position.X + lamp.Position.X) / 2f);
                }
            }
        }

        GD.Print($"BASE16 puddles near lamps: {spots.Count} of {lamps.Count} lamps");
        if (spots.Count == 0)
        {
            GD.Print("BASE16 FAIL puddle: no puddle near a lit lamp");
        }

        world.DebugClearZone(street.Id);
        world.Lighting.Cycle.Set(22f);
        world.ForceEvent(WorldEventKind.Storm);
        for (int i = 0; i < spots.Count; i++)
        {
            world.DebugTeleport(street.Id, new Vector2(spots[i], CityMap.LaneY));
            await Wait(i == 0 ? 8.0 : 1.0);
            world.DebugHeal();
            world.EndTalk(null);
            Shot($"b16_puddle_{i}");
        }
    }
}
