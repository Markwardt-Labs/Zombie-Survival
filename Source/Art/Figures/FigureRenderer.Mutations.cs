namespace Markwardt.ZombieSurvival;

/// <summary>The anatomy and gear that set the special zombie kinds apart from the ordinary figures they are built on (see <see cref="FigureLook.Mutation"/>): acid sacs, a gas tank, bone blades, a coat of slime, a hood, a torn open belly, spiked plates, a vocal sac and spines. Everything stays above the feet, so anchoring is unchanged.</summary>
internal sealed partial class FigureRenderer
{
    private static readonly Color bone = new(0.86f, 0.82f, 0.68f);
    private static readonly Color boneDark = new(0.58f, 0.52f, 0.4f);
    private static readonly Color acid = new(0.56f, 0.9f, 0.24f);
    private static readonly Color acidDark = new(0.26f, 0.5f, 0.14f);
    private static readonly Color slime = new(0.42f, 0.6f, 0.24f);
    private static readonly Color tankRed = new(0.7f, 0.18f, 0.14f);
    private static readonly Color spikeIron = new(0.46f, 0.48f, 0.54f);

    private bool Mutated => zombie && look.Mutation != 0;

    private (Vector2 Front, Vector2 Back) Sides(FigureLayout l)
    {
        Vector2 up = (l.ChestTop - l.Hip).Normalized();
        Vector2 front = new(-up.Y, up.X);
        return (front, -front);
    }

    // Things on the back: a gas tank, a hanging cloak and a ridge of spines.
    private void DrawMutationBack(FigureBuffer b, FigureLayout l)
    {
        if (!Mutated)
        {
            return;
        }

        (_, Vector2 back) = Sides(l);
        Vector2 At(float t, float off) => l.Hip.Lerp(l.ChestTop, t) + (back * off);
        b.Begin();
        switch (look.Mutation)
        {
            case 2:
                b.Capsule(At(0.1f, spec.PelvisR + 2.4f), At(0.8f, spec.ChestR + 2.6f), 2.7f, 2.7f, (t, w) => t > 0.84f ? spikeIron : t > 0.5f && t < 0.58f ? tankRed.Shadowed(0.45f) : w > 0.5f ? tankRed.Lightened(0.22f) : w < -0.5f ? tankRed.Shadowed(0.25f) : tankRed);
                b.Capsule(At(0.84f, spec.ChestR + 2.6f), At(1.0f, spec.ChestR + 2.4f), 1.1f, 1.1f, (t, w) => spikeIron.Lightened(0.15f));
                b.Capsule(At(1.0f, spec.ChestR + 2.4f), At(0.9f, spec.ChestR - 0.6f), 0.55f, 0.55f, (t, w) => new Color(0.16f, 0.16f, 0.18f));
                break;
            case 5:
                Color cloth = new Color(0.2f, 0.22f, 0.2f).Mixed(dirt, 0.2f);
                Vector2[] cape = [At(0.98f, spec.ChestR + 0.6f), At(1.05f, spec.ChestR + 3.2f), At(0.55f, spec.ChestR + 4.6f), At(0.12f, spec.PelvisR + 3.8f), At(0.04f, spec.PelvisR + 0.6f)];
                b.Polygon(cape, (x, y) => ((x * 3) + (y * 5)) % 7 == 0 ? cloth.Lightened(0.1f) : (x + y) % 5 == 0 ? cloth.Shadowed(0.2f) : cloth);
                break;
            case 7:
                for (int i = 0; i < 3; i++)
                {
                    Vector2 root = At(0.35f + (i * 0.25f), spec.ChestR + 0.6f);
                    Vector2 tip = root + (back * 5f) + new Vector2(0f, -1.5f - i);
                    b.Polygon([root + new Vector2(0f, -1.6f), tip, root + new Vector2(0f, 1.6f)], (x, y) => spikeIron.Lightened(0.1f));
                }

                break;
            case 9:
                for (int i = 0; i < 5; i++)
                {
                    float t = 0.12f + (i * 0.19f);
                    Vector2 root = At(t, spec.ChestR + 0.2f);
                    Vector2 tip = At(t + 0.1f, spec.ChestR + 4.6f - (i % 2));
                    Vector2 side = (tip - root).Rotated(1.57f).Normalized() * 1.3f;
                    b.Polygon([root + side, tip, root - side], (x, y) => ((x + y) & 1) == 0 ? bone : boneDark);
                }

                break;
        }

        b.End(0.3f);
    }

