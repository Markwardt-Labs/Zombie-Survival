namespace Markwardt.ZombieSurvival;

internal sealed partial class FigureRenderer
{
    // A strap over the chest with an identity badge hanging from it: the lanyard of a clerk, a nurse or a guard.
    private void DrawLanyard(FigureBuffer b, FigureLayout l)
    {
        if (!look.Lanyard || !zombie)
        {
            return;
        }

        Vector2 up = (l.ChestTop - l.Hip).Normalized();
        Vector2 front = new(-up.Y, up.X);
        Vector2 At(float t, float off) => l.Hip.Lerp(l.ChestTop, t) + (front * off);
        Color strap = new Color(0.7f, 0.18f, 0.2f).Mixed(dirt, 0.25f);
        b.Begin();
        b.Capsule(At(0.97f, spec.ChestR * 0.55f), At(0.58f, spec.ChestR * 0.95f), 0.7f, 0.7f, (t, w) => strap);
        b.Capsule(At(0.6f, spec.ChestR * 0.95f), At(0.5f, spec.ChestR * 0.98f), 1.3f, 1.3f, (t, w) => t > 0.6f ? new Color(0.3f, 0.3f, 0.34f) : new Color(0.86f, 0.86f, 0.8f));
        b.End(0.3f);
    }
}
