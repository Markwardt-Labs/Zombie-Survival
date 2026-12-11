namespace Markwardt.ZombieSurvival;

/// <summary>Drives a game by script for headless verification: starts it, moves around, takes screenshots and quits.</summary>
public sealed partial class AutoPilot : Node
{
    private readonly Boot boot;

    private readonly string scenario;

    private readonly string output;

    private readonly Dictionary<string, string> arguments;

    private AutoPilot(Boot boot, Dictionary<string, string> arguments)
    {
        this.boot = boot;
        this.arguments = arguments;
        scenario = arguments["auto"];
        output = arguments.GetValueOrDefault("out", "/tmp/zs-shots");
        if (arguments.TryGetValue("uiscale", out string? percent))
        {
            GameSettings.Current.UiScalePercent = int.Parse(percent, System.Globalization.CultureInfo.InvariantCulture);
        }
    }

    /// <summary>Creates a pilot when the command line asks for one with `-- --auto=name`.</summary>
    public static AutoPilot? FromArguments(Boot boot)
    {
        Dictionary<string, string> arguments = [];
        foreach (string argument in OS.GetCmdlineUserArgs())
        {
            string trimmed = argument.TrimStart('-');
            int split = trimmed.IndexOf('=', StringComparison.Ordinal);
            arguments[split < 0 ? trimmed : trimmed[..split]] = split < 0 ? "1" : trimmed[(split + 1)..];
        }

        return arguments.ContainsKey("auto") ? new AutoPilot(boot, arguments) : null;
    }

    public override async void _Ready()
    {
        DirAccess.MakeDirRecursiveAbsolute(output);
        try
        {
            await Run();
        }
        catch (Exception exception)
        {
            GD.PrintErr($"autopilot failed: {exception}");
        }

        GetTree().Quit();
    }

    private async Task Wait(double seconds)
        => await ToSignal(GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);

    private void Shot(string name)
    {
        Image image = GetViewport().GetTexture().GetImage();
        image.SavePng($"{output}/{name}.png");
        GD.Print($"shot {name}");
    }

    private async Task<GameWorld> Start()
    {
        int seed = int.Parse(arguments.GetValueOrDefault("seed", "12345"), System.Globalization.CultureInfo.InvariantCulture);
        string slotName = arguments.GetValueOrDefault("slot", scenario is "soak" or "soakload" ? soakSlot : string.Empty);
        SaveData? save = scenario == "soak" || slotName.Length == 0 ? null : SaveStore.Read(slotName);
        GameWorld world = boot.StartGame(new GameSession
        {
            Save = save,
            SlotName = slotName,
            Mode = arguments.ContainsKey("join") ? SessionMode.Client : SessionMode.Host,
            PlayerName = arguments.GetValueOrDefault("name", "Tester"),
            Seed = save?.Seed ?? seed,
            Difficulty = Enum.TryParse(arguments.GetValueOrDefault("difficulty", "Normal"), true, out DifficultyLevel level) ? level : DifficultyLevel.Normal,
            OpenToNetwork = arguments.ContainsKey("host"),
            Port = int.Parse(arguments.GetValueOrDefault("port", "7777"), System.Globalization.CultureInfo.InvariantCulture),
            Address = arguments.GetValueOrDefault("join", "127.0.0.1"),
            StartHour = arguments.TryGetValue("hour", out string? hour) ? float.Parse(hour, System.Globalization.CultureInfo.InvariantCulture) : null,
            Look = arguments.ContainsKey("join") ? new SurvivorLook { Shirt = 1, Female = true } : arguments.ContainsKey("female") ? new SurvivorLook { Female = true, HairStyle = 2, Shirt = 9 } : new SurvivorLook(),
        });
        for (int i = 0; i < 600 && !world.IsReady; i++)
        {
            await Wait(0.1);
        }

        await Wait(0.5);
        if (arguments.ContainsKey("debug-blockers"))
        {
            world.DebugShowBlockers();
        }

        if (scenario is not ("unlocks" or "locations"))
        {
            world.DebugUnlockAll();
        }

        return world;
    }

    /// <summary>Paints facades of the kinds named by --kinds (default all) for several seeds into one sheet, a row per kind.</summary>
    /// <summary>Paints the walk, sprint and search frames of a survivor, unarmed and with a bat and a knife, into one sheet.</summary>
    private void MotionGallery()
    {
        WeaponStyle[] weapons = [WeaponStyle.None, WeaponStyle.Bat, WeaponStyle.Knife];
        SurvivorLook look = new() { Female = false, HairStyle = 1, HairColor = 1, Shirt = 2, Pant = 1, Skin = 2 };
        Image sheet = Image.CreateEmpty(6 * FigureSheet.FrameSize.X * 2, weapons.Length * 3 * FigureSheet.FrameSize.Y * 2, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.45f, 0.5f, 0.55f));
        for (int w = 0; w < weapons.Length; w++)
        {
            FigureFrames frames = ArtLibrary.Survivor(look, weapons[w]);
            Texture2D[][] rows = [frames.Walk, frames.Sprint, frames.Search];
            for (int r = 0; r < rows.Length; r++)
            {
                for (int i = 0; i < rows[r].Length && i < 6; i++)
                {
                    Image image = rows[r][i].GetImage();
                    image.Resize(image.GetWidth() * 2, image.GetHeight() * 2, Image.Interpolation.Nearest);
                    sheet.BlendRect(image, new Rect2I(Vector2I.Zero, image.GetSize()), new Vector2I(i * FigureSheet.FrameSize.X * 2, ((w * 3) + r) * FigureSheet.FrameSize.Y * 2));
                }
            }
        }

