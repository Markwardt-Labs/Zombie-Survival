namespace Markwardt.ZombieSurvival;

public class UiFitTests(Node testScene) : TestClass(testScene)
{
    private static readonly Vector2[] windows =
    [
        new(1280f, 720f),
        new(1920f, 1080f),
        new(2560f, 1080f),
        new(1024f, 768f),
        new(960f, 540f),
        new(800f, 600f),
        new(1680f, 720f),
        new(960f, 720f),
        new(640f, 360f),
    ];

    private static readonly float[] settings = [1f, 1.25f, 1.5f];

    private static Vector2 LogicalOf(Vector2 window, float setting)
        => UiMetrics.Logical(window, UiMetrics.PixelScale(window, UiMetrics.BaseSize, setting));

    [Test]
    public void TheMenuFrameFitsTheWindowAtEveryShapeAndScale()
    {
        foreach (Vector2 window in windows)
        {
            foreach (float setting in settings)
            {
                Vector2 logical = LogicalOf(window, setting);
                MenuFit fit = MenuLayout.Fit(logical, 1f);
                fit.Position.X.ShouldBeGreaterThanOrEqualTo(0f, $"{window} {setting}");
                fit.Position.Y.ShouldBeGreaterThanOrEqualTo(0f, $"{window} {setting}");
                (fit.Position.X + fit.Size.X).ShouldBeLessThanOrEqualTo(logical.X, $"{window} {setting}");
                (fit.Position.Y + fit.Size.Y).ShouldBeLessThanOrEqualTo(logical.Y, $"{window} {setting}");
                MenuLayout.PageWidth(fit.Size.X).ShouldBeGreaterThanOrEqualTo(160f);
            }
        }
    }

    [Test]
    public void ShortAndCompactLayoutsFollowTheLogicalSize()
    {
        MenuLayout.Fit(LogicalOf(new Vector2(1280f, 720f), 1f), 1f).Short.ShouldBeFalse();
        MenuLayout.Fit(LogicalOf(new Vector2(1280f, 720f), 1f), 1f).Compact.ShouldBeFalse();
        MenuLayout.Fit(LogicalOf(new Vector2(1280f, 720f), 1.5f), 1f).Short.ShouldBeTrue();
        MenuLayout.Fit(LogicalOf(new Vector2(1280f, 720f), 1.5f), 1f).Compact.ShouldBeTrue();
        MenuLayout.Fit(LogicalOf(new Vector2(2560f, 1080f), 1f), 1f).Compact.ShouldBeFalse();
    }

    [Test]
    public void EveryPageKeepsRoomForItsContentAtEveryScale()
    {
        foreach (Vector2 window in windows)
        {
            foreach (float setting in settings)
            {
                MenuFit fit = MenuLayout.Fit(LogicalOf(window, setting), 1f);
                float room = MenuLayout.PageWidth(fit.Size.X);
                // The journal list beside its content, the contract board and the trade panel all take their width off this.
                (room - 128f).ShouldBeGreaterThan(0f);
                float modal = ModalPanel.ContentRoom(LogicalOf(window, setting));
                modal.ShouldBeGreaterThanOrEqualTo(240f);
                modal.ShouldBeLessThanOrEqualTo(Math.Max(240f, LogicalOf(window, setting).X));
            }
        }
    }

    [Test]
    public void ALocationRowFitsEveryPageWidthAtEveryScale()
    {
        foreach (Vector2 window in windows)
        {
            foreach (float setting in settings)
            {
                MenuFit fit = MenuLayout.Fit(LogicalOf(window, setting), 1f);
                float room = MenuLayout.PageWidth(fit.Size.X);
                (LocationsLayout.RowMinimum + MenuMetrics.ScrollBarWidth).ShouldBeLessThanOrEqualTo(room, $"{window} {setting}");
                LocationsLayout.StatusBeside(fit.Compact).ShouldBe(!fit.Compact);
            }
        }

        LocationsLayout.TextMinimum.ShouldBeGreaterThan(0f);
    }

