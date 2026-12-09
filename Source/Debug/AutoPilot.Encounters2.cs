namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static readonly (EncounterKind Kind, string[] Middle, string[] After)[] twelfth =
    [
        (EncounterKind.QuarantineFamily, [], ["done"]),
        (EncounterKind.TippedAmbulance, [], ["done"]),
        (EncounterKind.RefugeeBus, [], ["done"]),
        (EncounterKind.KeypadDrop, ["k1", "k2"], ["k1", "k2", "k3", "done"]),
        (EncounterKind.WindowShop, ["a"], ["a", "b", "done"]),
        (EncounterKind.WallDog, [], ["done"]),
        (EncounterKind.LoudspeakerTruck, [], ["done"]),
        (EncounterKind.BurningCar, [], ["done"]),
        (EncounterKind.SniperPerch, [], ["done"]),
        (EncounterKind.MemorialWall, [], ["done"]),
    ];

    /// <summary>Stages each of the ten street vignettes of the twelfth round, shoots it before, part way and after, and plays the keypad puzzle, a swap and a hold through the real interaction (`--part=sheet|play|hostiles|events|base`, `--only=Kind`).</summary>
    private async Task Encounters2(GameWorld world)
    {
        string[] parts = arguments.GetValueOrDefault("part", "sheet,play,hostiles,events,base").Split(',');
        string only = arguments.GetValueOrDefault("only", string.Empty);
        world.Lighting.Cycle.Set(12f);
        List<ZoneInfo> streets = [.. world.City.Zones.Where(z => z.Kind == ZoneKind.Street && z.Width > 5000f).OrderByDescending(z => z.Width).Take(2)];
        ZoneInfo street = streets[0];
        List<(EncounterKind Kind, EncounterPlan Plan, string[] Middle, string[] After)> staged = [];
        int index = 0;
        foreach ((EncounterKind kind, string[] middle, string[] after) in twelfth.Where(t => only.Length == 0 || t.Kind.ToString() == only))
        {
            EncounterPlan? plan = world.DebugStageEncounter(kind, streets[index / 5 % streets.Count].Id, 700f + ((index % 5) * 800f), index);
            GD.Print($"encounters2: {kind} {(plan == null ? "no place" : $"at {plan.Anchor} spots {string.Join(",", plan.Spots.Select(s => s.Id))}")}");
            if (plan != null)
            {
                staged.Add((kind, plan, middle, after));
            }

            index++;
        }

        if (parts.Contains("sheet"))
        {
            foreach ((EncounterKind kind, EncounterPlan plan, string[] middle, string[] after) in staged)
            {
                string name = kind.ToString().ToLowerInvariant();
                world.DebugClearZone(plan.Zone);
                world.DebugTeleport(plan.Zone, new Vector2(plan.Anchor.X - 40f, CityMap.LaneY));
                await Wait(1.3);
                Shot($"enc2_{name}_a");
                if (middle.Length > 0)
                {
                    world.DebugEncounterFlags(plan, middle);
                    await Wait(0.6);
                    Shot($"enc2_{name}_b");
                }

                world.DebugEncounterFlags(plan, after);
                await Wait(0.8);
                Shot($"enc2_{name}_c");
            }
        }

        if (parts.Contains("play"))
        {
            await PlayTwelfth(world, street);
        }

        if (parts.Contains("hostiles"))
        {
            await GangShots(world);
        }

        if (parts.Contains("events"))
        {
            await TwelfthEvents(world);
        }

        if (parts.Contains("base"))
        {
            await TwelfthBase(world);
        }
    }

    private async Task PlayTwelfth(GameWorld world, ZoneInfo street)
    {
        List<EncounterPlan> plans = [.. world.StreetEncounters.Plans.Where(p => p.Index >= 900)];
        foreach ((EncounterKind kind, string item) in new[] { (EncounterKind.QuarantineFamily, "water"), (EncounterKind.MemorialWall, string.Empty), (EncounterKind.WallDog, string.Empty), (EncounterKind.SniperPerch, string.Empty), (EncounterKind.BurningCar, "water") })
        {
            EncounterPlan? plan = plans.FirstOrDefault(p => p.Kind == kind && !world.StreetEncounters.State(p).Done);
            if (plan == null)
            {
                continue;
            }

            if (item.Length > 0)
            {
                world.DebugGive(item, 3);
            }

            world.DebugClearZone(plan.Zone);
            world.DebugTeleport(plan.Zone, plan.Spots[0].Point + new Vector2(-8f, 2f));
            await Wait(0.9);
            GD.Print($"encounters2: {kind} prompt='{world.PromptText}'");
            Shot($"enc2_play_{kind.ToString().ToLowerInvariant()}_prompt");
            await Tap(GameInput.Interact);
            await Wait(6.5);
            GD.Print($"encounters2: {kind} done={world.StreetEncounters.State(plan).Done}");
            Shot($"enc2_play_{kind.ToString().ToLowerInvariant()}_after");
        }

        EncounterPlan? keypad = plans.FirstOrDefault(p => p.Kind == EncounterKind.KeypadDrop);
        if (keypad != null)
        {
            world.DebugClearZone(keypad.Zone);
            IReadOnlyList<int> order = KeypadDropEncounter.Order(keypad);
            string[] colors = ["red", "green", "blue"];
            foreach (int pressed in order)
            {
                EncounterSpot spot = keypad.Spots.First(s => s.Id == colors[pressed]);
                world.DebugTeleport(keypad.Zone, spot.Point);
                await Wait(0.7);
                GD.Print($"encounters2: keypad prompt='{world.PromptText}'");
                await Tap(GameInput.Interact);
                await Wait(1.2);
            }

            world.DebugTeleport(keypad.Zone, keypad.Spots.First(s => s.Id == "crate").Point);
            await Wait(0.8);
            GD.Print($"encounters2: keypad steps={KeypadDropEncounter.Steps(world.StreetEncounters.State(keypad))} prompt='{world.PromptText}'");
            Shot("enc2_play_keypad_ready");
        }
    }
}

