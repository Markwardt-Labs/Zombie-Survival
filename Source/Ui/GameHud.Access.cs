namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private static readonly Rect2[] promptHome = [new(120f, 296f, 400f, 18f), new(40f, 312f, 560f, 14f)];

    private static readonly StyleBoxFlat promptBox = BuildPromptBox();

    private string? shownPrompt;

    private string? shownSecondary;

    private int shownPromptStyle = -1;

    /// <summary>Gets the text of the interaction prompt as shown, after key names are put in.</summary>
    public string PromptShown => promptLabel.Text;

    /// <summary>Gets the text of the second interaction prompt line as shown.</summary>
    public string PromptSecondaryShown => promptSecondary.Text;

    private static StyleBoxFlat BuildPromptBox()
    {
        StyleBoxFlat box = UiKit.Box(new Color(0.02f, 0.015f, 0.03f, 0.88f), new Color(0.5f, 0.34f, 0.2f, 0.9f), 1, 2, 2);
        box.ContentMarginLeft = 8f;
        box.ContentMarginRight = 8f;
        return box;
    }

    private void ShowPrompts(string? text, string? secondary)
    {
        GameSettings settings = GameSettings.Current;
        int style = KeyBindings.Revision;
        if (text == shownPrompt && secondary == shownSecondary && style == shownPromptStyle)
        {
            return;
        }

        shownPrompt = text;
        shownSecondary = secondary;
        shownPromptStyle = style;
        float gap = settings.HighContrastPrompts ? 6f : settings.LargeText ? 3f : 0f;
        PlacePrompt(promptLabel, KeyBindings.Rewrite(text), promptHome[0], 0f);
        PlacePrompt(promptSecondary, KeyBindings.Rewrite(secondary), promptHome[1], gap);
    }

    private static void PlacePrompt(Label label, string text, Rect2 home, float drop)
    {
        label.Text = text;
        if (GameSettings.Current.HighContrastPrompts && text.Length > 0)
        {
            label.AddThemeStyleboxOverride("normal", promptBox);
            Font font = label.GetThemeFont("font");
            float width = font.GetStringSize(text, HorizontalAlignment.Left, -1f, label.GetThemeFontSize("font_size")).X + 18f;
            label.Position = new Vector2(home.Position.X + ((home.Size.X - width) / 2f), home.Position.Y + drop);
            label.Size = new Vector2(width, 0f);
        }
        else
        {
            label.RemoveThemeStyleboxOverride("normal");
            label.Position = new Vector2(home.Position.X, home.Position.Y + drop);
            label.Size = home.Size;
        }
    }
}
