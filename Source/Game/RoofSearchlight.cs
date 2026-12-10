namespace Markwardt.ZombieSurvival;

/// <summary>
/// The searchlight of the helicopter in the sky (<see cref="SkyHappeningView"/>) as it falls on a roof: the sky is behind the roof, so the roof view draws the whole beam over its deck and lights the spot where it lands,
/// which sweeps across the roof and whoever stands on it. Purely local decoration.
/// </summary>
public sealed partial class RoofSearchlight : Node2D
{
    private static readonly float poolWidth = 34f;

    private static readonly float poolHeight = 13f;

    private static readonly Color beam = new(0.86f, 0.93f, 1f);

    private readonly PointLight2D light = new() { Texture = LightTextures.Radial, Color = beam, Scale = new Vector2(1.1f, 0.55f), Enabled = false };

    private readonly Rect2 deck;

    private Vector2 lamp;

    private Vector2 spot;

    private float strength;

    public RoofSearchlight(Rect2 deck)
    {
        this.deck = deck;

        // Over the roof surface and under the figures, adding light whatever the hour makes of the rest.
        ZIndex = -1;
        Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add, LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
        Visible = false;
        AddChild(light);
    }

    /// <summary>Gets where the beam lands, or null while there is no beam.</summary>
    public Vector2? Spot => Visible ? spot : null;

    /// <summary>Follows the searchlight of the sky, or puts the beam out when there is none.</summary>
    public void Show(SkyBeam? from)
    {
        Visible = from != null;
        light.Enabled = Visible;
        if (from is not { } now)
        {
            return;
        }

        lamp = now.Lamp;
        strength = now.Strength;
        // The lamp swings from side to side and the spot walks from the back of the roof to the front and back again.
        spot = new Vector2(now.Lamp.X + (now.Sweep * 2.2f), deck.Position.Y + (deck.Size.Y * (0.45f + (0.35f * MathF.Sin(now.Clock * 0.55f)))));
        light.Position = spot;
        light.Energy = 0.8f * strength;
        QueueRedraw();
    }

    public override void _Draw()
    {
        DrawPolygon(
            [lamp, spot + new Vector2(-poolWidth, 0f), spot + new Vector2(poolWidth, 0f)],
            [new Color(beam, 0.24f * strength), new Color(beam, 0.07f * strength), new Color(beam, 0.07f * strength)]);
        DrawSetTransform(spot, 0f, new Vector2(1f, poolHeight / poolWidth));
        DrawCircle(Vector2.Zero, poolWidth, new Color(beam, 0.06f * strength));
        DrawCircle(Vector2.Zero, poolWidth * 0.65f, new Color(beam, 0.06f * strength));
        DrawSetTransform(Vector2.Zero);
    }
}
