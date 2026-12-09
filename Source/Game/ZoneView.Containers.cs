namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly Dictionary<int, ContainerNode> containerNodes = [];

    private Dictionary<int, ContainerInfo>? containersByProp;

    private (Node2D Holder, Sprite2D Sprite, Sprite2D Overlay, SecretPlan Plan, bool Moved)? secretPiece;

    /// <summary>Gets how many containers of this view draw a state (an opened lid or door, a padlock) right now.</summary>
    public int ContainerStateCount
        => containerNodes.Values.Count(n => n.Key > 0);

    /// <summary>Gets how many containers of this view are registered for state drawing.</summary>
    public int ContainerCount => containerNodes.Count;

    /// <summary>Returns the look key of a registered container (see <see cref="ContainerLook.Key"/>), or minus two when it is not drawn by this view now.</summary>
    public int ContainerLookKey(int containerId)
        => containerNodes.TryGetValue(containerId, out ContainerNode? node) ? node.Key : -2;

    /// <summary>Gets whether the piece of furniture that hid a stash has been moved aside.</summary>
    public bool SecretMoved => secretPiece?.Moved ?? false;

    /// <summary>Registers the sprite of a searchable prop so it shows the state of its container. The container is looked up by the index of the prop; a prop that is no container is ignored. Returns the id of the container, or -1.</summary>
    private int RegisterContainer(int propIndex, Sprite2D sprite, string artKey)
    {
        containersByProp ??= Zone.Containers.GroupBy(c => c.PropIndex).ToDictionary(g => g.Key, g => g.First());
        if (!containersByProp.TryGetValue(propIndex, out ContainerInfo? info))
        {
            return -1;
        }

        bool cache = Zone.IsRoom && Zone.Props[propIndex].Def.Id == SafehouseRules.CacheProp;
        ContainerNode node = new(info, sprite, sprite.Texture, artKey, world.LockOf(Zone, info), cache);
        containerNodes[info.Id] = node;
        ApplyContainer(node);
        return info.Id;
    }

    private void RegisterStreetContainer(int propIndex, StreetProp prop, Sprite2D sprite, StreetChunk chunk)
    {
        int id = RegisterContainer(propIndex, sprite, $"{prop.Id}:{prop.Seed % StreetArt.Variants(prop.Id)}");
        if (id >= 0)
        {
            chunk.Containers.Add(id);
        }
    }

    private void UnregisterContainers(IEnumerable<int> ids)
    {
        foreach (int id in ids)
        {
            containerNodes.Remove(id);
        }
    }

    /// <summary>Brings every registered container up to date with the shared searched state: a searched one has its door, drawer or lid open and is dimmer, a locked one wears a padlock that hangs open once it was picked, and the safehouse cache shows full or empty.</summary>
    public void RefreshContainers()
    {
        foreach (ContainerNode node in containerNodes.Values)
        {
            ApplyContainer(node);
        }

        RefreshSecretPiece();
    }

    private void ApplyContainer(ContainerNode node)
    {
        ContainerLook look = ContainerLooks.Of(node.Info.Kind, node.LockKind, world.IsSearched(Zone.Id, node.Info.Id), node.IsCache);
        if (look.Key == node.Key)
        {
            return;
        }

        node.Key = look.Key;
        Node2D? holder = node.Sprite.GetParent<Node2D>();
        if (holder == null)
        {
            return;
        }

        node.Sprite.Modulate = look.Opened ? ContainerLooks.SearchedTint : Colors.White;
        if (node.IsCache)
        {
            node.Sprite.Texture = look.Opened ? ContainerStateArt.EmptyCache() : node.Original;
        }

        if (look.Opened && !node.IsCache)
        {
            ContainerOpening opening = ContainerLooks.OpeningOf(node.Info.Kind);
            Texture2D overlay = ContainerStateArt.Opened(node.ArtKey, node.Info.Kind, node.Original);
            node.Overlay ??= NewOverlay(holder);
            node.Overlay.Texture = overlay;
            node.Overlay.Position = node.Sprite.Position + new Vector2(-ContainerLooks.Pad(opening), -ContainerLooks.Lift(opening));
            node.Overlay.FlipH = node.Sprite.FlipH;
            node.Overlay.Visible = true;
        }
        else if (node.Overlay != null)
        {
            node.Overlay.Visible = false;
        }

        if (look.Padlock == PadlockState.None)
        {
            if (node.Padlock != null)
            {
                node.Padlock.Visible = false;
            }

            return;
        }

        node.Padlock ??= NewOverlay(holder);
        Texture2D lockTexture = ContainerStateArt.Padlock(look.Padlock == PadlockState.Open);
        node.Padlock.Texture = lockTexture;
        node.Padlock.Position = node.Sprite.Position + new Vector2(MathF.Round((node.Original.GetWidth() * 0.22f) - 4f), MathF.Round(node.Original.GetHeight() * 0.42f));
        node.Padlock.Visible = true;
    }

    private static Sprite2D NewOverlay(Node2D holder)
    {
        Sprite2D sprite = new() { Centered = false };
        holder.AddChild(sprite);
        return sprite;
    }

    /// <summary>Remembers the piece of furniture that hides the stash of this room, so it can stand moved aside once the stash is found.</summary>
    private void RememberSecretPiece(Node2D holder, Sprite2D sprite, Sprite2D overlay, SecretPlan plan)
        => secretPiece = (holder, sprite, overlay, plan, false);

    // The hiding piece slides out of line and leaves a dark gap behind it once the stash is found, and stays that way: the search is permanent for the save.
    private void RefreshSecretPiece()
    {
        if (secretPiece is not { Moved: false } piece || !world.IsSecretFound(piece.Plan.Building))
        {
            return;
        }

        (Vector2 shift, Rect2 hole) = SecretMoves.Move(piece.Plan.Kind, piece.Sprite.Texture.GetSize());
        Sprite2D gap = new() { Texture = ContainerStateArt.SecretGap((int)hole.Size.X, (int)hole.Size.Y), Centered = false, Position = piece.Sprite.Position + hole.Position, FlipH = false };
        piece.Holder.AddChild(gap);
        piece.Holder.MoveChild(gap, piece.Sprite.GetIndex());
        piece.Sprite.Position += shift;
        piece.Overlay.Position += shift;
        secretPiece = piece with { Moved = true };
    }

    private sealed class ContainerNode(ContainerInfo info, Sprite2D sprite, Texture2D original, string artKey, LockKind lockKind, bool isCache)
    {
        public ContainerInfo Info { get; } = info;

        public Sprite2D Sprite { get; } = sprite;

        public Texture2D Original { get; } = original;

        public string ArtKey { get; } = artKey;

        public LockKind LockKind { get; } = lockKind;

        public bool IsCache { get; } = isCache;

        public int Key { get; set; } = -1;

        public Sprite2D? Overlay { get; set; }

        public Sprite2D? Padlock { get; set; }
    }
}
