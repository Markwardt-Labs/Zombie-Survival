namespace Markwardt.ZombieSurvival;

/// <summary>Painted flames give light: burning props and flame or lantern loops all have one.</summary>
public class PropFireTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EveryPropPaintedBurningHasAFire()
    {
        foreach (string id in new[] { "roof_brazier", "lantern_stand", "candle_shrine", "boil_pot" })
        {
            StreetPropDef def = StreetPropCatalog.Get(id);
            PropFire fire = PropFires.Of(id).ShouldNotBeNull();
            fire.Height.ShouldBeInRange(0f, def.Height);
            fire.Radius.ShouldBeGreaterThan(0f);
        }
    }

    [Test]
    public void EveryFlameAndLanternLoopGivesLight()
    {
        foreach (AmbientLoopKind kind in new[] { AmbientLoopKind.Campfire, AmbientLoopKind.Flame, AmbientLoopKind.GasFlare, AmbientLoopKind.TorchFlame, AmbientLoopKind.PatioGlow, AmbientLoopKind.HangingLantern })
        {
            PropFires.OfLoop(kind).ShouldNotBeNull();
        }

        PropFires.OfLoop(AmbientLoopKind.Drip).ShouldBeNull();
    }
}
