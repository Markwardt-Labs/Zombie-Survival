namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private static readonly StringName seeThroughMeta = "see_through";

    /// <summary>The meta of a thing that matters to look at, such as a piece of a street encounter: it is kept in view while the local player is close.</summary>
    public static readonly StringName LookAtMeta = "look_at";

    private static readonly float lookAtRange = 90f;

    // Set on a piece sorted forward of its foot, holding the foot, so aiming at it still finds it.
    private static readonly StringName standsAtMeta = "stands_at";

    // Set on a piece of furniture or clutter that others hide from the viewer.
    private static readonly StringName tuckedMeta = "tucked";

    // How far in front of a target a door may stand and still be the door of the doorway the target is in, which must not fade when the door itself is aimed at.
    private static readonly float doorwayDepth = 14f;

    private static readonly float occlusionInterval = 0.1f;

    private static readonly float figureWidth = 12f;

    private static readonly float figureHeight = ActionMarkerLayout.FigureHeight;

    // The drawn pixels of the art of covers, read once per texture.
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Texture2D, AlphaMask> masks = [];

    private readonly Dictionary<Node2D, FadeState> fades = [];

    private readonly List<Cover> covers = [];

    private readonly List<(Rect2 Box, Vector2 Foot, float Share, Watched Kind)> watched = [];

    private float occlusionClock;

    /// <summary>Gets how many props are see-through (or fading back) right now.</summary>
    public int FadedCount => fades.Count;

    /// <summary>Returns the opacity factor of the prop standing at a foot, one when it is solid.</summary>
    public float FadeAt(Vector2 foot)
        => fades.Where(f => IsInstanceValid(f.Key) && f.Key.Position.DistanceTo(foot) < 1f).Select(f => f.Value.Factor).DefaultIfEmpty(1f).Min();

    /// <summary>Makes whatever tall prop hides a person, a zombie or the aimed target in the picture see-through, and brings the others back. <paramref name="center"/> is the local player and <paramref name="lens"/> the middle of the picture, which differ at the ends of a zone.</summary>
    public void UpdateOcclusion(float dt, Vector2 center, ActionAnchor? aimed, float? lens = null)
    {
        occlusionClock -= dt;
        if (occlusionClock <= 0f)
        {
            occlusionClock = occlusionInterval;
            FindHiding(center, aimed, lens ?? center.X);
        }

        if (fades.Count == 0)
        {
            return;
        }

        foreach ((Node2D node, FadeState fade) in fades.ToArray())
        {
            if (!IsInstanceValid(node))
            {
                fades.Remove(node);
                continue;
            }

            fade.Factor = OcclusionRules.Ease(fade.Factor, fade.Hiding, dt);
            node.Modulate = node.Modulate with { A = fade.Alpha * fade.Factor };
            if (!fade.Hiding && fade.Factor >= 1f)
            {
                fades.Remove(node);
            }
        }
    }

    /// <summary>Sorts a standing thing at another depth without moving where it is drawn, keeping its foot for whoever aims at it.</summary>
    public static void SortAt(Node2D holder, float sortY)
    {
        Vector2 lift = new(0f, sortY - holder.Position.Y);
        holder.SetMeta(standsAtMeta, holder.Position);
        holder.Position += lift;
        foreach (Node2D child in holder.GetChildren().OfType<Node2D>())
        {
            child.Position -= lift;
        }
    }

    private static Vector2 StandsAt(Node2D node)
        => node.HasMeta(standsAtMeta) ? node.GetMeta(standsAtMeta).AsVector2() : node.Position;

    // A view that is no longer shown comes back solid.
    private void ResetOcclusion()
    {
        foreach ((Node2D node, FadeState fade) in fades)
        {
            if (IsInstanceValid(node))
            {
                node.Modulate = node.Modulate with { A = fade.Alpha };
            }
        }

        fades.Clear();
        occlusionClock = 0f;
    }

    private void FindHiding(Vector2 center, ActionAnchor? aimed, float lens)
    {
        covers.Clear();
        watched.Clear();
        if (aimed is { } anchor)
        {
            float height = Math.Clamp(anchor.Height, 10f, 48f);
            watched.Add((OcclusionRules.Box(anchor.Foot, 18f, height), anchor.Foot, OcclusionRules.TargetShare, Watched.Aimed));
        }

        Gather(Entities, center, lens);
        foreach (FadeState fade in fades.Values)
        {
            fade.Hiding = false;
        }

        if (covers.Count == 0)
        {
            return;
        }

        Span<bool> hides = covers.Count <= 512 ? stackalloc bool[covers.Count] : new bool[covers.Count];
        foreach ((Rect2 box, Vector2 foot, float share, Watched kind) in watched)
        {
            if (OcclusionRules.Covered(box, foot.Y, covers, hides) < share)
            {
                continue;
            }

            for (int i = 0; i < hides.Length; i++)
            {
                // The aimed thing itself never fades, even when its picture stands a little in front of the spot it is used from; the pieces and the people of one scene stand as they were composed (somebody pushing a stalled car stands behind it).
                bool aimedDoor = kind == Watched.Aimed && covers[i].Node is DoorwayPiece && covers[i].FootY - foot.Y < doorwayDepth;
                if (!hides[i] || aimedDoor || (kind == Watched.Aimed && StandsAt(covers[i].Node).DistanceTo(foot) < 9f) || (kind is Watched.Piece or Watched.Cast && covers[i].Node.HasMeta(LookAtMeta)))
                {
                    continue;
                }

                if (!fades.TryGetValue(covers[i].Node, out FadeState? fade))
                {
                    fades[covers[i].Node] = fade = new FadeState(covers[i].Node.Modulate.A);
                }

                fade.Hiding = true;
            }
        }
    }

    // Furniture is placed in depth, so a bucket may stand wholly behind a pantry and still block the way.
    private void MarkTucked()
    {
        List<PlacedProp> standing = [.. Zone.Props.Where(p => p.Def.Placement is PropPlacement.Back or PropPlacement.Floor)];
        List<(Rect2 Area, float FootY)> inFront = [.. standing.Select(p => (WallDecorRules.StandingRect(p), p.FootY))];
        inFront.AddRange(Zone.Doorways.Where(d => d.Horizontal).Select(d => (new Rect2(d.X - d.HalfWidth, d.Y + 5f - CrossDoor.DoorHeight - 7f, d.HalfWidth * 2f, CrossDoor.DoorHeight + 7f), d.Y + 5f)));
        foreach (PlacedProp prop in standing)
        {
            if (propHolders.TryGetValue(prop.Index, out Node2D? holder) && OcclusionRules.Tucked(WallDecorRules.StandingRect(prop), prop.FootY, inFront))
            {
                holder.SetMeta(tuckedMeta, true);
            }
        }
    }

    private void Gather(Node parent, Vector2 center, float lens)
    {
        foreach (Node child in parent.GetChildren())
        {
            if (child is not Node2D { Visible: true } node)
            {
                continue;
            }

            if (node.GetType() == typeof(Node2D) && node.YSortEnabled)
            {
                Gather(node, center, lens);
                continue;
            }

            Vector2 at = node.Position;
            if (Math.Abs(at.X - lens) > OcclusionRules.Range)
            {
                continue;
            }

            if (FigureBoxOf(node) is { } box)
            {
                watched.Add((box, at, OcclusionRules.FigureShare, node is EncounterFigureNode ? Watched.Cast : Watched.Figure));
            }
            else if (node is CrossWall wall)
            {
                covers.Add(new Cover(wall, at.Y, wall.Area, null));
            }
            else if (node is DoorwayPiece { CoverArea: { } doorArea } door)
            {
                covers.Add(new Cover(door, at.Y, doorArea, null));
            }
            else if ((node.GetType() == typeof(Node2D) || node is EventSiteView or CartNode or PileNode) && !node.HasMeta(seeThroughMeta))
            {
                AddCover(node);
                if ((node.HasMeta(LookAtMeta) && Math.Abs(at.X - center.X) < lookAtRange) || (node.HasMeta(tuckedMeta) && at.DistanceTo(center) < lookAtRange))
                {
                    WatchPiece(node);
                }
            }
        }
    }

    private static Rect2? FigureBoxOf(Node2D node)
        => node switch
        {
            PlayerActor { IsHiding: false, Dead: false } or PartyActor or SurvivorActor or TraderActor or StrangerActor or CrewActor or SpecialActor or HostileActor { Alive: true } or WardenActor or CampfireActor or DefenderActor or EncounterFigureNode or ContractEscortNode
                => OcclusionRules.Box(node.Position, figureWidth, figureHeight),
            // A body lies low and wide, whoever it was.
            HostileActor { Alive: false } or PlayerActor { Dead: true, IsHiding: false } => OcclusionRules.Box(node.Position, 28f, 10f),
            // One lying in wait is not given away.
            ZombieActor { State: ZombieState.Dormant } => null,
            ZombieActor zombie => zombie.Alive ? OcclusionRules.Box(node.Position, figureWidth, figureHeight) : OcclusionRules.Box(node.Position, 28f, 10f),
            PetActor or DogActor => OcclusionRules.Box(node.Position, 18f, 14f),
            // The warning of an ambush is worth nothing behind a parked van.
            WorldScene { Kind: WorldSceneKind.AmbushDust } => OcclusionRules.Box(node.Position, 30f, 14f),
            // A fuse spitting out of sight is a nasty surprise.
            LitBomb => OcclusionRules.Box(node.Position, 16f, 10f),
            FeralActor { Alive: true } => OcclusionRules.Box(node.Position, 30f, 22f),
            _ => null,
        };

    private void AddCover(Node2D holder)
    {
        List<Piece> pieces = [];
        Rect2 bounds = default;
        Pieces(holder, holder.Position, pieces, ref bounds);
        // Low things cannot hide anybody.
        if (pieces.Count > 0 && bounds.Size.Y >= 18f)
        {
            covers.Add(new Cover(holder, holder.Position.Y, bounds, pieces));
        }
    }

    private void WatchPiece(Node2D holder)
    {
        List<Piece> pieces = [];
        Rect2 bounds = default;
        Pieces(holder, holder.Position, pieces, ref bounds);
        if (pieces.Count > 0)
        {
            watched.Add((bounds, holder.Position, OcclusionRules.TargetShare, Watched.Piece));
        }
    }

    private static void Pieces(Node2D parent, Vector2 origin, List<Piece> pieces, ref Rect2 bounds)
    {
        foreach (Node child in parent.GetChildren())
        {
            // Shadows, litter and the like lie below the figures.
            if (child is Sprite2D { Visible: true, ZIndex: >= 0, Texture: { } texture } sprite)
            {
                Vector2 size = texture.GetSize();
                Vector2 corner = origin + sprite.Position + sprite.Offset - (sprite.Centered ? size / 2f : Vector2.Zero);
                Rect2 area = new(corner, size);
                bounds = pieces.Count == 0 ? area : bounds.Merge(area);
                pieces.Add(new Piece(area, texture, sprite.FlipH));
            }
            else if (child.GetType() == typeof(Node2D) && child is Node2D { Visible: true } inner)
            {
                Pieces(inner, origin + inner.Position, pieces, ref bounds);
            }
        }
    }

    private enum Watched
    {
        Figure,

        // A person of a street encounter.
        Cast,
        Aimed,
        Piece,
    }

    private sealed record Piece(Rect2 Area, Texture2D Texture, bool Flip);

    private sealed class Cover(Node2D node, float footY, Rect2 bounds, List<Piece>? pieces) : IOccluderShape
    {
        public Node2D Node { get; } = node;

        public float FootY { get; } = footY;

        public Rect2 Bounds { get; } = bounds;

        public bool Opaque(Vector2 point)
        {
            if (pieces == null)
            {
                return true;
            }

            foreach (Piece piece in pieces)
            {
                if (!piece.Area.HasPoint(point))
                {
                    continue;
                }

                if (!masks.TryGetValue(piece.Texture, out AlphaMask? mask))
                {
                    mask = AlphaMask.Of(piece.Texture);
                    masks.AddOrUpdate(piece.Texture, mask);
                }

                int x = (int)(point.X - piece.Area.Position.X);
                if (mask.Solid(piece.Flip ? (int)piece.Area.Size.X - 1 - x : x, (int)(point.Y - piece.Area.Position.Y)))
                {
                    return true;
                }
            }

            return false;
        }
    }

    private sealed class AlphaMask(int width, int height, bool[] solid)
    {
        public static AlphaMask Of(Texture2D texture)
        {
            Image? image = texture.GetImage();
            if (image == null || image.IsEmpty())
            {
                return new AlphaMask(0, 0, []);
            }

            if (image.IsCompressed())
            {
                image.Decompress();
            }

            image.Convert(Image.Format.Rgba8);
            int width = image.GetWidth();
            int height = image.GetHeight();
            byte[] data = image.GetData();
            bool[] solid = new bool[width * height];
            for (int i = 0; i < solid.Length; i++)
            {
                solid[i] = data[(i * 4) + 3] > 127;
            }

            return new AlphaMask(width, height, solid);
        }

        public bool Solid(int x, int y)
            => x >= 0 && y >= 0 && x < width && y < height && solid[(y * width) + x];
    }

    private sealed class FadeState(float alpha)
    {
        public float Alpha { get; } = alpha;

        public float Factor { get; set; } = 1f;

        public bool Hiding { get; set; }
    }
}
