namespace Markwardt.ZombieSurvival;

public class SignDamageTests(Node testScene) : TestClass(testScene)
{
    private static readonly string[] names = ["Prescott Savings Bank", "Park Trust", "Moretti Inn", "Tanaka Diner", "DINER", "Lindqvist Playhouse", "Public Library", "PUB", "First Union Bank", "Marty's Auto", "Gulick Bait & Tackle"];

    [Test]
    public void AFreshSignLosesNoLetters()
    {
        foreach (string name in names)
        {
            for (int seed = 0; seed < 20; seed++)
            {
                SignDamage.Dropped(name, 0, seed).ShouldBeEmpty();
                SignDamage.Dropped(name, 1, seed).ShouldBeEmpty();
                SignDamage.Skip(name, 0, seed).ShouldBeNull();
            }
        }
    }

    [Test]
    public void ARuinedSignKeepsWordEndsAndNeverLosesTwoLettersInARow()
    {
        foreach (string name in names)
        {
            for (int level = 2; level <= 3; level++)
            {
                for (int seed = 0; seed < 50; seed++)
                {
                    IReadOnlySet<int> dropped = SignDamage.Dropped(name, level, seed);
                    dropped.Count.ShouldBeLessThanOrEqualTo(name.Length / (level == 3 ? 5 : 8));
                    foreach (int i in dropped)
                    {
                        i.ShouldBeGreaterThanOrEqualTo(2);
                        i.ShouldBeLessThanOrEqualTo(name.Length - 3);
                        char.IsLetterOrDigit(name[i]).ShouldBeTrue();
                        name[i - 1].ShouldNotBe(' ');
                        name[i + 1].ShouldNotBe(' ');
                        name[i - 2].ShouldNotBe(' ');
                        name[i + 2].ShouldNotBe(' ');
                        dropped.ShouldNotContain(i + 1);
                    }
                }
            }
        }
    }

    [Test]
    public void TheSameSeedLosesTheSameLettersAndLongNamesLoseSome()
    {
        SignDamage.Dropped("Prescott Savings Bank", 2, 7).ShouldBe(SignDamage.Dropped("Prescott Savings Bank", 2, 7));
        Enumerable.Range(0, 20).Any(seed => SignDamage.Dropped("Prescott Savings Bank", 3, seed).Count >= 2).ShouldBeTrue();
        SignDamage.Dropped("PUB", 3, 1).ShouldBeEmpty();
    }

    [Test]
    public void RuinedSignsLoseVowelsMoreOftenThanConsonants()
    {
        int vowels = 0;
        int total = 0;
        foreach (string name in names.Where(n => n.Length > 12))
        {
            for (int seed = 0; seed < 60; seed++)
            {
                foreach (int i in SignDamage.Dropped(name, 3, seed))
                {
                    total++;
                    vowels += "aeiouAEIOU".Contains(name[i], StringComparison.Ordinal) ? 1 : 0;
                }
            }
        }

        total.ShouldBeGreaterThan(0);
        vowels.ShouldBeGreaterThan(total * 55 / 100, $"{vowels} of {total}");
    }
}