    [Test]
    public void ALongLocationListFitsEveryShapeAndScaleWithTheArchiveOpenAndShut()
    {
        foreach (Vector2 window in windows)
        {
            foreach (float setting in settings)
            {
                MenuFit fit = MenuLayout.Fit(LogicalOf(window, setting), 1f);
                float width = MenuLayout.PageWidth(fit.Size.X) - MenuMetrics.ScrollBarWidth;
                width.ShouldBeGreaterThanOrEqualTo(LocationsLayout.RowMinimum, $"{window} {setting}");
                float pageHeight = fit.Size.Y - (fit.Short ? 70f : 130f);
                int rows = LocationsLayout.VisibleRows(pageHeight, fit.Compact);
                rows.ShouldBeGreaterThanOrEqualTo(fit.Compact ? 3 : 5, $"{window} {setting}: rows in view");
                float shut = LocationsLayout.ListHeight(5, 60, 8, false, fit.Compact);
                float open = LocationsLayout.ListHeight(5, 60, 8, true, fit.Compact);
                open.ShouldBeGreaterThan(shut);
                (open - shut).ShouldBe(8 * (LocationsLayout.RowHeight(fit.Compact) + LocationsLayout.RowPadding), 0.01f);
            }
        }
    }

    [Test]
    public void ALocationRowIsMuchShorterThanItWas()
    {
        LocationsLayout.RowHeight(false).ShouldBeLessThanOrEqualTo(LocationsLayout.OldRowHeight / 2f);
        LocationsLayout.RowHeight(true).ShouldBeLessThan(LocationsLayout.OldRowHeight);
        LocationsLayout.VisibleRows(250f, false).ShouldBeGreaterThan(LocationsLayout.VisibleRows(250f, true));
        LocationsLayout.VisibleRows(250f, false).ShouldBeGreaterThanOrEqualTo(2 * (int)(250f / (LocationsLayout.OldRowHeight + LocationsLayout.RowPadding)));
        LocationsLayout.ListHeight(5, 40, 0, false, false).ShouldBeLessThan(40 * (LocationsLayout.OldRowHeight + LocationsLayout.RowPadding));
    }

    [Test]
    public void TheHudNoteStaysClearOfTheToolbarAndTheRightColumnAtEveryShapeAndScale()
    {
        foreach (Vector2 window in windows)
        {
            foreach (float setting in settings)
            {
                Vector2 logical = LogicalOf(window, setting);
                float width = HudNoteLayout.Width(logical.X);
                width.ShouldBeGreaterThanOrEqualTo(HudNoteLayout.MinWidth, $"{window} {setting}");
                (HudNoteLayout.Left + width).ShouldBeLessThanOrEqualTo(logical.X - HudNoteLayout.RightColumn, $"{window} {setting}");
                HudNoteLayout.Top.ShouldBeGreaterThanOrEqualTo(HudLayout.CompassTop, $"{window} {setting}");
                HudNoteLayout.NameWidth(width).ShouldBeGreaterThan(60f, $"{window} {setting}");
            }
        }
    }

    [Test]
    public void TheQuietNotesAreOneLineThatFitsOrWrapsInsideTheNoteAtEveryShapeAndScale()
    {
        HudNoteView view = new();
        try
        {
            foreach (Vector2 window in windows)
            {
                foreach (float setting in settings)
                {
                    float interfaceWidth = LogicalOf(window, setting).X;
                    foreach (int stage in new[] { 1, 2 })
                    {
                        view.Present(ThinOutRules.Note(stage), interfaceWidth);
                        view.Caption.ShouldBeEmpty();
                        view.Title.ShouldBe(ThinOutRules.Message(stage));
                        view.GetCombinedMinimumSize().X.ShouldBeLessThanOrEqualTo(HudNoteLayout.Width(interfaceWidth) + 0.5f, $"{window} {setting} {stage}");
                        view.GetCombinedMinimumSize().Y.ShouldBeLessThan(60f, $"{window} {setting} {stage}");
                    }
                }
            }
        }
        finally
        {
            view.Free();
        }
    }

    [Test]
    public void ALongLocationNameClipsInsteadOfWideningTheNote()
    {
        HudNoteView view = new();
        try
        {
            foreach (Vector2 window in windows)
            {
                foreach (float setting in settings)
                {
                    float interfaceWidth = LogicalOf(window, setting).X;
                    view.Present(new LocationNotice(LocationKind.Place, LocationNotice.One, "The Reverend Mother Josephine Memorial Hospital Annex").ToNote(), interfaceWidth);
                    view.GetCombinedMinimumSize().X.ShouldBeLessThanOrEqualTo(HudNoteLayout.Width(interfaceWidth) + 0.5f, $"{window} {setting}");
                    view.MouseFilter.ShouldBe(Control.MouseFilterEnum.Ignore);
                }
            }
        }
        finally
        {
            view.Free();
        }
    }

