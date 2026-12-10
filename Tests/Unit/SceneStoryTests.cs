namespace Markwardt.ZombieSurvival;

/// <summary>Every room scene has something to say and something to take, and taking it shows in the picture.</summary>
public class SceneStoryTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EverySceneHasAStoryWithARealItem()
    {
        foreach (string id in PropCatalog.SceneIds)
        {
            SceneStory story = SceneStories.Of(id).ShouldNotBeNull(id);
            ItemCatalog.Get(story.Item).Id.ShouldBe(story.Item, id);
            story.Count.ShouldBeGreaterThan(0, id);
            new[] { story.First, story.Second, story.After }.Distinct().Count().ShouldBe(3, id);
        }
    }

    [Test]
    public void TakingTheKeepsakeChangesTheScene()
    {
        foreach (string id in PropCatalog.SceneIds)
        {
            SceneStory story = SceneStories.Of(id).ShouldNotBeNull(id);
            Image full = InteriorArt.Prop(id, 0).Image;
            Image emptied = InteriorArt.Prop(id, 0, true).Image;
            new Rect2I(0, 0, full.GetWidth(), full.GetHeight()).Encloses(story.Gone).ShouldBeTrue(id);
            int lost = 0;
            for (int y = 0; y < full.GetHeight(); y++)
            {
                for (int x = 0; x < full.GetWidth(); x++)
                {
                    if (full.GetPixel(x, y).A > 0.5f && emptied.GetPixel(x, y).A <= 0.5f)
                    {
                        lost++;
                    }
                }
            }

            lost.ShouldBeGreaterThanOrEqualTo(8, id);
        }
    }

    [Test]
    public void TakenKeysAreToldApartFromContainers()
    {
        SceneStories.IsKey(SceneStories.Key(3, 7)).ShouldBeTrue();
        SceneStories.IsKey("3:7").ShouldBeFalse();
    }
}
