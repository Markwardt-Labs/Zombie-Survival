namespace Markwardt.ZombieSurvival;

public class RecentKeysTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void TheOldestKeysAreNamedOnceMoreThanTheLimitAreHeld()
    {
        RecentKeys<int> keys = new(3);
        keys.Add(1).ShouldBeEmpty();
        keys.Add(2).ShouldBeEmpty();
        keys.Add(3).ShouldBeEmpty();
        keys.Add(2).ShouldBeEmpty();
        keys.Add(4).ShouldBe([1]);
        keys.Add(5).ShouldBe([2]);
        keys.Count.ShouldBe(3);
    }

    [Test]
    public void AKeyThatWasDroppedCanComeBackAndTheCountStaysAtTheLimit()
    {
        RecentKeys<string> keys = new(2);
        keys.Add("a");
        keys.Add("b");
        keys.Add("c").ShouldBe(["a"]);
        keys.Add("a").ShouldBe(["b"]);
        keys.Count.ShouldBe(2);
        for (int i = 0; i < 1000; i++)
        {
            keys.Add($"k{i}");
        }

        keys.Count.ShouldBe(2);
    }
}
