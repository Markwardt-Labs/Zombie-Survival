namespace Markwardt.ZombieSurvival;

internal static partial class FigureWeaponArt
{
    private static readonly Color orange = new(0.9f, 0.46f, 0.12f);
    private static readonly Color red = new(0.74f, 0.18f, 0.14f);
    private static readonly Color yellow = new(0.92f, 0.72f, 0.14f);

    // Weapons whose style would show another object, such as a staff as a hockey stick or a shield as a pan. Each keeps to the length of its style, so swings and frames stay as they are.
    private static void DrawTool(FigureBuffer b, string shape, Frame f, WeaponLook look)
    {
        float scale = f.Scale;
        float g = f.Girth;
        Vector2 P(float s, float p = 0f) => f.P(s, p);
        Color head = look.Head ?? steel;
        Color handle = look.Handle ?? wood;
        void Line(float s0, float p0, float s1, float p1, float r0, float r1, Color color)
            => b.Capsule(P(s0, p0), P(s1, p1), r0 * scale * g, r1 * scale * g, (t, w) => w > 0.35f ? color.Darkened(0.22f) : w < -0.4f ? color.Lightened(0.18f) : color, false, true);
        void Dot(float s, float p, float r, Color color)
            => b.Capsule(P(s, p), P(s, p), r * scale * g, r * scale * g, (t, w) => color);
        void Poly(Color color, params (float S, float P)[] points)
            => f.Poly(b, (s, p) => p > 1.5f ? color.Lightened(0.2f) : p < -1.5f ? color.Darkened(0.22f) : color, points);

        switch (shape)
        {
            case "spear":
                // A broom handle with a kitchen blade lashed to the end.
                Line(-4f, 0f, 18f, 0f, 0.8f, 0.8f, wood);
                Poly(steel, (17f, -1.3f), (21f, -2.1f), (24.5f, 0f), (21f, 1.3f), (17f, 1.1f));
                Line(15.5f, 0f, 18.5f, 0f, 1.4f, 1.4f, cloth.Darkened(0.12f));
                break;
            case "boarspear":
                Line(-4f, 0f, 17f, 0f, 1f, 1f, wood.Darkened(0.12f));
                Line(15f, -4.4f, 15f, 4.4f, 0.8f, 0.8f, darkSteel);
                Line(15.5f, 0f, 18f, 0f, 1.3f, 1.3f, darkSteel);
                Poly(steel, (17f, -1.4f), (19.5f, -3.6f), (25f, 0f), (19.5f, 3.6f), (17f, 1.4f));
                Line(18f, 0f, 23f, 0f, 0.35f, 0.35f, steel.Darkened(0.3f));
                break;
            case "quarterstaff":
                Line(-6f, 0f, 24f, 0f, 1.15f, 1.15f, wood);
                foreach (float band in new[] { -5.5f, -1f, 3f, 22f })
                {
                    Line(band, 0f, band + 1.4f, 0f, 1.35f, 1.35f, leather);
                }

                break;
            case "walkingstick":
                Line(-3.5f, 0f, 23f, 0f, 0.85f, 0.65f, handle);
                Dot(-3.8f, 0f, 2f, handle.Darkened(0.15f));
                Line(1f, 0f, 2.2f, 0f, 1.05f, 1.05f, leather);
                Line(22f, 0f, 24f, 0f, 0.9f, 0.9f, darkSteel);
                break;
            case "cane":
                // The crook is the end in the hand; the lead shod foot strikes.
                Line(-3.5f, 0f, 20f, 0f, 0.85f, 0.85f, leather.Lightened(0.06f));
                Line(-3.5f, 0f, -5.6f, 1.2f, 0.9f, 0.9f, leather.Lightened(0.12f));
                Line(-5.6f, 1.2f, -5.4f, 3.4f, 0.9f, 0.9f, leather.Lightened(0.12f));
                Line(-5.4f, 3.4f, -3f, 4.2f, 0.9f, 0.7f, leather.Lightened(0.12f));
                Line(1.5f, 0f, 3f, 0f, 1.1f, 1.1f, brass);
                Line(19f, 0f, 23f, 0f, 1.15f, 1.25f, darkSteel);
                break;
            case "tentpole":
                Line(-4f, 0f, 23.5f, 0f, 0.7f, 0.7f, head);
                foreach (float joint in new[] { 4.5f, 13.5f })
                {
                    Line(joint, 0f, joint + 2f, 0f, 1.15f, 1.15f, darkSteel);
                    Line(joint - 1.6f, 0f, joint, 0f, 0.75f, 0.75f, red);
                }

                Line(22.5f, 0f, 24f, 0f, 0.9f, 0.6f, darkSteel);
                break;
            case "entrenching":
                Line(-3.5f, 0f, 14f, 0f, 1f, 1f, handle);
                Line(-4.2f, -1.7f, -4.2f, 1.7f, 0.9f, 0.9f, tape);
                Line(13f, 0f, 15.5f, 0f, 1.8f, 1.8f, tape);
                Poly(head, (15f, -3.2f), (20f, -3.4f), (24f, 0f), (20f, 3.4f), (15f, 3.2f));
                for (float tooth = 16f; tooth < 20.5f; tooth += 1.6f)
                {
                    Dot(tooth, 3.5f, 0.55f, head.Darkened(0.35f));
                }

                Line(16f, 0f, 21f, 0f, 0.4f, 0.4f, head.Darkened(0.25f));
                break;
            case "golfclub":
                Line(-4f, 0f, 20.5f, 0f, 0.55f, 0.55f, steel);
                Line(-4f, 0f, 3f, 0f, 1.05f, 0.95f, leather);
                Poly(steel.Darkened(0.12f), (19.5f, -0.9f), (22.5f, -0.9f), (23.5f, 5f), (21.5f, 6.2f), (19.8f, 2f));
                break;
            case "boathook":
                Line(-5f, 0f, 18f, 0f, 1f, 1f, wood);
                Line(15.5f, 0f, 18.5f, 0f, 1.35f, 1.35f, darkSteel);
                Line(18f, 0f, 23.5f, 0f, 0.85f, 0.35f, steel);
                Line(18.5f, 0f, 20f, 3.4f, 0.8f, 0.75f, steel);
                Line(20f, 3.4f, 18f, 5.2f, 0.75f, 0.7f, steel);
                Line(18f, 5.2f, 15.8f, 4.2f, 0.7f, 0.3f, steel);
                break;
            case "boltcutters":
                // Two long red handles to a pivot, and short blunt jaws that meet at the tip.
                Line(-5f, -3f, 12.5f, -0.8f, 0.9f, 0.9f, red);
                Line(-5f, 3f, 12.5f, 0.8f, 0.9f, 0.9f, red);
                Line(-5f, -3f, 0f, -2.4f, 1.15f, 1.15f, tape);
                Line(-5f, 3f, 0f, 2.4f, 1.15f, 1.15f, tape);
                Line(12.5f, -0.8f, 17f, -2.8f, 1.5f, 1.4f, darkSteel);
                Line(17f, -2.8f, 22.5f, -0.4f, 1.4f, 0.5f, steel);
                Line(12.5f, 0.8f, 17f, 2.8f, 1.5f, 1.4f, darkSteel);
                Line(17f, 2.8f, 22.5f, 0.4f, 1.4f, 0.5f, steel);
                Dot(13f, 0f, 1.9f, darkSteel);
                Dot(13f, 0f, 0.8f, steel.Lightened(0.3f));
                break;
            case "lugwrench":
                Line(-5f, 0f, 20f, 0f, 0.95f, 0.95f, steel.Darkened(0.08f));
                Line(12f, -7f, 12f, 7f, 0.95f, 0.95f, steel.Darkened(0.08f));
                foreach ((float s, float p) in new[] { (20.5f, 0f), (12f, -7f), (12f, 7f) })
                {
                    Dot(s, p, 1.8f, darkSteel);
                    Dot(s, p, 0.65f, tape);
                }

                Dot(-5f, 0f, 1.5f, darkSteel);
                break;
            case "wrench":
                Line(-5f, 0f, 11f, 0f, 1.25f, 1.25f, red);
                Line(10f, 0f, 17f, 0f, 1.5f, 1.5f, darkSteel);
                Dot(13.5f, 0f, 2f, steel.Darkened(0.2f));
                Poly(steel, (16f, -1.6f), (22.5f, -2f), (23f, 1f), (21f, 1.2f), (20.5f, 0.2f), (18f, 0.4f), (18f, 2.6f), (16f, 2.4f));
                Poly(steel.Darkened(0.12f), (18.5f, 3.6f), (23.5f, 3f), (23f, 5.4f), (19f, 5.6f));
                Line(16.5f, 2f, 19f, 4.5f, 0.9f, 0.9f, darkSteel);
                break;
            case "warpick":
                Line(-5f, 0f, 21.5f, 0f, 1.05f, 1.05f, handle.Darkened(0.2f));
                Line(19f, -3.8f, 19f, 0f, 2f, 2f, darkSteel);
                Line(19f, 0f, 18.6f, 4.5f, 1.6f, 1f, steel);
                Line(18.6f, 4.5f, 16.5f, 10f, 1f, 0.25f, steel.Lightened(0.15f));
                Line(21.5f, 0f, 23.5f, 0f, 0.6f, 0.25f, steel);
                break;
            case "halligan":
                Line(-3f, 0f, 19f, 0f, 1.05f, 1.05f, steel.Darkened(0.2f));
                Line(1f, 0f, 3.5f, 0f, 1.3f, 1.3f, red);
                Poly(steel, (15.5f, 0.5f), (18.5f, 0.5f), (19.5f, 6f), (14.5f, 6.4f));
                Line(17.5f, 0f, 17f, -3f, 1.1f, 0.8f, darkSteel);
                Line(17f, -3f, 14.8f, -5.6f, 0.8f, 0.25f, steel);
                Line(19f, -0.6f, 23.5f, -2f, 0.9f, 0.35f, steel);
                Line(19f, 0.6f, 23.5f, 2f, 0.9f, 0.35f, steel);
                Line(-3f, 0f, -5.5f, 1.8f, 0.9f, 0.35f, steel.Darkened(0.1f));
                break;
            case "riotshield":
                DrawShield(b, f, head);
                break;
            case "chainsaw":
                // The motor body and its two handles at the grip, and the long toothed bar ahead.
                Line(-3.5f, -3.4f, 2f, -4.6f, 0.8f, 0.8f, tape);
                Line(2f, -4.6f, 6f, -2.8f, 0.8f, 0.8f, tape);
                Line(-5f, 0f, -1f, 0f, 1.2f, 1.2f, tape);
                Line(8f, 0.4f, 22f, 0.4f, 2.1f, 1.7f, steel);
                for (float tooth = 9f; tooth < 22.5f; tooth += 2.2f)
                {
                    Dot(tooth, -2.1f, 0.65f, darkSteel);
                    Dot(tooth + 1.1f, 2.9f, 0.65f, darkSteel);
                }

                Line(9f, 0.4f, 21f, 0.4f, 0.4f, 0.4f, steel.Darkened(0.28f));
                Poly(orange, (-0.5f, -2.6f), (7.5f, -3f), (9f, -1f), (9f, 3.4f), (6f, 4.6f), (0.5f, 4f), (-0.5f, 1.5f));
                Dot(4f, 1f, 1.7f, tape);
                Dot(4f, 1f, 0.7f, steel);
                break;
            case "sledge":
            case "bullsledge":
                Line(-5f, 0f, 18f, 0f, 1.05f, 1.05f, handle);
                Line(19f, -5f, 19f, 5f, 3f, 3f, shape == "bullsledge" ? darkSteel.Darkened(0.15f) : head);
                Line(19f, -6f, 19f, -4.4f, 3.2f, 3.2f, steel);
                Line(19f, 4.4f, 19f, 6f, 3.2f, 3.2f, steel);
                break;
            case "maul":
                // A flat poll on one side and a splitting wedge on the other.
                Line(-5f, 0f, 20f, 0f, 1.05f, 1.05f, wood);
                Poly(darkSteel.Lightened(0.08f), (16f, -4.6f), (22.5f, -4.6f), (22f, 1f), (20.5f, 7.5f), (18.5f, 7.8f), (16.5f, 1f));
                Line(18.7f, 7.6f, 20.4f, 7.4f, 0.55f, 0.55f, steel.Lightened(0.25f));
                break;
            case "warhammer":
                Line(-5f, 0f, 21f, 0f, 1f, 1f, handle);
                Line(10f, 0f, 21f, 0f, 1.15f, 1.15f, darkSteel);
                Line(19f, 0f, 19f, 4.5f, 2f, 2f, darkSteel);
                Line(19f, 4f, 19f, 6.4f, 2.8f, 2.8f, steel);
                Line(19f, 0f, 18f, -4f, 1.4f, 0.8f, steel);
                Line(18f, -4f, 15.5f, -6.5f, 0.8f, 0.25f, steel);
                Line(21f, 0f, 23.5f, 0f, 0.65f, 0.25f, steel);
                break;
            case "impacthammer":
                Line(-5f, 0f, 16f, 0f, 1.15f, 1.15f, handle);
                Line(18.5f, -5.5f, 18.5f, 6f, 3.5f, 3.5f, darkSteel);
                foreach (float band in new[] { -3.8f, 3.4f })
                {
                    Line(18.5f, band, 18.5f, band + 1.2f, 3.8f, 3.8f, yellow);
                }

                Line(18.5f, 6f, 18.5f, 8.4f, 1.7f, 1.7f, steel);
                break;
            case "hedgeshears":
                Line(-3.5f, -3f, 3.5f, -0.6f, 1f, 1f, handle);
                Line(-3.5f, 3f, 3.5f, 0.6f, 1f, 1f, handle);
                Poly(head, (3.5f, -1.4f), (14.5f, -3.4f), (9f, -0.6f), (3.5f, 0.4f));
                Poly(head.Lightened(0.15f), (3.5f, -0.4f), (9f, 0.6f), (14.5f, 3.4f), (3.5f, 1.4f));
                Dot(3.8f, 0f, 1.1f, darkSteel);
                break;
            case "bonesaw":
                Line(-3.5f, 0f, 2f, 0f, 1.2f, 1.2f, handle.Darkened(0.2f));
                Poly(steel, (2f, -1.4f), (14f, -1.2f), (14.5f, 1f), (2f, 2.4f));
                Line(2f, -1.8f, 13.5f, -1.6f, 0.55f, 0.55f, darkSteel);
                for (float tooth = 3.2f; tooth < 14f; tooth += 1.9f)
                {
                    Dot(tooth, 3f - ((tooth - 2f) * 0.11f), 0.8f, darkSteel);
                }

                break;
            case "hatchet":
                Line(-3.5f, 0f, 13.5f, 0f, 1f, 1f, handle);
                Line(11.5f, -2.8f, 11.5f, 0f, 1.5f, 1.5f, darkSteel);
                Poly(steel, (9.5f, 0f), (13.5f, 0f), (14.5f, 5.6f), (8f, 5f));
                break;
            case "tomahawk":
                Line(-3.5f, 0f, 14.5f, 0f, 0.85f, 0.85f, wood);
                Line(9f, 0f, 10.5f, 0f, 1.25f, 1.25f, red);
                Poly(steel, (10.8f, 0f), (13.2f, 0f), (15f, 6f), (12f, 4.6f), (9f, 5.6f));
                Line(12f, 0f, 11f, -5f, 1f, 0.25f, darkSteel);
                break;
            case "mallet":
                Line(-3.5f, 0f, 15f, 0f, 1.05f, 1.05f, wood);
                Line(17.5f, -4.8f, 17.5f, 4.8f, 3.4f, 3.4f, wood.Darkened(0.08f));
                Line(17.5f, -5.6f, 17.5f, -4.4f, 3.1f, 3.1f, wood.Lightened(0.28f));
                Line(17.5f, 4.4f, 17.5f, 5.6f, 3.1f, 3.1f, wood.Lightened(0.28f));
                break;
            case "rollingpin":
                Line(-3.5f, 0f, 2.5f, 0f, 1f, 1f, wood.Darkened(0.2f));
                Line(2.5f, 0f, 16f, 0f, 2.7f, 2.7f, wood.Lightened(0.25f));
                Line(16f, 0f, 20.5f, 0f, 1f, 1f, wood.Darkened(0.2f));
                Dot(20.8f, 0f, 1.5f, wood.Darkened(0.1f));
                break;
            case "cricketbat":
                Line(-3.5f, 0f, 6f, 0f, 1f, 1f, new Color(0.2f, 0.42f, 0.66f));
                Poly(wood.Lightened(0.4f), (5f, -1.2f), (8f, -2.8f), (20.5f, -2.8f), (21.5f, -1.5f), (21.5f, 1.5f), (20.5f, 2.8f), (8f, 2.8f), (5f, 1.2f));
                Line(8f, 0f, 19f, 0f, 0.4f, 0.4f, wood.Lightened(0.1f));
                break;
            case "tonfa":
                Line(-3.5f, 0f, 18f, 0f, 1.35f, 1.35f, tape.Lightened(0.12f));
                Line(2.5f, 0f, 2.5f, -5f, 1.1f, 1.1f, tape.Lightened(0.2f));
                Dot(2.5f, -5.4f, 1.5f, tape.Lightened(0.28f));
                break;
            case "ironmace":
                Line(-3.5f, 0f, 15f, 0f, 1f, 1f, wood.Darkened(0.25f));
                Line(13f, 0f, 21f, 0f, 1.5f, 1.5f, darkSteel);
                Poly(steel.Darkened(0.15f), (14f, -0.8f), (17.5f, -4.4f), (21f, -0.8f), (21f, 0.8f), (17.5f, 4.4f), (14f, 0.8f));
                Line(14.5f, 0f, 20.5f, 0f, 1f, 1f, steel);
                Dot(21.5f, 0f, 1.1f, steel);
                break;
            case "pikepole":
                Line(-8f, 0f, 20f, 0f, 0.95f, 0.95f, handle);
                Line(18f, 0f, 20.5f, 0f, 1.35f, 1.35f, darkSteel);
                Line(20f, 0f, 24.5f, 0f, 0.85f, 0.25f, steel);
                Line(20.5f, 0f, 21.5f, 3.4f, 0.85f, 0.75f, steel);
                Line(21.5f, 3.4f, 18f, 4.6f, 0.75f, 0.25f, steel);
                break;
            case "stunprod":
                Line(-5f, 0f, 2f, 0f, 1.3f, 1.3f, tape);
                Line(2f, 0f, 15.5f, 0f, 1.25f, 1.25f, yellow);
                Line(15.5f, 0f, 17f, 0f, 1.7f, 1.7f, tape);
                Line(17f, -1.6f, 21f, -2f, 0.55f, 0.55f, steel);
                Line(17f, 1.6f, 21f, 2f, 0.55f, 0.55f, steel);
                Dot(21f, 0f, 0.6f, new Color(0.6f, 0.86f, 1f));
                break;
            case "policebaton":
                Line(-4f, 0f, 20f, 0f, 1.25f, 1.25f, tape.Lightened(0.08f));
                Line(2f, 0f, 2f, -4.6f, 1f, 1f, tape.Lightened(0.18f));
                Dot(2f, -5f, 1.35f, tape.Lightened(0.26f));
                break;
            case "screwdriver":
                Line(-3.5f, 0f, 2.5f, 0f, 1.45f, 1.35f, yellow);
                Line(-1.8f, 0f, -0.6f, 0f, 1.5f, 1.5f, tape);
                Line(2.5f, 0f, 11f, 0f, 0.5f, 0.5f, steel);
                Line(10.4f, 0f, 12f, 0f, 0.85f, 0.7f, steel.Darkened(0.2f));
                break;
            case "sap":
                Line(-3.5f, 0f, 5f, 0f, 0.9f, 0.9f, leather.Lightened(0.14f));
                Line(5f, 0f, 9.5f, 0f, 1.5f, 2.7f, leather.Lightened(0.24f));
                Dot(10f, 0f, 2.7f, leather.Lightened(0.24f));
                Line(4.6f, 0f, 5.6f, 0f, 1.4f, 1.4f, cloth.Darkened(0.3f));
                break;
        }
    }

