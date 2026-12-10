namespace Markwardt.ZombieSurvival;

/// <summary>Things hung on a back wall are drawn clear of the tall furniture standing before them.</summary>
public class WallDecorTests(Node testScene) : TestClass(testScene)
{
    private static ZoneInfo Floor(int seed, Func<ZoneInfo, bool> wanted)
        => TestCities.Get(seed).Zones.Where(z => z.IsRoom).First(wanted);

    [Test]
    public void DecorationsBehindFurnitureAreDrawnClearWithoutLeavingTheWall()
    {
        float before = 0f;
        float after = 0f;
        foreach (ZoneInfo zone in TestCities.Get(15).Zones.Where(z => z.IsRoom).Take(120))
        {
            IReadOnlyDictionary<int, Vector2> offsets = WallDecorRules.Offsets(zone);
            List<Rect2> furniture = [.. zone.Props.Where(p => p.Def.Placement is PropPlacement.Back or PropPlacement.Floor).Select(WallDecorRules.StandingRect)];
            foreach (PlacedProp prop in zone.Props.Where(p => p.Def.Placement == PropPlacement.Wall))
            {
                Rect2 rect = WallDecorRules.HungRect(prop);
                before += WallDecorRules.Covered(rect, furniture);
                Vector2 offset = offsets.GetValueOrDefault(prop.Index);
                rect.Position += offset;
                after += WallDecorRules.Covered(rect, furniture);
                offset.Y.ShouldBeLessThanOrEqualTo(Math.Max(0f, -WallDecorRules.HungRect(prop).Position.Y));
                Math.Abs(offset.X).ShouldBeLessThanOrEqualTo(WallDecorRules.MostAside);
                if (offset.Y < 0f)
                {
                    rect.Position.Y.ShouldBeGreaterThanOrEqualTo(4f);
                }
            }
        }

        before.ShouldBeGreaterThan(0f);
        after.ShouldBeLessThan(before * 0.2f);
    }

    [Test]
    public void DecorationsNeverLieOnOneAnotherNorReachAboveTheWall()
    {
        int lying = 0;
        foreach (ZoneInfo zone in TestCities.Get(4).Zones.Where(z => z.IsRoom))
        {
            IReadOnlyDictionary<int, Vector2> offsets = WallDecorRules.Offsets(zone);
            List<Rect2> hung = [];
            foreach (PlacedProp prop in zone.Props.Where(p => p.Def.Placement == PropPlacement.Wall))
            {
                Rect2 rect = WallDecorRules.HungRect(prop);
                rect.Position += offsets.GetValueOrDefault(prop.Index);
                rect.Position.Y.ShouldBeGreaterThanOrEqualTo(0f, $"{zone.Id} {prop.Def.Id}");
                lying += hung.Count(h => h.Intersects(rect));
                hung.Add(rect);
            }
        }

        lying.ShouldBe(0);
    }

    [Test]
    public void AClearDecorationStaysWhereItWasPlaced()
    {
        ZoneInfo zone = Floor(15, z => z.Props.Any(p => p.Def.Placement == PropPlacement.Wall));
        IReadOnlyDictionary<int, Vector2> offsets = WallDecorRules.Offsets(zone);
        List<Rect2> furniture = [.. zone.Props.Where(p => p.Def.Placement is PropPlacement.Back or PropPlacement.Floor).Select(WallDecorRules.StandingRect)];
        List<PlacedProp> decor = [.. zone.Props.Where(p => p.Def.Placement == PropPlacement.Wall)];
        foreach (PlacedProp prop in decor.Where(p => WallDecorRules.HungRect(p).Position.Y >= 0f && WallDecorRules.Covered(WallDecorRules.HungRect(p), furniture) <= 0f && !decor.Any(o => o.Index < p.Index && WallDecorRules.HungRect(o).Intersects(WallDecorRules.HungRect(p)))))
        {
            offsets.ContainsKey(prop.Index).ShouldBeFalse();
        }
    }
}
