namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    /// <summary>Opens the catch board: the heaviest fish of each kind and who landed it.</summary>
    public void OpenCatchBoard()
    {
        if (openPanel == null && pauseMenu == null && dialogue == null)
        {
            Open(new ModalPanel("Catch board", BuildCatches, ClosePanel));
        }
    }

    private Control BuildCatches(ModalPanel panel)
    {
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(440), 0) };
        box.AddThemeConstantOverride("separation", 4);
        foreach (CatchLook look in AnglingRules.Species)
        {
            bool caught = world.Forage.Records.TryGetValue(look, out CatchRecord? record);
            HBoxContainer row = new();
            row.AddThemeConstantOverride("separation", 8);
            row.AddChild(new TextureRect { Texture = ForageArt.Catch(look, false), Modulate = caught ? Colors.White : new Color(0f, 0f, 0f, 0.5f), CustomMinimumSize = new Vector2(ForageArt.CatchWidth * 2, ForageArt.CatchHeight * 2), StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, TextureFilter = CanvasItem.TextureFilterEnum.Nearest });
            Label name = UiKit.Label(AnglingRules.NameOf(look), 12, caught ? Colors.White : UiKit.Muted);
            name.CustomMinimumSize = new Vector2(80, 0);
            row.AddChild(name);
            string text = caught ? $"{AnglingRules.Weight(record!.Grams)} by {record.Angler}, {record.Count} landed" : AnglingRules.HintOf(look);
            row.AddChild(UiKit.Label(text, 11, caught ? UiKit.Accent : UiKit.Muted));
            box.AddChild(row);
        }

        return box;
    }
}
