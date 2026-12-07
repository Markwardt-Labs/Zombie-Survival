namespace Markwardt.ZombieSurvival;

/// <summary>Developer tooling that draws the blockers of a zone over its view, with the sort foot line of every prop, so the collider depth can be checked by eye (`--debug-blockers`).</summary>
public sealed partial class BlockerOverlay : Node2D
{
    private readonly ZoneInfo zone;

    public BlockerOverlay(ZoneInfo zone)
    {
        this.zone = zone;
        ZIndex = 100;
    }

    public override void _Process(double delta)
        => QueueRedraw();

    public override void _Draw()
    {
        Rect2 view = GetViewport().GetCanvasTransform().AffineInverse() * GetViewportRect();
        foreach (Rect2 rect in zone.Blockers)
        {
            if (rect.Intersects(view))
            {
                DrawRect(rect, new Color(1f, 0.1f, 0.1f, 0.35f));
                DrawRect(rect, new Color(1f, 0.1f, 0.1f, 0.9f), false);
            }
        }

        foreach (StreetProp prop in zone.StreetProps)
        {
            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            DrawLine(prop.Position - new Vector2(def.Width / 2f, 0f), prop.Position + new Vector2(def.Width / 2f, 0f), new Color(1f, 1f, 0f, 0.9f));
        }

        foreach (PlacedProp prop in zone.Props)
        {
            DrawLine(new Vector2(prop.X - (prop.Def.Width / 2f), prop.FootY), new Vector2(prop.X + (prop.Def.Width / 2f), prop.FootY), new Color(1f, 1f, 0f, 0.9f));
        }
    }
}
