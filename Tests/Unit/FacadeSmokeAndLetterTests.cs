namespace Markwardt.ZombieSurvival;

/// <summary>Chimney plumes stay inside their facade picture, a lost sign letter leaves a mark and moths leave a dark lamp.</summary>
public class FacadeSmokeAndLetterTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void ChimneySmokeIsNeverCutFlatByTheTopOfThePicture()
    {
        foreach (BuildingKind kind in new[] { BuildingKind.PowerPlant, BuildingKind.Foundry })
        {
            Vector2I range = Landmarks.WidthRange(kind);
            for (int seed = 0; seed < 6; seed++)
            {
                using Image image = FacadePainter.Paint(new FacadeSpec { Kind = kind, Seed = 100 + (seed * 7), Width = (range.X + range.Y) / 2, Ruin = seed % 4 }).Texture.GetImage();
                for (int x = 0; x < image.GetWidth(); x++)
                {
                    image.GetPixel(x, 0).A.ShouldBe(0f, $"{kind} seed {seed} at {x}");
                }
            }
        }
    }

    [Test]
    public void ALostLetterLeavesAFaintMarkOnItsBoard()
    {
        Color board = new(0.1f, 0.1f, 0.1f);
        FacadeCanvas c = new(24, PixelFont.Height);
        c.Rect(0, 0, 24, PixelFont.Height, board);
        PixelFont.Draw(c, "III", 0, 0, Colors.White, 1, i => i == 1);
        c.Get(1, 2).R.ShouldBeGreaterThan(0.9f);
        c.Get(5, 2).R.ShouldBeGreaterThan(board.R + 0.1f);
        c.Get(5, 2).R.ShouldBeLessThan(0.6f);
    }

    [Test]
    public void MothsLeaveAStreetLampThatGoesDarkWithThePower()
    {
        int mains = 0;
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                foreach (AmbientLoop loop in AmbientLoops.PlanSixteenth(city, street).Where(l => l.Kind == AmbientLoopKind.StreetMoths))
                {
                    bool gas = LampPlan.Burning(street).Any(l => !LampPlan.NeedsPower(l) && LampPlan.MothSpot(l.Position) == loop.Position);
                    bool leaves = LampPlan.MothsNeedPower(loop, street);
                    (gas || leaves).ShouldBeTrue($"seed {seed} street {street.Id} at {loop.Position}");
                    mains += leaves ? 1 : 0;
                }
            }
        }

        mains.ShouldBeGreaterThan(0);
    }
}
