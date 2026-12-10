namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    /// <summary>Returns what is near a spot and could be hidden by the cover standing there, for automated runs.</summary>
    public string DebugWatched(Vector2 spot)
    {
        covers.Clear();
        watched.Clear();
        Gather(Entities, spot, spot.X);
        return string.Join("; ", watched.Where(w => Math.Abs(w.Foot.X - spot.X) < 90f && w.Foot.Y < spot.Y).Select(w => $"{w.Kind} {w.Foot} {w.Box}"));
    }

    /// <summary>Returns the share of a box standing at a foot that the covers of this view hide, for automated runs. With solid only, a cover that is see-through counts for nothing.</summary>
    public float DebugHidden(Rect2 box, Vector2 foot, bool solidOnly)
    {
        covers.Clear();
        watched.Clear();
        Gather(Entities, foot, foot.X);
        List<Cover> list = [.. covers.Where(c => c.Node.Position.DistanceTo(foot) >= 9f && (!solidOnly || !fades.TryGetValue(c.Node, out FadeState? fade) || fade.Factor > 0.8f))];
        return OcclusionRules.Covered(box, foot.Y, list, new bool[list.Count]);
    }
}
