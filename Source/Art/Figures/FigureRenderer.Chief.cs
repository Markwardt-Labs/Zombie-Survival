namespace Markwardt.ZombieSurvival;

/// <summary>What the leader of a band of hostile survivors wears over any gang or district gear (see <see cref="FigureLook.Chief"/>): a shaggy fur collar, a spiked iron shoulder plate and a red rag knotted under it, so the strongest of a band is picked out by its outline.</summary>
internal sealed partial class FigureRenderer
{
    private static readonly Color chiefFur = new(0.74f, 0.64f, 0.46f);
    private static readonly Color chiefIron = new(0.48f, 0.5f, 0.56f);
    private static readonly Color chiefRag = new(0.78f, 0.1f, 0.08f);

    private bool Chief => !zombie && look.Chief;

    // The collar lies behind the head, which is drawn after it, and stands out past both shoulders.
    private void DrawChiefCollar(FigureBuffer b, FigureLayout l)
    {
        if (!Chief)
        {
            return;
        }

        float width = spec.ChestR + 3.4f;
        Vector2 c = l.ChestTop + new Vector2(-1f, 2.2f);
        b.Begin();
        b.Ellipse(c.X, c.Y, width, 3.4f, (u, v) => v < -0.35f ? chiefFur.Lightened(0.18f) : ((int)((u + 1f) * 9f) & 1) == 0 ? chiefFur : chiefFur.Shadowed(0.2f));
        for (int i = 0; i < 6; i++)
        {
            // Ragged tufts along the lower edge and up behind the neck.
            float x = c.X - width + 1.2f + (i * ((width * 2f) - 2.4f) / 5f);
            b.Polygon([new Vector2(x - 1.2f, c.Y + 1.4f), new Vector2(x - 0.4f, c.Y + 5f + (i % 2)), new Vector2(x + 1.4f, c.Y + 1.4f)], (_, _) => chiefFur.Shadowed(i % 2 == 0 ? 0.28f : 0.1f));
        }

        b.Polygon([new Vector2(c.X - width + 0.6f, c.Y), new Vector2(c.X - width - 1.4f, c.Y - 4.6f), new Vector2(c.X - width + 3.6f, c.Y - 2f)], (_, _) => chiefFur);
        b.End(0.45f);
    }

    private void DrawChiefPlate(FigureBuffer b, FigureLayout l)
    {
        if (!Chief)
        {
            return;
        }

        // Low and set back on the arm, so nothing of it crosses the face.
        Vector2 s = l.Shoulder + new Vector2(-1.4f, 2f);
        b.Begin();
        b.Polygon([s + new Vector2(-2.6f, 1f), s + new Vector2(0.4f, 1f), s + new Vector2(-0.4f, 9f), s + new Vector2(-1.4f, 7f), s + new Vector2(-3f, 8f)], (_, y) => y % 3 == 0 ? chiefRag.Shadowed(0.25f) : chiefRag);
        b.End(0.35f);
        b.Begin();
        foreach (Vector2 tip in new[] { new Vector2(-7.4f, -3.6f), new Vector2(-5f, -5.2f) })
        {
            Vector2 root = s + new Vector2(tip.X * 0.4f, -1f);
            b.Polygon([root + new Vector2(-1.4f, 1f), s + tip, root + new Vector2(1.4f, -0.6f)], (_, _) => chiefIron.Lightened(0.35f));
        }

        b.Ellipse(s.X, s.Y, 4.4f, 3.4f, (u, v) => v > 0.45f ? chiefIron.Shadowed(0.4f) : v < -0.35f && u < 0.2f ? chiefIron.Lightened(0.3f) : chiefIron);
        b.Stamp(s + new Vector2(-1.6f, 0.2f), chiefIron.Shadowed(0.5f));
        b.Stamp(s + new Vector2(1.6f, 0.2f), chiefIron.Shadowed(0.5f));
        b.End(0.5f);
    }
}
