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

    private static string[] Spilling(IEnumerable<string> ids, Func<string, int> looks, Action<string, int> paint)
    {
        List<string> spilling = [];
        foreach (string id in ids)
        {
            for (int look = 0; look < looks(id); look++)
            {
                int before = PixelText.Spilled;
                paint(id, look);
                if (PixelText.Spilled != before)
                {
                    spilling.Add($"{id}:{look}");
                }
            }
        }

        return [.. spilling];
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

    [Test]
    public void LetteringOnStreetPropsStaysOnTheSprite()
        => Spilling(StreetPropCatalog.All.Select(d => d.Id), StreetArt.Variants, (id, look) => StreetArt.Prop(id, look)).ShouldBeEmpty();

    [Test]
    public void LetteringOnRoomPropsStaysOnTheSprite()
        => Spilling(PropCatalog.All.Select(d => d.Id), InteriorArt.Variants, (id, look) => InteriorArt.Prop(id, look)).ShouldBeEmpty();

    [Test]
    public void ABackstopForLetteringThatRunsOffNoticesIt()
    {
        int before = PixelText.Spilled;
        PixelText.Draw(new PixelCanvas(12, 8), "HOSPITAL", 2, 1, Colors.White);
        PixelText.Spilled.ShouldBe(before + 1);
    }
}
