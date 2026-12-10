namespace Markwardt.ZombieSurvival;

/// <summary>What shows of a supply drop around its crate: the plane crossing overhead, the open parachute the crate swings under, the shadow growing below it, the dust where it lands and the slack parachute left beside it. It is a child of the site view at the foot of the landing spot, and moves the crate sprite while it falls.</summary>
public sealed partial class DropVisual : Node2D
{
    private static readonly float dustSeconds = 0.9f;

    private readonly EventSite site;

    private readonly Sprite2D body;

    private readonly Vector2 bodyHome;

    private readonly Sprite2D plane = new() { Texture = SignalArt.Plane };

    private readonly Sprite2D canopy = new() { Texture = SignalArt.Canopy, Centered = false };

    private readonly Sprite2D draped = new() { Texture = SignalArt.Draped, Centered = false, Position = new Vector2(10f, -9f), ZIndex = -1 };

    // The plane shows its lamps and the crate carries one, so both are seen coming in the dark.
    private readonly PointLight2D planeLamp = new() { Texture = LightTextures.Radial, TextureScale = 0.9f, Color = new Color(1f, 0.9f, 0.8f), Energy = 0.9f };

    private readonly PointLight2D crateLamp = new() { Texture = LightTextures.Radial, TextureScale = 1.1f, Color = new Color(0.85f, 0.95f, 1f), Energy = 0.7f };

    public DropVisual(EventSite site, Sprite2D body)
    {
        this.site = site;
        this.body = body;
        bodyHome = body.Position;
        plane.ZIndex = 30;
        canopy.ZIndex = 20;
        AddChild(draped);
        AddChild(canopy);
        AddChild(plane);
        plane.AddChild(planeLamp);
        AddChild(crateLamp);
        Apply();
    }

    /// <summary>Gets whether the crate is still in the air.</summary>
    public bool Falling => site.Age < SignalRules.LandSeconds;

    public override void _Process(double delta)
    {
        Apply();
        QueueRedraw();
        if (site.Age > SignalRules.LandSeconds + dustSeconds && site.Age > SignalRules.PlaneSeconds)
        {
            SetProcess(false);
        }
    }

    public override void _Draw()
    {
        if (plane.Visible)
        {
            // Navigation lamps at the wing and tail, blinking slowly.
            Vector2 at = plane.Position;
            bool blink = site.Age % 1f < 0.5f;
            DrawRect(new Rect2(at.X - 36f, at.Y - 10f, 2f, 2f), new Color(1f, 0.25f, 0.2f, blink ? 1f : 0.35f));
            DrawRect(new Rect2(at.X + 2f, at.Y - 7f, 2f, 2f), new Color(0.35f, 1f, 0.45f, blink ? 0.35f : 1f));
        }

        if (Falling && site.Age >= SignalRules.ReleaseSeconds)
        {
            // The shadow gathers under the crate as it comes down.
            float near = 1f - (SignalRules.CrateHeight(site.Age) / SignalRules.PlaneHeight);
            float half = MathF.Round(6f + (14f * near));
            DrawRect(new Rect2(-half, -2f, half * 2f, 3f), new Color(0f, 0f, 0f, 0.15f + (0.25f * near)));
        }

        float since = site.Age - SignalRules.LandSeconds;
        if (since < 0f || since > dustSeconds)
        {
            return;
        }

        float share = since / dustSeconds;
        for (int i = 0; i < 10; i++)
        {
            float side = i % 2 == 0 ? 1f : -1f;
            float x = side * (10f + (share * (12f + (i * 3f))));
            float y = -3f - (MathF.Sin(share * MathF.PI) * (3f + (i % 3 * 3f)));
            float size = MathF.Round(5f * (1f - share)) + 1f;
            DrawRect(new Rect2(MathF.Round(x), MathF.Round(y), size, size), new Color(0.72f, 0.66f, 0.56f, 0.8f * (1f - share)));
        }
    }

    private void Apply()
    {
        float age = site.Age;
        plane.Visible = age < SignalRules.PlaneSeconds;
        if (plane.Visible)
        {
            // Over the spot at the moment the crate leaves it.
            float speed = 190f;
            plane.Position = new Vector2(MathF.Round((age - SignalRules.ReleaseSeconds) * speed), -SignalRules.PlaneHeight - 20f + MathF.Round(MathF.Sin(age * 3f)));
        }

        bool aloft = age >= SignalRules.ReleaseSeconds && age < SignalRules.LandSeconds;
        float height = SignalRules.CrateHeight(age);
        float sway = aloft ? MathF.Round(MathF.Sin((age - SignalRules.ReleaseSeconds) * 2.4f) * 9f * (height / SignalRules.PlaneHeight)) : 0f;
        body.Visible = age >= SignalRules.ReleaseSeconds;
        body.Position = bodyHome + new Vector2(sway, -MathF.Round(height));
        canopy.Visible = aloft;
        float crate = body.Texture.GetHeight();
        canopy.Position = new Vector2(sway - (canopy.Texture.GetWidth() / 2f), -MathF.Round(height) - crate - canopy.Texture.GetHeight() + 4f);
        draped.Visible = age >= SignalRules.LandSeconds;
        crateLamp.Visible = aloft;
        crateLamp.Position = body.Position + new Vector2(body.Texture.GetWidth() / 2f, 0f);
    }
}
