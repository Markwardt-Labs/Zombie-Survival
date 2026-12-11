namespace Markwardt.ZombieSurvival;

public class GroundFireRulesTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void TheFlamesOfAPatchCoverTheGroundThatBurns()
    {
        float radius = GadgetRules.FireRadius;
        foreach (int seed in new[] { 0, 7, 1500 })
        {
            IReadOnlyList<Vector2> spots = GroundFireRules.Spots(seed, radius);
            spots.Count.ShouldBe(GroundFireRules.Tongues);
            spots.ShouldAllBe(s => s.Length() <= radius);
            spots.Min(s => s.X).ShouldBeLessThan(-radius * 0.6f);
            spots.Max(s => s.X).ShouldBeGreaterThan(radius * 0.6f);
            spots.Count(s => s.Y < 0f).ShouldBeGreaterThan(6, "flames behind whoever stands in the fire");
            spots.Count(s => s.Y >= 0f).ShouldBeGreaterThan(6, "flames in front of whoever stands in the fire");
        }
    }

    [Test]
    public void ASmokeCloudSpreadsAsWideAsItBlinds()
    {
        float radius = GadgetRules.SmokeRadius;
        IReadOnlyList<(Vector2 Center, float Size)> puffs = GroundFireRules.Puffs(radius, 2f);
        puffs.Min(p => p.Center.X - p.Size).ShouldBeLessThan(-radius * 0.7f);
        puffs.Max(p => p.Center.X + p.Size).ShouldBeGreaterThan(radius * 0.7f);
        puffs.Max(p => p.Center.X + p.Size).ShouldBeLessThan(radius * 1.15f);
    }

    [Test]
    public void TheFlamesOfACampfireStartInItsPit()
    {
        for (int stage = 0; stage < 3; stage++)
        {
            PixelCanvas pit = CampfireArt.Paint(stage);

            // The pit sprite hangs its row Height - 5 on the place of the fire.
            int row = (int)(CampfireActor.FlameBase + CampfireArt.Height - 5f);
            pit.Get(CampfireArt.Width / 2, row).A.ShouldBeGreaterThan(0.5f, $"stage {stage}: the flame hangs over the pit");
        }
    }

    [Test]
    public void TheFlamesOfACampFireStartOnItsSticks()
    {
        Image camp = SocialArt.Texture(SocialArt.Fire(false)).GetImage();
        int row = (int)(camp.GetHeight() - 3 + ZoneView.CampFlameBase);
        camp.GetPixel(camp.GetWidth() / 2, row).A.ShouldBeGreaterThan(0.5f);
    }
}
