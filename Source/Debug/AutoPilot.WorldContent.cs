namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static readonly string[] worldContentSheets = ["wcprops", "wcfacades", "wcroofs", "wccritters", "wcloops", "wcground"];

    /// <summary>Writes the contact sheets of the round eleven world content (--auto=worldcontent, or --part=wcprops|wcfacades|wcroofs|wccritters|wcloops|wcground for one): the 24 street props in their looks, facades that show each new wall detail, roofs that show each new roof item, the four animals, the five loops and the three ground marks. <c>--part=scenes</c> runs in the game instead and is handled by <see cref="WorldContentScenes"/>.</summary>
    private void WorldContentSheets()
    {
        string part = arguments.GetValueOrDefault("part", "all");
        foreach (string sheet in worldContentSheets.Where(s => part == "all" || part == s))
        {
            arguments["part"] = sheet;
            VarietyGallery();
        }

        arguments["part"] = part;
    }

    /// <summary>Adds the rows of the round eleven gallery parts (--part=wc*).</summary>
    private bool AddWorldContentItems(string part, List<(string Label, List<Image> Images)> items)
    {
        switch (part)
        {
            case "wcprops":
                foreach (string id in StreetPropCatalog.EleventhIds)
                {
                    items.Add((id, Enumerable.Range(0, StreetArt.Variants(id) > 3 ? 4 : 3).Select(v => ArtLibrary.StreetProp(id, v).GetImage()).ToList()));
                }

                return true;
            case "wcfacades":
                AddFeatureFacades(items, ["notice", "search", "tape", "aircon", "dish", "sandbags", "ghostsign", "washing"], false);
                return true;
            case "wcroofs":
                AddFeatureFacades(items, ["RoofGarden", "WaterTank", "Antenna", "Lookout"], true);
                return true;
            case "wccritters":
                foreach (CritterKind kind in Enum.GetValues<CritterKind>().Where(k => k >= CritterKind.Hen))
                {
                    for (int variant = 0; variant < CritterRules.Variants(kind); variant++)
                    {
                        items.Add(($"{kind} {variant}", [.. Enumerable.Range(0, CritterRules.Frames(kind)).Select(f => CritterArt.ImageOf(CritterArt.Key(kind, variant, f)))]));
                    }
                }

                return true;
            case "wcloops":
                foreach (AmbientLoopKind kind in Enum.GetValues<AmbientLoopKind>().Where(k => k >= AmbientLoopKind.ScreenFlicker))
                {
                    for (int variant = 0; variant < AmbientLoops.Variants(kind); variant++)
                    {
                        items.Add(($"{kind} {variant}", [.. Enumerable.Range(0, AmbientLoops.Frames(kind)).Select(f => AmbientArt.ImageOf(AmbientArt.Loop(kind, f, variant)))]));
                    }
                }

                return true;
            case "wcground":
                foreach (GroundMark mark in Enum.GetValues<GroundMark>().Where(m => m >= GroundMark.ChalkTally))
                {
                    items.Add((mark.ToString(), [ArtLibrary.GroundMarkTexture(mark).GetImage()]));
                }

                return true;
            default:
                return false;
        }
    }

    // Looks through facades of many kinds for ones that show each wanted detail (two of each), so the sheet proves the detail is really painted.
    private static void AddFeatureFacades(List<(string Label, List<Image> Images)> items, string[] wanted, bool roofItems)
    {
        Dictionary<string, List<Image>> found = wanted.ToDictionary(w => w, _ => new List<Image>());
        foreach (BuildingKind kind in Enum.GetValues<BuildingKind>().Where(k => !global::Markwardt.ZombieSurvival.Landmarks.Is(k)))
        {
            Vector2I range = FacadePainter.WidthRange(kind);
            for (int seed = 1; seed < 200 && found.Values.Any(l => l.Count < 2); seed++)
            {
                FacadeSpec spec = new() { Kind = kind, Seed = seed * 31, Width = seed % 2 == 0 ? range.X : range.Y, District = (District)(seed % 8), Ruin = seed % 4 };
                FacadeContext composed = FacadePainter.Compose(spec);
                IEnumerable<string> names = roofItems ? composed.RoofItems.Select(i => i.Name) : composed.Features;
                foreach (string name in names.Where(n => found.TryGetValue(n, out List<Image>? list) && list.Count < 2).Distinct().ToList())
                {
                    found[name].Add(FacadePainter.Paint(spec).Texture.GetImage());
                }
            }
        }

        foreach ((string name, List<Image> images) in found)
        {
            GD.Print($"worldcontent {name}: {images.Count} facades found");
            if (images.Count > 0)
            {
                items.Add((name, images));
            }
        }
    }

    /// <summary>Shoots the round eleven content in the city of the run: each new set piece where a street has it, a few of the new props alone and each new loop where the city plans it, at noon and for the glowing loops at night; prints how many of every new prop, animal and loop the city has.</summary>
    private async Task WorldContentScenes(GameWorld world)
    {
        world.Hud.Visible = false;
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(12f);
        CityMap city = world.City;
        string[] pieces = [.. StreetSetPieces.EleventhNames().Distinct()];
        Dictionary<string, int> propCounts = StreetPropCatalog.EleventhIds.ToDictionary(id => id, id => city.Zones.Where(z => z.Kind == ZoneKind.Street).Sum(z => z.StreetProps.Count(p => p.Id == id)));
        GD.Print($"worldcontent props: {string.Join(", ", propCounts.Select(p => $"{p.Key}={p.Value}"))}");
        foreach (IGrouping<District, ZoneInfo> group in city.Zones.Where(z => z.Kind == ZoneKind.Street).GroupBy(z => z.District))
        {
            GD.Print($"worldcontent streets {group.Key}: {group.Count()} streets, {group.Sum(z => z.Width):0} px, pieces {string.Join("|", group.SelectMany(z => z.SetPieces))}");
        }

        GD.Print($"worldcontent props missing: {string.Join(", ", propCounts.Where(p => p.Value == 0).Select(p => p.Key))}");
        Dictionary<string, int> critters = [];
        Dictionary<string, int> loops = [];
        foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            foreach (CritterSpot spot in AmbientCritters.Plan(city, street).Where(s => s.Kind >= CritterKind.Hen))
            {
                critters[spot.Kind.ToString()] = critters.GetValueOrDefault(spot.Kind.ToString()) + 1;
            }

            foreach (AmbientLoop loop in AmbientLoops.Plan(city, street).Where(l => l.Kind >= AmbientLoopKind.ScreenFlicker))
            {
                loops[loop.Kind.ToString()] = loops.GetValueOrDefault(loop.Kind.ToString()) + 1;
            }
        }

        GD.Print($"worldcontent critters: {string.Join(", ", critters.Select(p => $"{p.Key}={p.Value}"))}");
        GD.Print($"worldcontent loops: {string.Join(", ", loops.Select(p => $"{p.Key}={p.Value}"))}");
        string only = arguments.GetValueOrDefault("district", string.Empty);
        int shots = 0;
        foreach (string name in pieces)
        {
            ZoneInfo? street = city.Zones.FirstOrDefault(z => z.Kind == ZoneKind.Street && z.SetPieces.Contains(name) && (only.Length == 0 || z.District.ToString() == only));
            StreetSetPieces.Piece? piece = Enum.GetValues<District>().SelectMany(StreetSetPieces.AllPiecesOf).FirstOrDefault(p => p.Name == name);
            if (street == null || piece == null)
            {
                GD.Print($"worldcontent scene {name}: not planned in this city");
                continue;
            }

            string lead = piece.Parts[0].Id;
            StreetProp? prop = street.StreetProps.FirstOrDefault(p => p.Id == lead);
            if (prop == null)
            {
                continue;
            }

            world.DebugClearZone(street.Id);
            world.DebugTeleport(street.Id, new Vector2(Math.Clamp(prop.Position.X, CityMap.Margin + 40f, street.Width - CityMap.Margin - 40f), CityMap.LaneY + 6f));
            await Wait(0.6);
            Shot($"wc_scene_{name.Replace(' ', '_')}_{street.District}");
            shots++;
        }

        foreach (AmbientLoopKind kind in Enum.GetValues<AmbientLoopKind>().Where(k => k >= AmbientLoopKind.ScreenFlicker))
        {
            foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                AmbientLoop? loop = AmbientLoops.Plan(city, street).FirstOrDefault(l => l.Kind == kind);
                if (loop == null)
                {
                    continue;
                }

                foreach (float hour in AmbientLoops.Glows(kind) ? new[] { 12f, 22f } : new[] { 12f })
                {
                    world.Lighting.Cycle.Set(hour);
                    world.DebugClearZone(street.Id);
                    world.DebugTeleport(street.Id, new Vector2(Math.Clamp(loop.Position.X, CityMap.Margin + 40f, street.Width - CityMap.Margin - 40f), CityMap.LaneY + 6f));
                    await Wait(0.6);
                    Shot($"wc_loop_{kind}_{hour:0}");
                    shots++;
                }

                break;
            }
        }

        world.Lighting.Cycle.Set(12f);
        GD.Print($"worldcontent: {shots} scene shots");
    }
}
