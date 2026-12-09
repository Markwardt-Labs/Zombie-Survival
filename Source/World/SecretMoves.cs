namespace Markwardt.ZombieSurvival;

/// <summary>The pure rule of how the furniture that hid a stash stands once the stash was found: it is slid aside along the floor and leaves a dark gap where it stood.</summary>
public static class SecretMoves
{
    /// <summary>Returns how far the hiding piece slides (right) and the rectangle of the dark gap it uncovers, relative to the top left of its picture.</summary>
    public static (Vector2 Shift, Rect2 Gap) Move(SecretKind kind, Vector2 size)
    {
        float fraction = kind is SecretKind.Rug or SecretKind.Hatch ? 0.4f : 0.22f;
        float dx = MathF.Round(Math.Clamp(size.X * fraction, 5f, 16f));
        float height = MathF.Round(size.Y * (kind is SecretKind.Rug or SecretKind.Hatch ? 0.7f : 0.92f));
        return (new Vector2(dx, 0f), new Rect2(0f, size.Y - height, dx + 1f, height));
    }
}
