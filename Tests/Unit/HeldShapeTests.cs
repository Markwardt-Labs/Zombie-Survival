namespace Markwardt.ZombieSurvival;

public sealed class HeldShapeTests(Node testScene) : TestClass(testScene)
{
    private static readonly FigureLook holder = ArtLibrary.FigureOf(SurvivorLook.Random(new SeededRandom(3)));

    [Test]
    public void StavesAndSpearsAreNotHeldAsHockeySticks()
        => ShouldBeHeldAsThemselves("spear", "boarspear", "quarterstaff", "walkingstick", "cane", "tentpole", "entrenching", "golfclub");

    [Test]
    public void LongToolsAreNotHeldAsCrowbars()
        => ShouldBeHeldAsThemselves("boathook", "boltcutters", "lugwrench", "wrench", "warpick", "halligan");

    [Test]
    public void SawsAndHammersAreNotHeldAsAxes()
        => ShouldBeHeldAsThemselves("chainsaw", "sledge", "bullsledge", "maul", "warhammer", "impacthammer");

    [Test]
    public void SmallToolsAreNotHeldAsCleaversOrKnives()
        => ShouldBeHeldAsThemselves("hedgeshears", "bonesaw", "hatchet", "tomahawk", "screwdriver", "sap");

    [Test]
    public void ShieldsBatonsAndKitchenWoodHaveShapesOfTheirOwn()
        => ShouldBeHeldAsThemselves("riotshield", "mallet", "rollingpin", "cricketbat", "tonfa", "ironmace", "pikepole", "stunprod", "policebaton");

    [Test]
    public void BowsAndTheSlingAreNotHeldAsCrossbows()
        => ShouldBeHeldAsThemselves("bow", "compoundbow", "slingshot");

    [Test]
    public void TheNamedGunsArePaintedAsLongAsTheGunsTheyAre()
    {
        WeaponLooks.Of("marshalrevolver")!.Length.ShouldBeGreaterThanOrEqualTo(WeaponLooks.Of("revolver")!.Length - 0.04f);
        WeaponLooks.Of("callowayrifle")!.Length.ShouldBeGreaterThanOrEqualTo(WeaponLooks.Of("huntingrifle")!.Length - 0.04f);
        foreach (string id in new[] { "marshalrevolver", "callowayrifle" })
        {
            ItemCatalog.Get(id).Reach.ShouldBe(RangedRules.Of(id)!.Range, id);
        }
    }

    private static void ShouldBeHeldAsThemselves(params string[] ids)
    {
        foreach (string id in ids)
        {
            WeaponLook look = WeaponLooks.Get(ModLook.Combine(WeaponLooks.Code(id), 0x7F))!;
            look.Shape.ShouldBe(id);
            FigureWeapon style = Enum.Parse<FigureWeapon>(look.Style.ToString());
            FigureSheet.Painted own = FigureSheet.Paint(holder, style, look);
            Image plain = FigureSheet.Paint(holder, style, look with { Shape = null }).Frames.First();
            own.Frames.First().GetData().ShouldNotBe(plain.GetData(), id);
            foreach (Image image in own.Frames)
            {
                Rect2I used = image.GetUsedRect();
                used.Position.X.ShouldBeGreaterThan(0, id);
                used.Position.Y.ShouldBeGreaterThan(0, id);
                used.End.X.ShouldBeLessThan(image.GetWidth(), id);
            }
        }
    }
}
