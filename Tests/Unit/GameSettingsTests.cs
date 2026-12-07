namespace Markwardt.ZombieSurvival;

public class GameSettingsTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void AMaximizedWindowStaysMaximizedWhenFullscreenIsOff()
    {
        GameSettings.WindowModeToApply(false, DisplayServer.WindowMode.Maximized).ShouldBeNull();
        GameSettings.WindowModeToApply(false, DisplayServer.WindowMode.Windowed).ShouldBeNull();
        GameSettings.WindowModeToApply(true, DisplayServer.WindowMode.Fullscreen).ShouldBeNull();
    }

    [Test]
    public void LeavingFullscreenRestoresTheModeBeforeIt()
    {
        GameSettings.WindowModeToApply(true, DisplayServer.WindowMode.Maximized).ShouldBe(DisplayServer.WindowMode.Fullscreen);
        GameSettings.WindowModeToApply(false, DisplayServer.WindowMode.Fullscreen).ShouldBe(DisplayServer.WindowMode.Maximized);
        GameSettings.WindowModeToApply(true, DisplayServer.WindowMode.Windowed).ShouldBe(DisplayServer.WindowMode.Fullscreen);
        GameSettings.WindowModeToApply(false, DisplayServer.WindowMode.Fullscreen).ShouldBe(DisplayServer.WindowMode.Windowed);
    }
}
