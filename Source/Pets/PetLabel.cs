namespace Markwardt.ZombieSurvival;

/// <summary>The small name under a pet, shown only while the action marker is on that pet. It is world space and never part of the HUD.</summary>
public sealed partial class PetLabel : Node2D
{
    private static readonly int fontSize = 8;

    private static readonly Color plate = new(0.05f, 0.045f, 0.06f, 0.78f);

    private readonly string text;

    private readonly Vector2 textSize;

    public PetLabel(string text)
    {
        this.text = text;
        textSize = UiKit.BodyFont.GetStringSize(text, HorizontalAlignment.Left, -1, fontSize);
        ZAsRelative = false;
        ZIndex = 2800;
        LightMask = 2;
        Visible = false;
        Name = "PetLabel";
    }

    /// <summary>Shows or hides the name.</summary>
    public void Show(bool shown)
    {
        if (Visible != shown)
        {
            Visible = shown;
        }
    }

    public override void _Draw()
    {
        Vector2 size = textSize + new Vector2(6, 4);
        Rect2 rect = new(new Vector2(-size.X / 2f, 0f), size);
        DrawRect(rect, plate);
        DrawString(UiKit.BodyFont, new Vector2(rect.Position.X + 3, rect.Position.Y + 2 + UiKit.BodyFont.GetAscent(fontSize)), text, HorizontalAlignment.Left, -1, fontSize, UiKit.Text);
    }
}
