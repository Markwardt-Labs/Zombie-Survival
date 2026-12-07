namespace Markwardt.ZombieSurvival;

/// <summary>Draws a staircase set into the back wall of a room, leading up or down, with an arrow above it and the stairwell door over the opening.</summary>
public sealed partial class StairsVisual : Node2D
{
    private static readonly Color shaft = new(0.04f, 0.035f, 0.055f);

    private static readonly Color wood = new(0.42f, 0.29f, 0.17f);

    private static readonly Color woodDark = new(0.27f, 0.18f, 0.11f);

    private static readonly Color woodLight = new(0.6f, 0.44f, 0.27f);

    private readonly bool up;

    /// <summary>The opening of the stairwell that its door fills.</summary>
    public static readonly Rect2 Opening = new(-25, -58, 50, 58);

    /// <summary>Creates the stairs of a gate with the shared door of the stairwell.</summary>
    public StairsVisual(bool up, DoorState door)
    {
        this.up = up;
        AddChild(new GateVisual(GateStyle.Stairwell, door, Opening, Vector2.Zero, false));
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(-29, -62, 58, 62), woodDark);
        DrawRect(new Rect2(-25, -58, 50, 58), shaft);
        DrawRect(new Rect2(-29, -62, 58, 4), wood);
        DrawRect(new Rect2(-29, -62, 58, 1), woodLight);
        DrawRect(new Rect2(-29, -62, 4, 62), wood);
        DrawRect(new Rect2(25, -62, 4, 62), wood);
        int steps = 7;
        for (int i = 0; i < steps; i++)
        {
            float x = -23 + (i * 6.4f);
            float fade = 1f - (i / (float)steps * 0.55f);
            float top = up ? -6 - (i * 7) : -52 + (i * 7);
            float height = up ? -top : 0f - top;
            Color tread = new(woodLight.R * fade, woodLight.G * fade, woodLight.B * fade);
            Color riser = new(woodDark.R * fade, woodDark.G * fade, woodDark.B * fade);
            if (up)
            {
                DrawRect(new Rect2(x, top, 6.4f, height), riser);
                DrawRect(new Rect2(x, top, 6.4f, 2), tread);
            }
            else
            {
                float bottom = Math.Min(-2, top + 8);
                DrawRect(new Rect2(x, top, 6.4f, bottom - top), riser);
                DrawRect(new Rect2(x, top, 6.4f, 2), tread);
            }
        }

        Color rail = wood.Lerp(woodLight, 0.4f);
        if (up)
        {
            DrawLine(new Vector2(-24, -24), new Vector2(23, -57), rail, 2f);
            DrawLine(new Vector2(-24, -24), new Vector2(-24, -2), rail, 1f);
        }
        else
        {
            DrawLine(new Vector2(-24, -56), new Vector2(23, -22), rail, 2f);
            DrawLine(new Vector2(23, -22), new Vector2(23, -2), rail, 1f);
        }

        Color arrow = new(0.92f, 0.84f, 0.55f);
        Vector2[] triangle = up
            ? [new Vector2(-6, -70), new Vector2(6, -70), new Vector2(0, -80)]
            : [new Vector2(-6, -78), new Vector2(6, -78), new Vector2(0, -68)];
        DrawColoredPolygon(triangle, arrow);
    }
}
