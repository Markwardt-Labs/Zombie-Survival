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

    [Test]
    public void AnOldSettingsFileGetsTheNewDefaults()
    {
        GameSettings settings = JsonSerializer.Deserialize<GameSettings>("{\"MasterVolume\":0.5,\"Fullscreen\":true,\"PlayerName\":\"Ann\"}")!;
        settings.MasterVolume.ShouldBe(0.5f);
        settings.Fullscreen.ShouldBeTrue();
        settings.PlayerName.ShouldBe("Ann");
        settings.EffectsVolume.ShouldBe(0.8f);
        settings.UiScalePercent.ShouldBe(100);
        settings.ShowKeyHints.ShouldBeTrue();
        settings.Vsync.ShouldBeTrue();
        settings.ScreenShake.ShouldBeTrue();
        settings.ReduceFlashing.ShouldBeFalse();
        settings.LargeText.ShouldBeFalse();
        settings.HighContrastPrompts.ShouldBeFalse();
        settings.ActionLabels.ShouldBeFalse();
        settings.ColorblindMarkers.ShouldBeFalse();
        settings.WindowWidth.ShouldBe(0);
        settings.Keys.ShouldNotBeNull();
        settings.Keys!.ShouldBeEmpty();
        BindingTable.FromSaved(KeyBindings.Catalog, settings.Keys).IsCustom().ShouldBeFalse();
    }

    [Test]
    public void ANullKeysEntryStillLoads()
    {
        GameSettings settings = JsonSerializer.Deserialize<GameSettings>("{\"Keys\":null}")!;
        BindingTable.FromSaved(KeyBindings.Catalog, settings.Keys).IsCustom().ShouldBeFalse();
    }

    [Test]
    public void TheNewSettingsSurviveASaveAndLoad()
    {
        BindingTable table = new(KeyBindings.Catalog);
        table.Rebind("interact", 0, Key.G);
        GameSettings settings = new()
        {
            EffectsVolume = 0.25f,
            UiScalePercent = 150,
            ReduceFlashing = true,
            LargeText = true,
            HighContrastPrompts = true,
            ActionLabels = true,
            ColorblindMarkers = true,
            ShowKeyHints = false,
            Vsync = false,
            WindowWidth = 1600,
            Keys = table.ToSaved(),
        };
        GameSettings loaded = JsonSerializer.Deserialize<GameSettings>(JsonSerializer.Serialize(settings))!;
        loaded.EffectsVolume.ShouldBe(0.25f);
        loaded.UiScalePercent.ShouldBe(150);
        loaded.ReduceFlashing.ShouldBeTrue();
        loaded.LargeText.ShouldBeTrue();
        loaded.HighContrastPrompts.ShouldBeTrue();
        loaded.ActionLabels.ShouldBeTrue();
        loaded.ColorblindMarkers.ShouldBeTrue();
        loaded.ShowKeyHints.ShouldBeFalse();
        loaded.Vsync.ShouldBeFalse();
        loaded.WindowWidth.ShouldBe(1600);
        BindingTable.FromSaved(KeyBindings.Catalog, loaded.Keys).Get("interact", 0).ShouldBe(Key.G);
    }

    [Test]
    public void WindowSizesKeepSixteenByNine()
    {
        foreach (int width in GameSettings.WindowWidths)
        {
            Vector2I size = GameSettings.WindowSizeFor(width);
            size.X.ShouldBe(width);
            (size.X * 9).ShouldBe(size.Y * 16);
        }
    }

    [Test]
    public void TheInterfaceScaleSnapsToTheOfferedSteps()
    {
        UiScale.Normalize(100).ShouldBe(100);
        UiScale.Normalize(0).ShouldBe(100);
        UiScale.Normalize(120).ShouldBe(125);
        UiScale.Normalize(140).ShouldBe(150);
        UiScale.Normalize(900).ShouldBe(150);
    }

    [Test]
    public void PanelsShrinkBelowTheWantedScaleOnlyWhenTheyWouldNotFit()
    {
        Vector2 screen = new(640f, 360f);
        UiScale.PanelScale(new Vector2(300f, 200f), screen, 1.5f, 8f).ShouldBe(1.5f);
        UiScale.PanelScale(new Vector2(300f, 200f), screen, 1f, 8f).ShouldBe(1f);
        UiScale.PanelScale(new Vector2(300f, 300f), screen, 1.5f, 8f).ShouldBe(352f / 300f, 0.001f);
        UiScale.PanelScale(new Vector2(700f, 100f), screen, 1.25f, 8f).ShouldBe(632f / 700f, 0.001f);
        UiScale.PanelScale(Vector2.Zero, screen, 1.25f, 8f).ShouldBe(1.25f);
        ModalPanel.FitScale(new Vector2(300f, 200f), screen).ShouldBe(1f);
    }

    [Test]
    public void TheSettingsListFitsTheInterfaceHeightAndKeepsAMinimum()
    {
        float tall = UiScale.ScrollHeight(360f, 84f, 110f);
        float short125 = UiScale.ScrollHeight(288f, 84f, 110f);
        tall.ShouldBeGreaterThan(short125);
        (short125 + 84f).ShouldBeLessThanOrEqualTo(280f);
        UiScale.ScrollHeight(240f, 200f, 110f).ShouldBe(110f);
    }

    [Test]
    public void ReducedFlashingDropsWhiteFlashesAndWeakensColoredOnes()
    {
        Color red = new(0.8f, 0.05f, 0.05f, 0.35f);
        Accessibility.Flash(red, false).ShouldBe(red);
        Accessibility.Flash(red, true).A.ShouldBe(0.35f * Accessibility.ReducedFlashAlpha, 0.0001f);
        Accessibility.Flash(new Color(1f, 1f, 1f, 0.18f), true).A.ShouldBe(0f);
        Accessibility.Flash(new Color(1f, 1f, 1f, 0.18f), false).A.ShouldBe(0.18f);
    }

    [Test]
    public void LargerTextAddsTwoToTheFontSize()
    {
        Accessibility.FontSize(13, false).ShouldBe(13);
        Accessibility.FontSize(13, true).ShouldBe(15);
    }

    [Test]
    public void TheColorblindFlagLooksDifferentFromTheNormalOne()
    {
        PixelCanvas normal = BaseMarkerArt.Paint(MarkerPiece.Flag, true, false);
        PixelCanvas safe = BaseMarkerArt.Paint(MarkerPiece.Flag, true, true);
        PixelCanvas grey = BaseMarkerArt.Paint(MarkerPiece.Flag, false, true);
        normal.Get(12, 8).ShouldNotBe(safe.Get(12, 8));
        safe.Get(12, 8).ShouldNotBe(grey.Get(12, 8));
        safe.Get(14, 10).ShouldBe(Colors.White);
    }
}
