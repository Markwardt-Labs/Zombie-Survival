namespace Markwardt.ZombieSurvival;

public class PanelTextTests(Node testScene) : TestClass(testScene)
{
    private static int Have(string item)
        => item switch { "scrap" => 5, "cloth" => 1, _ => 0 };

    [Test]
    public void ACountShowsWhatIsNeededOrWhatIsHeldOverIt()
    {
        PanelText.Count(5, 3, false).ShouldBe("3");
        PanelText.Count(5, 3, true).ShouldBe("5/3");
        PanelText.Count(0, 2, true).ShouldBe("0/2");
    }

    [Test]
    public void StockAndDailyUsesReadAsShortLines()
    {
        PanelText.Stock(3).ShouldBe("x3");
        PanelText.Stock(0).ShouldBe("sold");
        PanelText.Uses(2, 3).ShouldBe("2 of 3 left today");
        PanelText.Uses(0, 3).ShouldBe("none left today");
        PanelText.Uses(5, 0).ShouldBe(string.Empty);
    }

    [Test]
    public void AffordabilityAndShortfallFollowTheBag()
    {
        List<ItemAmount> enough = [new("scrap", 3), new("cloth", 1)];
        List<ItemAmount> short2 = [new("scrap", 3), new("cloth", 3)];
        PanelText.Affordable(enough, Have).ShouldBeTrue();
        PanelText.Affordable(short2, Have).ShouldBeFalse();
        PanelText.Shortfall(enough, Have).ShouldBeNull();
        PanelText.Shortfall(short2, Have).ShouldBe("Needs 2 more cloth");
        PanelText.Affordable([], Have).ShouldBeTrue();
    }

    [Test]
    public void TheBagIsWorthWhatItsItemsAreWorth()
    {
        PanelText.Worth([new ItemAmount("beans", 2), new ItemAmount("scrap", 1)]).ShouldBe((ItemValues.Of("beans") * 2) + ItemValues.Of("scrap"));
    }

    [Test]
    public void TheCueNeverShowsTrustAsANumber()
    {
        PanelText.Cue(0, 0).ShouldBe("new face");
        PanelText.Cue(3, 1).ShouldBe(string.Empty);
        PanelText.Cue(3, PlaceRules.FriendTrust).ShouldBe("friend");
        PanelText.Cue(3, DialogueState.MaxTrust).ShouldNotMatch(@"\d");
    }

    [Test]
    public void StandingMarginAndConditionLines()
    {
        PanelText.Standing(StandingTier.Trusted, 0.075f).ShouldBe("Trusted: 8 percent off");
        PanelText.Standing(StandingTier.Stranger, 0f).ShouldBe("Stranger: full prices");
        PanelText.Margin(0.25f).ShouldBe("Asks 25 percent over worth");
        PanelText.Condition(0.2f).ShouldBe("Condition 80 percent");
        PanelText.Condition(2f).ShouldBe("Condition 0 percent");
        PanelText.TradeSummary(StandingTier.Known, 0.025f, 0.08f).ShouldContain("dear");
        PanelText.TradeSummary(StandingTier.Known, 0.025f, -0.08f).ShouldContain("kind");
        PanelText.TradeSummary(StandingTier.Known, 0.025f, 0f).ShouldContain("steady");
    }

    [Test]
    public void NoWordingUsesAnEmDash()
    {
        string dash = ((char)0x2014).ToString();
        string all = string.Join(' ', PanelText.Cue(0, 0), PanelText.Standing(StandingTier.Known, 0.05f), PanelText.Margin(0.25f), PanelText.Condition(0.5f), PanelText.TradeSummary(StandingTier.Known, 0f, 0f), PanelText.Uses(1, 2), PanelText.ChipTip("scrap", 2));
        all.ShouldNotContain(dash);
    }
}
