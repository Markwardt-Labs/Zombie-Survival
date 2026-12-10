namespace Markwardt.ZombieSurvival;

public class FindCircumstanceTests(Node testScene) : TestClass(testScene)
{
    private static EncounterPlan Plan(int seed)
        => new() { Key = "enc:1:0", Kind = EncounterKind.MovingBoxes, Zone = 1, Index = 0, District = District.Suburbs, Anchor = Vector2.Zero, Seed = seed };

    [Test]
    public void FindsOfOneKindAreLeftInDifferentWays()
    {
        List<FindCircumstance> ways = [.. Enumerable.Range(0, 200).Select(s => FindCircumstances.Of(Plan(s)))];
        foreach (FindCircumstance way in Enum.GetValues<FindCircumstance>())
        {
            ways.ShouldContain(way);
        }

        ways.Count(w => w == FindCircumstance.Plain).ShouldBeInRange(50, 110);
        FindCircumstances.Of(Plan(7)).ShouldBe(FindCircumstances.Of(Plan(7)));
    }

    [Test]
    public void ACircumstanceAddsOneSmallThingThatExistsAndShowsItsClue()
    {
        for (int seed = 0; seed < 60; seed++)
        {
            FindCircumstance way = FindCircumstances.Of(Plan(seed));
            (string Id, int Count)? extra = FindCircumstances.Extra(Plan(seed));
            if (way == FindCircumstance.Plain)
            {
                extra.ShouldBeNull();
                continue;
            }

            ItemCatalog.Exists(extra!.Value.Id).ShouldBeTrue();
            extra.Value.Count.ShouldBeInRange(1, 4);
            foreach (bool taken in new[] { false, true })
            {
                PixelCanvas clue = EncounterPaint.Clue(way, seed, taken);
                clue.Spilled.ShouldBe(0, $"{way} {seed} {taken}");
                clue.Image.GetUsedRect().HasArea().ShouldBeTrue();
            }
        }
    }
}
