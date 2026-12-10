namespace Markwardt.ZombieSurvival;

/// <summary>The flames on a figure that stands in fire: the same tongues, embers and smoke a burning zombie wears, kept for a moment after it is out.</summary>
/// <param name="owner">The node whose origin is at the feet of the figure.</param>
public sealed class FigureFire(Node2D owner)
{
    private FigureTells? tells;

    private float left;

    /// <summary>Gets whether flames show.</summary>
    public bool Burning => left > 0f;

    /// <summary>Shows or ends the flames. Call it every frame.</summary>
    public void Show(float dt, bool inFlames, float height, bool facingRight)
    {
        left = inFlames ? ZombieTellRules.BurnSeconds : Math.Max(0f, left - dt);
        if (tells == null)
        {
            if (!Burning)
            {
                return;
            }

            tells = new FigureTells((int)owner.GetInstanceId());
            owner.AddChild(tells);
        }

        tells.Height = height;
        tells.Facing = facingRight ? 1f : -1f;
        tells.Set(Burning ? FigureTell.Burning : FigureTell.None);
    }
}
