namespace Markwardt.ZombieSurvival;

public class FlashlightTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void TheFlashlightLightsAllAroundAndFadesToItsEdge()
    {
        Image image = LightTextures.Aura.GetImage();
        int middle = image.GetWidth() / 2;
        int half = image.GetWidth() / 4;
        float behind = image.GetPixel(middle - half, middle).R;
        behind.ShouldBeGreaterThan(0.5f);
        image.GetPixel(middle + half, middle).R.ShouldBe(behind, 0.05f);
        image.GetPixel(middle, middle - half).R.ShouldBe(behind, 0.05f);
        image.GetPixel(middle, middle + half).R.ShouldBe(behind, 0.05f);
        image.GetPixel(0, middle).R.ShouldBeLessThan(0.01f);
        LightTextures.AuraLevel(0f).ShouldBe(1f);
        LightTextures.AuraLevel(1f).ShouldBe(0f);
    }
}
