namespace Markwardt.ZombieSurvival;

/// <summary>The gear and anatomy of the four kinds of the bosses round, on top of the walker they share a figure with (see <see cref="FigureLook.Mutation"/> 10 to 13): the pitcher's sack of rubble and brick, the bellringer's robe and hand bell, the shroud's plastic sheeting and the gnawer's coat of dust and worn claws. Everything stays above the feet.</summary>
internal sealed partial class FigureRenderer
{
    private static readonly Color burlap = new(0.58f, 0.46f, 0.3f);
    private static readonly Color brickRed = new(0.66f, 0.32f, 0.24f);
    private static readonly Color brass = new(0.86f, 0.68f, 0.24f);
    private static readonly Color robe = new(0.34f, 0.22f, 0.36f);
    private static readonly Color sheeting = new(0.8f, 0.9f, 0.94f);
    private static readonly Color dust = new(0.62f, 0.6f, 0.56f);
    private static readonly Color plate = new(0.5f, 0.52f, 0.58f);

    private bool BossKind => zombie && look.Mutation >= 10;

    // Things on the back: a sack of rubble, the tail of a robe, plastic folds and dust.
    private void DrawBossBack(FigureBuffer b, FigureLayout l)
    {
        if (!BossKind)
        {
            return;
        }

        (_, Vector2 back) = Sides(l);
        Vector2 At(float t, float off) => l.Hip.Lerp(l.ChestTop, t) + (back * off);
        b.Begin();
        switch (look.Mutation)
        {
            case 10:
                b.Capsule(At(0.08f, spec.PelvisR + 2.6f), At(0.8f, spec.ChestR + 3f), 3.6f, 3.2f, (t, w) => ((int)((t * 9f) + (w * 3f)) & 1) == 0 ? burlap : burlap.Shadowed(0.18f));
                for (int i = 0; i < 3; i++)
                {
                    Vector2 chunk = At(0.8f + (i * 0.07f), spec.ChestR + 2.4f + (i % 2));
                    b.Polygon([chunk + new Vector2(-1.6f, 1.4f), chunk + new Vector2(-0.4f, -2.2f), chunk + new Vector2(1.8f, -0.8f), chunk + new Vector2(1.2f, 1.6f)], (x, y) => i == 1 ? brickRed : dust.Lightened(0.1f));
                }

                break;
            case 11:
                Vector2[] tail = [At(0.95f, spec.ChestR + 0.4f), At(1.0f, spec.ChestR + 3f), At(0.45f, spec.ChestR + 4.4f), At(0.04f, spec.PelvisR + 3.6f), At(0.02f, spec.PelvisR + 0.4f)];
                b.Polygon(tail, (x, y) => ((x + (y * 2)) % 6) == 0 ? robe.Lightened(0.12f) : (x + y) % 5 == 0 ? robe.Shadowed(0.2f) : robe);
                break;
            case 12:
                Vector2[] fold = [At(1.0f, spec.ChestR + 0.4f), At(1.05f, spec.ChestR + 3.4f), At(0.5f, spec.ChestR + 4.2f), At(0.05f, spec.PelvisR + 3.4f), At(0.02f, spec.PelvisR + 0.2f)];
                b.Polygon(fold, (x, y) => ((x * 7) + (y * 3)) % 5 < 2 ? default : (x + y) % 4 == 0 ? sheeting.Lightened(0.2f) : sheeting.Shadowed(0.12f));
                break;
        }

        b.End(0.3f);
    }

