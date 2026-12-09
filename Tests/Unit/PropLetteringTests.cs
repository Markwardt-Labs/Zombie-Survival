namespace Markwardt.ZombieSurvival;

public class PropLetteringTests(Node testScene) : TestClass(testScene)
{
    private static bool Draws(Func<int, PixelCanvas> paint)
    {
        int before = PixelText.Drawn;
        for (int seed = 0; seed < 3; seed++)
        {
            paint(seed);
        }

        return PixelText.Drawn > before;
    }

    [Test]
    public void StreetPropsThatDrawTextAreNeverMirroredAndOthersMayBe()
    {
        List<string> wrong = [];
        foreach (StreetPropDef def in StreetPropCatalog.All)
        {
            bool draws = Draws(seed => StreetArt.Prop(def.Id, seed));
            if (PropLettering.CanFlipStreet(def.Id) == draws)
            {
                wrong.Add($"{def.Id} (draws text: {draws})");
            }
        }

        GD.Print("LETTERING " + string.Join(",", wrong));
        wrong.ShouldBeEmpty();
    }

    [Test]
    public void FurnitureThatDrawsTextIsNeverMirroredAndOthersMayBe()
    {
        List<string> wrong = [];
        foreach (PropDef def in PropCatalog.All.Where(d => !d.Id.StartsWith("manor_", StringComparison.Ordinal)))
        {
            bool draws = Draws(seed => InteriorArt.Prop(def.Id, seed));
            if (PropLettering.CanFlipRoom(def.Id) == draws)
            {
                wrong.Add($"{def.Id} (draws text: {draws})");
            }
        }

        GD.Print("LETTERING " + string.Join(",", wrong));
        wrong.ShouldBeEmpty();
    }

    [Test]
    public void MarkedPropsReadTheSameWhateverTheirRolledFlip()
    {
        StreetProp sign = new() { Id = "tunnel_graffiti", Position = Vector2.Zero, Seed = 1, Flip = true };
        sign.Flip.ShouldBeFalse();
        StreetProp bin = new() { Id = "car_sedan", Position = Vector2.Zero, Seed = 1, Flip = true };
        bin.Flip.ShouldBeTrue();
    }
}
