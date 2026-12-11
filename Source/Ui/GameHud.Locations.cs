namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private readonly CompassView compass = new();

    private readonly Label compassLabel = UiKit.Label(string.Empty, 10, UiKit.Accent, false, HorizontalAlignment.Right);

    private void BuildCompass()
    {
        topRight.AddChild(compass);
        compassLabel.Size = new Vector2(154, 14);
        Outline(compassLabel);
        topRight.AddChild(compassLabel);
        StackRightColumn();
    }

    /// <summary>Gets the angle of the compass needle, or null while it is hidden, for automated runs.</summary>
    public float? CompassAngle => compass.Angle;

    /// <summary>Gets the name shown under the compass, for automated runs.</summary>
    public string CompassText => compassLabel.Text;

    /// <summary>Points the compass at a direction with the name of the tracked source, or hides it with null.</summary>
    public void SetCompass(float? angle, string? name, LocationKind? kind = null, bool errand = false)
    {
        compass.Point(angle, kind, errand);
        compassLabel.Text = angle == null ? string.Empty : name ?? string.Empty;
    }
}