    // Things on the body: sacs, charges, slime, an open belly and plates.
    private void DrawMutationBody(FigureBuffer b, FigureLayout l)
    {
        if (!Mutated)
        {
            return;
        }

        (Vector2 front, _) = Sides(l);
        Vector2 At(float t, float off) => l.Hip.Lerp(l.ChestTop, t) + (front * off);
        b.Begin();
        switch (look.Mutation)
        {
            case 1:
                foreach ((float t, float off, float r) in new[] { (0.72f, 0.5f, 3f), (0.38f, 0.7f, 2.4f), (1.02f, 0.2f, 2f) })
                {
                    Vector2 c = At(t, spec.ChestR * off);
                    b.Ellipse(c.X, c.Y, r, r * 1.15f, (u, v) => u * u + v * v < 0.1f ? new Color(0.94f, 1f, 0.6f) : v < -0.2f && u < 0.2f ? acid.Lightened(0.2f) : u + v > 0.6f ? acidDark : acid);
                }

                break;
            case 2:
                Vector2 from = At(0.98f, spec.ChestR * 0.5f);
                Vector2 to = At(0.22f, spec.ChestR * 0.95f);
                b.Capsule(from, to, 0.9f, 0.9f, (t, w) => new Color(0.36f, 0.26f, 0.16f));
                for (int i = 0; i < 4; i++)
                {
                    Vector2 stick = from.Lerp(to, 0.15f + (i * 0.22f));
                    b.Capsule(stick, stick + new Vector2(1.2f, 3.2f), 1.1f, 1.1f, (t, w) => t > 0.8f ? new Color(0.92f, 0.9f, 0.7f) : tankRed.Lightened(0.1f));
                }

                break;
            case 4:
                foreach ((float t, float off, float rx, float ry) in new[] { (0.85f, 0.4f, 3.6f, 3f), (0.5f, 0.8f, 3f, 4f), (0.18f, 0.5f, 3.4f, 2.6f) })
                {
                    Vector2 c = At(t, spec.ChestR * off);
                    b.Ellipse(c.X, c.Y, rx, ry, (u, v) => v < -0.35f && u < 0f ? slime.Lightened(0.28f) : u + v > 0.7f ? slime.Shadowed(0.3f) : slime);
                    b.Capsule(c + new Vector2(0f, ry - 1f), c + new Vector2(0.4f, ry + 2.4f + (t * 2f)), 0.9f, 0.5f, (tt, w) => slime.Shadowed(0.1f));
                }

                break;
            case 6:
                Vector2 hole = At(0.4f, spec.ChestR * 0.55f);
                b.Ellipse(hole.X, hole.Y, 4.6f, 5.6f, (u, v) => MathF.Abs(MathF.Sin((v + 1f) * 3.2f)) > 0.8f && u > -0.7f ? bone : u * u + v * v < 0.35f ? bloodDark : blood);
                b.Capsule(hole + new Vector2(1f, 3f), hole + new Vector2(2.6f, 7.4f), 1.1f, 1.4f, (t, w) => flesh.Mixed(blood, t * 0.4f));
                break;
            case 7:
                Vector2 chain = At(0.98f, spec.ChestR * 0.2f);
                Vector2 chainEnd = At(0.25f, spec.ChestR * 0.95f);
                b.Capsule(chain, chainEnd, 1.0f, 1.0f, (t, w) => ((int)(t * 14f) & 1) == 0 ? spikeIron : spikeIron.Shadowed(0.35f));
                for (int i = 0; i < 3; i++)
                {
                    Vector2 stud = At(0.8f - (i * 0.2f), spec.ChestR * 0.9f);
                    b.Polygon([stud + new Vector2(0f, -1.2f), stud + new Vector2(3.2f, 0f), stud + new Vector2(0f, 1.2f)], (x, y) => spikeIron.Lightened(0.2f));
                }

                break;
        }

        b.End(0.28f);
    }

