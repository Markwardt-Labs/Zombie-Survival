namespace Markwardt.ZombieSurvival;

/// <summary>The ground the pieces of an encounter block, worked out from what the encounter draws so the colliders always match the picture.</summary>
public static class EncounterBlockers
{
    /// <summary>The depth of the blocker of a piece painted for the encounter, whose sprite has no catalog entry.</summary>
    public static readonly float PaintedDepth = 8f;

    /// <summary>Returns the blockers of a picture: every catalog prop that must block, and every painted piece with a contact shadow (its width) except the dog, which moves.</summary>
    public static List<Rect2> Of(EncounterPicture picture)
    {
        List<Rect2> rects = [];
        foreach (EncounterSprite sprite in picture.Sprites)
        {
            if (sprite.Canvas == null)
            {
                if (StreetPropCatalog.TryGet(sprite.Prop, out StreetPropDef? def) && ColliderRule.MustBlock(def))
                {
                    rects.Add(Colliders.Of(def, sprite.Foot));
                }
            }
            else if (sprite.Shadow > 0 && sprite.Name != "dog")
            {
                rects.Add(Colliders.Foot(sprite.Foot.X, sprite.Foot.Y, sprite.Shadow, PaintedDepth));
            }
        }

        return rects;
    }

    /// <summary>Returns the blockers of an encounter in a state.</summary>
    public static List<Rect2> Of(EncounterPlan plan, EncounterState state)
        => Of(EncounterRegistry.Of(plan.Kind).Draw(plan, state));
}