    // A shield stays upright on its arm whichever way the swing points, so it is seen as a tall curved pane and never lies flat like a pan.
    private static void DrawShield(FigureBuffer b, Frame f, Color tint)
    {
        Vector2 centre = f.P(5f);
        Color glass = tint.Lightened(0.15f);
        Color rim = new(0.16f, 0.18f, 0.22f);
        void Pane(Color color, params Vector2[] points)
            => b.LocalPolygon(centre, 0f, f.Scale, points, (s, p) => color);

        Pane(rim, new(-3.5f, -11f), new(1f, -12f), new(4f, -9f), new(4.5f, 9f), new(1.5f, 12f), new(-3f, 11f));
        Pane(glass, new(-2.5f, -10f), new(0.8f, -10.8f), new(2.8f, -8.5f), new(3.2f, 8.6f), new(1f, 10.8f), new(-2.2f, 10f));
        Pane(rim, new(-2.5f, -7f), new(3f, -7f), new(3f, -4f), new(-2.5f, -4f));
        Pane(glass.Lightened(0.55f), new(-1.5f, -2f), new(0f, -2f), new(0f, 7f), new(-1.5f, 7f));
        Pane(new Color(0.92f, 0.92f, 0.9f), new(-2.5f, -6.2f), new(3f, -6.2f), new(3f, -4.8f), new(-2.5f, -4.8f));
    }

