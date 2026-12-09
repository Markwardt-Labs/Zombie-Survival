namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static readonly (PetSpecies Species, int Variant)[] petTeam = [(PetSpecies.Cat, 3), (PetSpecies.Parrot, 0), (PetSpecies.Rabbit, 1), (PetSpecies.Hamster, 0), (PetSpecies.Turtle, 2), (PetSpecies.Ferret, 1)];

    /// <summary>Adds the rows of the pets gallery part (--part=pets): every look of every species with all its clips, `--first` and `--count` pick a slice of the looks.</summary>
    private bool AddPetItems(string part, List<(string Label, List<Image> Images)> items)
    {
        if (part != "pets")
        {
            return false;
        }

        int first = int.Parse(arguments.GetValueOrDefault("first", "0"), System.Globalization.CultureInfo.InvariantCulture);
        int count = int.Parse(arguments.GetValueOrDefault("count", "200"), System.Globalization.CultureInfo.InvariantCulture);
        List<(string Label, List<Image> Images)> looks = [];
        foreach (PetSpeciesInfo info in PetCatalog.All)
        {
            for (int variant = 0; variant < info.Variants; variant++)
            {
                looks.Add(($"{info.Name} {variant}", PetArt.Clips.SelectMany(clip => Enumerable.Range(0, PetArt.FrameCount(info.Species, clip)).Select(f => PetArt.ImageOf(info.Species, variant, clip, f))).ToList()));
            }
        }

        items.AddRange(looks.Skip(first).Take(count));
        return true;
    }

    /// <summary>Keeps the middle of the screen as a frame for a contact sheet, at the size of the window, so small animals can be read.</summary>
    private void KeepCenter(string label)
    {
        Image image = GetViewport().GetTexture().GetImage();
        int width = image.GetWidth() / 2;
        int height = image.GetHeight() / 2;
        Image crop = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        crop.BlitRect(image, new Rect2I(width / 2, image.GetHeight() / 2, width, height), Vector2I.Zero);
        crop.Resize(640, 360, Image.Interpolation.Nearest);
        reel.Add((label, crop));
    }

    private async Task ReelCenter(string label, double seconds, double interval)
    {
        int count = Math.Max(1, (int)Math.Round(seconds / interval));
        for (int i = 0; i < count; i++)
        {
            await Wait(interval);
            KeepCenter($"{label} {(i + 1) * interval:0.00}s");
        }
    }

    private async Task WalkCenter(string label, string action, double seconds, double interval)
    {
        Input.ActionPress(action);
        await ReelCenter(label, seconds, interval);
        Input.ActionRelease(action);
        await Wait(0.3);
    }

    /// <summary>Befriends a stray the way a player does, brings a trail of six pets through a street, a door and the stairs, keeps some at the base and takes one along, hides them from a fight, and checks the journal page. Frames are kept as contact sheets (pt_NN_*.png) around the player so z order, shadows, facing and pops can be read in sequence.</summary>
    private async Task Pets(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(12f);
        world.Lighting.DebugBrightInteriors = !arguments.ContainsKey("dim");
        PetSheetOfSpecies();
        List<PetSpot> strays = world.DebugAllStrays();
        GD.Print($"PETS strays: {strays.Count} ({strays.Count(s => s.Indoor)} indoors) species {string.Join(", ", strays.GroupBy(s => s.Species).OrderBy(g => g.Key).Select(g => $"{g.Key} {g.Count()}"))}");
        PetSpot? stray = world.DebugFirstStray();
        if (stray == null)
        {
            GD.Print("PETS FAIL no stray in any street");
            return;
        }

        world.DebugClearZone(stray.Zone);
        world.DebugTeleport(stray.Zone, stray.Position + new Vector2(-140f, 0f));
        await Wait(1.0);
        Shot("pets_stray_far");
        world.DebugTeleport(stray.Zone, stray.Position + new Vector2(-30f, 2f));
        await Wait(1.0);
        GD.Print($"PETS stray {stray.Species}/{stray.Variant} {stray.Name} prompt='{world.PromptText}' label={world.PetLabelId}");
        Shot("pets_stray_marker");
        await Tap(GameInput.Interact);
        await ReelCenter("befriend", 2.4, 0.4);
        GD.Print($"PETS after the hold: {world.DebugPetSummary()}");
        Sheet("tame");
        bool tamed = world.Pets.Members.Count == 1;
        GD.Print($"PETS {(tamed ? "ok" : "FAIL")}: the stray was befriended");

        foreach ((PetSpecies species, int variant) in petTeam)
        {
            world.DebugBefriendPet(species, variant);
        }

        world.DebugBefriendPet(PetSpecies.Cat, 0);
        GD.Print($"PETS followers {world.Pets.FollowingCount(world.Local.DisplayName)} of {PetRules.MaxFollowing}, at base {world.Pets.BaseCount}");
        world.DebugClearZone(stray.Zone);
        float lane = CityMap.LaneY;
        world.DebugTeleport(stray.Zone, new Vector2(Math.Max(CityMap.Margin + 200f, stray.Position.X - 300f), lane));
        await Wait(1.5);
        Shot("pets_gathered");
        await WalkCenter("walk right", GameInput.Right, 4.0, 0.5);
        Sheet("street_walk");
        await WalkCenter("walk left", GameInput.Left, 3.0, 0.5);
        Sheet("street_back");
        await ReelCenter("stop", 3.0, 0.5);
        Sheet("street_settle");
        Shot("pets_settled");

        // A door and the stairs: the pets come through a moment after the player.
        BuildingInfo house = city.Buildings.First(b => b.Type == BuildingType.House && b.Street > 0);
        world.DebugClearZone(house.Street);
        world.DebugTeleport(house.Street, new Vector2(house.DoorX, CityMap.FloorTop + 40));
        await Wait(1.5);
        await Hold(GameInput.Up, 1.0);
        KeepCenter("at the door");
        Input.ActionPress(GameInput.Up);
        await ReelCenter("through the door", 2.5, 0.25);
        Input.ActionRelease(GameInput.Up);
        await Tap(GameInput.Interact);
        await ReelCenter("inside", 3.0, 0.25);
        Sheet("door");
        GD.Print($"PETS inside zone {world.Local.Zone}: {world.DebugPetSummary()}");
        PetBounds(world, "inside");
        Shot("pets_inside");
        ZoneInfo room = city.Zones[world.Local.Zone];
        GateInfo? stairs = room.Gates.FirstOrDefault(g => g.IsStairs);
        if (stairs != null)
        {
            world.DebugUseGate(stairs.Id);
            await ReelCenter("stairs", 3.5, 0.25);
            Sheet("stairs");
            GD.Print($"PETS upstairs zone {world.Local.Zone}: {world.DebugPetSummary()}");
            Shot("pets_upstairs");
        }

        // The base: take the house, leave the pets to live there, then take one along.
        world.DebugTeleport(house.Rooms[0], city.Zones[house.Rooms[0]].Arrival(city.Other(city.Gates[house.FrontGate])));
        await Wait(0.8);
        world.DebugBaseWithBoard();
        await Wait(0.4);
        int sent = world.DebugSendPetsHome();
        GD.Print($"PETS sent home {sent}, at base {world.Pets.BaseCount}");
        await Wait(1.0);
        await ReelCenter("at base", 4.0, 0.5);
        Sheet("base");
        PetBounds(world, "base");
        Shot("pets_base");
        // A pet asleep on the arrival point would stand in the prompt of the door, so the one farthest from it is taken.
        Vector2 doorSpot = city.Zones[house.Rooms[0]].Arrival(city.Other(city.Gates[house.FrontGate]));
        PetActor? friend = world.PetFigures.Values.OrderByDescending(p => p.Position.DistanceTo(doorSpot)).FirstOrDefault();
        if (friend != null)
        {
            world.DebugTeleport(friend.Zone, friend.Position + new Vector2(-20f, 2f));
            await Wait(1.0);
            GD.Print($"PETS near a pet at the base: prompt='{world.PromptText}' label={world.PetLabelId}");
            Shot("pets_base_marker");
            int before = world.Pets.FollowingCount(world.Local.DisplayName);
            await Tap(GameInput.Interact);
            await Wait(0.6);
            GD.Print($"PETS {(world.Pets.FollowingCount(world.Local.DisplayName) == before + 1 ? "ok" : "FAIL")}: E took a pet of the base along");
        }

        // A fight: the pets hide, then come back.
        world.DebugBefriendPet(PetSpecies.Kitten, 2);
        world.DebugSpawn(2, ZombieKind.Walker, 150f, true);
        await ReelCenter("fight", 3.0, 0.5);
        world.DebugClearZone(world.Local.Zone);
        await ReelCenter("calm", 5.0, 1.0);
        Sheet("fight");
        GD.Print($"PETS after the fight: {world.DebugPetSummary()}");

        // The journal page at every interface size.
        GameSettings settings = GameSettings.Current;
        foreach (int percent in new[] { 100, 125, 150 })
        {
            settings.UiScalePercent = percent;
            world.Hud.OpenJournalTab(7);
            await Wait(0.4);
            TourPanelFits(world, $"journal pets {percent}");
            Shot($"pets_journal_{percent}");
            world.Hud.CloseMenu();
            await Wait(0.2);
        }

        settings.UiScalePercent = 100;
        world.Lighting.Cycle.Set(23f);
        await Wait(1.0);
        Shot("pets_night");
    }

    // Reports every figure that stands where nothing may stand, which would show as a pet in a wall or outside the room.
    private void PetBounds(GameWorld world, string label)
    {
        ZoneInfo zone = world.City.Zones[world.Local.Zone];
        foreach (PetActor pet in world.PetFigures.Values)
        {
            bool inside = zone.Floor.Grow(2f).HasPoint(pet.Position) && zone.CanStandBody(pet.Position);
            GD.Print($"PETS {(inside ? "ok" : "FAIL")}: {label} {pet.PetName} {pet.State} at {pet.Position} player {world.Local.Position} floor {zone.Floor}");
        }
    }

    // A sheet of every species in its first look, standing and walking, in a single picture.
    private void PetSheetOfSpecies()
    {
        int scale = 4;
        Image sheet = Image.CreateEmpty(1280, 360, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.3f, 0.3f, 0.34f));
        int x = 8;
        foreach (PetSpeciesInfo info in PetCatalog.All)
        {
            foreach (PetClip clip in new[] { PetClip.Idle, PetClip.Walk })
            {
                Image frame = (Image)PetArt.ImageOf(info.Species, 0, clip, 0).Duplicate();
                frame.Resize(frame.GetWidth() * scale, frame.GetHeight() * scale, Image.Interpolation.Nearest);
                sheet.BlendRect(frame, new Rect2I(Vector2I.Zero, frame.GetSize()), new Vector2I(x, 340 - frame.GetHeight()));
                x += frame.GetWidth() + 6;
            }
        }

        sheet.SavePng($"{output}/pets_species.png");
        GD.Print($"shot pets_species ({x} px wide)");
    }

    /// <summary>Opt in group of the visual tour: the pets page of the journal at every interface size, every species lined up in a street and the stray census.</summary>
    private async Task TourPets(GameWorld world)
    {
        GameSettings settings = GameSettings.Current;
        CityMap city = world.City;
        world.Lighting.Cycle.Set(13f);
        PetSpot? stray = world.DebugFirstStray();
        int zone = stray?.Zone ?? city.StartZone;
        world.DebugClearZone(zone);
        world.DebugTeleport(zone, new Vector2(700f, CityMap.LaneY));
        await Wait(0.6);
        foreach (PetSpeciesInfo info in PetCatalog.All.Take(PetRules.MaxFollowing))
        {
            world.DebugBefriendPet(info.Species, 0);
        }

        await Wait(2.0);
        Shot("tour_pets_street");
        foreach (int percent in new[] { 100, 125, 150 })
        {
            settings.UiScalePercent = percent;
            world.Hud.OpenJournalTab(7);
            await Wait(0.4);
            bool fits = TourPanelFits(world, $"journal pets {percent}");
            Shot($"tour_pets_journal_{percent}");
            GD.Print($"TOUR {(fits ? "ok" : "FAIL")}: pets journal page {percent}");
            world.Hud.CloseMenu();
            await Wait(0.2);
        }

        settings.UiScalePercent = 100;
    }
}
