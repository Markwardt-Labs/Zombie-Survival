namespace Markwardt.ZombieSurvival;

public sealed partial class ActorSprite
{
    private static readonly Color fireTint = new(1.05f, 0.82f, 0.7f);

    private FigureFire? fire;

    /// <summary>Gets whether flames show on the figure.</summary>
    public bool Alight => fire is { Burning: true };

    /// <summary>Shows the flames on one who stands in fire, and for a moment after they are out of it. Call it every frame.</summary>
    public void ShowAlight(float dt, bool inFlames)
    {
        if (inFlames)
        {
            fire ??= new FigureFire(this);
        }

        fire?.Show(dt, inFlames, BodyHeight, FacingRight);
    }
}