    // Bows are held by the forward hand with the string drawn back to the other, the arrow nocked between them.
    private static void DrawBow(FigureBuffer b, Frame f, WeaponLook look, bool compound)
    {
        float scale = f.Scale;
        Vector2 P(float s, float p = 0f) => f.P(s, p);
        Color limb = compound ? new Color(0.27f, 0.31f, 0.38f) : look.Handle ?? wood;
        Color cord = new(0.92f, 0.9f, 0.8f);
        void Line(Vector2 from, Vector2 to, float r0, float r1, Color color)
            => b.Capsule(from, to, r0 * scale, r1 * scale, (t, w) => w > 0.35f ? color.Darkened(0.22f) : color, true, true);
        float reach = compound ? 8f : 9.8f;
        foreach (float side in new[] { -1f, 1f })
        {
            Vector2 tip = P(compound ? 4.5f : 2.5f, side * reach);
            Line(P(8f), P(7.2f, side * reach * 0.5f), 1.15f, 0.95f, limb);
            Line(P(7.2f, side * reach * 0.5f), tip, 0.95f, 0.55f, limb);
            b.Line(tip, P(0f), cord);
            if (compound)
            {
                Line(tip, tip, 1.7f, 1.7f, steel);
                Line(tip, tip, 0.6f, 0.6f, tape);
            }
        }

        if (compound)
        {
            b.Line(P(4.5f, -reach), P(4.5f, reach), gunmetal);
            Line(P(8f, -2.6f), P(8f, 2.6f), 1.35f, 1.35f, tape.Lightened(0.15f));
            Line(P(9.5f, -2.4f), P(9.5f, -2.4f), 0.7f, 0.7f, red);
        }
        else
        {
            Line(P(8f, -1.8f), P(8f, 1.8f), 1.35f, 1.35f, leather.Lightened(0.1f));
        }

        Line(P(0f), P(14f), 0.4f, 0.4f, new Color(0.84f, 0.72f, 0.5f));
        Line(P(13.5f), P(16f), 1.05f, 0.2f, steel);
        Line(P(0.4f), P(2.8f, -2f), 0.45f, 0.45f, red);
        Line(P(0.4f), P(2.8f, 2f), 0.45f, 0.45f, cloth);
    }

