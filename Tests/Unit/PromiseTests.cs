namespace Markwardt.ZombieSurvival;

public class PromiseTests(Node testScene) : TestClass(testScene)
{
    private static IEnumerable<ItemDef> Described => ItemCatalog.All.Where(i => !string.IsNullOrEmpty(i.Description));

    private static IEnumerable<string> HelpTexts => HintPlan.All.Select(h => h.Text).Concat(NoteCatalog.All.Select(n => n.Text));

    [Test]
    public void ItemsRestoreCureAndBindAsTheirTextSays()
    {
        foreach (ItemDef item in Described)
        {
            System.Text.RegularExpressions.Match heal = System.Text.RegularExpressions.Regex.Match(item.Description, @"Restores (\d+) health");
            if (heal.Success)
            {
                item.Heal.ShouldBe(float.Parse(heal.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture), item.Id);
            }

            if (item.Description.Contains("cures sickness", StringComparison.OrdinalIgnoreCase))
            {
                IllnessRules.Cures(item.Id).ShouldBeTrue(item.Id);
            }

            if (item.Description.Contains("stops bleeding", StringComparison.OrdinalIgnoreCase))
            {
                VitalRules.StopsBleeding(item.Id).ShouldBeTrue(item.Id);
            }

            System.Text.RegularExpressions.Match armor = System.Text.RegularExpressions.Regex.Match(item.Description, @"stops? (\d+) percent of the damage");
            if (armor.Success)
            {
                float share = ArmorRules.Of(item.Id)?.Reduction ?? item.DamageReduction;
                ((int)MathF.Round(share * 100f)).ShouldBe(int.Parse(armor.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture), item.Id);
            }
        }
    }

    [Test]
    public void ThrownWeaponsThatComeBackDoNotSayTheyAreSpent()
    {
        foreach (ThrowSpec spec in ThrowRules.All.Where(s => ThrowRules.RecoveryChance(s.Id) > 0f))
        {
            ItemCatalog.Get(spec.Id).Description.ShouldNotContain("Spent when thrown", Case.Insensitive, spec.Id);
        }
    }

    [Test]
    public void TheLongestReachIsOnlyClaimedByTheWeaponThatHasIt()
    {
        float longest = ItemCatalog.All.Where(i => i.IsWeapon && !RangedRules.IsRanged(i.Id)).Max(i => i.Reach);
        foreach (ItemDef item in Described.Where(i => i.Description.Contains("longest reach of any melee", StringComparison.OrdinalIgnoreCase)))
        {
            item.Reach.ShouldBe(longest, item.Id);
        }
    }

    [Test]
    public void NumbersQuotedByGadgetsModsAndProjectsMatchTheRules()
    {
        GadgetRules.FireSeconds.ShouldBe(7f);
        ItemCatalog.Get("molotov").Description.ShouldContain("seven seconds");
        ModRules.Find(ModRules.Suppressor)!.Description.ShouldContain(InventoryModel.Meters(RangedRules.LureRadius(RangedRules.SuppressedNoise)));
        ProjectGoods.LanternLife.ShouldBe(1.25f);
        BaseProjects.Find(BaseProjects.LanternRack)!.Description.ShouldContain("a quarter longer");
        RaidPlan.WarningFor(false, true).ShouldBe(RaidPlan.Warning + RaidPlan.LookoutSeconds);
        BaseProjects.Find(BaseProjects.Lookout)!.Description.ShouldContain("five seconds sooner");
    }

    [Test]
    public void AClothOverTheFaceKeepsSomeGasOutButNotFire()
    {
        GearRules.GasProtection(["bandana", null], true).ShouldBe(GearRules.ClothGas);
        GearRules.GasProtection(["balaclava", null], true).ShouldBe(GearRules.ClothGas);
        GearRules.GasProtection(["bandana", null]).ShouldBe(0f);
        GearRules.GasProtection(["gasmask", null], true).ShouldBe(0.5f);
    }

    [Test]
    public void SoftGroundHushesStepsAndHardGroundCarriesThem()
    {
        float concrete = AccentPlan.StepLoudness("step_concrete");
        AccentPlan.StepLoudness("step_grass").ShouldBeLessThan(concrete);
        AccentPlan.StepLoudness("step_metal").ShouldBeGreaterThan(concrete);
        AccentPlan.StepLoudness("step_water").ShouldBeGreaterThan(concrete);
    }

    [Test]
    public void HelpTextNamesKeysByActionSoItFollowsRebinding()
    {
        foreach (string text in HelpTexts)
        {
            System.Text.RegularExpressions.Regex.IsMatch(text, @"\b([Pp]ress|[Hh]old) [A-Z]\b").ShouldBeFalse(text);
            System.Text.RegularExpressions.Regex.IsMatch(text, @"(^|\. )[B-HJ-Z] [a-z]").ShouldBeFalse(text);
            KeyBindings.Fill(text).ShouldNotContain("{", Case.Insensitive, text);
        }
    }

