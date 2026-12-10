namespace Markwardt.ZombieSurvival;

/// <summary>The medals in the glass case of the base, drawn over its painted felt: a ribbon and a disc of its own metal and shape for each feat earned, and a cup on top for every dozen.</summary>
public sealed partial class MedalCaseNode : Node2D
{
    private static readonly Color[] metals =
    [
        new(0.95f, 0.76f, 0.28f), new(0.8f, 0.84f, 0.9f), new(0.82f, 0.52f, 0.3f), new(0.35f, 0.8f, 0.76f),
        new(0.92f, 0.36f, 0.34f), new(0.72f, 0.5f, 0.92f), new(0.5f, 0.8f, 0.4f), new(0.45f, 0.65f, 0.95f),
    ];

    private static readonly Color[] ribbons =
    [
        new(0.2f, 0.34f, 0.72f), new(0.82f, 0.82f, 0.78f), new(0.2f, 0.52f, 0.34f), new(0.68f, 0.16f, 0.18f), new(0.82f, 0.6f, 0.16f), new(0.42f, 0.22f, 0.56f),
    ];

    private IReadOnlyList<string> hung = [];

    private int cups;

    private int earned = -1;

    /// <summary>Gets how many medals hang in the case.</summary>
    public int Medals => hung.Count;

    /// <summary>Sets the feats earned and redraws when their number changed; feats are only ever added.</summary>
    public void Show(IReadOnlySet<string> feats)
    {
        if (feats.Count == earned)
        {
            return;
        }

        earned = feats.Count;
        hung = MedalRules.Hung(feats);
        cups = MedalRules.Cups(feats.Count);
        QueueRedraw();
    }

    public override void _Draw()
    {
        for (int i = 0; i < hung.Count; i++)
        {
            DrawMedal(MedalRules.Slot(i), AchievementIcons.Spec(hung[i]));
        }

        // The glass catches the light across one corner, over whatever hangs behind it.
        DrawLine(new Vector2(5, 20), new Vector2(19, 4), new Color(1f, 1f, 1f, 0.16f), 2f);
        DrawLine(new Vector2(9, 24), new Vector2(27, 4), new Color(1f, 1f, 1f, 0.09f), 1f);
        for (int i = 0; i < cups; i++)
        {
            DrawCup(new Vector2(3 + (i * 11), -9));
        }
    }

    private void DrawMedal(Vector2I at, AchievementIcon icon)
    {
        Color ribbon = ribbons[icon.Motif % ribbons.Length];
        Color metal = metals[icon.Tint % metals.Length];
        Color dark = metal.Darkened(0.4f);
        float x = at.X;
        float y = at.Y;
        DrawRect(new Rect2(x + 1, y, 5, 3), ribbon);
        DrawRect(new Rect2(x + 3, y, 1, 3), ribbons[(icon.Motif + 1) % ribbons.Length].Lightened(0.25f));
        switch (icon.Frame % 3)
        {
            case 0:
                // A round medal.
                DrawRect(new Rect2(x + 1, y + 3, 5, 7), dark);
                DrawRect(new Rect2(x, y + 4, 7, 5), dark);
                DrawRect(new Rect2(x + 1, y + 4, 5, 5), metal);
                break;
            case 1:
                // A cross.
                DrawRect(new Rect2(x + 2, y + 3, 3, 7), metal);
                DrawRect(new Rect2(x, y + 5, 7, 3), metal);
                DrawRect(new Rect2(x + 2, y + 9, 3, 1), dark);
                break;
            default:
                // A shield.
                DrawRect(new Rect2(x + 1, y + 3, 5, 4), metal);
                DrawRect(new Rect2(x + 2, y + 7, 3, 2), metal);
                DrawRect(new Rect2(x + 3, y + 9, 1, 1), dark);
                DrawRect(new Rect2(x + 5, y + 3, 1, 4), dark);
                break;
        }

        DrawRect(new Rect2(x + 3, y + 6, 1, 1), dark);
        DrawRect(new Rect2(x + 2, y + 4, 1, 1), metal.Lightened(0.55f));
    }

    private void DrawCup(Vector2 at)
    {
        Color gold = metals[0];
        DrawRect(new Rect2(at.X, at.Y, 7, 4), gold);
        DrawRect(new Rect2(at.X + 1, at.Y + 4, 5, 1), gold.Darkened(0.2f));
        DrawRect(new Rect2(at.X + 3, at.Y + 5, 1, 2), gold.Darkened(0.3f));
        DrawRect(new Rect2(at.X + 1, at.Y + 7, 5, 2), gold.Darkened(0.45f));
        DrawRect(new Rect2(at.X - 1, at.Y + 1, 1, 2), gold.Darkened(0.15f));
        DrawRect(new Rect2(at.X + 7, at.Y + 1, 1, 2), gold.Darkened(0.15f));
        DrawRect(new Rect2(at.X + 1, at.Y, 1, 3), gold.Lightened(0.5f));
    }
}
