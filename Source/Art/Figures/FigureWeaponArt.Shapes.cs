namespace Markwardt.ZombieSurvival;

internal static partial class FigureWeaponArt
{
    // Tools with a head of their own, painted in place of the plain shape of their style and within the same length, so the swings and the frame stay as they are.
    private static void DrawShape(FigureBuffer b, string shape, Frame f, WeaponLook look)
    {
        float scale = f.Scale;
        float g = f.Girth;
        Vector2 P(float s, float p = 0f) => f.P(s, p);
        Color head = look.Head ?? steel;
        Color haft = shape is "meathook" or "bicyclechain" ? leather : wood;
        void Line(float s0, float p0, float s1, float p1, float r0, float r1, Color color)
            => b.Capsule(P(s0, p0), P(s1, p1), r0 * scale * g, r1 * scale * g, (t, w) => w > 0.35f ? color.Darkened(0.22f) : w < -0.4f ? color.Lightened(0.18f) : color, false, true);
        void Poly(Color color, params (float S, float P)[] points)
            => f.Poly(b, (s, p) => p > 1.5f ? color.Lightened(0.2f) : p < -1.5f ? color.Darkened(0.22f) : color, points);

        switch (shape)
        {
            case "pitchfork":
                Line(-5f, 0f, 14f, 0f, 1f, 1f, haft);
                Line(14f, -4.8f, 14f, 4.8f, 0.9f, 0.9f, head.Darkened(0.2f));
                foreach (float tine in new[] { -4.8f, 0f, 4.8f })
                {
                    Line(14f, tine, 22f, tine * 0.9f, 0.6f, 0.25f, head.Lightened(0.15f));
                }

                break;
            case "sickle":
                Line(-3.5f, 0f, 3f, 0f, 1.15f, 1.15f, haft);
                Line(3f, 0f, 8f, -2f, 0.7f, 1.1f, head);
                Line(8f, -2f, 12.5f, 0f, 1.1f, 1.3f, head);
                Line(12.5f, 0f, 13f, 4.5f, 1.3f, 1f, head);
                Line(13f, 4.5f, 9f, 7.5f, 1f, 0.35f, head);
                break;
            case "scythe":
                Line(-4f, 0f, 22f, 0f, 0.95f, 0.95f, haft);
                Line(6f, 0f, 6.5f, -3.2f, 0.8f, 0.8f, haft.Darkened(0.2f));
                Poly(head, (23f, -1.2f), (23.5f, 3f), (20f, 9f), (14f, 12f), (17.5f, 7f), (19.5f, 3f), (20f, 0f));
                break;
            case "billhook":
                Line(-3.5f, 0f, 2.5f, 0f, 1.15f, 1.15f, haft);
                Poly(head, (2f, -1.6f), (11f, -2.2f), (14f, 0f), (14.5f, 3.5f), (11.5f, 5.5f), (11.8f, 2.4f), (9.5f, 2.6f), (2f, 1.8f));
                break;
            case "meathook":
                Line(0f, -3f, 0f, 3f, 1.15f, 1.15f, haft);
                Line(0.5f, 0f, 9f, 0f, 0.8f, 0.8f, head);
                Line(9f, 0f, 12.5f, 2f, 0.85f, 0.85f, head);
                Line(12.5f, 2f, 11.5f, 5f, 0.85f, 0.75f, head);
                Line(11.5f, 5f, 8f, 5.2f, 0.75f, 0.25f, head);
                break;
            case "gaffhook":
                Line(-5f, 0f, 14f, 0f, 1f, 1f, haft);
                Line(11.5f, 0f, 14f, 0f, 1.5f, 1.5f, tape);
                Line(14f, 0f, 19f, 0.5f, 0.85f, 0.85f, head);
                Line(19f, 0.5f, 20f, 4f, 0.85f, 0.8f, head);
                Line(20f, 4f, 16f, 6f, 0.8f, 0.25f, head);
                break;
            case "harpoon":
                Line(-4f, 0f, 14f, 0f, 0.95f, 0.95f, haft);
                Line(3f, -1.3f, 4.2f, 1.3f, 0.45f, 0.45f, cloth.Darkened(0.2f));
                Line(5f, -1.3f, 6.2f, 1.3f, 0.45f, 0.45f, cloth.Darkened(0.2f));
                Line(14f, 0f, 23f, 0f, 0.8f, 0.55f, head);
                Poly(head, (24.5f, 0f), (19f, -3.2f), (20.5f, 0f), (19f, 3.2f));
                break;
            case "pickaxe":
                Line(-5f, 0f, 20f, 0f, 1.1f, 1.1f, haft);
                Line(20f, 0f, 19f, 5f, 1.5f, 1.2f, head);
                Line(19f, 5f, 15.5f, 9f, 1.2f, 0.25f, head);
                Line(20f, 0f, 19f, -5f, 1.5f, 1.2f, head);
                Line(19f, -5f, 15.5f, -8.5f, 1.2f, 0.25f, head);
                break;
            case "shovel":
                Line(-3.5f, -2.2f, -3.5f, 2.2f, 0.9f, 0.9f, haft.Darkened(0.2f));
                Line(-3.5f, 0f, 15f, 0f, 1f, 1f, haft);
                Line(13.5f, 0f, 16f, 0f, 1.4f, 1.4f, darkSteel);
                Poly(head, (15f, -3.6f), (20.5f, -3.8f), (24f, 0f), (20.5f, 3.8f), (15f, 3.6f));
                break;
            case "bicyclechain":
                Line(-4.5f, 0f, 0.5f, 0f, 1.35f, 1.35f, cloth.Darkened(0.35f));
                for (int i = 0; i < 12; i++)
                {
                    // The links sag a little and swing wider toward the loose end.
                    float s = 1.4f + (i * 1.6f);
                    float p = MathF.Sin(i * 0.55f) * (0.6f + (i * 0.14f));
                    b.Capsule(P(s, p), P(s + 0.4f, p), (i % 2 == 0 ? 1.15f : 0.8f) * scale, (i % 2 == 0 ? 1.15f : 0.8f) * scale, (t, w) => i % 2 == 0 ? head : head.Darkened(0.4f));
                }

                break;
            default:
                DrawTool(b, shape, f, look);
                break;
        }
    }
}