    // Parts on and around the head: drool, a hood, a throat sac, tusks and ears.
    private void DrawMutationHead(FigureBuffer b, FigurePose pose, FigureLayout l)
    {
        if (!Mutated)
        {
            return;
        }

        float tilt = HeadTiltOf(pose);
        Vector2 c = l.Head;
        float hs = spec.HeadRx / 4.5f;
        Vector2 W(float u, float v) => c + new Vector2(u * hs, v * hs).Rotated(tilt);
        b.Begin();
        switch (look.Mutation)
        {
            case 1:
                b.Capsule(W(1.6f, 4.6f), W(1.8f, 7.6f), 0.7f, 0.4f, (t, w) => acid.Lightened(0.1f));
                b.Ellipse(W(3.2f, 0.6f).X, W(3.2f, 0.6f).Y, 1.6f, 1.6f, (u, v) => u < 0f && v < 0f ? acid.Lightened(0.3f) : acid);
                break;
            case 2:
                b.Capsule(W(-1.4f, -0.2f), W(1.4f, 0.2f), 3.9f * hs, 3.9f * hs, (t, w) => w < -0.2f ? new Color(0.78f, 0.74f, 0.64f) : new Color(0.26f, 0.28f, 0.3f));
                b.Capsule(W(-2.2f, 1.2f), W(2.2f, 1.2f), 1f, 1f, (t, w) => new Color(0.1f, 0.1f, 0.12f));
                break;
            case 3:
                b.Polygon([W(2.2f, 3.4f), W(3.4f, 1.1f), W(3.6f, 3.6f)], (x, y) => bone);
                b.Polygon([W(0.2f, 3.6f), W(0.8f, 1.8f), W(1.4f, 3.6f)], (x, y) => bone.Shadowed(0.1f));
                break;
            case 4:
                b.Ellipse(W(-1f, -4f).X, W(-1f, -4f).Y, 4f * hs, 2f * hs, (u, v) => v < -0.3f ? slime.Lightened(0.25f) : slime);
                b.Capsule(W(-3f, -2.5f), W(-3.4f, 2.6f), 0.9f, 0.5f, (t, w) => slime.Shadowed(0.1f));
                break;
            case 5:
                Color cloth = new Color(0.2f, 0.22f, 0.2f).Mixed(dirt, 0.2f);
                Vector2 hc = W(-1.2f, -1.4f);
                b.Ellipse(hc.X, hc.Y, 6.4f * hs, 6.2f * hs, (u, v) =>
                {
                    Vector2 p = hc + new Vector2(u * 6.4f * hs, v * 6.2f * hs);
                    Vector2 local = (p - c).Rotated(-tilt) / hs;
                    bool face = Sq((local.X - 1.2f) / 3.5f) + Sq((local.Y - 1.6f) / 3.7f) <= 1f;
                    return face ? default : v < -0.4f ? cloth.Lightened(0.08f) : cloth;
                });
                b.Capsule(W(-5f, 1f), W(-6.4f, 6f), 2.6f, 2.2f, (t, w) => cloth.Shadowed(0.1f));
                break;
            case 6:
                b.Ellipse(W(1f, -3.2f).X, W(1f, -3.2f).Y, 1.9f, 1.7f, (u, v) => u * u + v * v < 0.2f ? boilPus : boilGreen);
                b.Ellipse(W(3.4f, 2.4f).X, W(3.4f, 2.4f).Y, 1.4f, 1.3f, (u, v) => boilPus.Mixed(boilGreen, 0.3f));
                break;
            case 7:
                for (int i = 0; i < 3; i++)
                {
                    Vector2 root = W(-2f + (i * 2.3f), -4.4f);
                    b.Polygon([root + new Vector2(-1.1f, 1f), root + new Vector2(0.4f, -3.4f), root + new Vector2(1.1f, 1f)], (x, y) => spikeIron.Lightened(0.15f));
                }

                break;
            case 8:
                Vector2 sac = W(0.4f, 5.4f);
                b.Ellipse(sac.X, sac.Y, 5.4f * hs, 3.8f * hs, (u, v) => u * u + v * v < 0.15f ? new Color(0.9f, 0.7f, 0.82f) : MathF.Abs(u * 3f) % 1f < 0.18f ? new Color(0.5f, 0.32f, 0.5f) : v < -0.3f ? new Color(0.86f, 0.74f, 0.86f) : new Color(0.7f, 0.56f, 0.72f));
                b.Polygon([W(-3.4f, -1.2f), W(-5.4f, -4.6f), W(-2.4f, -3f)], (x, y) => boneDark);
                break;
            case 9:
                b.Polygon([W(-1.8f, -3.6f), W(-1.2f, -7.4f), W(0.2f, -3.8f)], (x, y) => boneDark);
                b.Polygon([W(0.6f, -3.9f), W(1.8f, -7f), W(2.4f, -3.4f)], (x, y) => bone.Shadowed(0.1f));
                break;
        }

        b.End(0.28f);
    }

