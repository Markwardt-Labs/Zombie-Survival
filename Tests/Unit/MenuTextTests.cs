namespace Markwardt.ZombieSurvival;

public class MenuTextTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void DistancesAreReadInMetersNotPixels()
    {
        InventoryModel.Meters(240f).ShouldBe("12 m");
        InventoryModel.Meters(26f).ShouldBe("1.3 m");
        InventoryModel.Meters(40f).ShouldBe("2 m");
        IEnumerable<string> texts = ItemCatalog.All.Select(i => i.Description)
            .Concat(ModRules.All.Select(m => m.Description))
            .Concat(HintPlan.All.Select(h => h.Text))
            .Concat(AchievementCatalog.All.Select(a => a.Description));
        foreach (string text in texts)
        {
            System.Text.RegularExpressions.Regex.IsMatch(text, @"\b(px|pixels?)\b").ShouldBeFalse(text);
        }
    }

    [Test]
    public void TheRadioDoesNotAskForABaseThatIsThere()
    {
        UiText.RadioSilence(false).ShouldContain("Pick a base");
        UiText.RadioSilence(true).ShouldNotContain("Pick a base");
    }

    [Test]
    public void HintsAndAwardsCanBeToldApartByTheirTitles()
    {
        HintPlan.All.Select(h => h.Title).ShouldBeUnique();
        AchievementCatalog.All.Select(a => a.Name).ShouldBeUnique();
    }
}
