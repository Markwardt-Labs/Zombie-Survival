namespace Markwardt.ZombieSurvival;

/// <summary>Entry node: shows the main menu and starts or leaves games.</summary>
public sealed partial class Boot : Node
{
    private MainMenu? menu;

    private GameWorld? world;

    /// <summary>Stops the art workers and waits for them, so none is still painting images while the engine shuts down.</summary>
    public override void _ExitTree()
    {
        WorkerPool.Art.Stop();
        StopPlayers(GetTree() is { } tree ? tree.Root : this);
        // The mixer drops a stopped playback on its next passes, so give it a few before the streams are freed.
        Thread.Sleep(80);
        SoundBank.Release();
        MusicBank.Release();
    }

    // A playing player holds a playback of its stream, which would keep the stream alive at exit.
    private static void StopPlayers(Node node)
    {
        if (node is AudioStreamPlayer player)
        {
            player.Stop();
            player.Stream = null;
        }

        foreach (Node child in node.GetChildren())
        {
            StopPlayers(child);
        }
    }

    public override void _Ready()
    {
        string[] arguments = [.. OS.GetCmdlineArgs(), .. OS.GetCmdlineUserArgs()];
        AudioBuses.SilenceForAutomation(arguments);
        StartupTrace.Configure(arguments);
        if (StartupTrace.Enabled)
        {
            AddChild(new StartupFrameWatch());
        }

#if DEBUG
        TestEnvironment environment = TestEnvironment.From(OS.GetCmdlineArgs());
        if (environment.ShouldRunTests)
        {
            CallDeferred(nameof(RunTests));
            return;
        }
#endif
        using (StartupTrace.Begin("GameInput.Register"))
        {
            GameInput.Register();
        }

        using (StartupTrace.Begin("Settings.Apply"))
        {
            GameSettings.Current.Apply();
        }

        AutoPilot? pilot = AutoPilot.FromArguments(this);
        if (pilot != null)
        {
            AddChild(pilot);
            return;
        }

        ShowMenu(null);
    }

#if DEBUG
    private async void RunTests()
    {
        string[] args = OS.GetCmdlineArgs();
        TestEnvironment environment = TestEnvironment.From(args);
        string? list = args.FirstOrDefault(a => a.StartsWith("--run-tests=", StringComparison.Ordinal) && a.Contains(','));
        if (list == null)
        {
            _ = GoTest.RunTests(System.Reflection.Assembly.GetExecutingAssembly(), this, environment);
            return;
        }

        // GoDotTest takes one suite name, and a separate process per suite repeats the slow city generation, so a comma list runs the suites one after another here.
        TestEnvironment each = environment with { QuitOnFinish = false };
        foreach (string suite in list["--run-tests=".Length..].Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            await GoTest.RunTests(System.Reflection.Assembly.GetExecutingAssembly(), this, each with { TestPatternToRun = suite });
        }

        if (environment.QuitOnFinish)
        {
            GetTree().Quit();
        }
    }
#endif

    /// <summary>Shows the main menu, with an optional message such as why a game ended.</summary>
    public void ShowMenu(string? message)
    {
        if (menu != null)
        {
            return;
        }

        using (StartupTrace.Begin("MainMenu"))
        {
            menu = new MainMenu(this, message);
            AddChild(menu);
        }
    }

    /// <summary>Replaces the main menu with a fresh one, which picks its backdrop again; used by the scenarios that look at every picture.</summary>
    public void ReopenMenu(string? message)
    {
        if (menu != null)
        {
            menu.QueueFree();
            menu = null;
        }

        ShowMenu(message);
    }

    /// <summary>Starts a game and removes the menu.</summary>
    public GameWorld StartGame(GameSession session)
    {
        if (menu != null)
        {
            menu.QueueFree();
            menu = null;
        }

        StartupTrace.Mark("StartGame");
        world = new GameWorld(session);
        AddChild(world);
        return world;
    }
}