        sheet.SavePng($"{output}/motions.png");
        GD.Print("shot motions");
    }

    private void Gallery()
    {
        string[] names = arguments.GetValueOrDefault("kinds", string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries);
        BuildingKind[] kinds = names.Length == 0 ? Enum.GetValues<BuildingKind>() : names.Select(Enum.Parse<BuildingKind>).ToArray();
        int count = int.Parse(arguments.GetValueOrDefault("count", "4"), System.Globalization.CultureInfo.InvariantCulture);
        int ruin = int.Parse(arguments.GetValueOrDefault("ruin", "0"), System.Globalization.CultureInfo.InvariantCulture);
        Image sheet = Image.CreateEmpty(count * 260, kinds.Length * 232, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.45f, 0.58f, 0.75f));
        for (int row = 0; row < kinds.Length; row++)
        {
            Vector2I range = FacadePainter.WidthRange(kinds[row]);
            for (int i = 0; i < count; i++)
            {
                FacadeResult facade = FacadePainter.Paint(new FacadeSpec { Kind = kinds[row], Seed = 11 + (i * 7), Width = range.X + ((range.Y - range.X) * i / Math.Max(1, count - 1)), Ruin = ruin });
                Image image = facade.Texture.GetImage();
                sheet.BlendRect(image, new Rect2I(Vector2I.Zero, image.GetSize()), new Vector2I((i * 260) + 4, ((row + 1) * 232) - image.GetHeight() - 2));
            }
        }

        sheet.SavePng($"{output}/gallery.png");
        GD.Print($"shot gallery ({kinds.Length} kinds)");
    }

    /// <summary>Paints every prop whose id is in --ids (comma separated) or, by default, all props starting at --first for --count, into one sheet, three variants each.</summary>
    private void PropGallery()
    {
        string[] ids = arguments.TryGetValue("ids", out string? list)
            ? list.Split(',', StringSplitOptions.RemoveEmptyEntries)
            : PropCatalog.All.Where(p => !p.Id.StartsWith("manor_", StringComparison.Ordinal)).Select(p => p.Id).Skip(int.Parse(arguments.GetValueOrDefault("first", "0"), System.Globalization.CultureInfo.InvariantCulture)).Take(int.Parse(arguments.GetValueOrDefault("count", "24"), System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        int perRow = 2;
        int cellW = 360;
        int cellH = 96;
        int rows = (ids.Length + perRow - 1) / perRow;
        Image sheet = Image.CreateEmpty(perRow * cellW, rows * cellH, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.32f, 0.3f, 0.34f));
        for (int i = 0; i < ids.Length; i++)
        {
            int x = (i % perRow) * cellW;
            int y0 = (i / perRow) * cellH;
            PropDef def = PropCatalog.Get(ids[i]);
            for (int variant = 0; variant < 3; variant++)
            {
                Image image = ArtLibrary.Prop(def, variant).GetImage();
                sheet.BlendRect(image, new Rect2I(Vector2I.Zero, image.GetSize()), new Vector2I(x + 4, y0 + cellH - image.GetHeight() - 4));
                x += def.Width + 6;
            }
        }

        sheet.SavePng($"{output}/props.png");
        GD.Print($"shot props ({ids.Length}): {string.Join(",", ids)}");
    }

    /// <summary>Paints the north alley openings and south fence gaps of consecutive ids into one sheet.</summary>
    private void AlleyGallery()
    {
        int count = int.Parse(arguments.GetValueOrDefault("count", "12"), System.Globalization.CultureInfo.InvariantCulture);
        int first = int.Parse(arguments.GetValueOrDefault("first", "0"), System.Globalization.CultureInfo.InvariantCulture);
        int perRow = 6;
        int rows = (count + perRow - 1) / perRow;
        Image sheet = Image.CreateEmpty(perRow * 80, rows * 270, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.45f, 0.58f, 0.75f));
        for (int i = 0; i < count; i++)
        {
            Image north = ArtLibrary.AlleyNorth(first + i).GetImage();
            int x = (i % perRow) * 80;
            int y = (i / perRow) * 270;
            sheet.BlendRect(north, new Rect2I(Vector2I.Zero, north.GetSize()), new Vector2I(x + 4, y));
            Image gap = ArtLibrary.FenceGapAlley(first + i, BarrierStyle.ChainLink).GetImage();
            sheet.BlendRect(gap, new Rect2I(Vector2I.Zero, gap.GetSize()), new Vector2I(x, y + 175));
        }

        sheet.SavePng($"{output}/alleys.png");
        GD.Print($"shot alleys ({count})");
    }

    private async Task Run()
    {
        if (scenario == "startup")
        {
            await Startup();
            return;
        }

        if (scenario == "screens")
        {
            await Screens();
            return;
        }

        if (scenario == "menu")
        {
            if (arguments.TryGetValue("scene", out string? sceneName) && Enum.TryParse(sceneName, true, out SceneKind picked))
            {
                MenuBackdrop.SceneOverride = picked;
            }

            if (arguments.TryGetValue("hour", out string? hourText) && float.TryParse(hourText, System.Globalization.CultureInfo.InvariantCulture, out float hour))
            {
                MenuBackdrop.HourOverride = hour;
            }

            boot.ShowMenu(null);
            await Wait(3.0);
            Shot(MenuBackdrop.SceneOverride is { } shown ? $"menu_{shown}" : "menu");
            return;
        }

        if (scenario == "musicmenus")
        {
            await MusicMenus();
            return;
        }

        if (scenario == "audit")
        {
            Audit();
            return;
        }

        if (scenario == "gallery")
        {
            Gallery();
            return;
        }

        if (scenario == "varietygallery")
        {
            VarietyGallery();
            return;
        }

        if (scenario == "worldcontent" && arguments.GetValueOrDefault("part", "all") != "scenes")
        {
            WorldContentSheets();
            return;
        }

        if (UndergroundIsSheet())
        {
            UndergroundSheets();
            return;
        }

        if (scenario == "variety" && arguments.GetValueOrDefault("part", "gallery") != "rooms")
        {
            VarietyDump();
            return;
        }

        if (scenario == "variety18" && arguments.GetValueOrDefault("part", "sheet") == "sheet")
        {
            Variety18Sheets();
            return;
        }

        if (scenario == "peoplecontent")
        {
            PeopleContentDump();
            return;
        }

        if (scenario == "weaponsidle")
        {
            WeaponsIdleDump();
            return;
        }

        if (scenario == "landmarkgallery")
        {
            LandmarkGallery();
            return;
        }

        if (scenario == "propgallery")
        {
            PropGallery();
            return;
        }

        if (scenario == "zombiegallery")
        {
            ZombieGallery();
            return;
        }

        if (scenario == "motiongallery")
        {
            MotionGallery();
            return;
        }

        if (scenario == "bugsfigures")
        {
            await BugFigures();
            return;
        }

        if (scenario == "wounds")
        {
            await Wounds();
            return;
        }

        if (scenario == "alleygallery")
        {
            AlleyGallery();
            return;
        }

        if (scenario == "balance")
        {
            BalanceAudit();
            return;
        }

        if (scenario == "progress")
        {
            await ProgressMenu();
        }

        if (scenario == "uiscale")
        {
            await UiScaleMenu();
        }

        if ((scenario == "ui16" && arguments.GetValueOrDefault("part", "all") is "menus") || (scenario == "hud17" && arguments.GetValueOrDefault("part", "all") is "settings"))
        {
            await Ui16Menus();
            return;
        }

        if (scenario == "newgame")
        {
            await NewGameFlow();
            return;
        }

        GameWorld world = await Start();
        switch (scenario)
        {
            case "progress":
                await ProgressTour(world);
                break;
            case "basevisuals":
                if (arguments.GetValueOrDefault("part", "all") is "all" or "base")
                {
                    await BaseVisuals(world);
                }

                if (arguments.GetValueOrDefault("part", "all") is "all" or "projects")
                {
                    await BaseProjectsTour(world);
                }

                break;
            case "variety":
                await VarietyRooms(world);
                break;
            case "street":
                await Street(world);
                break;
            case "interior":
                await Interior(world);
                break;
            case "indoorcam":
                await IndoorCam(world);
                break;
            case "roomsight":
                await RoomSightTour(world);
                break;
            case "colliders":
                await ColliderWalk(world);
                break;
            case "bodywalk":
                await BodyWalk(world);
                break;
            case "roofs":
                await Roofs(world);
                break;
            case "moveinto":
                await MoveIntoTour(world);
                break;
            case "prompts":
                await Prompts(world);
                break;
            case "streetends":
                await StreetEndsTour(world);
                break;
            case "pets":
                await Pets(world);
                break;
            case "combat":
                await Combat(world);
                break;
            case "hostiles":
                await Hostiles(world);
                break;
            case "zombietypes":
                await ZombieTypes(world);
                break;
            case "districtzombies":
                await DistrictZombies(world);
                break;
            case "horde":
                await Horde(world);
                break;
            case "manor":
                await Manor(world);
                break;
            case "walk":
                await Walk(world);
                break;
            case "gates":
                await Gates(world);
                break;
            case "visualtour":
                await VisualTour(world);
                break;
            case "variety18":
                await Variety18Game(world);
                break;
            case "streetsweep":
                await StreetSweep(world);
                break;
            case "worldcontent":
                await WorldContentScenes(world);
                break;
            case "underground":
                await UndergroundScenes(world);
                break;
            case "leftovers":
                await Leftovers(world);
                break;
            case "bugs":
                await VisualBugs(world);
                break;
            case "setpieces":
                await SetPieces(world);
                break;
            case "doors":
                await Doors(world);
                break;
            case "lighting":
                await LightingScenario(world);
                break;
            case "chunks":
                await Chunks(world);
                break;
            case "unbarricade":
                await Unbarricade(world);
                break;
            case "doorfit":
                await DoorFit(world);
                break;
            case "pursuit":
                await Pursuit(world);
                break;
            case "disperse":
                await Disperse(world);
                break;
            case "blood":
                await Blood(world);
                break;
            case "floors":
                await Floors(world);
                break;
            case "looks":
                await Looks();
                break;
            case "character":
                await CharacterScenario();
                break;
            case "rooms":
                await Rooms(world);
                break;
            case "siege":
                await Siege(world);
                break;
            case "doorways":
                await Doorways(world);
                break;
            case "respawn":
                await Respawn(world);
                break;
            case "respawnperf":
                await RespawnPerf(world);
                break;
            case "motions":
                await Motions(world);
                break;
            case "hide":
                await Hide(world);
                break;
            case "finalraid":
                await FinalRaid(world);
                break;
            case "basepanel":
                await BasePanel(world);
                break;
            case "campaign":
                await CampaignTour(world);
                break;
            case "survivors":
                await SurvivorsTour(world);
                break;
            case "landmarks":
                await Landmarks(world);
                break;
            case "world15":
                await World15(world);
                break;
            case "defenders":
                await Defenders(world);
                break;
            case "districts":
                await Districts(world);
                break;
            case "specialists":
                await Specialists(world);
                break;
            case "trade":
                await Trade(world);
                break;
            case "departures":
                await Departures(world);
                break;
            case "talk":
                await Talk(world);
                break;
            case "dialogueui":
                await DialogueUi(world);
                break;
            case "places":
                await Places(world);
                break;
            case "homes":
                await Homes(world);
                break;
            case "coop":
                await Coop(world);
                break;
            case "safehouse":
                await Safehouse(world);
                break;
            case "animals":
                await Animals(world);
                break;
            case "foraging":
                await Foraging(world);
                break;
            case "streetloot":
                await StreetLoot(world);
                break;
            case "secrets":
                await Secrets(world);
                break;
            case "districtrooms":
                await DistrictRooms(world);
                break;
            case "events":
                await Events(world);
                break;
            case "living":
                await Living(world);
                break;
            case "fourth":
                await Fourth(world);
                break;
            case "fifth":
                await Fifth(world);
                break;
            case "worldobjects":
                await WorldObjects(world);
                break;
            case "interiors17":
                await Interiors17(world);
                break;
            case "campaign19":
                await Campaign19(world);
                break;
            case "audit19":
                await Audit19(world);
                break;
            case "audit2":
                await Audit2(world);
                break;
            case "items":
                await Items(world);
                break;
            case "vending":
                await Vending(world);
                break;
            case "trashcans":
                await TrashCans(world);
                break;
            case "weatherwalk":
                await WeatherWalk(world);
                break;
            case "nightlight":
                await NightLight(world);
                break;
            case "backlog":
                await Backlog(world);
                break;
            case "visualqa":
                await VisualQa(world);
                break;
            case "lightsound":
                await LightSound(world);
                break;
            case "cues":
                await Cues(world);
                break;
            case "looseends":
                await LooseEnds(world);
                break;
            case "life16":
                await Life16(world);
                break;
            case "tunnellife":
                await TunnelLifeShots(world);
                break;
            case "coverage":
                await Coverage(world);
                break;
            case "bugsweep":
                await BugSweep(world);
                break;
            case "newsystems":
                await NewSystems(world);
                break;
            case "mechanics3":
                await Mechanics3(world);
                break;
            case "statusvisuals":
                await StatusVisuals(world);
                break;
            case "statusvisuals2":
                await StatusVisuals2(world);
                break;
            case "bosses":
                await Bosses(world);
                break;
            case "occlude":
                await Occlude(world);
                break;
            case "lairs":
                await Lairs(world);
                break;
            case "ui16":
                await Ui16(world);
                break;
            case "hud17":
                await Hud17(world);
                break;
            case "worldvisuals":
                await WorldVisuals(world);
                break;
            case "socialvisuals":
                await SocialVisuals(world);
                break;
            case "basecrew":
                await BaseCrewTour(world);
                break;
            case "basework":
                await BaseWorkTour(world);
                break;
            case "base16":
                await Base16(world);
                break;
            case "playthrough":
                await Playthrough(world);
                break;
            case "encounters":
                await Encounters(world);
                break;
            case "encounters2":
                await Encounters2(world);
                break;
            case "encounters3":
                await Encounters3(world);
                break;
            case "contracts":
                await Contracts(world);
                break;
            case "party":
                await PartyTour(world);
                break;
            case "npcfight":
                await NpcFightTour(world);
                break;
            case "story":
                await StoryTour(world);
                break;
            case "ending":
                await EndingTour(world);
                break;
            case "skills":
                await SkillsTour(world);
                break;
            case "journal":
                await JournalTour(world);
                break;
            case "routes":
                await Routes(world);
                break;
            case "water":
                await Water(world);
                break;
            case "survival":
                await Survival(world);
                break;
            case "illness":
                await Illness(world);
                break;
            case "gadgets":
                await Gadgets(world);
                break;
            case "traps":
                await Traps(world);
                break;
            case "ranged":
                await Ranged(world);
                break;
            case "prewarm":
                await Prewarm(world);
                break;
            case "brace":
                await Brace(world);
                break;
            case "settings":
                await SettingsTour(world);
                break;
            case "unlocks":
                await UnlocksTour(world);
                break;
            case "locations":
                await LocationsTour(world);
                break;
            case "thinout":
                await ThinOutTour(world);
                break;
            case "hordes":
                await HordesTour(world);
                break;
            case "gamemenu":
                await GameMenuTour(world);
                break;
            case "uiscale":
                await UiScaleTour(world);
                break;
            case "doorbash":
                await DoorBash(world);
                break;
            case "soak":
                await Soak(world);
                break;
            case "soakload":
                await SoakLoad(world);
                break;
            case "zoneloop":
                await ZoneLoop(world);
                break;
            case "netsmokehost":
                await NetSmokeHost(world);
                break;
            case "netsmokeclient":
                await NetSmokeClient(world);
                break;
            case "coopparity":
                await CoopParity(world);
                break;
            case "netsynchost":
                await NetSyncHost(world);
                break;
            case "netsyncclient":
                await NetSyncClient(world);
                break;
            case "netsynclate":
                await NetSyncLate(world);
                break;
            case "netsyncfinale":
                await NetSyncFinale(world);
                break;
            case "host":
                await Wait(double.Parse(arguments.GetValueOrDefault("time", "30"), System.Globalization.CultureInfo.InvariantCulture));
                Shot("host");
                GD.Print(world.DebugSummary());
                break;
            case "client":
                await Wait(4);
                Shot("client0");
                Input.ActionPress(GameInput.Right);
                await Wait(2);
                Input.ActionRelease(GameInput.Right);
                Shot("client1");
                await Wait(5);
                GD.Print(world.DebugSummary());
                break;
        }

        GD.Print(world.DebugSummary());
    }

    private async Task Street(GameWorld world)
    {
        Shot("street0");
        float lane = CityMap.LaneY;
        world.DebugTeleport(3, new Vector2(1200, lane));
        await Wait(1.5);
        Shot("street1");
        world.DebugTeleport(2, new Vector2(2400, lane));
        await Wait(1.5);
        Shot("street2");
        world.DebugTeleport(1, new Vector2(3600, lane));
        await Wait(1.5);
        Shot("street3");
        GateInfo alley = world.City.Zones[2].Gates.First(g => g.Kind == GateKind.Alley && g.Side == GateSide.North);
        world.DebugTeleport(2, new Vector2(alley.Position, CityMap.FloorTop + 14));
        await Wait(1.5);
        Shot("alley_north");
        GateInfo south = world.City.Zones[2].Gates.First(g => g.Kind == GateKind.Alley && g.Side == GateSide.South);
        world.DebugTeleport(2, new Vector2(south.Position, CityMap.FloorBottom - 20));
        await Wait(1.5);
        Shot("alley_south");
        world.DebugTeleport(0, new Vector2(world.City.Manor.StreetGateX - 200, lane));
        await Wait(1.5);
        Shot("manor_front");
    }

    private async Task Gates(GameWorld world)
    {
        CityMap city = world.City;
        int checkedPairs = 0;
        int problems = 0;
        foreach (GateInfo gate in city.Gates)
        {
            GateInfo other = city.Gates[gate.Target];
            if (other.Target != gate.Id || other.Side != (gate.IsStairs ? gate.Side : gate.Side.Opposite) || other.DoorId != gate.DoorId)
            {
                problems++;
                GD.PrintErr($"gate {gate.Id} is not paired correctly with {other.Id}");
            }

            ZoneInfo zone = city.Zones[gate.ZoneId];
            if (!zone.CanStand(zone.Arrival(gate)))
            {
                problems++;
                GD.PrintErr($"gate {gate.Id} in zone {zone.Id} arrives on blocked ground at {zone.Arrival(gate)}");
            }

            checkedPairs++;
        }

        GD.Print($"gates checked={checkedPairs} problems={problems}");
        BuildingInfo building = city.Buildings.First(b => b.Type == BuildingType.House);
        world.DebugTeleport(building.Street, new Vector2(building.DoorX, CityMap.FloorTop + 12));
        await Wait(0.5);
        Shot("gates_street");
        world.DebugGate(building.FrontGate);
        await Wait(0.5);
        Shot("gates_inside");
        GD.Print($"inside zone={world.Local.Zone} at {world.Local.Position}");
        GateInfo back = city.Gates[city.Gates[building.FrontGate].Target];
        world.DebugGate(back.Id);
        await Wait(0.5);
        GD.Print($"back outside zone={world.Local.Zone} at {world.Local.Position}");
        Shot("gates_back");
    }

    private async Task Tap(string action)
    {
        Input.ParseInputEvent(new InputEventAction { Action = action, Pressed = true });
        await Wait(0.15);
        Input.ParseInputEvent(new InputEventAction { Action = action, Pressed = false });
        await Wait(0.7);
    }

    private async Task Hold(string action, double seconds)
    {
        Input.ActionPress(action);
        await Wait(seconds);
        Input.ActionRelease(action);
        await Wait(0.5);
    }

    private async Task Doors(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo building = city.Buildings.First(b => b.Type == BuildingType.House && b.Street > 0);
        world.DebugTeleport(building.Street, new Vector2(building.DoorX, CityMap.FloorTop + 40));
        await Wait(0.6);
        await Hold(GameInput.Up, 1.2);
        GD.Print($"pressed against the front door without a key: zone={world.Local.Zone} (street {building.Street}), prompt={world.PromptText}");
        await Tap(GameInput.Interact);
        GD.Print($"after walking up into the house: zone={world.Local.Zone} room={city.Zones[world.Local.Zone].IsRoom} door open={world.Door(city.Gates[building.FrontGate].DoorId).Open}");
        Shot("doors_inside");
        await Hold(GameInput.Down, 2.5);
        await Tap(GameInput.Interact);
        GD.Print($"after walking down out of the house: zone={world.Local.Zone} street={building.Street} pos={world.Local.Position} door x={building.DoorX}");
        Shot("doors_outside");
        GateInfo alley = city.Zones[building.Street].Gates.FirstOrDefault(g => g.Kind == GateKind.Alley && g.Side == GateSide.North)!;
        if (building.Street > 0 && alley != null)
        {
            world.DebugTeleport(building.Street, new Vector2(alley.Position, CityMap.FloorTop + 40));
            await Wait(0.4);
            await Hold(GameInput.Up, 1.2);
            await Tap(GameInput.Interact);
            GD.Print($"alley up: zone={world.Local.Zone} (street above is {building.Street - 1}) pos={world.Local.Position} alley x={alley.Position}");
            Shot("doors_alley_up");
            await Hold(GameInput.Down, 2.5);
            await Tap(GameInput.Interact);
            GD.Print($"alley back: zone={world.Local.Zone} pos={world.Local.Position}");
        }

        await Doorway(world);
        await DoorPushes(world);
    }

    private async Task Doorway(GameWorld world)
    {
        CityMap city = world.City;
        ZoneInfo floor = city.Zones.First(z => z.IsRoom && z.Doorways.Count > 0 && !city.Buildings[z.BuildingId].IsManor);
        Doorway doorway = floor.Doorways[0];
        world.DebugTeleport(floor.Id, new Vector2(doorway.X - 70, doorway.Y));
        await Wait(0.5);
        int zone = world.Local.Zone;
        await Hold(GameInput.Right, 1.6);
        GD.Print($"doorway at x={doorway.X} y={doorway.Y}: zone {zone} -> {world.Local.Zone}, now at {world.Local.Position}");
        Shot("doorway_through");
        world.DebugTeleport(floor.Id, new Vector2(doorway.X - 70, doorway.Y - doorway.HalfWidth - 20));
        await Wait(0.4);
        await Hold(GameInput.Right, 1.6);
        GD.Print($"into the wall beside the doorway: now at {world.Local.Position}");
    }

    private static CharacterEditor? FindEditor(Node node)
    {
        if (node is CharacterEditor editor)
        {
            return editor;
        }

        foreach (Node child in node.GetChildren())
        {
            CharacterEditor? found = FindEditor(child);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }

    private async Task Chunks(GameWorld world)
    {
        int street = 2;
        ZoneView view = world.EnsureView(street);
        world.DebugTeleport(street, new Vector2(300, CityMap.LaneY));
        await Wait(1.0);
        GD.Print($"chunks at x=300: {view.LoadedChunks} of {StreetChunking.Count(CityMap.StreetWidth)}");
        Shot("chunks_a");
        for (float x = 600; x < CityMap.StreetWidth - 300; x += 240)
        {
            world.DebugTeleport(street, new Vector2(x, CityMap.LaneY));
            await Wait(0.3);
        }

        GD.Print($"chunks near the far end: {view.LoadedChunks}");
        Shot("chunks_end");
        world.DebugTeleport(street, new Vector2(3070, CityMap.LaneY));
        await Wait(1.0);
        Shot("chunks_border");
        await Hold(GameInput.Right, 2.0);
        GD.Print($"after walking right: x={world.Local.Position.X:0} chunks {view.LoadedChunks}");
        Shot("chunks_walked");
        world.DebugTeleport(0, new Vector2(300, CityMap.LaneY));
        await Wait(0.5);
        GD.Print($"street {street} after leaving: {view.LoadedChunks}");
    }

    private async Task Unbarricade(GameWorld world)
    {
        BuildingInfo building = world.City.Buildings.First(b => !b.IsManor && b.FrontGate >= 0);
        GateInfo gate = world.City.Gates[building.FrontGate];
        DoorState door = world.Door(gate.DoorId);
        world.DebugTeleport(building.Street, new Vector2(building.DoorX, CityMap.FloorTop + 14));
        world.DebugStash("planks", 0);
        door.AddBarricade();
        door.AddBarricade();
        await Wait(0.8);
        Shot("unbarricade_before");
        int planks = world.Local.Bag.CountOf("planks");
        await Tap(GameInput.Unbarricade);
        GD.Print($"unbarricade: barricade {door.Barricade} (expected 1), planks {world.Local.Bag.CountOf("planks") - planks} (expected 2)");
        Shot("unbarricade_after");
        await Tap(GameInput.Unbarricade);
        await Tap(GameInput.Unbarricade);
        GD.Print($"unbarricade again: barricade {door.Barricade} (expected 0), planks {world.Local.Bag.CountOf("planks") - planks} (expected 4)");
    }

    private async Task DoorFit(GameWorld world)
    {
        world.Lighting.Cycle.Set(12f);
        List<BuildingInfo> picks = world.City.Buildings.Where(b => !b.IsManor && b.FrontGate >= 0).GroupBy(b => b.Type).Select(g => g.First()).Take(10).ToList();
        for (int i = 0; i < picks.Count; i++)
        {
            BuildingInfo building = picks[i];
            GateInfo gate = world.City.Gates[building.FrontGate];
            world.DebugTeleport(building.Street, new Vector2(building.DoorX, CityMap.LaneY + 40));
            DoorState door = world.Door(gate.DoorId);
            if (i % 2 == 0)
            {
                world.DebugOpenDoor(gate.DoorId);
            }
            else
            {
                door.AddBarricade();
                door.AddBarricade();
            }

            await Wait(0.7);
            Shot($"doorfit_{i}_{building.Type}_{(i % 2 == 0 ? "open" : "barricaded")}");
        }
    }

    private async Task Pursuit(GameWorld world)
    {
        BuildingInfo building = world.City.Buildings.First(b => !b.IsManor && b.Floors >= 1);
        world.DebugTeleport(building.Street, new Vector2(building.DoorX, CityMap.LaneY + 20));
        await Wait(0.5);
        world.DebugHordeNow(30);
        await Wait(10);
        GD.Print($"pursuit street: {world.DebugZombieCounts()}");
        world.DebugTeleport(building.Rooms[0], new Vector2(300, CityMap.LaneY));
        for (int i = 0; i < 10; i++)
        {
            world.Local.Health = PlayerActor.MaxHealth;
            await Wait(8);
            GD.Print($"pursuit t={(i + 1) * 8}: {world.DebugZombieCounts()}");
        }
    }

    private async Task Disperse(GameWorld world)
    {
        world.DebugTeleport(2, new Vector2(1500, CityMap.LaneY));
        await Wait(0.5);
        world.DebugHordeNow(36);
        await Wait(14);
        Shot("disperse_horde");
        (int alive, int leaving, int chasing) = world.DebugZombieCounts();
        GD.Print($"disperse horde: onStreet={alive} leaving={leaving} chasing={chasing}");
        world.DebugEndHorde();
        for (int i = 0; i < 8; i++)
        {
            world.Local.Health = PlayerActor.MaxHealth;
            await Wait(8);
            (alive, leaving, chasing) = world.DebugZombieCounts();
            GD.Print($"disperse t={(i + 1) * 8}: onStreet={alive} leaving={leaving} chasing={chasing}");
        }

        Shot("disperse_after");
    }

    private async Task Blood(GameWorld world)
    {
        world.DebugTeleport(2, new Vector2(900, CityMap.LaneY));
        await Wait(0.8);
        foreach (float health in new[] { 100f, 75f, 50f, 25f, 20f, 10f })
        {
            world.Local.Health = health;
            world.Hud.SetHealth(health);
            world.Hud.SetBloodNow(GameHud.BloodFor(health / PlayerActor.MaxHealth), GameHud.TintFor(health / PlayerActor.MaxHealth));
            await Wait(0.4);
            Shot($"blood_{health:0}");
        }
    }

    private async Task Floors(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.Cycle.Set(12f);
        BuildingInfo building = city.Buildings.Where(b => !b.IsManor && b.Floors >= 2).OrderByDescending(b => b.Floors).ThenByDescending(b => b.Width).First();
        GD.Print($"building {building.Name} {building.Type} floors {building.Floors} width {building.Width} rooms {building.Rooms.Count}");
        foreach (int id in building.Rooms.OrderBy(i => city.Zones[i].Level))
        {
            ZoneInfo z = city.Zones[id];
            GD.Print($"  level {z.Level} {string.Join("/", z.Sections.Select(s => s.Type))} width {z.Width} windows S:{z.Windows.Count(w => w.Side == GateSide.South)} N:{z.Windows.Count(w => w.Side == GateSide.North)} stairs {string.Join(",", z.Gates.Where(g => g.IsStairs).Select(g => g.Kind))}");
        }

        world.DebugTeleport(building.Street, new Vector2(building.DoorX, CityMap.LaneY + 30));
        await Wait(1.0);
        Shot("floors_outside");
        ZoneInfo ground = city.Zones[building.Rooms[0]];
        world.DebugTeleport(ground.Id, new Vector2(ground.Width / 2f, ground.Floor.End.Y - 30));
        await Wait(1.0);
        Shot("floors_ground");
        int level = 0;
        for (int step = 0; step < building.Floors - 1; step++)
        {
            ZoneInfo room = building.Rooms.Select(id => city.Zones[id]).First(z => z.Level == level && z.Gates.Any(g => g.Kind == GateKind.StairsUp));
            GateInfo stairs = room.Gates.First(g => g.Kind == GateKind.StairsUp);
            world.DebugTeleport(room.Id, room.Arrival(stairs) + new Vector2(0, 30));
            await Wait(0.5);
            if (step == 0)
            {
                DoorState stairDoor = world.Door(stairs.DoorId);
                world.DebugCloseDoor(stairs.DoorId);
                await Wait(0.4);
                Shot("floors_stairs_closed");
                stairDoor.AddBarricade();
                stairDoor.AddBarricade();
                await Wait(0.4);
                Shot("floors_stairs_barricaded");
                stairDoor.RemoveBarricade();
                stairDoor.RemoveBarricade();
                world.DebugOpenDoor(stairs.DoorId);
                await Wait(0.4);
                Shot("floors_stairs_open");
            }

            await Hold(GameInput.Up, 1.2);
            await Tap(GameInput.Interact);
            level++;
            GD.Print($"climbed to zone {world.Local.Zone} level {city.Zones[world.Local.Zone].Level} (expected {level})");
            await Wait(0.6);
            Shot($"floors_level{level}");
        }

        ZoneInfo top = building.Rooms.Select(id => city.Zones[id]).First(z => z.Level == level && z.Gates.Any(g => g.Kind == GateKind.StairsDown));
        GateInfo down = top.Gates.First(g => g.Kind == GateKind.StairsDown);
        world.DebugTeleport(top.Id, top.Arrival(down) + new Vector2(0, 30));
        await Wait(0.5);
        await Hold(GameInput.Up, 1.2);
        await Tap(GameInput.Interact);
        GD.Print($"descended to level {city.Zones[world.Local.Zone].Level}");
    }

    private async Task LightingScenario(GameWorld world)
    {
        CityMap city = world.City;
        ZoneInfo room = city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor && z.Windows.Any(w => w.Side == GateSide.North) && z.Windows.Any(w => w.Side is GateSide.West or GateSide.East)).OrderByDescending(z => z.Windows.Count).First();
        ZoneInfo dark = city.Zones.FirstOrDefault(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor && z.Windows.Count == 0) ?? city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor).OrderBy(z => z.Windows.Count).First();
        GD.Print($"room {room.Name} {room.RoomType} windows {string.Join(",", room.Windows.Select(w => $"{w.Side}:{w.Kind}"))}; dark {dark.Name} {dark.RoomType}");
        foreach (float hour in new[] { 8f, 12f, 18.7f, 20.5f, 2f })
        {
            world.Lighting.Cycle.Set(hour);
            world.DebugTeleport(3, new Vector2(1500, CityMap.LaneY));
            await Wait(1.0);
            Shot($"light_street_{hour:0.0}");
            world.DebugTeleport(room.Id, new Vector2(room.Width / 2f, room.Floor.End.Y - 40));
            await Wait(1.0);
            Shot($"light_room_{hour:0.0}");
        }

        world.Local.Bag.Add("flashlight", 1);
        world.Local.Bag.Add("battery", 2);
        world.BagChanged();
        world.Lighting.Cycle.Set(1f);
        world.DebugTeleport(dark.Id, new Vector2(dark.Width / 2f, dark.Floor.End.Y - 40));
        await Wait(1.0);
        Shot("light_dark_room_off");
        world.ToggleFlashlight();
        await Wait(1.0);
        Shot("light_dark_room_on");
        ZoneInfo street = city.Zones.First(z => z.StreetProps.Any(p => p.Id == "trash_can" && SeededRandom.From(p.Seed, 77).Chance(0.4f)));
        StreetProp can = street.StreetProps.First(p => p.Id == "trash_can" && SeededRandom.From(p.Seed, 77).Chance(0.4f));
        world.DebugTeleport(street.Id, can.Position + new Vector2(-60, 14));
        await Wait(1.2);
        Shot("light_fire_street");
        world.Manor.Upgrades.Add(ManorUpgrade.Braziers);
        world.RefreshManorVisuals();
        world.DebugTeleport(city.Manor.YardZone, new Vector2(city.Manor.YardGateX, city.Manor.FenceY - 70));
        await Wait(1.2);
        Shot("light_yard_night");
        world.Lighting.Cycle.Set(12f);
        await Wait(0.8);
        Shot("light_yard_noon");
    }

    private async Task Looks()
    {
        GameWorld world = await Start();
        world.Hud.OpenCharacter();
        await Wait(0.4);
        Shot("looks_editor");
        world.ChangeLook(new SurvivorLook { Female = true, HairStyle = 3, HairColor = 2, Shirt = 8, Pant = 3, Skin = 5 });
        world.Hud.TogglePause();
        world.Hud.TogglePause();
        await Wait(0.5);
        world.DebugSpawn(4, ZombieKind.Walker, 70, true);
        await Wait(1.5);
        Shot("looks_world");
        GD.Print($"look now {world.Local.Look.Encode()}");
    }

    private async Task CharacterScenario()
    {
        boot.ShowMenu(null);
        await Wait(0.6);
        MainMenu menu = boot.GetChildren().OfType<MainMenu>().First();
        menu.DebugOpenCharacter();
        await Wait(0.3);
        CharacterEditor editor = FindEditor(menu)!;
        await Wait(0.5);
        Shot("character_male");
        editor.Apply(new SurvivorLook { Shirt = 1, HairStyle = 1, Skin = 1 });
        await Wait(0.4);
        Shot("character_same_male");
        editor.Apply(new SurvivorLook { Shirt = 1, HairStyle = 1, Skin = 1, Female = true });
        await Wait(0.4);
        Shot("character_same_female");
        editor.Apply(editor.Look with { Female = true, HairStyle = 2, Shirt = 9, Skin = 3 });
        await Wait(0.5);
        Shot("character_female");
        editor.Apply(editor.Look with { HairStyle = 7, Headwear = 0, Shirt = 1, HairColor = 2 });
        await Wait(0.5);
        Shot("character_female_hair");
    }

    private async Task Rooms(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo building = city.Buildings.Where(b => !b.IsManor).OrderByDescending(b => city.Zones[b.Rooms[0]].Sections.Max(s => s.Row)).ThenByDescending(b => city.Zones[b.Rooms[0]].Sections.Count).ThenByDescending(b => b.Width).First();
        ZoneInfo floor = city.Zones[building.Rooms[0]];
        GD.Print($"{building.Name} {building.Type}: width {floor.Width}, rooms {string.Join(", ", floor.Sections.Select(s => $"{s.Type} r{s.Row} {s.X0:0}-{s.X1:0}"))}");
        for (int i = 0; i < floor.Sections.Count; i++)
        {
            RoomSection section = floor.Sections[i];
            world.DebugTeleport(floor.Id, new Vector2((section.X0 + section.X1) / 2f, Math.Min(floor.Floor.End.Y - 20, (section.Y0 + section.Y1) / 2f + 20)));
            await Wait(1.0);
            Shot($"rooms_{i}");
        }

        await Doorway(world);
    }

    private async Task Doorways(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo building = city.Buildings.Where(b => !b.IsManor).OrderByDescending(b => city.Zones[b.Rooms[0]].Doorways.Count(d => d.Horizontal)).ThenByDescending(b => city.Zones[b.Rooms[0]].Doorways.Count).First();
        ZoneInfo floor = city.Zones[building.Rooms[0]];
        GD.Print($"doorways of {building.Name}: {string.Join(", ", floor.Doorways.Select(d => $"{(d.Horizontal ? "H" : "V")}#{d.DoorId} at {d.X:0},{d.Y:0}"))}");
        foreach (bool horizontal in new[] { false, true })
        {
            Doorway? doorway = floor.Doorways.FirstOrDefault(d => d.Horizontal == horizontal);
            if (doorway == null)
            {
                continue;
            }

            DoorState door = world.Door(doorway.DoorId);
            string kind = horizontal ? "cross" : "side";
            Vector2 near = horizontal ? new Vector2(doorway.X, doorway.Y + 56) : new Vector2(doorway.X - 70, doorway.Y);
            world.DebugTeleport(floor.Id, near);
            string[] states = ["open", "shut", "board1", "board2", "board3", "broken", "repaired"];
            foreach (string state in states)
            {
                switch (state)
                {
                    case "open":
                        door.Open = true;
                        door.Barricade = 0;
                        door.Health = door.MaxHealth;
                        break;
                    case "shut":
                        door.Open = false;
                        break;
                    case "board1":
                    case "board2":
                    case "board3":
                        door.AddBarricade();
                        break;
                    case "broken":
                        door.Hit(9999f);
                        break;
                    default:
                        door.Repair();
                        door.Open = false;
                        break;
                }

                await Wait(0.5);
                GD.Print($"{kind} {state}: prompt={world.PromptText}");
                Shot($"doorway_{kind}_{state}");
            }

            door.Open = false;
            door.Barricade = 0;
            door.Health = door.MaxHealth;
            world.DebugTeleport(floor.Id, near);
            await Wait(0.3);
            await Hold(horizontal ? GameInput.Up : GameInput.Right, 1.2);
            GD.Print($"{kind} walking into a shut door: {near} -> {world.Local.Position}");
            door.Open = true;
            world.DebugTeleport(floor.Id, near);
            await Wait(0.3);
            await Hold(horizontal ? GameInput.Up : GameInput.Right, 1.2);
            GD.Print($"{kind} walking into an open door: {near} -> {world.Local.Position}");
            Shot($"doorway_{kind}_through");
            if (horizontal)
            {
                door.Open = false;
                world.DebugTeleport(floor.Id, new Vector2(doorway.X + doorway.HalfWidth + 20, doorway.Y - 8));
                await Wait(0.4);
                Shot("doorway_cross_beside_back");
                world.DebugTeleport(floor.Id, new Vector2(doorway.X, doorway.Y - 10));
                await Wait(0.4);
                Shot("doorway_cross_behind");
                door.Open = true;
                world.DebugTeleport(floor.Id, new Vector2(doorway.X, doorway.Y + 3));
                await Wait(0.4);
                Shot("doorway_cross_in_gap");
            }
            else
            {
                float top = doorway.Y - doorway.HalfWidth;
                door.Open = false;
                world.DebugTeleport(floor.Id, new Vector2(doorway.X + 16, top + 40));
                await Wait(0.4);
                Shot("doorway_side_beside_shut");
                door.Open = true;
                world.DebugTeleport(floor.Id, new Vector2(doorway.X, top + 24));
                await Wait(0.4);
                Shot("doorway_side_inside");
                world.DebugTeleport(floor.Id, new Vector2(doorway.X + (doorway.Swing * 40), top + 14));
                await Wait(0.4);
                Shot("doorway_side_behind_leaf");
                world.DebugTeleport(floor.Id, new Vector2(doorway.X + (doorway.Swing * 40), top + 30));
                await Wait(0.4);
                Shot("doorway_side_front_leaf");
            }
        }
    }

    private async Task Respawn(GameWorld world)
    {
        world.DebugTeleport(2, new Vector2(1500, CityMap.LaneY));
        await Wait(0.5);
        world.HurtPlayer(world.Local, 999f, 1f);
        await Wait(0.5);
        GD.Print($"just died: dead={world.Local.Dead}");
        Shot("respawn_early");
        world.RespawnLocal();
        GD.Print($"clicked too early: dead={world.Local.Dead}");
        await Wait(3.0);
        GD.Print($"after waiting with no input: dead={world.Local.Dead}");
        Shot("respawn_ready");
        await Tap(GameInput.Interact);
        await Wait(0.5);
        GD.Print($"after pressing E: dead={world.Local.Dead} zone={world.Local.Zone} pos={world.Local.Position}");
        world.HurtPlayer(world.Local, 999f, 1f);
        await Wait(2.0);
        world.RespawnLocal();
        await Wait(0.3);
        GD.Print($"after the button: dead={world.Local.Dead}");
    }

    private async Task Motions(GameWorld world)
    {
        world.DebugTeleport(2, new Vector2(900, CityMap.LaneY));
        await Wait(0.5);
        Input.ActionPress(GameInput.Right);
        await Wait(0.4);
        GD.Print($"walking clip={world.Local.Clip}");
        Shot("motion_walk");
        Input.ActionPress(GameInput.Sprint);
        await Wait(0.5);
        GD.Print($"sprinting clip={world.Local.Clip}");
        Shot("motion_sprint");
        Input.ActionRelease(GameInput.Sprint);
        Input.ActionRelease(GameInput.Right);
        CityMap city = world.City;
        ZoneInfo room = city.Zones.First(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor && z.Containers.Count > 0);
        ContainerInfo container = room.Containers[0];
        world.DebugTeleport(room.Id, container.UsePoint);
        await Wait(0.6);
        GD.Print($"container prompt={world.PromptText}");
        Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = true });
        await Wait(0.1);
        Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = false });
        await Wait(0.45);
        GD.Print($"searching clip={world.Local.Clip} busy={world.Local.Busy}");
        Shot("motion_search");
    }

    private async Task SurvivorsTour(GameWorld world)
    {
        CityMap city = world.City;
        GD.Print($"survivors planned={world.Encounters.Count} buildings={city.Buildings.Count}");
        foreach (SurvivorEncounter planned in world.Encounters)
        {
            GD.Print($"  {planned.Id} {city.Buildings[planned.Id].Type} {planned.Name} {planned.Trade} cost=[{SurvivorCost.Describe(planned.Cost)}] \"{planned.Personality}\"");
        }

        List<SurvivorEncounter> targets = world.Encounters.Where(e => e.Cost.Count > 0).Take(1).Concat(world.Encounters.Where(e => e.Cost.Count == 0).Take(2)).ToList();
        int shot = 0;
        foreach (SurvivorEncounter encounter in targets)
        {
            world.DebugClearZombies(encounter.Id);
            ZoneInfo room = city.Zones[encounter.Zone];
            world.DebugTeleport(room.Id, encounter.Position + new Vector2(-70, 6));
            await Wait(0.8);
            Shot($"survivors_{shot}_figure");
            world.DebugTeleport(room.Id, encounter.Position + new Vector2(-24, 4));
            await Wait(0.6);
            GD.Print($"prompt: {world.PromptText}");
            Shot($"survivors_{shot}_prompt");
            if (shot == 0)
            {
                world.DebugSpawnAt(room.Id, encounter.Position + new Vector2(60, 10), 2);
                await Wait(0.8);
                GD.Print($"prompt blocked: {world.PromptText}");
                Shot("survivors_blocked");
                world.DebugClearZombies(encounter.Id);
                await Wait(0.6);
            }

            foreach (SurvivorCost cost in encounter.Cost)
            {
                world.DebugGive(cost.Item, cost.Count);
            }

            await Tap(GameInput.Interact);
            await Wait(0.4);
            GD.Print($"recruited {encounter.Name}: roster={world.Survivors.Count} of {world.Survivors.Capacity}");
            Shot($"survivors_{shot}_joined");
            shot++;
        }

        SurvivorEncounter extra = world.Encounters.First(e => !world.Survivors.HasRecruited(e.Id));
        world.DebugClearZombies(extra.Id);
        world.DebugTeleport(extra.Zone, extra.Position + new Vector2(-24, 4));
        await Wait(0.6);
        GD.Print($"prompt full: {world.PromptText}");
        Shot("survivors_full");
        // Recruiting is agreed in a conversation, which a tap does not finish.
        world.DebugRecruit(world.Survivors.Capacity - world.Survivors.Count);
        world.DebugAddRequests();
        world.Hud.TogglePeople();
        await Wait(0.4);
        Shot("survivors_panel");
        SurvivorMember first = world.Survivors.Members[0];
        world.SetSurvivorRole(first.Id, SurvivorRole.Guard);
        await Wait(0.4);
        Shot("survivors_panel_guard");
        world.Hud.TogglePeople();
    }

    private async Task BasePanel(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo home = city.Buildings[city.Sources[SourceKind.Food]];
        ZoneInfo room = city.Zones[home.Rooms[0]];
        world.DebugTeleport(room.Id, room.Floor.GetCenter());
        await Wait(0.4);
        world.CampaignAction("base");
        world.DebugStash("planks", 30);
        world.DebugStash("scrap", 20);
        world.DebugStash("nails", 30);
        world.DebugStash("cloth", 10);
        await Wait(0.3);
        world.Hud.OpenBase();
        await Wait(0.4);
        Shot("base_panel");
        if (arguments.ContainsKey("dump"))
        {
            DumpLayout(world.Hud);
        }

        world.DebugGive("cloth", 6);
        world.Craft("bandage");
        await Wait(0.3);
        GD.Print($"crafted={world.Campaign.Crafted} bandages={world.Local.Bag.CountOf("bandage")} threat={world.Campaign.Threat()}");
        Shot("base_panel_crafted");
        world.Hud.TogglePause();
        await Wait(0.3);
        world.Hud.ToggleLocations();
        await Wait(0.4);
        Shot("locations_base");
    }

    private async Task CampaignTour(GameWorld world)
    {
        CityMap city = world.City;
        foreach (KeyValuePair<SourceKind, int> site in city.Sources)
        {
            GD.Print($"source {site.Key} in building {site.Value} {city.Buildings[site.Value].Type} on street {city.Buildings[site.Value].Street}");
        }

        BuildingInfo food = city.Buildings[city.Sources[SourceKind.Food]];
        world.Learn(LocationId.Of(SourceKind.Food));
        world.Track(LocationId.Of(SourceKind.Food));
        await Wait(0.5);
        Shot("campaign_compass");
        ZoneInfo room = city.Zones[food.Rooms[0]];
        world.DebugTeleport(room.Id, new Vector2(room.Floor.GetCenter().X, room.Floor.GetCenter().Y));
        await Wait(0.5);
        world.CampaignAction("base");
        await Wait(0.3);
        world.Hud.ToggleLocations();
        await Wait(0.4);
        Shot("campaign_locations_base");
        GD.Print($"base={world.Campaign.Base} connected food={world.Campaign.IsConnected(SourceKind.Food)} tracked={world.Tracked}");
        world.Hud.ToggleLocations();
        BuildingInfo other = city.Buildings.First(b => !b.IsManor && b.Id != food.Id && b.Street == food.Street);
        ZoneInfo otherRoom = city.Zones[other.Rooms[0]];
        world.DebugTeleport(otherRoom.Id, otherRoom.Floor.GetCenter());
        await Wait(0.5);
        world.CampaignAction("outpost");
        GD.Print($"outpost without a barricade: {world.Campaign.Outposts.Count} blocker={world.OutpostBlocker(other.Id)}");
        world.Hud.ToggleLocations();
        await Wait(0.4);
        Shot("campaign_locations_outpost");
    }

    private async Task Hide(GameWorld world)
    {
        CityMap city = world.City;
        (ZoneInfo Room, PlacedProp Prop)? found = city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor).SelectMany(z => z.Props.Where(p => Shelters.CanHideIn(z, p)).Select(p => (Room: z, Prop: p))).Cast<(ZoneInfo, PlacedProp)?>().FirstOrDefault()!.Value;
        ZoneInfo room = found!.Value.Room;
        PlacedProp prop = found.Value.Prop;
        GD.Print($"shelter {prop.Def.Id} in zone {room.Id}");
        world.DebugTeleport(room.Id, prop.UsePoint);
        await Wait(0.6);
        GD.Print($"prompt={world.PromptText}");
        world.DebugSpawnAt(room.Id, prop.UsePoint + new Vector2(150, 0), 1);
        await Wait(0.6);
        GD.Print($"with a zombie 150 px away: prompt={world.PromptText}");
        await Tap(GameInput.Interact);
        GD.Print($"pressed E: hiding={world.Local.IsHiding}");
        foreach (ZombieActor zombie in world.ZombiesInZone(room.Id).ToList())
        {
            zombie.Position = prop.UsePoint + new Vector2(900, 0);
        }

        await Wait(0.5);
        world.DebugSpawnAt(room.Id, prop.UsePoint + new Vector2(2000, 0), 1);
        await Wait(0.6);
        GD.Print($"prompt={world.PromptText}");
        world.DebugTeleport(room.Id, prop.UsePoint);
        await Tap(GameInput.Interact);
        GD.Print($"zombies far, pressed E: hiding={world.Local.IsHiding} prompt={world.PromptText}");
        Shot("hide_inside");
        await Wait(1.0);
        GD.Print($"hidden for a while: hiding={world.Local.IsHiding}");
        foreach (ZombieActor zombie in world.ZombiesInZone(room.Id).ToList())
        {
            zombie.Position = prop.UsePoint + new Vector2(90, 0);
        }

        await Wait(2.0);
        GD.Print($"zombies 90 px away: hiding={world.Local.IsHiding}");
        foreach (ZombieActor zombie in world.ZombiesInZone(room.Id).ToList())
        {
            zombie.Position = prop.UsePoint + new Vector2(22, 0);
        }

        await Wait(1.5);
        GD.Print($"zombies came right up: hiding={world.Local.IsHiding}");
        Shot("hide_found");
    }

    private async Task Brace(GameWorld world)
    {
        CityMap city = world.City;
        ZoneInfo floor = city.Zones.First(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor && z.Doorways.Any(d => !d.Horizontal && world.PlanBrace(d.DoorId, new Vector2(d.X + 20, d.Y)) != null));
        Doorway doorway = floor.Doorways.First(d => !d.Horizontal && world.PlanBrace(d.DoorId, new Vector2(d.X + 20, d.Y)) != null);
        DoorState door = world.Door(doorway.DoorId);
        door.Open = false;
        Vector2 stand = new(doorway.X + 20, doorway.Y);
        BracePlan plan = world.PlanBrace(doorway.DoorId, stand)!;
        GD.Print($"brace plan: {plan.Prop.Def.Id} from ({plan.Prop.X},{plan.Prop.FootY}) to ({plan.X},{plan.FootY})");
        world.DebugTeleport(floor.Id, stand);
        await Wait(0.6);
        Shot("brace_before");
        GD.Print($"prompt={world.PromptText}");
        await Tap(GameInput.Brace);
        await Wait(1.5);
        GD.Print($"pushing: braced={door.Braced}");
        await Wait(3.0);
        GD.Print($"after the push: braced={door.Braced} health={door.Health:0}/{door.MaxHealth:0} pos={world.Local.Position}");
        await Wait(1.5);
        Shot("brace_after");
        GD.Print($"prompt={world.PromptText}");
        world.DebugSpawnAt(floor.Id, new Vector2(doorway.X - 110, doorway.Y), 2);
        world.DebugTeleport(floor.Id, stand);
        for (int i = 0; i < 12; i++)
        {
            await Wait(5);
            GD.Print($"t={(i + 1) * 5}s door hp={door.Health:0}/{door.MaxHealth:0} broken={door.Broken} braced={door.Braced} wrecked={door.WreckedProp} {world.DebugSummary()}");
        }

        Shot("brace_end");
        await Tap(GameInput.Unbarricade);
    }

    private async Task DoorBash(GameWorld world)
    {
        CityMap city = world.City;
        ZoneInfo floor = city.Zones.First(z => z.IsRoom && z.Doorways.Any(d => !d.Horizontal) && !city.Buildings[z.BuildingId].IsManor);
        Doorway doorway = floor.Doorways.First(d => !d.Horizontal);
        DoorState door = world.Door(doorway.DoorId);
        door.Open = false;
        door.Barricade = 1;
        door.Health = door.MaxHealth;
        world.DebugTeleport(floor.Id, new Vector2(doorway.X + 50, doorway.Y));
        world.DebugSpawnAt(floor.Id, new Vector2(doorway.X - 90, doorway.Y), 2);
        for (int i = 0; i < 10; i++)
        {
            await Wait(2);
            GD.Print($"t={(i + 1) * 2}s door hp={door.Health:0}/{door.MaxHealth:0} broken={door.Broken} open={door.Open} {world.DebugSummary()}");
            Shot($"doorbash{i}");
        }
    }

    private async Task Siege(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo building = city.Buildings.First(b => b.Type == BuildingType.House);
        GateInfo front = city.Gates[building.FrontGate];
        world.DebugTeleport(building.Rooms[0], city.Zones[building.Rooms[0]].Arrival(city.Other(front)));
        world.DebugCloseDoor(front.DoorId);
        world.DebugPhase(DirectorPhase.Horde);
        await Wait(0.5);
        Vector2 spot = new(building.DoorX, CityMap.LaneY);
        world.DebugSpawnAt(building.Street, spot + new Vector2(120, 0), 3);
        for (int i = 0; i < 8; i++)
        {
            await Wait(4);
            DoorState door = world.Door(front.DoorId);
            GD.Print($"t={(i + 1) * 4}s door hp={door.Health:0}/{door.MaxHealth:0} broken={door.Broken} zombiesInside={world.ZombiesInBuilding(building)} {world.DebugSummary()}");
            Shot($"siege{i}");
        }
    }

    private async Task Walk(GameWorld world)
    {
        Input.ActionPress(GameInput.Right);
        for (int i = 0; i < 6; i++)
        {
            await Wait(1);
            Shot($"walk{i}");
        }

        Input.ActionRelease(GameInput.Right);
    }

    private async Task Interior(GameWorld world)
    {
        string[] types = ["House", "Diner", "Clinic", "Warehouse", "Church", "School", "Garage", "Apartments", "PoliceStation", "Bank"];
        int shown = 0;
        foreach (string type in types)
        {
            BuildingInfo? building = world.City.Buildings.FirstOrDefault(b => b.Type.ToString() == type);
            if (building == null)
            {
                continue;
            }

            world.DebugTeleport(building.Street, new Vector2(building.DoorX, CityMap.FloorTop + 30));
            await Wait(0.4);
            Shot($"outside_{type}");
            world.DebugGate(building.FrontGate);
            await Wait(0.8);
            Shot($"inside_{type}_a");
            ZoneInfo entry = world.City.Zones[world.Local.Zone];
            if (entry.Sections.Count > 1)
            {
                RoomSection other = entry.Sections[^1];
                world.DebugTeleport(entry.Id, new Vector2((other.X0 + other.X1) / 2f, entry.Floor.End.Y - 40));
                await Wait(0.8);
                Shot($"inside_{type}_b");
            }

            shown++;
            if (shown >= int.Parse(arguments.GetValueOrDefault("count", "4"), System.Globalization.CultureInfo.InvariantCulture))
            {
                break;
            }
        }
    }

    private async Task Combat(GameWorld world)
    {
        world.DebugTeleport(3, new Vector2(1200, CityMap.LaneY));
        await Wait(0.5);
        world.DebugSpawn(4, ZombieKind.Walker, 150, true);
        world.DebugSpawn(1, ZombieKind.Runner, 220, true);
        await Wait(2.5);
        Shot("combat0");
        Input.ActionPress(GameInput.Attack);
        for (int i = 0; i < 8; i++)
        {
            await Wait(0.7);
            Shot($"combat{i + 1}");
            GD.Print(world.DebugSummary());
        }

        Input.ActionRelease(GameInput.Attack);
    }

    private async Task Horde(GameWorld world)
    {
        world.DebugTeleport(3, new Vector2(1500, CityMap.LaneY));
        world.DebugPhase(DirectorPhase.Warning);
        await Wait(1.0);
        Shot("horde_warning");
        await Wait(8.5);
        Shot("horde0");
        await Wait(6);
        Shot("horde1");
        GD.Print(world.DebugSummary());
    }

    private async Task Manor(GameWorld world)
    {
        ManorGrounds manor = world.City.Manor;
        world.DebugTeleport(manor.StreetZone, new Vector2(manor.StreetGateX, CityMap.FloorTop + 30));
        await Wait(1.2);
        Shot("manor_gate");
        world.DebugGate(manor.StreetGate);
        await Wait(1.2);
        Shot("manor_yard");
        world.DebugTeleport(manor.YardZone, new Vector2(manor.YardGateX, manor.HouseBaseY + 60));
        await Wait(1.2);
        Shot("manor_house");
        world.DebugStash("planks", 30);
        world.DebugStash("scrap", 30);
        world.DebugStash("nails", 40);
        world.DebugStash("cloth", 20);
        world.DebugGate(manor.HouseGate);
        await Wait(1);
        Shot("manor_inside0");
        string[] names = ["hall", "kitchen", "dining", "study", "bedroom", "workshop"];
        BuildingInfo house = world.City.Buildings[manor.BuildingId];
        for (int i = 0; i < house.Rooms.Count; i++)
        {
            ZoneInfo room = world.City.Zones[house.Rooms[i]];
            world.DebugTeleport(room.Id, new Vector2(room.Width / 2f, room.Floor.End.Y - 40));
            await Wait(0.6);
            Shot($"manor_{names[i]}");
        }
    }
}