    [Test]
    public void FixedWidthsShrinkToWhatThePageHas()
    {
        MenuMetrics.PageWidth = 300f;
        try
        {
            MenuMetrics.Fit(524f).ShouldBe(300f - MenuMetrics.ScrollBarWidth - MenuMetrics.PageInset);
            MenuMetrics.Fit(200f).ShouldBe(200f);
        }
        finally
        {
            MenuMetrics.PageWidth = 0f;
        }

        MenuMetrics.Fit(524f).ShouldBe(524f);
    }

    [Test]
    public void LightningLiftsAllTheDarknessOnlyWhenFlashingIsNotReduced()
    {
        Accessibility.Lightning(0f, 0.2f, false).ShouldBe(1f);
        Accessibility.Lightning(0.2f, 0.2f, false).ShouldBe(0f);
        Accessibility.Lightning(0.1f, 0.2f, false).ShouldBe(0.5f, 0.0001f);
        Accessibility.Lightning(0.2f, 0.2f, true).ShouldBe(1f - Accessibility.ReducedLightning, 0.0001f);
        Accessibility.Lightning(0.2f, 0.2f, true).ShouldBeGreaterThan(0.7f);
        Accessibility.Lightning(5f, 0.2f, false).ShouldBe(0f);
    }

    [Test]
    public void ShakeNeverMovesTheViewPastTheZoneEdge()
    {
        Vector2 view = CameraRules.ViewSize;
        CameraRules.ClampShake(new Vector2(320f, 180f), new Vector2(4f, -4f), new Vector2(640f, 360f), view).ShouldBe(Vector2.Zero);
        CameraRules.ClampShake(new Vector2(320f, 180f), new Vector2(-4f, 3f), new Vector2(2048f, 360f), view).ShouldBe(new Vector2(0f, 0f));
        CameraRules.ClampShake(new Vector2(900f, 180f), new Vector2(-4f, 3f), new Vector2(2048f, 360f), view).X.ShouldBe(-4f);
        CameraRules.ClampShake(new Vector2(1728f, 180f), new Vector2(4f, 0f), new Vector2(2048f, 360f), view).X.ShouldBe(0f);
        CameraRules.ClampShake(new Vector2(1726f, 180f), new Vector2(4f, 0f), new Vector2(2048f, 360f), view).X.ShouldBe(2f);
    }

    [Test]
    public void FogIsClearInTheMiddleAndThickestAtTheEdges()
    {
        WeatherOverlay.EdgeDensity(0f).ShouldBe(0f);
        WeatherOverlay.EdgeDensity(0.3f).ShouldBe(0f);
        WeatherOverlay.EdgeDensity(0.7f).ShouldBeGreaterThan(0f);
        WeatherOverlay.EdgeDensity(1f).ShouldBe(1f, 0.001f);
        WeatherOverlay.EdgeDensity(-1f).ShouldBe(1f, 0.001f);
        WeatherOverlay.EdgeDensity(0.8f).ShouldBeLessThan(WeatherOverlay.EdgeDensity(0.95f));
        WeatherOverlay.FogLight(0f).ShouldBeLessThan(WeatherOverlay.FogLight(1f));
        WeatherOverlay.FogLight(1f).ShouldBe(1f);
    }

    [Test]
    public void NoTwoItemIconsLookAlike()
    {
        List<(string Id, byte[] Data)> icons = ItemCatalog.All.Select(i => (i.Id, ItemIcons.Icon(i.Id).Image.GetData())).ToList();
        for (int a = 0; a < icons.Count; a++)
        {
            for (int b = a + 1; b < icons.Count; b++)
            {
                Differing(icons[a].Data, icons[b].Data).ShouldBeGreaterThan(14, $"{icons[a].Id} and {icons[b].Id} are drawn too alike");
            }
        }
    }

    [Test]
    public void EveryItemIconHasPixelsAndFitsItsCanvas()
    {
        foreach (ItemDef item in ItemCatalog.All)
        {
            byte[] data = ItemIcons.Icon(item.Id).Image.GetData();
            int painted = 0;
            for (int i = 3; i < data.Length; i += 4)
            {
                painted += data[i] > 0 ? 1 : 0;
            }

            painted.ShouldBeGreaterThan(60, item.Id);
        }
    }

    private static int Differing(byte[] a, byte[] b)
    {
        int count = 0;
        for (int i = 0; i < a.Length; i += 4)
        {
            if (a[i] != b[i] || a[i + 1] != b[i + 1] || a[i + 2] != b[i + 2] || a[i + 3] != b[i + 3])
            {
                count++;
            }
        }

        return count;
    }
}
