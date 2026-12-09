namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Shows what the second mechanics audit added, each with checks (--part=fielduse|rooms|ui, default all): fielduse puts a repair kit, patch kit, bandage, binoculars, compass, map and note to use in the hands of the figure on a street and crops the hands as audit2_use_NAME.png; rooms crops the new room details as audit2_room_NAME.png. Prints AUDIT2 FAIL lines.</summary>
    private async Task Audit2(GameWorld world)
    {
        string[] parts = arguments.GetValueOrDefault("part", "fielduse,rooms").Split(',');
        int fails = 0;
        void Check(bool ok, string text)
        {
            if (!ok)
            {
                fails++;
                GD.Print($"AUDIT2 FAIL {text}");
            }
        }

        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = !arguments.ContainsKey("dim");
        world.Lighting.Cycle.Set(12f);
        world.DebugMuteStory();
        world.DebugClearZone(0);
        world.DebugHeal();
        world.Hud.Visible = false;
        if (parts.Contains("fielduse"))
        {
            await Audit2FieldUse(world, Check);
        }

        if (parts.Contains("rooms"))
        {
            await Audit2Rooms(world, Check);
        }

        GD.Print($"audit2 done, {fails} failures");
    }

    private async Task Audit2FieldUse(GameWorld world, Action<bool, string> check)
    {
        ZoneInfo street = world.City.Zones[0];
        world.DebugTeleport(street.Id, new Vector2(street.Width / 2f, CityMap.LaneY + 30f));
        await Wait(1.5);
        PlayerActor local = world.Local;
        local.Bag.Add("axe", 1);
        int axe = Array.FindIndex(local.Bag.Slots, s => s != null && s.Id == "axe");
        local.Bag.Equip(axe);
        local.Bag.Slots[axe] = local.Bag.Slots[axe]! with { Durability = 5 };
        (string Item, CrewTool Tool)[] uses =
        [
            ("repairkit", CrewTool.Wrench), ("patchkit", CrewTool.Bandage), ("bandage", CrewTool.Bandage), ("binoculars", CrewTool.Binoculars), ("compass", CrewTool.Compass), ("mapfragment", CrewTool.Paper),
        ];
        world.DebugWound(0.5f, false);
        foreach ((string item, CrewTool tool) in uses)
        {
            world.DebugGive(item, 1);
            if (item == "patchkit")
            {
                local.Bag.Worn[1] = new ItemStack { Id = "bodyarmor", Durability = 3 };
            }

            world.DebugUseItem(item);
            await Wait(0.35);
            check(local.WorkTool == tool, $"{item} shows {local.WorkTool} in the hands, not {tool}");
            Crop(world, $"audit2_use_{item}", local.Position + new Vector2(0f, -24f), 40f, 34f, 5);
            await Wait(1.6);
            check(local.WorkTool == CrewTool.None, $"{item} keeps the tool in the hands after the use");
        }
    }

    private async Task Audit2Rooms(GameWorld world, Action<bool, string> check)
    {
        CityMap city = world.City;
        List<string> ids = [.. PropCatalog.EleventhIds, .. PropCatalog.EleventhDetailIds];
        int columns = 3;
        int rows = (ids.Count + columns - 1) / columns;
        Image sheet = Image.CreateEmpty(columns * 190, rows * 62, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.18f, 0.17f, 0.2f));
        for (int i = 0; i < ids.Count; i++)
        {
            PropDef def = PropCatalog.Get(ids[i]);
            for (int v = 0; v < 3; v++)
            {
                Image art = ArtLibrary.Prop(def, v).GetImage();
                art.Convert(Image.Format.Rgba8);
                sheet.BlendRect(art, new Rect2I(0, 0, art.GetWidth(), art.GetHeight()), new Vector2I(((i % columns) * 190) + (v * 62), ((i / columns) * 62) + 58 - art.GetHeight()));
            }
        }

        sheet.Resize(sheet.GetWidth() * 2, sheet.GetHeight() * 2, Image.Interpolation.Nearest);
        sheet.SavePng($"{output}/audit2_props.png");
        GD.Print("shot audit2_props");
        int shown = 0;
        foreach (string id in ids)
        {
            ZoneInfo? zone = city.Zones.FirstOrDefault(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor && z.Props.Any(p => p.Def.Id == id));
            if (zone is null)
            {
                GD.Print($"audit2: no room with {id} in this city");
                continue;
            }

            PlacedProp prop = zone.Props.First(p => p.Def.Id == id);
            check(zone.Sections.Any(s => prop.Def.Rooms.Contains(s.Type)), $"{id} stands in a room it does not belong to");
            world.DebugClearZombies(zone.BuildingId);
            float y = prop.Def.Placement == PropPlacement.Wall ? zone.Floor.Position.Y + 40f : prop.FootY + 26f;
            await TourShot(world, zone.Id, OpenSpot(zone, new Vector2(prop.X, Math.Min(y, zone.Floor.End.Y - 14f))), $"audit2_room_{id}", 0.8);
            shown++;
        }

        GD.Print($"audit2: {shown} of {ids.Count} props found in rooms of this city");
    }
}
