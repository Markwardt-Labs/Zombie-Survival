namespace Markwardt.ZombieSurvival;

internal sealed partial class FigureRenderer
{
    // Cheap specialist extras drawn as a few stamped rows over the head: goggles, hard hat, helmet and bandana.
    private void DrawAccessory(FigureBuffer b, float tilt, Vector2 c, float hs)
    {
        if (look.Accessory == 0 || (zombie && look.Outfit == 0))
        {
            return;
        }

        if (look.Accessory == TradeRules.HatAccessory)
        {
            DrawTraderAccessory(b, tilt, c, hs);
            return;
        }

        Vector2 W(float u, float v) => c + new Vector2(u * hs, v * hs).Rotated(tilt);
        void Row(float v, float from, float to, Color color)
        {
            for (float u = from; u <= to; u += 0.7f)
            {
                b.Stamp(W(u, v), color);
            }
        }

        switch (look.Accessory)
        {
            case 1:
                Color frame = new(0.18f, 0.2f, 0.26f);
                Color lens = new(0.62f, 0.86f, 0.92f);
                Row(-0.7f, -3.5f, 4.3f, frame);
                Row(0.4f, 0.8f, 4.3f, frame);
                b.Stamp(W(1.6f, -0.1f), lens);
                b.Stamp(W(2.5f, -0.1f), lens);
                b.Stamp(W(3.4f, -0.1f), lens);
                b.Stamp(W(2.5f, -0.1f), Colors.White);
                break;
            case 2:
                Color yellow = new(0.96f, 0.78f, 0.12f);
                Row(-6.3f, -2f, 1.5f, yellow.Lightened(0.15f));
                Row(-5.4f, -3.4f, 3.2f, yellow);
                Row(-4.5f, -4.2f, 4.3f, yellow);
                Row(-3.6f, -4.5f, 7f, yellow.Shadowed(0.2f));
                b.Stamp(W(0f, -5.4f), yellow.Shadowed(0.2f));
                break;
            case 3:
                Color steel = new(0.34f, 0.4f, 0.32f);
                Row(-6.3f, -2.5f, 1.5f, steel.Lightened(0.15f));
                Row(-5.4f, -4f, 3.6f, steel);
                Row(-4.5f, -4.6f, 4.6f, steel);
                Row(-3.6f, -4.8f, 4.8f, steel.Shadowed(0.25f));
                Row(-2.6f, -4.8f, -3.8f, steel.Shadowed(0.25f));
                Row(2.6f, -3.5f, -1.5f, steel.Shadowed(0.4f));
                break;
            case 6:
                Color rim = new(0.2f, 0.17f, 0.15f);
                Row(-0.5f, 0.6f, 4.3f, rim);
                b.Stamp(W(1.4f, 0.4f), new Color(0.78f, 0.9f, 0.94f));
                b.Stamp(W(3.4f, 0.4f), new Color(0.78f, 0.9f, 0.94f));
                b.Stamp(W(2.4f, 0.1f), rim);
                break;
            case 7:
                Color straw = new(0.84f, 0.7f, 0.36f);
                Row(-6.6f, -2f, 2f, straw.Lightened(0.15f));
                Row(-5.8f, -3f, 3.4f, straw);
                Row(-5f, -3.6f, 4f, new Color(0.7f, 0.22f, 0.18f));
                Row(-4.2f, -8f, 8.6f, straw.Shadowed(0.15f));
                Row(-3.5f, -7f, 7.6f, straw.Shadowed(0.35f));
                break;
            case 8:
                Color cap = new(0.24f, 0.28f, 0.2f);
                Row(-6.1f, -2.4f, 1.8f, cap.Lightened(0.12f));
                Row(-5.2f, -4f, 3.8f, cap);
                Row(-4.4f, -4.4f, 4.6f, cap.Darkened(0.15f));
                Row(-3.7f, -4.6f, 4.6f, new Color(0.86f, 0.7f, 0.22f));
                Row(-3.0f, 1.5f, 8.4f, new Color(0.1f, 0.1f, 0.12f));
                b.Stamp(W(0.4f, -5.2f), new Color(0.86f, 0.7f, 0.22f));
                break;
            case 9:
                Color hood = new(0.24f, 0.27f, 0.25f);
                Row(-6.6f, -2.2f, 1.6f, hood.Lightened(0.1f));
                Row(-5.6f, -4f, 3.8f, hood);
                Row(-4.6f, -5f, 4.4f, hood);
                Row(-3.6f, -5.6f, -2f, hood.Darkened(0.15f));
                Row(-2.6f, -5.6f, -3f, hood.Darkened(0.2f));
                Row(-1.6f, -5.6f, -3.6f, hood.Darkened(0.25f));
                Row(-0.6f, -5.4f, -4f, hood.Darkened(0.3f));
                Row(-3.8f, 3.4f, 4.8f, hood.Darkened(0.35f));
                break;
            case 10:
                Color band = new(0.16f, 0.17f, 0.2f);
                Row(-6.2f, -3f, 3f, band);
                b.Stamp(W(-4.4f, -3f), band);
                b.Stamp(W(-4.4f, -2.2f), band);
                b.Stamp(W(-4.8f, -1.4f), new Color(0.3f, 0.32f, 0.38f));
                b.Stamp(W(-4.8f, -0.6f), new Color(0.3f, 0.32f, 0.38f));
                b.Stamp(W(-4.8f, 0.2f), band);
                b.Stamp(W(-3.8f, 1.2f), band);
                b.Stamp(W(-2.8f, 2.2f), band);
                b.Stamp(W(-1.6f, 3f), band);
                b.Stamp(W(-0.4f, 3.4f), new Color(0.7f, 0.2f, 0.18f));
                break;
            default:
                Color red = new(0.78f, 0.2f, 0.16f);
                Row(-3.7f, -4.6f, 4.6f, red);
                Row(-3.0f, -4.6f, 4.6f, red.Shadowed(0.2f));
                b.Stamp(W(-5.4f, -3.2f), red);
                b.Stamp(W(-6.2f, -2.4f), red.Shadowed(0.2f));
                b.Stamp(W(-6.4f, -1.4f), red);
                break;
        }
    }
}
