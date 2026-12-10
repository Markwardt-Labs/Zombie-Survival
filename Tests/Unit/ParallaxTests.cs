namespace Markwardt.ZombieSurvival;

public class ParallaxTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void NearerLayersFollowTheCameraMore()
    {
        ParallaxFactors.Backdrop.ShouldBe(0f);
        ParallaxFactors.Clouds.ShouldBeGreaterThan(0f);
        ParallaxFactors.Clouds.ShouldBeLessThan(ParallaxFactors.Horizon);
        ParallaxFactors.Horizon.ShouldBeLessThan(ParallaxFactors.Skyline[0]);
        for (int i = 1; i < ParallaxFactors.Skyline.Length; i++)
        {
            ParallaxFactors.Skyline[i].ShouldBeGreaterThan(ParallaxFactors.Skyline[i - 1]);
        }

        ParallaxFactors.Towers[1].ShouldBeGreaterThan(ParallaxFactors.Skyline[^1]);
        ParallaxFactors.Towers[0].ShouldBeGreaterThan(ParallaxFactors.Towers[1]);
        ParallaxFactors.Towers[0].ShouldBeLessThan(1f);
    }

    [Test]
    public void LayersSlideAtTheirFractionOfTheCameraSpeed()
    {
        SkylineRank near = new(6000f, 3, 0, ParallaxFactors.Towers[0], District.Downtown);
        SkylineRank far = new(6000f, 3, 1, ParallaxFactors.Towers[1], District.Downtown);
        near.Follow(1000f);
        far.Follow(1000f);
        float nearScreen = near.Position.X - 1000f;
        float farScreen = far.Position.X - 1000f;
        nearScreen.ShouldBe(-420f, 1f);
        farScreen.ShouldBe(-280f, 1f);
        SkyBand fixedBand = new(6000f, 0f, layers => layers.Backdrop);
        fixedBand.Follow(2500f);
        fixedBand.Position.X.ShouldBe(2500f);
    }

    [Test]
    public void TheNearTowersAreDimmedUnderADarkSkyAndOnlyByDayKeepTheirLightness()
    {
        SkylineView.NearShade(SkyPhase.Day, SkyPhase.Day, 0f).ShouldBe(1f);
        foreach (SkyPhase phase in new[] { SkyPhase.Night, SkyPhase.Dawn, SkyPhase.Dusk })
        {
            // The far rank is painted at 0.74 of the near one.
            SkylineView.NearShade(phase, phase, 0f).ShouldBeLessThan(0.74f, phase.ToString());
        }
    }
}
