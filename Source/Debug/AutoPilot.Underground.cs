namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Returns whether the underground scenario of this run only writes contact sheets (any <c>--part</c> other than <c>scenes</c>).</summary>
    private bool UndergroundIsSheet()
        => scenario == "underground" && arguments.GetValueOrDefault("part", "scenes") != "scenes";

    /// <summary>Writes the contact sheets of the round thirteen underground content (--auto=underground --part=ugprops|ugalleys|ugroofs|ugplaces).</summary>
    private void UndergroundSheets()
    {
        string part = arguments.GetValueOrDefault("part", "ugprops");
        if (part == "ugalleys")
        {
            AlleyFixtureSheet();
            return;
        }

        VarietyGallery();
    }

    /// <summary>Adds the rows of the round thirteen gallery parts (--part=ug*).</summary>
    private bool AddUndergroundItems(string part, List<(string Label, List<Image> Images)> items)
    {
        switch (part)
        {
            case "ugprops":
                foreach (string id in StreetPropCatalog.UndergroundIds)
                {
                    items.Add((id, Enumerable.Range(0, 4).Select(v => ArtLibrary.StreetProp(id, v).GetImage()).ToList()));
                }

                return true;
            case "ugroofprops":
                foreach (string id in StreetPropCatalog.RoofIds.Skip(13))
                {
                    items.Add((id, Enumerable.Range(0, 3).Select(v => ArtLibrary.StreetProp(id, v).GetImage()).ToList()));
                }

                return true;
            case "ugroofs":
                AddThirteenthRoofs(items);
                return true;
            default:
                return false;
        }
    }

    // Looks through facades of every kind (landmarks too) for two that carry each round thirteen roof item, so the sheet proves the item is painted on a roof.
    private static void AddThirteenthRoofs(List<(string Label, List<Image> Images)> items)
    {
        Dictionary<string, List<Image>> found = FacadeVariety.ThirteenthRoofNames.ToDictionary(n => n, _ => new List<Image>());
        foreach (BuildingKind kind in Enum.GetValues<BuildingKind>())
        {
            Vector2I range = FacadePainter.WidthRange(kind);
            for (int seed = 1; seed < 400 && found.Values.Any(l => l.Count < 2); seed++)
            {
                FacadeSpec spec = new() { Kind = kind, Seed = seed * 31, Width = seed % 2 == 0 ? range.X : range.Y, District = (District)(seed % 8), Ruin = seed % 3 };
                FacadeContext composed = FacadePainter.Compose(spec);
                foreach (string name in composed.RoofItems.Select(i => i.Name).Where(n => found.TryGetValue(n, out List<Image>? list) && list.Count < 2).Distinct().ToList())
                {
                    found[name].Add(FacadePainter.Paint(spec).Texture.GetImage());
                }
            }
        }

        foreach ((string name, List<Image> images) in found)
        {
            GD.Print($"underground roof {name}: {images.Count} facades found");
            if (images.Count > 0)
            {
                items.Add((name, images));
            }
        }
    }

    /// <summary>Shoots the tunnel props in the game: every new prop where the city has it and each of the small scenes, in the tunnel of the run, so the shots show what a player walking the tunnel sees.</summary>
    private async Task UndergroundScenes(GameWorld world)
    {
        world.Hud.Visible = false;
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(12f);
        CityMap city = world.City;
        HashSet<string> seen = [];
        int shots = 0;
        foreach (ZoneInfo tunnel in city.Zones.Where(z => z.Kind == ZoneKind.Tunnel))
        {
            GD.Print($"underground {tunnel.Name} ({tunnel.Access}): scenes {string.Join("|", tunnel.UndergroundScenes)}, props {string.Join(",", tunnel.StreetProps.Where(p => StreetPropCatalog.UndergroundIds.Contains(p.Id)).GroupBy(p => p.Id).Select(g => $"{g.Key}={g.Count()}"))}");
        }

        foreach (ZoneInfo tunnel in city.Zones.Where(z => z.Kind == ZoneKind.Tunnel))
        {
            foreach (StreetProp prop in tunnel.StreetProps.Where(p => StreetPropCatalog.UndergroundIds.Contains(p.Id)))
            {
                if (!seen.Add($"{tunnel.Access}_{prop.Id}"))
                {
                    continue;
                }

                world.DebugClearZone(tunnel.Id);
                world.DebugTeleport(tunnel.Id, new Vector2(Math.Clamp(prop.Position.X, 140f, tunnel.Width - 140f), CityMap.LaneY + 6f));
                await Wait(0.5);
                Shot($"ug_{tunnel.Access}_{prop.Id}");
                shots++;
            }
        }

        foreach (string scene in DistrictDressing.UndergroundScenes)
        {
            ZoneInfo? tunnel = city.Zones.FirstOrDefault(z => z.Kind == ZoneKind.Tunnel && z.UndergroundScenes.Contains(scene));
            if (tunnel == null)
            {
                GD.Print($"underground scene {scene}: not planned in this city");
                continue;
            }

            int index = tunnel.UndergroundScenes.IndexOf(scene);
            StreetProp? lead = tunnel.StreetProps.FirstOrDefault(p => p.Id == SceneLead(scene));
            if (lead == null)
            {
                continue;
            }

            world.DebugClearZone(tunnel.Id);
            world.DebugTeleport(tunnel.Id, new Vector2(Math.Clamp(lead.Position.X, 140f, tunnel.Width - 140f), CityMap.LaneY + 6f));
            await Wait(0.5);
            Shot($"ug_scene_{scene.Replace(' ', '_')}_{tunnel.Access}");
            shots++;
            _ = index;
        }

        Dictionary<string, int> roofCounts = StreetPropCatalog.RoofIds.Skip(13).ToDictionary(id => id, id => city.Zones.Where(z => z.IsRoof).Sum(z => z.StreetProps.Count(p => p.Id == id)));
        GD.Print($"underground roofs: {string.Join(", ", roofCounts.Select(p => $"{p.Key}={p.Value}"))}");
        foreach (string id in roofCounts.Where(p => p.Value > 0).Select(p => p.Key))
        {
            ZoneInfo roof = city.Zones.First(z => z.IsRoof && z.StreetProps.Any(p => p.Id == id));
            StreetProp prop = roof.StreetProps.First(p => p.Id == id);
            world.DebugClearZone(roof.Id);
            world.DebugTeleport(roof.Id, new Vector2(Math.Clamp(prop.Position.X, 140f, roof.Width - 140f), Math.Clamp(prop.Position.Y + 14f, roof.Floor.Position.Y + 10f, roof.Floor.End.Y - 10f)));
            await Wait(0.5);
            Shot($"ug_roof_{id}");
            shots++;
        }

        GD.Print($"underground: {shots} shots");
    }

    private static string SceneLead(string scene)
        => scene switch
        {
            "Collapsed section" => "rubble_heap_large",
            "Flooded stretch" => "flood_reflect",
            "Refugee camp" => "refugee_tents",
            "Seat barricade stand" => "seat_barricade",
            _ => "maint_cart",
        };

    /// <summary>Paints alleys that between them show every wall and floor fixture of round thirteen, six to a row, to <c>ug_alleys.png</c>.</summary>
    private void AlleyFixtureSheet()
    {
        HashSet<(int, int)> seenLeft = [];
        HashSet<(int, int)> seenRight = [];
        HashSet<(int, int)> seenFloor = [];
        List<int> seeds = [];
        for (int seed = 0; seed < 400 && seeds.Count < 24; seed++)
        {
            int key = AlleyStyle.Of(seed).Key;
            bool fresh = seenLeft.Add((BackdropAlleys.LeftFixture(key), 0)) | seenRight.Add((BackdropAlleys.RightFixture(key), 0)) | seenFloor.Add((BackdropAlleys.FloorFixture(key), 0));
            if (fresh)
            {
                seeds.Add(seed);
            }
        }

        int perRow = 6;
        int rows = (seeds.Count + perRow - 1) / perRow;
        Image sheet = Image.CreateEmpty(perRow * 80, rows * 176, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.45f, 0.58f, 0.75f));
        for (int i = 0; i < seeds.Count; i++)
        {
            Image north = ArtLibrary.AlleyNorth(seeds[i]).GetImage();
            sheet.BlendRect(north, new Rect2I(Vector2I.Zero, north.GetSize()), new Vector2I(((i % perRow) * 80) + 4, (i / perRow) * 176));
        }

        sheet.Resize(sheet.GetWidth() * 3, sheet.GetHeight() * 3, Image.Interpolation.Nearest);
        sheet.SavePng($"{output}/ug_alleys.png");
        GD.Print($"shot ug_alleys ({seeds.Count}): left {string.Join("", seenLeft.Select(s => s.Item1).Order())} right {string.Join("", seenRight.Select(s => s.Item1).Order())} floor {string.Join("", seenFloor.Select(s => s.Item1).Order())}");
    }
}