    // Things on the body: a strap, a rope belt with a bell, wrapped sheeting and a coat of dust.
    private void DrawBossBody(FigureBuffer b, FigureLayout l)
    {
        if (!BossKind)
        {
            return;
        }

        (Vector2 front, _) = Sides(l);
        Vector2 At(float t, float off) => l.Hip.Lerp(l.ChestTop, t) + (front * off);
        b.Begin();
        switch (look.Mutation)
        {
            case 10:
                b.Capsule(At(0.98f, spec.ChestR * 0.3f), At(0.15f, spec.ChestR * 0.95f), 0.9f, 0.9f, (t, w) => new Color(0.3f, 0.22f, 0.14f));
                break;
            case 11:
                b.Capsule(At(0.22f, spec.PelvisR * 0.2f), At(0.2f, spec.PelvisR + 0.2f), 1f, 1f, (t, w) => ((int)(t * 6f) & 1) == 0 ? new Color(0.62f, 0.52f, 0.34f) : new Color(0.4f, 0.32f, 0.2f));
                Vector2 bell = At(0.14f, spec.PelvisR + 0.6f);
                b.Capsule(bell, bell + new Vector2(0.4f, 3.4f), 1.1f, 2.3f, (t, w) => w < -0.2f ? brass.Lightened(0.25f) : t > 0.8f ? brass.Shadowed(0.35f) : brass);
                b.Stamp(bell + new Vector2(0.4f, 3.9f), new Color(0.22f, 0.15f, 0.08f));
                break;
            case 12:
                Vector2[] wrap = [At(1.02f, spec.ChestR * 0.1f), At(0.98f, spec.ChestR + 0.9f), At(0.14f, spec.PelvisR + 1.1f), At(0.1f, spec.PelvisR * 0.1f)];
                b.Polygon(wrap, (x, y) => (x + (y * 3)) % 4 == 0 ? default : ((x * 5) + y) % 9 == 0 ? sheeting.Lightened(0.3f) : ((x + y) & 3) == 1 ? sheeting.Shadowed(0.1f) : sheeting);
                b.Capsule(At(0.8f, spec.ChestR * 0.1f), At(0.24f, spec.ChestR + 0.8f), 0.7f, 0.7f, (t, w) => new Color(0.75f, 0.74f, 0.7f));
                break;
            case 14:
                Vector2[] slab = [At(1.0f, spec.ChestR * 0.1f), At(0.98f, spec.ChestR + 1.2f), At(0.3f, spec.ChestR + 1.4f), At(0.28f, spec.ChestR * 0.1f)];
                b.Polygon(slab, (x, y) => (x + y) % 7 == 0 ? plate.Lightened(0.25f) : y % 6 == 0 ? plate.Shadowed(0.4f) : plate);
                foreach (float t in new[] { 0.9f, 0.64f, 0.4f })
                {
                    b.Stamp(At(t, spec.ChestR + 0.6f), new Color(0.2f, 0.2f, 0.22f));
                }

                break;
            case 13:
                foreach ((float t, float off, float r) in new[] { (0.8f, 0.5f, 2.6f), (0.46f, 0.7f, 3.2f), (0.2f, 0.4f, 2.4f) })
                {
                    Vector2 c = At(t, spec.ChestR * off);
                    b.Ellipse(c.X, c.Y, r, r * 0.9f, (u, v) => ((int)((u * 7f) + (v * 5f)) & 1) == 0 ? dust : dust.Lightened(0.14f));
                }

                break;
        }

        b.End(0.26f);
    }

