namespace Markwardt.ZombieSurvival;

/// <summary>
/// Settles what would be drawn through something else on a roof. It only changes how a roof is painted: the props, their colliders and their order stay as the seed made them.
/// </summary>
public static class RoofSight
{
    // The flat runs that stand proud of the roof, so a thing set on them looks stacked on top.
    private static readonly string[] raised = ["decal_conduit", "decal_hatch"];

    /// <summary>Returns whether a mast would cross the picture of something standing behind it, so it is shown snapped off and lying at its foot.</summary>
    public static bool MastDown(ZoneInfo roof, int index)
    {
        StreetProp mast = roof.StreetProps[index];
        if (mast.Id != "roof_antenna")
        {
            return false;
        }

        Rect2 picture = PictureOf(mast);
        return roof.StreetProps.Any(other => other.Position.Y < mast.Position.Y
            && StreetPropCatalog.Get(other.Id).FootDepth > 0
            && picture.Intersection(PictureOf(other)) is { Size: { X: > 2f, Y: > 6f } });
    }

    /// <summary>Returns whether a raised decal would lie under a standing prop and is left out.</summary>
    public static bool UnderProp(ZoneInfo roof, RoofDecal decal)
    {
        if (!raised.Contains(decal.Id))
        {
            return false;
        }

        return roof.StreetProps.Any(prop =>
        {
            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            return def.FootDepth > 0 && decal.Rect.Intersects(new Rect2(prop.Position.X - (def.Width / 2f), prop.Position.Y - def.FootDepth, def.Width, def.FootDepth + 2f));
        });
    }

    private static Rect2 PictureOf(StreetProp prop)
    {
        StreetPropDef def = StreetPropCatalog.Get(prop.Id);
        return new Rect2(prop.Position.X - (def.Width / 2f), prop.Position.Y - def.Height, def.Width, def.Height);
    }
}
