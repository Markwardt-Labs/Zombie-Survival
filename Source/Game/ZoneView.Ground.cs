namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private static void PaintSidewalks(DrawLayer layer, List<GroundSegment> segments, float y, float height)
    {
        foreach (GroundSegment segment in segments)
        {
            layer.DrawTextureRect(ArtLibrary.GroundSidewalk(segment.Sidewalk), new Rect2(segment.X0, y, segment.X1 - segment.X0, height), true);
            if (segment.X0 > 0f)
            {
                layer.DrawRect(new Rect2(segment.X0, y, 1, height), new Color(0.08f, 0.08f, 0.1f, 0.55f));
            }
        }
    }

    private static void PaintCurbs(DrawLayer layer, List<GroundSegment> segments, float y)
    {
        foreach (GroundSegment segment in segments)
        {
            layer.DrawTextureRect(ArtLibrary.GroundCurb(segment.Curb), new Rect2(segment.X0, y, segment.X1 - segment.X0, 12), true);
        }
    }

    private void PaintLane(DrawLayer layer, float x0, float x1)
    {
        float baseY = CityMap.BaseY;
        if (GroundPlan.SolidLane(Zone.District))
        {
            layer.DrawTextureRect(ArtLibrary.GroundMarkTexture(GroundMark.DoubleYellow), new Rect2(x0, baseY + 76, x1 - x0, 5), true);
            return;
        }

        GroundSet ground = ArtLibrary.Ground;
        for (float dash = x0 + 20; dash < x1; dash += 64)
        {
            layer.DrawTextureRect(ground.RoadDash, new Rect2(dash, baseY + 78, 28, 3), false);
        }
    }

    private void PaintGroundDetail(DrawLayer layer, int index, float x0, float x1)
    {
        foreach (GrassStrip strip in GroundPlan.Grass(Zone.Seed, index, x0, x1, Zone.District))
        {
            Rect2 rect = new(strip.X0, strip.Y, strip.X1 - strip.X0, strip.Height);
            layer.DrawTextureRect(ArtLibrary.Ground.Grass, rect, true);
            layer.DrawRect(new Rect2(rect.Position.X, rect.End.Y - 1, rect.Size.X, 1), new Color(0.08f, 0.18f, 0.08f, 0.7f));
            layer.DrawRect(new Rect2(rect.Position.X, rect.Position.Y, rect.Size.X, 1), new Color(0.1f, 0.14f, 0.08f, 0.5f));
            for (float x = rect.Position.X + 2f; x < rect.End.X - 2f; x += 7f)
            {
                layer.DrawRect(new Rect2(x, rect.Position.Y - 1f, 1, 1), new Color(0.3f, 0.5f, 0.22f));
            }
        }

        foreach (GroundMarkAt mark in GroundPlan.Marks(Zone.Seed, index, x0, x1, Zone.Width, Zone.District))
        {
            Texture2D texture = ArtLibrary.GroundMarkTexture(mark.Mark);
            Rect2 rect = new(mark.X, mark.Y, texture.GetWidth() * (mark.Flip ? -1 : 1), texture.GetHeight());
            if (mark.Flip)
            {
                rect = new Rect2(mark.X + texture.GetWidth(), mark.Y, -texture.GetWidth(), texture.GetHeight());
            }

            layer.DrawTextureRect(texture, rect, false);
        }
    }
}