    // Parts on and around the head: a cowl and a neck cord, a wrapped head and worn teeth.
    private void DrawBossHead(FigureBuffer b, FigurePose pose, FigureLayout l)
    {
        if (!BossKind)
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
            case 10:
                b.Capsule(W(-3.4f, -3.4f), W(3.2f, -3.8f), 1.2f * hs, 1.2f * hs, (t, w) => new Color(0.88f, 0.84f, 0.74f));
                break;
            case 11:
                Vector2 hood = W(-1f, -1.2f);
                b.Ellipse(hood.X, hood.Y, 6f * hs, 5.8f * hs, (u, v) =>
                {
                    Vector2 p = hood + new Vector2(u * 6f * hs, v * 5.8f * hs);
                    Vector2 local = (p - c).Rotated(-tilt) / hs;
                    bool face = Sq((local.X - 1.4f) / 3.4f) + Sq((local.Y - 1.4f) / 3.5f) <= 1f;
                    return face ? default : v < -0.4f ? robe.Lightened(0.12f) : robe;
                });
                b.Stamp(W(-0.4f, 5.4f), brass);
                break;
            case 12:
                b.Ellipse(c.X, c.Y, 5.3f * hs, 5.2f * hs, (u, v) => ((int)((u * 6f) + (v * 9f)) % 4 == 0) ? default : u * u + v * v > 0.7f ? sheeting.Shadowed(0.14f) : v < -0.35f ? sheeting.Lightened(0.25f) : sheeting);
                b.Capsule(W(-1.2f, 2.8f), W(3.2f, 3.6f), 0.5f, 0.5f, (t, w) => new Color(0.78f, 0.78f, 0.74f));
                break;
            case 14:
                b.Ellipse(c.X, c.Y - (1f * hs), 5.6f * hs, 4.4f * hs, (u, v) => v > 0.35f ? default : v < -0.5f ? plate.Lightened(0.2f) : plate);
                b.Capsule(W(-4f, 0.6f), W(5f, 0.6f), 0.7f * hs, 0.7f * hs, (t, w) => new Color(0.18f, 0.18f, 0.2f));
                break;
            case 13:
                b.Ellipse(W(-1.8f, -3f).X, W(-1.8f, -3f).Y, 4.2f * hs, 2.4f * hs, (u, v) => ((int)((u * 8f) + (v * 6f)) & 1) == 0 ? dust : dust.Lightened(0.16f));
                b.Polygon([W(2.2f, 3.4f), W(2.6f, 5.2f), W(3.4f, 3.6f)], (x, y) => bone);
                b.Polygon([W(0.8f, 3.6f), W(1.2f, 5.4f), W(1.9f, 3.7f)], (x, y) => bone.Shadowed(0.1f));
                break;
        }

        b.End(0.26f);
    }

    // Parts on the arms: a brick in the hand, the hand bell, folds of plastic and long dust grey claws.
    private void DrawBossArms(FigureBuffer b, FigureLayout l)
    {
        if (!BossKind)
        {
            return;
        }

        b.Begin();
        bool near = true;
        foreach ((Vector2 hand, Vector2 elbow) in new[] { (l.HandF, l.ElbowF), (l.HandN, l.ElbowN) })
        {
            Vector2 dir = (hand - elbow).Normalized();
            Vector2 side = new(-dir.Y, dir.X);
            switch (look.Mutation)
            {
                case 10 when near:
                    Vector2 held = hand + (dir * 1.4f);
                    b.Polygon([held + (side * 2.2f) - (dir * 2f), held + (side * 2.2f) + (dir * 2.6f), held - (side * 2.2f) + (dir * 2.6f), held - (side * 2.2f) - (dir * 2f)], (x, y) => (x + y) % 5 == 0 ? brickRed.Lightened(0.2f) : brickRed);
                    break;
                case 10:
                    b.Capsule(elbow.Lerp(hand, 0.2f), elbow.Lerp(hand, 0.7f), 1.9f, 1.7f, (t, w) => new Color(0.88f, 0.84f, 0.74f));
                    break;
                case 11 when near:
                    Vector2 grip = hand + (dir * 0.6f);
                    b.Capsule(grip, grip + (dir * 2.4f), 0.5f, 0.5f, (t, w) => new Color(0.3f, 0.2f, 0.12f));
                    b.Capsule(grip + (dir * 2.2f), grip + (dir * 5.6f), 1.1f, 2.4f, (t, w) => w < -0.2f ? brass.Lightened(0.25f) : t > 0.85f ? brass.Shadowed(0.35f) : brass);
                    break;
                case 12:
                    b.Capsule(elbow, hand, 1.8f, 1.5f, (t, w) => ((int)(t * 8f) & 1) == 0 ? sheeting : sheeting.Shadowed(0.14f));
                    break;
                case 14:
                    b.Capsule(elbow.Lerp(hand, 0.1f), elbow.Lerp(hand, 0.75f), 2.6f, 2.3f, (t, w) => w < -0.2f ? plate.Lightened(0.2f) : plate.Shadowed(0.1f));
                    break;
                case 13:
                    Vector2 start = hand + (dir * 1.2f);
                    for (int i = -1; i <= 1; i++)
                    {
                        b.Line(start + (side * i * 1.2f), start + (dir * 7.2f) + (side * i * 1.8f), dust.Lightened(0.2f));
                    }

                    break;
            }

            near = false;
        }

        b.End(0.25f);
    }
}
