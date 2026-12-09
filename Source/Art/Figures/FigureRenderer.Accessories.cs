namespace Markwardt.ZombieSurvival;

internal sealed partial class FigureRenderer
{
    // Cheap specialist extras drawn as a few stamped rows over the head: goggles, hard hat, helmet and bandana.
    private void DrawAccessory(FigureBuffer b, float tilt, Vector2 c, float hs)
    {
        if (look.Accessory == 0 || (zombie && look.Outfit == 0) || (HelmetCoversHat && IsHatAccessory(look.Accessory)))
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

        if (look.Accessory >= 27)
        {
            DrawEleventhAccessory(b, W, Row);
            return;
        }

        if (look.Accessory >= 21)
        {
            DrawNinthAccessory(b, W, Row);
            return;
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
            case 11:
                Color navy = new(0.12f, 0.16f, 0.3f);
                Row(-6.1f, -2.4f, 1.8f, navy.Lightened(0.12f));
                Row(-5.2f, -4f, 3.8f, navy);
                Row(-4.4f, -4.4f, 4.6f, navy.Darkened(0.15f));
                Row(-3.7f, -4.6f, 4.6f, new Color(0.7f, 0.72f, 0.78f));
                Row(-3.0f, 1.5f, 8.4f, new Color(0.06f, 0.06f, 0.08f));
                b.Stamp(W(0.4f, -5.2f), new Color(0.86f, 0.7f, 0.22f));
                break;
            case 12:
                Color toque = new(0.95f, 0.95f, 0.92f);
                Row(-9.2f, -2.5f, 2f, toque.Lightened(0.05f));
                Row(-8.3f, -3.6f, 3.6f, toque);
                Row(-7.4f, -4.4f, 4.4f, toque.Shadowed(0.08f));
                Row(-6.5f, -4.6f, 4.6f, toque.Shadowed(0.16f));
                Row(-5.6f, -4.6f, 4.6f, toque.Shadowed(0.3f));
                break;
            case 13:
                Color hoodY = new(0.88f, 0.8f, 0.18f);
                Row(-6.6f, -2.2f, 1.6f, hoodY.Lightened(0.1f));
                Row(-5.6f, -4f, 3.8f, hoodY);
                Row(-4.6f, -5f, 4.6f, hoodY);
                Row(-3.6f, -5.4f, 4.8f, hoodY.Shadowed(0.15f));
                Row(-2.6f, -5.4f, -3f, hoodY.Shadowed(0.2f));
                Row(-1.6f, -5.2f, -3.4f, hoodY.Shadowed(0.25f));
                Row(-1.4f, 0.4f, 4.6f, new Color(0.16f, 0.3f, 0.34f));
                Row(-0.4f, 0.8f, 4.6f, new Color(0.22f, 0.4f, 0.44f));
                b.Stamp(W(1.4f, -1f), new Color(0.7f, 0.9f, 0.94f));
                b.Stamp(W(4.8f, 1.6f), new Color(0.4f, 0.42f, 0.44f));
                b.Stamp(W(5.4f, 2.2f), new Color(0.3f, 0.32f, 0.34f));
                break;
            case 14:
                Color tape = new(0.9f, 0.9f, 0.88f);
                Row(-3.5f, -4.6f, 4.6f, tape);
                Row(-3.5f, -4.6f, -2.8f, new Color(0.8f, 0.16f, 0.16f));
                b.Stamp(W(-5.4f, -2.6f), tape);
                b.Stamp(W(-6.2f, -1.8f), tape.Shadowed(0.2f));
                break;
            case 15:
                Color nurse = new(0.96f, 0.96f, 0.94f);
                Row(-6.2f, -2.4f, 2f, nurse.Lightened(0.05f));
                Row(-5.4f, -3.2f, 3f, nurse);
                Row(-4.6f, -3.4f, 3.4f, nurse.Shadowed(0.14f));
                b.Stamp(W(0.3f, -5.4f), new Color(0.82f, 0.2f, 0.2f));
                b.Stamp(W(-0.5f, -5.4f), new Color(0.82f, 0.2f, 0.2f));
                b.Stamp(W(0.3f, -6.2f), new Color(0.82f, 0.2f, 0.2f));
                break;
            case 16:
                Color tweed = new(0.46f, 0.4f, 0.34f);
                Row(-5.6f, -3f, 2.4f, tweed.Lightened(0.14f));
                Row(-4.8f, -4.2f, 4f, tweed);
                Row(-4.0f, -4.6f, 5.2f, tweed.Shadowed(0.12f));
                Row(-3.3f, -4.6f, 7f, tweed.Shadowed(0.38f));
                b.Stamp(W(0.4f, -5.7f), tweed.Shadowed(0.4f));
                break;
            case 17:
                Color beret = new(0.5f, 0.14f, 0.2f);
                Row(-6.1f, -2.4f, 1.4f, beret.Lightened(0.15f));
                Row(-5.2f, -4.6f, 4f, beret);
                Row(-4.4f, -5.2f, 4.2f, beret.Shadowed(0.1f));
                Row(-3.7f, -4.6f, 3.6f, beret.Shadowed(0.35f));
                b.Stamp(W(-0.6f, -7f), beret.Shadowed(0.4f));
                break;
            case 18:
                Color scarf = new(0.78f, 0.34f, 0.3f);
                Row(-6.3f, -2.2f, 1.6f, scarf.Lightened(0.14f));
                Row(-5.4f, -4f, 3.8f, scarf);
                Row(-4.5f, -4.8f, 4.2f, scarf.Shadowed(0.08f));
                Row(-3.6f, -5.2f, 3.8f, new Color(0.92f, 0.86f, 0.72f));
                Row(-2.7f, -5.4f, -2.8f, scarf.Shadowed(0.2f));
                Row(-1.8f, -5.4f, -3.2f, scarf.Shadowed(0.28f));
                Row(-0.9f, -5.2f, -3.6f, scarf.Shadowed(0.36f));
                b.Stamp(W(-5.6f, 0.2f), scarf.Shadowed(0.1f));
                b.Stamp(W(-6.2f, 1.0f), scarf.Shadowed(0.25f));
                b.Stamp(W(-5.0f, 1.2f), scarf.Shadowed(0.25f));
                break;
            case 19:
                Color navyCap = new(0.14f, 0.18f, 0.3f);
                Color white = new(0.94f, 0.94f, 0.9f);
                Row(-6.6f, -3.2f, 2.4f, white.Lightened(0.04f));
                Row(-5.7f, -4.6f, 4.2f, white);
                Row(-4.8f, -4.8f, 4.6f, white.Shadowed(0.12f));
                Row(-3.9f, -4.8f, 4.8f, navyCap);
                Row(-3.1f, 1.5f, 8f, navyCap.Darkened(0.35f));
                b.Stamp(W(2.2f, -4.8f), new Color(0.86f, 0.7f, 0.22f));
                break;
            case 20:
                Color wool = new(0.5f, 0.52f, 0.54f);
                Row(-6.5f, -2.2f, 1.6f, wool.Lightened(0.14f));
                Row(-5.6f, -3.8f, 3.6f, wool);
                Row(-4.6f, -4.6f, 4.4f, wool.Shadowed(0.08f));
                for (float u = -4.8f; u <= 4.8f; u += 0.7f)
                {
                    b.Stamp(W(u, -3.7f), ((int)MathF.Floor(u * 1.4f) & 1) == 0 ? wool.Lightened(0.2f) : wool.Shadowed(0.2f));
                    b.Stamp(W(u, -2.9f), ((int)MathF.Floor(u * 1.4f) & 1) == 0 ? wool.Shadowed(0.2f) : wool.Lightened(0.2f));
                }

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
