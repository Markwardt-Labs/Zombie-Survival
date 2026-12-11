using System.Text.RegularExpressions;

namespace Markwardt.ZombieSurvival;

public class ClaimTests(Node testScene) : TestClass(testScene)
{
    private static readonly Dictionary<string, float> words = new(StringComparer.OrdinalIgnoreCase)
    {
        ["a minute and a half"] = 90f,
        ["two and a half minutes"] = 150f,
        ["a minute"] = 60f,
        ["one"] = 60f,
        ["two minutes"] = 120f,
        ["three minutes"] = 180f,
        ["half a minute"] = 30f,
        ["half of one"] = 30f,
        ["a hundred seconds"] = 100f,
        ["ten seconds"] = 10f,
        ["twelve seconds"] = 12f,
        ["forty seconds"] = 40f,
        ["40 seconds"] = 40f,
        ["45 seconds"] = 45f,
        ["75 seconds"] = 75f,
    };

    private static string Span
        => "(" + string.Join("|", words.Keys.OrderByDescending(k => k.Length)) + @"|\d+ seconds|\d+)";

    private static float Seconds(string text)
        => words.TryGetValue(text, out float named) ? named : float.Parse(text.Split(' ')[0], System.Globalization.CultureInfo.InvariantCulture);

    private static List<string> Failures(Func<ItemDef, string?> check)
        => ItemCatalog.All.Select(check).OfType<string>().ToList();

    [Test]
    public void EveryTimedEffectAnItemPromisesIsStartedForThatLong()
    {
        (string Pattern, VitalKind Kind)[] claims =
        [
            ("mends? you slowly for " + Span, VitalKind.Mending),
            ("mends you for " + Span, VitalKind.Mending),
            ("keeps? (?:the )?cold off for " + Span, VitalKind.Warm),
            ("cold keeps off for " + Span, VitalKind.Warm),
            ("steadies the nerves for " + Span, VitalKind.Steady),
            ("steadies your nerves for " + Span, VitalKind.Steady),
            ("breath comes back faster for " + Span, VitalKind.Rested),
            ("breath back faster for " + Span, VitalKind.Rested),
            ("drowsy for " + Span, VitalKind.Drowsy),
            ("drowsiness for " + Span, VitalKind.Drowsy),
            ("jittery for " + Span, VitalKind.Jittery),
            ("hits you take for " + Span, VitalKind.Numb),
            ("sting of a wound for " + Span, VitalKind.Numb),
            ("will not bleed again for " + Span, VitalKind.Clotted),
            ("from bleeding again for " + Span, VitalKind.Clotted),
            ("not start bleeding again for " + Span, VitalKind.Clotted),
        ];
        List<string> wrong = [];
        foreach (ItemDef item in ItemCatalog.All)
        {
            foreach ((string pattern, VitalKind kind) in claims)
            {
                foreach (Match match in Regex.Matches(item.Description, pattern, RegexOptions.IgnoreCase))
                {
                    // Caffeine pills quicken breath through their jitters, which end in the crash.
                    bool kept = VitalRules.Of(item.Id).Any(e => (e.Kind == kind || (kind == VitalKind.Rested && e.Kind == VitalKind.Jittery)) && Math.Abs(e.Seconds - Seconds(match.Groups[1].Value)) < 0.5f);
                    kept |= kind == VitalKind.Drowsy && VitalRules.Of(item.Id).Any(e => e.Kind == VitalKind.Jittery) && Seconds(match.Groups[1].Value) == ItemCatalogSeventh.CrashSeconds;
                    if (!kept)
                    {
                        wrong.Add($"{item.Id}: {match.Value}");
                    }
                }
            }
        }

        wrong.ShouldBeEmpty();
    }

    [Test]
    public void EveryCureAndBindingAnItemPromisesHappens()
    {
        Failures(i => Regex.IsMatch(i.Description, "cures? sickness|settles the stomach", RegexOptions.IgnoreCase) && !IllnessRules.Cures(i.Id) ? i.Id : null).ShouldBeEmpty();
        Failures(i => Regex.IsMatch(i.Description, "stops? (the )?bleed|stops a bleed|closes a bleed|bleeding stops|bleed stops|stops bleeding", RegexOptions.IgnoreCase) && !VitalRules.StopsBleeding(i.Id) ? i.Id : null).ShouldBeEmpty();
    }

