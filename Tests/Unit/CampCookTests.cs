namespace Markwardt.ZombieSurvival;

/// <summary>Cooking over a campfire: the dishes, how they go on and come off, how they are kept and how they are painted.</summary>
public class CampCookTests(Node testScene) : TestClass(testScene)
{
    private static Func<string, int> Holding(params string[] items)
        => id => items.Count(i => i == id);

    [Test]
    public void EveryDishIsMadeOfRealItemsAndHasItsOwnOutput()
    {
        CookRules.Dishes.Select(d => d.Output).Distinct().Count().ShouldBe(CookRules.Dishes.Count);
        foreach (CookDish dish in CookRules.Dishes)
        {
            ItemCatalog.Exists(dish.Output).ShouldBeTrue(dish.Output);
            dish.Inputs.ShouldAllBe(i => ItemCatalog.Exists(i.Item) && i.Count > 0, dish.Output);
        }
    }

    [Test]
    public void APotDishNeedsThePotAndOtherwiseTheFoodGoesOnAStick()
    {
        string[] stew = ["mushroom", "mushroom", "herbs", "cleanwater"];
        CookRules.For("mushroom", Holding(stew), [])!.Output.ShouldBe("friedmushrooms");
        CookRules.For("mushroom", Holding([.. stew, "cookpot"]), [])!.Output.ShouldBe("mushroomstew");
        List<CookPiece> full = [new() { Place = CookRules.PotPlace, Dish = "cookedfish" }];
        CookRules.For("mushroom", Holding([.. stew, "cookpot"]), full)!.Output.ShouldBe("friedmushrooms");
        CookRules.For("apple", Holding("apple"), []).ShouldBeNull();
    }

    [Test]
    public void AFireHoldsThreeAndOnlyOnePot()
    {
        List<CookPiece> food = [];
        for (int i = 0; i < CookRules.Places; i++)
        {
            int place = CookRules.FreePlace(food, CookStyle.Spit);
            place.ShouldBeGreaterThanOrEqualTo(0);
            food.Add(new CookPiece { Place = place, Dish = "cookedfish" });
        }

        CookRules.FreePlace(food, CookStyle.Spit).ShouldBe(-1);
        food.RemoveAll(p => p.Place != CookRules.PotPlace);
        CookRules.FreePlace(food, CookStyle.Pot).ShouldBe(-1);
    }

    [Test]
    public void ADishComesOffRawThenDoneThenCharred()
    {
        CookPiece piece = new() { Dish = "boiledcrayfish" };
        CookRules.Yield(piece).ShouldBe([("crayfish", 2), ("cleanwater", 1)]);
        piece.Cooked = CookRules.CookSeconds(CookStyle.Pot);
        CookRules.StageOf(piece).ShouldBe(CookStage.Done);
        CookRules.Yield(piece).ShouldBe([("boiledcrayfish", 1)]);
        piece.Cooked += CookRules.KeepSeconds(CookStyle.Pot) - 1f;
        CookRules.StageOf(piece).ShouldBe(CookStage.Catching);
        piece.Cooked += 1f;
        CookRules.Yield(piece).ShouldBe([(ItemCatalogCooking.Charred, 1)]);
        CookRules.Heat(2).ShouldBeLessThan(CookRules.Heat(0));
    }

    [Test]
    public void TheHandReachesForWhatIsAboutToBurnFirst()
    {
        CookPiece raw = new() { Place = 0, Dish = "cookedfish" };
        CookPiece done = new() { Place = 1, Dish = "cookedrabbit", Cooked = CookRules.CookSeconds(CookStyle.Spit) };
        CookPiece catching = new() { Place = 2, Dish = "roasteel", Cooked = CookRules.CookSeconds(CookStyle.Spit) + CookRules.KeepSeconds(CookStyle.Spit) - 2f };
        CookRules.NextReady([raw]).ShouldBeNull();
        CookRules.NextReady([raw, done, catching]).ShouldBe(catching);
        CookRules.NextReady([raw, done]).ShouldBe(done);
    }

    [Test]
    public void FoodStaysOnItsFireThroughASaveAndOldSavesHaveNone()
    {
        Campfire fire = new() { Id = 3, Zone = 1, X = 400f, Y = 280f, Left = 200f };
        fire.Food.Add(new CookPiece { Place = 2, Dish = "cookedfish", Cooked = 11f });
        Campfire back = Campfire.FromJson(Campfire.ToJson([fire])).Single();
        back.Food.Single().Dish.ShouldBe("cookedfish");
        back.Food.Single().Place.ShouldBe(2);
        back.Food.Single().Cooked.ShouldBe(11f);
        Campfire.FromJson("[{\"Id\":1,\"Zone\":1,\"X\":1,\"Y\":1,\"Left\":5}]").Single().Food.ShouldBeEmpty();
        CookRules.Sanitized([new CookPiece { Place = 9, Dish = "cookedfish" }, new CookPiece { Dish = "nothing" }, new CookPiece { Place = 1, Dish = "roastcorn" }, new CookPiece { Place = 1, Dish = "cookedfish" }]).Single().Dish.ShouldBe("roastcorn");
    }

    [Test]
    public void EveryDishLooksDifferentRawDoneAndBurnt()
    {
        foreach (CookDish dish in CookRules.Dishes)
        {
            List<string> pictures = new[] { CookStage.Raw, CookStage.Done, CookStage.Burnt }.Select(stage => Pixels(CookArt.Paint([(dish.Output, CookRules.PotPlace, stage)]))).ToList();
            pictures.Distinct().Count().ShouldBe(3, dish.Output);
        }

        CookArt.Paint(CookRules.Dishes.Take(3).Select((d, i) => (d.Output, i, CookStage.Done)).ToList()).Spilled.ShouldBe(0);
    }

    private static string Pixels(PixelCanvas canvas)
        => Convert.ToBase64String(canvas.Image.GetData());
}
