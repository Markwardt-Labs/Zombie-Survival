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
            case 5:
                Color rim = new(0.2f, 0.17f, 0.15f);
                Row(-0.5f, 0.6f, 4.3f, rim);
                b.Stamp(W(1.4f, 0.4f), new Color(0.78f, 0.9f, 0.94f));
                b.Stamp(W(3.4f, 0.4f), new Color(0.78f, 0.9f, 0.94f));
                b.Stamp(W(2.4f, 0.1f), rim);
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