    [Test]
    public void EveryHealAndBreathAnItemPromisesIsThere()
    {
        Failures(i => Regex.IsMatch(i.Description, @"Restores (\d+ health|[^.]*\bhealth)") && i.Heal <= 0f ? i.Id : null).ShouldBeEmpty();
        Failures(i => Regex.IsMatch(i.Description, @"(Restores|and) [^.]*\bstamina\b", RegexOptions.IgnoreCase) && i.Kind is ItemKind.Food or ItemKind.Medicine && i.Stamina <= 0f ? i.Id : null).ShouldBeEmpty();
    }

    [Test]
    public void EveryEdgeAWeaponPromisesIsInTheRules()
    {
        Failures(i => i.IsWeapon && Regex.IsMatch(i.Description, @"\bbleed|leaves? (a|a thin|a deep) cut|cuts? runs?", RegexOptions.IgnoreCase) && !RangedRules.IsRanged(i.Id) && WeaponEffectRules.Of(i.Id) is not { Cuts: true } ? i.Id : null).ShouldBeEmpty();
        Failures(i => i.IsWeapon && Regex.IsMatch(i.Description, @"stagger|reel|rocks? (the target|the dead)|off balance|drops them|stand still", RegexOptions.IgnoreCase) && WeaponEffectRules.Of(i.Id) is not { Staggers: true } ? i.Id : null).ShouldBeEmpty();
    }

    [Test]
    public void AnythingThatDoesSomethingBeyondHealingCanBeTakenAtFullHealth()
    {
        foreach (ItemDef item in ItemCatalog.All.Where(i => i.IsUsable && VitalRules.Of(i.Id).Any(e => e.Kind is not (VitalKind.Mending or VitalKind.Drowsy))))
        {
            QuickHealRules.Wasted(item, true, false, false).ShouldBeFalse(item.Id);
        }

        QuickHealRules.Wasted(ItemCatalog.Get("coughsyrup"), true, false, false).ShouldBeFalse();
        QuickHealRules.Wasted(ItemCatalog.Get("bandage"), true, false, false).ShouldBeTrue();
        QuickHealRules.Wasted(ItemCatalog.Get("bandage"), true, true, false).ShouldBeFalse();
    }

    [Test]
    public void ThingsSaidToBeWantedByATraderAreSwappedByOne()
    {
        HashSet<string> taken = [.. DialogueModules.Swaps.Select(w => w.Take), .. DialogueModules.Keepsakes.Select(w => w.Take)];
        Failures(i => Regex.IsMatch(i.Description, "trader will|traders like|best traded|to a trader|a trader will|like silver", RegexOptions.IgnoreCase) && !taken.Contains(i.Id) ? i.Id : null).ShouldBeEmpty();
        foreach ((string take, int takeCount, string give, int giveCount) in DialogueModules.Keepsakes)
        {
            (ItemValues.Of(take) * takeCount).ShouldBeGreaterThanOrEqualTo((int)MathF.Ceiling(ItemValues.Of(give) * giveCount * (1f + TradePlan.Margin)), take);
            takeCount.ShouldBeLessThanOrEqualTo(ItemCatalog.Get(take).MaxStack, take);
        }
    }

    [Test]
    public void AnAchievementThatNamesANumberAsksForThatMany()
    {
        foreach (Achievement achievement in AchievementCatalog.All.Where(a => a.Stat is not (PlayStat.Distance or PlayStat.PlayTime or PlayStat.Escalation)))
        {
            Match number = Regex.Match(achievement.Description, @"\b\d+\b");
            if (number.Success && achievement.Id != "polymath")
            {
                achievement.Target.ShouldBe(int.Parse(number.Value, System.Globalization.CultureInfo.InvariantCulture), achievement.Id);
            }
        }

        AchievementCatalog.All.Single(a => a.Id == "polymath").Target.ShouldBe(Enum.GetValues<SkillKind>().Length * SkillRules.MaxLevel);
    }

    [Test]
    public void AFireCoatHalvesFireAndNothingElse()
    {
        ItemCatalog.Get("firecoat").Description.ShouldContain("halves the harm of fire");
        GearRules.GasProtection([null, "firecoat"], fire: true).ShouldBe(0.5f);
        GearRules.GasProtection([null, "firecoat"], gas: true).ShouldBe(0f);
        GearRules.GasProtection([null, "firecoat"]).ShouldBe(0f);
    }
}
