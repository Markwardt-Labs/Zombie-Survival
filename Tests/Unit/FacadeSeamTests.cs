namespace Markwardt.ZombieSurvival;

public class FacadeSeamTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void FacadesFillTheirWallWidthSoNeighboursLeaveNoGap()
    {
        List<string> gaps = [];
        int id = 5000;
        foreach (BuildingType type in Enum.GetValues<BuildingType>().Where(t => t != BuildingType.Manor))
        {
            int inset = BuildingSizes.Inset(type);
            for (int seed = 1; seed <= 6; seed++)
            {
                int wall = BuildingSizes.WallRange(type).X + seed;
                BuildingInfo building = new() { Id = id++, Type = type, Seed = seed * 7919, Width = wall + (2 * inset), Ruin = seed % 4, CenterX = 0, Infestation = Infestation.Empty, Street = 0 };
                Image image = ArtLibrary.Facade(building).Texture.GetImage();
                int width = image.GetWidth();
                int height = image.GetHeight();
                foreach (int edge in new[] { inset, width - inset - 1 })
                {
                    int top = 0;
                    while (top < height && image.GetPixel(edge, top).A < 0.5f)
                    {
                        top++;
                    }

                    for (int y = top + 16; y < height - 1; y++)
                    {
                        if (image.GetPixel(edge, y).A < 0.5f)
                        {
                            gaps.Add($"{type} seed {seed} edge x {edge} y {y} top {top} of {width}x{height}");
                            break;
                        }
                    }
                }

                for (int x = inset; x < width - inset; x++)
                {
                    for (int y = height - 20; y < height - 1; y++)
                    {
                        if (image.GetPixel(x, y).A < 0.5f)
                        {
                            gaps.Add($"{type} seed {seed} x {x} y {y} of {width}x{height} inset {inset}");
                            break;
                        }
                    }
                }
            }
        }

        gaps.Count.ShouldBe(0, string.Join("; ", gaps.Take(12)));
    }

    [Test]
    public void AlleysLeaveNoThinStripOfSkyBesideTheNeighbouringFacades()
    {
        // The facades are the sides of an alley, so a few clear columns at an edge of its painting, row after row, show as a line of sky.
        List<string> strips = [];
        for (int key = 0; key < AlleyStyle.Count; key++)
        {
            PixelCanvas alley = BackdropArt.AlleyNorth(key);
            foreach (bool right in new[] { false, true })
            {
                int run = 0;
                for (int y = 0; y < alley.Height && run < 8; y++)
                {
                    int clear = 0;
                    while (clear < alley.Width && alley.Get(right ? alley.Width - 1 - clear : clear, y).A < 0.5f)
                    {
                        clear++;
                    }

                    run = clear is > 0 and < 12 ? run + 1 : 0;
                }

                if (run >= 8)
                {
                    strips.Add($"style {key} {(right ? "right" : "left")}");
                }
            }
        }

        strips.Count.ShouldBe(0, string.Join("; ", strips.Take(12)));
    }
}
