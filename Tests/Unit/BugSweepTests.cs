namespace Markwardt.ZombieSurvival;

public class BugSweepTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void TheFlameOfABurningBarrelStartsOnTheBarrelNotAboveIt()
    {
        foreach (int seed in new[] { 0, 1, 2 })
        {
            PixelCanvas barrel = StreetArt.Prop("fire_barrel", seed);
            float baseAbove = FireLight.FlameRise + ZoneView.BarrelFireDrop;
            int row = (int)(barrel.Height - baseAbove);
            bool solid = false;
            for (int x = barrel.Width / 2 - 3; x <= barrel.Width / 2 + 3; x++)
            {
                solid |= barrel.Get(x, row).A > 0.5f;
            }

            solid.ShouldBeTrue($"seed {seed}: the flame base at {baseAbove} px above the foot of a {barrel.Height} px barrel hangs in the air");
        }
    }
}
