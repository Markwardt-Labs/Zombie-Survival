namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private Label? statusLabel;

    /// <summary>Shows the illness of the player in the top left corner, or hides it with an empty text.</summary>
    public void SetStatus(string text, Color color)
    {
        if (statusLabel == null)
        {
            if (text.Length == 0)
            {
                return;
            }

            statusLabel = UiKit.Label(string.Empty, 12, color);
            statusLabel.Position = new Vector2(8, 8);
            statusLabel.AddThemeColorOverride("font_outline_color", new Color(0, 0, 0, 0.9f));
            statusLabel.AddThemeConstantOverride("outline_size", 4);
            topLeft.AddChild(statusLabel);
        }

        if (statusLabel.Text != text)
        {
            statusLabel.Text = text;
            statusLabel.AddThemeColorOverride("font_color", color);
        }
    }
}
