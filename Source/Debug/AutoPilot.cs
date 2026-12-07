namespace Markwardt.ZombieSurvival;

/// <summary>Drives a game by script for headless verification: starts it, moves around, takes screenshots and quits.</summary>
public partial class AutoPilot : Node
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
        GameWorld world = boot.StartGame(new GameSession
        {
            Mode = arguments.ContainsKey("join") ? SessionMode.Client : SessionMode.Host,
            PlayerName = arguments.GetValueOrDefault("name", "Tester"),
            Seed = seed,
            OpenToNetwork = arguments.ContainsKey("host"),
            Port = int.Parse(arguments.GetValueOrDefault("port", "7777"), System.Globalization.CultureInfo.InvariantCulture),
            Address = arguments.GetValueOrDefault("join", "127.0.0.1"),
            Shirt = arguments.ContainsKey("join") ? 1 : 0,
        });
        for (int i = 0; i < 100 && !world.IsReady; i++)
        {
            await Wait(0.1);
        }

        await Wait(0.5);
        return world;
    }

    private async Task Run()
    {
        if (scenario == "menu")
        {
            boot.ShowMenu(null);
            await Wait(1.5);
            Shot("menu");
            return;
        }

        GameWorld world = await Start();
        switch (scenario)
        {
            case "street":
                await Street(world);
                break;
            case "interior":
                await Interior(world);
                break;
            case "combat":
                await Combat(world);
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
        world.DebugTeleport(0, new Vector2(1200, CityMap.StreetCenter(3)));
        await Wait(1.5);
        Shot("street1");
        world.DebugTeleport(0, new Vector2(2400, CityMap.StreetCenter(2)));
        await Wait(1.5);
        Shot("street2");
        world.DebugTeleport(0, new Vector2(3600, CityMap.StreetCenter(1) - 10));
        await Wait(1.5);
        Shot("street3");
        world.DebugTeleport(0, new Vector2(world.City.Avenues[3].CenterX, CityMap.StreetTop(2) - 40));
        await Wait(1.5);
        Shot("avenue");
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

            world.DebugTeleport(0, new Vector2(building.CenterX, building.BaseY + 40));
            await Wait(0.4);
            Shot($"outside_{type}");
            world.DebugEnter(building.Id);
            await Wait(0.8);
            Shot($"inside_{type}_a");
            InteriorLayout layout = world.Interior(building);
            world.DebugTeleport(building.Zone, new Vector2(Math.Min(layout.Width - 200, 500), InteriorLayout.FloorTop + 60));
            await Wait(0.6);
            Shot($"inside_{type}_b");
            shown++;
            if (shown >= int.Parse(arguments.GetValueOrDefault("count", "4"), System.Globalization.CultureInfo.InvariantCulture))
            {
                break;
            }
        }
    }

    private async Task Combat(GameWorld world)
    {
        world.DebugTeleport(0, new Vector2(1200, CityMap.StreetCenter(3)));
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
        world.DebugTeleport(0, new Vector2(1500, CityMap.StreetCenter(3)));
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
        world.DebugTeleport(0, new Vector2(manor.GateX, manor.FenceY + 40));
        await Wait(1.2);
        Shot("manor_gate");
        world.DebugTeleport(0, new Vector2(manor.GateX, manor.FenceY - 80));
        await Wait(1.2);
        Shot("manor_yard");
        world.DebugTeleport(0, new Vector2(manor.GateX, manor.HouseBaseY + 40));
        await Wait(1.2);
        Shot("manor_house");
        world.DebugStash("planks", 30);
        world.DebugStash("scrap", 30);
        world.DebugStash("nails", 40);
        world.DebugStash("cloth", 20);
        world.DebugEnter(manor.BuildingId);
        await Wait(1);
        Shot("manor_inside0");
        InteriorLayout layout = world.Interior(world.City.Buildings[manor.BuildingId]);
        foreach ((float x, string name) in new[] { (700f, "hall"), (1130f, "kitchen"), (1500f, "workshop"), (1880f, "study"), (2300f, "bedroom") })
        {
            world.DebugTeleport(manor.BuildingId + 1, new Vector2(x, InteriorLayout.FloorTop + 80));
            await Wait(0.6);
            Shot($"manor_{name}");
        }

        _ = layout;
    }
}
