namespace Markwardt.ZombieSurvival;

public class StreetBarrierTests(Node testScene) : TestClass(testScene)
{
    private static BarrierPiece[] Street(District district, int seed)
        => [.. Enumerable.Range(0, 300).Select(i => StreetBarrierPlan.At(district, seed, i))];

    [Test]
    public void AStreetIsFencedWithTheStylesOfItsDistrictInStretches()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            HashSet<BarrierStyle> allowed = [.. StreetBarrierPlan.StylesOf(district).Select(s => s.Style)];
            HashSet<BarrierStyle> seen = [];
            for (int seed = 1; seed <= 6; seed++)
            {
                BarrierPiece[] pieces = Street(district, seed);
                pieces.ShouldBe(Street(district, seed), $"{district} {seed}");
                int run = 1;
                for (int i = 1; i < pieces.Length; i++)
                {
                    allowed.ShouldContain(pieces[i].Style);
                    seen.Add(pieces[i].Style);
                    if (pieces[i].Style == pieces[i - 1].Style)
                    {
                        run++;
                        continue;
                    }

                    // A new style starts on its own post, and the stretch before it was a whole one.
                    (pieces[i].Post || pieces[i].Style == BarrierStyle.CrowdBarrier).ShouldBeTrue($"{district} {seed} {i}");
                    if (i - run > 0)
                    {
                        run.ShouldBeGreaterThanOrEqualTo(StreetBarrierPlan.RunPieces);
                    }

                    run = 1;
                }
            }

            seen.Count.ShouldBe(allowed.Count, district.ToString());
        }
    }

    [Test]
    public void SpecialPiecesNeverTouchAndOneKindNeverShowsTwiceOnAScreen()
    {
        int screen = 640 / 32;
        for (int seed = 1; seed <= 8; seed++)
        {
            BarrierPiece[] pieces = Street(District.Military, seed);
            int[] special = [.. Enumerable.Range(0, pieces.Length).Where(i => pieces[i].Variant >= StreetBarrierPlan.PlainVariants)];
            special.Length.ShouldBeGreaterThan(pieces.Length / StreetBarrierPlan.DetailSpacing - 2);
            for (int i = 1; i < special.Length; i++)
            {
                (special[i] - special[i - 1]).ShouldBeGreaterThan(1);
            }

            foreach (IGrouping<int, int> kind in special.GroupBy(i => pieces[i].Variant))
            {
                int[] at = [.. kind];
                for (int i = 1; i < at.Length; i++)
                {
                    (at[i] - at[i - 1]).ShouldBeGreaterThan(screen);
                }
            }
        }
    }

    [Test]
    public void EveryPieceIsSeeThroughAndEveryStyleLooksItsOwn()
    {
        HashSet<string> plain = [];
        foreach (BarrierStyle style in Enum.GetValues<BarrierStyle>())
        {
            for (int variant = 0; variant < StreetBarrierPlan.Variants; variant++)
            {
                PixelCanvas piece = BackdropArt.FenceTile(style, variant, false);
                piece.Width.ShouldBe(32);
                piece.Height.ShouldBe(44);

                // Someone standing behind is still made out: the upper part, where the body is, stays mostly open.
                int solid = 0;
                for (int y = 0; y < 30; y++)
                {
                    for (int x = 0; x < piece.Width; x++)
                    {
                        solid += piece.Get(x, y).A > 0.9f ? 1 : 0;
                    }
                }

                (solid / (30f * piece.Width)).ShouldBeLessThan(0.6f, $"{style} {variant}");
            }

            plain.Add(Convert.ToBase64String(BackdropArt.FenceTile(style, 0, false).Image.GetData())).ShouldBeTrue(style.ToString());
            BackdropArt.FenceGapAlley(5, style).Width.ShouldBe(80);
        }
    }

    [Test]
    public void ThePavingDoesNotRepeatFromOneSlabBlockToTheNext()
    {
        GroundTiles.Asphalt(1).Width.ShouldBe(GroundTiles.AsphaltWidth);
        for (int style = 0; style < GroundDetail.SidewalkStyles; style++)
        {
            PixelCanvas strip = style == 0 ? GroundTiles.Sidewalk(1) : GroundDetail.SidewalkStrip(style);
            strip.Width.ShouldBe(GroundTiles.SidewalkWidth, $"sidewalk {style}");
            HashSet<string> blocks = [.. Enumerable.Range(0, strip.Width / 32).Select(b => Convert.ToBase64String(strip.Image.GetRegion(new Rect2I(b * 32, 0, 32, 32)).GetData()))];
            blocks.Count.ShouldBe(strip.Width / 32, $"sidewalk {style}");
        }
    }
}
