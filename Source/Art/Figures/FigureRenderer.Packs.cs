namespace Markwardt.ZombieSurvival;

internal sealed partial class FigureRenderer
{
    // The packs of characters with a trade: a peddler's frame with a bedroll and a kettle, a courier bag and a wicker basket.
    private void DrawSpecialPack(FigureBuffer b, FigureLayout l, Func<float, float, Vector2> at)
    {
        Color strap = new(0.2f, 0.15f, 0.12f);
        switch (look.Pack)
        {
            case 3:
                Color canvas = new(0.58f, 0.5f, 0.36f);
                Color wool = look.Shirt.Mixed(new Color(0.7f, 0.2f, 0.18f), 0.6f);
                b.Capsule(at(0.2f, spec.PelvisR + 1.6f), at(0.9f, spec.ChestR + 1.8f), 3.2f, 3.4f, (t, w) => w > 0.55f ? canvas.Lightened(0.12f) : t > 0.75f ? canvas.Shadowed(0.25f) : ((int)(t * 12f) & 1) == 0 ? canvas : canvas.Shadowed(0.08f));
                b.Capsule(at(1.04f, spec.ChestR + 0.4f), at(1.04f, spec.ChestR + 5.4f), 1.7f, 1.7f, (t, w) => ((int)(t * 10f) & 1) == 0 ? wool : wool.Shadowed(0.3f));
                Vector2 kettle = at(0.1f, spec.PelvisR + 3.4f);
                b.Ellipse(kettle.X, kettle.Y, 2.6f, 2.4f, (u, v) => v < -0.5f ? new Color(0.62f, 0.64f, 0.68f) : new Color(0.34f, 0.35f, 0.4f));
                b.Capsule(at(0.95f, spec.ChestR + 1.2f), at(0.5f, spec.ChestR + 0.4f), 0.9f, 0.9f, (t, w) => strap);
                break;
            case 4:
                Color leather = new(0.46f, 0.3f, 0.18f);
                b.Capsule(at(0.08f, spec.PelvisR + 1.8f), at(0.52f, spec.PelvisR + 2.4f), 2.4f, 2.6f, (t, w) => t > 0.72f ? leather.Lightened(0.14f) : w > 0.55f ? leather.Lightened(0.1f) : leather);
                b.Capsule(at(0.96f, spec.ChestR + 1f), at(0.4f, spec.ChestR + 1.2f), 0.8f, 0.8f, (t, w) => strap);
                break;
            default:
                Color straw = new(0.74f, 0.58f, 0.32f);
                b.Capsule(at(0.22f, spec.PelvisR + 1.4f), at(0.86f, spec.ChestR + 1.6f), 3.4f, 3.6f, (t, w) => t > 0.88f ? straw.Lightened(0.2f) : ((int)(t * 15f) + (int)((w + 1f) * 3f)) % 2 == 0 ? straw : straw.Shadowed(0.22f));
                Vector2 leaf = at(0.95f, spec.ChestR + 2.2f);
                b.Ellipse(leaf.X, leaf.Y, 3.2f, 2f, (u, v) => ((int)(((u + 1f) * 5f) + (v * 3f)) & 1) == 0 ? new Color(0.34f, 0.58f, 0.28f) : new Color(0.46f, 0.7f, 0.3f));
                b.Capsule(at(0.95f, spec.ChestR + 1.2f), at(0.5f, spec.ChestR + 0.4f), 0.9f, 0.9f, (t, w) => strap);
                break;
        }
    }
}