    // Parts on the arms: bone blades, claws and dripping slime.
    private void DrawMutationArms(FigureBuffer b, FigureLayout l)
    {
        if (!Mutated || look.Mutation is not (3 or 4 or 9 or 5 or 7))
        {
            return;
        }

        b.Begin();
        foreach ((Vector2 hand, Vector2 elbow) in new[] { (l.HandF, l.ElbowF), (l.HandN, l.ElbowN) })
        {
            Vector2 dir = (hand - elbow).Normalized();
            Vector2 side = new(-dir.Y, dir.X);
            switch (look.Mutation)
            {
                case 3:
                    b.Capsule(elbow.Lerp(hand, 0.3f) + (side * 1.8f), hand + (dir * 8.4f) + (side * 0.8f), 2.1f, 0.3f, (t, w) => t > 0.85f ? blood.Lightened(0.2f) : w > 0.3f ? bone.Lightened(0.12f) : bone.Shadowed(0.1f));
                    Vector2 tip = hand + (dir * 8.4f) + (side * 0.8f);
                    b.Stamp(tip, blood);
                    break;
                case 4:
                    b.Capsule(elbow.Lerp(hand, 0.55f) + (side * 0.8f), elbow.Lerp(hand, 0.55f) + (side * 0.8f) + new Vector2(0f, 3.6f), 0.9f, 0.5f, (t, w) => slime);
                    b.Capsule(hand, hand + new Vector2(0.4f, 4.4f), 1.1f, 0.5f, (t, w) => slime.Shadowed(0.1f));
                    break;
                case 5:
                    Vector2 knuckle = hand + (dir * 0.8f);
                    for (int i = -1; i <= 1; i++)
                    {
                        b.Line(knuckle + (side * i * 0.8f), knuckle + (dir * 4.8f) + (side * i * 1.1f), boneDark.Lightened(0.1f));
                    }

                    break;
                case 7:
                    Vector2 cuff = elbow.Lerp(hand, 0.8f);
                    b.Capsule(cuff - (dir * 1f), cuff + (dir * 1.4f), 2.4f, 2.4f, (t, w) => spikeIron);
                    b.Polygon([cuff + (side * 2f), cuff + (side * 5f) + (dir * 0.6f), cuff + (dir * 1.4f) + (side * 2f)], (x, y) => spikeIron.Lightened(0.2f));
                    break;
                default:
                    Vector2 start = hand + (dir * 1.2f);
                    for (int i = -1; i <= 1; i++)
                    {
                        b.Line(start + (side * i * 1.1f), start + (dir * 5.8f) + (side * i * 1.5f), bone);
                    }

                    break;
            }
        }

        b.End(0.25f);
    }
}