public partial class AutoPilot
{
    /// <summary>Paints the hostile gangs on a contact sheet: a row for the plain raiders and one for each gang, a raider and a leader in each district, through the same art path the game uses (`enc2_gangs.png`).</summary>
    private async Task GangShots(GameWorld world)
    {
        HostileGang[] gangs = Enum.GetValues<HostileGang>();
        District[] districts = Enum.GetValues<District>();
        Image first = ArtLibrary.Hostile(HostileKind.Raider, 1, District.Suburbs).Idle[0].GetImage();
        int tw = first.GetWidth() * 2;
        int th = first.GetHeight() * 2;
        Image sheet = Image.CreateEmpty(tw * districts.Length * 2, th * gangs.Length, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.22f, 0.22f, 0.25f));
        for (int row = 0; row < gangs.Length; row++)
        {
            for (int column = 0; column < districts.Length; column++)
            {
                foreach ((HostileKind kind, int offset) in new[] { (HostileKind.Raider, 0), (HostileKind.Leader, 1) })
                {
                    Image figure = ArtLibrary.Hostile(kind, HostileGangs.Join(1 + (column % 4), gangs[row]), districts[column]).Idle[0].GetImage();
                    figure.Resize(tw, th, Image.Interpolation.Nearest);
                    sheet.BlendRect(figure, new Rect2I(0, 0, tw, th), new Vector2I(((column * 2) + offset) * tw, row * th));
                }
            }
        }

        sheet.SavePng($"{output}/enc2_gangs.png");
        GD.Print($"encounters2: gangs {string.Join(",", gangs.Select(g => HostileGangs.NameOf(g)))}");
        await Wait(0.1);
    }

    /// <summary>Shows the prop scene of each of the six twelfth wave events on a street at three moments (`enc2_event_KIND_a|b|c.png`), the searchlight at night, and prints the scene count.</summary>
    private async Task TwelfthEvents(GameWorld world)
    {
        int step = 0;
        foreach (WorldSceneKind kind in new[] { WorldSceneKind.SearchBeam, WorldSceneKind.TannoyHorn, WorldSceneKind.PyrePlume, WorldSceneKind.DroneFlyby, WorldSceneKind.SparkPole, WorldSceneKind.PoundedDoor })
        {
            step++;
            world.Lighting.Cycle.Set(kind == WorldSceneKind.SearchBeam ? 22f : 12f);
            world.DebugClearZone(0);
            world.DebugHeal();
            world.DebugTeleport(0, new Vector2(900f + (step * 700f), 262f));
            await Wait(0.5);
            WorldScene? scene = world.DebugScene(kind, 70f);
            if (scene == null)
            {
                GD.Print($"ENCOUNTERS2 FAIL: scene {kind} not shown");
                continue;
            }

            foreach (string tag in new[] { "a", "b", "c" })
            {
                await Wait(0.45);
                Shot($"enc2_event_{kind}_{tag}");
            }

            GD.Print($"encounters2: scene {kind} anchor={WorldSceneRules.AnchorOf(kind)} count={world.DebugLocalView.SceneCount}");
        }
    }

    /// <summary>Builds the eight projects that own a decor prop in the manor base, checks that none of the decor stood before the projects were built, and shoots each decor prop where it stands (`enc2_base_PROP.png`).</summary>
    private async Task TwelfthBase(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = true;
        world.Lighting.Cycle.Set(12f);
        world.DebugMuteStory();
        world.DebugCampaign(c => c.SetBase(city.Manor.BuildingId));
        await Wait(0.6);
        BaseProp[] decor = [BaseProp.PotRail, BaseProp.CoalBin, BaseProp.WoodStack, BaseProp.PinMap, BaseProp.MedCabinet, BaseProp.Scarecrow, BaseProp.DogBowl, BaseProp.RosterBoard];
        int before = world.BaseSpots.Count(s => decor.Contains(s.Prop));
        GD.Print($"encounters2: decor before projects {before}");
        if (before != 0)
        {
            GD.Print("ENCOUNTERS2 FAIL: decor shown before its project is built");
        }

        string[] owners = [BaseProjects.Kitchen, BaseProjects.Forge, BaseProjects.HearthRoom, BaseProjects.RadioRoom, BaseProjects.Infirmary, BaseProjects.Garden, BaseProjects.Kennel, BaseProjects.BunkRoom];
        world.DebugCampaign(c =>
        {
            foreach (string id in owners)
            {
                c.AddProject(id);
            }
        });
        await Wait(1.0);
        foreach (BaseProp prop in decor)
        {
            BaseSpot? spot = world.BaseSpots.FirstOrDefault(s => s.Prop == prop);
            GD.Print($"encounters2: decor {prop} {(spot == null ? "no place" : $"zone {spot.Zone} at {spot.Foot}")}");
            if (spot == null)
            {
                continue;
            }

            world.DebugTeleport(spot.Zone, new Vector2(spot.Foot.X, Math.Min(spot.Foot.Y + 40f, city.Zones[spot.Zone].Floor.End.Y - 14f)));
            await Wait(0.8);
            world.EndTalk(null);
            Shot($"enc2_base_{prop}");
        }
    }
}
