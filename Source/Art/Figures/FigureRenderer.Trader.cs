namespace Markwardt.ZombieSurvival;

internal sealed partial class FigureRenderer
{
    // The wandering trader's wide brimmed felt hat with a red band and a feather, stamped like the specialist extras.
    private void DrawTraderAccessory(FigureBuffer b, float tilt, Vector2 c, float hs)
    {
        Vector2 W(float u, float v) => c + new Vector2(u * hs, v * hs).Rotated(tilt);
        void Row(float v, float from, float to, Color color)
        {
            for (float u = from; u <= to; u += 0.7f)
            {
                b.Stamp(W(u, v), color);
            }
        }

        Color felt = new(0.5f, 0.38f, 0.24f);
        Color band = new(0.72f, 0.2f, 0.16f);
        Row(-7f, -1.5f, 1.5f, felt.Lightened(0.15f));
        Row(-6.1f, -3.2f, 3.2f, felt);
        Row(-5.2f, -3.8f, 4.1f, felt);
        Row(-4.3f, -4f, 4.4f, band);
        Row(-3.5f, -7f, 8.6f, felt.Shadowed(0.18f));
        Row(-2.8f, -6.2f, 7.4f, felt.Shadowed(0.4f));
        b.Stamp(W(-3.6f, -7.2f), new Color(0.88f, 0.84f, 0.7f));
        b.Stamp(W(-4.4f, -8f), new Color(0.88f, 0.84f, 0.7f));
    }
}
