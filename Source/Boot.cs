namespace Markwardt.ZombieSurvival;

/// <summary>Entry node: shows the main menu and starts or leaves games.</summary>
public partial class Boot : Node
{
    private MainMenu? menu;

    private GameWorld? world;

    public override void _Ready()
    {
        AudioBuses.SilenceForAutomation([.. OS.GetCmdlineArgs(), .. OS.GetCmdlineUserArgs()]);
#if DEBUG
        TestEnvironment environment = TestEnvironment.From(OS.GetCmdlineArgs());
        if (environment.ShouldRunTests)
        {
            CallDeferred(nameof(RunTests));
            return;
        }
#endif
        GameInput.Register();
        GameSettings.Current.Apply();
        AutoPilot? pilot = AutoPilot.FromArguments(this);
        if (pilot != null)
        {
            AddChild(pilot);
            return;
        }

        ShowMenu(null);
    }

#if DEBUG
    private void RunTests()
    {
        TestEnvironment environment = TestEnvironment.From(OS.GetCmdlineArgs());
        _ = GoTest.RunTests(System.Reflection.Assembly.GetExecutingAssembly(), this, environment);
    }
#endif

    /// <summary>Shows the main menu, with an optional message such as why a game ended.</summary>
    public void ShowMenu(string? message)
    {
        if (menu != null)
        {
            return;
        }

        menu = new MainMenu(this, message);
        AddChild(menu);
    }

    /// <summary>Starts a game and removes the menu.</summary>
    public GameWorld StartGame(GameSession session)
    {
        if (menu != null)
        {
            menu.QueueFree();
            menu = null;
        }

        world = new GameWorld(session);
        AddChild(world);
        return world;
    }
}
