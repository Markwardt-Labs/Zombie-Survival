namespace Markwardt.ZombieSurvival;

public class GroundDecalTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void DecalsAreLowPropsNobodyBumpsInto()
    {
        foreach (string id in StreetPropCatalog.Decals)
        {
            StreetPropDef def = StreetPropCatalog.Get(id);
            def.Blocks.ShouldBeFalse(id);
            def.Height.ShouldBeLessThanOrEqualTo(14, id);
        }
    }

    [Test]
    public void StandingThingsStayDepthSorted()
    {
        StreetPropCatalog.IsDecal("puddle").ShouldBeTrue();
        StreetPropCatalog.IsDecal("manhole").ShouldBeTrue();
        StreetPropCatalog.IsDecal("trash_can").ShouldBeFalse();
        StreetPropCatalog.IsDecal("cone").ShouldBeFalse();
    }
}
