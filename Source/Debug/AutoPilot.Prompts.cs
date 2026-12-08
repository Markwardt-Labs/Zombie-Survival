namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Shows the action marker over a street door, a container, a survivor, a hiding place, a stairs door with a second action and a refused action, taking screenshots and printing what the marker shows. It also saves a sheet of every action icon and keycap.</summary>
    private async Task Prompts(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.Cycle.Set(10f);
        SaveIconSheet();

        BuildingInfo building = city.Buildings.First(b => !b.IsManor && b.FrontGate >= 0);
        world.DebugTeleport(building.Street, new Vector2(building.DoorX, CityMap.FloorTop + 14f));
        await Wait(1.0);
        GD.Print($"prompts door: marker='{world.MarkerSummary}' prompt='{world.PromptText}'");
        Shot("prompts_door");

        ZoneInfo room = city.Zones.First(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor && z.Containers.Count > 0 && z.Containers.Any(c => world.LockOf(z, c) == LockKind.None));
        ContainerInfo container = room.Containers.First(c => world.LockOf(room, c) == LockKind.None);
        world.DebugClearZombies(room.BuildingId);
        world.DebugTeleport(room.Id, container.UsePoint);
        await Wait(0.8);
        GD.Print($"prompts container: marker='{world.MarkerSummary}' prompt='{world.PromptText}'");
        Shot("prompts_container");

        SurvivorEncounter survivor = world.Encounters[0];
        world.DebugClearZombies(survivor.Home);
        world.DebugTeleport(survivor.Zone, survivor.Position + new Vector2(-24f, 4f));
        await Wait(1.0);
        GD.Print($"prompts survivor: marker='{world.MarkerSummary}' prompt='{world.PromptText}'");
        Shot("prompts_survivor");

        BuildingInfo tall = city.Buildings.Where(b => !b.IsManor && b.Floors >= 2).OrderByDescending(b => b.Floors).First();
        ZoneInfo ground = tall.Rooms.Select(id => city.Zones[id]).First(z => z.Level == 0 && z.Gates.Any(g => g.Kind == GateKind.StairsUp));
        GateInfo stairs = ground.Gates.First(g => g.Kind == GateKind.StairsUp);
        world.DebugClearZombies(tall.Id);
        world.DebugGive("planks", 4);
        world.DebugTeleport(ground.Id, ground.Arrival(stairs));
        world.DebugCloseDoor(stairs.DoorId);
        await Wait(1.0);
        GD.Print($"prompts stairs: marker='{world.MarkerSummary}' prompt='{world.PromptText}'");
        Shot("prompts_stairs");

        (ZoneInfo Room, PlacedProp Prop) shelter = city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor).SelectMany(z => z.Props.Where(p => p.Def.Shelter && z.Containers.All(c => c.PropIndex != p.Index)).Select(p => (Room: z, Prop: p))).First();
        world.DebugClearZombies(shelter.Room.BuildingId);
        world.DebugTeleport(shelter.Room.Id, shelter.Prop.UsePoint);
        await Wait(1.0);
        GD.Print($"prompts hiding place: marker='{world.MarkerSummary}' prompt='{world.PromptText}'");
        Shot("prompts_hide");

        world.DebugSpawnAt(shelter.Room.Id, shelter.Prop.UsePoint + new Vector2(120f, 0f), 1);
        await Wait(0.8);
        GD.Print($"prompts refused: marker='{world.MarkerSummary}' prompt='{world.PromptText}'");
        Shot("prompts_refused");

        GameSettings.Current.ActionLabels = true;
        KeyBindings.Touch();
        await Wait(0.5);
        GD.Print($"prompts labels: marker='{world.MarkerSummary}' labels='{string.Join(" / ", world.Marker.Labels)}'");
        Shot("prompts_labels");
        GameSettings.Current.ActionLabels = false;
        KeyBindings.Touch();
    }

    private void SaveIconSheet()
    {
        List<ActionIcon> icons = [.. Enum.GetValues<ActionIcon>().Where(i => i != ActionIcon.None)];
        string[] keys = ["E", "R", "C", "X", "Space", "Shift", "Tab", "F11"];
        int columns = 8;
        int cell = ActionIconArt.Size + 2;
        int rows = ((icons.Count + columns - 1) / columns) + 1;
        PixelCanvas sheet = new(columns * cell, (rows * cell) + 2);
        sheet.Rect(0, 0, sheet.Width, sheet.Height, new Color(0.25f, 0.3f, 0.22f));
        for (int i = 0; i < icons.Count; i++)
        {
            sheet.Blit(ActionIconArt.Paint(icons[i], false), (i % columns) * cell, (i / columns) * cell);
        }

        int x = 0;
        int y = (rows - 1) * cell;
        foreach (string key in keys)
        {
            PixelCanvas cap = KeycapArt.Paint(key);
            if (x + cap.Width > sheet.Width)
            {
                break;
            }

            sheet.Blit(cap, x, y);
            x += cap.Width + 2;
        }

        sheet.Save($"{output}/prompts_icons.png", 6);
    }
}