    [Test]
    public void EveryAchievementCanBeReachedAndTheOnesAskingForAllAskForAll()
    {
        Dictionary<PlayStat, int> most = new()
        {
            [PlayStat.KindsKilled] = Enum.GetValues<ZombieKind>().Length,
            [PlayStat.Legendary] = LegendaryRules.All.Count(),
            [PlayStat.Remedies] = ItemCatalogSixth.RemedyIds.Count(),
            [PlayStat.SeventhArms] = ItemCatalogSeventh.HeldIds.Count(),
            [PlayStat.SeventhWear] = ItemCatalogSeventh.ArmorIds.Count(),
            [PlayStat.SeventhRemedies] = ItemCatalogSeventh.RemedyIds.Count(),
            [PlayStat.NinthArms] = ItemCatalogNinth.HeldIds.Count(),
            [PlayStat.NinthWear] = ItemCatalogNinth.ArmorIds.Count(),
            [PlayStat.NinthGear] = ItemCatalogNinth.GearIds.Count(),
            [PlayStat.NinthDishes] = ItemCatalogNinth.DishIds.Count(),
            [PlayStat.NinthRemedies] = ItemCatalogNinth.RemedyIds.Count(),
            [PlayStat.TenthFoods] = ItemCatalogTenth.FoodIds.Count(),
            [PlayStat.TenthTools] = ItemCatalogTenth.ToolIds.Count(),
            [PlayStat.TenthItems] = ItemCatalogTenth.Ids.Count(),
            [PlayStat.OptionalProjects] = BaseProjects.All.Count(p => p.Optional),
            [PlayStat.PostProjects] = BaseProjects.All.Count(p => p.PostVictory),
            [PlayStat.Projects] = BaseProjects.All.Count(),
            [PlayStat.SeventhProjects] = BaseProjects.SeventhIds.Count(),
            [PlayStat.NinthProjects] = BaseProjects.NinthIds.Count(),
            [PlayStat.Powers] = ZombiePowers.All.Count(),
            [PlayStat.Specialists] = Enum.GetValues<Specialist>().Length,
            [PlayStat.SkillTotal] = Enum.GetValues<SkillKind>().Length * 10,
            [PlayStat.PartySize] = PartyRules.MaxMembers,
            [PlayStat.RaidTypes] = Enum.GetValues<RaidType>().Length - 1,
        };
        foreach (Achievement achievement in AchievementCatalog.All)
        {
            if (!most.TryGetValue(achievement.Stat, out int limit))
            {
                continue;
            }

            achievement.Target.ShouldBeLessThanOrEqualTo(limit, achievement.Id);
            if (achievement.Description.Contains(" all ", StringComparison.Ordinal) && achievement.Description.StartsWith("Hold all", StringComparison.Ordinal))
            {
                achievement.Target.ShouldBe(limit, achievement.Id);
            }
        }
    }

    [Test]
    public void JobWordsDescribeWhatTheJobAsks()
    {
        Contract hunt = new() { Kind = ContractKind.Hunt, Item = "ripper", District = District.Downtown };
        ContractText.Tracker(hunt, _ => "x", _ => 0).ShouldContain("ripper");
        ContractText.Detail(new Contract { Kind = ContractKind.Vigil }).ShouldNotContain("dusk", Case.Insensitive);
        foreach (ContractKind kind in new[] { ContractKind.Canvass, ContractKind.KitchenCanvass })
        {
            Contract job = new() { Kind = kind, District = District.Downtown, Spots = [new ContractSpot(), new ContractSpot(), new ContractSpot()] };
            ContractText.Detail(job).ShouldNotContain("flagged door", Case.Insensitive);
            ContractText.Title(job, _ => "x").ShouldContain("3 spots");
        }
    }

    [Test]
    public void ClientsCanOnlyReportDeedsThatFeatsCount()
    {
        FeatShareRules.Accepts(LegendaryRules.All.First()).ShouldBeTrue();
        FeatShareRules.Accepts(FeatShareRules.RumorPrefix + "loot").ShouldBeTrue();
        FeatShareRules.Accepts(FeatShareRules.FoundPrefix + SpecialCatalog.All.First().Key).ShouldBeTrue();
        FeatShareRules.Accepts("bandage").ShouldBeFalse();
        FeatShareRules.Accepts("found:nowhere").ShouldBeFalse();
        FeatShareRules.Counts(FeatShareRules.Cooked).ShouldBeTrue();
        FeatShareRules.Counts("barters").ShouldBeFalse();
    }
}