    // A forked stick in the forward hand with its rubber drawn back to a leather pouch.
    private static void DrawSling(FigureBuffer b, Frame f)
    {
        float scale = f.Scale;
        Vector2 P(float s, float p = 0f) => f.P(s, p);
        Color band = new(0.72f, 0.24f, 0.18f);
        void Line(Vector2 from, Vector2 to, float r, Color color)
            => b.Capsule(from, to, r * scale, r * scale, (t, w) => w > 0.35f ? color.Darkened(0.22f) : color, true, true);
        Line(P(8.5f, 5.5f), P(8.5f, -1.5f), 1.15f, wood);
        Line(P(8.5f, -1.5f), P(5.5f, -7.5f), 0.95f, wood);
        Line(P(8.5f, -1.5f), P(12f, -7.5f), 0.95f, wood.Darkened(0.12f));
        b.Line(P(5.5f, -7.5f), P(0f, -0.4f), band);
        b.Line(P(12f, -7.5f), P(0f, 0.4f), band.Lightened(0.15f));
        Line(P(0f), P(1.2f), 1.5f, leather);
        Line(P(1.4f), P(1.4f), 1f, steel.Darkened(0.1f));
    }

    // The bench pieces of a bow or sling sit by the hand that holds it, not along a stock it does not have.
    private static void DecorateBow(FigureBuffer b, Frame f, WeaponParts parts)
    {
        float scale = f.Scale;
        Vector2 P(float s, float p = 0f) => f.P(s, p);
        void Line(Vector2 from, Vector2 to, float r, Color color)
            => b.Capsule(from, to, r * scale, r * scale, (t, w) => color, true, true);
        if ((parts & WeaponParts.Reinforced) != 0)
        {
            Color strap = new(0.78f, 0.8f, 0.84f);
            Line(P(6.4f, 2.8f), P(9.4f, 2.8f), 0.7f, strap);
            Line(P(6.4f, -2.8f), P(9.4f, -2.8f), 0.7f, strap);
        }

        if ((parts & WeaponParts.Scope) != 0)
        {
            Line(P(9f, -3.8f), P(11.5f, -3.8f), 1f, polymer);
            Line(P(12f, -3.8f), P(12f, -3.8f), 0.9f, new Color(0.5f, 0.74f, 0.82f));
        }

        if ((parts & WeaponParts.LongMagazine) != 0)
        {
            Line(P(9.5f, 2f), P(9.5f, 8f), 0.8f, leather);
            Line(P(9.5f, 8f), P(9.5f, 9.5f), 1.1f, brass);
        }

        if ((parts & WeaponParts.Fitted) != 0)
        {
            Line(P(8f, 3.8f), P(8f, 3.8f), 0.9f, brass);
        }
    }
}
