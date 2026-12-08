#if DEBUG
namespace Markwardt.ZombieSurvival;

/// <summary>Sprites stand on their foot position: the lowest painted row of a prop or a figure is within a pixel or two of the bottom of its texture, so nothing floats above or sinks below the ground it is placed on.</summary>
public class SpriteAnchorTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [1, 7, 31];

    private static readonly string[] ceilingOrHanging = ["smoke_plume", "flood_water"];

    /// <summary>Returns how many empty rows lie under the lowest row that has a mostly solid pixel, or the full height for an empty image.</summary>
    private static int EmptyRowsBelow(Image image)
    {
        for (int y = image.GetHeight() - 1; y >= 0; y--)
        {
            for (int x = 0; x < image.GetWidth(); x++)
            {
                if (image.GetPixel(x, y).A >= 0.5f)
                {
                    return image.GetHeight() - 1 - y;
                }
            }
        }

        return image.GetHeight();
    }

    [Test]
    public void InteriorPropsStandOnTheBottomRowOfTheirSprite()
    {
        List<string> floating = [];
        foreach (PropDef def in PropCatalog.All.Where(p => p.Placement is PropPlacement.Back or PropPlacement.Floor && !p.Id.StartsWith("manor_", StringComparison.Ordinal)))
        {
            foreach (int seed in seeds)
            {
                int gap = EmptyRowsBelow(ArtLibrary.Prop(def, seed).GetImage());
                if (gap > 2)
                {
                    floating.Add($"{def.Id}/{seed}:{gap}");
                    break;
                }
            }
        }

        floating.Count.ShouldBe(0, string.Join(", ", floating));
    }

    [Test]
    public void StreetPropsStandOnTheBottomRowOfTheirSprite()
    {
        List<string> floating = [];
        foreach (StreetPropDef def in StreetPropCatalog.All.Where(d => StreetArt.HasPainter(d.Id) && !ceilingOrHanging.Contains(d.Id)))
        {
            foreach (int seed in seeds)
            {
                Image image = ArtLibrary.StreetProp(def.Id, seed).GetImage();
                int gap = EmptyRowsBelow(image);
                if (gap > 2)
                {
                    floating.Add($"{def.Id}/{seed}:{gap}");
                    break;
                }
            }
        }

        floating.Count.ShouldBe(0, string.Join(", ", floating));
    }

    private static void CheckFeet(List<string> bad, string name, FigureFrames frames)
    {
        foreach ((string clip, Texture2D[] list) in new[] { ("idle", frames.Idle), ("walk", frames.Walk) })
        {
            for (int i = 0; i < list.Length; i++)
            {
                Image image = list[i].GetImage();
                int bottom = image.GetHeight() - 1 - EmptyRowsBelow(image);
                if (Math.Abs(bottom - frames.Feet.Y) > 3f)
                {
                    bad.Add($"{name} {clip}{i}: lowest row {bottom} feet {frames.Feet.Y}");
                    break;
                }
            }
        }
    }

    [Test]
    public void FiguresStandWithTheirLowestRowOnTheirFeetWhileIdleAndWalking()
    {
        List<string> bad = [];
        CheckFeet(bad, "survivor", ArtLibrary.Survivor(new SurvivorLook(), WeaponStyle.None));
        CheckFeet(bad, "survivor bat", ArtLibrary.Survivor(new SurvivorLook { Female = true, HairStyle = 2 }, WeaponStyle.Bat));
        foreach (ZombieKind kind in Enum.GetValues<ZombieKind>().Where(k => k != ZombieKind.Crawler))
        {
            CheckFeet(bad, $"zombie {kind}", ArtLibrary.Zombie(kind, 1));
        }

        foreach (HostileKind kind in Enum.GetValues<HostileKind>())
        {
            CheckFeet(bad, $"hostile {kind}", ArtLibrary.Hostile(kind, 1));
        }

        bad.Count.ShouldBe(0, string.Join("; ", bad));
    }

    [Test]
    public void PropSpritesAreExactlyTheirCatalogSize()
    {
        List<string> wrong = [];
        foreach (PropDef def in PropCatalog.All.Where(p => !p.Id.StartsWith("manor_", StringComparison.Ordinal)))
        {
            Texture2D texture = ArtLibrary.Prop(def, 3);
            if (texture.GetWidth() != def.Width || texture.GetHeight() != def.Height)
            {
                wrong.Add($"{def.Id} {texture.GetWidth()}x{texture.GetHeight()} not {def.Width}x{def.Height}");
            }
        }

        foreach (StreetPropDef def in StreetPropCatalog.All.Where(d => StreetArt.HasPainter(d.Id)))
        {
            Texture2D texture = ArtLibrary.StreetProp(def.Id, 3);
            if (texture.GetWidth() != def.Width || texture.GetHeight() != def.Height)
            {
                wrong.Add($"street {def.Id} {texture.GetWidth()}x{texture.GetHeight()} not {def.Width}x{def.Height}");
            }
        }

        wrong.Count.ShouldBe(0, string.Join("; ", wrong.Take(10)));
    }

    [Test]
    public void TheDoorFaceFrameMeetsTheJambSlicesOfItsWall()
    {
        (DoorFace.Half + 1f).ShouldBe(WallSlice.JambHalf);
        WallSlice.JambHalf.ShouldBeGreaterThan(WallSlice.HalfWidth);
        (DoorFace.Half - 3f).ShouldBeLessThanOrEqualTo(WallSlice.HalfWidth);
        (ZoneInfo.PartitionHalf / 2f).ShouldBe(WallSlice.HalfWidth);
    }
}
#endif
