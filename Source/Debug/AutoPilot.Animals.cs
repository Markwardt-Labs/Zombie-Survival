namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Paints a sheet of every breed in every pose, befriends a stray with food, shows a bark warning and a bite, a sniff at a stash and the guard at the base gate.</summary>
    private async Task Animals(GameWorld world)
    {
        DogSheet();
        CityMap city = world.City;
        world.Lighting.Cycle.Set(12f);
        DogSpot spot = world.DogSpots[0];
        GD.Print($"strays: {string.Join(", ", world.DogSpots.Select(s => $"{s.Id} {s.District} {s.Name} {s.Breed} zone {s.Zone} at {s.Position}"))}");
        world.DebugClearZone(spot.Zone);
        world.DebugTeleport(spot.Zone, spot.Position + new Vector2(-150f, 0f));
        await Wait(1.0);
        Shot("animals_stray");
        world.DebugGive("beans", 3);
        world.DebugTeleport(spot.Zone, spot.Position + new Vector2(-40f, 0f));
        await Wait(0.8);
        GD.Print($"prompt='{world.PromptText}'");
        Shot("animals_offer");
        await Tap(GameInput.Interact);
        await Wait(0.9);
        Shot("animals_befriending");
        await Wait(2.4);
        GD.Print($"befriended: {world.DebugDogSummary()}");
        Shot("animals_befriended");

        world.DebugTeleport(spot.Zone, spot.Position + new Vector2(300f, 0f));
        await Wait(1.5);
        world.DebugSpawn(1, ZombieKind.Walker, 235f, false);
        await Wait(1.2);
        Shot("animals_bark");
        await Wait(1.0);
        Shot("animals_bark_marker");
        world.DebugClearZone(spot.Zone);
        await Wait(1.0);
        world.DebugSpawn(2, ZombieKind.Walker, 130f, true);
        for (int i = 0; i < 6; i++)
        {
            world.Local.Health = 100f;
            await Wait(0.7);
            if (i == 1 || i == 3)
            {
                Shot($"animals_bite_{i}");
            }
        }

        GD.Print($"after fight: {world.DebugDogSummary()} zombies={world.DebugZombieCounts().Alive}");
        world.DebugClearZone(spot.Zone);

        ZoneInfo street = city.Zones[spot.Zone];
        ContainerInfo? box = street.Containers.FirstOrDefault();
        if (box != null)
        {
            world.DebugTeleport(street.Id, box.UsePoint + new Vector2(-30f, 6f));
            await Wait(3.5);
            GD.Print($"street sniff at {box.Kind} {box.UsePoint}: {world.DebugDogSummary()}");
            Shot("animals_sniff_street");
        }

        SecretPlan? plan = world.Secrets.FirstOrDefault();
        if (plan != null)
        {
            world.DebugClearZombies(plan.Building);
            world.DebugTeleport(plan.Zone, plan.Use + new Vector2(-60f, 4f));
            await Wait(3.5);
            GD.Print($"sniff at {plan.Kind} {plan.Use}: {world.DebugDogSummary()} me='{world.Local.DisplayName}' marker={world.DogFigures.Values.FirstOrDefault()?.GetNodeOrNull<DogMarker>("DogMarker")?.Visible}");
            Shot("animals_sniff");
            await Wait(1.0);
            Shot("animals_sniff_2");
        }

        BuildingInfo home = city.Buildings[city.Sources[SourceKind.Food]];
        ZoneInfo room = city.Zones[home.Rooms[0]];
        world.DebugTeleport(room.Id, room.Floor.GetCenter());
        await Wait(0.4);
        world.CampaignAction("base");
        await Wait(0.4);
        int sent = world.DebugDogsGuard();
        GD.Print($"base={world.Campaign.Base} sent={sent} {world.DebugDogSummary()}");
        world.DebugDogAdoptAll();
        await Wait(1.0);
        GameWorldPost(world);
        await Wait(2.0);
        Shot("animals_guard");
        GD.Print($"guard: {world.DebugDogSummary()}");
        world.DebugTeleport(home.Street, new Vector2(home.DoorX, CityMap.LaneY + 24));
        await Wait(0.8);
        Shot("animals_gate_outside");
    }

    private static void GameWorldPost(GameWorld world)
    {
        (int Zone, Vector2 Position)? post = world.DogPost(0);
        if (post != null)
        {
            world.DebugTeleport(post.Value.Zone, post.Value.Position + new Vector2(-70f, 0f));
        }
    }

    private void DogSheet()
    {
        DogBreed[] breeds = Enum.GetValues<DogBreed>();
        int columns = 10;
        int scale = 3;
        Image sheet = Image.CreateEmpty(columns * DogArt.Width * scale, breeds.Length * DogArt.Height * scale, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.45f, 0.5f, 0.55f));
        for (int row = 0; row < breeds.Length; row++)
        {
            DogFrames frames = DogArt.Frames(breeds[row]);
            List<Texture2D> list = [frames.Idle[0], .. frames.Walk, frames.Sit[0], frames.Sit.Length > 1 ? frames.Sit[1] : frames.Sit[0], frames.Bark[0], frames.Bite[0], frames.Down[0]];
            for (int i = 0; i < list.Count && i < columns; i++)
            {
                Image image = list[i].GetImage();
                image.Resize(image.GetWidth() * scale, image.GetHeight() * scale, Image.Interpolation.Nearest);
                sheet.BlendRect(image, new Rect2I(Vector2I.Zero, image.GetSize()), new Vector2I(i * DogArt.Width * scale, row * DogArt.Height * scale));
            }
        }

        sheet.SavePng($"{output}/dogs.png");
        GD.Print("shot dogs");
    }
}
