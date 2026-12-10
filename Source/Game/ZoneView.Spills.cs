namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly Dictionary<int, (Node2D Node, SpillLook Look)> spillNodes = [];

    /// <summary>Gets how many bundles lie on this floor as drawn, for tests and automated runs.</summary>
    public int ShownSpills => spillNodes.Count;

    // The bundles are the view's own decor: they are drawn again from the world's list whenever the view is built, so they never keep it from being dropped.
    internal void ShowSpills(IReadOnlyList<SpillBundle> bundles)
    {
        Dictionary<int, SpillBundle> here = bundles.Where(b => b.Zone == Zone.Id).ToDictionary(b => b.Id);
        foreach ((int id, (Node2D node, SpillLook look)) in spillNodes.ToList())
        {
            if (!here.TryGetValue(id, out SpillBundle? bundle) || SpillState.LookOf(bundle.Items) != look || node.Position != bundle.Position)
            {
                spillNodes.Remove(id);
                built.Remove(node);
                Entities.RemoveChild(node);
                node.QueueFree();
            }
        }

        foreach (SpillBundle bundle in here.Values.Where(b => !spillNodes.ContainsKey(b.Id)))
        {
            SpillLook look = SpillState.LookOf(bundle.Items);
            Node2D node = new() { Position = bundle.Position };
            node.AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(18), Position = new Vector2(0, -1), ZIndex = -1, Modulate = new Color(1, 1, 1, 0.8f) });
            node.AddChild(new Sprite2D { Texture = ArtLibrary.Spill(look), Centered = false, Position = new Vector2(-(SpillArt.Width / 2), 1 - SpillArt.Height) });
            Entities.AddChild(node);
            built.Add(node);
            spillNodes[bundle.Id] = (node, look);
        }
    }
}
