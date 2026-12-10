namespace Markwardt.ZombieSurvival;

/// <summary>Something drawn in front of the floor that can hide what stands behind it.</summary>
public interface IOccluderShape
{
    /// <summary>Gets the y of the foot, which decides what is drawn in front of what.</summary>
    float FootY { get; }

    /// <summary>Gets the area of the drawing in zone coordinates.</summary>
    Rect2 Bounds { get; }

    /// <summary>Returns whether the drawing covers a point of the zone with something solid.</summary>
    bool Opaque(Vector2 point);
}

/// <summary>When a tall prop turns see-through: whether it hides a figure or the aimed target from the camera, and how fast it fades. Rendering only, so every peer decides for itself.</summary>
public static class OcclusionRules
{
    /// <summary>The opacity of a prop that hides something.</summary>
    public static readonly float FadedAlpha = 0.34f;

    /// <summary>The share of a figure that has to be covered before the cover fades.</summary>
    public static readonly float FigureShare = 0.4f;

    /// <summary>The share of the aimed target that has to be covered before the cover fades.</summary>
    public static readonly float TargetShare = 0.3f;

    /// <summary>The opacity change per second.</summary>
    public static readonly float Rate = 3.5f;

    /// <summary>How far from the middle of the picture, side to side, props are checked: past both of its edges, so nobody seen on screen stays hidden behind something solid.</summary>
    public static readonly float Range = (CameraRules.ViewSize.X / 2f) + 60f;

    /// <summary>The share of a piece standing in a room that has to be behind others for it to count as tucked away.</summary>
    public static readonly float TuckedShare = 0.8f;

    private static readonly int columns = 5;

    private static readonly int rows = 8;

    /// <summary>Returns the box of something standing on its foot.</summary>
    public static Rect2 Box(Vector2 foot, float width, float height)
        => new(foot.X - (width / 2f), foot.Y - height, width, height);

    /// <summary>Returns where the door of a wall running side to side is drawn.</summary>
    public static Rect2 DoorwayArea(Doorway doorway)
        => new(doorway.X - doorway.HalfWidth, doorway.Y + 5f - 48f, doorway.HalfWidth * 2f, 48f);

    /// <summary>Returns whether a prop of a street, tunnel or roof is all but hidden behind another standing in front of it.</summary>
    public static bool Buried(IReadOnlyList<StreetProp> props, int index)
    {
        static Rect2 Drawn(StreetProp prop, StreetPropDef def)
            => new(prop.Position.X - (def.Width / 2f), prop.Position.Y - def.Height, def.Width, def.Height);

        StreetProp hidden = props[index];
        Rect2 box = Drawn(hidden, StreetPropCatalog.Get(hidden.Id));
        return Tucked(box, hidden.Position.Y, [.. props.Select(p => (Prop: p, Def: StreetPropCatalog.Get(p.Id))).Where(p => p.Def.FootDepth > 0 && Math.Abs(p.Prop.Position.X - hidden.Position.X) < p.Def.Width).Select(p => (Drawn(p.Prop, p.Def), p.Prop.Position.Y))]);
    }

    /// <summary>Returns whether a cover is drawn over something standing at a foot: its own foot is lower on the screen.</summary>
    public static bool InFront(float coverFootY, float footY)
        => coverFootY > footY + 0.5f;

    /// <summary>Returns the share of a box that the covers in front of it hide together, and marks the covers that hide part of it.</summary>
    public static float Covered<T>(Rect2 box, float footY, IReadOnlyList<T> covers, Span<bool> hides)
        where T : IOccluderShape
    {
        hides.Clear();
        int hidden = 0;
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                Vector2 point = box.Position + new Vector2(box.Size.X * (column + 0.5f) / columns, box.Size.Y * (row + 0.5f) / rows);
                bool covered = false;
                for (int i = 0; i < covers.Count; i++)
                {
                    if (InFront(covers[i].FootY, footY) && covers[i].Bounds.HasPoint(point) && covers[i].Opaque(point))
                    {
                        hides[i] = true;
                        covered = true;
                    }
                }

                hidden += covered ? 1 : 0;
            }
        }

        return hidden / (float)(columns * rows);
    }

    /// <summary>Returns whether a piece is all but hidden behind covers standing in front of it, so what stands there must be shown to a player who comes near: it still blocks the way.</summary>
    public static bool Tucked(Rect2 box, float footY, IReadOnlyList<(Rect2 Area, float FootY)> covers)
        => covers.Any(c => InFront(c.FootY, footY) && c.Area.Intersection(box).Area >= box.Area * TuckedShare);

    /// <summary>Returns the next opacity factor of a cover, one for solid, moving toward faded while it hides something.</summary>
    public static float Ease(float factor, bool hiding, float dt)
        => Mathf.MoveToward(factor, hiding ? FadedAlpha : 1f, Rate * dt);
}
