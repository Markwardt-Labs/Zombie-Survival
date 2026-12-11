namespace Markwardt.ZombieSurvival;

/// <summary>Painting with a transparent color does nothing, so every hole in a sprite has to be cut: loops, open truck beds and what lies flat on the ground.</summary>
public class CanvasHoleTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void ATransparentColorCutsNothingAndEraseDoes()
    {
        PixelCanvas canvas = new(8, 8);
        canvas.Rect(0, 0, 8, 8, Colors.Red);
        canvas.Rect(2, 2, 4, 4, Colors.Transparent);
        canvas.Get(3, 3).A.ShouldBe(1f);
        canvas.Erase(2, 2, 4, 4);
        canvas.Get(3, 3).A.ShouldBe(0f);
        canvas.Get(1, 1).A.ShouldBe(1f);
    }

    [Test]
    public void ARingLeavesWhatLiesInsideIt()
    {
        PixelCanvas canvas = new(12, 10);
        canvas.Rect(5, 4, 2, 2, Colors.Blue);
        canvas.Ring(0, 0, 12, 10, 2, 2, Colors.Red);
        canvas.Get(0, 5).ShouldBe(Colors.Red);
        canvas.Get(5, 4).ShouldBe(Colors.Blue);
        canvas.Get(3, 5).A.ShouldBe(0f);
    }

    [Test]
    public void AnEllipseIsCutWithoutItsCorners()
    {
        PixelCanvas canvas = new(10, 10);
        canvas.Rect(0, 0, 10, 10, Colors.Red);
        canvas.EraseEllipse(0, 0, 10, 10);
        canvas.Get(5, 5).A.ShouldBe(0f);
        canvas.Get(0, 0).A.ShouldBe(1f);
    }

    [Test]
    public void NoArtPaintsAHoleWithATransparentColor()
    {
        System.Text.RegularExpressions.Regex hole = new(@"\.(Set|Rect|Ellipse|Line|Polygon|Frame)\(.*(Colors\.Transparent|(new Color|new)\(0f?, 0f?, 0f?, 0f?\))\)");
        string root = ProjectSettings.GlobalizePath("res://Source");
        List<string> found = [.. Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
            .SelectMany(file => File.ReadLines(file).Where(line => hole.IsMatch(line)).Select(line => $"{Path.GetFileName(file)}: {line.Trim()}"))];
        found.ShouldBeEmpty();
    }

    [Test]
    public void TheLoopOfAnEmptySnareIsHollow()
    {
        Image snare = ForageArt.SnareSet(null).GetImage();
        snare.GetPixel(15, 11).A.ShouldBe(0f);
    }

    [Test]
    public void OpenTruckBedsShowTheSkyOverTheirCargo()
    {
        foreach (District district in new[] { District.Military, District.Industrial, District.OldTown })
        {
            int sub = district == District.OldTown ? 1 : 0;
            StreetArt.Prop("truck", StreetLivery.Of(district, sub)).Get(5, 6).A.ShouldBe(0f, district.ToString());
        }
    }

    [Test]
    public void WhatLiesFlatIsSortedUnderWhoeverIsOnIt()
    {
        TrapVisual.SortLift(TrapKind.Bedroll).ShouldBeGreaterThan(2f);
        TrapVisual.SortLift(TrapKind.Tripwire).ShouldBe(0f);
        TrapState bedroll = new() { Id = 1, Kind = TrapKind.Bedroll, Zone = 0, Position = new Vector2(100f, 280f), Owner = 1 };
        TrapVisual visual = new(bedroll);
        visual.Position.Y.ShouldBeLessThan(bedroll.Position.Y - 2f);
        visual.Free();
    }

    [Test]
    public void TheToppledLanternFitsItsSprite()
    {
        foreach (bool lit in new[] { true, false })
        {
            Texture2D lantern = WorldMarkArt.Texture(WorldMarkArt.Lantern(lit));
            lantern.GetWidth().ShouldBeGreaterThanOrEqualTo(24);
        }
    }
}
