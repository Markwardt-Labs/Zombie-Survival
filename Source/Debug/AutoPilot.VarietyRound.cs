namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Adds the rows of the round ten gallery parts (--part=tenth*): room props, zombie outfits, hair styles, critters and facade details.</summary>
    private bool AddTenthItems(string part, List<(string Label, List<Image> Images)> items)
    {
        switch (part)
        {
            case "tenthinterior":
                foreach (string id in PropCatalog.TenthIds)
                {
                    items.Add((id, Enumerable.Range(0, 3).Select(v => ArtLibrary.Prop(PropCatalog.Get(id), v).GetImage()).ToList()));
                }

                return true;
            case "tenthzombies":
                foreach (ZombieKind kind in new[] { ZombieKind.Walker, ZombieKind.Runner })
                {
                    foreach (int outfit in Enumerable.Range(23, ZombieOutfits.Count - 23))
                    {
                        items.Add(($"{kind} {ZombieOutfits.Name(outfit)}", Enumerable.Range(0, 3).Select(v => ArtLibrary.Zombie(kind, ZombieOutfits.Variant(outfit, v)).Idle[0].GetImage()).ToList()));
                    }
                }

                return true;
            case "tenthhair":
                foreach (int style in Enumerable.Range(19, SurvivorLook.HairStyleNames.Length - 19))
                {
                    List<Image> images = [];
                    foreach (bool female in new[] { false, true })
                    {
                        foreach (int hairColor in new[] { 1, 4 })
                        {
                            images.Add(ArtLibrary.Survivor(new SurvivorLook { Female = female, HairStyle = style, HairColor = hairColor, Shirt = 1 + hairColor, Skin = hairColor }, WeaponStyle.None).Idle[0].GetImage());
                        }
                    }

                    items.Add((SurvivorLook.HairStyleNames[style], images));
                }

                return true;
            default:
                return false;
        }
    }

    /// <summary>Runs the round ten gallery parts one after another (the variety scenario, without --part=rooms): props, outfits and hair styles.</summary>
    private void VarietyDump()
    {
        foreach (string part in new[] { "tenthinterior", "tenthzombies", "tenthhair" })
        {
            arguments["part"] = part;
            VarietyGallery();
        }
    }

    /// <summary>Visits one room of the shared city for each round ten room prop (--auto=variety --part=rooms), standing beside the prop, and shoots it.</summary>
    private async Task VarietyRooms(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.Cycle.Set(11f);
        world.Lighting.DebugBrightInteriors = !arguments.ContainsKey("dim");
        HashSet<string> only = [.. arguments.GetValueOrDefault("only", string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries)];
        foreach (string id in PropCatalog.TenthIds.Where(i => only.Count == 0 || only.Contains(i)))
        {
            ZoneInfo? zone = city.Zones.FirstOrDefault(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor && z.Props.Any(p => p.Def.Id == id));
            if (zone is null)
            {
                GD.Print($"variety: no room with {id} in this city");
                continue;
            }

            PlacedProp prop = zone.Props.First(p => p.Def.Id == id);
            world.DebugClearZombies(zone.BuildingId);
            float y = prop.Def.Placement == PropPlacement.Wall ? zone.Floor.Position.Y + 40f : prop.FootY + 26f;
            Vector2 spot = OpenSpot(zone, new Vector2(prop.X, Math.Min(y, zone.Floor.End.Y - 14f)));
            await TourShot(world, zone.Id, spot, $"variety_room_{id}", 1.0);
            GD.Print($"variety: {id} at x {prop.X:0} foot {prop.FootY:0} in zone {zone.Id}, stood at {spot}, camera {world.DebugCameraCenter}");
        }
    }
}
