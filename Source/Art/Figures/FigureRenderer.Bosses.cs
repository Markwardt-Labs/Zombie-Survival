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
    private static readonly Color leather = new(0.42f, 0.28f, 0.16f);
    private static readonly Color tankGreen = new(0.34f, 0.44f, 0.3f);
    private static readonly Color waders = new(0.46f, 0.44f, 0.2f);
    private static readonly Color slicker = new(0.9f, 0.76f, 0.2f);
    private static readonly Color smock = new(0.7f, 0.82f, 0.8f);
    private static readonly Color flame = new(0.7f, 0.88f, 1f);
    private static readonly Color drip = new(0.9f, 0.84f, 0.5f);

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
            case 15:
                b.Capsule(At(0.1f, spec.PelvisR + 2.2f), At(0.78f, spec.ChestR + 2.6f), 2.3f, 2.2f, (t, w) => w < -0.3f ? tankGreen.Lightened(0.22f) : t > 0.9f ? tankGreen.Shadowed(0.3f) : tankGreen);
                b.Stamp(At(0.86f, spec.ChestR + 2.6f), brass);
                b.Capsule(At(0.84f, spec.ChestR + 1.2f), At(0.4f, spec.ChestR * 0.6f), 0.5f, 0.5f, (t, w) => new Color(0.16f, 0.12f, 0.1f));
                break;
            case 16:
                Vector2 creel = At(0.42f, spec.ChestR + 3f);
                b.Ellipse(creel.X, creel.Y, 3.8f, 3.4f, (u, v) => ((int)((u * 6f) + (v * 6f)) & 1) == 0 ? burlap : burlap.Shadowed(0.2f));
                b.Polygon([creel + new Vector2(-1.2f, -2.8f), creel + new Vector2(0.6f, -6.2f), creel + new Vector2(2.4f, -2.8f)], (x, y) => new Color(0.6f, 0.68f, 0.7f));
                break;
            case 17:
                Vector2 foot = At(0.02f, spec.PelvisR + 4.2f);
                Vector2 top = l.Head + (back * (spec.ChestR + 4.2f)) + new Vector2(0f, -spec.HeadRx * 1.5f);
                b.Capsule(foot, top, 0.55f, 0.55f, (t, w) => new Color(0.74f, 0.76f, 0.8f));
                b.Capsule(foot + new Vector2(-3f, 0.6f), foot + new Vector2(3f, 0.6f), 0.5f, 0.5f, (t, w) => new Color(0.6f, 0.62f, 0.66f));
                b.Ellipse(top.X, top.Y + 2.2f, 1.9f, 2.6f, (u, v) => v > 0.1f ? drip : drip.Lightened(0.3f));
                b.Capsule(top + new Vector2(0f, 4.6f), l.ElbowN, 0.3f, 0.3f, (t, w) => new Color(0.85f, 0.9f, 0.92f));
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
            case 15:
                Vector2[] apron = [At(0.96f, spec.ChestR * 0.1f), At(0.94f, spec.ChestR + 1.1f), At(0.06f, spec.PelvisR + 1.2f), At(0.04f, spec.PelvisR * 0.1f)];
                b.Polygon(apron, (x, y) => (x + y) % 6 == 0 ? leather.Lightened(0.18f) : y % 5 == 0 ? leather.Shadowed(0.2f) : leather);
                b.Stamp(At(0.5f, spec.ChestR + 0.8f), new Color(0.2f, 0.14f, 0.1f));
                break;
            case 16:
                Vector2[] overalls = [At(0.9f, spec.ChestR * 0.1f), At(0.88f, spec.ChestR + 1f), At(0.02f, spec.PelvisR + 1.1f), At(0.0f, spec.PelvisR * 0.1f)];
                b.Polygon(overalls, (x, y) => (x + (y * 2)) % 7 == 0 ? waders.Lightened(0.2f) : y % 6 == 0 ? waders.Shadowed(0.3f) : waders);
                b.Capsule(At(0.92f, spec.ChestR * 0.2f), At(0.86f, spec.ChestR + 0.8f), 0.6f, 0.6f, (t, w) => new Color(0.24f, 0.2f, 0.1f));
                break;
            case 17:
                Vector2[] gown = [At(0.98f, spec.ChestR * 0.1f), At(0.96f, spec.ChestR + 1.1f), At(0.12f, spec.PelvisR + 1.5f), At(0.1f, spec.PelvisR * 0.1f)];
                b.Polygon(gown, (x, y) => (x + y) % 8 == 0 ? smock.Lightened(0.2f) : y % 7 == 0 ? smock.Shadowed(0.12f) : smock);
                b.Stamp(At(0.6f, spec.ChestR * 0.7f), new Color(0.5f, 0.2f, 0.18f));
                b.Stamp(At(0.4f, spec.ChestR * 0.4f), new Color(0.55f, 0.36f, 0.18f));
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
            case 15:
                b.Ellipse(c.X, c.Y - (0.4f * hs), 5.7f * hs, 5.2f * hs, (u, v) => v > 0.55f ? default : v < -0.5f ? plate.Lightened(0.22f) : plate.Shadowed(0.1f));
                b.Capsule(W(-0.5f, 0.2f), W(5.2f, 0.2f), 1.1f * hs, 1.1f * hs, (t, w) => new Color(0.08f, 0.1f, 0.12f));
                b.Stamp(W(3.4f, 0.1f), flame.Shadowed(0.4f));
                break;
            case 16:
                b.Ellipse(c.X, c.Y - (1.6f * hs), 5.6f * hs, 3.4f * hs, (u, v) => v < -0.3f ? slicker.Lightened(0.2f) : slicker);
                b.Capsule(W(-4.6f, -2f), W(5.8f, -2.2f), 0.9f * hs, 0.9f * hs, (t, w) => slicker.Shadowed(0.2f));
                break;
            case 17:
                b.Ellipse(c.X, c.Y - (1.6f * hs), 5.3f * hs, 3.4f * hs, (u, v) => v > 0.4f ? default : new Color(0.6f, 0.78f, 0.88f));
                b.Polygon([W(-1f, 1.4f), W(5f, 1.2f), W(5f, 4.4f), W(-1f, 4.6f)], (x, y) => y % 3 == 0 ? new Color(0.78f, 0.9f, 0.94f) : new Color(0.62f, 0.8f, 0.9f));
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
                case 15 when near:
                    Vector2 torch = hand + (dir * 0.8f);
                    b.Capsule(torch, torch + (dir * 3.6f), 0.7f, 0.7f, (t, w) => new Color(0.28f, 0.2f, 0.14f));
                    b.Capsule(torch + (dir * 3.4f), torch + (dir * 5.8f), 0.5f, 0.4f, (t, w) => brass);
                    b.Polygon([torch + (dir * 5.8f) + (side * 0.9f), torch + (dir * 9.2f), torch + (dir * 5.8f) - (side * 0.9f)], (x, y) => flame);
                    b.Stamp(torch + (dir * 6.6f), Colors.White);
                    break;
                case 16 when near:
                    Vector2 grip2 = hand + (dir * 0.4f);
                    Vector2 buttEnd = grip2 - (dir * 7f);
                    Vector2 tipEnd = grip2 + (dir * 15f) + new Vector2(0f, -6f);
                    b.Capsule(buttEnd, tipEnd, 0.6f, 0.5f, (t, w) => new Color(0.5f, 0.38f, 0.22f));
                    b.Capsule(tipEnd, tipEnd + new Vector2(1.6f, -2.6f), 0.4f, 0.4f, (t, w) => new Color(0.7f, 0.72f, 0.76f));
                    b.Capsule(tipEnd + new Vector2(1.6f, -2.6f), tipEnd + new Vector2(-0.6f, -3.6f), 0.35f, 0.35f, (t, w) => new Color(0.7f, 0.72f, 0.76f));
                    break;
                case 17 when !near:
                    b.Capsule(hand, hand + (dir * 1.8f), 0.9f, 0.7f, (t, w) => new Color(0.74f, 0.76f, 0.8f));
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
