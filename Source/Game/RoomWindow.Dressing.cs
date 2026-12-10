namespace Markwardt.ZombieSurvival;

public sealed partial class RoomWindow
{
    private static readonly Color[] cloths =
    [
        new(0.55f, 0.2f, 0.22f), new(0.3f, 0.4f, 0.55f), new(0.5f, 0.45f, 0.3f), new(0.35f, 0.5f, 0.38f), new(0.45f, 0.3f, 0.45f), new(0.65f, 0.55f, 0.4f),
    ];

    private static readonly Color shadow = new(0.1f, 0.08f, 0.11f);

    private static readonly Color wood = new(0.5f, 0.37f, 0.24f);

    private static readonly Color brass = new(0.7f, 0.55f, 0.2f);

    private void PaintDressing(DrawLayer layer, SeededRandom random)
    {
        Rect2 o = opening;
        Color cloth = cloths[random.Int(0, cloths.Length)];
        float x = o.Position.X;
        float y = o.Position.Y;
        float w = o.Size.X;
        float h = o.Size.Y;
        switch (dressing)
        {
            case WindowDressing.Curtains:
                for (int side = 0; side < 2; side++)
                {
                    float at = side == 0 ? x - 2f : o.End.X - 5f;
                    layer.DrawRect(new Rect2(at, y - 2f, 7f, h * 0.85f), cloth);
                    layer.DrawRect(new Rect2(at + 2f, y - 2f, 1f, h * 0.85f), cloth.Darkened(0.3f));
                }

                layer.DrawRect(new Rect2(x - 4f, y - 4f, w + 8f, 2f), brass);
                break;
            case WindowDressing.Drapes:
                for (int side = 0; side < 2; side++)
                {
                    float edge = side == 0 ? x - 4f : o.End.X + 4f;
                    float inward = side == 0 ? 1f : -1f;
                    Vector2[] fall = [new(edge, y - 3f), new(edge + (inward * 11f), y - 3f), new(edge + (inward * 4f), y + (h * 0.55f)), new(edge + (inward * 8f), o.End.Y + 3f), new(edge, o.End.Y + 3f)];
                    layer.DrawColoredPolygon(fall, cloth);
                    layer.DrawLine(new Vector2(edge + (inward * 4f), y - 2f), new Vector2(edge + (inward * 2f), o.End.Y + 2f), cloth.Darkened(0.3f), 1f);
                    layer.DrawRect(new Rect2(side == 0 ? edge : edge - 6f, y + (h * 0.55f) - 1f, 6f, 2f), brass);
                }

                layer.DrawRect(new Rect2(x - 5f, y - 6f, w + 10f, 5f), cloth.Darkened(0.2f));
                layer.DrawRect(new Rect2(x - 5f, y - 1f, w + 10f, 1f), brass);
                break;
            case WindowDressing.CafeCurtain:
                float half = y + MathF.Floor(h * 0.52f);
                Color check = cloth.Lightened(0.35f);
                layer.DrawRect(new Rect2(x - 2f, half - 1f, w + 4f, 1f), brass);
                layer.DrawRect(new Rect2(x - 1f, half, w + 2f, o.End.Y - half), check);
                for (float at = x; at < o.End.X; at += 5f)
                {
                    layer.DrawRect(new Rect2(at, half, 2f, o.End.Y - half), cloth with { A = 0.7f });
                }

                layer.DrawRect(new Rect2(x - 1f, half + MathF.Floor((o.End.Y - half) / 2f), w + 2f, 2f), cloth with { A = 0.55f });
                break;
            case WindowDressing.Blinds:
                Color slat = new(0.82f, 0.8f, 0.72f);
                float drop = h * (random.Chance(0.5f) ? 0.9f : random.Range(0.35f, 0.65f));
                float skew = random.Chance(0.4f) ? 2f : 0f;
                layer.DrawRect(new Rect2(x - 1f, y - 2f, w + 2f, 3f), slat.Darkened(0.25f));
                for (float down = 2f; down < drop; down += 3f)
                {
                    float tilt = skew * down / drop;
                    layer.DrawLine(new Vector2(x, y + down), new Vector2(o.End.X, y + down + tilt), slat, 2f);
                }

                layer.DrawRect(new Rect2(x + (w * 0.8f), y, 1f, drop), shadow with { A = 0.5f });
                break;
            case WindowDressing.Roller:
                Color blind = cloth.Lerp(new Color(0.75f, 0.72f, 0.62f), 0.6f);
                float pulled = MathF.Floor(h * random.Range(0.2f, 0.62f));
                layer.DrawRect(new Rect2(x - 2f, y - 3f, w + 4f, 4f), blind.Darkened(0.3f));
                layer.DrawRect(new Rect2(x, y, w, pulled), blind);
                layer.DrawRect(new Rect2(x, y + pulled - 2f, w, 2f), blind.Darkened(0.2f));
                layer.DrawRect(new Rect2(x + (w / 2f), y + pulled, 1f, 5f), shadow);
                break;
            case WindowDressing.Mesh:
                Color wire = new(0.24f, 0.24f, 0.27f, 0.75f);
                layer.DrawRect(o.Grow(1f), wire, false, 1f);
                for (float d = 6f; d < w + h; d += 6f)
                {
                    layer.DrawLine(new Vector2(x + Math.Max(0f, d - h), y + Math.Min(h, d)), new Vector2(x + Math.Min(w, d), y + Math.Max(0f, d - w)), wire, 1f);
                    layer.DrawLine(new Vector2(o.End.X - Math.Max(0f, d - h), y + Math.Min(h, d)), new Vector2(o.End.X - Math.Min(w, d), y + Math.Max(0f, d - w)), wire, 1f);
                }

                break;
            case WindowDressing.Grid:
                Color bar = new(0.22f, 0.23f, 0.24f);
                for (float at = x + 8f; at < o.End.X - 2f; at += 8f)
                {
                    layer.DrawRect(new Rect2(at, y, 1f, h), bar);
                }

                for (float at = y + 8f; at < o.End.Y - 2f; at += 8f)
                {
                    layer.DrawRect(new Rect2(x, at, w, 1f), bar);
                }

                for (int pane = 0; pane < 4; pane++)
                {
                    Vector2 at = new(x + (random.Int(0, Math.Max(1, (int)w / 8)) * 8f), y + (random.Int(0, Math.Max(1, (int)h / 8)) * 8f));
                    layer.DrawRect(new Rect2(at, new Vector2(8f, 8f)).Intersection(o), new Color(0.2f, 0.17f, 0.12f, random.Chance(0.3f) ? 0.9f : 0.4f));
                }

                break;
            case WindowDressing.Leaded:
                Color lead = new(0.24f, 0.22f, 0.24f, 0.85f);
                for (float d = 8f; d < w + h; d += 8f)
                {
                    layer.DrawLine(new Vector2(x + Math.Max(0f, d - h), y + Math.Min(h, d)), new Vector2(x + Math.Min(w, d), y + Math.Max(0f, d - w)), lead, 1f);
                    layer.DrawLine(new Vector2(o.End.X - Math.Max(0f, d - h), y + Math.Min(h, d)), new Vector2(o.End.X - Math.Min(w, d), y + Math.Max(0f, d - w)), lead, 1f);
                }

                break;
            case WindowDressing.Boards:
                int boards = Math.Max(2, (int)(h / 12f));
                for (int i = 0; i < boards; i++)
                {
                    float at = y + 2f + (i * (h - 6f) / boards);
                    float lift = random.Range(-3f, 3f);
                    Color board = wood.Darkened(random.Range(0f, 0.22f));
                    Vector2 left = new(x - 4f, at + lift);
                    Vector2 right = new(o.End.X + 4f, at - lift);
                    layer.DrawLine(left + new Vector2(0f, 2f), right + new Vector2(0f, 2f), shadow with { A = 0.45f }, 5f);
                    layer.DrawLine(left, right, board, 5f);
                    layer.DrawRect(new Rect2(left.X + 1f, left.Y - 0.5f, 1f, 1f), shadow);
                    layer.DrawRect(new Rect2(right.X - 2f, right.Y - 0.5f, 1f, 1f), shadow);
                }

                break;
            case WindowDressing.Taped:
                Color tape = new(0.78f, 0.68f, 0.45f, 0.9f);
                layer.DrawLine(new Vector2(x, y), new Vector2(o.End.X, o.End.Y), tape, 2f);
                layer.DrawLine(new Vector2(o.End.X, y), new Vector2(x, o.End.Y), tape, 2f);
                break;
            case WindowDressing.Broken:
                Vector2 hit = new(x + (w * random.Range(0.3f, 0.7f)), y + (h * random.Range(0.3f, 0.7f)));
                Vector2[] hole = new Vector2[9];
                for (int p = 0; p < hole.Length; p++)
                {
                    float angle = p * Mathf.Tau / hole.Length;
                    float reach = (p % 2 == 0 ? 0.42f : 0.2f) * Math.Min(w, h) * random.Range(0.7f, 1.1f);
                    hole[p] = hit + (new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * reach);
                }

                layer.DrawColoredPolygon(hole, new Color(0.07f, 0.08f, 0.12f));
                for (int p = 0; p < hole.Length; p += 2)
                {
                    Vector2 outward = hit + ((hole[p] - hit) * 2.2f);
                    layer.DrawLine(hole[p], new Vector2(Math.Clamp(outward.X, x, o.End.X), Math.Clamp(outward.Y, y, o.End.Y)), new Color(0.92f, 0.96f, 1f, 0.7f), 1f);
                }

                break;
            case WindowDressing.Sheet:
                Color sheet = random.Chance(0.5f) ? new Color(0.62f, 0.6f, 0.54f) : cloth.Darkened(0.1f);
                float hang = random.Range(0.6f, 0.95f) * h;
                Vector2[] drape = [new(x - 2f, y - 1f), new(o.End.X + 2f, y + 1f), new(o.End.X + 1f, y + hang), new(x + (w * 0.6f), y + hang - 4f), new(x + (w * 0.3f), y + hang + 2f), new(x - 1f, y + (hang * 0.7f))];
                layer.DrawColoredPolygon(drape, sheet);
                layer.DrawLine(new Vector2(x + (w * 0.3f), y + 1f), new Vector2(x + (w * 0.24f), y + hang - 3f), sheet.Darkened(0.25f), 1f);
                layer.DrawLine(new Vector2(x + (w * 0.7f), y + 2f), new Vector2(x + (w * 0.72f), y + hang - 5f), sheet.Darkened(0.25f), 1f);
                layer.DrawRect(new Rect2(x - 2f, y - 2f, 3f, 2f), shadow);
                layer.DrawRect(new Rect2(o.End.X - 1f, y, 3f, 2f), shadow);
                break;
        }
    }

