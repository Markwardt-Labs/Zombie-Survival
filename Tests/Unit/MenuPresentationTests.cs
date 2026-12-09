namespace Markwardt.ZombieSurvival;

public class MenuPresentationTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void TheMenuPicksEveryPictureAtSomeHourAndTheBaseOnlyAfterDusk()
    {
        HashSet<SceneKind> seen = [];
        for (int hour = 0; hour < 24; hour++)
        {
            for (int seed = 0; seed < 100; seed++)
            {
                SceneKind kind = MenuScenes.Pick(hour, seed);
                MenuScenes.Menu.ShouldContain(kind);
                seen.Add(kind);
                if (hour is >= 5 and < 17)
                {
                    kind.ShouldNotBe(SceneKind.BaseNight);
                }
            }
        }

        seen.Count.ShouldBe(MenuScenes.Menu.Length);
        MenuScenes.Pick(21f, 5).ShouldBe(MenuScenes.Pick(21f, 5));
        MenuScenes.IsStreet(SceneKind.Rain).ShouldBeTrue();
        MenuScenes.IsStreet(SceneKind.Harbour).ShouldBeFalse();
    }

    [Test]
    public void TheEndingPictureFollowsHowTheGameWent()
    {
        MenuScenes.Ending(new EpilogueInput { Players = ["Ann"] }).ShouldBe(SceneKind.EmptyStreet);
        MenuScenes.Ending(new EpilogueInput { Players = ["Ann"], Survivors = ["A", "B"], Deaths = 6 }).ShouldBe(SceneKind.Candles);
        MenuScenes.Ending(new EpilogueInput { Players = ["Ann"], Survivors = ["A", "B", "C"], Specialists = ["D"] }).ShouldBe(SceneKind.DawnBase);
        MenuScenes.Ending(new EpilogueInput { Players = ["Ann", "Bo"], Survivors = ["A"] }).ShouldBe(SceneKind.BeaconLit);
        foreach (SceneKind kind in MenuScenes.Endings)
        {
            MenuScenes.Menu.ShouldNotContain(kind);
        }
    }

    [Test]
    public void LoadingAndDeathLinesAreFlavourOnly()
    {
        LoadingLines.All.Count.ShouldBeGreaterThanOrEqualTo(24);
        LoadingLines.All.Distinct().Count().ShouldBe(LoadingLines.All.Count);
        foreach (string line in LoadingLines.All.Concat(DeathLines.All))
        {
            line.Length.ShouldBeInRange(10, 90);
            line.ShouldNotContain((char)8212);
            foreach (string word in LoadingLines.Forbidden)
            {
                System.Text.RegularExpressions.Regex.IsMatch(line, $@"\b{word}", System.Text.RegularExpressions.RegexOptions.IgnoreCase).ShouldBeFalse($"{line} uses {word}");
            }
        }

        LoadingLines.Pick(3).ShouldBe(LoadingLines.Pick(3));
        Enumerable.Range(0, 60).Select(LoadingLines.Pick).Distinct().Count().ShouldBeGreaterThan(8);
        Enumerable.Range(0, 30).Select(DeathLines.Pick).Distinct().Count().ShouldBeGreaterThan(2);
    }

    [Test]
    public void TheTitleLetteringCoversItsWords()
    {
        foreach (char letter in "ZOMBIESURVIVAL")
        {
            TitleArt.Letters.ShouldContain(letter);
        }

        TitleArt.WordWidth("ZOMBIE", 5).ShouldBeLessThanOrEqualTo(TitleArt.Width);
        TitleArt.WordWidth("SURVIVAL", 3).ShouldBeLessThanOrEqualTo(TitleArt.Width);
    }

    [Test]
    public void EveryAchievementHasItsOwnIconAndFeatsKeepNoSecrets()
    {
        HashSet<(int, int, int)> seen = [];
        foreach (Achievement achievement in AchievementCatalog.All)
        {
            AchievementIcon icon = AchievementIcons.Spec(achievement.Id);
            icon.Motif.ShouldBeInRange(0, AchievementIcons.MotifCount - 1);
            icon.Frame.ShouldBeInRange(0, AchievementIcons.FrameCount - 1);
            icon.Tint.ShouldBeInRange(0, AchievementIcons.TintCount - 1);
            seen.Add((icon.Motif, icon.Frame, icon.Tint)).ShouldBeTrue($"{achievement.Id} repeats an icon");
        }

        AchievementIcons.Spec("no_such_feat").Motif.ShouldBe(0);
    }

    [Test]
    public void ALockedIconIsAFramelessDarkSilhouetteAndAnEarnedOneIsNot()
    {
        PixelCanvas locked = AchievementIcons.Paint(new AchievementIcon(-1, 0, 0, 0));
        PixelCanvas earned = AchievementIcons.Paint(AchievementIcons.Spec(AchievementCatalog.All[0].Id));
        float lockedBright = 0f;
        float earnedBright = 0f;
        for (int y = 0; y < AchievementIcons.Size; y++)
        {
            for (int x = 0; x < AchievementIcons.Size; x++)
            {
                lockedBright = Math.Max(lockedBright, locked.Get(x, y).Luminance);
                earnedBright = Math.Max(earnedBright, earned.Get(x, y).Luminance);
            }
        }

        lockedBright.ShouldBeLessThan(0.3f);
        earnedBright.ShouldBeGreaterThan(0.6f);
    }

    [Test]
    public void TheCharacterEditorOffersOnlyChoicesTheFigureCanDraw()
    {
        SurvivorLook.ExtraChoices.Select(c => c.Accessory).Distinct().Count().ShouldBe(SurvivorLook.ExtraChoices.Length);
        SurvivorLook.ExtraChoices.ShouldAllBe(c => c.Accessory >= 0 && c.Accessory <= SurvivorLook.MaxAccessory);
        SurvivorLook.PackChoices.ShouldAllBe(c => c.Pack >= 0 && c.Pack <= SurvivorLook.MaxPack);
        SurvivorLook.BuildChoices.ShouldAllBe(c => c.Build >= 0 && c.Build <= 3);
        SurvivorLook look = new SurvivorLook { Accessory = 23, Pack = 4, Build = 2, Helmet = 3, Vest = 5 };
        SurvivorLook.Decode(look.Encode()).ShouldBe(look.Normalized());
        AppearanceDraft draft = new(look);
        draft.Current.Accessory.ShouldBe(23);
        draft.Current.Pack.ShouldBe(4);
        draft.Current.Build.ShouldBe(2);
        draft.Current.Helmet.ShouldBe(0);
        draft.Current.Vest.ShouldBe(0);
        new AppearanceDraft(new SurvivorLook { Accessory = 11, Pack = 3, Build = 4 }).Current.ShouldBe(new SurvivorLook().Normalized());
    }
}
