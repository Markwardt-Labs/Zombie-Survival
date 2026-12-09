namespace Markwardt.ZombieSurvival;

public class InterfaceSixteenTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void ThePauseScreenKeepsItsHintsOnlyWhileTheyFitAtAReadableScale()
    {
        Vector2 with = new(500f, 260f);
        Vector2 without = new(200f, 260f);
        PauseLayout.Choose(new Vector2(640f, 360f), with, without).ShouldBe((true, 1f));
        (bool hints, float scale) = PauseLayout.Choose(new Vector2(427f, 240f), with, without);
        hints.ShouldBeFalse();
        scale.ShouldBeGreaterThan(0.8f);
        scale.ShouldBeLessThanOrEqualTo(1f);
        PauseLayout.Choose(new Vector2(640f, 360f), without, without).Hints.ShouldBeFalse();
    }

    [Test]
    public void ThePauseScreenNamesWhatTheSaveButtonDidAndWhatLeavingDoes()
    {
        PauseLayout.SaveLabel(false).ShouldBe("Save game");
        PauseLayout.SaveLabel(true).ShouldNotBe(PauseLayout.SaveLabel(false));
        PauseLayout.LeaveText(true).ShouldContain("saved");
        PauseLayout.LeaveText(false).ShouldNotContain("saved");
    }

    [Test]
    public void TheTitleLetteringCanPaintThePauseWord()
    {
        foreach (char letter in "PAUSEDYOU")
        {
            TitleArt.Letters.ShouldContain(letter);
        }

        PixelCanvas canvas = TitleArt.PaintWord("PAUSED", 4, new Color(0.95f, 0.78f, 0.3f), 3);
        canvas.Width.ShouldBeGreaterThanOrEqualTo(TitleArt.WordWidth("PAUSED", 4));
        canvas.Height.ShouldBe(TitleArt.WordHeight(4));
    }

    [Test]
    public void EveryConditionHasItsOwnPaintedIconAndNoneSharesAnother()
    {
        HashSet<string> seen = [];
        foreach (string name in MenuIcons.ConditionNames.Concat(["heart", "bolt", "shield", "drop", "skull", "paw", "radio"]))
        {
            Image image = MenuIcons.Named(name).GetImage();
            byte[] data = image.GetData();
            data.Any(b => b != 0).ShouldBeTrue($"{name} is empty");
            seen.Add(Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(data))).ShouldBeTrue($"{name} looks like another icon");
        }
    }

    [Test]
    public void TheCharacterPageNamesEveryConditionThatIsOnWithItsIcon()
    {
        VitalState vitals = new();
        CharacterModel.Conditions(vitals).ShouldBeEmpty();
        foreach (VitalKind kind in Enum.GetValues<VitalKind>())
        {
            vitals.Start(new VitalEffect(kind, 30f, 1f));
        }

        IReadOnlyList<StatusLine> lines = CharacterModel.Conditions(vitals);
        lines.Count.ShouldBe(Enum.GetValues<VitalKind>().Length);
        lines.Select(l => l.Icon).Distinct().Count().ShouldBe(lines.Count);
        foreach (StatusLine line in lines)
        {
            MenuIcons.ConditionNames.ShouldContain(line.Icon);
            line.Text.ShouldNotContain((char)8212);
        }

        foreach (StatusLine line in CharacterModel.Statuses(true, 30f, 0.1f).Concat(CharacterModel.Statuses(false, 0f, 0.4f)).Concat(CharacterModel.Statuses(false, 0f, 1f)))
        {
            MenuIcons.ConditionNames.ShouldContain(line.Icon);
        }
    }
}
