namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Adds the rows of the round fifteen world gallery parts (--auto=varietygallery --part=w15walls|w15roofs): a facade of the district for each new wall detail and for each new roof item, found by composing facades until each shows its piece.</summary>
    private bool AddWorld15Items(string part, List<(string Label, List<Image> Images)> items)
    {
        switch (part)
        {
            case "w15walls":
                foreach (District district in Enum.GetValues<District>())
                {
                    foreach (string name in FacadeVariety.FifteenthWallNames(district))
                    {
                        items.Add(($"{district} {name}", FindDetails(name, district, 3)));
                    }
                }

                return true;
            case "w15roofs":
                foreach (string name in FacadeVariety.FifteenthRoofNames)
                {
                    foreach (District district in Enum.GetValues<District>().Take(8))
                    {
                        List<Image> found = FindFacades(n => n.RoofItems.Any(i => i.Name == name), district, 1);
                        if (found.Count > 0)
                        {
                            items.Add(($"{district} {name}", found));
                            break;
                        }
                    }
                }

                return true;
            case "w15props":
                foreach (string id in PropCatalog.FifteenthIds)
                {
                    items.Add((id, Enumerable.Range(0, 3).Select(v => ArtLibrary.Prop(PropCatalog.Get(id), v).GetImage()).ToList()));
                }

                return true;
            case "w15ground":
                foreach (GroundMark mark in Enum.GetValues<GroundMark>().Where(m => m >= GroundMark.DroppedMasks))
                {
                    items.Add((mark.ToString(), [ArtLibrary.GroundMarkTexture(mark).GetImage()]));
                }

                return true;
            case "w15hotel":
                foreach (District district in new[] { District.OldTown, District.Downtown })
                {
                    items.Add(($"{district} grand hotel", FindFacades(n => n.Style == FacadeStyle.GrandHotel, district, 2)));
                }

                return true;
            case "w15horizon":
                foreach (District district in new[] { District.Suburbs, District.Midtown, District.Downtown, District.Medical, District.Military, District.Industrial, District.Waterfront, District.OldTown })
                {
                    Image[] sky = GroundSky.DistrictSky(15, SkyPhase.Day, district);
                    Image sheet = Image.CreateEmpty(640, 200, false, Image.Format.Rgba8);
                    sheet.Fill(new Color(0.45f, 0.62f, 0.82f));
                    foreach (int index in new[] { 3, 2, 1, 0 })
                    {
                        sheet.BlendRect(sky[index], new Rect2I(Vector2I.Zero, sky[index].GetSize()), Vector2I.Zero);
                    }

                    items.Add(($"{district} horizon and skyline", [sheet]));
                }

                return true;
            default:
                return false;
        }
    }

    // Crops three facades that carry a wall detail to the detail and its surroundings, so the sheet shows it large.
    /// <summary>Visits one room of the city for each round fifteen room prop (--auto=world15, optional --only=id,id), standing beside the prop, and shoots it as world15_room_ID; prints the ids no room of this city has.</summary>
    private async Task World15(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.Cycle.Set(11f);
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = !arguments.ContainsKey("dim");
        world.Hud.Visible = false;
        HashSet<string> only = [.. arguments.GetValueOrDefault("only", string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries)];
        int found = 0;
        foreach (string id in PropCatalog.FifteenthIds.Where(i => only.Count == 0 || only.Contains(i)))
        {
            ZoneInfo? zone = city.Zones.FirstOrDefault(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor && z.Props.Any(p => p.Def.Id == id));
            if (zone is null)
            {
                GD.Print($"world15: no room with {id} in this city");
                continue;
            }

            PlacedProp prop = zone.Props.First(p => p.Def.Id == id);
            world.DebugClearZombies(zone.BuildingId);
            float y = prop.Def.Placement == PropPlacement.Wall ? zone.Floor.Position.Y + 40f : prop.FootY + 26f;
            Vector2 spot = OpenSpot(zone, new Vector2(prop.X, Math.Min(y, zone.Floor.End.Y - 14f)));
            await TourShot(world, zone.Id, spot, $"world15_room_{id}", 1.0);
            found++;
            GD.Print($"world15: {id} in a {zone.Sections[0].Type} room of zone {zone.Id}");
        }

        GD.Print($"world15 done, {found} rooms shot");
    }

    private static List<Image> FindDetails(string name, District district, int count)
    {
        List<Image> crops = [];
        foreach (BuildingKind kind in Enum.GetValues<BuildingKind>().Where(k => !Markwardt.ZombieSurvival.Landmarks.Is(k) && k != BuildingKind.Church))
        {
            Vector2I range = FacadePainter.WidthRange(kind);
            for (int seed = 1; seed < 160 && crops.Count < count; seed++)
            {
                FacadeSpec spec = new() { Kind = kind, Seed = seed * 31, Width = seed % 2 == 0 ? range.X : range.Y, District = district, Ruin = seed % 3 };
                FacadeContext composed = FacadePainter.Compose(spec);
                if (!composed.DetailSpots.TryGetValue(name, out Rect2I spot))
                {
                    continue;
                }

                Image image = FacadePainter.Paint(spec).Texture.GetImage();
                Rect2I area = new Rect2I(spot.Position - new Vector2I(10, 10), spot.Size + new Vector2I(20, 20)).Intersection(new Rect2I(Vector2I.Zero, image.GetSize()));
                Image crop = image.GetRegion(area);
                crop.Resize(crop.GetWidth() * 3, crop.GetHeight() * 3, Image.Interpolation.Nearest);
                crops.Add(crop);
            }

            if (crops.Count >= count)
            {
                break;
            }
        }

        return crops;
    }

    private static List<Image> FindFacades(Func<FacadeContext, bool> wanted, District district, int count)
    {
        List<Image> images = [];
        foreach (BuildingKind kind in Enum.GetValues<BuildingKind>().Where(k => !Markwardt.ZombieSurvival.Landmarks.Is(k) && k != BuildingKind.Church))
        {
            Vector2I range = FacadePainter.WidthRange(kind);
            for (int seed = 1; seed < 120 && images.Count < count; seed++)
            {
                FacadeSpec spec = new() { Kind = kind, Seed = seed * 31, Width = seed % 2 == 0 ? range.X : range.Y, District = district, Ruin = seed % 3 };
                if (wanted(FacadePainter.Compose(spec)))
                {
                    images.Add(FacadePainter.Paint(spec).Texture.GetImage());
                }
            }

            if (images.Count >= count)
            {
                break;
            }
        }

        return images;
    }
}
