namespace Markwardt.ZombieSurvival;

/// <summary>The feats of campfire cooking and which requests the compass can follow.</summary>
public class CookingFeatTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void MealsOffTheFireEarnTwoFeats()
    {
        AchievementCatalog.All.Count(a => a.Stat == PlayStat.CampfireMeals).ShouldBe(2);
        AchievementCatalog.Find("hot_meal")!.IsMet(new Dictionary<PlayStat, int> { [PlayStat.CampfireMeals] = 1 }).ShouldBeTrue();
        AchievementCatalog.Find("trail_cook")!.IsMet(new Dictionary<PlayStat, int> { [PlayStat.CampfireMeals] = 24 }).ShouldBeFalse();
        AchievementIcons.MotifOf(PlayStat.CampfireMeals).ShouldBe(21);
    }

    [Test]
    public void RequestsWithAPlaceCanBeTracked()
    {
        foreach (RequestKind kind in new[] { RequestKind.Clear, RequestKind.Scout, RequestKind.Recover })
        {
            RequestRules.CanTrack(new SurvivorRequest { Kind = kind, Building = 3 }).ShouldBeTrue();
            RequestRules.CanTrack(new SurvivorRequest { Kind = kind }).ShouldBeFalse();
            RequestRules.BuildingCompassName(kind, "Marrow House").ShouldContain("Marrow House");
        }

        foreach (RequestKind kind in ErrandRules.Kinds)
        {
            RequestRules.CanTrack(new SurvivorRequest { Kind = kind }).ShouldBeTrue();
        }

        foreach (RequestKind kind in new[] { RequestKind.Fetch, RequestKind.Medicine, RequestKind.Defend })
        {
            RequestRules.CanTrack(new SurvivorRequest { Kind = kind, Building = 3 }).ShouldBeFalse();
        }
    }
}
