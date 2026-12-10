namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static readonly string[] variety18Vehicles = ["car_sedan", "car_van", "truck", "car_wreck"];

    private static readonly string[] variety18Street = ["graffiti_wall", "billboard_ads", "mural_wall", "maple_tree", "willow_tree", "flowering_bush", "pine_pair", "birch_clump", "trash_can", "dumpster", "mailbox", "news_box"];

    private static readonly string[] variety18Wall = ["picture", "poster", "calendar"];

    /// <summary>Writes the contact sheets of the things that repeated most (--auto=variety18): the looks of the common vehicles, a crowd of walkers per district chosen as the game chooses them, graffiti, trees and bins, and wall decor.</summary>
    private void Variety18Sheets()
    {
        List<(string Label, List<Image> Images)> items = [];
        foreach (string id in variety18Vehicles)
        {
            foreach (int[] row in Enumerable.Range(0, StreetArt.Variants(id)).Chunk(6))
            {
                items.Add(($"{id} {row[0]}", row.Select(v => ArtLibrary.StreetProp(id, v).GetImage()).ToList()));
            }
        }

        Variety18Sheet("v18vehicles", items);
        items = [];
        foreach (District district in Enum.GetValues<District>())
        {
            items.Add(($"{district}", [.. variety18Vehicles.Where(StreetLivery.Has).SelectMany(id => Enumerable.Range(0, StreetLivery.PerDistrict).Select(sub => StreetArt.Prop(id, StreetLivery.Of(district, sub)).Image))]));
        }

        Variety18Sheet("v18liveries", items);
        items = [];
        foreach (District district in new[] { District.Suburbs, District.Midtown, District.Medical, District.Military })
        {
            List<Image> crowd = [];
            for (int id = 100; id < 120; id++)
            {
                int outfit = ZombieOutfits.Roll(district, ZombieKind.Walker, SeededRandom.From(id, 41).Float());
                crowd.Add(ArtLibrary.Zombie(ZombieKind.Walker, ZombieOutfits.Variant(outfit, SeededRandom.From(id, 4).Int(0, 5)), ZombieOutfits.StyleOf(id, ZombieKind.Walker)).Idle[0].GetImage());
            }

            items.Add(($"{district}", crowd));
        }

        Variety18Sheet("v18crowd", items);
        ulong started = Time.GetTicksUsec();
        for (int look = 0; look < 5; look++)
        {
            FigureSheet.Paint(ZombieOutfits.Restyle(FigureLook.RandomZombie(FigureKind.Walker, (look * 977) + 13), 0, 1), FigureWeapon.None);
        }

        GD.Print($"variety18: a zombie sheet paints in {(Time.GetTicksUsec() - started) / 5000.0:0} ms");
        items = [.. variety18Street.Select(id => (id, Enumerable.Range(0, StreetArt.Variants(id)).Select(v => ArtLibrary.StreetProp(id, v).GetImage()).ToList()))];
        Variety18Sheet("v18street", items);
        items = [.. variety18Wall.Select(id => (id, Enumerable.Range(0, 8).Select(v => ArtLibrary.Prop(PropCatalog.Get(id), v).GetImage()).ToList()))];
        Variety18Sheet("v18wall", items);
    }

    /// <summary>In the running game (--part=game): a crowd of the dead beside the parked vehicles on a street of each district, then rooms with the further wall decor designs.</summary>
    private async Task Variety18Game(GameWorld world)
    {
        if (arguments.GetValueOrDefault("part") == "clutter")
        {
            await Variety18Clutter(world);
            return;
        }

        CityMap city = world.City;
        world.Hud.Visible = false;
        world.Lighting.Cycle.Set(12f);
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = true;
        foreach (District district in Enum.GetValues<District>())
        {
            ZoneInfo? street = city.Zones.FirstOrDefault(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0 && z.District == district);
            if (street is null)
            {
                GD.Print($"variety18: no street in {district}");
                continue;
            }

            // The stretch with the most vehicles that can wear a livery.
            float x = street.StreetProps.Where(p => StreetLivery.Has(p.Id) && p.Position.X > 360f && p.Position.X < street.Width - 360f).Select(p => p.Position.X)
                .OrderByDescending(at => street.StreetProps.Count(p => StreetLivery.Has(p.Id) && Math.Abs(p.Position.X - at) < 280f)).DefaultIfEmpty(street.Width * 0.5f).First();
            world.DebugClearZone(street.Id);
            world.DebugTeleport(street.Id, new Vector2(x, CityMap.LaneY + 6f));
            await Wait(0.4);
            for (int i = 0; i < 12; i++)
            {
                float offset = (i % 2 == 0 ? 1f : -1f) * (60f + ((i / 2) * 36f));
                ZombieActor zombie = world.SpawnZombie(ZombieKind.Walker, street.Id, new Vector2(x + offset, CityMap.LaneY - 18f + ((i % 3) * 16f)));
                zombie.Aggro = false;
            }

            await Wait(0.9);
            Shot($"v18_street_{district}");
            world.DebugClearZone(street.Id);
        }

        HashSet<string> seen = [];
        foreach (ZoneInfo room in city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor))
        {
            PlacedProp? decor = room.Props.FirstOrDefault(p => variety18Wall.Contains(p.Def.Id) && p.Seed % InteriorArt.Variants(p.Def.Id) != 0 && !seen.Contains($"{p.Def.Id}{p.Seed % InteriorArt.Variants(p.Def.Id)}"));
            if (decor is null)
            {
                continue;
            }

            seen.Add($"{decor.Def.Id}{decor.Seed % InteriorArt.Variants(decor.Def.Id)}");
            world.DebugClearZombies(room.BuildingId);
            world.DebugHeal();
            Vector2 spot = OpenSpot(room, new Vector2(decor.X, room.Floor.Position.Y + 40f));
            await TourShot(world, room.Id, spot, $"v18_room_{decor.Def.Id}_{decor.Seed % InteriorArt.Variants(decor.Def.Id)}", 0.7);
            if (seen.Count >= 6)
            {
                break;
            }
        }
    }

    private static readonly string[] variety18Greenery = ["maple_tree", "willow_tree", "flowering_bush", "pine_pair", "hedge_row", "planter", "planter_wall", "cafe_rail", "flower_pots", "fishing_net"];

    private static readonly string[] variety18Repainted = ["barrels", "tarp_pile", "bean_bag", "chaise", "pouf_pair", "sump_pump", "dish_rack", "rifle_rack_wall", "breakfast_nook", "dough_mixer"];

    /// <summary>Further shapes of the commonest room clutter and the leafy greenery (--part=clutter): sheets <c>v18clutter_N.png</c> and <c>v18green.png</c>, then in the running game rooms and streets that hold them, by day and by night.</summary>
    private async Task Variety18Clutter(GameWorld world)
    {
        string[] ids = [.. ClutterVariety.Ids, .. variety18Repainted];
        int page = 0;
        foreach (string[] group in ids.Chunk(10))
        {
            Variety18Sheet($"v18clutter_{page++}", [.. group.Select(id => (id, Enumerable.Range(0, InteriorArt.Variants(id)).Select(v => ArtLibrary.Prop(PropCatalog.Get(id), v).GetImage()).ToList()))]);
        }

        Variety18Sheet("v18green", [.. variety18Greenery.Select(id => (id, Enumerable.Range(0, StreetArt.Variants(id)).Select(v => ArtLibrary.StreetProp(id, v).GetImage()).ToList()))]);

        CityMap city = world.City;
        world.Hud.Visible = false;
        world.Lighting.DebugFreezeClock = true;
        HashSet<(string, int)> wanted = [];
        foreach (PlacedProp prop in city.Zones.SelectMany(z => z.Props))
        {
            if ((ClutterVariety.Has(prop.Def.Id) && prop.Seed % InteriorArt.Variants(prop.Def.Id) >= ClutterVariety.First) || variety18Repainted.Contains(prop.Def.Id))
            {
                wanted.Add((prop.Def.Id, prop.Seed % InteriorArt.Variants(prop.Def.Id)));
            }
        }

        List<ZoneInfo> rooms = [.. city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor)];
        for (int index = 0; index < 10 && wanted.Count > 0; index++)
        {
            // The room that shows the most things not photographed yet.
            ZoneInfo room = rooms.MaxBy(z => z.Props.Select(p => (p.Def.Id, p.Seed % InteriorArt.Variants(p.Def.Id))).Distinct().Count(wanted.Contains))!;
            List<PlacedProp> shown = [.. room.Props.Where(p => wanted.Contains((p.Def.Id, p.Seed % InteriorArt.Variants(p.Def.Id))))];
            if (shown.Count == 0)
            {
                break;
            }

            rooms.Remove(room);
            foreach (PlacedProp prop in shown)
            {
                wanted.Remove((prop.Def.Id, prop.Seed % InteriorArt.Variants(prop.Def.Id)));
            }

            GD.Print($"variety18 room {index}: {string.Join(", ", shown.Select(p => $"{p.Def.Id} {p.Seed % InteriorArt.Variants(p.Def.Id)}"))}");
            foreach ((string time, float hour, bool bright) in new[] { ("lit", 12f, true), ("day", 12f, false), ("night", 23f, false) })
            {
                world.Lighting.Cycle.Set(hour);
                world.Lighting.DebugBrightInteriors = bright;
                world.DebugClearZombies(room.BuildingId);
                world.DebugHeal();
                Vector2 spot = OpenSpot(room, new Vector2(shown[0].X, room.Floor.Position.Y + 40f));
                await TourShot(world, room.Id, spot, $"v18_clutter_{index}_{time}", 0.7);
            }
        }

        foreach (string id in variety18Greenery)
        {
            ZoneInfo? street = city.Zones.FirstOrDefault(z => z.Kind == ZoneKind.Street && z.StreetProps.Any(p => p.Id == id && p.Position.X > 360f && p.Position.X < z.Width - 360f));
            if (street is null)
            {
                GD.Print($"variety18: no street with {id}");
                continue;
            }

            float x = street.StreetProps.First(p => p.Id == id && p.Position.X > 360f && p.Position.X < street.Width - 360f).Position.X;
            foreach ((string time, float hour) in new[] { ("day", 12f), ("night", 22f) })
            {
                world.Lighting.Cycle.Set(hour);
                world.DebugClearZone(street.Id);
                world.DebugHeal();
                world.DebugTeleport(street.Id, new Vector2(x + 50f, CityMap.LaneY + 6f));
                await Wait(0.8);
                Shot($"v18_green_{id}_{time}");
            }
        }
    }

    private void Variety18Sheet(string name, List<(string Label, List<Image> Images)> items)
    {
        int scale = name == "v18wall" ? 4 : 2;
        int width = items.Max(i => i.Images.Sum(m => (m.GetWidth() * scale) + 4)) + 12;
        int height = items.Sum(i => (i.Images.Max(m => m.GetHeight()) * scale) + 20) + 8;
        Image sheet = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.42f, 0.46f, 0.5f));
        int y = 4;
        foreach ((string label, List<Image> images) in items)
        {
            DrawLabel(sheet, label, 6, y);
            int rowHeight = images.Max(m => m.GetHeight()) * scale;
            int x = 6;
            foreach (Image image in images)
            {
                Image copy = (Image)image.Duplicate();
                copy.Resize(copy.GetWidth() * scale, copy.GetHeight() * scale, Image.Interpolation.Nearest);
                sheet.BlendRect(copy, new Rect2I(Vector2I.Zero, copy.GetSize()), new Vector2I(x, y + 14 + rowHeight - copy.GetHeight()));
                x += copy.GetWidth() + 4;
            }

            y += rowHeight + 20;
        }

        sheet.SavePng($"{output}/{name}.png");
        GD.Print($"shot {name}: {items.Count} rows");
    }
}