    // What was left standing on the sill, on its ledge under the glass.
    private void PaintSill(DrawLayer layer, SeededRandom random)
    {
        float foot = opening.End.Y + 1f;
        float room = opening.Size.X - 8f;
        float x = opening.Position.X + 2f + (random.Float() * Math.Max(0f, room - 6f));
        Color glassware = random.Chance(0.5f) ? new Color(0.3f, 0.5f, 0.34f) : new Color(0.55f, 0.38f, 0.2f);
        switch (sill)
        {
            case WindowSill.Plant:
                layer.DrawRect(new Rect2(x, foot - 4f, 6f, 4f), new Color(0.62f, 0.33f, 0.22f));
                Color leaf = random.Chance(0.35f) ? new Color(0.5f, 0.4f, 0.22f) : new Color(0.24f, 0.46f, 0.26f);
                layer.DrawRect(new Rect2(x + 1f, foot - 9f, 2f, 5f), leaf);
                layer.DrawRect(new Rect2(x + 3f, foot - 7f, 4f, 2f), leaf);
                layer.DrawRect(new Rect2(x - 1f, foot - 8f, 3f, 2f), leaf.Lightened(0.15f));
                break;
            case WindowSill.Bottles:
                for (int i = 0; i < 2 && (i * 5f) + 3f <= room + 4f; i++)
                {
                    float tall = i == 0 ? 8f : 6f;
                    layer.DrawRect(new Rect2(x + (i * 5f), foot - tall + 2f, 3f, tall - 2f), glassware);
                    layer.DrawRect(new Rect2(x + (i * 5f) + 1f, foot - tall, 1f, 2f), glassware.Lightened(0.2f));
                }

                break;
            case WindowSill.Books:
                for (int i = 0; i < 3; i++)
                {
                    layer.DrawRect(new Rect2(x + (i % 2), foot - ((i + 1) * 2f), 9f - i, 2f), cloths[random.Int(0, cloths.Length)]);
                }

                break;
            case WindowSill.Frame:
                layer.DrawRect(new Rect2(x, foot - 8f, 7f, 8f), wood);
                layer.DrawRect(new Rect2(x + 1f, foot - 7f, 5f, 5f), new Color(0.75f, 0.72f, 0.66f));
                layer.DrawRect(new Rect2(x + 2f, foot - 5f, 2f, 3f), cloths[random.Int(0, cloths.Length)]);
                break;
            case WindowSill.Jars:
                for (int i = 0; i < 2; i++)
                {
                    layer.DrawRect(new Rect2(x + (i * 6f), foot - 5f, 4f, 5f), new Color(0.72f, 0.82f, 0.82f, 0.9f));
                    layer.DrawRect(new Rect2(x + (i * 6f), foot - 6f, 4f, 1f), brass);
                    layer.DrawRect(new Rect2(x + (i * 6f) + 1f, foot - 3f, 2f, 3f), cloths[random.Int(0, cloths.Length)]);
                }

                break;
            case WindowSill.Can:
                layer.DrawRect(new Rect2(x, foot - 6f, 5f, 6f), new Color(0.55f, 0.56f, 0.58f));
                layer.DrawRect(new Rect2(x, foot - 4f, 5f, 2f), cloths[random.Int(0, cloths.Length)]);
                break;
        }
    }
}
