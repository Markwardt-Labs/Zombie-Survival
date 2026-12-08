namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly Dictionary<string, Node2D> hideTells = [];

    /// <summary>Gets how many hiding places show that someone is inside right now.</summary>
    public int HideTellCount
        => hideTells.Count(t => IsInstanceValid(t.Value) && !t.Value.IsQueuedForDeletion());

    /// <summary>Shows the tell of every hiding place that has someone inside, given where the hidden players stand, and takes the tell away from the places that were left. A hiding place nobody is in shows nothing, so an empty one never differs from any other.</summary>
    public void ShowHideTells(IReadOnlyList<Vector2> hiders)
    {
        HashSet<string> wanted = [];
        foreach (Vector2 at in hiders)
        {
            if (ShelterAt(at) is { } found)
            {
                wanted.Add(found.Key);
                if (!hideTells.TryGetValue(found.Key, out Node2D? node) || !IsInstanceValid(node) || node.IsQueuedForDeletion())
                {
                    hideTells[found.Key] = BuildHideTell(found);
                }
            }
        }

        foreach (string key in hideTells.Keys.Where(k => !wanted.Contains(k)).ToList())
        {
            if (IsInstanceValid(hideTells[key]))
            {
                hideTells[key].QueueFree();
            }

            hideTells.Remove(key);
        }
    }

    private (string Key, string Id, Texture2D Texture, Node2D? Holder, Vector2 Foot, bool Flip)? ShelterAt(Vector2 at)
    {
        if (Zone.IsRoom)
        {
            foreach (PlacedProp prop in Zone.Props)
            {
                if (!prop.Def.Shelter || Zone.Containers.Any(c => c.PropIndex == prop.Index) || !propHolders.TryGetValue(prop.Index, out Node2D? holder))
                {
                    continue;
                }

                Vector2 use = prop.UsePoint;
                if (Math.Abs(use.X - at.X) <= (prop.Def.Width / 2f) + 8f && Math.Abs(use.Y - at.Y) <= 16f)
                {
                    return ($"r{prop.Index}", prop.Def.Id, ArtLibrary.Prop(prop.Def, prop.Seed), holder, Vector2.Zero, prop.Flip && prop.Def.Placement != PropPlacement.Wall);
                }
            }

            return null;
        }

        foreach (StreetProp prop in Zone.StreetProps)
        {
            if (!Shelters.IsStreet(prop.Id))
            {
                continue;
            }

            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            if (Math.Abs(prop.Position.X - at.X) <= (def.FootWidth / 2f) + 12f && Math.Abs(prop.Position.Y + 10f - at.Y) <= 22f)
            {
                return ($"s{(int)prop.Position.X}", prop.Id, ArtLibrary.StreetProp(prop.Id, prop.Seed), null, prop.Position, prop.Flip);
            }
        }

        return null;
    }

    // The tell is a transparent overlay the size of the prop: a door ajar, a lid propped, a blanket with a lump or a car door off its latch. It trembles by a pixel now and then, slowly.
    private Node2D BuildHideTell((string Key, string Id, Texture2D Texture, Node2D? Holder, Vector2 Foot, bool Flip) found)
    {
        Texture2D prop = found.Texture;
        Texture2D overlay = SocialArt.Texture(SocialArt.Hide(SocialVisualRules.CueOf(found.Id), prop.GetWidth(), prop.GetHeight()));
        Sprite2D sprite = new() { Texture = overlay, Centered = false, Position = new Vector2(-(prop.GetWidth() / 2f), -prop.GetHeight()), FlipH = found.Flip, ZIndex = 1 };
        Node2D node;
        if (found.Holder != null)
        {
            node = new Node2D { Name = "HideTell" };
            node.AddChild(sprite);
            found.Holder.AddChild(node);
        }
        else
        {
            node = new Node2D { Position = new Vector2(MathF.Round(found.Foot.X), MathF.Round(found.Foot.Y) + 0.5f), Name = "HideTell" };
            node.AddChild(sprite);
            Entities.AddChild(node);
        }

        if (!GameSettings.Current.ReduceFlashing)
        {
            Tween shake = sprite.CreateTween().SetLoops();
            shake.TweenInterval(1.4);
            shake.TweenProperty(sprite, "position:x", sprite.Position.X + 1f, 0.07);
            shake.TweenProperty(sprite, "position:x", sprite.Position.X, 0.07);
        }

        return node;
    }
}
