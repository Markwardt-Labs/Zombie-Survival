namespace Markwardt.ZombieSurvival;

/// <summary>The sky behind a street or the manor yard, blended between painted skies by the time of day and not affected by the scene lighting.</summary>
public sealed partial class SkyView : Node2D
{
    private readonly float width;

    private SkyPhase from = SkyPhase.Dusk;

    private SkyPhase to = SkyPhase.Dusk;

    private float blend;

    public SkyView(float width)
    {
        this.width = width;
        LightMask = 2;
        ZIndex = -3;
    }

    /// <summary>Shows the sky of a time of day; the ambient color is divided out so the scene tint does not dim the sky.</summary>
    public void Apply(DayCycle cycle, Color ambient)
    {
        (SkyPhase a, SkyPhase b, float t) = cycle.Sky;
        if (a != from || b != to || Math.Abs(t - blend) > 0.01f)
        {
            from = a;
            to = b;
            blend = t;
            QueueRedraw();
        }

        Modulate = new Color(1f / Math.Max(0.05f, ambient.R), 1f / Math.Max(0.05f, ambient.G), 1f / Math.Max(0.05f, ambient.B));
    }

    public override void _Draw()
    {
        GroundSet ground = ArtLibrary.Ground;
        Rect2 area = new(-200, 0, width + 400, 200);
        DrawTextureRect(ground.Skies[(int)from], area, true);
        if (blend > 0.01f && to != from)
        {
            DrawTextureRect(ground.Skies[(int)to], area, true, new Color(1, 1, 1, blend));
        }
    }
}
