namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules that keep the things floating over a figure apart: the action marker keeps its place, a speech bubble goes above it, and a bubble never leaves the view sideways.</summary>
public static class OverheadStack
{
    /// <summary>The empty space kept between a bubble and the marker under it.</summary>
    public static readonly float Gap = 3f;

    /// <summary>The space kept free between a bubble and the side of the view.</summary>
    public static readonly float Margin = 4f;

    /// <summary>How far past the side of the view a speaker can be and still be heard: their bubble waits at that side.</summary>
    public static readonly float OffscreenReach = 160f;

    /// <summary>Returns whether a speaker at a point is near enough the view for their bubble to show.</summary>
    public static bool Heard(float centre, Rect2 view)
        => centre >= view.Position.X - OffscreenReach && centre <= view.End.X + OffscreenReach;

    /// <summary>Returns how far up a bubble has to move so it no longer overlaps or touches a marker, or zero when they do not meet. Both rectangles are in the same coordinates and the bubble is where it sits before any lift.</summary>
    public static float Lift(Rect2 bubble, Rect2 marker)
    {
        if (marker.Size.X <= 0f || marker.Size.Y <= 0f)
        {
            return 0f;
        }

        bool apartSideways = bubble.End.X + Gap <= marker.Position.X || bubble.Position.X - Gap >= marker.End.X;
        bool apartUp = bubble.End.Y + Gap <= marker.Position.Y || bubble.Position.Y - Gap >= marker.End.Y;
        return apartSideways || apartUp ? 0f : MathF.Ceiling(bubble.End.Y - marker.Position.Y + Gap);
    }

    /// <summary>Returns how far up a bubble has to move so it clears every one of the things in its way (the marker and the older bubbles), moving past one and then checking the others again.</summary>
    public static float Stack(Rect2 bubble, IReadOnlyList<Rect2> obstacles)
    {
        float total = 0f;
        for (int pass = 0; pass <= obstacles.Count; pass++)
        {
            Rect2 raised = new(bubble.Position - new Vector2(0f, total), bubble.Size);
            float step = obstacles.Count == 0 ? 0f : obstacles.Max(o => Lift(raised, o));
            if (step <= 0f)
            {
                break;
            }

            total += step;
        }

        return total;
    }

    /// <summary>Returns how far a bubble of a width centred on a point has to move sideways to lie inside the view with a margin, limited to the part of the bubble that keeps its tail on the speaker. A speaker past the side of the view is not held to that: the bubble comes wholly inside.</summary>
    public static float Shift(float centre, float width, Rect2 view)
    {
        float left = view.Position.X + Margin + (width / 2f);
        float right = view.End.X - Margin - (width / 2f);
        if (left > right)
        {
            return 0f;
        }

        float wanted = Math.Clamp(centre, left, right) - centre;
        if (centre < view.Position.X || centre > view.End.X)
        {
            return MathF.Round(wanted);
        }

        float limit = Math.Max(0f, (width / 2f) - 8f);
        return MathF.Round(Math.Clamp(wanted, -limit, limit));
    }
}
