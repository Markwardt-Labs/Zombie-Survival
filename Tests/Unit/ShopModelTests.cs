namespace Markwardt.ZombieSurvival;

public class ShopModelTests(Node testScene) : TestClass(testScene)
{
    private static TradeOffer Offer(string give, int count, int stock, bool special, params (string Item, int Count)[] ask)
        => new() { Give = new TradeStack(give, count), Ask = [.. ask.Select(a => new TradeStack(a.Item, a.Count))], Stock = stock, Special = special };

    [Test]
    public void StallOffersBecomeRowsWithStockAndBlockers()
    {
        List<TradeOffer> offers = [Offer("bandage", 2, 3, false, ("scrap", 6)), Offer("medkit", 1, 1, true, ("beans", 4), ("bar", 3)), Offer("fuel", 1, 0, false, ("planks", 5))];
        IReadOnlyList<ShopRow> rows = ShopModel.Deals(offers, o => o.Stock == 0 ? "Sold out" : o.Special ? "Too far away" : null);
        rows.Count.ShouldBe(3);
        rows[0].Enabled.ShouldBeTrue();
        rows[0].Note.ShouldBe("x3");
        rows[0].Button.ShouldBe("Buy");
        rows[0].Price.ShouldBe([new ItemAmount("scrap", 6)]);
        rows[1].Rare.ShouldBeTrue();
        rows[1].Button.ShouldBe("Rare");
        rows[1].Note.ShouldBe("Rare find, x1");
        rows[1].Enabled.ShouldBeFalse();
        rows[1].Reason.ShouldBe("Too far away");
        rows[1].Price.Count.ShouldBe(2);
        rows[2].Note.ShouldBe("sold");
        rows.ShouldAllBe(r => r.FromStall);
        rows.Select(r => r.Index).ShouldBe([0, 1, 2]);
    }

    [Test]
    public void TheBagListsWantedItemsFirstThenTheDearest()
    {
        List<TradeOffer> offers = [Offer("bandage", 2, 3, false, ("scrap", 6))];
        IReadOnlyList<ShopRow> rows = ShopModel.Deals(offers, _ => null);
        Dictionary<string, int> bag = new() { ["beans"] = 4, ["scrap"] = 2, ["medkit"] = 1, ["empty"] = 0 };
        IReadOnlyList<BagRow> shown = ShopModel.Bag(bag, rows);
        shown.Select(b => b.Item).ShouldNotContain("empty");
        shown[0].Item.ShouldBe("scrap");
        shown[0].Wanted.ShouldBeTrue();
        shown.Skip(1).ShouldAllBe(b => !b.Wanted);
        shown[1].Value.ShouldBeGreaterThanOrEqualTo(shown[2].Value);
        ShopModel.BagWorth(shown).ShouldBe((ItemValues.Of("scrap") * 2) + (ItemValues.Of("beans") * 4) + ItemValues.Of("medkit"));
    }
}
