namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Measures startup the way a player meets it: the menu first, then a new game, then ten seconds of play with the frame lengths and phase timings printed (see <see cref="StartupTrace"/>). It does not unlock anything, so it shows what a fresh game costs.</summary>
    private async Task Startup()
    {
        boot.ShowMenu(null);
        await Wait(1.0);
        StartupTrace.Mark("menu shown, starting game");
        int seed = int.Parse(arguments.GetValueOrDefault("seed", "12345"), System.Globalization.CultureInfo.InvariantCulture);
        double begun = StartupTrace.Now;
        GameWorld world = boot.StartGame(new GameSession
        {
            Mode = SessionMode.Host,
            PlayerName = "Tester",
            Seed = seed,
            Look = new SurvivorLook(),
        });
        int frames = 0;
        while (!world.IsReady && frames++ < 600)
        {
            await Wait(0.02);
        }

        StartupTrace.Mark($"ready after {StartupTrace.Now - begun:0} ms since StartGame");
        await Wait(0.3);
        Shot("first");
        await Wait(float.Parse(arguments.GetValueOrDefault("settle", "10"), System.Globalization.CultureInfo.InvariantCulture));
        Shot("later");
        StartupTrace.Report();
    }
}
