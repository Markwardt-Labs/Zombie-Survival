namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Paints each landmark facade (all, or --kinds) a few times at a chosen --ruin and --scale into one sheet per kind.</summary>
    private void LandmarkGallery()
    {
        string[] names = arguments.GetValueOrDefault("kinds", string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries);
        BuildingKind[] kinds = names.Length == 0 ? Enum.GetValues<BuildingKind>().Where(k => k >= BuildingKind.PowerPlant).ToArray() : names.Select(Enum.Parse<BuildingKind>).ToArray();
        int count = int.Parse(arguments.GetValueOrDefault("count", "2"), System.Globalization.CultureInfo.InvariantCulture);
        int ruin = int.Parse(arguments.GetValueOrDefault("ruin", "0"), System.Globalization.CultureInfo.InvariantCulture);
        int scale = int.Parse(arguments.GetValueOrDefault("scale", "2"), System.Globalization.CultureInfo.InvariantCulture);
        foreach (BuildingKind kind in kinds)
        {
            Vector2I range = FacadePainter.WidthRange(kind);
            Image sheet = Image.CreateEmpty(count * (range.Y + 12) * scale, 232 * scale, false, Image.Format.Rgba8);
            sheet.Fill(new Color(0.45f, 0.58f, 0.75f));
            for (int i = 0; i < count; i++)
            {
                FacadeResult facade = FacadePainter.Paint(new FacadeSpec { Kind = kind, Seed = 11 + (i * 7), Width = range.X + ((range.Y - range.X) * i / Math.Max(1, count - 1)), Ruin = ruin });
                Image image = facade.Texture.GetImage();
                image.Resize(image.GetWidth() * scale, image.GetHeight() * scale, Image.Interpolation.Nearest);
                sheet.BlendRect(image, new Rect2I(Vector2I.Zero, image.GetSize()), new Vector2I((i * (range.Y + 12) * scale) + (4 * scale), (232 * scale) - image.GetHeight() - (2 * scale)));
                GD.Print($"landmark {kind} #{i} size {facade.Size} floors {facade.Floors} windows {facade.Openings.Count} door {facade.DoorCenterX}");
            }

            sheet.SavePng($"{output}/landmark_{kind}_r{ruin}.png");
        }

        GD.Print($"shot landmark gallery ({kinds.Length} kinds)");
    }

    /// <summary>Visits the first building of each landmark kind in its district street and inside it, with a screenshot of each.</summary>
    private async Task Landmarks(GameWorld world)
    {
        CityMap city = world.City;
        world.Hud.Visible = arguments.ContainsKey("hud");
        foreach (BuildingType type in Enum.GetValues<BuildingType>().Where(BuildingTypes.IsLandmark))
        {
            BuildingInfo? building = city.Buildings.FirstOrDefault(b => b.Type == type);
            if (building == null)
            {
                GD.Print($"landmark {type}: none in this city");
                continue;
            }

            world.DebugTeleport(building.Street, new Vector2(building.CenterX, CityMap.LaneY));
            await Wait(0.6);
            Shot($"landmark_street_{type}");
            ZoneInfo room = city.Zones[building.Rooms[0]];
            world.DebugTeleport(room.Id, room.Floor.GetCenter());
            await Wait(0.6);
            Shot($"landmark_room_{type}");
            GD.Print($"landmark {type}: '{building.Name}' in {city.DistrictOf(building.Street)} width {building.Width} floors {building.Floors} rooms {string.Join("/", building.Rooms.Select(r => city.Zones[r].Sections.Count))} width {building.Width}");
        }
    }
}
