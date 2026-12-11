namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Paints a sheet of the foraging art, then fishes at a pond, picks a bush, collects rain from a barrel after a storm, sets and checks a snare and looks at a wreck.</summary>
    private async Task Foraging(GameWorld world)
    {
        ForageSheet();
        world.Lighting.Cycle.Set(12f);
        GD.Print($"sites: {string.Join(", ", world.ForageSites.GroupBy(s => s.Kind).Select(g => $"{g.Key} {g.Count()}"))}");
        ForageSite pond = world.ForageSites.First(s => s.Kind == ForageKind.Pond);
        world.DebugClearZone(pond.Zone);
        world.DebugGive("fishingrod", 1);
        world.DebugTeleport(pond.Zone, pond.Position + new Vector2(0f, 14f));
        await Wait(1.2);
        GD.Print($"pond {pond.Id} {world.City.Zones[pond.Zone].District} at {pond.Position}: prompt='{world.PromptText}'");
        Shot("foraging_pond");
        int fish = world.Forage.Fish;
        await Tap(GameInput.Interact);
        await Wait(1.8);
        Shot("foraging_fishing");
        await LandHooked(world);

        await Wait(0.8);
        GD.Print($"fish {fish} -> {world.Forage.Fish}, bag {string.Join(",", world.Local.Bag.Slots.Where(s => s != null).Select(s => $"{s!.Id}x{s.Count}"))}");
        Shot("foraging_caught");

        // Every kind of catch, a few at a time along the near bank so each can be told apart.
        CatchLook[] looks = Enum.GetValues<CatchLook>();
        for (int i = 0; i < looks.Length; i += 5)
        {
            for (int j = 0; j < 5 && i + j < looks.Length; j++)
            {
                world.DebugShowCatch(pond.Id, looks[i + j], pond.Position.X - 28f + (j * 14f * 1.1f));
            }

            await Wait(1.2);
            Shot($"foraging_catches_{i / 5}");
            await Wait(3.2);
        }

        foreach (PlantKind kind in Enum.GetValues<PlantKind>())
        {
            ForageSite? plant = world.ForageSites.FirstOrDefault(s => s.Kind == ForageKind.Plant && s.Plant == kind);
            if (plant == null)
            {
                continue;
            }

            world.DebugClearZone(plant.Zone);
            world.DebugTeleport(plant.Zone, plant.Position + new Vector2(0f, 8f));
            await Wait(1.0);
            GD.Print($"{kind} {plant.Id}: prompt='{world.PromptText}'");
            Shot($"foraging_{kind}_ready");
            await Tap(GameInput.Interact);
            await Wait(4.0);
            GD.Print($"{kind} picked: ready={world.Forage.PlantReady(plant.Id, world.PlayedSeconds)} prompt='{world.PromptText}'");
            Shot($"foraging_{kind}_picked");
            if (kind == PlantKind.Berries)
            {
                world.DebugGive("herbs", 0);
            }
        }

        ForageSite barrel = world.ForageSites.First(s => s.Kind == ForageKind.Barrel && !world.DogSpots.Any(d => d.Zone == s.Zone && Math.Abs(d.Position.X - s.Position.X) < 200f) && !world.City.Zones[s.Zone].Containers.Any(c => Math.Abs(c.UsePoint.X - s.Position.X) < 200f));
        world.DebugClearZone(barrel.Zone);
        world.DebugTeleport(barrel.Zone, barrel.Position + new Vector2(18f, 8f));
        await Wait(1.0);
        GD.Print($"barrel {barrel.Id} empty: prompt='{world.PromptText}'");
        Shot("foraging_barrel_empty");
        world.DebugStorm();
        world.DebugFillBarrels();
        await Wait(1.5);
        GD.Print($"barrel water={world.Forage.Water(barrel.Id)} prompt='{world.PromptText}'");
        Shot("foraging_barrel_full");
        await Tap(GameInput.Interact);
        await Wait(3.0);
        GD.Print($"barrel after: water={world.Forage.Water(barrel.Id)}");

        world.DebugGive("snare", 1);
        // A snare is only taken near the back of the street or its far side, so the pond's own line will not do.
        world.DebugTeleport(pond.Zone, new Vector2(pond.Position.X + 120f, CityMap.FloorTop + 40f));
        await Wait(0.8);
        int slot = Array.FindIndex(world.Local.Bag.Slots, s => s != null && s.Id == "snare");
        world.UseSlot(slot);
        await Wait(0.5);
        world.DebugTeleport(pond.Zone, world.Forage.Snares[0].Position + new Vector2(-26f, 4f));
        await Wait(0.8);
        GD.Print($"snares={world.Forage.Snares.Count}");
        Shot("foraging_snare_set");
        world.DebugAgeSnares(1500);
        await Wait(1.5);
        GD.Print($"snare prompt='{world.PromptText}'");
        Shot("foraging_snare_caught");
        await Tap(GameInput.Interact);
        await Wait(2.0);
        GD.Print($"snare checked: bag {string.Join(",", world.Local.Bag.Slots.Where(s => s != null).Select(s => $"{s!.Id}x{s.Count}"))}");
        Shot("foraging_snare_checked");

        ForageSite? wreck = world.ForageSites.FirstOrDefault(s => s.Kind == ForageKind.Wreck);
        if (wreck != null)
        {
            world.DebugClearZone(wreck.Zone);
            world.DebugTeleport(wreck.Zone, wreck.Position + new Vector2(0f, 14f));
            await Wait(1.0);
            GD.Print($"wreck {wreck.Id}: prompt='{world.PromptText}'");
            Shot("foraging_wreck");
        }
    }

    private void ForageSheet()
    {
        int scale = 2;
        List<Texture2D> row1 = [ForageArt.Pond(0), ForageArt.Pond(1), ForageArt.Pond(2)];
        List<Texture2D> row2 = [];
        foreach (PlantKind kind in Enum.GetValues<PlantKind>())
        {
            row2.Add(ForageArt.Plant(kind, 0));
        }

        List<Texture2D> row3 = [ForageArt.Barrel(), ForageArt.SnareSet(null), .. Enum.GetValues<SnareGame>().Select(g => ForageArt.SnareSet(g)), ForageArt.Bobber(), ForageArt.Bobber(true)];
        List<Texture2D> row4 = Enum.GetValues<CatchLook>().Take(8).Select(l => ForageArt.Catch(l, false)).ToList();
        List<Texture2D> row5 = Enum.GetValues<CatchLook>().Skip(8).Select(l => ForageArt.Catch(l, false)).ToList();
        List<Texture2D> row6 = Enum.GetValues<CatchLook>().Where(CatchNode.Flops).Select(l => ForageArt.Catch(l, true)).ToList();
        List<Texture2D> row7 = ItemCatalogHarvest.All.Select(i => (Texture2D)ItemIcons.Icon(i.Id).ToTexture()).ToList();
        Image sheet = Image.CreateEmpty(640 * scale, 360 * scale, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.45f, 0.5f, 0.45f));
        int y = 0;
        foreach (List<Texture2D> row in new[] { row1, row2, row3, row4, row5, row6, row7 })
        {
            int x = 4;
            int tallest = 0;
            foreach (Texture2D texture in row)
            {
                Image image = texture.GetImage();
                image.Resize(image.GetWidth() * scale, image.GetHeight() * scale, Image.Interpolation.Nearest);
                sheet.BlendRect(image, new Rect2I(Vector2I.Zero, image.GetSize()), new Vector2I(x, y + 4));
                x += image.GetWidth() + 12;
                tallest = Math.Max(tallest, image.GetHeight());
            }

            y += tallest + 12;
        }

        sheet.SavePng($"{output}/forage.png");
        GD.Print("shot forage");
    }

    // Strikes at the bite, then reels while the catch rests and lets go while it runs, until the line is out of the water.
    private async Task LandHooked(GameWorld world)
    {
        bool held = false;
        for (int i = 0; i < 600 && world.OwnLine != FishPhase.None; i++)
        {
            bool reel = world.OwnLine is FishPhase.Biting or FishPhase.Resting;
            if (reel != held)
            {
                held = reel;
                Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = reel });
            }

            await Wait(0.05);
        }

        Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = false });
    }
}
