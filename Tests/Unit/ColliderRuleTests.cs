#if DEBUG
namespace Markwardt.ZombieSurvival;

public class ColliderRuleTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EveryOutdoorPropThatStandsOnTheGroundBlocksWithABlockerThatCoversItsBody()
    {
        List<string> failures = [];
        foreach (StreetPropDef def in StreetPropCatalog.All)
        {
            ColliderClass kind = ColliderRule.Of(def);
            if (kind != ColliderClass.Blocks)
            {
                if (kind == ColliderClass.Flat)
                {
                    def.Blocks.ShouldBeFalse($"flat prop {def.Id} must not block");
                }

                continue;
            }

            if (!def.Blocks)
            {
                failures.Add($"{def.Id} {def.Width}x{def.Height} does not block");
                continue;
            }

            if (def.FootDepth < 4)
            {
                failures.Add($"{def.Id} depth {def.FootDepth} is under 4");
            }

            Rect2 blocker = Colliders.Of(def, new Vector2(100f, 100f));
            if (blocker.Position.Y > 100f - def.FootDepth + 0.01f || blocker.End.Y < 100f + Colliders.FrontMargin - 0.01f)
            {
                failures.Add($"{def.Id} blocker {blocker} does not span the foot depth");
            }

            PixelCanvas canvas = StreetArt.Prop(def.Id, 1);
            Rect2I body = OpaqueBox(canvas);
            int needed = Math.Max(ColliderRule.MinBlockerWidth(body.Size.X, body.Size.Y), ColliderRule.MinBaseWidth(BaseWidth(canvas, def.FootDepth)));
            if (def.FootWidth < needed)
            {
                failures.Add($"{def.Id} blocker {def.FootWidth} is narrower than {needed} of the painted {body.Size.X}x{body.Size.Y} body (base {BaseWidth(canvas, def.FootDepth)})");
            }

            if (def.FootWidth > def.Width)
            {
                failures.Add($"{def.Id} blocker {def.FootWidth} is wider than the sprite {def.Width}");
            }
        }

        Report(failures);
    }

    [Test]
    public void EveryPieceOfFurnitureThatStandsOnTheGroundBlocksAcrossItsWholeWidth()
    {
        List<string> failures = [];
        foreach (PropDef def in PropCatalog.All)
        {
            if (ColliderRule.Of(def) != ColliderClass.Blocks)
            {
                if (ColliderRule.Of(def) is ColliderClass.Wall or ColliderClass.Flat)
                {
                    def.Blocks.ShouldBeFalse($"wall or flat prop {def.Id} must not block");
                }

                continue;
            }

            if (!def.Blocks)
            {
                failures.Add($"{def.Id} {def.Width}x{def.Height} does not block");
                continue;
            }

            if (def.FootDepth < 4)
            {
                failures.Add($"{def.Id} depth {def.FootDepth} is under 4");
            }

            Rect2 blocker = Colliders.Of(def, 100f, 100f);
            PixelCanvas canvas = InteriorArt.Prop(def.Id, 1);
            Rect2I body = OpaqueBox(canvas);
            int needed = Math.Max(ColliderRule.MinBlockerWidth(body.Size.X, body.Size.Y), ColliderRule.MinBaseWidth(BaseWidth(canvas, def.FootDepth)));
            if (blocker.Size.X < needed || blocker.End.Y < 100f + Colliders.FrontMargin - 0.01f)
            {
                failures.Add($"{def.Id} blocker {blocker} is narrower than {needed} of the painted {body.Size.X}x{body.Size.Y} body (base {BaseWidth(canvas, def.FootDepth)})");
            }
        }

        Report(failures);
    }

    [Test]
    public void OnlyFlatWallEffectAndVerySmallPropsAreLeftWithoutABlocker()
    {
        foreach (StreetPropDef def in StreetPropCatalog.All.Where(d => !d.Blocks))
        {
            ColliderRule.Of(def).ShouldNotBe(ColliderClass.Blocks, def.Id);
        }

        foreach (PropDef def in PropCatalog.All.Where(d => !d.Blocks))
        {
            ColliderRule.Of(def).ShouldNotBe(ColliderClass.Blocks, def.Id);
        }

        ColliderRule.IsTiny(9, 11).ShouldBeTrue();
        ColliderRule.IsTiny(10, 8).ShouldBeFalse();
        ColliderRule.IsTiny(8, 12).ShouldBeFalse();
        ColliderRule.MinBlockerWidth(104, 54).ShouldBe(63);
        ColliderRule.MinBaseWidth(26).ShouldBe(24);
        ColliderRule.MinBaseWidth(4).ShouldBe(6);
        ColliderRule.MinBlockerWidth(14, 78).ShouldBe(6);
        ColliderRule.MinBlockerWidth(10, 34).ShouldBe(6);
        ColliderRule.MinBlockerWidth(60, 80).ShouldBe(36);
    }

    private static void Report(List<string> failures)
    {
        foreach (string failure in failures)
        {
            GD.Print($"COLLIDER {failure}");
        }

        failures.Count.ShouldBe(0, string.Join("; ", failures.Take(5)));
    }

    /// <summary>Returns the widest opaque span of the lowest rows of a sprite, the base the ground blocker must cover.</summary>
    private static int BaseWidth(PixelCanvas canvas, int rows)
    {
        int widest = 0;
        for (int y = Math.Max(0, canvas.Height - Math.Max(6, rows)); y < canvas.Height; y++)
        {
            int x0 = -1;
            int x1 = -1;
            for (int x = 0; x < canvas.Width; x++)
            {
                if (canvas.Get(x, y).A > 0.5f)
                {
                    x0 = x0 < 0 ? x : x0;
                    x1 = x;
                }
            }

            widest = Math.Max(widest, x0 < 0 ? 0 : x1 - x0 + 1);
        }

        return widest;
    }

    private static Rect2I OpaqueBox(PixelCanvas canvas)
    {
        int x0 = canvas.Width;
        int x1 = -1;
        int y0 = canvas.Height;
        int y1 = -1;
        for (int y = 0; y < canvas.Height; y++)
        {
            for (int x = 0; x < canvas.Width; x++)
            {
                if (canvas.Get(x, y).A > 0.5f)
                {
                    x0 = Math.Min(x0, x);
                    x1 = Math.Max(x1, x);
                    y0 = Math.Min(y0, y);
                    y1 = Math.Max(y1, y);
                }
            }
        }

        return x1 < 0 ? new Rect2I(0, 0, canvas.Width, canvas.Height) : new Rect2I(x0, y0, x1 - x0 + 1, y1 - y0 + 1);
    }
}
#endif
